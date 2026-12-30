"""HTTP API for support ticket classification.

Run:  uvicorn app.main:app --reload
Docs: http://127.0.0.1:8000/docs
"""

import json
from functools import lru_cache

from fastapi import Depends, FastAPI, HTTPException
from fastapi.responses import StreamingResponse

from .classifier import (
    ClassificationError,
    LLMRequestError,
    LLMUnavailableError,
    TicketClassifier,
    build_client,
)
from .config import load_settings
from .schemas import ClassificationResult, TicketIn

app = FastAPI(title="Ticket Classifier", version="1.0.0")


@lru_cache
def get_classifier() -> TicketClassifier:
    settings = load_settings()
    return TicketClassifier(build_client(settings), settings)


@app.get("/health")
def health() -> dict:
    return {"status": "ok"}


@app.post("/tickets/classify", response_model=ClassificationResult)
def classify(ticket: TicketIn, classifier: TicketClassifier = Depends(get_classifier)):
    try:
        return classifier.classify(ticket)
    except LLMUnavailableError:
        raise HTTPException(
            status_code=503,
            detail="Language model is unavailable. Try again later.",
            headers={"Retry-After": "10"},
        )
    except LLMRequestError as exc:
        raise HTTPException(status_code=502, detail=f"Model request rejected: {exc}")
    except ClassificationError:
        raise HTTPException(
            status_code=502, detail="Model did not return a valid classification."
        )


@app.post("/tickets/reply/stream")
def stream_reply(ticket: TicketIn, classifier: TicketClassifier = Depends(get_classifier)):
    """Streams a draft reply as Server-Sent Events.

    Once streaming has started the HTTP status is already 200, so errors are
    reported as an `error` event instead of a status code.
    """

    def events():
        try:
            for delta in classifier.stream_reply(ticket):
                yield f"data: {json.dumps({'delta': delta}, ensure_ascii=False)}\n\n"
            yield "event: done\ndata: {}\n\n"
        except (LLMUnavailableError, LLMRequestError) as exc:
            yield f"event: error\ndata: {json.dumps({'error': str(exc)})}\n\n"

    return StreamingResponse(events(), media_type="text/event-stream")
