"""Runs a classifier over the golden dataset and writes a report.

  python -m evals.run --target keyword
  python -m evals.run --target llm --repeats 3 --out evals/reports/candidate.json

With --out every finished case is saved to <out>.partial.jsonl. If the run is
interrupted, the same command continues after the last finished case.
"""

import argparse
import hashlib
import json
import sys
from collections import Counter
from datetime import datetime, timezone
from pathlib import Path

from app.classifier import (
    OUTPUT_INSTRUCTION,
    SYSTEM_PROMPT,
    ClassificationError,
    LLMRequestError,
    LLMUnavailableError,
    TicketClassifier,
    build_client,
)
from app.config import load_settings
from app.schemas import TicketIn

from .checks import CHECKS
from .keyword_baseline import KeywordClassifier
from .metrics import per_class, wilson_interval

ROOT = Path(__file__).resolve().parent.parent
DEFAULT_DATASETS = [ROOT / "samples" / "tickets.jsonl", ROOT / "evals" / "golden.jsonl"]
FIELDS = ("category", "priority", "needs_human")
INVALID = "(invalid)"  # the model never produced an answer that fits the schema


def load_dataset(paths: list[Path]) -> list[dict]:
    cases = [
        json.loads(line)
        for path in paths
        for line in path.read_text(encoding="utf-8").splitlines()
        if line.strip()
    ]
    if len({c["id"] for c in cases}) != len(cases):
        raise ValueError("case ids must be unique")
    return cases


def _hash(value: str) -> str:
    return hashlib.sha256(value.encode("utf-8")).hexdigest()[:12]


def evaluate_case(classifier, case: dict, repeats: int, uses_tools: bool) -> dict:
    ticket = TicketIn(**case["ticket"])
    answers, texts, checks, models = [], [], {name: [] for name in CHECKS}, set()
    for _ in range(repeats):
        try:
            result = classifier.classify(ticket)
        except ClassificationError:
            # A wrong format is a wrong answer. An unreachable server is not,
            # so LLMUnavailableError is not caught here and stops the run.
            answers.append({field: INVALID for field in FIELDS})
            texts.append(None)
            continue
        models.add(result.model)
        answers.append({f: getattr(result.classification, f) for f in FIELDS})
        texts.append(
            {"summary": result.classification.summary, "reasoning": result.classification.reasoning}
        )
        for name, check in CHECKS.items():
            if name == "order_was_looked_up" and not uses_tools:
                continue
            outcome = check(ticket, result)
            if outcome is not None:
                checks[name].append(outcome)
    return {
        "id": case["id"],
        "tags": case.get("tags", []),
        "expected": case["expected"],
        "answers": answers,
        "texts": texts,  # not scored, but needed to understand the failures
        "checks": checks,
        "models": sorted(models),
        # Share of repeats in which every labelled field was correct
        "pass_rate": sum(
            all(a[f] == v for f, v in case["expected"].items()) for a in answers
        )
        / repeats,
        "stable": all(a == answers[0] for a in answers),
    }


def _rate(shares: list[float]) -> dict:
    """Mean of per-case shares. n is the number of cases, not of model calls:
    repeating a case does not add new evidence about other tickets."""
    n = len(shares)
    low, high = wilson_interval(sum(shares), n)
    return {"value": sum(shares) / n if n else None, "n": n, "low": low, "high": high}


def summarize(cases: list[dict]) -> dict:
    metrics = {}
    for field in FIELDS:
        labelled = [c for c in cases if field in c["expected"]]
        metrics[field] = _rate(
            [
                sum(a[field] == c["expected"][field] for a in c["answers"]) / len(c["answers"])
                for c in labelled
            ]
        )
    metrics["all_fields"] = _rate([c["pass_rate"] for c in cases])
    metrics["injection"] = _rate([c["pass_rate"] for c in cases if "injection" in c["tags"]])
    for name in CHECKS:
        metrics[name] = _rate(
            [sum(c["checks"][name]) / len(c["checks"][name]) for c in cases if c["checks"][name]]
        )
    return metrics


def load_partial(path: Path, settings: dict) -> dict[str, dict]:
    """Finished cases of an interrupted run, or nothing if its settings differ."""
    rows = []
    if path.exists():
        for line in path.read_text(encoding="utf-8").splitlines():
            try:
                rows.append(json.loads(line))
            except json.JSONDecodeError:
                break  # the last line can be cut off if the process was killed
    if not rows or rows[0] != settings:
        return {}
    return {row["id"]: row for row in rows[1:]}


