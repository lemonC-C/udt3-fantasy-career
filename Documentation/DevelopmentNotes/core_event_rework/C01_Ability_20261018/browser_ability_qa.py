"""Read-only browser validation of the C01 optional-ability comparison."""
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


def load(path):
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def main():
    contract = load(ROOT / "comparison_contract.json")
    pacing = load(ROOT.parent / "C01_Pacing_20261018" / "presentation_candidate.json")
    source = load(ROOT.parent / "G1_20261017" / "C01_review_draft.json")
    groups = {g["id"]: g for g in pacing["presentationGroups"]}
    routes = {r["id"]: r for r in pacing["routes"]}
    source_routes = {r["id"]: r for r in source["full_scene_routes"]}
    first_ids = set(source["route_contract"]["first_performance_beats"].values())
    outcome_ids = {b for g in pacing["presentationGroups"] if g["phase"] == "outcome" for b in g["sourceBeats"]}
    html_hash = hashlib.sha256((ROOT / "index.html").read_bytes()).hexdigest()
    source_hash = hashlib.sha256((ROOT.parent / "G1_20261017" / "C01_review_draft.json").read_bytes()).hexdigest()
    checks, runs, errors, screenshots, captions = [], [], [], [], {}
    shot_dir = ROOT / "screenshots"
    shot_dir.mkdir(exist_ok=True)

    def check(value, label, detail=None):
        item = {"check": label, "pass": bool(value)}
        if detail is not None:
            item["detail"] = detail
        checks.append(item)

    check(len(contract["scenarios"]) == 68, "comparison contract has exactly 68 scenarios")
    check(source_hash == contract["source"]["sha256"], "approved G1 source hash unchanged")

    with sync_playwright() as pw:
        browser = pw.chromium.launch(executable_path="C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe",
                                     headless=True, args=["--disable-background-networking", "--no-first-run"])
        page = browser.new_page(viewport={"width": 1920, "height": 1080}, device_scale_factor=1)
        page.on("pageerror", lambda error: errors.append(str(error)))
        page.goto((ROOT / "index.html").as_uri())
        page.wait_for_function("window.C01_ABILITY_TEST")
        page.set_default_timeout(10000)
        state = lambda: page.evaluate("window.C01_ABILITY_TEST.state()")
        check(page.evaluate("window.C01_ABILITY_TEST.scenarios()") == contract["scenarios"],
              "browser scenario registry equals comparison contract")
        name = page.locator("#player-name").input_value()

        def resolved(fragment):
            return {**fragment, "text": fragment["text"].replace("[PLAYER_NAME]", name)}

        def layout(label):
            result = page.evaluate("""() => ({
              horizontal: document.documentElement.scrollWidth > innerWidth + 1,
              clipped: [...document.querySelectorAll('[data-check-fit]')].filter(el =>
                el.offsetParent !== null && (el.scrollWidth > el.clientWidth+1 || el.scrollHeight > el.clientHeight+1)
              ).map(el => ({id:el.id, text:el.innerText, client:[el.clientWidth,el.clientHeight], scroll:[el.scrollWidth,el.scrollHeight]})),
              outside: [...document.querySelectorAll('#previous,#counter,details.review-meta > summary')].filter(el => {
                let r=el.getBoundingClientRect();return r.left < -1 || r.top < -1 || r.right > innerWidth+1 || r.bottom > innerHeight+1;
              }).map(el => ({id:el.id,text:el.innerText,rect:el.getBoundingClientRect().toJSON()}))
            })""")
            check(not result["horizontal"], label + ": no horizontal overflow")
            check(not result["clipped"], label + ": marked narrative/dialogue/choices fit", result["clipped"])
            check(not result["outside"], label + ": footer controls fit viewport", result["outside"])

        def capture(filename, scenario, current):
            path = shot_dir / filename
            page.screenshot(path=str(path), full_page=False)
            screenshots.append({"path": str(path), "scenarioId": scenario["id"], "phase": current["phase"],
                                "groupId": current["groupId"], "readCount": current["readCount"]})

        def inspect_ledger(current, label):
            ledger = current["ledger"]
            confirmed = set(ledger["sourceBeatsConfirmed"])
            expected_base = bool(confirmed & first_ids)
            check(ledger["baseCompleted"] == expected_base and ledger["jobObservations"] == int(expected_base)
                  and ledger["styleObservations"] == int(expected_base), label + ": first actual performance gives one job/style observation")
            expected_name = current["config"]["nameVariant"] == "KNOWN" or "NAME_A02" in confirmed
            check(ledger["coachmanNameKnown"] == expected_name, label + ": name knowledge follows initial state or actual introduction")
            check(all(ledger[k] == 0 for k in ["gold", "xp", "trust", "cards"]), label + ": no reward grants")
            check(not ledger["callbackConsumed"], label + ": callback preview has not consumed a real encounter")
            if not (confirmed & outcome_ids):
                check(ledger["actualDepth"] is None and ledger["actualMastery"] is None and ledger["actualActions"] == []
                      and current["actualSourceRoute"] is None, label + ": no mastery fact before outcome confirmation")
            else:
                expected = source_routes[current["routeId"]]["record_on_scene_completion"]
                mastery = "NONE" if expected["actual_depth"] == "BASE" else expected["actual_depth"]
                check(ledger["actualDepth"] == expected["actual_depth"] and ledger["actualMastery"] == mastery
                      and ledger["actualActions"] == expected["actual_actions"]
                      and current["actualSourceRoute"] == current["routeId"], label + ": actual mastery/actions use confirmed source outcome")

        def inspect_callbacks(scenario, label, width):
            before = state()
            policy = next(p for p in pacing["callbackPolicies"]
                          if p["responsibility"] == scenario["role"] and p["actualDepth"] == scenario["expectedDepth"])
            for confirmed in [False, True]:
                query_before = state()
                preview = page.evaluate("value => window.C01_ABILITY_TEST.previewCallback(value)", confirmed)
                prefix = policy["prefixGroupByNameState"]["KNOWN_NOW" if before["ledger"]["coachmanNameKnown"] else "UNKNOWN_NOW"]
                ids = [prefix, policy["confirmedGroupId"] if confirmed else policy["unconfirmedGroupId"]]
                fragments = [resolved(f) for gid in ids for f in groups[gid]["fragments"]]
                check(preview["policyId"] == policy["id"] and preview["groupIds"] == ids
                      and preview["fragments"] == fragments and preview["actualDepth"] == scenario["expectedDepth"],
                      label + ": callback matches actual role/depth and followup confirmation " + str(confirmed))
                check(preview["previewOnly"] and not preview["consumes"] and state() == query_before,
                      label + ": callback query is non-mutating preview " + str(confirmed))
                # Existing global renderer shows the same callback data without changing real story state.
                page.evaluate("value => showCallback(value)", confirmed)
                current = state()
                expected_messages = [{"speaker": f["speaker"], "text": f["text"]} for f in fragments]
                check(current["phase"] == "callback" and current["messages"] == expected_messages,
                      label + ": callback renderer uses the same original text " + str(confirmed))
                layout(label + "/callback/" + str(confirmed))
                target = scenario["mode"] == "DIRECT" and scenario["role"] == "A" and scenario["pole"] == "J" \
                         and scenario["capacityDepth"] == "DEEP" and scenario["nameVariant"] == "ASK"
                if target and width == 1920 and scenario["decision"] == "USE" and confirmed:
                    capture("1920x1080-04-confirmed-callback.png", scenario, current)
                if target and width == 1280 and scenario["decision"] == "SKIP" and not confirmed:
                    capture("1280x720-06-skip-callback.png", scenario, current)
                page.evaluate("window.C01_ABILITY_TEST.next()")
                check(state()["ledger"] == before["ledger"] and state()["readCount"] == before["readCount"],
                      label + ": callback display adds no evidence/reward/read confirmation " + str(confirmed))

        def run(scenario, width, boundary=False):
            label = str(width) + "/" + scenario["id"]
            if boundary:
                page.evaluate("config => window.C01_ABILITY_TEST.configure(config)", scenario)
            else:
                page.evaluate("id => window.C01_ABILITY_TEST.setScenario(id)", scenario["id"])
            log, ability_count, undo_checked, chosen_method = [], 0, False, False
            check(page.evaluate("window.C01_ABILITY_TEST.previewCallback(false)") is None,
                  label + ": no callback before scene completion")
            for step in range(45):
                current = state()
                phase = current["phase"]
                inspect_ledger(current, label + "/" + str(step))
                if phase == "complete":
                    break
                check(phase in {"reading", "responsibility", "method", "ability"}, label + ": known phase", phase)
                if phase not in {"reading", "responsibility", "method", "ability"}:
                    break
                layout(label + "/" + str(step))
                group = groups[current["groupId"]]
                expected_messages = [{"speaker": f["speaker"], "text": resolved(f)["text"]} for f in group["fragments"]]
                check(current["messages"] == expected_messages, label + ": visible text/speakers reuse original group " + group["id"])
                target = not boundary and scenario["mode"] == "DIRECT" and scenario["role"] == "A" \
                         and scenario["pole"] == "J" and scenario["capacityDepth"] == "DEEP" and scenario["nameVariant"] == "ASK"
                if phase == "ability":
                    ability_count += 1
                    check(scenario["mode"] == "DIRECT" and scenario["capacityDepth"] != "BASE",
                          label + ": mastery offer appears only for eligible direct execution")
                    check(current["ledger"]["baseCompleted"] and current["ledger"]["actualDepth"] is None,
                          label + ": offer follows actual base work and precedes mastery completion")
                    styles = page.locator("#choice-grid button").evaluate_all("els=>els.map(el=>({background:getComputedStyle(el).backgroundColor,border:getComputedStyle(el).borderColor}))")
                    check(len(styles) == 2 and styles[0] == styles[1], label + ": USE/SKIP have equal visual emphasis")
                    if target and scenario["decision"] == "USE":
                        capture(f"{width}x{1080 if width == 1920 else 720}-" + ("01" if width == 1920 else "05") + "-ability.png", scenario, current)
                if target and width == 1920 and group["phase"] == "outcome":
                    capture("1920x1080-02-use-result.png" if scenario["decision"] == "USE" else "1920x1080-03-skip-result.png", scenario, current)
                if group["phase"] == "outcome" and not boundary:
                    captions[(width, scenario["mode"], scenario["role"], scenario["pole"], scenario["nameVariant"], scenario["capacityDepth"])] = page.locator(".scene-caption").inner_text()
                if phase == "reading":
                    page.evaluate("window.C01_ABILITY_TEST.next()")
                    action = "next"
                    after = state()
                    check(after["readCount"] == current["readCount"] + group["readingConfirmations"],
                          label + ": reading adds exactly one group confirmation")
                    if group["phase"] == "outcome" and not undo_checked:
                        page.evaluate("window.C01_ABILITY_TEST.previous()")
                        restored = state()
                        check(restored == current, label + ": undo restores complete pre-outcome ledger and evidence snapshot")
                        check(restored["ledger"]["actualDepth"] is None, label + ": undo removes unconfirmed mastery fact")
                        page.evaluate("window.C01_ABILITY_TEST.next()")
                        check(state() == after, label + ": replay restores identical outcome with no duplicate evidence")
                        undo_checked = True
                elif phase == "responsibility":
                    page.evaluate("role => window.C01_ABILITY_TEST.selectResponsibility(role)", scenario["role"])
                    action = "role:" + scenario["role"]
                    after = state()
                elif phase == "method":
                    page.evaluate("pole => window.C01_ABILITY_TEST.selectMethod(pole)", scenario["pole"])
                    chosen_method = True
                    action = "method:" + scenario["pole"]
                    after = state()
                else:
                    page.evaluate("decision => window.C01_ABILITY_TEST.selectAbility(decision)", scenario["decision"])
                    action = "ability:" + scenario["decision"]
                    after = state()
                    check(after["ledger"]["actualDepth"] is None and after["ledger"]["actualActions"] == [],
                          label + ": clicking USE/SKIP records intention only")
                if phase != "reading":
                    check(after["readCount"] == current["readCount"] and after["choiceCount"] == current["choiceCount"] + 1,
                          label + ": selection adds one input and zero readings")
                check(after["capacityDepth"] == scenario["capacityDepth"], label + ": input capacity is unchanged by selected actual outcome")
                log.append({"phase": phase, "groupId": current["groupId"], "action": action,
                            "readCount": after["readCount"], "choiceCount": after["choiceCount"],
                            "actualDepth": after["ledger"]["actualDepth"]})
            final = state()
            expected_route = routes[scenario["expectedSourceRoute"]]
            check(final["phase"] == "complete" and final["ledger"]["completed"], label + ": scene completes")
            check(final["routeId"] == scenario["expectedSourceRoute"] and final["actualSourceRoute"] == scenario["expectedSourceRoute"]
                  and final["ledger"]["actualDepth"] == scenario["expectedDepth"], label + ": actual outcome route matches use/skip")
            check(final["choiceCount"] == scenario["expectedChoices"] and final["readCount"] == expected_route["readingGroups"],
                  label + ": correct total reading and choice counts")
            expected_offers = int(scenario["mode"] == "DIRECT" and scenario["capacityDepth"] != "BASE")
            check(ability_count == expected_offers, label + ": exactly zero or one mastery offer", ability_count)
            check(final["abilityDecision"] == scenario["decision"], label + ": stored intent matches scenario")
            check(undo_checked and chosen_method, label + ": method selection and outcome undo exercised")
            inspect_callbacks(scenario, label, width)
            runs.append({"id": scenario["id"], "viewport": [width, 1080 if width == 1920 else 720],
                         "boundary": boundary, "abilityOffers": ability_count, "finalState": final, "actions": log})

        for width, height in [(1920, 1080), (1280, 720)]:
            page.set_viewport_size({"width": width, "height": height})
            for scenario in contract["scenarios"]:
                run(scenario, width)
            print("QA: completed 68 scenarios at " + str(width), flush=True)

        boundaries = [("A", 15, 28, "BASE"), ("A", 16, 10, "BASIC"), ("A", 27, 10, "BASIC"),
                      ("A", 28, 10, "DEEP"), ("B", 28, 15, "BASE"), ("B", 10, 16, "BASIC"),
                      ("B", 10, 28, "BASIC"), ("C", 99, 99, "BASE"), ("D", 99, 99, "BASE")]
        page.set_viewport_size({"width": 1920, "height": 1080})
        for role, craft, stamina, depth in boundaries:
            scenario = {"id": f"BOUNDARY_{role}_{craft}_{stamina}", "mode": "DIRECT", "role": role, "pole": "J",
                        "nameVariant": "ASK", "craft": craft, "stamina": stamina, "capacityDepth": depth,
                        "decision": "NOT_OFFERED" if depth == "BASE" else "USE", "expectedDepth": depth,
                        "expectedSourceRoute": f"C01_{role}_J_{depth}_ASK", "expectedChoices": 2 if depth == "BASE" else 3}
            run(scenario, 1920, True)
        for key, caption in captions.items():
            width, mode, role, pole, name_state, ceiling = key
            if mode == "AUTO":
                direct = captions.get((width, "DIRECT", role, pole, name_state, ceiling))
                check(caption == direct, f"{width}/{role}/{pole}/{name_state}/{ceiling}: same ability-cause caption in both modes")
        check(not errors, "no browser JavaScript errors", errors)
        check(len(screenshots) == 6, "six requested ability/result/callback captures", screenshots)
        check(hashlib.sha256((ROOT / "index.html").read_bytes()).hexdigest() == html_hash,
              "HTML remained unchanged throughout verification")
        browser.close()
    report = {"status": "PASS" if all(c["pass"] for c in checks) else "FAIL", "htmlSha256": html_hash,
              "sourceSha256": source_hash, "checks": checks, "runs": runs, "screenshots": screenshots,
              "browserErrors": errors,
              "scope": "Standalone HTML simulation: 68 scenarios at two sizes, nine boundary fixtures, original text/actions/name/evidence/callback checks and outcome undo. No Unity execution, safety/partial-action simulation, actual save restoration or normal growth reachability is claimed."}
    path = ROOT / "browser_verification.json"
    path.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    failures = [c for c in checks if not c["pass"]]
    print(json.dumps({"status": report["status"], "checks": len(checks), "runs": len(runs),
                      "failures": failures[:35], "failureCount": len(failures), "report": str(path)}, ensure_ascii=False))
    return 0 if not failures else 1


if __name__ == "__main__":
    raise SystemExit(main())
