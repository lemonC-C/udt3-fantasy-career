"""Prepend v21 status while preserving every byte of each prior handoff body."""
from pathlib import Path
import datetime
import hashlib
import json

OUT = Path(__file__).resolve().parent
ROOT = OUT.parents[1]

def sha(data):
    return hashlib.sha256(data).hexdigest()

def main():
    result = json.loads((OUT / 'validation/final_verification.json').read_text(encoding='utf-8'))
    assert result['status'] == 'IMPLEMENTED_API_VERIFIED_RENDERED_PLAY_PENDING'
    prefix = f'''# 최신 인계 — v21 탐방 조우·단위1·위협 보완 / 2026-10-21

최신 Notion: https://app.notion.com/p/4005072731a7814c876bf075d6d9da8b

**이번 보완 약90%: 코드·자동검증·기록 완료 / 실제 화면 플레이 검수 대기. 전체 워크플로우 D는 약95%, SaveVersion23이다.** 바룩 일반 재방문 연결은 이번 탐방 긴급 조정으로 해결되지 않았으며, 이전에 예정한 바룩 보완을 v21에서 했다고 쓰면 안 된다. 사용자의 최신 요청에 따라 v21 범위는 탐방 조우·물품1개·방향 위협으로 변경됐다.

먼저 output/exploration_balance_v21_20261021/구현_검수_보고.md, validation/final_verification.json, validation/exploration_balance_api_final.json을 읽는다. 이 문단 아래 v20와 이전 전문은 각 당시 이력이며 바이트 그대로 보존했다.

- 새로 출발하는 탐방은 schema3: 이동 전 p=dt/(4+dt), 반복 조우 허용, 발견1회당1단위. 요구 총량과 XP·비용·의뢰/친밀·신뢰 보상은 유지했다. 독립20,000seed×18조건에서 확률 기준 행은72h/96h당24h평균4.047/4.139회다. 기준 행만 피해·입장0을 제거한 수학 조건이며 실제 초급 생존 보장이 아니다.
- 현재 실제 연결은 기존5의뢰/4목적지다. W1서초장4·S1남초장4·S2남광야5(통과4)·E2동숲길4(통과3)를 적용했다. 총위협은균등몫+나머지를우세축부터분배한다. C01데모위협5/3·1·1/기세·행동순서는유지한다.
- 사용자 전체13NPC×3의뢰39건의 지역·수량은 기존v6와 일치했다. quest_placement_catalog_v21.json과 region_balance_proposal_v21.json에39건/14지역을 보존했다. 동3/4/5·서4/5/7/8·남4/5/7·북7/9/11/13은 초기 시험값이며 미등록34의뢰/10목적지를 게임에서 쓸 수 있게 한 것은 아니다. 지정 인수품을 야생 채집품으로 바꾸지 않는다.
- 진행 중 구탐방 schema2는 구확률/최대1조우/구묶음량/위협4·현재 전투/RNG/카드 원장을 보존한다. 구 Save20/21/22는 기존 이관을 유지한다. **저장을 삭제하거나 새게임을 할 필요 없이 구탐방을 마친 뒤 새탐방을 편성해야 새 규칙을 시험할 수 있다.**
- 실제 Unity6000.6.0f1 API 감사10그룹·{result['apiAssertions']:,}단언·실패0. 독립100기대벡터/실제100경로 일치,100개 중간 저장 경유 분기와 원래 분기 최종 일치·{result['pairedChecks']:,}경계 비교. 반복 전투 카드 초기화·도주·구저장·1개 실제재고/중복방지·부분XP정산을 확인했다. 명시 초기 fixture이며 정상육성/실제포인터/첫해·5년·배포판 검수증거가 아니다.
- 첫 두 감사9/10 바이트비교 실패를 보존했다. 모든JSON중 elapsedHours 단1필드가3.6500000000000004→3.65,1ULP만달라졌고 독립JsonUtility doubleprobe에서재현됐다. 최종 검사는 다른 모든바이트exact, 시간단1토큰유한/차1e-9이하/probe동일비트재현 +100경로재개최종상태를검사했다. 생산저장코드·Python기대벡터를고치거나 실패기대값을낮추지않았다.
- 이번 격리GUI환경은 Play진입/frame0에서멈춰 실제입력0이었다. 실제탐방의 물품팝업·기절 뒤 남은활동스킵·회복화면은 **미검수**다. v20 C01기절화면을 이번 탐방근거로 쓰지 않는다. 다음 사용자 재시험은 새탐방 반복조우/매발견재고+1/전투저장재개/기절후진행이다.
- 초급10 W1맞대응·카드0 모형은첫전투뒤후퇴98.78%·기절1.22%라72/96h완주하지않는다. E2기절63.105%, S2목표수집평균.00245개/회다. 조우가늘면초급생존·수집부담이커지는실제한계다. 후속에서조우빈도와생존/의뢰소요를분리검토하며 이번결과를의뢰밸런스완료라쓰지않는다.
- 생산3020파일중이번C#4개만변경·3016동일·추가/누락0, 원고/씬/아트/오디오/의뢰정의/성장값/Save23보존. clone설정29개원문복구·소유테스트프로세스종료는검수영수증을따른다. 원본Editor·사용자저장경로를조작/열람하지않았다.

다음 범위: 사용자 새탐방 플레이 재시험 → 필요 시 초급 탐방 생존·수집 소요 보완 →14지역/39의뢰 실제 확장 범위 정리. 기존 D의 바룩 재방문 연결과 E 첫해·5년 검산은 별도 잔여다. 아래 과거의 ‘다음v21바룩/0%’는 변경 전 예정이며 현재 완료 사실이 아니다.

## 이전 기록 — v20 이하 전문 보존

'''
    rows = []
    for name in ('HANDOFF_20261021.md', 'PROJECT_CONTEXT.md', 'NEW_CHAT_START_20261021.txt'):
        path = ROOT / name
        backup = OUT / 'baseline/handoff' / name
        original = backup.read_bytes()
        assert path.read_bytes() == original, f'Concurrent handoff edit detected: {name}'
        updated = prefix.encode('utf-8') + original
        path.write_bytes(updated)
        assert path.read_bytes().endswith(original)
        rows.append({'path': str(path), 'beforeSha256': sha(original), 'afterSha256': sha(updated),
                     'beforeBytes': len(original), 'afterBytes': len(updated), 'entirePriorBodyPreserved': True})
    receipt = {'utc': datetime.datetime.now(datetime.timezone.utc).isoformat(),
               'state': 'THREE_HANDOFF_PRIOR_BODIES_BYTE_PRESERVED', 'rows': rows}
    target = OUT / 'validation/handoff_final_preservation.json'
    assert not target.exists()
    target.write_text(json.dumps(receipt, ensure_ascii=False, indent=2), encoding='utf-8')
    print(json.dumps(receipt, ensure_ascii=False))

if __name__ == '__main__':
    main()
