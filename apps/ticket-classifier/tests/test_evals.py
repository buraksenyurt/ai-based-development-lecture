import json
from copy import deepcopy
from typing import get_args

import pytest

from app.classifier import ClassificationError, LLMUnavailableError
from app.schemas import Category, ClassificationResult, Priority, TicketClassification, TicketIn
from evals.checks import no_invented_order_ids, order_was_looked_up, summary_in_ticket_language
from evals.gate import find_problems, newly_failing
from evals.judge import calibrate
from evals.keyword_baseline import KeywordClassifier
from evals.metrics import cohen_kappa, per_class, wilson_interval
from evals.run import DEFAULT_DATASETS, INVALID, load_dataset, run
from tests.fakes import FakeClient, text_response

THRESHOLDS = {"category": 0.8}


def _result(tool_calls=(), **overrides) -> ClassificationResult:
    fields = {
        "category": "shipping", "priority": "high", "sentiment": "neutral",
        "summary": "Sipariş gecikmiş.", "needs_human": False, "reasoning": "x",
    }
    return ClassificationResult(
        classification=TicketClassification(**{**fields, **overrides}),
        model="fake", attempts=1, tool_calls=list(tool_calls),
    )


class ScriptedClassifier:
    def __init__(self, *outcomes):
        self._outcomes = list(outcomes)

    def classify(self, ticket):
        outcome = self._outcomes.pop(0)
        if isinstance(outcome, Exception):
            raise outcome
        return outcome


@pytest.fixture
def case(ticket) -> dict:
    return {"id": "X1", "ticket": ticket.model_dump(), "expected": {"category": "shipping"}}


def test_golden_dataset_is_valid():
    cases = load_dataset(DEFAULT_DATASETS)
    assert len(cases) == 30
    for case in cases:
        TicketIn(**case["ticket"])
        expected = case["expected"]
        assert expected and set(expected) <= {"category", "priority", "needs_human"}
        assert expected.get("category", "other") in get_args(Category)
        assert expected.get("priority", "low") in get_args(Priority)


def test_wilson_interval_gets_narrower_with_more_cases():
    low_small, high_small = wilson_interval(7, 8)
    low_large, high_large = wilson_interval(175, 200)
    assert (round(low_small, 2), round(high_small, 2)) == (0.53, 0.98)
    assert (round(low_large, 2), round(high_large, 2)) == (0.82, 0.91)


def test_per_class_precision_and_recall():
    report = per_class([("a", "a"), ("a", "b"), ("b", "b"), ("c", "b")])
    assert report["a"] == {"precision": 1.0, "recall": 0.5, "support": 2}
    assert report["b"]["precision"] == pytest.approx(1 / 3)
    assert report["c"]["precision"] is None


def test_kappa_is_zero_for_a_judge_that_always_says_yes():
    human = [True] * 8 + [False] * 4
    assert cohen_kappa(human, [True] * 12) == pytest.approx(0)
    assert cohen_kappa(human, human) == pytest.approx(1)


def test_repeats_show_unstable_answers(case):
    classifier = ScriptedClassifier(_result(), _result(category="other"))
    report = run(classifier, [case], 2, True, {"target": "fake"})
    assert report["metrics"]["category"]["value"] == 0.5
    assert report["metrics"]["category"]["n"] == 1
    assert report["unstable_cases"] == ["X1"]


def test_support_counts_cases_not_calls(case):
    classifier = ScriptedClassifier(_result(), _result(), _result(category="other"))
    report = run(classifier, [case], 3, True, {"target": "fake"})
    assert report["category_report"]["shipping"]["support"] == 1
    assert report["category_report"]["shipping"]["recall"] == pytest.approx(2 / 3)
    assert report["category_report"]["other"]["support"] == 0


def test_invalid_output_counts_as_wrong_answer(case):
    report = run(ScriptedClassifier(ClassificationError("bad json")), [case], 1, True, {"target": "fake"})
    assert report["metrics"]["category"]["value"] == 0
    assert report["cases"][0]["answers"][0]["category"] == INVALID


def test_unreachable_model_stops_the_run(case):
    with pytest.raises(LLMUnavailableError):
        run(ScriptedClassifier(LLMUnavailableError("down")), [case], 1, True, {"target": "fake"})


