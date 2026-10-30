from pathlib import Path
import hashlib,json
w=Path('N:/개인/0게임개발/UDT3');r=Path(__file__).parent
prefix='''# 최신 인계 — v24 데모 재방문 최소층 연결 / 2026-10-21

최신 구현·원고전문: https://app.notion.com/p/4005072731a7816ea912c2da2e5099c7
진행계획: https://app.notion.com/p/4005072731a781f3a356c73722f16660

현재 D단계 약95%, 데모마감1번 재방문연결 약90%(구현·자동검증완료/실제화면검수대기)다. 데모출시/전체게임완성률이아니다. 최신v24/Save23. 다음은계획2번 생활·탐방·전투 초반체감점검이며, 1번을다시개별NPC원고제작으로반복하지않는다.

먼저 output/demo_revisit_v24_20261021/구현_검수_보고.md, validation/final_verification.json, source_approval_review.json, 원고_전문.txt를읽는다. 아래v23이하의11명미연결/바룩단일등록은당시이력이다. 이전인계본문은바이트그대로보존했다.

- 가이오기존4재방문정의는유지하고 나머지12명에게 첫가능재방문선택형1건+같은반달두번째Micro01 1건을연결했다. 총24장면/기존바룩A제외23신규, 기본폴더17과합쳐생산41정의다. 원고·선택·기존게임ID 변경0/새영구게임ID0이다. 다른43시험장면·Stage1이후·추가변형은승격하지않았다.
- 기존Stage0 A~D는모두서수1,Micro는서수2다. 원래조건을고쳐A/C를1/2로만들지않았다. 에단A는실제밤비다음날이필요해보류하고승인B를골랐다. 현장작업/공개손님자리는승인연출의선정이며별도날씨/출근/긴급시뮬레이션증거를생성한것이아니다. Micro본문0+라도현JSON정확한Stage0조건은유지했다.
- 실제첫일반대화완료·HistoryKnown·현재확정영수증·같은NPC/활동/반달/칸·Stage0·실제방문서수·저장부재거절을재사용한다. active복원이우선,명시/자동시험모드의source0선택기를보존한다. 같은반달최초대화뒤둘째만남은Micro,다음반달첫만남은선택형이다. 나머지12명의세번째방문은기존인사로이어지는host상태를검사했다. 가이오는기존운영유지다.
- 예정교류완료친밀+4와공통팝업ACK를사용하며중복0이다. 새XP/Gold/Trust/직업/성향/카드/업무수락0,활동XP/비용은그대로다. UI·원고JSON·씬·편집에셋·이미지·음악·성장수치는바꾸지않았다.
- Save23/새직렬화필드0. v23 source1은바룩A/version1만허용하는계약을고정하고추가23장면은같은selectionSource필드의source2로구분한다. source0구시험/누락기본값을보존하며 source2목록밖/미지source3/잘못된testflag를거절한다. 새저장을구실행본으로다운그레이드해이어할수없다.
- 실제Unity6000.6.0f1 신규15그룹11,500단언·별도기존회귀12그룹1,307단언 PASS/실패0이다.12NPC×3선택·첫/두번째층·615디스크커서재개·다음반달반복·Stage/부재거절·완료+4/ACK·host선정·기존가이오를검사했다. 회귀로원고17개/genuine20·21·22/042파생친밀16·QA쓰기실패재시도도보존했다. 회귀로더예상수만17+24=41로갱신했다.
- 이번은inactivehost/도메인API이며실제렌더/포인터/음성/자연24활동완주미검수다. 표시·입력가드를통과시키는주입을하지않았다. 최종플레이때대표NPC의첫재방문→선택→친밀,둘째→짧은대화→친밀,셋째→기존인사와중간저장재개를확인한다. 저장삭제/새게임불필요.
- 생산3022개:기존C#3변경·새Core허용목록C#와meta2추가·기존3017개동일. clone설정29원문복구·임시도구6개보존후제거·소유Unity0·사용자저장/원본Editor미접근이다. 전체시험원고를켜지않고명시24개리소스만등록한다.

다음은조우약4/일·획득1개요청하의초급생존/수집/귀환부담검토다. C01첫전투의패배의도와일반탐방을구분한다. 이번수치변경0이다. 이후전체데모동선→실제배포본→사용자최종플레이로마감한다. 본편E첫해/5년·전체39의뢰14구간·관계후반원고는별도다.

## 이전 인계 전문 — v23 및 계획 정리 보존

'''.encode('utf-8')
rows=[]
for n in ['HANDOFF_20261021.md','PROJECT_CONTEXT.md','NEW_CHAT_START_20261021.txt']:
 p=w/n;old=p.read_bytes();assert old==(r/'baseline/handoff'/n).read_bytes(),n
 p.write_bytes(prefix+old);new=p.read_bytes();assert new[len(prefix):]==old
 rows.append({'path':str(p),'oldSha256':hashlib.sha256(old).hexdigest(),'newSha256':hashlib.sha256(new).hexdigest(),'oldBodyBytePreserved':True,'prefixBytes':len(prefix)})
(r/'validation/handoff_preservation.json').write_text(json.dumps({'status':'PASS','files':rows},ensure_ascii=False,indent=2),encoding='utf-8');print('PASS: three prior handoff bodies byte-preserved')
