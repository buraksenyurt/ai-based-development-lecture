import json

from app.tools import execute_tool


def test_known_customer():
    assert json.loads(execute_tool("get_customer", '{"email": "AYSE@example.com"}'))["tier"] == "premium"


def test_unknown_tool_returns_error_instead_of_raising():
    assert json.loads(execute_tool("delete_customer", "{}"))["error"] == "unknown_tool"


def test_malformed_arguments_return_error():
    assert json.loads(execute_tool("get_customer", "{not json"))["error"] == "invalid_arguments"
    assert json.loads(execute_tool("get_customer", "{}"))["error"] == "invalid_arguments"


def test_order_id_is_validated():
    assert json.loads(execute_tool("get_order_status", '{"order_id": "1; DROP TABLE"}'))["error"] == "invalid_order_id"
