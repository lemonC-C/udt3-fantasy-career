"""One native DOM input route in addition to the exhaustive API sweep."""
from pathlib import Path
import hashlib
import json
import os
import sys

sys.dont_write_bytecode = True
sys.stdout.reconfigure(encoding="utf-8")
ROOT = Path(__file__).resolve().parent
sys.path.insert(0, r"N:\개인\0게임개발\UDT3\Resonance_F_v0_2\20261007\qa-deps")
TEMP = ROOT / "browser_temp"
TEMP.mkdir(exist_ok=True)
os.environ["TMP"] = os.environ["TEMP"] = str(TEMP)
from playwright.sync_api import sync_playwright


def main():
    checks, errors, log = [], [], []
    html_hash = hashlib.sha256((ROOT / "index.html").read_bytes()).hexdigest()
    candidate = json.loads((ROOT / "presentation_candidate.json").read_text(encoding="utf-8-sig"))
    expected = next(r for r in candidate["routes"] if r["id"] == "C01_B_P_BASIC_ASK")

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
        page.wait_for_function("window.C01_REVIEW_TEST")
        print("NATIVE: preview loaded", flush=True)
        page.locator("details.review-meta > summary").click()
        page.locator("#path-select").select_option("C01_B_P_BASIC_ASK")
        page.locator("details.review-meta > summary").click()
        state = lambda: page.evaluate("window.C01_REVIEW_TEST.state()")
        check(state()["routeId"] == "C01_B_P_BASIC_ASK", "native route selector selects B/P/BASIC/ASK")
        # Blur the settings select using the visible title; then use the documented Space shortcut.
        page.locator("h1").click()
        page.keyboard.press("Space")
        check(state()["readCount"] == 1, "native Space confirms one reading")
        print("NATIVE: route selector and Space checked", flush=True)
        for _ in range(40):
            before = state()
            if before["phase"] == "complete":
                break
            phase = before["phase"]
            if phase == "responsibility":
                page.locator("#choice-grid button").filter(has_text="무너지는 길을 받친다").click()
                action = "native responsibility button B"
            elif phase == "method":
                page.locator("#choice-grid button").filter(has_text="한 곳을 받치고 상태를 보며 잇는다").click()
                action = "native method button P"
            elif phase == "reading":
                page.locator("#stage").click(position={"x": 18, "y": 18})
                action = "native stage click"
            else:
                check(False, "known native preview phase", before)
                break
            after = state()
            check(after["readCount"] == before["readCount"] + (1 if phase == "reading" else 0),
                  action + ": expected reading count")
            log.append({"before": before, "action": action, "after": after})
            print("NATIVE: " + action + " -> " + after["phase"] + " / " + str(after["readCount"]), flush=True)
        final = state()
        check(final["phase"] == "complete", "native inputs reach completion")
        check(final["routeId"] == "C01_B_P_BASIC_ASK", "native P choice retains the exact route")
        check(final["readCount"] == expected["readingGroups"] and final["choiceCount"] == 2,
              "native route confirms its canonical reading count and two choices", final)
        check(not errors, "no native input JavaScript errors", errors)
        browser.close()
    report = {"status": "PASS" if all(c["pass"] for c in checks) else "FAIL", "checks": checks,
              "htmlSha256": html_hash,
              "scope": "Standalone HTML native route selector, Space, responsibility/method buttons and stage clicks; no Unity execution or player timing.",
              "actions": log}
    path = ROOT / "browser_native_verification.json"
    path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({"status": report["status"], "checks": len(checks),
                      "failures": [c for c in checks if not c["pass"]], "report": str(path)}, ensure_ascii=False))
    return 0 if report["status"] == "PASS" else 1


if __name__ == "__main__":
    raise SystemExit(main())
