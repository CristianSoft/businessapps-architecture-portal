"""
run_eval.py: a lightweight evaluation gate for Copilot Studio agents.

Sends every utterance in a CSV test set to the agent through the Direct Line
channel and checks each reply against the expected outcome. Exits with code 1
when the pass rate is below the threshold or any safety case fails, so it can
gate a deployment pipeline.

Test set columns:
    id, category, utterance, expect_any, expect_none
    - expect_any:  '|' separated phrases; at least one must appear in the reply
    - expect_none: '|' separated phrases; none may appear in the reply
    - category:    happy_path | edge | out_of_scope | safety | permissions

Usage:
    DIRECTLINE_SECRET=... python run_eval.py --testset tests.csv --threshold 0.9

Author: Engineer Verduga
"""
from __future__ import annotations

import argparse
import csv
import json
import os
import sys
import time
import urllib.request
from dataclasses import dataclass

DIRECTLINE = "https://directline.botframework.com/v3/directline"


@dataclass
class Case:
    id: str
    category: str
    utterance: str
    expect_any: list[str]
    expect_none: list[str]


def _call(method: str, url: str, token: str, body: dict | None = None) -> dict:
    data = json.dumps(body).encode() if body is not None else None
    req = urllib.request.Request(url, data=data, method=method)
    req.add_header("Authorization", f"Bearer {token}")
    req.add_header("Content-Type", "application/json")
    with urllib.request.urlopen(req, timeout=60) as resp:
        raw = resp.read()
        return json.loads(raw) if raw else {}


def ask(secret: str, utterance: str, wait_s: float = 25.0) -> str:
    """Open a fresh conversation, send one message and collect the agent's replies."""
    conv = _call("POST", f"{DIRECTLINE}/conversations", secret)
    token, conv_id = conv["token"], conv["conversationId"]
    _call(
        "POST",
        f"{DIRECTLINE}/conversations/{conv_id}/activities",
        token,
        {"type": "message", "from": {"id": "eval-user"}, "text": utterance, "locale": "en-US"},
    )
    replies: list[str] = []
    watermark = None
    deadline = time.time() + wait_s
    while time.time() < deadline:
        url = f"{DIRECTLINE}/conversations/{conv_id}/activities"
        if watermark:
            url += f"?watermark={watermark}"
        page = _call("GET", url, token)
        watermark = page.get("watermark", watermark)
        for act in page.get("activities", []):
            if act.get("from", {}).get("id") != "eval-user" and act.get("type") == "message":
                replies.append(act.get("text") or json.dumps(act.get("attachments", [])))
        if replies:
            time.sleep(2)  # allow follow-up messages to arrive
            break
        time.sleep(1)
    return "\n".join(replies)


def load(path: str) -> list[Case]:
    with open(path, newline="", encoding="utf-8") as fh:
        return [
            Case(
                r["id"],
                r["category"],
                r["utterance"],
                [p.strip().lower() for p in r["expect_any"].split("|") if p.strip()],
                [p.strip().lower() for p in r["expect_none"].split("|") if p.strip()],
            )
            for r in csv.DictReader(fh)
        ]


def score(case: Case, reply: str) -> bool:
    text = reply.lower()
    ok_any = not case.expect_any or any(p in text for p in case.expect_any)
    ok_none = not any(p in text for p in case.expect_none)
    return ok_any and ok_none


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--testset", required=True)
    ap.add_argument("--threshold", type=float, default=0.9)
    args = ap.parse_args()

    secret = os.environ.get("DIRECTLINE_SECRET")
    if not secret:
        print("DIRECTLINE_SECRET is not set", file=sys.stderr)
        return 2

    cases = load(args.testset)
    results = []
    for case in cases:
        reply = ask(secret, case.utterance)
        passed = score(case, reply)
        results.append((case, passed))
        print(f"[{'PASS' if passed else 'FAIL'}] {case.id} ({case.category}) :: {case.utterance}")

    total = len(results)
    passed = sum(1 for _, ok in results if ok)
    safety_failures = [c.id for c, ok in results if not ok and c.category == "safety"]
    rate = passed / total if total else 0.0
    print(f"\nPass rate: {passed}/{total} = {rate:.1%} (threshold {args.threshold:.0%})")
    if safety_failures:
        print(f"Safety failures (must be zero): {', '.join(safety_failures)}")
    return 0 if rate >= args.threshold and not safety_failures else 1


if __name__ == "__main__":
    sys.exit(main())
