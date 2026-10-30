"""Merge the approved C01 manuscript into the isolated candidate, never Unity assets.

Only contiguous source spans are displayed. Whitespace at PDF line wraps can be
joined; no character, punctuation, dialogue, permanent ID, or graph is invented.
The complete sources, legacy presentation, excluded conflicting spans, and every
displayed line's source binding are retained in narrative-mapping.json.
"""

from __future__ import annotations

from copy import deepcopy
import hashlib
import json
from pathlib import Path
import re
import sys
from typing import Any

import yaml


TASK = Path(__file__).resolve().parent
PROJECT = TASK.parents[1]
CANDIDATE = TASK / "c01-phase7-candidate.json"
MANIFEST = TASK / "candidate-manifest.json"
EXCERPTS = TASK / "source-excerpts.json"
NOTION = TASK / "source-c01-dialogue-notion.json"
WIRING = PROJECT / "Tools/CoreCanonStaging_20261006/exact-wiring-review.json"
BASE = PROJECT / "Assets/_UDT3/Data/CoreEvents/C01_Test.asset"
MAPPING = TASK / "narrative-mapping.json"
PRECEDENCE = TASK / "CONTENT-PRECEDENCE.md"


def digest(raw: bytes) -> str:
    return hashlib.sha256(raw).hexdigest()


def read(path: Path) -> Any:
    return json.loads(path.read_text(encoding="utf-8"))


def write(path: Path, obj: Any) -> None:
    path.write_text(json.dumps(obj, ensure_ascii=False, indent=2) + "\n", encoding="utf-8", newline="\n")


def rel(path: Path) -> str:
    try:
        return path.resolve().relative_to(PROJECT).as_posix()
    except ValueError:
        return path.resolve().as_posix()


def sid(value: str = "") -> dict[str, str]:
    return {"value": value}


def id_of(obj: dict[str, Any], field: str) -> str:
    return (obj.get(field) or {}).get("value") or ""


def normalize_stable_values(obj: Any) -> Any:
    if isinstance(obj, list):
        return [normalize_stable_values(v) for v in obj]
    if isinstance(obj, dict):
        return {k: bool(v) if k in {"displayWhenLocked", "fallback"} else
                "" if k == "value" and v is None else normalize_stable_values(v)
                for k, v in obj.items()}
    return obj


def span(raw: str, display: str) -> dict[str, Any]:
    """Locate exact characters while permitting source PDF line-wrap whitespace."""
    if not display or "\n" in display:
        raise ValueError("Displayed spans must be nonempty and explicitly joined.")
    pattern = r"\s+".join(re.escape(part) for part in display.split(" "))
    match = re.search(pattern, raw)
    if match is None:
        raise ValueError("Missing exact approved source span: " + display)
    raw_span = match.group(0)
    if " ".join(raw_span.split()) != display:
        raise ValueError("Source span is not whitespace-only normalized: " + display)
    return {"startCharacter": match.start(), "endCharacterExclusive": match.end(),
            "startLine": raw.count("\n", 0, match.start()) + 1,
            "endLine": raw.count("\n", 0, match.end()) + 1,
            "rawSpan": raw_span, "rawSpanSha256": digest(raw_span.encode("utf-8")),
            "displayTextSha256": digest(display.encode("utf-8")),
            "normalization": "PDF_LINE_WRAP_WHITESPACE_ONLY" if raw_span != display else "NONE"}


