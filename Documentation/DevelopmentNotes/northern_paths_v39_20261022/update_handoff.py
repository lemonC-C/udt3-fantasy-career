from pathlib import Path
import json,os
R=Path(__file__).resolve().parent;root=R.parent.parent
def atomic(p,data):
 tmp=p.with_name(p.name+'.v39stage');assert not tmp.exists();tmp.write_bytes(data);os.replace(tmp,p);assert p.read_bytes()==data
summary='''# 최신 인계 — v39 북쪽 네 지역 / 26필드 그림 연결 · 2026-10-22

이 절이 아래 v38 이하의 다음 작업 표기보다 우선한다. 사용자 v38 확인 뒤 저녁 별길·골고다·죽음길·빛의 하늘길 테마를 적용했다. T3 그림26/27필드, 타일맵4묶음 중T1/T2완료 기준50%유지. 전체게임/출시율이 아니다. Save23/수동탐방형식4 유지.

최신 상세: https://app.notion.com/p/4015072731a78149ae00f2aa9c0997bf
먼저 output/northern_paths_v39_20261022/구현_검수_보고.md,visual_runner_result.json,theme_build_result.json,final_verification.json,published_art_manifest.json을 읽는다.

- 원작11테마 Bible https://app.notion.com/p/3bd5072731a7812ca7a9ebb559377f58 의 북쪽 분위기를 확인했다. 저녁 별길은 네이비 별하늘·보라빛 구름,골고다는 회색/보라 거친 돌길,죽음길은 더짙은 보라,빛의 하늘길은 흰 구름·연한파란하늘·금빛이다. 원작 러너 규칙은 도입하지 않았다. 출처·추출·범위 design_basis.json.
- built-in image_gen으로 새6PNG. Art/Exploration/NorthernPaths_v01/{cloud,night_sky,day_sky,stone,cloud_props,stone_props}.png 및 Unity동일아트폴더. 1254square,지면/하늘4종 불투명·소품2시트 실제알파. 코드픽셀수정0/양쪽해시일치. 전체프롬프트/원본경로 generation_manifest.json,분할/알파/발밑pivot atlas_manifest.json. terrainPPU1254=한칸/props8SpritePPU300,분할선알파0.
- 4신규Theme/4PathBlend.mat,기존22Theme/meta44파일 보존. 구름2지역과 암석2지역은 공유시트·지역별색보정이며4고유사건/손설계지형 완성은 아니다. 별소품은 장식이다. 최종전/새해금/의뢰/난이도공란·최종전?메모/지형·충돌·출구·성장·위협·조우·보상 변경0. Renderer자동테마대상4줄만추가. 기존인물12프레임/셰이더·물표시/폴백유지.
- Unity6000.6.0f1 격리복제 첫실행은 준비중 Editor가먼저시작돼 전용식별 보호검사에서 중단(테마생성/Play0). 당시소스/설정/로그 attempt1_identity_guard 보존. 준비완료확인뒤 재실행 전체컴파일/그림빌드/그래픽Play exit0·374단언PASS·실행오류0.
- 27맵76방향출입구/검토본마을확인4곳·26아트1도형·모든칸충돌·새6PNG/8Sprite/PPU·4테마참조·기존호수/바다레이어/물가소품/마스크·자동/명시테마/폴백·12재진입 캐시536→536 확인.
- 실제04_InGame1600×900 native합성Mouse/Keyboard 한칸/M지도정지·재개/기존비용/격리저장일치PASS. Current/가이드완료/탐방+휴식3/E2목표·원래초기문구유지/EveningStarPath(20,12) 이동0·시간0·획득0 사전선언체크포인트다. 자연북쪽도달/신규의뢰/물리기기/전체데모·배포 증거가 아니다. Play중위치/시간/난수/보상/이동명령 주입0.
- evening_review.png는 실제본편카메라 지도출력. golgotha_review.png/death_review.png/light_review.png는 각별도선언5.5 시각검토본이며 자연도달증거는 아니다. 이전GPU80/실제귀환전체정산은 이번에반복하지않았다.
- 원본Renderer백업,새그림/폴더meta/재질/테마29파일. 첫컴파일전3148→3177스냅샷 허용밖변화0/관련31clone해시일치/설정29복원/임시검수4제거. 사용자저장·원본Editor조작0. 기존Map/Runtime/씬/원고/아트·음악/수치/저장형식보존.
- 노션부모/워크플로우 최신v39·이전v38 native toggle와기존본문·자식15개 보존 재조회확인. notion_verification.json 참조. 로컬 인계는 이전원문 바이트를 보존해 새절을 앞에 추가했다.

확인: 컴파일 후 Play 재시작,연결필드에서 북쪽4지역으로 이동해 확인한다. 저장삭제/새게임불필요. 구자동탐방은 완료뒤다음새수동탐방부터다. 이번4테마는사용자검토대기다.
다음 T3은 마을 진입 표시1곳이다. T4 실제기기·자연동선/저장재개·전체데모/배포검수는 남아있다. 출시일을 새로 정하지 않는다.

## 이전 인계 전문 — v38 이하 기록 보존

'''
receipt={}
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 target=root/name;old=target.read_bytes();backup=R/'baseline'/name;assert not backup.exists();atomic(backup,old)
 atomic(target,summary.replace('\n','\r\n').encode('utf-8')+old);assert target.read_bytes().endswith(old)
 receipt[name]={'previousBytes':len(old),'newBytes':target.stat().st_size,'previousBytesPreserved':True}
atomic(R/'handoff_verification.json',(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
vpath=R/'final_verification.json';v=json.loads(vpath.read_text('utf-8'));v.update(notionUpdated=True,notionDetail='https://app.notion.com/p/4015072731a78149ae00f2aa9c0997bf',localHandoffPreserved=receipt)
report=R/'구현_검수_보고.md';body=report.read_text('utf-8')
footer='\n노션 상세 https://app.notion.com/p/4015072731a78149ae00f2aa9c0997bf 와 기존 부모/워크플로우 최신v39·이전v38 접기를 반영했다. 기존본문·자식15개 보존을 재조회 확인했다. PROJECT_CONTEXT.md/HANDOFF_20261021.md는 이전원문 바이트를 보존해 새인계를 앞에 추가했다. notion_verification.json/handoff_verification.json 참조.\n'
atomic(report,(body+footer).encode('utf-8'))
atomic(vpath,(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
assert report.read_text('utf-8')==body+footer and json.loads(vpath.read_text('utf-8'))==v
assert json.loads((R/'handoff_verification.json').read_text('utf-8'))==receipt
for name in receipt:assert (root/name).read_bytes().endswith((R/'baseline'/name).read_bytes())
print(json.dumps({'status':v['status'],'notionUpdated':v['notionUpdated'],'localDocumentsPreserved':len(receipt),'artFields':v['artFields']},ensure_ascii=False))