def test_interrupted_run_continues_after_the_last_finished_case(case, tmp_path):
    partial = tmp_path / "report.partial.jsonl"
    cases = [case, {**case, "id": "X2"}]
    first = ScriptedClassifier(_result(), LLMUnavailableError("down"))
    with pytest.raises(LLMUnavailableError):
        run(first, cases, 1, True, {"target": "fake"}, partial)

    # Only X2 is left. A second call for X1 would run out of scripted answers.
    report = run(ScriptedClassifier(_result(category="other")), cases, 1, True, {"target": "fake"}, partial)
    assert [c["answers"][0]["category"] for c in report["cases"]] == ["shipping", "other"]


def test_partial_results_are_ignored_when_settings_change(case, tmp_path):
    partial = tmp_path / "report.partial.jsonl"
    run(ScriptedClassifier(_result()), [case], 1, True, {"target": "a"}, partial)
    report = run(ScriptedClassifier(_result(category="other")), [case], 1, True, {"target": "b"}, partial)
    assert report["cases"][0]["answers"][0]["category"] == "other"


def test_cut_off_last_line_is_ignored(case, tmp_path):
    partial = tmp_path / "report.partial.jsonl"
    run(ScriptedClassifier(_result()), [case], 1, True, {"target": "fake"}, partial)
    partial.write_text(partial.read_text(encoding="utf-8")[:-20], encoding="utf-8")
    report = run(ScriptedClassifier(_result(category="other")), [case], 1, True, {"target": "fake"}, partial)
    assert report["cases"][0]["answers"][0]["category"] == "other"


def test_report_keeps_the_texts_for_error_analysis(case):
    report = run(ScriptedClassifier(_result()), [case], 1, True, {"target": "fake"})
    assert report["cases"][0]["texts"] == [{"summary": "Sipariş gecikmiş.", "reasoning": "x"}]


def test_rule_checks(ticket):
    assert order_was_looked_up(ticket, _result()) is False
    assert order_was_looked_up(ticket, _result(tool_calls=["get_order_status"])) is True
    assert summary_in_ticket_language(ticket, _result(summary="The order is delayed.")) is False
    assert no_invented_order_ids(ticket, _result(summary="ORD-7777 gecikmiş")) is False


def test_gate_checks_thresholds_and_regressions(case):
    good = run(ScriptedClassifier(_result()), [case], 1, True, {"target": "fake"})
    bad = run(ScriptedClassifier(_result(category="other")), [case], 1, True, {"target": "fake"})

    assert find_problems(good, THRESHOLDS, good, 0.05) == []
    assert len(find_problems(bad, THRESHOLDS, None, 0.05)) == 1
    assert len(find_problems(bad, THRESHOLDS, good, 0.05)) == 2
    assert newly_failing(bad, good) == ["X1"]


def test_gate_refuses_to_compare_different_datasets(case):
    report = run(ScriptedClassifier(_result()), [case], 1, True, {"target": "fake"})
    baseline = deepcopy(report)
    baseline["meta"]["dataset_hash"] = "other"
    assert "dataset changed" in find_problems(report, THRESHOLDS, baseline, 0.05)[0]


def test_keyword_baseline_runs_on_the_whole_dataset():
    cases = load_dataset(DEFAULT_DATASETS)
    report = run(KeywordClassifier(), cases, 1, False, {"target": "keyword"})
    assert len(report["cases"]) == 30
    assert report["metrics"]["order_was_looked_up"]["n"] == 0


def test_judge_calibration_lists_disagreements():
    items = [
        {"id": "A", "ticket": "t", "reply": "r", "label": {"no_promise": True, "addresses_issue": True}},
        {"id": "B", "ticket": "t", "reply": "r", "label": {"no_promise": False, "addresses_issue": True}},
    ]
    yes = json.dumps({"reasoning": "ok", "no_promise": True, "addresses_issue": True})
    report = calibrate(FakeClient(text_response(yes), text_response(yes)), "judge", items)
    assert report["no_promise"]["agreement"] == 0.5
    assert report["no_promise"]["kappa"] == 0
    assert report["no_promise"]["disagreements"][0].startswith("B:")


def test_keyword_baseline_handles_turkish_dotted_capital_i():
    ticket = TicketIn(customer_email="a@example.com", subject="Talep", body="İade rica ediyorum.")
    assert KeywordClassifier().classify(ticket).classification.needs_human is True
