from pathlib import Path
import hashlib,json
R=Path(__file__).resolve().parent; W=R.parent.parent
url='https://app.notion.com/p/4005072731a7812b8c00d235f90b5452'
header=f'''# 최신 인계 — v32 수동 타일맵 본편 연결 / 2026-10-22

이 절이 아래 v31 이하의 구현·다음 작업 표기보다 우선한다. 사용자 T1 확인 뒤 T2 대표 범위를 구현·검수했다. 최신 본편 v32 / Save23 / 새 수동탐방 내부형식4다.

최신 상세: {url}
진행 계획: https://app.notion.com/p/4005072731a781f3a356c73722f16660
먼저 output/manual_exploration_v32_20261022/구현_검수_보고.md, final_verification.json, runner_result.json, visual_runner_result.json, source_preservation.json을 읽는다.

- 새로 시작하는 탐방은 실제27필드/38양방향 지도에서 방향키/WASD·가상조이스틱 직접이동이다. 실제필드/좌표와 누적거리를 분리하고 시간/여유·채집·조우·공통전투·귀환XP·저장을 연결했다. 지도/M·메뉴·전투/회복/공지/전환 중 이동차단, 도주/후퇴 후 같은 위치·남은 여유로 계속한다. 기절은 해당탐방 종료→여관/마르다→친밀+1공통팝업→같은반달 남은 계획이다. C01 별도정책은 보존했다.
- 기존 진행중 schema2/3 자동탐방은 그대로 끝낸다. 다음 새 탐방만 수동 schema4다. 사용자 저장 삭제/새게임 불필요. 새 저장을 이전 실행본으로 다운그레이드해 열 수는 없다. 인라인 null의 Unity 빈객체 직렬화는 정확한 version0 빈상태로 구별하고 의미있는 데이터를 임의로 지우지 않는다.
- 실제재료는4종/대표5의뢰 범위다. W1 서쪽초장/인접중간초장 마른풀, S1 남쪽초장 질긴풀줄기, S2 서쪽광야 섬유줄기, E2 동쪽쉬움숲길3곳 송진. 계약키S2는 보존하고 새 방향 표시만 서쪽광야로 교정했다. 같은탐방 같은칸 발견중복0, 발견당1개·공유재고/지도영수증 함께 저장. 계획목표와 실제 수집지역은 별개다. 모든27필드에 고유재료/사건·39의뢰가 완성된 것은 아니다.
- 조우간격5.6시간/하루평균3회목표·쉬움초장3/4=60/40·도주 .40+.006*(연결평균−10) 유지. 중간초장4/쉬움숲4/다른숲5/광야·호수5/바다·성벽7/성광장8, 북쪽7/9/11/13은 통합검토용 시험값이다. 미정숲길 임시5와 최종전? 메모를 최종승인으로 승격하지 않는다. 새 지도 실제생존율/수집량 재검산은 남았다.
- 실제Unity6000.6.0f1 전체컴파일/격리실행 exit0. 도메인12사례791단언PASS: 실제이동 난수발견/조우, 비용/충돌/출구, 재료/재접속/중복방지, genuine이전Save23, 손상거절, 고정전투, 귀환정산/기절회복/남은활동. 별도27맵76출입구회귀, 실제04_InGame Play의1600×900 캡처3장과 합성Mouse를 native InputSystem/EventSystem으로 전달한 조이스틱 이동/놓기·지도/메뉴정지/재개·디스크일치PASS다. 시각 단언13,525에는 반복대기가 포함돼 독립시나리오 수가 아니다.
- 물리키보드/실제휴대폰터치·자연육성 전체데모 완주·배포본은 미검수다. 화면QA는 사전 선언 Current/가이드완료태그/탐방확정계획/초기W1 fixture이며 Play 중 위치/난수/시간/보상/이동명령 주입은 없다. 임시도형아트를 실제 그림으로 부르지 않는다.
- 생산변경은 기존C#8 + 신규C#4/meta4. 원고/씬/아트/음악/성장정의/사용자저장 미수정. 8원본baseline은 pre-T2 clone해시 일치, 첫컴파일직전 생산3,043스냅샷 이후 허용범위 밖 변화0. 재사용 clone의 과거 QA전용 도구 차이 때문에 clone 전체를 생산본과 같다고 주장하지 않는다. 실제변경파일들은 동기화 일치, clone설정29파일 복원·임시검수6파일제거·소유Unity종료. 원본Editor2개는 조작하지 않았다.
- 실제렌더에서 RT흰박스·하단버튼겹침·안내간격을 수정했다. 기존Texture2D 경로를 유지하고 새RT만RawImage로 그린다. 원래 독립 타일맵검토씬 메뉴도 유지한다. Inspector ‘새로 시작하는 활동에 수동 타일맵 사용’ 기본 true, false는 이후 새 활동에만 적용한다.

진행률: 새 타일맵4묶음 중 T1 사용자확인/T2 대표연결완료로 약50%(묶음기준,전체데모/정식출시율 아님). 이전D95%는 변경전동선 기록이다. 다음 T3은 동쪽초장1필드를 먼저 원본타일·주인공그림·테마/연출로 완성한 뒤 확대한다. T4는 실제기기/화면비·체감/저장재개·전체데모회귀·배포검수다. 확정출시일을 임의로 새로 정하지 않는다.

사용자는 기존 의뢰/계획에서 새 탐방을 편성·실행해 확인한다. 진행중 구탐방이면 그것을 마친 다음 새탐방부터 바뀐다. 지도/메뉴 정지, 벽/출구, 채집 후 재접속, 조우/기절 후 남은 활동을 확인한다. 노션 탐방부모·워크플로우 상단은 최신v32, 이전v31은 native toggle로 보존했으며 본문/기존자식링크 보존을 재조회 확인했다.

## 이전 인계 전문 — v31 이하 기록 보존

'''
receipts=[]
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 p=W/name; old=p.read_bytes()
 if old.startswith(header.encode('utf-8')):continue
 if old.startswith(b'# '+ '최신 인계 — v32'.encode('utf-8')):raise RuntimeError('v32 already exists with different content')
 backup=R/'baseline/planning_before'/name;backup.parent.mkdir(parents=True,exist_ok=True)
 if backup.exists():assert backup.read_bytes()==old
 else:backup.write_bytes(old)
 p.write_bytes(header.encode('utf-8')+old)
 receipts.append(dict(path=str(p),old_bytes=len(old),prior_sha256=hashlib.sha256(old).hexdigest(),old_body_byte_preserved=p.read_bytes().endswith(old)))
(R/'context_update_receipt.json').write_text(json.dumps(receipts,ensure_ascii=False,indent=2),encoding='utf-8')
report=R/'구현_검수_보고.md'; raw=report.read_text(encoding='utf-8')
if url not in raw:report.write_text(raw+'\n노션 최신 상세: '+url+'\n',encoding='utf-8')
f=R/'final_verification.json'; data=json.loads(f.read_text(encoding='utf-8'))
data['notion_record']=json.loads((R/'notion_record_receipt.json').read_text(encoding='utf-8'))
data['context_old_body_preserved']=all(x['old_body_byte_preserved'] for x in receipts)
f.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(updated=len(receipts),old_body_preserved=data['context_old_body_preserved'],notion_status=data['notion_record']['status']),ensure_ascii=False))
