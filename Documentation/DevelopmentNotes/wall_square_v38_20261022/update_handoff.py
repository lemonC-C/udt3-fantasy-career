from pathlib import Path
import json
R=Path(__file__).resolve().parent;root=R.parent.parent
summary='''# 최신 인계 — v38 성벽·성 광장 / 22필드 그림 연결 · 2026-10-22

이 절이 아래 v37 이하의 다음 작업 표기보다 우선한다. 사용자 v37 확인 뒤 성벽·성 광장 두 테마를 적용했다. T3 그림 연결22/27필드, 타일맵4묶음 중 T1/T2 완료 기준50% 유지. 전체 게임/출시 완성률이 아니다. Save23/수동탐방형식4 유지.

최신 상세: https://app.notion.com/p/4015072731a781539453d4cf0c3c4a96
먼저 output/wall_square_v38_20261022/구현_검수_보고.md, visual_runner_result.json, theme_build_result.json, final_verification.json, published_art_manifest.json을 읽는다.

- 성벽: 이끼 낀 포석·담쟁이 벽조각·관목·석재 잔해·작은 파편. 성 광장: 밝은 포석·표석·화단·짐 상자·꽃. 기존 흙길·지도/충돌·게임수치 보존. 기존 지형 위 그림 테마 작업이며 새 지역 사건/NPC/손설계 성곽 지형 추가는 아니다.
- built-in image_gen으로 새4PNG 제작. Art/Exploration/Wall_v01/{ground,props}.png와 CastleSquare_v01/{ground,props}.png, Unity 동일 아트 폴더. 1254square·땅 불투명/소품 실제 알파. 원본 픽셀 코드 수정0/양쪽 해시 일치. 지면 PPU1254=한칸,소품 각4Sprite/PPU300/발밑pivot. 전체 프롬프트/원본경로 generation_manifest.json,분할/알파 atlas_manifest.json.
- Wall/CastleSquareTheme 두 개와 새경로 재질2개 추가. 기존20Theme/meta 40개 해시 보존. Renderer 테마 대상 두 줄만 변경. 물 표현/명시테마/폴백 보존. 큰 벽조각 약1.93×1.47칸, 길가소품 폭 .85칸 이하. 각 테마 scale/blockedTint 또는 새 재질 _Color를 편집한다.
- Unity6000.6.0f1 격리복제 전체컴파일/그림빌드/그래픽Play 첫실행 exit0·355단언PASS·실행오류0.27맵76출구/검토본마을확인4곳·22아트5도형·모든칸충돌·새4PNG/8Sprite/PPU·호수/바다레이어/물가소품/마스크보존·자동/명시테마/폴백·10재진입 캐시460→460 확인.
- 실제04_InGame1600×900 native 합성Mouse/Keyboard 한칸/M지도정지/재개/기존비용/격리저장 일치 PASS. Current/가이드완료/확정 탐방+휴식3/E2목표와 원래초기문구 유지/CastleSquare(20,12) 이동0·시간0·획득0의 사전선언 체크포인트다. 자연 성광장도달/신규의뢰/물리기기/전체데모·배포 증거는 아니다. Play중 위치/시간/난수/보상/이동명령 주입0.
- square_review.png는 실제 본편 카메라 지도출력. wall_review.png는 별도 성벽5.5 시각검토본, square_layout_review.png는 별도 성광장12 조감도다. 이전 GPU80/실제귀환 전체정산흐름은 이번에 반복하지 않았다.
- 원본Renderer백업, 새그림/폴더meta/재질/테마18파일. 첫컴파일전3130→3148 스냅샷 허용밖 변화0·관련20clone해시일치·설정29복원·임시감사4제거. 사용자저장/원본Editor조작0, 기존Map/Runtime/씬/원고/아트·음악/성장·조우·보상수치 유지.
- 노션 부모/워크플로우 최신v38·이전v37 native toggle와 기존본문/자식14개 보존을 재조회 확인했다. workflow 첫 전체요약 치환 미일치 후 제목/경계만 최소치환 재시도로 해결했다. notion_verification.json 참조.

확인: 컴파일 후 Play 재시작. 기존 연결 지도에서 성벽/성 광장으로 이동해 확인한다. 저장삭제/새게임 불필요, 구자동탐방은 완료 후 다음 새수동탐방부터다. 이번2테마는 사용자 검토 대기다.
다음 T3은 북쪽4지역, 그 뒤 마을 표시다. T4 실제기기·자연동선/저장재개·전체데모/배포 검수는 남아 있다. 출시일을 새로 정하지 않는다.

## 이전 인계 전문 — v37 이하 기록 보존

'''
result={}
for name in ('PROJECT_CONTEXT.md','HANDOFF_20261021.md'):
 target=root/name;old=target.read_bytes();backup=R/'baseline'/name;assert not backup.exists();backup.write_bytes(old)
 target.write_bytes(summary.replace('\n','\r\n').encode('utf-8')+old)
 assert target.read_bytes().endswith(old)
 result[name]={'previousBytes':len(old),'newBytes':target.stat().st_size,'previousBytesPreserved':True}
(R/'handoff_verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
vpath=R/'final_verification.json';v=json.loads(vpath.read_text('utf-8'))
v['notionUpdated']=True;v['notionDetail']='https://app.notion.com/p/4015072731a781539453d4cf0c3c4a96';v['localHandoffPreserved']=result
vpath.write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
with (R/'구현_검수_보고.md').open('a',encoding='utf-8') as f:f.write('\n노션 상세 https://app.notion.com/p/4015072731a781539453d4cf0c3c4a96 및 기존 부모/워크플로우의 최신v38·이전v37 접기를 반영했다. 기존본문·자식14개 보존을 재조회 확인했다. PROJECT_CONTEXT.md/HANDOFF_20261021.md는 이전 원문 바이트를 보존해 새 인계를 앞에 추가했다. 근거 notion_verification.json·handoff_verification.json.\n')
print(json.dumps(result,ensure_ascii=False))

