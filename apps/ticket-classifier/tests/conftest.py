import json

import pytest

from app.config import Settings
from app.schemas import TicketIn


@pytest.fixture
def settings() -> Settings:
    return Settings(
        base_url="http://test",
        api_key="test",
        model="test-model",
        timeout_seconds=5,
        max_retries=0,
        max_tool_rounds=3,
        max_validation_attempts=2,
        use_tools=True,
    )


@pytest.fixture
def ticket() -> TicketIn:
    return TicketIn(
        customer_email="ayse@example.com",
        subject="Siparişim gelmedi",
        body="ORD-1002 numaralı siparişim 9 gündür yolda, ne zaman gelir?",
    )


@pytest.fixture
def valid_json() -> str:
    return json.dumps(
        {
            "category": "shipping",
            "priority": "high",
            "sentiment": "negative",
            "summary": "Premium müşterinin siparişi 9 gündür gecikmede.",
            "needs_human": False,
            "reasoning": "Sipariş 7 günden fazla gecikmiş ve müşteri premium.",
        },
        ensure_ascii=False,
    )
