"""Revise the existing 100-point ledger without discarding its evidence."""
from pathlib import Path
import argparse
import copy
import hashlib
import json

HERE = Path(__file__).resolve().parent
LEDGER = HERE.parent / "workflow_state.json"
ARCHIVE = HERE / "workflow_state_v1_preserved.json"
APPROVAL = "좋아. 제시한 수정 방향과 개편안을 승인할게. 어떻게 진행할지 워크플로우를 만들어줘. 그리고 작업에 따라 어떤 워크플로우의 몇 퍼센트가 진행됐는지 대화 답변마다 표시해주고. 먼저 제작해주고, 내가 검토해서 승인하는 방향으로 진행하면 어때? 더 좋은 진행방법이 있다면 추천해줘. 진행해보자."


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--verified", action="store_true")
    parser.add_argument("--notion-url", default="")
    args = parser.parse_args()
    if not ARCHIVE.exists():
        raw = LEDGER.read_bytes()
        previous = json.loads(raw.decode("utf-8-sig"))
        if previous.get("baselineVersion") != 1:
            raise RuntimeError("Expected the preserved v1 baseline before revising it")
        ARCHIVE.write_bytes(raw)
    baseline = json.loads(ARCHIVE.read_text(encoding="utf-8-sig"))
    state = copy.deepcopy(baseline)
    if args.verified:
        for name in ("presentation_verification.json", "browser_verification.json"):
            proof = json.loads((HERE / name).read_text(encoding="utf-8"))
            if proof.get("status") != "PASS":
                raise RuntimeError("Required current proof is not PASS: " + name)
    state["baselineVersion"] = 2
    state["date"] = "2026-10-18"
    state["directionApproval"] = {
        "approved": True, "date": "2026-10-18", "source": APPROVAL,
        "scope": "두 관점 비평의 수정 방향과 제작→내부 검수→사용자 검토/승인 방식. 새 원고·화면·Unity 제작물의 승인은 각각 별도."
    }
    state["baselineRevision"] = {
        "previousVersion": 1, "previousProduction": 31, "previousApproval": 23,
        "startProduction": 25, "startApproval": 21,
        "denominatorBefore": 100, "denominatorAfter": 100,
        "taskCountBefore": 30, "taskCountAfter": 30,
        "reason": "C01 새 화면/입력 요구의 재작업을 분리하며 원문·분기와 세션·저장 기반은 유지한다. 시간이나 비용의 백분율이 아니다.",
        "preservedLedger": str(ARCHIVE),
        "preservedLedgerSha256": hashlib.sha256(ARCHIVE.read_bytes()).hexdigest(),
        "mapping": [
            {"task": "WF02-01", "oldWeight": 8, "retained": 6, "reopened": 2,
             "retainedScope": "승인 G1 원문·분기·능력/이름/후속 계약v1", "reopenedScope": "화면 묶음·중복 확인 생략 후보·입력 검토 패키지"},
            {"task": "WF03-01", "oldWeight": 8, "retained": 4, "reopened": 4,
             "retainedScope": "기존 G2 세션·저장 기반과 해당 버전 검사 증거", "reopenedScope": "새 Unity 표시·입력·전환·데모 실행과 회귀 검증"}
        ]
    }
    contract = state["progressContract"]
    contract["approvalFormula"] = "Σ(하위 산출물 weight × approvalFraction); 하위 분해가 없는 항목은 globalWeight × userApproved(0/1). 총분모100."
    contract["productionFormula"] = "Σ(하위 산출물 weight × productionFraction); 하위 분해가 없는 항목은 globalWeight × productionFraction. 총분모100."
    contract["displayTemplate"] = "진척: {activeWorkflow} {workflowProductionPercent}% · 전체 제작 {overallProductionPercent}% · 제작물 승인 {overallApprovalPercent}% | {status}"
    contract["appliesTo"] = "이 코어 개편 작업에 관한 모든 대화 답변·중간 진행 보고"
    contract["readStateBeforeReply"] = True
    contract["historicalEvidenceRule"] = "유지 배점은 해당 원본 버전 증거의 재사용 가치다. v2 Unity 실행·정상 육성·재미 검증 완료를 뜻하지 않는다."
    contract["approvalBoundary"] = "방향 승인과 제작물 승인을 분리한다. 원고·화면 검토→사용자 승인→분리 Unity 구현→실제 검사→사용자 플레이 검토. routine 검수마다 재승인을 요구하지 않는다."
    for workflow in state["workflows"]:
        if workflow["id"] == "WF02":
            workflow["title"] = "대표 사건 원고·화면 검토"
        for task in workflow["tasks"]:
            if task["id"] == "WF02-01":
                task["version"] = 2
                task["title"] = "C01 원문 기준과 화면·입력 개편 검토"
                task["userApproved"] = False
                task["subdeliverables"] = [
                    {"id": "WF02-01a", "title": "G1 원문·전체 분기 계약 보존", "weight": 6,
                     "productionFraction": 1, "approvalFraction": 1, "state": "approved_retained_v1",
                     "scopeVersion": "G1-C01-v1.0", "evidence": task.get("evidence", [])},
                    {"id": "WF02-01b", "title": "화면 묶음·중복 생략 후보·검토 체험", "weight": 2,
                     "productionFraction": 1 if args.verified else 0,
                     "approvalFraction": 0,
                     "state": "awaiting_user_review" if args.verified else "in_progress",
                     "evidence": [str(HERE / x) for x in ("presentation_candidate.json", "index.html", "presentation_verification.json", "browser_verification.json")] if args.verified else [],
                     "acceptance": ["G1 원문/화자 추적", "책임1·방법1", "실제 수행·이름·후속 조건 보존", "28경로와12~14화면 확인", "브라우저 실제 입력·16:9 표시 검수"],
                     "limits": "Unity 구현이나 최종 대사 개작의 완료가 아니다. 원문 선택·묶음·생략 후보의 검토본이다."}
                ]
            elif task["id"] == "WF03-01":
                task["version"] = 2
                task["userApproved"] = False
                task["subdeliverables"] = [
                    {"id": "WF03-01a", "title": "기존 G2 세션·저장 기반 보존", "weight": 4,
                     "productionFraction": 1, "approvalFraction": 0, "state": "verified_retained_v1",
                     "scopeVersion": "C01_REWORK_G1_v1", "evidence": task.get("evidence", []),
                     "limits": "새 표시/입력 통합 시 회귀 검증은 미완료"},
                    {"id": "WF03-01b", "title": "새 Unity 표시·입력·전환·데모 연결", "weight": 2,
                     "productionFraction": 0, "approvalFraction": 0, "state": "not_started"},
                    {"id": "WF03-01c", "title": "새 Unity 전 경로·저장·입력 회귀 검사", "weight": 1,
                     "productionFraction": 0, "approvalFraction": 0, "state": "not_started"},
                    {"id": "WF03-01d", "title": "Windows 대표 플레이 묶음·사용자 검토", "weight": 1,
                     "productionFraction": 0, "approvalFraction": 0, "state": "not_started"}
                ]
            if "subdeliverables" in task:
                subs = task["subdeliverables"]
                assert sum(s["weight"] for s in subs) == task["globalWeight"]
                task["productionFraction"] = sum(s["weight"] * s["productionFraction"] for s in subs) / task["globalWeight"]
                task["approvalFraction"] = sum(s["weight"] * s["approvalFraction"] for s in subs) / task["globalWeight"]
                task["state"] = "awaiting_user_review" if task["productionFraction"] == 1 else "in_progress"
    total = approved = 0
    stage = {}
    count = 0
    for workflow in state["workflows"]:
        points = 0
        for task in workflow["tasks"]:
            count += 1
            points += task["globalWeight"] * task["productionFraction"]
            approved += task["globalWeight"] * task.get("approvalFraction", int(task.get("userApproved", False)))
        total += points
        stage[workflow["id"]] = round(100 * points / workflow["weight"], 1)
    assert count == 30 and sum(w["weight"] for w in state["workflows"]) == 100
    state["reviewGates"] = [
        {"id": "P1", "title": "C01 원문 기준·화면/입력 검토", "state": "awaiting_user_review" if args.verified else "in_progress", "scope": ["WF02-01b"], "decisionOwner": "user"},
        {"id": "P2", "title": "C01 분리 Unity 플레이 검토", "state": "pending", "scope": ["WF03-01b", "WF03-01c", "WF03-01d"], "decisionOwner": "user"},
        {"id": "P3", "title": "C08·C11·C14·C18 서로 다른 경험 형식", "state": "pending", "scope": ["WF02-02", "WF02-03", "WF02-04", "WF02-05", "WF03-02", "WF03-03", "WF03-04", "WF03-05"], "decisionOwner": "user"},
        {"id": "P4", "title": "구간별 전체 원고·통합·최종 플레이", "state": "pending", "scope": ["WF04", "WF05", "WF06"], "decisionOwner": "user"}
    ]
    state["priorReviewGates"] = baseline["reviewGates"]
    state["executionOrder"] = [
        "WF02-01b: G1 원문 기반 C01 화면/입력 후보 제작→내부 검수→P1 사용자 검토",
        "P1 승인 범위부터 WF03-01b~d: 분리 Unity 구현→실제 검사→P2 사용자 플레이",
        "C01의 즉시 성과와 전투/데모 끝까지 확인한 뒤 C08·C11·C14·C18 대표 형식 제작/검토",
        "WF04: Y1~Y5 원고를 구간별 제작→검수→사용자 승인",
        "WF05: 승인 원고·구간부터 본편 적용, 실제 능력·보상·NPC 인지·생활 반환·버전 이관",
        "WF06: 전 경로·경제·진단·저장·전체 실행 검수와 최종 사용자 플레이"
    ]
    state["conversationOwnership"] = {
        "effectiveDate": "2026-10-18",
        "storyConversation": "스토리·나레이션·대사·선택/분기 문구의 설계와 수정",
        "unityConversation": "이 대화: 화면/입력·기록·저장·능력/보상·Unity·실행 검증·워크플로우 총괄",
        "sharedRule": "기준 버전과 source hash로 인계. 화면 후보의 원문 묶음/생략은 새 승인 대사로 자동 승격하지 않는다.",
        "progressRule": "이 공유 workflow_state.json의 v2 하위 배점을 사용. 같은 산출물을 원고/구현에서 중복 가산하지 않는다."
    }
    state["reviewProcess"]["loop"] = "원고+간단한 화면/입력 체험 동시 제작→두 관점 내부 검수→사용자 검토/승인→분리 Unity 적용·실제 검사→사용자 플레이"
    state["reviewProcess"]["pendingReviewAutonomy"] = ["독립 자료 조사", "다음 원고의 준비", "기존 승인 기반 회귀 검사", "분리 대안 비교"]
    state["reviewProcess"]["approvalBoundary"] = "새 제작본의 검토 승인 전 기본 본편/데모를 교체하지 않는다. 구현 의미가 바뀌는 대사는 원고 담당에게 환류한다."
    state["current"] = {
        "activeWorkflow": "WF02", "activeTask": "WF02-01b",
        "status": "C01 화면/입력 후보 내부 검수 완료·사용자 검토 대기" if args.verified else "C01 화면/입력 후보 제작 중",
        "overallProductionPercent": total, "overallApprovalPercent": approved,
        "workflowProductionPercent": stage["WF02"], "workflowProductionPercents": stage,
        "nextDeliverable": "P1 사용자 화면 검토→수정 반영→승인 범위의 분리 Unity 구현",
        "notionReviewUrl": args.notion_url,
        "evidenceScope": "HTML 검토 체험과 정적 원문/브라우저 검증. Unity·정상 육성·본편 후속 통합 검증 미완료."
    }
    state["changeLog"].append({
        "date": "2026-10-18", "event": "사용자 두 관점 수정 방향 승인·100점 기준선v2로 재작업분 분리",
        "previousProductionPercent": 31, "previousApprovalPercent": 23,
        "revisedStartProductionPercent": 25, "revisedStartApprovalPercent": 21,
        "productionPercent": total, "approvalPercent": approved,
        "newUserOutputApprovalAdded": False, "unitySourceChanges": 0,
        "localReview": str(HERE / "index.html"), "notionUrl": args.notion_url
    })
    text = json.dumps(state, ensure_ascii=False, indent=2) + "\n"
    LEDGER.write_text(text, encoding="utf-8")
    (HERE / "workflow_state_v2.json").write_text(text, encoding="utf-8")
    print(json.dumps({"version": 2, "production": total, "approval": approved, "stages": stage}, ensure_ascii=False))


if __name__ == "__main__":
    main()
