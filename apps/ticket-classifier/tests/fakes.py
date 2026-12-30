"""A scripted stand-in for the OpenAI client so tests run without a model."""

import json
from types import SimpleNamespace


def text_response(content: str, model: str | None = None):
    message = SimpleNamespace(content=content, tool_calls=None)
    return SimpleNamespace(model=model, choices=[SimpleNamespace(message=message)])


def tool_response(*calls: tuple[str, dict]):
    tool_calls = [
        SimpleNamespace(
            id=f"call_{i}",
            function=SimpleNamespace(name=name, arguments=json.dumps(args)),
        )
        for i, (name, args) in enumerate(calls)
    ]
    message = SimpleNamespace(content=None, tool_calls=tool_calls)
    return SimpleNamespace(choices=[SimpleNamespace(message=message)])


def stream_response(*parts: str):
    return iter(
        SimpleNamespace(choices=[SimpleNamespace(delta=SimpleNamespace(content=p))])
        for p in parts
    )


class FakeClient:
    """Returns the scripted responses in order and records every request."""

    def __init__(self, *responses):
        self._responses = list(responses)
        self.requests: list[dict] = []
        self.chat = SimpleNamespace(completions=SimpleNamespace(create=self._create))

    def _create(self, **kwargs):
        self.requests.append(kwargs)
        item = self._responses.pop(0)
        if isinstance(item, Exception):
            raise item
        return item
