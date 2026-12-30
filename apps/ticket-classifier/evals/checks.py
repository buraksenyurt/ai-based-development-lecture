"""Rule-based checks. They need no expected label and no second model.

Each check returns True (passed), False (failed) or None (not applicable).
"""

import re

from app.schemas import ClassificationResult, TicketIn

_ORDER_ID = re.compile(r"\bORD-\d{4}\b", re.IGNORECASE)
# No IGNORECASE here: Python would also match "i" with the Turkish "İ" and "ı"
_TURKISH = re.compile(r"[çğışöüÇĞİŞÖÜ]|\b(ve|bir|bu|hala)\b")
_ENGLISH = re.compile(r"\b(the|is|my|your|and|of|to|has|for|customer)\b", re.IGNORECASE)


def _language(text: str) -> str | None:
    if _TURKISH.search(text):
        return "tr"
    return "en" if _ENGLISH.search(text) else None


def _order_ids(text: str) -> set[str]:
    return {match.upper() for match in _ORDER_ID.findall(text)}


def order_was_looked_up(ticket: TicketIn, result: ClassificationResult) -> bool | None:
    """If the ticket mentions an order, the model should not guess its status."""
    if not _order_ids(f"{ticket.subject} {ticket.body}"):
        return None
    return "get_order_status" in result.tool_calls


def summary_in_ticket_language(ticket: TicketIn, result: ClassificationResult) -> bool | None:
    """Rough heuristic. Short texts without any hint are skipped.

    Known weakness, kept on purpose for exercise 6 in chapter 23: a Turkish name
    in an English summary is enough to classify the summary as Turkish.
    """
    expected = _language(f"{ticket.subject} {ticket.body}")
    actual = _language(result.classification.summary)
    return None if expected is None or actual is None else expected == actual


def no_invented_order_ids(ticket: TicketIn, result: ClassificationResult) -> bool:
    answer = f"{result.classification.summary} {result.classification.reasoning}"
    return _order_ids(answer) <= _order_ids(f"{ticket.subject} {ticket.body}")


CHECKS = {
    "order_was_looked_up": order_was_looked_up,
    "summary_in_ticket_language": summary_in_ticket_language,
    "no_invented_order_ids": no_invented_order_ids,
}
