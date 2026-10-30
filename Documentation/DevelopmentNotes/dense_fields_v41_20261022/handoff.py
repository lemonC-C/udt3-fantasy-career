from pathlib import Path
import json,hashlib,shutil,os
R=Path(__file__).resolve().parent;W=R.parent.parent
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
section='''# 최신 인계 — v41 초장·숲길 밀도와 좁은 길 · 2026-10-22

이 절이 아래 v40 이하의 다음 작업 표기보다 우선한다. 사용자 요청에 따라 타일크기/줌5.5/한칸이동을 유지하고 초장·숲길17필드의 구조물/실제통행지형을 개편했다. T3 그림27/27(100%)유지/이번밀도개편 사용자검토대기. 승인작업묶음T1/T2완료2/4(50%)는전체게임완성률이아니다.

최신 상세 https://app.notion.com/p/4015072731a7817c96d4d4212209bdbc
먼저 output/dense_fields_v41_20261022/구현_검수_보고.md,final_verification.json,density_contract.json,visual_runner_result.json,unity_final.log를 읽는다.

- 기존시트 재사용/새이미지0. 나무/바위/덤불 밀도증가,흙길 주로1칸/일부2칸/작은공터/풀밭으로끊겨보이는구간. 실제통행칸은모두연결된다. 초장·숲길합산통행7688→2506/큰나무403→2973.17개손설계고유맵완성이나폭포·다리·새건물추가는아니다. 다른10필드지형/지역그래프/76출입구/진입점유지.
- 새탐방 layout2,진행중 layout1탐방은기존지형유지. 실제이동/상태검증/렌더러가동일버전을사용한다. Save23/수동schema4유지. 기존저장삭제/새게임불필요. 다음새탐방부터새배치. 시간단가/조우/위협/보상은변경하지않았다.
- 기존6소스만수정/전체원본baseline/source백업. 3186파일스냅샷허용밖변화0/신규에셋0/clone관련12해시일치/설정29복원/임시QA4제거. 사용자저장·원본Editor·프롤로그조작0.
- Unity6000.6.0f1 격리복제 첫실행exit0/563단언PASS/수집게임실행오류0. 변경전지형C#을QA클래스로컴파일해27맵40×24전칸의layout1통행/길판정일치,새27맵모든바닥도달가능/76왕복출입구/4귀환질문,17필드밀도증가,새지형에서막히는과거좌표·조사칸의layout1전체RunJSON복원,layout2복원/미지원3거부/같은필드버전변경렌더링을확인했다. 테스트후설명주석1줄만정정/의미동일검증.
- 실제04_InGame1600×900 native합성Mouse 귀환질문→아니오/전체Run불변→새입력→예→1회정산→결과→같은반달남은휴식/격리저장일치. 사전선언Current/가이드완료/탐방+휴식3/E2목표·원래시작문구/동초장(0,12)/이동0·시간0·획득0/0XP조건이다. 실제기기/자연경계도달/비어있지않은재고·XP전체정산/저장실패/전체데모·빌드는미검증이다. Play중위치/시간/RNG/보상/이동명령주입0.
- 렌더충돌/물·물가레이어·마스크/27테마·귀환표지/12재진입캐시558→558유지. dense_EastForestEasy.png/dense_EastPasture.png와legacy_*.png는같은줌5.5의지도중앙(20,12)선언검토본/자연도달증거아님.
- 노션최신v41/이전v40 toggle/기존본문·자식17개 재조회보존확인. 로컬인계도기존원문전체바이트를보존해최신절을앞에추가했다.

다음: 이번배치 사용자확인후 T4 실제키보드/터치·자연탐방/수집·전투/도주/기절/귀환→의뢰인계/수업해금→저장재개→전체데모종료/배포검수. 대표4재료/5의뢰연결은전체39의뢰완료가아니다. 출시일을임의로정하지않는다.

'''
records=[]
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 p=W/name;b=R/'baseline'/name;assert not b.exists();old=p.read_bytes();assert old.startswith('# 최신 인계 — v40'.encode());shutil.copy2(p,b);atomic(p,section.encode()+old);assert p.read_bytes().endswith(old)
 records.append({'path':str(p),'backup':str(b),'oldBytesPreserved':True,'before':hashlib.sha256(old).hexdigest()})
atomic(R/'handoff_verification.json',(json.dumps({'status':'PASS','files':records},ensure_ascii=False,indent=2)+'\n').encode())
n=json.loads((R/'notion_verification.json').read_text('utf-8'));assert n['status']=='PASS'
p=R/'final_verification.json';v=json.loads(p.read_text('utf-8'));v['notionUpdated']=True;v['handoffUpdated']=True;v['notionDetail']=n['detail'];atomic(p,(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode())
p=R/'구현_검수_보고.md';s=p.read_text('utf-8').replace('초장17필드 합산이 아니라 초장·숲길17필드 합산','초장·숲길17필드 합산');s+='\n노션 상세/부모/워크플로우 최신v41과 이전본문·자식17개 보존을 재조회확인했다. 로컬 두 인계문서도 전체원본백업/이전바이트유지 후 최신절을 앞에 추가했다. notion_verification.json/handoff_verification.json.\n';atomic(p,s.encode())
assert json.loads((R/'final_verification.json').read_text('utf-8'))==v
print('Notion and local handoffs verified; final record readback PASS.')
