"""Build a presentation-only review candidate from the preserved G1 source.

No dialogue is authored here. Every displayed fragment is copied verbatim from
the source JSON; suppressed text retains its original beat and execution gates.
"""

from __future__ import annotations

import hashlib
import json
from copy import deepcopy
from pathlib import Path


OUTPUT_DIR = Path(__file__).resolve().parent
SOURCE_PATH = OUTPUT_DIR.parent / "G1_20261017" / "C01_review_draft.json"
OUTPUT_PATH = OUTPUT_DIR / "presentation_candidate.json"


def build() -> dict:
    source_bytes = SOURCE_PATH.read_bytes()
    source = json.loads(source_bytes.decode("utf-8-sig"))
    beats: dict[str, dict] = {}
    pointers: dict[str, str] = {}

    def collect(value, pointer=""):
        if isinstance(value, dict):
            if "id" in value and "player_visible" in value:
                beat_id = value["id"]
                if beat_id in beats:
                    raise ValueError(f"Duplicate canonical beat: {beat_id}")
                beats[beat_id] = value
                pointers[beat_id] = pointer
            for key, child in value.items():
                # The expanded routes repeat visible text but are not beat definitions.
                if key == "full_scene_routes":
                    continue
                escaped = key.replace("~", "~0").replace("/", "~1")
                collect(child, f"{pointer}/{escaped}")
        elif isinstance(value, list):
            for index, child in enumerate(value):
                collect(child, f"{pointer}/{index}")

    collect(source)
    groups: list[dict] = []
    beat_map: dict[str, dict] = {}

    def add_group(group_id, phase, source_ids, hidden=None, rationale=""):
        hidden = hidden or {}
        fragments = []
        for beat_id in source_ids:
            if beat_id in beat_map:
                raise ValueError(f"Beat mapped twice: {beat_id}")
            visible = deepcopy(beats[beat_id]["player_visible"])
            if beat_id in hidden:
                action = "omit_duplicate"
                reason = hidden[beat_id]
            elif visible["mode"] == "visual_only":
                action = "visual_only"
                reason = "원본의 무문자 시각 동작을 유지한다. 읽기 확인을 추가하지 않는다."
            else:
                action = "display"
                reason = "원문을 바꾸지 않고 이 화면의 발화·서술 조각으로 표시한다."
                fragments.append({"sourceBeatId": beat_id, **visible})
            beat_map[beat_id] = {
                "sourcePath": pointers[beat_id],
                "presentationGroupId": group_id,
                "presentationAction": action,
                "reason": reason,
                "playerVisible": visible,
                "stateEventsPreserved": True,
                "omissionScope": "player_visible_text_only" if beat_id in hidden else None,
                "stagingSourcePath": pointers[beat_id] + "/author_direction",
                "requiresVisualVerification": beat_id in hidden,
            }
        groups.append({
            "id": group_id,
            "phase": phase,
            "sourceBeats": source_ids,
            "displayBeatIds": [item["sourceBeatId"] for item in fragments],
            "omittedBeatIds": [beat_id for beat_id in source_ids if beat_id in hidden],
            "fragments": fragments,
            "readingConfirmations": 1 if fragments else 0,
            "rationale": rationale,
            "preserveEngineBeats": True,
            "sourceEventPolicy": "SOURCE_ORDER_AFTER_ACTUAL_EXECUTION_ONLY",
            "executionTimeline": [
                {
                    "sourceBeatId": beat_id,
                    "sourcePath": pointers[beat_id],
                    "displayText": beat_id not in hidden and beats[beat_id]["player_visible"]["mode"] != "visual_only",
                    "preserveStaging": True,
                    "preserveCompletionGate": True,
                }
                for beat_id in source_ids
            ],
        })

    add_group("OPEN_WATER", "opening", ["O01", "O02"], rationale="같은 물의 상태를 풍경과 디모데의 한마디로 함께 읽는다.")
    add_group("OPEN_DEBORAH", "opening", ["O03"], rationale="드보라의 짧은 행동 반응을 독립해 친구 사이의 호흡을 둔다.")
    add_group("OPEN_FRIEND_JOKE", "opening", ["O04", "O05"], rationale="농담과 즉답을 한 화면에 보존한다.")
    add_group("OPEN_INCIDENT", "opening", ["O06", "O07"], rationale="사고 상태와 가이오가 이미 맡은 몫을 한 화면에 보존한다.")
    add_group("OPEN_NEEDS", "opening", ["O08"], rationale="물자와 다음 수레의 필요를 본 뒤 책임 하나를 고른다.")

    choices_registry = {
        source["responsibility_choice"]["id"]: {
            "sourcePath": "/responsibility_choice",
            "kind": "responsibility",
            "prompt": source["responsibility_choice"]["prompt"],
            "options": deepcopy(source["responsibility_choice"]["options"]),
        }
    }
    setup_group_by_role = {}
    for role_index, role in enumerate(source["responsibilities"]):
        role_id = role["id"]
        setup_group = f"{role_id}_SETUP"
        setup_group_by_role[role_id] = setup_group
        add_group(setup_group, "setup", [beat["id"] for beat in role["setup"]], rationale="방법을 고르기 전 공개 정보와 작업 범위를 원문 그대로 유지한다.")
        choice = role["method_choice"]
        choices_registry[choice["id"]] = {
            "sourcePath": f"/responsibilities/{role_index}/method_choice",
            "kind": "method",
            "axis": choice["axis"],
            "prompt": choice["prompt"],
            "options": deepcopy(choice["options"]),
        }
        for method in role["methods"]:
            method_key = f"{role_id}_{method['pole']}"
            ids = [beat["id"] for beat in method["beats"]]
            if role_id in ("A", "B"):
                add_group(
                    method_key + "_ACTION",
                    "method",
                    ids,
                    hidden={
                        ids[0]: "방금 고른 시작 방식의 계획·시도 선언을 다시 읽는 대목이다. 원본 계획·착수 동작은 남기고 문구 표시만 생략한다.",
                        ids[2]: "직전 수행 서술과 뒤 결과 화면이 보여 주는 변화를 친구가 다시 확인한다. 친구의 공구·끈 협력 동작과 실제 상태 이벤트는 유지한다.",
                    },
                    rationale="실제 행동 서술을 남기고 방법의 재선언과 성공 재확인의 문구만 생략한다.",
                )
            elif method_key == "C_J":
                add_group(
                    "C_J_ACTION", "method", ids,
                    hidden={ids[2]: "물자를 차례로 보낸 행동과 도착 상태를 재확인하는 주민의 호출 문구만 생략한다. 주민의 수령·자리 내주기 동작은 유지한다."},
                    rationale="첫 실제 전달 요청과 그에 따른 묶음 이동을 한 화면에서 읽는다.",
                )
            elif method_key == "C_P":
                add_group("C_P_EXCHANGE", "method", ids[:2], rationale="첫 물자를 보낸 뒤 실제 수령자의 다음 요청을 받는 교환을 보존한다.")
                add_group("C_P_ADJUST", "method", ids[2:], rationale="실제 요청과 빈자리를 보고 다음 묶음을 조정하는 행동을 따로 남긴다.")
            elif method_key == "D_J":
                add_group(
                    "D_J_RELAY", "method", ids,
                    hidden={ids[0]: "방법 선택 직후 대기 자리와 전할 순서를 정했다는 서술을 다시 읽는 부분이다. 원본 선행 계획·위치 선정 동작은 그대로 유지한다."},
                    rationale="실제 안내와 이를 받아 다음 사람에게 전하겠다는 응답은 업무 행위이므로 함께 보존한다.",
                )
            elif method_key == "D_P":
                add_group("D_P_FIRST_MESSAGE", "method", ids[:1], rationale="현재 확인된 내용을 첫 수레에 실제로 전달한다.")
                add_group("D_P_NEW_ARRIVAL", "method", ids[1:], rationale="뒤 수레가 늘어난 뒤의 질문과 대기 자리 조정 응답을 함께 보존한다.")
            else:
                raise ValueError(f"Unmapped method: {method_key}")
        for outcome in role["outcomes"]:
            add_group(
                f"{role_id}_RESULT_{outcome['level']}",
                "outcome",
                [beat["id"] for beat in outcome["beats"]],
                rationale="실제 수행 깊이의 물리 변화와 가이오의 반응을 한 화면에 함께 두되 원문의 내용은 모두 남긴다.",
            )

    add_group("WORLD_HANDOFF", "world_handoff", ["H01"], rationale="미선택 몫은 주민의 일로 완수하고 보행 재개와 수레 정차를 공통 확인한다. 플레이어 기여로 합산하지 않는다.")
    add_group("NAME_KNOWN", "name", ["NAME_K01"], rationale="이미 이름을 아는 상태의 고마움과 가이오의 다음 준비 행동을 그대로 유지한다.")
    add_group("NAME_ASK", "name", ["NAME_A01"], rationale="가이오가 실제로 이름을 묻는 호흡을 독립해 둔다.")
    add_group("NAME_INTRODUCTION", "name", ["NAME_A02", "NAME_A03"], rationale="주인공의 소개와 가이오가 이름을 받아 기억하는 발화를 한 화면에 보존한다.")
    add_group("CLOSE_FRIEND_EXIT", "closing", ["END01", "END02"], rationale="친구의 퇴장 농담과 즉답을 함께 보존한다.")
    add_group("CLOSE_NAME_ECHO", "closing", ["END03"], rationale="이름이 남는 마지막 감각은 원문 그대로 별도 화면에 남긴다.")

    prefix_groups = {}
    for state, beat in source["life_return_name_prefix"].items():
        group_id = "LIFE_PREFIX_" + state
        prefix_groups[state] = group_id
        add_group(group_id, "life_return", [beat["id"]], rationale="후속 만남 당시의 실제 이름 인지 상태에 맞는 호칭·무호칭을 그대로 유지한다.")
    callback_policies = []
    for callback in source["life_returns"]:
        confirmed_group = callback["id"] + "_CONFIRMED"
        fallback_group = callback["id"] + "_UNCONFIRMED"
        add_group(confirmed_group, "life_return", [beat["id"] for beat in callback["beats"]], rationale="후속 세계 확인 조건이 충족된 경우에만 원본의 구체 회상을 표시한다.")
        add_group(fallback_group, "life_return", [callback["if_followup_not_confirmed"]["id"]], rationale="후속 정비·도착이 확인되지 않으면 원본의 낮은 확신 대안만 표시한다.")
        callback_policies.append({
            "id": callback["id"],
            "responsibility": callback["responsibility"],
            "actualDepth": callback["actual_depth"],
            "trigger": callback["trigger"],
            "additionalRequirements": deepcopy(callback["additional_requirements"]),
            "confirmedGroupId": confirmed_group,
            "unconfirmedGroupId": fallback_group,
            "prefixGroupByNameState": deepcopy(prefix_groups),
            "reward": deepcopy(callback["reward"]),
            "consumeAfterActualDisplayOnly": True,
        })

    if set(beat_map) != set(beats):
        raise ValueError(f"Unmapped beats: {set(beats) - set(beat_map)}")
    by_group = {group["id"]: group for group in groups}
    routes = []
    first_performance = source["route_contract"]["first_performance_beats"]
    for route in source["full_scene_routes"]:
        source_ids = route["sequence_beat_ids"]
        group_ids = []
        for beat_id in source_ids:
            group_id = beat_map[beat_id]["presentationGroupId"]
            if not group_ids or group_ids[-1] != group_id:
                group_ids.append(group_id)
        reconstructed = [beat_id for group_id in group_ids for beat_id in by_group[group_id]["sourceBeats"]]
        if reconstructed != source_ids:
            raise ValueError(f"Source order changed: {route['id']}")
        display_ids = [beat_id for group_id in group_ids for beat_id in by_group[group_id]["displayBeatIds"]]
        reading_groups = sum(by_group[group_id]["readingConfirmations"] for group_id in group_ids)
        original_chars = sum(len(beats[beat_id]["player_visible"]["text"]) for beat_id in source_ids)
        visible_chars = sum(len(beats[beat_id]["player_visible"]["text"]) for beat_id in display_ids)
        role = next(role for role in source["responsibilities"] if role["id"] == route["responsibility"])
        routes.append({
            "id": route["id"],
            "sourceRouteId": route["id"],
            "responsibility": route["responsibility"],
            "pole": route["pole"],
            "actualDepth": route["actual_depth"],
            "nameVariant": route["name_variant"],
            "sourceSequenceBeatIds": deepcopy(source_ids),
            "presentationGroupIds": group_ids,
            "readingGroups": reading_groups,
            "displayedSourceBeatCount": len(display_ids),
            "omittedSourceBeatIds": [beat_id for beat_id in source_ids if beat_map[beat_id]["presentationAction"] == "omit_duplicate"],
            "originalReadingUnits": route["reading_units"],
            "originalCharacters": original_chars,
            "displayedCharacters": visible_chars,
            "removedCharacters": original_chars - visible_chars,
            "choiceInputs": route["choice_inputs"],
            "nominalConfirmAndChoiceInputs": reading_groups + route["choice_inputs"],
            "choices": [
                {"sourceChoiceId": source["responsibility_choice"]["id"], "afterGroupId": "OPEN_NEEDS", "selectedOptionId": route["responsibility"]},
                {"sourceChoiceId": role["method_choice"]["id"], "afterGroupId": setup_group_by_role[route["responsibility"]], "selectedOptionPole": route["pole"]},
            ],
            "routeMatch": deepcopy(route["route_match"]),
            "statCondition": deepcopy(route["stat_condition"]),
            "statConditionIsEligibilityOnly": route["stat_condition_is_eligibility_only"],
            "firstPerformanceBeatId": first_performance[f"{route['responsibility']}_{route['pole']}"],
            "recordOnSceneCompletion": deepcopy(route["record_on_scene_completion"]),
        })

    protected_ids = [entry["beat"] for entry in source["source_basis"]["preserved_user_text"]]
    for beat_id in protected_ids:
        if beat_map[beat_id]["presentationAction"] != "display":
            raise ValueError(f"Protected user text hidden: {beat_id}")
    for route in routes:
        if beat_map[route["firstPerformanceBeatId"]]["presentationAction"] != "display":
            raise ValueError(f"Actual first performance text hidden: {route['id']}")
        if route["choiceInputs"] != 2:
            raise ValueError(f"Choice count changed: {route['id']}")

    ranges = {}
    for key in ["readingGroups", "displayedSourceBeatCount", "displayedCharacters", "removedCharacters", "nominalConfirmAndChoiceInputs"]:
        values = [route[key] for route in routes]
        ranges[key] = [min(values), max(values)]

    return {
        "schemaVersion": "C01_PRESENTATION_CANDIDATE_V1",
        "createdDate": "2026-10-18",
        "status": "PROTOTYPE_ONLY_PENDING_USER_REVIEW",
        "purpose": "G1 승인 텍스트의 선택·화면 묶음·중복 표시 생략을 검토한다. 새 원고와 본편 구현을 대체하지 않는다.",
        "source": {
            "path": str(SOURCE_PATH).replace("\\", "/"),
            "sha256": hashlib.sha256(source_bytes).hexdigest(),
            "draftVersion": source["draft_version"],
            "authority": "사용자 승인 G1 원고. 원본 파일의 status·unverified 문자열은 승인 전 제작 시점의 스냅샷으로 보존한다.",
        },
        "scope": {
            "prototypeOnly": True,
            "newDialogueCharacters": 0,
            "originalFileChanged": False,
            "gameAssetsChanged": False,
            "groupingChangesInputRhythm": True,
            "readingTimeImprovementVerified": False,
            "sourceEventExecutionImplemented": False,
            "targetOnly": {"beforeResponsibilityReadingGroups": [4, 6], "sceneReadingGroups": [10, 14]},
        },
        "rendererContract": {
            "playerTextAllowlist": ["presentationGroups[].fragments[].speaker", "presentationGroups[].fragments[].text", "choicesRegistry.*.prompt", "choicesRegistry.*.options[].text"],
            "authorDirectionDisplay": False,
            "metadataDisplayDuringPlayerScene": False,
            "oneGroupOneAdvance": True,
            "withinGroupOrder": "fragments와 executionTimeline은 원본 sourceBeats의 순서를 유지한다.",
            "speakerChangesRequireExtraConfirmation": False,
            "noEmptyAdvanceForHiddenText": True,
            "namePlaceholder": "[PLAYER_NAME]만 기존 이름으로 치환한다. 새 이름 입력 화면은 추가하지 않는다.",
        },
        "stateEventContract": {
            "displayAndStateAreSeparate": True,
            "omittedTextDoesNotOmitAction": True,
            "sourceBeatsExecuteInOriginalOrder": True,
            "groupEntryDoesNotAutoCompleteActions": True,
            "choiceSelectionDoesNotCommitEvidence": True,
            "firstPerformanceTriggerPreserved": deepcopy(first_performance),
            "nameIntroductionRequiredBeforeKnownWrite": ["NAME_A02", "NAME_A03"],
            "deferToSourceContract": "/route_contract",
            "reviewHtmlBoundary": "검토 HTML의 그룹 이동은 실제 Unity 수행·기억 쓰기 증명이 아니다. 숨긴 계획·협력 동작도 구현 시 실제 연출·완료 조건을 유지해야 한다.",
        },
        "sourceBeatMap": beat_map,
        "presentationGroups": groups,
        "choicesRegistry": choices_registry,
        "routes": routes,
        "nameVariantContracts": [
            {
                "id": variant["id"],
                "condition": deepcopy(variant["condition"]),
                "recordAfter": deepcopy(variant["record_after"]),
                "sourceBeats": [beat["id"] for beat in variant["beats"]],
            }
            for variant in source["name_variants"]
        ],
        "callbackPolicies": callback_policies,
        "preservedContracts": {
            "routeContract": deepcopy(source["route_contract"]),
            "sourcePresentationContract": deepcopy(source["presentation_contract"]),
            "abilityReachabilityReview": deepcopy(source["ability_reachability_review"]),
        },
        "metrics": {
            "sourceUniqueBeatCount": len(beats),
            "mappedBeatCount": len(beat_map),
            "presentationGroupCountIncludingLifeReturns": len(groups),
            "omittedUniqueBeatCount": sum(entry["presentationAction"] == "omit_duplicate" for entry in beat_map.values()),
            "sourceSceneRouteCount": len(source["full_scene_routes"]),
            "candidateRouteCount": len(routes),
            "beforeResponsibilityReadingGroups": 5,
            "protectedUserBeatIds": protected_ids,
            "protectedUserBeatsDisplayed": len(protected_ids),
            "routeRanges": ranges,
        },
        "reviewWarnings": [
            "12~14개 화면은 원문 12~14문장과 같은 뜻이 아니다. 같은 화면에 남은 여러 원문 beat를 함께 읽는다.",
            "표시 글자 감소와 확인 횟수 감소를 따로 집계했다. 실제 읽기 시간·이해·재미는 사용자 검토 전이다.",
            "A/B의 계획 선언을 숨겨도 선행 계획·시도 동작은 sourceBeats에서 유지한다. 이 동작이 실제로 보이지 않으면 J/P 차이의 구현이 약해질 수 있다.",
            "C/D의 요청·수령자 응답·정보 재전달은 실제 수행이므로 중복으로 일괄 삭제하지 않았다.",
            "이 후보는 새 인물 욕구·갈등·대사를 쓰지 않는다. 인물성 강화와 사건 재집필은 원고 담당 대화에서 별도 작업해야 한다.",
            "재주28 주입 검토는 정상 성장 도달 검증을 대신하지 않는다. 실제 완료 깊이와 저장된 행동에 맞는 결과·회상만 허용한다.",
            "후속 만남은 사용자가 해당 생활 활동에 들어온 경우에만 후보가 된다. 정비·도착 확인이 없으면 기존 미확인 대안을 사용한다.",
        ],
    }


if __name__ == "__main__":
    candidate = build()
    OUTPUT_PATH.write_text(json.dumps(candidate, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"output": str(OUTPUT_PATH), "metrics": candidate["metrics"]}, ensure_ascii=False, indent=2))