class Authoring:
    def __init__(self, excerpts: dict[str, Any], notion: dict[str, Any], wiring: dict[str, Any], base: dict[str, Any]):
        self.excerpts, self.notion, self.wiring, self.base = excerpts, notion, wiring, base
        self.pages = {p["physicalPage"]: p for p in excerpts["pdf"]["excerpts"]}
        self.blocks: list[dict[str, Any]] = []
        self.bindings: list[dict[str, Any]] = []
        self.exclusions: list[dict[str, Any]] = []

    def proof(self, source: str, locator: Any, text: str) -> dict[str, Any]:
        if source == "pdf":
            page = self.pages[locator]
            proof = {"sourceKind": "OWNER_LOCKED_PDF", "sourcePath": self.excerpts["pdf"]["path"],
                     "sourceSha256": self.excerpts["pdf"]["sha256"], "physicalPage": locator,
                     "excerptPath": rel(EXCERPTS), "excerptKey": "pdf.excerpts[physicalPage=" + str(locator) + "].text",
                     "excerptTextSha256": page["extractedTextSha256"]}
            return {**proof, **span(page["text"], text)}
        if source == "notion":
            raw = self.notion["text"]
            return {"sourceKind": "APPROVED_EXISTING_NOTION_SCRIPT", "sourcePath": rel(NOTION),
                    "sourceSha256": digest(NOTION.read_bytes()), "sourceUrl": self.notion["url"],
                    "pageLastEditedAt": self.notion["pageLastEditedAt"], "section": locator,
                    **span(raw, text)}
        if source == "wiring":
            job = locator
            row_index, row = next((i, r) for i, r in enumerate(self.wiring["rows"])
                                  if r["eventId"] == "EV_CORE_C01" and r["jobDisplay"] == job)
            record = row["target"]["methodExecutionSource"]
            return {"sourceKind": "APPROVED_CURRENT_METHOD_SOURCE", "sourcePath": rel(WIRING),
                    "sourceSha256": digest(WIRING.read_bytes()),
                    "jsonKey": f"rows[{row_index}].target.methodExecutionSource.value",
                    "upstreamApprovalStatus": record["status"], "upstreamSources": record["sources"],
                    **span(record["value"], text)}
        raise ValueError("Unsupported source kind: " + source)

    def line(self, source: str, locator: Any, text: str, speaker: str = "", label: str = "연출",
             role: str = "SOURCE_NARRATION", note: str = "") -> dict[str, Any]:
        return {"speakerId": sid(speaker), "speakerLabel": label, "text": text,
                "_binding": {"text": text, "speakerId": speaker, "speakerLabel": label,
                             "displayRole": role, "source": self.proof(source, locator, text),
                             "selectionNote": note}}

    def pdf(self, page: int, text: str, speaker: str = "", label: str = "연출", **kwargs: Any) -> dict[str, Any]:
        return self.line("pdf", page, text, speaker, label, **kwargs)

    def old(self, section: str, text: str, speaker: str = "", label: str = "연출", **kwargs: Any) -> dict[str, Any]:
        return self.line("notion", section, text, speaker, label, **kwargs)

    def variant(self, lines: list[dict[str, Any]], choice: str = "", responsibility: bool = False) -> dict[str, Any]:
        return {"variantId": sid(), "priority": 100 if choice else 0,
                "conditionType": ("ACTIVE_RESPONSIBILITY_EQUALS" if responsibility else "ACTIVE_STYLE_CHOICE_EQUALS") if choice else "ALWAYS",
                "conditionKey": sid(choice), "conditionValue": "", "secondaryConditionType": "",
                "secondaryConditionKey": sid(), "secondaryConditionValue": "", "fallback": not bool(choice), "lines": lines}

    def add(self, node: str, variants: list[dict[str, Any]], dialogue: str = "") -> None:
        self.blocks.append({"dialogueBlockId": sid(dialogue), "sourceNodeId": sid(node if not dialogue else ""), "variants": variants})

    def one(self, node: str, lines: list[dict[str, Any]], dialogue: str = "") -> None:
        self.add(node, [self.variant(lines)], dialogue)

    def exclude(self, page: int, text: str, reason: str) -> None:
        self.exclusions.append({"text": text, "active": False, "disposition": "HISTORICAL_SOURCE_PRESERVED_NOT_DISPLAYED",
                                "source": self.proof("pdf", page, text), "reason": reason,
                                "prioritySourcePhysicalPages": [9, 12, 112]})

    def preserve(self, dialogue: str, append: list[dict[str, Any]] | None = None) -> None:
        base_index, original = next((i, b) for i, b in enumerate(self.base["dialoguePresentationBlocks"])
                                   if id_of(b, "dialogueBlockId") == dialogue)
        block = normalize_stable_values(deepcopy(original))
        for vi, variant in enumerate(block["variants"]):
            for li, line in enumerate(variant["lines"]):
                if dialogue == "DLG_C01_NAME_BEAT":
                    proof = self.proof("notion", "# 10. NAME RECOGNITION BEAT", line["text"])
                else:
                    proof = {"sourceKind": "UNCHANGED_APPROVED_EXISTING_CALLBACK", "sourcePath": rel(BASE),
                             "sourceSha256": digest(BASE.read_bytes()),
                             "serializedFieldPath": f"dialoguePresentationBlocks[{base_index}].variants[{vi}].lines[{li}]",
                             "displayTextSha256": digest(line["text"].encode("utf-8")),
                             "preservation": "EXACT_EXISTING_SPEAKER_TEXT_VARIANT_AND_CONDITIONS"}
                line["_binding"] = {"text": line["text"], "speakerId": id_of(line, "speakerId"),
                                    "speakerLabel": line["speakerLabel"], "displayRole": "PRESERVED_EXISTING_LINE",
                                    "source": proof, "selectionNote": "Existing permanent IDs and predicate order retained."}
            if append:
                variant["lines"].extend(deepcopy(append))
        self.blocks.append(block)

    def finish(self) -> None:
        for bi, block in enumerate(self.blocks):
            for vi, variant in enumerate(block["variants"]):
                for li, line in enumerate(variant["lines"]):
                    proof = line.pop("_binding")
                    self.bindings.append({"jsonPointer": f"/dialoguePresentationBlocks/{bi}/variants/{vi}/lines/{li}",
                                          "dialogueBlockId": id_of(block, "dialogueBlockId"),
                                          "sourceNodeId": id_of(block, "sourceNodeId"),
                                          "variantId": id_of(variant, "variantId"),
                                          "conditionType": variant.get("conditionType") or "",
                                          "conditionKey": id_of(variant, "conditionKey"), **proof})