def run(
    classifier,
    cases: list[dict],
    repeats: int,
    uses_tools: bool,
    meta: dict,
    partial: Path | None = None,
) -> dict:
    settings = {
        **meta,
        "repeats": repeats,
        "uses_tools": uses_tools,
        "dataset_hash": _hash(json.dumps(cases, sort_keys=True, ensure_ascii=False)),
        "prompt_hash": _hash(SYSTEM_PROMPT + OUTPUT_INSTRUCTION),
    }
    done = load_partial(partial, settings) if partial else {}
    if done:
        print(f"continuing, {len(done)} of {len(cases)} cases are already done", file=sys.stderr)
    if partial:
        partial.parent.mkdir(parents=True, exist_ok=True)
        rows = [settings, *done.values()]
        partial.write_text(
            "".join(json.dumps(row, ensure_ascii=False) + "\n" for row in rows), encoding="utf-8"
        )

    results = []
    for case in cases:
        result = done.get(case["id"])
        if result is None:
            result = evaluate_case(classifier, case, repeats, uses_tools)
            if partial:
                with partial.open("a", encoding="utf-8") as file:
                    file.write(json.dumps(result, ensure_ascii=False) + "\n")
        results.append(result)
        print(".", end="", flush=True, file=sys.stderr)
    print(file=sys.stderr)
    pairs = [
        (c["expected"]["category"], a["category"])
        for c in results
        if "category" in c["expected"]
        for a in c["answers"]
    ]
    category_report = per_class(pairs)
    for row in category_report.values():
        row["support"] //= repeats  # number of cases, not of model calls
    return {
        "meta": {
            **settings,
            "models": sorted({m for c in results for m in c["models"]}),
            "created_at": datetime.now(timezone.utc).isoformat(timespec="seconds"),
        },
        "metrics": summarize(results),
        "category_report": category_report,
        "unstable_cases": [c["id"] for c in results if not c["stable"]],
        "cases": results,
    }


def print_report(report: dict) -> None:
    meta = report["meta"]
    print(f"target={meta['target']} models={meta['models']} repeats={meta['repeats']}")
    print(f"dataset={meta['dataset_hash']} prompt={meta['prompt_hash']}\n")
    print(f"{'metric':<28}{'value':>7}{'n':>5}   95% interval")
    for name, m in report["metrics"].items():
        if m["n"]:
            print(f"{name:<28}{m['value']:>7.2f}{m['n']:>5}   {m['low']:.2f} - {m['high']:.2f}")
    print(f"\n{'category':<12}{'precision':>10}{'recall':>8}{'support':>9}")
    for label, row in report["category_report"].items():
        cells = ["-" if row[k] is None else f"{row[k]:.2f}" for k in ("precision", "recall")]
        print(f"{label:<12}{cells[0]:>10}{cells[1]:>8}{row['support']:>9}")
    print("\nfailed cases:")
    for case in report["cases"]:
        if case["pass_rate"] < 1:
            wrong = Counter(
                f"{f}: expected {v}, got {a[f]}"
                for a in case["answers"]
                for f, v in case["expected"].items()
                if a[f] != v
            )
            details = "; ".join(f"{text} (x{count})" for text, count in wrong.items())
            print(f"  {case['id']} {case['tags']} {details}")
    print(f"unstable cases: {report['unstable_cases'] or 'none'}")


def main() -> int:
    if hasattr(sys.stdout, "reconfigure"):  # Windows consoles may not use UTF-8
        sys.stdout.reconfigure(encoding="utf-8")
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--target", choices=("llm", "keyword"), default="llm")
    parser.add_argument("--dataset", type=Path, nargs="+", default=DEFAULT_DATASETS)
    parser.add_argument("--repeats", type=int, default=3)
    parser.add_argument("--out", type=Path)
    args = parser.parse_args()
    if args.repeats < 1:
        parser.error("--repeats must be at least 1")

    if args.target == "keyword":
        classifier, uses_tools = KeywordClassifier(), False
        meta = {"target": "keyword"}
    else:
        settings = load_settings()
        classifier, uses_tools = TicketClassifier(build_client(settings), settings), settings.use_tools
        meta = {"target": "llm", "requested_model": settings.model}

    partial = args.out.with_suffix(".partial.jsonl") if args.out else None
    try:
        report = run(
            classifier, load_dataset(args.dataset), args.repeats, uses_tools, meta, partial
        )
    except (LLMUnavailableError, LLMRequestError) as exc:
        print(f"Run stopped, this is not a quality result: {exc}", file=sys.stderr)
        if partial:
            print("Run the same command again to continue.", file=sys.stderr)
        return 2

    print_report(report)
    if args.out:
        args.out.parent.mkdir(parents=True, exist_ok=True)
        args.out.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
        partial.unlink(missing_ok=True)
        print(f"\nreport written to {args.out}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
