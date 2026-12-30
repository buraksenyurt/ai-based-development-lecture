"""Request and response models.

TicketClassification is the contract between the API and the model. Its JSON
Schema is sent to the model as the structured output format, and the model's
answer is validated against the same class. Literal types (not Enum) keep the
generated schema flat, without $defs/$ref, which small local models and
grammar-based decoders handle more reliably.
"""

from typing import Literal

from pydantic import BaseModel, ConfigDict, Field

Category = Literal["billing", "technical", "account", "shipping", "other"]
Priority = Literal["low", "medium", "high", "urgent"]
Sentiment = Literal["positive", "neutral", "negative"]


class TicketIn(BaseModel):
    customer_email: str = Field(pattern=r"^[^@\s]+@[^@\s]+\.[^@\s]+$", max_length=254)
    subject: str = Field(min_length=3, max_length=200)
    body: str = Field(min_length=10, max_length=5000)


class TicketClassification(BaseModel):
    model_config = ConfigDict(extra="forbid")

    category: Category
    priority: Priority
    sentiment: Sentiment
    summary: str = Field(min_length=1, max_length=300)
    needs_human: bool
    reasoning: str = Field(min_length=1, max_length=500)


class ClassificationResult(BaseModel):
    classification: TicketClassification
    model: str
    attempts: int
    tool_calls: list[str]


def classification_response_format() -> dict:
    """OpenAI-style response_format for structured output."""
    return {
        "type": "json_schema",
        "json_schema": {
            "name": "ticket_classification",
            "strict": True,
            "schema": TicketClassification.model_json_schema(),
        },
    }