def author(a: Authoring) -> None:
    p, n = a.pdf, a.old
    # Common spine: actual screenplay text, never Story Function/Guard metadata.
    a.one("N_C01_OPEN_00", [
        p(14, "며칠 비가 그친 뒤. 젖은 흙과 물방울이 남은 풀, 평소보다 높은 공동 물길. 네 친구가 농로를 따라 걷는다."),
        p(14, "비는 그쳤는데 물은 아직 많네.", "FRIEND_TIMOTHY", "디모데", role="SPOKEN_DIALOGUE"),
        p(14, "그러니까 가장자리로 가지 마.", "FRIEND_DEBORAH", "드보라", role="SPOKEN_DIALOGUE"),
        p(14, "그 말, 디모데한테 하는 거 맞지?", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE"),
        p(14, "나 아직 아무 데도 안 갔거든.", "FRIEND_TIMOTHY", "디모데", role="SPOKEN_DIALOGUE"),
        n("SCENE 00", "짧은 웃음 뒤 멀리서 수레 방울과 말발굽 소리.")
    ], "DLG_C01_OPEN_WALK")
    a.one("N_C01_SIGNAL_01", [
        n("SCENE 01", "앞쪽 가이오의 말이 갑자기 속도를 줄이고 고개를 젖힌다. 수레가 멈춘다."),
        p(14, "워, 워. 잠깐.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE"),
        n("SCENE 01", "가이오가 고삐를 잡고 내려서 젖은 노면을 본다. 그 순간 물목 쪽에서 둔탁한 소리. 큰 가지가 돌 사이에 더 깊게 끼고 잔가지가 한꺼번에 엉킨다."),
        n("SCENE 01", "낮은 둑을 넘은 물이 농로 쪽으로 얕게 번진다."),
        p(14, "어, 잠깐! 뒤로!", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE"),
        n("SCENE 01", "아래쪽에서 올라오던 주민 한 명이 발을 헛디딘다."),
        p(14, "괜찮아요? 잠깐 앉아보세요. 손목부터 볼게요.", "FRIEND_DEBORAH", "드보라", role="SPOKEN_DIALOGUE"),
        n("SCENE 01", "가이오는 수레에 고임목을 대고 말을 진정시킨다."),
        p(14, "말 옆으로 오지 마. 수레는 내가 잡을게.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE")
    ], "DLG_C01_SIGNAL_CART_STOPS")
    a.one("N_C01_AUTONOMY_02", [
        n("SCENE 02", "이쪽으로 오세요. 가장자리는 밟지 마세요.", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE"),
        n("SCENE 02", "우리야가 무른 가장자리 쪽으로 가려는 주민을 안쪽으로 보낸다."),
        n("SCENE 02", "천천히 움직여보세요. 아프면 바로 말하고요.", "FRIEND_DEBORAH", "드보라", role="SPOKEN_DIALOGUE"),
        n("SCENE 02", "드보라가 다친 주민의 손목·무릎을 살핀다."),
        n("SCENE 02", "디모데는 물길 옆 조금 높은 곳으로 몇 걸음 움직여 넘친 물과 주변 홈을 살핀다."),
        n("SCENE 02", "위쪽 물은 계속 내려오고 있어. 여기서 넘친 물도 아직 흐르고 있고.", "FRIEND_TIMOTHY", "디모데", role="SPOKEN_DIALOGUE")
    ], "DLG_C01_ACTOR_AUTONOMY")
    a.one("N_C01_RESP_03", [n("SCENE 03", "아직 손이 필요한 일이 보인다.")])

    # Stable A is Artisan, stable B is Guardian; PDF display-order A/B is not an ID alias.
    a.one("N_C01_A_APPROACH", [
        n("A-01", "Player는 물목 쪽으로 간다. 가이오는 수레 쪽에서 한 번 쳐다본다."),
        n("A-01", "수문 쪽은 무리하지 마. 지금 보이는 것부터 해.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE"),
        n("A-01", "작은 가지와 잎, 돌 사이로 물이 조금씩 새고 있다."),
        p(16, "안전한 작업 위치가 확보되고 걸린 가지, 돌, 수문 걸림 상태가 실제로 드러나, 같은 복구 책임 안에서 작업 방식을 고를 수 있는 순간.", role="CURRENT_SCENE_TRIGGER")
    ], "DLG_C01_A_APPROACH")
    a.one("N_C01_B_APPROACH", [
        n("B-01", "Player가 농로 가장자리 쪽으로 간다. 우리야는 사람 접근을 막고 있지만 직접 보강하지 않는다."),
        n("B-01", "사람은 내가 안쪽으로 보낼게. 가장자리는 계속 깎이고 있어.", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE"),
        a.line("wiring", "수호자", "첫 약한 지점을 받쳐 안전선을 만든 뒤 물살이 옆 구간을 다시 압박.", role="CURRENT_SCENE_TRIGGER", note="Current Method trigger supplies the already-established first safety support before J/P choice; no Stat action is implied.")
    ])
    a.one("N_C01_C_APPROACH", [
        n("C-01", "Player가 가이오 수레 쪽으로 간다. 가이오는 수레를 계속 고정한 채 표시된 짐을 가리킨다."),
        n("C-01", "오늘 꼭 내려가야 하는 건 저 씨앗하고 생활물자야. 나머진 여기 있어도 돼.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE"),
        n("C-01", "건너편에 작은 손수레와 마른 인계 지점이 보인다."),
        p(17, "지금 꼭 보낼 물자, 건널 수 있는 사람, 손수레, 임시 인계 지점이 모두 확인되어 실제 전달 흐름을 짜야 하는 순간.", role="CURRENT_SCENE_TRIGGER")
    ])
    a.one("N_C01_D_APPROACH", [
        n("D-01", "Player가 젖은 구간보다 아래쪽의 안전한 농로로 움직인다. 걸어서 올라오는 주민과 작은 손수레를 끄는 주민이 아직 상황을 모른 채 다가온다."),
        n("D-01", "멀리서 가이오가 짧게 외친다."),
        n("D-01", "굽은 데 들어오기 전에 알려줘! 수레는 지금 못 지나가!", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE"),
        p(18, "통행 가능, 금지 범위가 확정되고 서로 다른 방향에서 들어올 첫 수신자들이 확인되어, 같은 사실을 어떤 방식으로 전달할지 정해야 하는 순간.", role="CURRENT_SCENE_TRIGGER")
    ])

    # Phase III/IV specifically supersedes the conflicting pre-Stat removal claims.
    a.exclude(16, "가장 크게 걸린 가지 제거", "Part III still leaves a thick branch between guide and stone until the actual Craft16 action. No claim that differently-worded branches are distinct objects is made.")
    a.exclude(16, "연결 중심 가지 해제", "Pre-Stat removal would consume the explicitly remaining branch; retain the approved Part III action boundary.")
    a.exclude(16, "아까 걸린 건 이제 안 남았어.", "This all-cleared response conflicts with the remaining Basic branch and later concealed guide/pin catch.")
    a.exclude(16, "수문 주변 개별 막힘이 정리되어 각 부품이 제자리에서 움직인다.", "This all-components-restored claim preempts the Part III/IV residual guide/pin adjustment.")
    a.exclude(16, "여러 막힘을 전부 따로 치운 모습보다 연결을 끊어 흐름이 한 번에 열린 흔적이 보인다.", "This residue reasserts the removed central-branch-release achievement; keep the explicit remaining Basic branch instead.")
    artisan_trigger = "물 흐름이 기본적으로 회복된 뒤에도 굵은 가지 하나가 수문 가이드와 돌 사이에 비스듬히 끼어 있다."
    a.add("N_C01_A_STYLE_RESULT", [
        a.variant([
            p(16, "수문 앞에서 가지, 느슨한 돌, 걸쇠를 차례로 손으로 흔들어 본다."),
            p(16, "흐름을 막는 돌 이동", role="ACTION_BEAT"),
            p(16, "수문 걸쇠를 직접 움직여 끝까지 열리는지 확인.", role="ACTION_BEAT", note="An opening test, not a claim that all catches are already removed."),
            p(16, "좁아졌던 물목이 열리고 물이 정상 방향으로 빠진다."),
            n("A-02 공통 Basic Outcome", "오, 내려간다.", "FRIEND_TIMOTHY", "디모데", role="SPOKEN_DIALOGUE", note="Existing approved common flow response; conflicting all-clear S response is archived."),
            p(112, artisan_trigger, role="CURRENT_BASIC_TRIGGER"),
            n("A-02 공통 Basic Outcome", "거기 큰 건 함부로 당기지 마. 지금도 물은 빠지니까.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE")
        ], "CHO_C01_A_STYLE_S"),
        a.variant([
            p(16, "수문 바로 앞이 아니라 위, 아래 물높이와 소용돌이를 번갈아 본다."),
            p(16, "가지 묶음이 돌 틈과 수문 모서리를 함께 잡는 연결 확인", role="ACTION_BEAT"),
            p(16, "수문을 조금 움직여 물길 전체가 이어지는지 확인", role="ACTION_BEAT"),
            p(16, "남은 돌 정리.", role="ACTION_BEAT"),
            p(16, "여기 하나 풀리니까 저쪽도 같이 내려간다.", "FRIEND_TIMOTHY", "디모데", role="SPOKEN_DIALOGUE", note="A local flow change does not assert that the remaining thick branch was removed."),
            p(16, "물이 정상 물목으로 흐른다.", note="Select the literal scene-content span; omit the design comparison prefix 'A와 동일하게'."),
            p(112, artisan_trigger, role="CURRENT_BASIC_TRIGGER"),
            n("A-02 공통 Basic Outcome", "거기 큰 건 함부로 당기지 마. 지금도 물은 빠지니까.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE")
        ], "CHO_C01_A_STYLE_N")
    ])
    guardian_trigger = "안전선과 기본 보강이 이미 완성된 뒤, 안전선 안쪽 아래의 큰 들돌이 추가 받침으로 쓸 수 있게 드러난다."
    a.add("N_C01_B_BASIC_GATE", [
        a.variant([
            p(15, "단단한 지면에서 무른 가장자리까지 눈으로 선을 잇고, 밟지 않을 끝점을 세 군데 먼저 잡는다."),
            p(15, "위쪽 기준점 표식", role="ACTION_BEAT"),
            p(15, "선 안쪽 약한 지점 보강", role="ACTION_BEAT"),
            p(15, "마지막 표식을 아래쪽 단단한 지면에 놓고 선 전체 확인.", role="ACTION_BEAT"),
            p(15, "여기 안쪽은 비워두면 되겠네.", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE"),
            p(15, "무른 가장자리는 더 무너지지 않고, 주민이 밟지 않을 범위가 한눈에 보인다."),
            p(15, "세 표식이 한 줄로 이어지고 그 안쪽에 보강 흔적이 남는다.", role="RESIDUE_SHOT"),
            p(112, guardian_trigger, role="CURRENT_BASIC_TRIGGER")
        ], "CHO_C01_B_STYLE_J"),
        a.variant([
            p(15, "새로 깎이는 가장 약한 한 곳에 먼저 몸을 낮추고 받침을 댄다."),
            p(15, "첫 약한 지점 보강", role="ACTION_BEAT"),
            p(15, "물이 옆으로 파고드는 것을 보고 경계표시 이동", role="ACTION_BEAT"),
            p(15, "물살이 잦아드는 방향을 따라 필요한 만큼 다음 받침과 표시 추가.", role="ACTION_BEAT"),
            p(15, "좋아, 저쪽은 더 안 먹히네.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE"),
            p(15, "약한 가장자리가 버티고, 주민이 피해야 할 범위가 분명해진다.", note="Literal scene span, with the authoring comparison prefix omitted."),
            p(15, "표식선은 곧지 않지만 실제 물살을 따라 필요한 곳에만 이어져 있다.", role="RESIDUE_SHOT"),
            p(112, guardian_trigger, role="CURRENT_BASIC_TRIGGER")
        ], "CHO_C01_B_STYLE_P")
    ])
    a.add("N_C01_C_EXECUTE", [
        a.variant([
            p(17, "씨앗, 생활물자, 작업 소모품을 작은 손수레 단위로 먼저 세 묶음으로 나눈다."),
            p(17, "지금 작업에 필요한 묶음에 첫 표식", role="ACTION_BEAT"),
            p(17, "인계 지점 옆에 두 번째, 세 번째 묶음 순서대로 대기", role="ACTION_BEAT"),
            p(17, "첫 손수레 도착 시 정한 차례대로 전달.", role="ACTION_BEAT"),
            p(17, "그다음 것도 여기서 받으면 되겠네.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE"),
            p(17, "필요한 물자가 작업 구역에 끊기지 않고 전달된다."),
            p(17, "인계 지점에 다음 순서가 보이는 작은 묶음들이 남는다.", role="RESIDUE_SHOT")
        ], "CHO_C01_C_STYLE_J"),
        a.variant([
            p(17, "가장 급한 씨앗, 소모품만 작은 손수레 한 번 분량으로 먼저 넘긴다."),
            p(17, "첫 묶음이 작업 구역에서 어떻게 나뉘는지 확인", role="ACTION_BEAT"),
            p(17, "예상보다 빨리 쓰이는 품목과 남는 품목 확인", role="ACTION_BEAT"),
            p(17, "두 번째 묶음 수량을 사용량에 맞춰 다시 구성.", role="ACTION_BEAT"),
            p(17, "이건 충분해. 끈만 조금 더 있으면 돼.", label="건너편 주민", role="SPOKEN_DIALOGUE"),
            p(17, "필요한 물자가 끊기지 않고 이어진다.", note="Literal scene span, with the authoring comparison prefix omitted."),
            p(17, "인계 지점에는 큰 대기 묶음 대신 다음 전달용으로 다시 묶은 작은 꾸러미가 남는다.", role="RESIDUE_SHOT")
        ], "CHO_C01_C_STYLE_P")
    ])
    a.add("N_C01_D_EXECUTE", [
        a.variant([
            p(18, "접근하는 주민에게 사람 가능 / 큰 수레 금지 / 재개 시점 확인 중의 세 상태를 분명히 나눈다."),
            n("D-T 실행", "수레는 지금 지나갈 수 없고, 사람은 조심하면 건널 수 있어요. 다시 열리는 시간은 아직 정해지지 않았어요.", "PLAYER", "[PLAYER_NAME]", role="SPOKEN_DIALOGUE", note="Preserve the existing approved player line; no new response is authored."),
            p(18, "첫 수신자에게 같은 순서", role="ACTION_BEAT"),
            p(18, "뒤따르는 사람에게도 동일한 순서로 반복.", role="ACTION_BEAT"),
            p(18, "수레는 여기서 멈추고 사람만 가면 되는 거지?", label="손수레 주민", role="SPOKEN_DIALOGUE"),
            p(18, "접근하는 사람들이 위험 구간에 잘못 들어가지 않는다."),
            p(18, "서로 다른 수신자에게도 같은 세 정보가 동일하게 남는다.", role="RESIDUE_SHOT")
        ], "CHO_C01_D_STYLE_T"),
        a.variant([
            p(18, "먼저 상대가 걸어서 가는지 수레와 함께 가는지 확인한다."),
            n("D-F 실행", "어디로 가세요? 손수레도 같이 건너야 하나요?", "PLAYER", "[PLAYER_NAME]", role="SPOKEN_DIALOGUE", note="Preserve the existing approved player question."),
            p(18, "보행자에게 통행 가능부터 전달", role="ACTION_BEAT"),
            p(18, "수레 이용자에게 수레 금지부터 전달", role="ACTION_BEAT"),
            p(18, "두 경우 모두 나머지 통행 사실과 재개 미정까지 빠짐없이 전달.", role="ACTION_BEAT"),
            p(18, "가이오가 멀리서 수레가 안전한 곳에 멈춘 것을 보고 고개만 끄덕인다.", note="Silent scene action, not an invented spoken line or NPC portrait turn."),
            p(18, "모든 수신자가 같은 사실 범위를 이해하고 안전하게 행동한다.", note="Literal scene span, with the authoring comparison prefix omitted."),
            p(18, "사람마다 첫 문장은 다르지만 최종적으로 가진 사실은 같다.", role="RESIDUE_SHOT")
        ], "CHO_C01_D_STYLE_F")
    ])

    # Actual optional Stat actions and result depths; no gate-owned bonus Evidence.
    a.one("N_C01_A_BASIC_ACTION", [
        p(112, "현장 지렛대와 받침을 이용해 걸린 힘을 풀고 굵은 가지를 수문 구조를 손상하지 않게 빼낸다.", role="ACTUAL_BASIC_ACTION"),
        n("A-03", "물이 한층 더 시원하게 내려간다."),
        n("A-03", "좋아. 수문 쪽은 안 상했네.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE")
    ])
    a.one("N_C01_A_DEEP_GATE", [
        p(112, "재주16으로 굵은 가지를 제거한 뒤 수문을 움직여보니, 가지가 눌러 가리고 있던 기존 하단 가이드와 핀 한쪽의 걸림이 비로소 드러난다.", role="CURRENT_DEEP_CAUSAL_TRIGGER")
    ])
    a.one("N_C01_A_DEEP_ACTION", [
        p(112, "수문을 짧게 열고 닫아 걸리는 지점을 확인하고, 새 부품 없이 기존 핀·가이드·받침의 맞물림만 조정한 뒤 완전 개폐를 다시 시험한다.", role="ACTUAL_DEEP_ACTION"),
        n("A-04", "응. 이 정도면 내일 다시 볼 때도 편하겠어.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE")
    ])
    a.one("N_C01_B_BASIC_ACTION", [
        p(112, "큰 들돌을 옮겨 약해진 밑부분 한 곳을 더 받친다.", role="ACTUAL_BASIC_ACTION"),
        n("B-03", "잠깐, 끝은 같이 맞출게.", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE"),
        n("B-03", "돌이 자리를 잡는다."),
        n("B-03", "됐다. 이제 여기선 빠져나오자.", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE")
    ])
    a.one("N_C01_A_RESULT_BASIC_SKIPPED", [
        n("A-03 재주16 미수행", "Player는 무리하지 않는다. 주변 잔가지만 정리하고 표시를 남긴다.", role="RESULT_NONE")
    ])
    a.one("N_C01_A_RESULT_BASIC", [
        p(112, "기본 흐름 위에 물길이 조금 더 시원해지고 수문 구조는 손상되지 않는다.", role="RESULT_BASIC")
    ])
    a.one("N_C01_A_RESULT_DEEP", [
        p(112, "같은 수문이 기존 가이드 안에서 한 번의 완전 개폐를 부드럽게 마친다.", role="RESULT_DEEP")
    ])
    a.one("N_C01_B_RESULT_STYLE_ONLY", [
        p(15, "무른 가장자리는 더 무너지지 않고, 주민이 밟지 않을 범위가 한눈에 보인다.", role="RESULT_NONE")
    ])
    a.one("N_C01_B_RESULT_BASIC", [
        p(112, "기존 안전선은 그대로 유지되고, 들돌 하나가 밑부분의 추가 받침으로 남는다.", role="RESULT_BASIC")
    ])
    a.one("N_C01_C_RESULT", [
        n("C-02 공통 Basic Outcome", "필요한 씨앗과 생활물자가 건너편 작은 손수레에 실린다. 손수레가 아래 농경지 쪽으로 다시 움직이기 시작한다.", role="RESULT_NONE"),
        n("C-02 공통 Basic Outcome", "내려갈 건 갔네. 그럼 됐어.", "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE")
    ])
    a.one("N_C01_D_RESULT", [
        n("D-02 공통 Basic Outcome", "걸어가는 주민은 조심해 건널 수 있음을 알고, 손수레 주민은 젖은 구간에 들어가기 전에 멈춘다.", role="RESULT_NONE"),
        n("D-02 공통 Basic Outcome", "알겠어요. 여기서 기다릴게요.", label="주민", role="SPOKEN_DIALOGUE")
    ])

    # The unselected responsibilities get only the approved minimal life recovery.
    parallel = {
        "A": "안전해진 뒤 주민이 눈에 보이는 잔가지와 느슨한 돌을 조금씩 치워 물이 다시 빠진다.",
        "B": "우리야가 사람 접근을 막는 동안 주민들이 안쪽에서 단순 돌과 흙을 놓아 큰 유실을 막는다.",
        "C": "가이오가 표시된 필수 짐을 알려주고 주민들이 몇 묶음씩 나눠 건너편으로 옮긴다.",
        "D": "아래쪽 주민이 현장을 직접 확인한 뒤 뒤따르는 사람에게 `수레는 지금 못 지나간다`고 알려준다."
    }
    # One/two cuts is an existing explicit display contract, not complete Job credit.
    montage = {"A": ["B", "C"], "B": ["A", "D"], "C": ["A", "B"], "D": ["A", "C"]}
    branch_coachman = {
        "A": "물은 다시 빠지네. 저쪽은 내일 한 번 더 봐야겠어.",
        "B": "가장자리는 버티겠네. 수레는 오늘 무리하지 말자.",
        "C": "내려갈 짐은 먼저 갔네. 수레는 여기서 기다리고.",
        "D": "아래쪽도 알았으니 괜히 들어오는 수레는 없겠네."
    }
    recoveries = []
    for branch in "ABCD":
        lines = [n("# 7. COMMON RECOVERY", parallel[other], role="UNSELECTED_MINIMAL_LIFE_RECOVERY") for other in montage[branch]]
        lines += [
            p(18, "물소리가 잦아들고 말과 수레가 안정되며 필요한 물자와 통행 정보가 다시 흐르기 시작한다."),
            p(18, "이제 천천히 일어나볼래요? 어지러우면 바로 다시 앉고요.", "FRIEND_DEBORAH", "드보라", role="SPOKEN_DIALOGUE"),
            n("# 8. COMMON RECONVERGENCE", "주민이 조심스럽게 일어난다."),
            p(18, "여긴 오늘 수레로 지나가면 안 되겠다.", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE"),
            p(18, "아까보다 훨씬 내려갔어.", "FRIEND_TIMOTHY", "디모데", role="SPOKEN_DIALOGUE"),
            n("# 8. COMMON RECONVERGENCE", branch_coachman[branch], "NPC_COACHMAN", "가이오", role="SPOKEN_DIALOGUE")
        ]
        recoveries.append(a.variant(lines, "CHO_C01_RESP_" + branch, responsibility=True))
    a.add("N_C01_RECOVERY_00", recoveries)

    # Complete enters/commits before the UI callback. Keep all closing lines before it.
    closing = [
        p(19, "주민이 이름을 한번 되짚은 뒤 자기 짐을 챙긴다. 네 친구도 평소 리듬으로 자리를 떠난다.", role="COMMON_CLOSING"),
        p(19, "가자. 여기서 더 서 있으면 우리도 길 막겠다.", "FRIEND_TIMOTHY", "디모데", role="SPOKEN_DIALOGUE"),
        p(19, "그건 맞아.", "FRIEND_URIYA", "우리야", role="SPOKEN_DIALOGUE"),
        p(19, "다친 사람 두고 먼저 가지만 마.", "FRIEND_DEBORAH", "드보라", role="SPOKEN_DIALOGUE")
    ]
    a.preserve("DLG_C01_NAME_BEAT", closing)
    a.preserve("DLG_COACHMAN_C01_HISTORY_CALLBACK")
    a.preserve("DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK")
    a.finish()


def validate(packet: dict[str, Any], original: dict[str, Any], base: dict[str, Any], a: Authoring) -> None:
    original_fields = {k: v for k, v in original.items() if k != "dialoguePresentationBlocks"}
    merged_fields = {k: v for k, v in packet.items() if k != "dialoguePresentationBlocks"}
    if original_fields != merged_fields:
        raise ValueError("The manuscript merger may change only dialoguePresentationBlocks.")
    if len(packet["nodes"]) != 31 or len(packet["completionPayloads"]) != 7:
        raise ValueError("Expected unchanged 31-node/7-result graph.")
    allowed_nodes = {id_of(n, "nodeId") for n in packet["nodes"]}
    allowed_dialogues = {id_of(b, "dialogueBlockId") for b in base["dialoguePresentationBlocks"]} - {""}
    allowed_variants = {id_of(v, "variantId") for b in base["dialoguePresentationBlocks"] for v in b["variants"]} - {""}
    allowed_speakers = {id_of(l, "speakerId") for b in base["dialoguePresentationBlocks"] for v in b["variants"] for l in v["lines"]}
    choices = {id_of(s[field], "choiceId") for s in packet["styleChoiceSets"] for field in ["optionLeft", "optionRight"]}
    excluded = {e["text"] for e in a.exclusions}
    seen = set()
    for block in packet["dialoguePresentationBlocks"]:
        node, dlg = id_of(block, "sourceNodeId"), id_of(block, "dialogueBlockId")
        key = (node, dlg)
        if key in seen:
            raise ValueError("Duplicate presentation binding: " + repr(key))
        seen.add(key)
        if node and node not in allowed_nodes or dlg and dlg not in allowed_dialogues or not (node or dlg):
            raise ValueError("Unapproved permanent dialogue/node binding.")
        for v in block["variants"]:
            if id_of(v, "variantId") and id_of(v, "variantId") not in allowed_variants:
                raise ValueError("No new permanent variant ID may be authored.")
            if v["conditionType"] == "ACTIVE_STYLE_CHOICE_EQUALS" and id_of(v, "conditionKey") not in choices:
                raise ValueError("Presentation uses a legacy/unapproved Style choice.")
            for line in v["lines"]:
                if id_of(line, "speakerId") not in allowed_speakers:
                    raise ValueError("Unapproved speaker ID.")
                if line["text"] in excluded:
                    raise ValueError("Conflicting historical claim leaked into the active manuscript.")
                if any(word in line["text"] for word in ["Stat Handoff", "StyleEvidence", "JobEvidence", "Branch Reconvergence", "Guard.", "A와 동일하게"]):
                    raise ValueError("Design metadata leaked into player display.")
    name = next(b for b in packet["dialoguePresentationBlocks"] if id_of(b, "dialogueBlockId") == "DLG_C01_NAME_BEAT")
    legacy_name = normalize_stable_values(next(b for b in base["dialoguePresentationBlocks"] if id_of(b, "dialogueBlockId") == "DLG_C01_NAME_BEAT"))
    for actual, old in zip(name["variants"], legacy_name["variants"]):
        if actual["lines"][:-4] != old["lines"] or {k:v for k,v in actual.items() if k != "lines"} != {k:v for k,v in old.items() if k != "lines"}:
            raise ValueError("Existing Name variants/predicates were changed.")
    for dlg in ["DLG_COACHMAN_C01_HISTORY_CALLBACK", "DLG_COACHMAN_C01_RELATION_MEMORY_CALLBACK"]:
        actual = next(b for b in packet["dialoguePresentationBlocks"] if id_of(b, "dialogueBlockId") == dlg)
        old = normalize_stable_values(next(b for b in base["dialoguePresentationBlocks"] if id_of(b, "dialogueBlockId") == dlg))
        if actual != old:
            raise ValueError("Approved existing callback was changed: " + dlg)
    if any(id_of(b, "sourceNodeId") == "N_C01_COMPLETE" for b in packet["dialoguePresentationBlocks"]):
        raise ValueError("Closing must precede COMPLETE's immediate callback.")
    if len(a.bindings) != sum(len(v["lines"]) for b in a.blocks for v in b["variants"]):
        raise ValueError("A displayed line lacks source provenance.")


def main() -> None:
    packet, manifest, excerpts, notion, wiring = read(CANDIDATE), read(MANIFEST), read(EXCERPTS), read(NOTION), read(WIRING)
    if manifest["scope"] != "LATEST_C01_CANDIDATE" or manifest["liveImportAccepted"]:
        raise ValueError("Only the isolated latest C01 candidate is supported.")
    if digest(CANDIDATE.read_bytes()) != manifest["candidateSha256"]:
        raise ValueError("Candidate differs from the manifest's reviewed payload hash.")
    if digest(BASE.read_bytes()) != manifest["baseAssetSha256"]:
        raise ValueError("Existing production asset no longer matches the approved base.")
    for source in manifest["sources"]:
        path = Path(source["path"])
        if not path.is_absolute():
            path = PROJECT / path
        if digest(path.read_bytes()) != source["sha256"]:
            raise ValueError("Stale source SHA before authoring: " + str(path))
    pdf_path, choices_path = Path(excerpts["pdf"]["path"]), Path(excerpts["choicesTxt"]["path"])
    for path, expected in [(pdf_path, excerpts["pdf"]["sha256"]), (choices_path, excerpts["choicesTxt"]["sha256"])]:
        if digest(path.read_bytes()) != expected:
            raise ValueError("Approved original source hash mismatch: " + str(path))
    for page in excerpts["pdf"]["excerpts"]:
        if digest(page["text"].encode("utf-8")) != page["extractedTextSha256"]:
            raise ValueError("Approved excerpt text changed at physical page " + str(page["physicalPage"]))
    raw_base = BASE.read_text(encoding="utf-8")
    base = yaml.safe_load("\n".join(line for line in raw_base.splitlines() if not line.startswith("%") and not line.startswith("--- !u!")))["MonoBehaviour"]
    packet = normalize_stable_values(packet)
    original = deepcopy(packet)
    authoring = Authoring(excerpts, notion, wiring, base)
    author(authoring)
    packet["dialoguePresentationBlocks"] = authoring.blocks
    validate(packet, original, base, authoring)
    mapping = {
        "scope": "LATEST_C01_CANDIDATE_MANUSCRIPT_ONLY", "status": "ALL_ACTIVE_LINES_SOURCE_BOUND_RUNTIME_AND_RENDER_ACCEPTANCE_PENDING",
        "newPermanentDialogueIds": [], "newPermanentVariantIds": [], "newSpeakerIds": [],
        "sourceTextEdits": "NONE_EXCEPT_PDF_LINE_WRAP_WHITESPACE_JOINING_AND_EXACT_CONTIGUOUS_SPAN_SELECTION",
        "location": {"eventLocationId": id_of(packet, "locationId"), "approvedDisplayLocation": "외곽 농로 · 공동 물길 건넘목",
                     "source": authoring.proof("pdf", 14, "외곽 농로 · 공동 물길 건넘목"),
                     "scenePolicy": "The unchanged 31 nodes keep their existing sceneLocationId values; the event's approved Location is the fallback. No off-location scene or new Location ID is authored."},
        "sourcePriority": [authoring.proof("pdf", 9, "Part I과 Part III/IV의 현재 정본 상태가 우선합니다."),
                           authoring.proof("pdf", 12, "통합 Full Draft의 연출·대사·Stat은 후속 정본과 충돌하면 Migration / Historical source로만 사용")],
        "stableBranchIdentity": {"A": "JOB_ARTISAN", "B": "JOB_GUARDIAN", "C": "JOB_TRADER", "D": "JOB_MESSENGER"},
        "pdfDisplayOrderIsNotStableIdReassignment": True,
        "methodToNode": {"A/S": "N_C01_A_STYLE_RESULT", "A/N": "N_C01_A_STYLE_RESULT",
                         "B/J": "N_C01_B_BASIC_GATE", "B/P": "N_C01_B_BASIC_GATE",
                         "C/J": "N_C01_C_EXECUTE", "C/P": "N_C01_C_EXECUTE",
                         "D/T": "N_C01_D_EXECUTE", "D/F": "N_C01_D_EXECUTE"},
        "basicDeepBoundaries": {"artisanBasicTrigger": "N_C01_A_STYLE_RESULT", "artisanBasicAction": "N_C01_A_BASIC_ACTION",
                                "artisanDeepCausalTrigger": "N_C01_A_DEEP_GATE", "artisanDeepAction": "N_C01_A_DEEP_ACTION",
                                "guardianBasicTrigger": "N_C01_B_BASIC_GATE", "guardianBasicAction": "N_C01_B_BASIC_ACTION",
                                "actualBasicBeforeDeep": True, "guardianDeep": "NONE", "traderStat": "NONE", "messengerStat": "NONE"},
        "completionDisplayBoundary": {"closingSourcePhysicalPage": 19, "closingAppendedTo": "DLG_C01_NAME_BEAT",
                                      "existingVariants": ["DLG_C01_NAME_KNOWN_VARIANT", "DLG_C01_NAME_ASK_VARIANT"],
                                      "preservedOriginalVariantLines": True, "commonClosingLineCountPerVariant": 4,
                                      "nextNodeAfterLastClosing": "N_C01_COMPLETE",
                                      "reason": "COMPLETE enters/commits before the integrated UI onCompleted hook, so no required manuscript is assigned to COMPLETE."},
        "resultBindings": [{"resultNodeId": id_of(p, "sourceResultNodeId"), "resultStateId": id_of(p, "resultStateId"), "statVariantId": id_of(p, "statVariantId")}
                           for p in packet["completionPayloads"]],
        "activeLineCount": len(authoring.bindings), "activeBlockCount": len(authoring.blocks),
        "activeLineBindings": authoring.bindings, "historicalConflictArchive": authoring.exclusions,
        "completeOriginalSourceExcerpts": excerpts,
        "completeExistingNotionManuscript": notion,
        "completeLegacyPresentationArchive": base["dialoguePresentationBlocks"],
        "unshownDesignMetadataPolicy": "Do not display Story Function, Canon Guard, Job/Style Evidence, Guard, Handoff, diagnostic table labels, or comparison prefix A와 동일하게. Actual scene actions/observations, literal quoted dialogue, and Part III/IV scene Triggers are shown.",
        "canonGaps": [],
        "limitations": ["Source binding is a reviewable text provenance audit, not new Owner approval or live save migration acceptance.",
                        "The existing callback blocks are preserved from the original approved production asset, not reauthored from latest Method text.",
                        "Source-backed narration is a temporary display of scene actions; camera/sprite/audio realization is still presentation work.",
                        "Runtime 14-path/7-result/resume exactly-once and visual legibility need the root's isolated Unity acceptance."]
    }
    write(MAPPING, mapping)
    md = """# C01 Phase7 candidate content precedence — 2026-10-06

이 자료는 별도 C01 후보의 원고 병합 근거다. 실제 Catalog, 기존 C01 Asset, Owner Save, Notion을 바꾸지 않는다. 신규 영구 대사·Variant·Speaker ID를 만들지 않았으며 기존 31노드, 책임/Style/Gate/Operation/7개 완료 payload도 그대로다.

## 정본 우선권

합본 PDF physical 9(Part I 인쇄 2쪽)는 “Part I과 Part III/IV의 현재 정본 상태가 우선합니다.”라고 명시한다. Physical 12(Part II 인쇄 2쪽)의 우선순위 6은 “통합 Full Draft의 연출·대사·Stat은 후속 정본과 충돌하면 Migration / Historical source로만 사용”이다. 따라서 Part II 전체를 버리지 않고, Part III/IV의 남은 가지·가이드·핀과 겹치는 성취 주장만 활성 표시에서 제외한다. Physical 9/112를 PNG로 렌더하여 원문을 시각 검수했다.

PDF의 표시 순서 A=수호자/B=장인은 기존 Stable Branch를 바꾸는 지시가 아니다. Stable A=장인 S/N, B=수호자 J/P, C=상인 J/P, D=전령 T/F를 유지하고 표시 순서만 B/A/C/D다. 기존 저장된 A J/P, B S/N의 의미를 새 축으로 재해석하지 않는다.

## 활성 표시에서 제외하고 전문에 보관한 문장

1. S “가장 크게 걸린 가지 제거”: Part III는 실제 재주16 수행 전에도 굵은 가지 하나가 가이드와 돌 사이에 남아 있다고 명시한다.
2. N “연결 중심 가지 해제”: 같은 수행 경계를 Method에서 먼저 소비하지 않도록 제외한다.
3. S “아까 걸린 건 이제 안 남았어.”: 남은 Basic 가지와 이어지는 Deep 가이드/핀 걸림에 비해 전부 해소했다고 단정한다.
4. S “수문 주변 개별 막힘이 정리되어 각 부품이 제자리에서 움직인다.”: 실제 Basic 후에만 드러나고 실제 Deep에서 조정되는 가이드·핀 상태를 앞당긴다.
5. N “여러 막힘을 전부 따로 치운 모습보다 연결을 끊어 흐름이 한 번에 열린 흔적이 보인다.”: 제외한 중심 가지 해제 성취를 다시 확정하므로 같은 범위에서 보관한다.

큰 가지와 굵은 가지가 서로 다른 물체라고 가정하지 않는다. S의 “끝까지 열리는지 확인”은 시험 동작이고 완전 복구 성취 주장이 아니므로 보존한다. N의 “여기 하나 풀리니까 저쪽도 같이 내려간다.”는 국소 물 흐름 변화이며 모든 가지 제거를 단정하지 않아 보존한다. S의 현장 반응에는 기존 승인 공통 대사 “오, 내려간다.”를 사용한다. 임의 문장 대체는 없다.

원문 PDF/Notion/TXT와 기존 24개 block 전체는 `narrative-mapping.json`에 보관했다. 제외 문장별 정확한 페이지·character span·SHA가 `historicalConflictArchive`에 있으며 표시되는 모든 줄은 `activeLineBindings`의 JSON pointer로 추적된다. 줄바꿈의 공백 합치기 및 원문에서 연속된 표시 부분 선택 이외의 글자·문장부호 변경은 없다. 제작 비교 접두부 “A와 동일하게”는 표시 범위 밖에 남기며 원문은 그대로 보존한다.

## 장면과 실제 수행 경계

기존 Opening/Signal/Actor Autonomy/Approach는 승인된 실제 플레이 Notion 원고와 PDF 공통 Spine을 사용한다. Method 8개는 physical 15~18의 첫 행동·Beat·현장 반응·기본 성공·흔적을 사용한다. Guard/Handoff/Evidence/직업 비교를 대사로 노출하지 않는다. 주민은 새 NPC ID 없이 원문 label과 빈 speakerId를 사용하고, 말하지 않고 고개를 끄덕이는 가이오는 연출 줄로 표시한다.

장인의 `N_C01_A_STYLE_RESULT` 두 Method 말미에는 physical 112의 “물 흐름이 기본적으로 회복된 뒤에도 굵은 가지 하나가 수문 가이드와 돌 사이에 비스듬히 끼어 있다.”를 넣는다. 재주16 actual action은 `N_C01_A_BASIC_ACTION`이다. `N_C01_A_DEEP_GATE`는 기존 graph에서 actual Basic 이후에만 도달하며, 숨겨져 있던 가이드/핀의 원문 인과 Trigger를 표시한다. Actual Deep은 `N_C01_A_DEEP_ACTION`; 7개 Result에는 실제 수행 깊이에 맞는 정상 결과만 넣었다. 수호자 체력16은 추가 들돌 받침이고 Deep 없음, 상인/전령은 Stat 없음이다.

가이오 이름 ASK/KNOWN의 기존 조건과 기존 전문은 그대로 보존한다. PDF physical 19 Closing 4줄은 각 이름 Variant 끝에 공통으로 붙인다. 마지막 Closing을 읽고 Next를 눌러야 `N_C01_COMPLETE`로 이동한다. COMPLETE 입장에서 이미 저장/완료 hook이 호출되므로 COMPLETE block에 필수 원고를 넣지 않는다. 가이오 callback 2개 block의 ID·순서·조건·문구는 기존 approved Asset과 동일하다.

장소는 PDF physical 14의 “외곽 농로 · 공동 물길 건넘목”과 채택된 `LOC_OUTER_WATERWAY_CROSSING`이다. 31노드의 기존 sceneLocationId는 바꾸지 않고 event Location fallback을 사용한다. 다른 장소나 Side Scene, 새 Location ID는 추가하지 않았다.

## 남은 수용 절차

원문·ID 측면의 새 Canon Gap은 발견되지 않았다. 병합은 원문 연결 준비이고 Runtime/렌더 수용 결과가 아니다. Root가 격리 Unity에서 14 route·7 result·Resume·exactly once·화면 원문/줄 길이를 검수해야 한다. Live Catalog 및 기존 Save 의미 migration은 아직 미수용이다. `candidate-manifest.json`의 해당 blockers와 `liveImportAccepted=false`를 유지한다.
"""
    PRECEDENCE.write_text(md, encoding="utf-8", newline="\n")
    write(CANDIDATE, packet)
    packet_hash = digest(CANDIDATE.read_bytes())
    manifest["candidateSha256"] = manifest["payloadSha256"] = packet_hash
    manifest["blockingGaps"] = [g for g in manifest["blockingGaps"] if g != "LEGACY_PRESENTATION_PENDING_ROOT_APPROVED_MANUSCRIPT_MERGE"]
    manifest["preparationStatus"] = "SOURCE_BOUND_LATEST_C01_NARRATIVE_RUNTIME_AND_RENDER_ACCEPTANCE_PENDING"
    manifest["candidateCounts"]["dialoguePresentationBlocks"] = len(authoring.blocks)
    manifest["policy"]["dialoguePacketApplied"] = True
    manifest["narrativeMappingPath"] = rel(MAPPING)
    manifest["narrativeMappingSha256"] = digest(MAPPING.read_bytes())
    manifest["narrativePrecedencePath"] = rel(PRECEDENCE)
    manifest["narrativeActiveLineCount"] = len(authoring.bindings)
    manifest["narrativeHistoricalConflictCount"] = len(authoring.exclusions)
    manifest["narrativeCanonGaps"] = []
    added_sources = [pdf_path, choices_path, EXCERPTS, TASK / "source-excerpts.txt", NOTION, MAPPING, PRECEDENCE, Path(__file__).resolve()]
    sources_by_path = {s["path"]: s for s in manifest["sources"]}
    for path in added_sources:
        sources_by_path[rel(path)] = {"path": rel(path), "sha256": digest(path.read_bytes())}
    manifest["sources"] = list(sources_by_path.values())
    write(MANIFEST, manifest)
    print(json.dumps({"candidatePath": rel(CANDIDATE), "candidateSha256": packet_hash,
                      "blocks": len(authoring.blocks), "sourceBoundLines": len(authoring.bindings),
                      "archivedConflictingSpans": len(authoring.exclusions), "canonGaps": [],
                      "blockingGaps": manifest["blockingGaps"], "liveImportAccepted": False}, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    main()
