"""Runtime settings read from environment variables.

The defaults point to LM Studio. Any OpenAI-compatible endpoint works:
  - LM Studio : http://127.0.0.1:1234/v1
  - Ollama    : http://localhost:11434/v1
  - OpenAI    : https://api.openai.com/v1  (needs a real LLM_API_KEY)
"""

import os
from dataclasses import dataclass


@dataclass(frozen=True)
class Settings:
    base_url: str
    api_key: str
    model: str
    timeout_seconds: float
    max_retries: int
    max_tool_rounds: int
    max_validation_attempts: int
    use_tools: bool


def load_settings() -> Settings:
    return Settings(
        base_url=os.getenv("LLM_BASE_URL", "http://127.0.0.1:1234/v1"),
        api_key=os.getenv("LLM_API_KEY", "lm-studio"),
        model=os.getenv("LLM_MODEL", "qwen2.5-7b-instruct"),
        timeout_seconds=float(os.getenv("LLM_TIMEOUT_SECONDS", "60")),
        max_retries=int(os.getenv("LLM_MAX_RETRIES", "2")),
        max_tool_rounds=int(os.getenv("LLM_MAX_TOOL_ROUNDS", "3")),
        max_validation_attempts=int(os.getenv("LLM_MAX_VALIDATION_ATTEMPTS", "2")),
        use_tools=os.getenv("LLM_USE_TOOLS", "true").lower() in ("1", "true", "yes"),
    )
