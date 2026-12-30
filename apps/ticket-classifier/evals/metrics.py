"""Pure scoring functions. No model, no network, so they are easy to unit test."""

import math
from collections import Counter


def wilson_interval(successes: float, n: int, z: float = 1.96) -> tuple[float, float]:
    """95% confidence interval for a success rate. Works well for small n."""
    if n == 0:
        return 0.0, 1.0
    p = successes / n
    denominator = 1 + z**2 / n
    center = (p + z**2 / (2 * n)) / denominator
    margin = z * math.sqrt(p * (1 - p) / n + z**2 / (4 * n**2)) / denominator
    return max(0.0, center - margin), min(1.0, center + margin)


def per_class(pairs: list[tuple[str, str]]) -> dict[str, dict]:
    """Precision and recall per class from (expected, actual) pairs.

    A value is None when it is undefined, e.g. precision of a class that was
    never predicted.
    """
    expected = Counter(e for e, _ in pairs)
    actual = Counter(a for _, a in pairs)
    correct = Counter(e for e, a in pairs if e == a)
    return {
        label: {
            "precision": correct[label] / actual[label] if actual[label] else None,
            "recall": correct[label] / expected[label] if expected[label] else None,
            "support": expected[label],
        }
        for label in sorted(expected | actual)
    }


def cohen_kappa(a: list[bool], b: list[bool]) -> float:
    """Agreement between two raters, corrected for agreement by chance."""
    if len(a) != len(b) or not a:
        raise ValueError("both raters must label the same non-empty set")
    n = len(a)
    observed = sum(x == y for x, y in zip(a, b)) / n
    p_a, p_b = sum(a) / n, sum(b) / n
    chance = p_a * p_b + (1 - p_a) * (1 - p_b)
    return 1.0 if chance == 1 else (observed - chance) / (1 - chance)
