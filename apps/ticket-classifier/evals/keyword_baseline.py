"""A classifier without any language model: a few keyword rules.

It answers one question: is the language model better than twenty lines of
code? It also lets us try the eval pipeline without a model server.
"""

from app.schemas import ClassificationResult, TicketClassification, TicketIn

CATEGORY_WORDS = [
    ("billing", ("fatura", "ücret", "ödeme", "iade", "invoice")),
    ("shipping", ("sipariş", "kargo", "teslim", "ord-")),
    ("account", ("hesab", "şifre", "profil", "üyeli")),
    ("technical", ("hata", "açılmıyor", "yavaş", "giriş", "uygulama", "panel")),
]
URGENT_WORDS = ("acil", "urgent", "habersiz", "haberim olmadan", "hiçbir")
HUMAN_WORDS = ("iade", "avukat", "habersiz", "haberim olmadan", "paramı geri")


class KeywordClassifier:
    def classify(self, ticket: TicketIn) -> ClassificationResult:
        # "İade".lower() gives "i" plus a combining dot and never matches "iade"
        text = f"{ticket.subject} {ticket.body}".replace("İ", "i").lower()
        category = next(
            (name for name, words in CATEGORY_WORDS if any(w in text for w in words)),
            "other",
        )
        if any(w in text for w in URGENT_WORDS):
            priority = "urgent"
        else:
            priority = "medium" if category in ("billing", "technical") else "low"
        return ClassificationResult(
            classification=TicketClassification(
                category=category,
                priority=priority,
                sentiment="neutral",
                summary=ticket.subject,
                needs_human=any(w in text for w in HUMAN_WORDS),
                reasoning="keyword rules",
            ),
            model="keyword-baseline",
            attempts=1,
            tool_calls=[],
        )
