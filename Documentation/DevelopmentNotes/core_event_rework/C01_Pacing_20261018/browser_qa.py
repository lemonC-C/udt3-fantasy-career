"""Exercise the standalone presentation preview with installed Edge; never opens Unity."""
from pathlib import Path
import json
import hashlib
import os
import sys

sys.dont_write_bytecode = True
sys.stdout.reconfigure(encoding="utf-8")
ROOT = Path(__file__).resolve().parent
DEPENDENCIES = Path(r"N:\개인\0게임개발\UDT3\Resonance_F_v0_2\20261007\qa-deps")
sys.path.insert(0, str(DEPENDENCIES))
TEMP = ROOT / "browser_temp"
TEMP.mkdir(exist_ok=True)
os.environ["TMP"] = os.environ["TEMP"] = str(TEMP)

from playwright.sync_api import sync_playwright


def main():
    candidate = json.loads((ROOT / "presentation_candidate.json").read_text(encoding="utf-8-sig"))
    html_hash = hashlib.sha256((ROOT / "index.html").read_bytes()).hexdigest()
    groups = {g["id"]: g for g in candidate["presentationGroups"]}
    checks, route_results, errors, requests = [], [], [], []
    screenshots = []
    shot_root = ROOT / "screenshots"
    shot_root.mkdir(exist_ok=True)

    def check(condition, label, detail=None):
        record = {"check": label, "pass": bool(condition)}
        if detail is not None:
            record["detail"] = detail
        checks.append(record)

    with sync_playwright() as playwright:
        browser = playwright.chromium.launch(
            executable_path="C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe",
            headless=True, downloads_path=str(TEMP),
            args=["--disable-background-networking", "--no-first-run", "--disable-default-apps"],
        )
        context = browser.new_context(viewport={"width": 1920, "height": 1080}, device_scale_factor=1)
        page = context.new_page()
        page.on("pageerror", lambda error: errors.append(str(error)))
        page.on("request", lambda request: requests.append(request.url))
        page.goto((ROOT / "index.html").as_uri())
        page.wait_for_function("window.C01_REVIEW_TEST && window.C01_REVIEW_TEST.state", timeout=15000)
        api = "window.C01_REVIEW_TEST"
        representative = "C01_A_J_BASE_ASK"
        shot_targets = {"OPEN_FRIEND_JOKE": "01-friends", "NAME_INTRODUCTION": "03-name"}

        for width, height in [(1920, 1080), (1280, 720)]:
            page.set_viewport_size({"width": width, "height": height})
            for route in candidate["routes"]:
                route_id = route["id"]
                page.evaluate("id => window.C01_REVIEW_TEST.setRoute(id)", route_id)
                action_log = []
                method_chosen = False
                for step in range(40):
                    state = page.evaluate(api + ".state()")
                    active_route = next((r for r in candidate["routes"] if r["id"] == state.get("routeId")), {})
                    same_context = all(active_route.get(k) == route.get(k)
                                       for k in ("responsibility", "actualDepth", "nameVariant"))
                    # Before choosing a method the preview may use the J setup projection.
                    # After confirmation it must use the exact requested J/P route.
                    check(same_context and (not method_chosen or state.get("routeId") == route_id),
                          f"{width}/{route_id}/{step}: responsibility/depth/name preserved and confirmed method matches")
                    phase = state.get("phase")
                    if phase == "complete":
                        break
                    check(phase in {"reading", "responsibility", "method"},
                          f"{width}/{route_id}/{step}: known phase", phase)
                    if phase not in {"reading", "responsibility", "method"}:
                        break
                    overflow = page.evaluate("""() => ({
                      horizontal: document.documentElement.scrollWidth > innerWidth + 1,
                      vertical: document.documentElement.scrollHeight > innerHeight + 1,
                      clipped: [...document.querySelectorAll('[data-check-fit]')].filter(el =>
                        el.offsetParent !== null && (el.scrollWidth > el.clientWidth + 1 || el.scrollHeight > el.clientHeight + 1)
                      ).map(el => ({tag: el.tagName, id: el.id, text: el.innerText, client: [el.clientWidth, el.clientHeight], scroll: [el.scrollWidth, el.scrollHeight]})),
                      outsideControls: [...document.querySelectorAll('#previous,#counter,details.review-meta > summary')]
                        .filter(el => { const r=el.getBoundingClientRect(); return r.left < -1 || r.right > innerWidth+1 || r.top < -1 || r.bottom > innerHeight+1; })
                        .map(el => ({id: el.id, text: el.innerText, rect: el.getBoundingClientRect().toJSON()}))
                    })""")
                    check(not overflow["horizontal"], f"{width}/{route_id}/{step}: no horizontal page overflow")
                    check(not overflow["clipped"], f"{width}/{route_id}/{step}: marked text areas fit", overflow["clipped"])
                    check(not overflow["outsideControls"], f"{width}/{route_id}/{step}: footer controls remain inside viewport", overflow["outsideControls"])
                    panel_index = state.get("panelIndex", -1)
                    group_id = route["presentationGroupIds"][panel_index] if 0 <= panel_index < len(route["presentationGroupIds"]) else None
                    shot_label = "02-responsibility" if phase == "responsibility" else shot_targets.get(group_id) if phase == "reading" else None
                    if route_id == representative and shot_label:
                        shot_path = shot_root / f"{width}x{height}-{shot_label}.png"
                        page.screenshot(path=str(shot_path), full_page=False)
                        screenshots.append({"path": str(shot_path), "width": width, "height": height,
                                            "routeId": route_id, "phase": phase, "groupId": group_id})
                    before_read_count = state.get("readCount")
                    if phase == "reading":
                        page.evaluate(api + ".next()")
                        action = "next"
                        after = page.evaluate(api + ".state()")
                        check(after.get("readCount") == before_read_count + 1,
                              f"{width}/{route_id}/{step}: next confirms exactly one reading")
                    elif phase == "responsibility":
                        page.evaluate("role => window.C01_REVIEW_TEST.selectResponsibility(role)", route["responsibility"])
                        action = "responsibility:" + route["responsibility"]
                        after = page.evaluate(api + ".state()")
                        check(after.get("readCount") == before_read_count,
                              f"{width}/{route_id}/{step}: responsibility selection adds no reading")
                    else:
                        page.evaluate("pole => window.C01_REVIEW_TEST.selectMethod(pole)", route["pole"])
                        method_chosen = True
                        action = "method:" + route["pole"]
                        after = page.evaluate(api + ".state()")
                        check(after.get("readCount") == before_read_count,
                              f"{width}/{route_id}/{step}: method selection adds no reading")
                    action_log.append({"phase": phase, "groupId": group_id, "action": action,
                                       "beforeReadCount": before_read_count, "afterReadCount": after.get("readCount")})
                final = page.evaluate(api + ".state()")
                check(final.get("phase") == "complete", f"{width}/{route_id}: reaches completion within 40 actions")
                check(final.get("routeId") == route_id, f"{width}/{route_id}: completes exact selected method route")
                check(final.get("readCount") == route["readingGroups"], f"{width}/{route_id}: actual API reading count matches candidate",
                      {"actual": final.get("readCount"), "expected": route["readingGroups"]})
                selection_count = sum(x["phase"] != "reading" for x in action_log)
                check(selection_count == 2, f"{width}/{route_id}: exactly two selection inputs", selection_count)
                route_results.append({"viewport": [width, height], "routeId": route_id,
                                      "finalState": final, "actions": action_log})
        check(not errors, "no browser JavaScript errors", errors)
        check(len(screenshots) == 6, "three representative 16:9 captures at both sizes", screenshots)
        browser.close()
    report = {"status": "PASS" if all(c["pass"] for c in checks) else "FAIL",
              "scope": "Standalone HTML presentation simulation only. No Unity RunState, rewards or save files are changed; no player comprehension, elapsed reading time or fun measurement.",
              "browser": "Installed Microsoft Edge through existing project-local Playwright 1.63.0",
              "htmlSha256": html_hash,
              "checks": checks, "routeRuns": route_results, "screenshots": screenshots,
              "browserErrors": errors, "requestedResources": sorted(set(requests))}
    report_path = ROOT / "browser_verification.json"
    report_path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    failures = [c for c in checks if not c["pass"]]
    print(json.dumps({"status": report["status"], "checks": len(checks), "routeRuns": len(route_results),
                      "screenshots": len(screenshots), "failures": failures, "report": str(report_path)}, ensure_ascii=False))
    return 0 if not failures else 1


if __name__ == "__main__":
    raise SystemExit(main())
