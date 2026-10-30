"""Finalize v22 only from the actual Unity report and preserved-source receipts."""
from pathlib import Path
import datetime
import hashlib
import json

OUT=Path(__file__).resolve().parent

def read(name):
    return json.loads((OUT/name).read_text(encoding='utf-8-sig'))

def main():
    native=read('validation/exploration_recovery_api_02.json')
    guard=read('validation/root_final_source_settings_preservation.json')
    process=read('validation/process_preservation_final.json')
    assert native['status']=='PASS' and native['passed']==12 and native['failed']==0
    assert sum(c['assertions'] for c in native['cases'])==native['assertions']
    assert not native['renderedPlaythrough'] and not native['pointerInputUsed']
    assert not native['userSaveAccess'] and not native['productionEditorUsed']
    assert guard['state']=='PRESERVED_EXPECTED_NINE_SOURCES'
    assert guard['baselineCount']==3020 and guard['sameCount']==3011
    assert guard['settingsByteEqualToBaseline'] and len(guard['settings'])==29
    assert process['ownedCount']==0 and not process['originalEditorControlled']
    path=OUT/'구현_검수_보고.md'
    prior=path.read_bytes()
    backup=OUT/'before/구현_검수_보고_before_final.md'
    assert not backup.exists()
    backup.write_bytes(prior)
    text=prior.decode('utf-8-sig').replace('\r','')
    intro=text.index('## 1.')
    text=('# v22 탐방 기절 후 마르다 회복 대화 — 구현·자동검증 결과\n\n'
        '**이번 수정 약90%: 연결 수정·컴파일·자동검증·기록 완료, 실제 화면 플레이 재확인 대기. 전체 D는 약95%다.** '
        '이 진행률은 본편/데모 출시 완료율이 아니다. 전체39의뢰/14지역, 바룩 일반 재방문과 첫해/5년 검산의 잔여 범위는 유지한다.\n\n'+text[intro:])
    a=text.index('## 5.')
    b=text.index('## 6.',a)
    rows='\n'.join('| '+c['name']+' | 통과 | '+str(c['assertions'])+' |' for c in native['cases'])
    verified=f'''## 5. 실제 Unity 검증 결과

Unity6000.6.0f1 격리 프로젝트에서 **12그룹·신규 {native['assertions']:,}단언과 기존 대표회귀 {native['priorAssertions']:,}단언·실패0**을 확인했다. 두 단언 수는 별도 카운터이며 기존 대표회귀가12번째 그룹 안에서 실행되므로 그룹을18개로 합산하지 않는다. 최초12그룹 통과본도 api01에 그대로 보존했고, 최종본은 다른 의뢰 공지가 실제1개 있는 경우를 추가 확인했다. 이번에는 시간 정규화 {native['normalizations']}회다.

| 실제 검사 | 결과 | 신규 단언 |
|---|---|---:|
{rows}

실제 생활 소유자가 E2·seed3·9능력10·첫 활동96시간을 시작했다. 엔진으로77타일·조우4회·22.48시간에 기절한 뒤 실제 재고1개와부분XP5가 정산되고 RecoveryNotice에 도착했다. 구조 안내→마르다 대사→친밀0→1→미ACK/ACK→다음 반달0→1·남은3칸스킵의 전체 저장 원문과 SHA를 보존했다. 초기 능력·seed는 명시 QA fixture로 정상 육성 도달을 주장하지 않는다.

세 회복 단계의 저장·재개, 공개 명령 거절, 친밀 중복0, 친밀100의 증가0, 전투 정의 없는 입장0 기절, 이미 이전 반달에 정산된 기절의 소급 재생 없음, 다른 친밀 영수증 FIFO와 실제 가이오1 미ACK 의뢰공지1개가 회복 후 원문 그대로 남는 것을 검사했다. 기존 C01 대화전/친밀미ACK/달력전진후의 genuine QA 저장3개와 구 탐방·반복 전투·다른 축 대응의 순수 피해 규칙도 회귀 확인했다.

회복 종료 시 QA 저장 실패1회를 의도적으로 만들었다. 실제 생활 소유자가 진행을 차단하고, 실패 전에 저장한 원문을 보존하며, 같은 적용 상태를 재저장했을 때 날짜·친밀·재고가 중복되지 않는 것을 확인했다. 이는 사용자 저장에서 실패를 재현한 것이 아니다.

### 검사하지 않은 범위

이번 검수는 실제 엔진·생활 소유자·저장 API 검사다. 화면 Repaint나 타자완료·포인터 기록을 가짜로 넣어 UI 통과로 만들지 않았다. 마르다 이미지·하단 대화창·실제 클릭/터치와 자동5초 팝업의 화면 재생은 이번에 직접 검수하지 못했다. 이전 격리 환경의 Play 시작 문제를 다시 확장 진단하지 않았고, 사용자의 다음 기절 플레이에서 확인한다. 모든 해상도·청취·배포판·첫해/5년 완주 검수가 아니다.

첫 컴파일에서 UDT3.State using이 누락되어 실패한 기록을 보존했다. 보완 후 컴파일과 최종 감사는 통과했다. 다른 의뢰 공지의 비소모 검사가 처음에는 빈 목록에서만 실행되는 한계가 있어, 실제공지1개를 만드는 시험을 추가한 최종본을 한 번 실행했다. 생산 코드·기대 결과를 낮춰 통과시킨 변경은 아니다.

최종 API 보고: validation/exploration_recovery_api_02.json. 원문 저장: validation/api02/. 최초 통과본: validation/exploration_recovery_api_01.json과 api01/. 최종 검수 도구 SHA256: c61011d49468b5c8a3655cb2e5bb99c2ce628f49b8b42f8477e001a1a86ced24.

'''
    text=text[:a]+verified+text[b:]
    text=text.replace('원본 Editor·사용자 저장 미접근, 검수 프로젝트 설정29개 복원·소유 프로세스 종료와 최종 소스 보존은 실행 후 영수증으로 확인한다.',
        '최종 보존 검사에서 생산3020파일 중 이번9개만 변경·3011개 동일·추가/누락0을 확인했다. 생산/검수 소스9개 hash가 일치하고 검수 설정29개를 원래 바이트로 복구했다. 소유 테스트 프로세스0이며 원본 Editor를 조작하거나 사용자 저장 경로를 열지 않았다. 근거는 validation/root_final_source_settings_preservation.json, settings_restoration.json, process_preservation_final.json이다.')
    text+='''
## 7. 사용자가 확인할 내용

기존 저장을 그대로 이어서 다음 탐방의 기절을 확인하면 된다. 기절 귀환 확인 뒤 여관 안내가 나타나고, 안내를 터치하거나5초 기다리면 마르다의 중앙 이미지·하단 대사가 나와야 한다. 대사를 다 읽고 새로 터치하면 친밀 팝업이 나온 뒤 다음 반달 홈으로 넘어가야 한다. 확보한 물품은 유지되며 남은 활동은 실행되지 않아야 한다.

이미 이전 버전에서 다음 반달로 넘어간 기절은 이번 수정으로 소급 재생하지 않는다. 같은 홈 저장을 다시 불러와 마르다 대사가 뒤늦게 나타나는 방식은 아니다. 저장 삭제·새게임은 필요 없다.
'''
    path.write_text(text,encoding='utf-8',newline='\n')
    result={'utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),
        'status':'IMPLEMENTED_API_VERIFIED_RENDERED_PLAY_PENDING','currentTaskPercentEstimate':90,'overallDPercentEstimate':95,
        'groups':12,'assertions':native['assertions'],'priorAssertionsSeparate':native['priorAssertions'],'failed':0,
        'apiEvidence':'validation/exploration_recovery_api_02.json','renderedPlaythrough':False,'pointerInputUsed':False,
        'saveVersion':23,'serializedFieldsAdded':0,'sourceChanged':9,'sourceUnchanged':3011,'sourceCount':3020,
        'settingsRestored':29,'ownedCloneProcessCount':0,'userSaveAccess':False,'productionEditorUsed':False,
        'reportSha256':hashlib.sha256(path.read_bytes()).hexdigest(),
        'notionUrl':'https://app.notion.com/p/4005072731a7815a87f1fdda44b4e59e'}
    target=OUT/'validation/final_verification.json'
    assert not target.exists()
    target.write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(result,ensure_ascii=False))

if __name__=='__main__':
    main()
