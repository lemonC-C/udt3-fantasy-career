"""Finalize the local report only after reading actual API and preservation receipts."""
from pathlib import Path
import datetime
import hashlib
import json
import sys

OUT = Path(__file__).resolve().parent

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def main():
    evidence = OUT / sys.argv[1]
    report = read(evidence)
    preserved = read(OUT / 'validation/root_final_source_settings_preservation.json')
    assert report['status'] == 'PASS' and report['passed'] == 10 and report['failed'] == 0
    assert len(report['vectors']) == 100 and report['resumedVectors'] == 100
    assert all(v['matched'] and v['resumedMatched'] and v['fullRunExactExceptElapsed'] for v in report['vectors'])
    assert report['saveVersion'] == 23 and not report['renderedPlaythrough']
    assert not report['userSaveAccess'] and not report['productionEditorUsed']
    assert preserved['state'] == 'PRESERVED_EXPECTED_FOUR_SOURCES'
    assert preserved['baselineCount'] == 3020 and preserved['sameCount'] == 3016
    assert preserved['settingsByteEqualToBaseline'] and len(preserved['settings']) == 29

    path = OUT / '구현_검수_보고.md'
    prior = path.read_bytes()
    backup = OUT / 'before/구현_검수_보고_before_final.md'
    assert not backup.exists()
    backup.write_bytes(prior)
    text = prior.decode('utf-8-sig').replace('\r', '')
    first = text.index('## 1.')
    text = ('# v21 탐방 반복 조우·물품1개·방향별 위협 — 구현·자동검증 결과\n\n'
        '2026-10-21. **이번 보완 약90%: 원인·배치 대조, 구현, 자동검증과 기록은 완료했고 실제 화면 플레이 검수는 남았다.** '
        '전체 워크플로우 D는 바룩 일반 재방문 연결 공백을 남긴 약95%다. 두 진행률의 분모는 다르며 데모 출시 완료율이 아니다.\n\n'
        '실제 적용 범위는 기존 신뢰 의뢰5개·탐방 목적지4개다. 사용자 표의 전체39개 의뢰·14개 지역은 배치 대조와 초기 위협 수치표까지 준비했다. '
        '미등록34개 의뢰·10개 목적지를 게임에서 사용할 수 있게 만들었다는 뜻은 아니다.\n\n' + text[first:])
    text = text.replace('발견1회당획득량은항상1단위다.', '새로 출발하는 탐방의 발견1회당 획득량은1단위다.')
    start = text.index('## 7.')
    text = text[:start]
    rows = '\n'.join('| ' + c['name'] + ' | 통과 | ' + str(c['assertions']) + ' |' for c in report['cases'])
    text += f'''## 7. 실제 Unity 자동검증과 한계

격리된 Unity6000.6.0f1에서 **10개 검수 그룹, {report['assertions']:,}개 단언, 실패0**을 확인했다. 게임의 실제 탐방·전투·저장·소유 재고·정산 API를 실행했다. 검사 fixture의 초기 능력10/20, 카드와 seed는 명시된 시험 조건이며 정상 육성으로 도달한 증거가 아니다.

| 실제 검사 | 결과 | 단언 수 |
|---|---|---:|
{rows}

독립 Python 기대100경로와 실제 엔진100경로가 일치했다. 각 경로에서 저장 없이 진행한 분기와 중간 저장을 반복한 분기를 끝까지 비교했고 **100/100 재개 결과 일치**, 경계 전체 상태 비교 {report['pairedChecks']:,}회를 기록했다. RNG·전투 정의·결정 원장·좌표·카운터·영수증·프로필은 정확히 일치해야 한다. 구 schema2 네 지역의 변경 전 수량·시간 기대와 실제 과거 QA Save20/21/22 여섯 파일, 신규 전투에서 카드 사용 초기화, 실제1개 획득·중복 지급 방지·부분 XP 정산도 포함했다.

### 처음 발견한 저장 문자열 차이와 최종 검사 계약

처음 두 실제 감사는9/10 통과였으며 저장 전후 JSON 바이트 동일 단언에서 실패했다. 이 실패 로그·원문·당시 도구를 보존했다. 전체 JSON의 Decimal 재귀 비교 결과 달라진 필드는 elapsedHours 하나였다. 3.6500000000000004→3.65, 차4e-16·1ULP로, 독립 Unity JsonUtility double 단독 실험에서도 같은 비트 변화가 재현됐다. 생산 저장 코드나 기대100벡터를 바꾸지 않았다.

최종 검사는 시간 단1토큰을 제외한 JSON 전체 바이트가 정확히 같아야 하고, 시간은 유한값·차1e-9 이하이며 각 직렬화 변화가 독립 probe에서 같은 비트로 재현되어야 한다. 이후 진행 분기도 매 경계와 최종 상태를 비교했다. 총 Copy {report['copyCalls']:,}회 중 바이트 동일 {report['byteIdenticalCopies']:,}회, 이 좁은 조건으로 별도 판정한 {report['normalizedCopies']:,}회다. 일반적인 데이터 차이를 오차로 허용한 것이 아니다.

원인 근거는 validation/roundtrip_semantic_diff_001.json, 최종 도구·계약 이력은 testing/과 roundtrip 진단 자료다. 최종 API 보고: {evidence.relative_to(OUT).as_posix()}. 검수 도구 SHA256: 277281bb9cfe115317390cb00616f5779390ca41a49c190577ce5cdab5966fe8.

### 실제 화면은 이번에 확인하지 못함

별도 테스트 Editor의 Play 진입이 완료되지 않아 frame0에서 멈췄다. 포인터 조작·물품 팝업 렌더·탐방 기절 후 남은 활동 건너뛰기와 실제 회복 화면은 이번 v21에서 확인하지 못했다. 재현 도구/환경 실패는 validation/gui_environment_limit.json에 남겼으며 입력·포커스 보호를 약화하거나 이를 게임 검수 통과로 바꾸지 않았다. 기존 v20의 C01 기절 화면 검수를 새 탐방의 근거로 대체하지 않는다. 따라서 이번 보완은 플레이 검수 대기 상태다.

### 원본과 기존 작업 보존

생산 프로젝트3020파일 중 이번 C#4개만 변경,3016개 동일, 추가/누락0이다. 네 파일의 생산/검수 복제본 hash가 일치한다. 원고·씬·이미지·음악·의뢰 요구량·기존 보상과 SaveVersion23은 보존했다. 복제 프로젝트 설정29개는 원래 바이트로 복원했다. 원본 Editor를 조작하거나 사용자 저장 디렉터리를 열지 않았다. 소유 테스트 프로세스 종료는 별도 최종 영수증에 기록한다. 보존 근거는 validation/root_final_source_settings_preservation.json이다.

이는 전체39의뢰·14지역의 실행, 첫해·5년 완주, Windows 배포판, 모든 해상도·오디오·성능 검수 완료 판정이 아니다.

## 8. 사용자 재시험

1. Play를 멈춰 컴파일이 끝난 뒤 기존 저장을 이어한다. 진행 중 구탐방은 마무리하고 **다음에 새 탐방을 편성해 출발**한다. 저장 삭제나 새게임은 필요 없다.
2. 새 탐방에서 조우가 반복되는지, 발견 문구와 실제 재고가 매번1단위만 증가하는지 확인한다. 의뢰가 요구하는 총수량은 그대로다.
3. 전투 중 저장·이어하기 후 같은 상대/턴으로 돌아오는지, 기절하면 남은 활동을 건너뛰는지 확인한다. 원하는 만큼 기절이 나오지 않으면 지역·야영·도주·대응 선택에 따라 달라질 수 있다. 기절을 강제로 발생시키거나 매일 정확4회로 고정한 구현은 아니다.

초급10·W1 맞대응/카드0 모형에서는 첫 전투 후퇴98.78%, 기절1.22%였다. E2는 이동 후 남은 여유가 낮아 기절63.105%였고, 이는 전투 중58.530%·입장 반올림0의4.575%다. 새 빈도와1개 수량은 초급 의뢰 완료 소요를 크게 늘릴 수 있다. 다음 밸런스 검토에서는 **조우 빈도와 초급 생존·수집 소요를 따로** 판단해야 한다. 이번에 이 한계를 숨기기 위해 적 능력·의뢰 요구량·도주·보상을 함께 바꾸지 않았다.

## 9. 기록과 다음 제작 범위

Notion 최신: https://app.notion.com/p/4005072731a7814c876bf075d6d9da8b . 최신 구현/검증 범위와 사용자 표 전문은 상단에 두고 이전 진행 메모와 의뢰 전문은 이전 기록에 보존한다. 최종 재읽기 영수증은 validation/notion_final_readback_receipt.json에 별도 기록한다.

이번 조우 보완으로 바룩 일반 재방문 공백이 해결된 것은 아니다. 사용자의 새 탐방 재시험 이후, 초급 탐방 생존·수집 소요를 먼저 조정할지 전체14지역/39의뢰를 확장할지 범위를 맞춘다. 기존 D 잔여 바룩 연결과 E 첫해·5년 검산은 여전히 별도 후속 작업이다. 지정 인수·회수품을 야생 채집으로 바꾸거나 없는 NPC 수업·물품 구매 비용을 임의로 추가하지 않는다.
'''
    path.write_text(text, encoding='utf-8')
    receipt = {
        'utc': datetime.datetime.now(datetime.timezone.utc).isoformat(),
        'status': 'IMPLEMENTED_API_VERIFIED_RENDERED_PLAY_PENDING',
        'currentTaskPercentEstimate': 90, 'overallDPercentEstimate': 95,
        'apiEvidence': str(evidence), 'apiPassedGroups': 10, 'apiAssertions': report['assertions'],
        'independentExpectedVectors': 100, 'actualMatchedVectors': 100, 'resumedVectors': 100,
        'pairedChecks': report['pairedChecks'], 'renderedPlaythrough': False,
        'liveQuests': 5, 'liveDestinations': 4, 'catalogQuests': 39, 'catalogRegions': 14,
        'userSaveAccess': False, 'productionEditorUsed': False,
        'reportSha256': hashlib.sha256(path.read_bytes()).hexdigest(),
        'preservationEvidence': 'validation/root_final_source_settings_preservation.json',
        'notionReadbackEvidence': 'validation/notion_final_readback_receipt.json',
        'oldByteFailurePreserved': True, 'oldExpectedVectorsUnchanged': True,
    }
    target = OUT / 'validation/final_verification.json'
    assert not target.exists()
    target.write_text(json.dumps(receipt, ensure_ascii=False, indent=2), encoding='utf-8')
    print(json.dumps(receipt, ensure_ascii=False))

if __name__ == '__main__':
    main()
