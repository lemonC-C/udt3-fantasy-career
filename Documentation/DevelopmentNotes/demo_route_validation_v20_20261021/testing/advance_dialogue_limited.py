"""Proposal for the sole owned-GUI input operator; not executed by its author.

Default mode prints one read-only plan. --dispatch explicitly enables the existing
route_client pointer transport. Stop the other driver before using this file.
No gameplay API, clock, state, RNG, save, guide tag, or production setting is written.
"""
from __future__ import annotations

import argparse
import json
import time


def visible_buttons(s):
    return [b for b in s.get("buttons", []) if b.get("visible") and
            b.get("interactable") and b.get("alpha", 1) >= .99]


def plan_step(s, scope, x, y, allow_result_next=False):
    """Pure decision from the already published GUI status; performs no I/O."""
    def stop(reason):
        return {"kind": "stop", "reason": reason}

    def wait(reason):
        return {"kind": "wait", "reason": reason}

    if not s.get("playing"):
        return stop("Play is no longer active.")
    game_errors=[e for e in s.get("errors",[]) if e != "The process cannot access the file because it is being used by another process."]
    # Known IPC Tick status/result-file sharing collision, separately retained in status and report; no matching production log/save failure.
    if game_errors or s.get("saveBlocked"):
        return stop("Game error or save block; operator review is required.")
    if s.get("flowScreen") != "Life":
        return stop("The helper never crosses a scene boundary.")
    if s.get("pendingCommand"):
        return wait("Another IPC command is pending; send nothing.")
    if s.get("compiling") or not s.get("viewportMatches"):
        return wait("Compilation or viewport is not ready.")
    if not s.get("ownsForeground") or not s.get("applicationFocused"):
        return stop("The owned GUI lost foreground. Do not focus another window automatically.")
    if s.get("shouldPresentTrustNotice"):
        return stop("Affinity/quest notice boundary; do not acknowledge it automatically.")

    buttons = visible_buttons(s)
    node = s.get("chiefNode") or ""
    if node == "FIRST" or node.startswith("SECOND"):
        return stop("An onboarding choice needs an explicit operator selection.")
    # Dialogue scenes have the ordinary menu button, not a dialogue-next Button.
    # Other active text Buttons can be choices, a shop, a confirmation, or results.
    extras = [b for b in buttons if (b.get("text") or "").strip() not in
              ("", "메뉴", "다음", "계속하기")]
    if extras:
        return stop("Choice/shop/other UI boundary: " +
                    " | ".join((b.get("text") or b.get("name") or "") for b in extras))
    if s.get("hostTransitioning"):
        return wait("Wait for the existing transition; do not change its duration.")

    in_chief = bool(s.get("chiefOnboardingPending"))
    in_visit = bool(s.get("hostVisitPresentation"))
    if scope == "chief" and not in_chief:
        return stop("Onboarding dialogue ended. Leave its notice/guide to the operator.")
    if scope == "visit" and not in_visit:
        if allow_result_next and s.get("hostScreen") == "Results":
            candidates = [b for b in buttons if (b.get("text") or "").strip() == "다음"]
            if len(candidates) == 1:
                return {"kind": "click", "target": candidates[0]["path"],
                        "reason": "Explicitly allowed actual intermediate result-next Button."}
            if any((b.get("text") or "").strip() == "계속하기" for b in buttons):
                return stop("Final result boundary; never continue to calendar/Core automatically.")
            return wait("Waiting for the actual result-next Button to become interactable.")
        return stop("Visit dialogue ended. Review the result before any further input.")
    if not s.get("dialogueInteractionReady"):
        return wait("The production dialogue guard is not ready.")

    # A CommonDialoguePlayback child is itself a PrologueScreenView. Its published
    # fields describe the actual edited page/reading; the legacy host timer does not.
    authored = int(s.get("prologuePage", -1)) >= 0
    if authored and s.get("prologueTransitioning"):
        return wait("The authored page is still transitioning.")
    if not authored and not s.get("fullDialogueText"):
        return wait("No live line is available; allow omitted lines to advance normally.")
    complete = s.get("prologueComplete") if authored else s.get("dialogueTextComplete")
    if not (0 <= x < s.get("width", 0) and 0 <= y < s.get("height", 0)):
        return stop("The operator-supplied, visually verified coordinate is outside the viewport.")
    # Avoid pressing a native button while also releasing a raw dialogue pointer.
    for b in buttons:
        r = b.get("screenRect") or {}
        if (r.get("x", -1) <= x < r.get("x", -1) + r.get("width", 0) and
                r.get("y", -1) <= y < r.get("y", -1) + r.get("height", 0)):
            return stop("The chosen dialogue point is covered by a native Button.")
    return {"kind": "mouse-click", "x": x, "y": y,
            "holdSeconds": .14 if complete else 1.0,
            "reason": "Ready next press" if complete else "Existing user hold-to-reveal input",
            "authored": authored,
            "page": [s.get("prologuePage"), s.get("prologueReading")],
            "line": [node, s.get("chiefLine"), s.get("dialogueSnapshot")]}


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("route", choices=("visit", "train"))
    p.add_argument("--scope", choices=("chief", "visit"), required=True)
    p.add_argument("--x", type=float, required=True, help="Previously verified render coordinate")
    p.add_argument("--y", type=float, required=True)
    p.add_argument("--dispatch", action="store_true", help="Sole input operator only; default is read-only")
    p.add_argument("--allow-result-next", action="store_true", help="Opt in to intermediate result-next clicks")
    p.add_argument("--seconds", type=float, default=120)
    p.add_argument("--max-inputs", type=int, default=100)
    a = p.parse_args()
    # route_client is the existing, inspected transport. It logs every command,
    # result and status under validation/native_ui. No new IPC action is added.
    from route_client import status, send
    s = status(a.route)
    expected = "D:/Temp/UDT3TrustQuestAudit_20261020"
    if (s.get("project") or "").replace("\\", "/").rstrip("/").lower() != expected.lower():
        raise RuntimeError("Refusing to use a GUI outside the owned clone.")
    if s.get("company") != "UDT3_AutomatedAudit" or not (s.get("product") or "").startswith("DemoRouteV20_" + a.route):
        raise RuntimeError("Refusing an unrelated GUI/product namespace.")
    if not a.dispatch:
        print(json.dumps(plan_step(s, a.scope, a.x, a.y, a.allow_result_next), ensure_ascii=False))
        return

    deadline = time.monotonic() + min(max(a.seconds, 1), 600)
    count = 0
    after_frame = -1
    last_reason = None
    while time.monotonic() < deadline and count < a.max_inputs:
        s = status(a.route)
        # Wait for a new observed frame after each completed IPC result. Never
        # replace a pending command or repeat an ambiguous timed-out command.
        if s.get("frame", -1) <= after_frame:
            time.sleep(.15)
            continue
        step = plan_step(s, a.scope, a.x, a.y, a.allow_result_next)
        if step["reason"] != last_reason:
            print(json.dumps(step, ensure_ascii=False), flush=True)
            last_reason = step["reason"]
        if step["kind"] == "stop":
            return
        if step["kind"] == "wait":
            time.sleep(.2)
            continue
        # Save/error/choice/notice checks are repeated immediately before send.
        fresh = status(a.route)
        check = plan_step(fresh, a.scope, a.x, a.y, a.allow_result_next)
        if check["kind"] != step["kind"] or check.get("target") != step.get("target") or check.get("line") != step.get("line") or check.get("page") != step.get("page"):
            time.sleep(.15)
            continue
        if step["kind"] == "click":
            result = send(a.route, "click", target=step["target"])
        else:
            result = send(a.route, "mouse-click", x=a.x, y=a.y, holdSeconds=step["holdSeconds"])
        count += 1
        after_frame = max(fresh.get("frame", -1), result.get("frame", -1)) + 1
        time.sleep(.15)
    print("Stopped at the bounded input/time limit. Input dispatch is not a gameplay PASS.", flush=True)


if __name__ == "__main__":
    main()
