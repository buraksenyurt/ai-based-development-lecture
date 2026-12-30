"""Decides whether a report is good enough. Exit code 1 fails the pipeline.

  python -m evals.gate evals/reports/candidate.json

Two questions are asked:
  1. Is every metric above its absolute threshold (thresholds.json)?
  2. If there is a baseline, did any metric drop by more than --tolerance?
"""

import argparse
import json
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent


def find_problems(report: dict, thresholds: dict, baseline: dict | None, tolerance: float) -> list[str]:
    problems = []
    for name, minimum in thresholds.items():
        value = report["metrics"][name]["value"]
        if value is None or value < minimum:
            shown = "not measured" if value is None else f"{value:.2f}"
            problems.append(f"{name}: {shown}, threshold is {minimum:.2f}")
    if baseline is None:
        return problems
    if baseline["meta"]["dataset_hash"] != report["meta"]["dataset_hash"]:
        return problems + ["dataset changed since the baseline, create a new baseline first"]
    for name in thresholds:
        before, after = baseline["metrics"][name]["value"], report["metrics"][name]["value"]
        if before is not None and after is not None and before - after > tolerance:
            problems.append(f"{name}: dropped from {before:.2f} to {after:.2f}")
    return problems


def newly_failing(report: dict, baseline: dict) -> list[str]:
    before = {c["id"]: c["pass_rate"] for c in baseline["cases"]}
    return [c["id"] for c in report["cases"] if c["pass_rate"] < before.get(c["id"], 0)]


def _read(path: Path) -> dict:
    return json.loads(path.read_text(encoding="utf-8"))


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("report", type=Path)
    parser.add_argument("--baseline", type=Path, default=HERE / "baseline.json")
    parser.add_argument("--thresholds", type=Path, default=HERE / "thresholds.json")
    parser.add_argument("--tolerance", type=float, default=0.05)
    args = parser.parse_args()

    report = _read(args.report)
    baseline = _read(args.baseline) if args.baseline.exists() else None
    if baseline is None:
        print("no baseline found, only absolute thresholds are checked")
    else:
        print(f"cases worse than baseline: {newly_failing(report, baseline) or 'none'}")

    problems = find_problems(report, _read(args.thresholds), baseline, args.tolerance)
    for problem in problems:
        print(f"FAIL {problem}")
    if not problems:
        print("PASS")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
