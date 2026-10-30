from pathlib import Path
import json,hashlib,shutil,os
R=Path(__file__).resolve().parent;W=R.parent.parent
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
v=json.loads((R/'final_verification.json').read_text('utf-8'));q=json.loads((R/'visual_runner_result.json').read_text('utf-8'));assert v['status']==q['status']=='PASS' and q['assertions']==601
section='''# 최신 인계 — v42 나머지10맵·연속 이동·흰색 인형 · 2026-10-22

이 절이 아래 v41 이하의 다음 작업 표기보다 우선한다. 사용자 v41 확인 후 나머지10지역 배치/부드러운 한칸이동/첨부사진의흰색입체인형을 구현했다. T3 그림·배치27/27(100%)/이번결과 사용자확인대기. 승인묶음T1/T2완료2/4(50%)는 전체게임출시율이 아니다.

최신 상세 https://app.notion.com/p/4015072731a781059b22ebdf72bdcc1b
먼저 output/remaining_maps_v42_20261022/구현_검수_보고.md,final_verification.json,extended_contract.json,visual_runner_result.json,unity_final.log를 읽는다.

- 나머지10지역(마을/광야/갈라진바다/호수/성벽/성광장/북쪽4) 상세배치. 좁은길/공터와기존소품 재사용. 건물간격4칸/북쪽·광야·성벽3칸/기존초장·숲길·절벽2칸,물가는육지인접막힌칸만. 기존17필드 지형한칸도변경0/타일크기·줌5.5·지역좌표·76출입구/진입점유지. 공통규칙이며27손설계고유맵/새폭포·다리·NPC/해금완성은아니다.
- 새탐방layout3,기존layout1·2의지형·저장좌표/조사칸판정 보존. 실제이동/검증/렌더링같은버전사용. 기존17초장·숲길은layout2=3,나머지10지역만새지형. Save23/수동schema4/조우·시간단가·위협·보상유지. 지형은다음새탐방부터/캐릭터와이동개선은기존탐방에도적용. 저장삭제·새게임불필요.
- 기존0.14초표시/0.20초입력의0.06초대기를제거. TileStepSeconds(기본.20초)를공유하고SmoothStep를선형보간으로바꿨다. IsVisualStepInFlight가이전칸도착전새명령/코너자르기를막는다. 한프레임지연후여러명령몰아넣기0/동서남북한칸유지.
- 첨부처럼흰색둥근머리·막대팔다리7조각을Unity기본구/캡슐로구성. 새래스터생성0/충돌체0/발밑Y정렬·그림자/연속보행위상/프레임중복진행방지. Resources/Exploration/WhiteMannequin.shader를명시로드해배포참조누락을방지했다. 실제빌드는미검증. Renderer useWhiteMannequin/mannequinColor/mannequinScale 편집,false면기존그림복귀. 원본27Theme/playerFrames보존. character_reference.jpg에첨부보존.
- 격리Unity6000.6.0f1 최종전체컴파일/그래픽Play exit0·601단언PASS/수집게임실행오류0. 첫검수601PASS후Resources참조를보강해재검수601PASS. 첫PASS소스/로그/격리저장은attempt1_pass_before_build_resource_fix보존.
- 이전C#지형2스냅샷과27×40×24전칸의layout1·2길/통행판정동일/17필드layout2=3/새27맵모든바닥연결·10지역통로축소/76왕복출입구/4귀환질문/세버전전체RunJSON복원·미지원4거부·동일필드버전전환 확인. 선형이동10/25/50/75/95%위치/도착즉시다음입력허용·인형7Mesh/충돌0/Resources공용셰이더출력/물가레이어·범위/캐시559→559 확인.
- 실제04_InGame1600×900 native합성Mouse: 경계입력→질문→아니오/전체Run불변→새입력→예→1회정산→결과→같은반달남은휴식/격리저장일치. 사전선언Current/가이드완료/탐방+휴식3/E2목표·원래시작문구/동초장(0,12)/이동0·시간0·획득0/0XP다. Play중위치/시간/RNG/보상/이동명령주입0. 실제기기/자연연속보행체감/전체탐방·의뢰/비어있지않은재고·XP전체정산/실저장실패/전체데모·빌드는미검증.
- detailed_*.png11장은지도중앙(20,12)/줌5.5선언검토본/자연도달증거아님. 흰색인형은모든테마에표시됨.
- 기존5소스 원본baseline/source백업/새shader+meta2파일. 전체3186→3188허용밖변화0/clone관련12해시일치/설정29복원/임시QA6제거. 사용자저장·원본Editor·프롤로그조작0. 노션최신v42/이전v41 toggle/기존본문·자식18개와로컬이전원문바이트보존확인.

다음은이번결과확인후T4실제키보드/터치·자연탐방/수집/전투/도주/기절/귀환/의뢰인계·수업해금/저장재개/전체데모·배포검수다. 대표4재료/5의뢰연결은전체39의뢰완료가아니다. 출시일을임의로정하지않는다.

'''
records=[]
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 p=W/name;b=R/'baseline'/name;assert not b.exists();old=p.read_bytes();assert old.startswith('# 최신 인계 — v41'.encode());shutil.copy2(p,b);atomic(p,section.encode()+old);assert p.read_bytes().endswith(old);records.append({'path':str(p),'backup':str(b),'oldBytesPreserved':True,'before':hashlib.sha256(old).hexdigest()})
atomic(R/'handoff_verification.json',(json.dumps({'status':'PASS','files':records},ensure_ascii=False,indent=2)+'\n').encode())
n=json.loads((R/'notion_verification.json').read_text('utf-8'));assert n['status']=='PASS';v['notionUpdated']=True;v['handoffUpdated']=True;v['notionDetail']=n['detail'];atomic(R/'final_verification.json',(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode())
p=R/'구현_검수_보고.md';text=p.read_text('utf-8');text+='\n노션상세/부모/워크플로우 최신v42와 기존전체본문·자식18개 보존을 재조회확인했다. 로컬 두 인계문서도 전체원본백업 후 기존바이트를유지해최신절을앞에추가했다. notion_verification.json/handoff_verification.json.\n';atomic(p,text.encode())
assert json.loads((R/'final_verification.json').read_text('utf-8'))==v
print('Final readback PASS; local original bytes and Notion history/18 children preserved.')
