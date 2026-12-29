import httpx
import openai
from fastapi.testclient import TestClient

from app.classifier import TicketClassifier
from app.main import app, get_classifier
from tests.fakes import FakeClient, stream_response, text_response

TICKET = {
    "customer_email": "mehmet@example.com",
    "subject": "Fatura sorusu",
    "body": "Bu ayki faturamda iki kez ücret alınmış görünüyor.",
}


def _client_with(fake, settings) -> TestClient:
    app.dependency_overrides[get_classifier] = lambda: TicketClassifier(fake, settings)
    return TestClient(app)


def teardown_function():
    app.dependency_overrides.clear()


def test_classify_returns_200(settings, valid_json):
    api = _client_with(FakeClient(text_response(""), text_response(valid_json)), settings)
    response = api.post("/tickets/classify", json=TICKET)
    assert response.status_code == 200
    assert response.json()["classification"]["category"] == "shipping"


def test_invalid_ticket_is_rejected_before_calling_model(settings):
    fake = FakeClient()
    api = _client_with(fake, settings)
    response = api.post("/tickets/classify", json={**TICKET, "customer_email": "not-an-email"})
    assert response.status_code == 422
    assert fake.requests == []


def test_model_down_returns_503(settings):
    request = httpx.Request("POST", "http://test")
    api = _client_with(FakeClient(openai.APIConnectionError(request=request)), settings)
    response = api.post("/tickets/classify", json=TICKET)
    assert response.status_code == 503
    assert response.headers["Retry-After"] == "10"


def test_invalid_model_output_returns_502(settings):
    api = _client_with(FakeClient(text_response(""), text_response("x"), text_response("y")), settings)
    assert api.post("/tickets/classify", json=TICKET).status_code == 502


def test_stream_reply_sends_events(settings):
    api = _client_with(FakeClient(stream_response("Merhaba", "!")), settings)
    response = api.post("/tickets/reply/stream", json=TICKET)
    assert response.headers["content-type"].startswith("text/event-stream")
    assert 'data: {"delta": "Merhaba"}' in response.text
    assert "event: done" in response.text
