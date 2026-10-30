"""Create the reader-facing review and full-text Notion handoff from actual files."""
from pathlib import Path
import json
import sys

sys.stdout.reconfigure(encoding="utf-8")
ROOT = Path(__file__).resolve().parent


def read(name):
    return json.loads((ROOT / name).read_text(encoding="utf-8-sig"))


def build():
    candidate = json.loads((ROOT.parent / "C01_Pacing_20261018/presentation_candidate.json").read_text(encoding="utf-8"))
    literary = read("literary_review.json")
    contract = read("comparison_contract.json")
    readme = """C01 능력 직접 사용 비교안 / 2026-10-18

index.html을 열어 주세요. 인터넷이나 Unity 실행은 필요 없습니다.
1. [능력 선택 직전부터]를 누른 뒤 장면을 한 번 진행하면 능력 선택이 나옵니다.
2. ‘큰 가지를 빼고 수문 움직임까지 맞춘다’와 ‘남은 가지에 표시를 남기고 마무리한다’를 각각 보세요.
3. 완료 화면의 [같은 조건으로 자동 수행]을 눌러 비교하세요. 같은 책임·방법을 골라야 입력 차이를 비교할 수 있습니다.

일반 진행: 클릭·터치 또는 Space/Enter. 선택은 해당 버튼을 눌러 주세요.
상단의 방식/재주/체력/이름 상태를 변경하면 처음부터 다시 시작합니다.
기본 설정은 재주28·체력16입니다. 정상 육성으로 도달한 능력치의 증거가 아닌 검토 조건입니다.

추가 선택이 나오는 곳:
- 물길: 재주16은 가지 제거 / 재주28은 가지 제거와 수문 맞춤을 한 번에 선택.
- 길가: 체력16 이상은 돌을 더 받치는 행동을 선택.
- 능력이 낮거나 짐/대기 동선을 맡았다면 추가 선택이 없습니다.

검토 질문은 세 가지입니다.
1. 능력을 직접 눌러 쓰는 것이 자동 수행보다 ‘내가 해냈다’는 느낌을 주나요?
2. 사용하거나 기본으로 마쳤을 때 결과 차이를 쉽게 알 수 있나요?
3. 능력 선택이 불필요한 확인 단계처럼 느껴지지는 않나요?

이번 비교에서는 XP·Gold·Trust·카드 지급을 양쪽 모두 추가하지 않았습니다.
보상 수치, 신규 대사, 본편 Unity 교체는 이번 비교의 확정 대상이 아닙니다.
물길 A_SETUP은 수문 복구를 처음부터 약속하는 원문이어서, 선택 사항으로 정식 채택할 때 문구 정리가 필요합니다.
기존 자동 수행 검토본과 승인 원문, Unity C01 검토 씬은 보존했습니다.
후속 기억 버튼은 미확인 정비/도착을 확정하지 않는 원문 미리보기입니다. 생활 일정과는 연결되지 않았습니다.

진척: WF02 40% · 전체 제작27% · 제작물 승인21%.
같은 WF02-01b 시안의 보완이므로 작업을 중복 가산하지 않았습니다.
"""
    (ROOT / "검토안_읽어주세요.txt").write_text(readme, encoding="utf-8")
    lines = ["C01 원고 담당에게 전달할 수정 요청 / 2026-10-18", "", "기준: 승인 G1-C01-v1.0. 이번 비교는 확정 원고가 아닙니다.", "직접 사용안이 채택될 경우 아래 변경 범위를 검토해 주세요. 기존 원문을 여기서 임의로 덮어쓰지 않았습니다.", ""]
    for i, request in enumerate(literary["writerRequests"], 1):
        lines.extend([f"{i}. {request['id']} / {request['priority']}", "대상: " + ", ".join(request["sourceBeatIds"]), request["request"], ""])
    lines += ["선택 버튼 제안 문구(대사 정본 미승인)", "공통: 여기서 어떻게 마무리할까?", "A BASIC: 지렛대로 걸린 큰 가지를 빼낸다 / 남은 가지에 표시를 남기고 마무리한다", "A DEEP: 큰 가지를 빼고 수문 움직임까지 맞춘다 / 남은 가지에 표시를 남기고 마무리한다", "B BASIC: 돌을 옮겨 길가 밑부분을 더 받친다 / 받침과 표시를 두고 마무리한다", "", "원하는 산출물: 변경 beat ID·조건·기본 약속 범위·교체 전후 전문·후속 기억 영향. 반복 설명과 확인 대사는 늘리지 않아야 합니다."]
    (ROOT / "원고담당_수정요청.txt").write_text("\n".join(lines), encoding="utf-8")

    page = [
        "## 상태와 검토 범위", "사용자 ‘진행해보자’에 따라 자동 수행과 조건부 능력 직접 사용1회 비교안을 별도로 제작했다. 이번 지시는 비교안 제작 진행 승인으로 기록하며, P1 최종 승인·신규 보상 수치 확정·본편 교체로 해석하지 않는다.",
        "**진척: WF02 40% · 전체 제작27% · 제작물 승인21%.** 기존 WF02-01b의 보완이며 중복 가산0. 100점은 코어 개편 산출물의 분모이며 게임 전체 출시 완성률이 아니다.",
        '워크플로우: <mention-page url="https://app.notion.com/p/3fc5072731a781d3ae96d33eaafd49cc"/>',
        '이전 화면 묶음 시안(보존): <mention-page url="https://app.notion.com/p/3fc5072731a7811b87c6d472a31e8efa"/>',
        '승인 G1 원문: <mention-page url="https://app.notion.com/p/3fc5072731a78106aba2d2d370b3d321"/>',
        "## 먼저 볼 곳", "로컬: `N:/개인/0게임개발/UDT3/output/core_event_rework/C01_Ability_20261018/index.html`", "[능력 선택 직전부터] → 다음 → 능력 사용/기본 마무리 비교. 완료 뒤 같은 조건으로 자동 수행과 비교한다. 전체 사건을 처음부터 읽거나 이름/능력 조건을 바꿔 볼 수도 있다.",
        "## 두 방식의 정확한 차이",
        "|항목|자동 수행|직접 사용|\n|---|---|---|\n|책임/방법|각1회|각1회|\n|능력 사용 입력|0회|자격이 있으면1회|\n|숙련 결과|가능한 최고 결과|사용이면 최고, 건너뛰면 기본 결과|\n|읽기 화면|12~14|12~14|\n|총 선택|2회|2~3회|\n|XP/Gold/Trust/카드 추가|0|0|",
        "자격은 A 재주16 BASIC/28 DEEP, B 체력16 BASIC이다. C/D에는 상위 수행 원고가 없어 추가 선택을 만들지 않았다. 이 능력값은 검토 조건으로 정상 육성 도달을 증명하지 않는다.",
        "공통 방법 작업을 읽고 확인한 다음에 선택하고 결과를 한 묶음만 재생한다. BASE 결과를 먼저 재생하고 BASIC/DEEP를 이어 붙이지 않는다. 재주28은 가지 제거와 수문 맞춤을 한 묶음으로 쓴다. BASIC·DEEP를 연속 확인하지 않으며, 최고 능력으로 BASIC까지만 쓰는 별도 선택은 이번 비교에 없다.",
        "## 두 관점 내부 검토", "작가 관점: 이름·친구·가이오 반응과 기본 기여 존중을 유지한다. A의 첫 약속 범위에는 문구 정리가 필요하다. 기본 결과를 읽은 뒤 상위 수행을 붙이면 남은 가지를 사람에게 맡기겠다는 말과 즉시 제거가 모순되므로 결과는 배타 재생한다.",
        "기획 관점: 직접 사용은 전략적 손익보다 주도권과 육성 성취 귀속을 시험한다. 무료·안전·상위 성과 구조라면 사용이 늘 유리해서 한 번 더 누르는 확인으로 느껴질 수 있다. 재미 개선은 자동검사로 확정할 수 없으며 사용자 비교가 필요하다. 이를 해결하려 임의 비용·위험·시간을 추가하지 않았다.",
        "양쪽 방식에 같은 능력 원인 표시를 놓았고 사용/건너뛰기 버튼의 색을 동등하게 맞췄다. 보상도 같게 두어 입력과 보상의 효과를 섞지 않는다.",
        "## 수행·이름·후속 기억 계약",
        "능력 상한(capacityDepth), 사용 의도(abilityDecision), 기본 작업 완료(baseCompleted), 실제 숙련(actualMastery), 결과 원문 경로(actualSourceRoute)를 분리한다. 원문 BASE는 실제 추가 숙련 NONE에 대응한다. 높은 능력으로 건너뛴 경우 BASE의 낮은 능력 상한을 자격 판정에 재사용하지 않는다.",
        "책임·방법 선택 클릭만으로 근거를 쓰지 않는다. 방법 작업의 읽기 확인 후 기존 책임/성향 근거1회를 모의 기록한다. 능력 버튼을 눌러도 실제 숙련은 아직 미완료이고, 결과 읽기 확인 후 해당 행동을 기록한다. 이는 HTML 안의 모의 완료이며 Unity 연출 완료 검증은 아니다.",
        "이름 미인지라면 NAME_A02/A03 소개를 읽고 확인한 뒤 가이오만 이름 인지 상태가 된다. 현재 능력이 높아도 과거 SKIP에는 상위 수행·회상을 쓰지 않는다. 후속 정비/도착 미확인에는 기존 미확인 원문만 표시한다. 미리보기는 콜백을 소비하지 않는다.",
        "## 보상 계약 검토 — 미확정 수치를 만들지 않음",
        '보상 검토 근거: <mention-page url="https://app.notion.com/p/3f85072731a78112a184c2795356de54"/> · <mention-page url="https://app.notion.com/p/3d65072731a781e69581ce354e7bae2b"/> · <mention-page url="https://app.notion.com/p/3f05072731a78140a630e0bd6d230b77"/>',
        "첫 층은 지금 보이는 작업 결과·NPC 반응·이름 인지, 둘째는 다음 생활에서 실제 기여를 기억하는 반응, 셋째는 XP·도구·접근권·기회 같은 경제 보상이다. 이번 체험은 첫 두 층의 표시/입력 비교까지만 다룬다.",
        "현재 적용 기준 NONE18/18을 비교 중 유지한다. 모든 Core의 미래 보상0을 영구 확정한 뜻은 아니다. 다음 실험은 실제 수행에 연결된 소량 XP 또는 제공자가 줄 수 있는 도구/기회를 별도 변수로 비교한다. 구체 수치는 미정이다. 비Gold 보상은1~2개월 이내 실제 사용처와 대체 경로가 필요하다.",
        "추가 숙련 선택은 Job/Style 근거를 더하지 않는다. 자동 Trust·자동 신규 카드도 만들지 않는다. C01 XP를 제안하면 첫 전투 직전 능력치·실행/통찰/연결·여유를 다시 계산하고 기존 데모 전투 보장과 충돌하는지 확인해야 한다.",
        "## 원고 담당에게 전달할 구체 요청",
    ]
    for request in literary["writerRequests"]:
        page.extend([f"### {request['id']} — {request['priority']}", "대상: `" + "`, `".join(request["sourceBeatIds"]) + "`", request["request"]])
    page += ["### 새 선택 버튼 제안 전문", "아래는 UI 검토 문구다. 새 승인 대사나 원고 정본으로 승격하지 않는다."]
    page += ["공통 질문: 여기서 어떻게 마무리할까?", "A BASIC: 지렛대로 걸린 큰 가지를 빼낸다 / 남은 가지에 표시를 남기고 마무리한다", "A DEEP: 큰 가지를 빼고 수문 움직임까지 맞춘다 / 남은 가지에 표시를 남기고 마무리한다", "B BASIC: 돌을 옮겨 길가 밑부분을 더 받친다 / 받침과 표시를 두고 마무리한다"]
    page += ["## 68개 입력 맥락", "원문 결과는28개다. 자동28 + 직접40이며 직접40에는 자격이 있으나 사용을 건너뛴12맥락이 포함된다. 68개의 다른 원고를 새로 작성했다는 뜻은 아니다.", "|모드|책임|방법|이름|가능 숙련|결정|실제 결과|선택 수|\n|---|---|---|---|---|---|---|---|"]
    for s in contract["scenarios"]:
        page[-1] += f"\n|{s['mode']}|{s['role']}|{s['pole']}|{s['nameVariant']}|{s['capacityDepth']}|{s['decision']}|{s['expectedDepth']}|{s['expectedChoices']}|"
    page += ["## 검증 증거", "__QA_RESULT__", "## 실제 검증의 한계", "새 Unity 실행·본편 저장 재개·실제 연출 완료·생활 일정 후속 통합·정상 육성 도달·보상 경제·사용자 재미는 이번 HTML 검증 대상이 아니다. 기존 G2 28경로/저장/Windows 결과를 새 비교안의 Unity 검증으로 재사용하지 않는다.", "## 이번 체험이 재사용하는 원문 전문", "각 묶음의 화자와 원문을 그대로 보존했다. 생략 문구·전체 원문 대응은 이전 시안 정본에 있으며, 이번 결과·콜백을 포함한 표시 전문은 아래에 남긴다."]
    for group in candidate["presentationGroups"]:
        page.extend([f"### {group['id']} / {group['phase']}", "원문 beat: `" + "`, `".join(group["sourceBeats"]) + "`"])
        for f in group["fragments"]:
            speaker = "연출" if f["mode"] == "narration" else "나" if f["speaker"] == "PLAYER" else f["speaker"]
            page.append(speaker + " | " + f["text"])
    content = "\n\n".join(page)
    (ROOT / "notion_review_content.txt").write_text(content, encoding="utf-8")
    print(json.dumps({"readme": True, "writerRequests": len(literary['writerRequests']), "fullTextGroups": len(candidate['presentationGroups']), "notionCharacters": len(content)}, ensure_ascii=False))


if __name__ == "__main__":
    build()
