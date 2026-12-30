"""Tools the model may call while classifying a ticket.

The tools are read-only and work on in-memory sample data. This is deliberate:
the model only gets what the task needs (least privilege, see OWASP LLM03
Excessive Agency in chapter 19). Arguments produced by the model are treated as
untrusted input and validated before use.
"""

import json
import re

CUSTOMERS = {
    "ayse@example.com": {"name": "Ayşe Yılmaz", "tier": "premium", "open_tickets": 2},
    "mehmet@example.com": {"name": "Mehmet Demir", "tier": "standard", "open_tickets": 0},
    "zeynep@example.com": {"name": "Zeynep Kaya", "tier": "enterprise", "open_tickets": 5},
}

ORDERS = {
    "ORD-1001": {"status": "shipped", "carrier": "Kargo A", "days_in_transit": 2},
    "ORD-1002": {"status": "delayed", "carrier": "Kargo B", "days_in_transit": 9},
    "ORD-1003": {"status": "delivered", "carrier": "Kargo A", "days_in_transit": 3},
}

ORDER_ID_PATTERN = re.compile(r"^ORD-\d{4}$")

TOOLS = [
    {
        "type": "function",
        "function": {
            "name": "get_customer",
            "description": "Returns the customer's tier (standard, premium, enterprise) and number of open tickets.",
            "parameters": {
                "type": "object",
                "properties": {
                    "email": {"type": "string", "description": "Customer e-mail address"}
                },
                "required": ["email"],
                "additionalProperties": False,
            },
        },
    },
    {
        "type": "function",
        "function": {
            "name": "get_order_status",
            "description": "Returns the shipping status of an order. Order ids look like ORD-1234.",
            "parameters": {
                "type": "object",
                "properties": {
                    "order_id": {"type": "string", "description": "Order id, e.g. ORD-1001"}
                },
                "required": ["order_id"],
                "additionalProperties": False,
            },
        },
    },
]


def _get_customer(email: str) -> dict:
    customer = CUSTOMERS.get(email.strip().lower())
    return customer if customer else {"error": "customer_not_found"}


def _get_order_status(order_id: str) -> dict:
    order_id = order_id.strip().upper()
    if not ORDER_ID_PATTERN.match(order_id):
        return {"error": "invalid_order_id"}
    order = ORDERS.get(order_id)
    return order if order else {"error": "order_not_found"}


_HANDLERS = {
    "get_customer": lambda args: _get_customer(str(args["email"])),
    "get_order_status": lambda args: _get_order_status(str(args["order_id"])),
}


def execute_tool(name: str, arguments_json: str) -> str:
    """Runs a tool and always returns a JSON string, even on failure.

    Errors go back to the model as data instead of crashing the request, so the
    model can recover (for example by asking for a different order id).
    """
    handler = _HANDLERS.get(name)
    if handler is None:
        return json.dumps({"error": "unknown_tool", "tool": name})
    try:
        args = json.loads(arguments_json or "{}")
        if not isinstance(args, dict):
            raise ValueError("arguments must be an object")
        return json.dumps(handler(args), ensure_ascii=False)
    except (json.JSONDecodeError, KeyError, ValueError) as exc:
        return json.dumps({"error": "invalid_arguments", "detail": str(exc)})
