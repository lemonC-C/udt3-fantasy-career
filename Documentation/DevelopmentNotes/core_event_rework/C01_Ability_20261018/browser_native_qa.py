"""Two native UI input paths, one USE and one SKIP, without Unity access."""
from pathlib import Path
import hashlib
import json
import os
import sys

sys.dont_write_bytecode = True
sys.stdout.reconfigure(encoding="utf-8")
ROOT = Path(__file__).resolve().parent
sys.path.insert(0, r"N:\개인\0게임개발\UDT3\Resonance_F_v0_2\20261007\qa-deps")
os.environ["TMP"] = os.environ["TEMP"] = str(ROOT)
from playwright.sync_api import sync_playwright


def main():
    contract = json.loads((ROOT / "comparison_contract.json").read_text(encoding="utf-8-sig"))
    pacing = json.loads((ROOT.parent / "C01_Pacing_20261018" / "presentation_candidate.json").read_text(encoding="utf-8-sig"))
    groups = {g["id"]: g for g in pacing["presentationGroups"]}
    checks, runs, errors = [], [], []
    html_hash = hashlib.sha256((ROOT / "index.html").read_bytes()).hexdigest()

    def check(value, label, detail=None):
        item = {"check": label, "pass": bool(value)}
        if detail is not None:
            item["detail"] = detail
        checks.append(item)

    with sync_playwright() as pw:
        browser = pw.chromium.launch(executable_path="C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe",
                                     headless=True, args=["--disable-background-networking", "--no-first-run"])
        page = browser.new_page(viewport={"width": 1280, "height": 720})
        page.on("pageerror", lambda error: errors.append(str(error)))
        page.goto((ROOT / "index.html").as_uri())
        page.wait_for_function("window.C01_ABILITY_TEST")
        page.set_default_timeout(10000)
        state = lambda: page.evaluate("window.C01_ABILITY_TEST.state()")
        for decision in ["USE", "SKIP"]:
            scenario = next(s for s in contract["scenarios"] if s["id"] == "DIRECT_C01_A_J_DEEP_ASK_" + decision)
            page.locator("details.review-meta > summary").click()
            page.locator("#path-select").select_option(scenario["id"])
            page.locator("details.review-meta > summary").click()
            page.locator("h1").click()
            page.keyboard.press("Space")
            check(state()["readCount"] == 1, decision + ": native route selector and Space work")
            actions, undone, offers = [], False, 0
            for _ in range(45):
                before = state()
                phase = before["phase"]
                if phase == "complete":
                    break
                if phase == "responsibility":
                    page.locator("#choice-grid button").filter(has_text="막힌 물길을 뚫는다").click()
                    action = "native responsibility button A"
                elif phase == "method":
                    page.locator("#choice-grid button").filter(has_text="풀 순서를 정해 차례로 손본다").click()
                    action = "native method button J"
                elif phase == "ability":
                    offers += 1
                    check(before["ledger"]["actualDepth"] is None and before["ledger"]["jobObservations"] == 1,
                          decision + ": offer follows base evidence before mastery fact")
                    page.locator("#choice-grid button.ability-" + decision.lower()).click()
                    action = "native ability button " + decision
                    check(state()["ledger"]["actualDepth"] is None and state()["ledger"]["actualActions"] == [],
                          decision + ": ability button records no completed mastery")
                elif phase == "reading":
                    page.locator("#stage").click(position={"x": 18, "y": 18})
                    action = "native stage click"
                else:
                    check(False, decision + ": recognized native phase", phase)
                    break
                after = state()
                if phase == "reading" and groups[before["groupId"]]["phase"] == "outcome" and not undone:
                    check(after["ledger"]["actualDepth"] == scenario["expectedDepth"],
                          decision + ": physical outcome confirmed before mastery fact")
                    page.locator("#previous").click()
                    restored = state()
                    check(restored == before and restored["ledger"]["actualDepth"] is None,
                          decision + ": native previous restores pre-outcome evidence")
                    page.locator("#stage").click(position={"x": 18, "y": 18})
                    check(state() == after, decision + ": native replay gives identical single observation")
                    undone = True
                check(after["readCount"] == before["readCount"] + int(phase == "reading"),
                      decision + ": native input preserves reading count")
                actions.append({"before": before["phase"], "groupId": before["groupId"], "action": action,
                                "after": after["phase"], "actualDepth": after["ledger"]["actualDepth"]})
            final = state()
            check(final["phase"] == "complete" and final["routeId"] == scenario["expectedSourceRoute"]
                  and final["ledger"]["actualDepth"] == scenario["expectedDepth"], decision + ": native path completes expected result")
            check(offers == 1 and final["choiceCount"] == 3 and final["ledger"]["jobObservations"] == 1
                  and final["ledger"]["styleObservations"] == 1, decision + ": one ability choice and one job/style observation")
            check(all(final["ledger"][k] == 0 for k in ["gold", "xp", "trust", "cards"]), decision + ": no native preview rewards")
            page.locator("#callback-end").click()
            callback = state()
            check(callback["phase"] == "callback" and callback["ledger"] == final["ledger"],
                  decision + ": native callback button shows non-mutating memory preview")
            page.locator("#stage").click(position={"x": 18, "y": 18})
            check(state()["phase"] == "complete", decision + ": native callback returns to result")
            runs.append({"scenario": scenario, "actions": actions, "finalState": final, "callbackState": callback})
            print("NATIVE: " + decision + " complete", flush=True)
        check(not errors, "no native input JavaScript errors", errors)
        browser.close()
    report = {"status": "PASS" if all(c["pass"] for c in checks) else "FAIL", "htmlSha256": html_hash,
              "checks": checks, "runs": runs, "scope": "Native dropdown/Space/role/method/USE/SKIP/stage/previous/callback inputs in standalone HTML only."}
    path = ROOT / "browser_native_verification.json"
    path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    failures = [c for c in checks if not c["pass"]]
    print(json.dumps({"status": report["status"], "checks": len(checks), "failures": failures, "report": str(path)}, ensure_ascii=False))
    return 0 if not failures else 1


if __name__ == "__main__":
    raise SystemExit(main())
