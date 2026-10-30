from pathlib import Path
import datetime
import hashlib
import json

OUT=Path(__file__).resolve().parent
ROOT=OUT.parents[1]

def main():
    verified=json.loads((OUT/'validation/final_verification.json').read_text(encoding='utf-8'))
    assert verified['groups']==12 and verified['failed']==0
    prefix=f'''# 최신 인계 — v22 탐방 기절 후 마르다 회복 연결 / 2026-10-21

최신 Notion: https://app.notion.com/p/4005072731a7815a87f1fdda44b4e59e

**이번 회복 수정 약90%: 구현·컴파일·자동검증·기록 완료 / 실제 화면 플레이 확인 대기. 전체 D 약95%, Save23 유지.** 사용자가 탐방 기절 후 마르다 멘트가 없다고 보고했다. 원인은 탐방이 부분XP정산 후 바로 다음반달로 넘어가며 C01에만 있던 회복대화를 연결하지 않은 것이다. 기존 대사는 바꾸지 않고 탐방 회복으로 연결했다.

먼저 output/exploration_recovery_v22_20261021/구현_검수_보고.md, validation/final_verification.json, validation/exploration_recovery_api_02.json을 읽는다. 아래 v21 이하의 최신/미구현 표현은 당시 이력이다. 이전 전문은 바이트 그대로 보존했다.

- 새 흐름: 기절 귀환 확인→실제 부분XP·재고 정산→여관 구조 안내→마르다 대사→친밀+1·공통 친밀 팝업 ACK→남은 활동 스킵→다음 반달 홈. 이번 회복이 끝나기 전에는 날짜를 넘기지 않는다.
- 원고는 Resources/Combat/DemoFlow.json 재사용: 안내 ‘기절 후 마을 사람에 의해 구조되어 여관에서 깨어났다.’ / 마르다 ‘깼구나. 마을 사람들이 데려다줬어. 더 돌아다니지 말고 푹 쉬어.’ 원문·씬·아트·음악을 수정하지 않았다.
- 중앙 NPC는 마르다 대사에만, 하단 둥근 대화창·기존 타자/길게누르기·완독 후 새 press/release 입력을 쓴다. 안내는620×60/20pt 한줄·실제표시5초/터치, 친밀 팝업은 기존공통무dim을 쓴다. 화면을 가린 시간은 안내5초를 소비하지 않는다.
- 직렬화 필드0추가·Save23/탐방schema2·3유지. ExplorationPhase 기존0~5뒤 RecoveryNotice6/Dialogue7/Affinity8을 추가했다. XP정산완료(IsSettled)와회복대기(IsRecoveryPending)를구분한다. 회복 중 새탐방·인계·활동XP·다음반달직행·회차초기화를 실제상태로차단한다. source EXPLORATION_RECOVERY:runId:half:slot 친밀영수증+1은한번, ownACK전달력차단·상한100의delta0은대기없음. C01전투상태/데모엔딩을탐방에만들지않는다.
- 실제Unity12그룹·신규{verified['assertions']:,}단언+별도기존대표회귀{verified['priorAssertionsSeparate']:,}단언·실패0. 대표는E2/seed3/all10/첫96h의명시fixture다.77타일/22.48h/4조우/기절에서재고1·부분XP5(체력1/관찰2/예측2)를보존,세회복단계재개·친밀0→1·ACK후half0→1/남은3칸skip을확인했다. 새계획영수증표시XP0을누적XP소실로해석하지않는다.
- 실제가이오1미ACK공지1개/FIFO보존,친밀100,정의없는입장0기절,이미이전반달Settled소급없음,실제QA저장실패차단·동일상태재저장·중복0,기존C01genuine3저장·v21대표회귀를검사했다. 최초12그룹PASS도api01로보존했고공지1개검사를강화한최종은api02다. 최초using누락컴파일실패도보존했으며최종실패0과구분한다.
- 실제화면/포인터/음성검수는이번미실시다. 가짜Repaint·타자완료를주입하여화면검수로만들지않았다. 다음사용자확인은새로운탐방기절에서여관안내→마르다이미지/대사→친밀팝업→다음반달이다. 이미구버전에서다음반달로넘어간기절을현재홈저장에소급재생하지않는다. 저장삭제/새게임불필요.
- 생산3020중이번9개C#변경·3011동일·추가/누락0,clone9소스동일·설정29원문복구·소유프로세스0. 사용자저장/원본Editor미접근. v21 조우약4/일·단위1·지역위협과기존보상은보존한다.

전체39의뢰/14지역은여전히등록5/4와구분한다. 바룩 일반재방문 연결·초급생존/수집소요 균형·전체지역 확장과 E 첫해/5년 검산은별도잔여다. 이번은회복연결수정이지데모출시/전체게임완료판정이아니다.

## 이전 기록 — v21 이하 전문 보존

'''
    rows=[]
    for name in ('HANDOFF_20261021.md','PROJECT_CONTEXT.md','NEW_CHAT_START_20261021.txt'):
        path=ROOT/name
        before=OUT/('before/NEW_CHAT_START_20261021.txt' if name.startswith('NEW_CHAT') else 'baseline/handoff/'+name)
        old=before.read_bytes()
        assert path.read_bytes()==old,'Concurrent handoff edit: '+name
        new=prefix.encode('utf-8')+old
        path.write_bytes(new)
        assert path.read_bytes().endswith(old)
        rows.append({'path':str(path),'beforeSha256':hashlib.sha256(old).hexdigest(),
            'afterSha256':hashlib.sha256(new).hexdigest(),'entirePriorBodyPreserved':True})
    receipt={'utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),
        'status':'THREE_HANDOFF_PRIOR_BODIES_BYTE_PRESERVED','rows':rows}
    target=OUT/'validation/handoff_final_preservation.json'
    assert not target.exists()
    target.write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(receipt,ensure_ascii=False))

if __name__=='__main__':
    main()
