import json

import httpx
import openai
import pytest

from app.classifier import (
    ClassificationError,
    LLMRequestError,
    LLMUnavailableError,
    TicketClassifier,
    extract_json,
)
from tests.fakes import FakeClient, stream_response, text_response, tool_response


def test_classifies_without_tools(settings, ticket, valid_json):
    client = FakeClient(text_response(""), text_response(valid_json))
    result = TicketClassifier(client, settings).classify(ticket)

    assert result.classification.category == "shipping"
    assert result.attempts == 1
    assert result.tool_calls == []


def test_reports_the_model_that_answered(settings, ticket, valid_json):
    client = FakeClient(text_response(""), text_response(valid_json, model="meta-llama-3-8b-instruct"))
    result = TicketClassifier(client, settings).classify(ticket)

    assert settings.model == "test-model"
    assert result.model == "meta-llama-3-8b-instruct"


def test_sends_schema_as_response_format(settings, ticket, valid_json):
    client = FakeClient(text_response(""), text_response(valid_json))
    TicketClassifier(client, settings).classify(ticket)

    output_request = client.requests[-1]
    assert output_request["response_format"]["type"] == "json_schema"
    assert output_request["temperature"] == 0
    assert "tools" not in output_request


def test_tool_results_are_sent_back_to_model(settings, ticket, valid_json):
    client = FakeClient(
        tool_response(("get_customer", {"email": "ayse@example.com"}),
                      ("get_order_status", {"order_id": "ORD-1002"})),
        text_response(""),
        text_response(valid_json),
    )
    result = TicketClassifier(client, settings).classify(ticket)

    assert result.tool_calls == ["get_customer", "get_order_status"]
    tool_messages = [m for m in client.requests[1]["messages"] if m["role"] == "tool"]
    assert json.loads(tool_messages[0]["content"])["tier"] == "premium"
    assert json.loads(tool_messages[1]["content"])["status"] == "delayed"


def test_tool_loop_is_bounded(settings, ticket, valid_json):
    looping = tool_response(("get_customer", {"email": "ayse@example.com"}))
    client = FakeClient(looping, looping, looping, text_response(valid_json))
    result = TicketClassifier(client, settings).classify(ticket)

    assert len(result.tool_calls) == settings.max_tool_rounds


def test_invalid_output_is_repaired_with_feedback(settings, ticket, valid_json):
    invalid = json.dumps({"category": "refund", "priority": "high"})
    client = FakeClient(text_response(""), text_response(invalid), text_response(valid_json))
    result = TicketClassifier(client, settings).classify(ticket)

    assert result.attempts == 2
    feedback = client.requests[-1]["messages"][-1]["content"]
    assert "did not match the schema" in feedback


def test_gives_up_after_max_attempts(settings, ticket):
    client = FakeClient(text_response(""), text_response("not json"), text_response("{}"))
    with pytest.raises(ClassificationError):
        TicketClassifier(client, settings).classify(ticket)


def test_extract_json_strips_code_fences(valid_json):
    assert extract_json(f"```json\n{valid_json}\n```") == valid_json


def test_timeout_maps_to_unavailable(settings, ticket):
    request = httpx.Request("POST", "http://test")
    client = FakeClient(openai.APITimeoutError(request=request))
    with pytest.raises(LLMUnavailableError):
        TicketClassifier(client, settings).classify(ticket)


def test_bad_request_maps_to_request_error(settings, ticket):
    request = httpx.Request("POST", "http://test")
    response = httpx.Response(400, request=request)
    client = FakeClient(openai.BadRequestError("tools not supported", response=response, body=None))
    with pytest.raises(LLMRequestError):
        TicketClassifier(client, settings).classify(ticket)


def test_stream_reply_yields_deltas(settings, ticket):
    client = FakeClient(stream_response("Merhaba ", "Ayşe Hanım"))
    parts = list(TicketClassifier(client, settings).stream_reply(ticket))
    assert "".join(parts) == "Merhaba Ayşe Hanım"
