from pathlib import Path
import hashlib,json,os,shutil
R=Path(__file__).resolve().parent;W=Path('N:/개인/0게임개발/UDT3')
def sha(data):return hashlib.sha256(data).hexdigest()
def atomic(p,data):
 tmp=p.with_name(p.name+'.stage');assert not tmp.exists();tmp.write_bytes(data);os.replace(tmp,p);assert p.read_bytes()==data
n=json.loads((R/'notion_verification.json').read_text('utf-8'));assert n['status']=='PASS' and all(c['historyPreserved'] and c['childrenPreserved'] for c in n['checks'])
section='''# 최신 인계 — v40 마을 그림·귀환 표지 / 27필드 연결 · 2026-10-22

이 절이 아래 v39 이하의 다음 작업 표기보다 우선한다. 사용자 승인 후 마지막 Village 그림과 마을방향 귀환표지를 적용했다. T3 그림27/27(100%) 구현 완료/사용자 확인 대기,승인 작업묶음 T1/T2완료2/4(50%)다. 전체게임/출시 완성률이 아니다. Save23/수동탐방형식4 유지.

최신 상세: https://app.notion.com/p/4015072731a78109b306fb4e0eef4df5
먼저 output/village_finish_v40_20261022/구현_검수_보고.md,visual_runner_result.json,theme_build_result.json,final_verification.json,copy_fix.json,published_art_manifest.json을 읽는다.

- built-in image_gen으로 소품·집그림 귀환표지2PNG. Art/Exploration/Village_v01/{props,return_sign}.png와 Unity동일폴더. 소품1254square/PPU300/4Sprite/실제alpha/발밑pivot,표지1164×1351/PPU1164/pivot(.50128866,.12583272)/scale.9. 코드픽셀수정0/원본해시일치. 전체프롬프트·참조역할·생성/저장경로 generation_manifest.json,분할/알파 atlas_manifest.json.
- VillageTheme은 기존 잔디·성광장포석·인물12프레임을 공유한다. 작은 집/생울타리/울타리/꽃/새길재질 연결. 27필드 그림 연결이며27개 손설계 고유맵/NPC/사건 완성이 아니다. 마을 안 자유보행/새NPC/활동은 추가하지 않았다.
- 동초장→서/서초장→동/남초장→북/저녁별길→남의4출구에만 수동 집표지. 노란출구 유지/통로옆/전체bounds40×24내 .08여백/Collider·Button·입력0. 명시테마우선·비활성/불일치/표지누락의기존표시 폴백 보존. VillageTheme.asset의 villageReturnSign/scale과소품/새재질_Color에서편집.
- Unity격리복제 최종exit0/440단언PASS/수집게임실행오류0. 27맵76방향출입구/4귀환표지/5폴백/전칸충돌/물·물가레이어/12재진입캐시558→558. 첫실행QA TextureImporter API CS1061은 빌더·Play전에 중단,ReadTextureSettings 호환검사로수정. 두번째439PASS후문구문제를발견해증거를attempt2_pass_before_copy_fix에보존,세번째빌더재실행없이440PASS.
- 실제04_InGame1600×900 native합성Mouse: 경계입력→질문→아니오·전체Run불변/누름초기화→새입력→예→귀환정산1회/결과→다음예정휴식→같은반달 남은계획·격리저장일치. 사전선언Current/가이드완료/탐방+휴식3/E2목표·원래초기문구/동초장(0,12)/이동0·시간0·획득0이다. 첫영수증1/0XP→다음휴식2영수증. 자연경계도달/非空재고·XP정산/実저장실패/물리기기/전체데모·배포 증거는 아니다. Play중 위치·시간·RNG·보상·이동명령주입0.
- 실제캡처에서다른지역도서쪽초장으로표시되는기존정적문장을발견했다. ActivityPlanCatalog.asset 결과문1개만 “탐방을 마치고 마을로 돌아왔다.”로수정/전체원본백업. 활동ID·선택키·보상·정산/Inspector편집보존. 목표지명을방문사실로추정하지않는다.
- home_exit_review.png는 실제본편카메라,return_prompt_review.png/return_result_review.png/remaining_plan_review.png는 실제질문/결과/다음휴식, village_review.png는별도선언Village검토본이다.
- 기존26Theme/meta52파일보존/새9파일/소스2개+결과문1개변경. 전체스냅샷3177→3186 허용밖변화0/관련clone15일치/설정29복원/임시QA4제거. 사용자저장·원본Editor조작0. Map/Runtime/씬/대화원고/프롤로그/음악/수치/저장형식보존.
- 노션부모·워크플로우 최신v40/이전v39 toggle/기존본문·자식16개 재조회보존확인. 이번로컬인계도기존원문바이트를그대로보존해앞에추가한다.

확인: 컴파일후 Play재시작,마을방향출구에서표지·귀환질문을확인한다. 저장삭제/새게임불필요. 구자동탐방은완료뒤다음새수동탐방부터다.
다음: T3사용자확인→T4실제키보드/터치·자연탐방/수집·전투/도주/기절/귀환→의뢰인계/수업해금→저장재개→전체데모종료/배포검수. 대표4재료/5의뢰 연결은전체39의뢰완료가아니다. 출시일을새로정하지않는다.

'''
section=section.replace('非空','비어있지않은').replace('実저장','실제저장')
records=[]
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 p=W/name;b=R/'baseline'/name;assert not b.exists();old=p.read_bytes();assert old.startswith('# 최신 인계 — v39'.encode())
 shutil.copy2(p,b);data=section.encode('utf-8')+old;atomic(p,data);assert p.read_bytes().endswith(old)
 records.append({'path':str(p),'backup':str(b),'before':sha(old),'after':sha(data),'oldBytesPreserved':True})
atomic(R/'handoff_verification.json',(json.dumps({'status':'PASS','files':records},ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
vpath=R/'final_verification.json';v=json.loads(vpath.read_text('utf-8'));assert v['status']=='PASS';v['notionUpdated']=True;v['handoffUpdated']=True;v['notionDetailPage']=n['detailPage'];atomic(vpath,(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
report=R/'구현_검수_보고.md';old=report.read_bytes();addition='\n## 기획·인계 반영 확인\n\n노션 상세 https://app.notion.com/p/4015072731a78109b306fb4e0eef4df5 를 작성하고 부모·워크플로우 최신v40을 반영했다. 이전v39를 toggle로 보존하고 기존전체본문·자식16개 동일함을 재조회 확인했다. notion_verification.json. PROJECT_CONTEXT.md/HANDOFF_20261021.md는 전체원본백업 후 최신절을 앞에 추가하고 기존원문바이트가 그대로 끝에 남는지 확인했다. handoff_verification.json.\n';atomic(report,old+addition.encode('utf-8'))
assert json.loads(vpath.read_text('utf-8'))==v and report.read_bytes()==old+addition.encode('utf-8')
print('Local handoffs prepended with original bytes preserved. Notion history/16 child pages verified. Final records read back.')
