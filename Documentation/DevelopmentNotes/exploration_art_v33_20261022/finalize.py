from pathlib import Path
import json,hashlib
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
load=lambda p:json.loads((R/p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
qa=load('visual_runner_result.json');published=load('published_art_manifest.json')
existing=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewTheme.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs']
shader='Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPasturePath.shader'
allowed=set(existing+[shader,shader+'.meta']+[x['path'] for x in published])
base=load('baseline/production_before_first_compile.json')
diff=[];missing=[]
for rel,h in base.items():
 if not (P/rel).exists():missing.append(rel)
 elif sha(P/rel)!=h:diff.append(rel)
current={str(p.relative_to(P)).replace('\\','/') for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
new=sorted(current-set(base));unexpected=sorted((set(diff)|set(new))-allowed)
originals=[dict(path=rel,baseline_exists=(R/'baseline/source'/rel).exists(),changed=(R/'baseline/source'/rel).exists() and sha(R/'baseline/source'/rel)!=sha(P/rel)) for rel in existing]
sync=[dict(path=rel,sha256=sha(P/rel),clone_equal=(C/rel).exists() and sha(C/rel)==sha(P/rel)) for rel in sorted(allowed)]
settings=[dict(path=str(p.relative_to(P)).replace('\\','/'),equal=(C/p.relative_to(P)).exists() and p.read_bytes()==(C/p.relative_to(P)).read_bytes()) for p in (P/'ProjectSettings').rglob('*') if p.is_file()]
temp=[str(p) for name in ('ExplorationArtV33Build.cs','ExplorationArtV33Build.cs.meta','ExplorationArtV33Audit.cs','ExplorationArtV33Audit.cs.meta') if (p:=C/'Assets/_UDT3/Scripts/Editor'/name).exists()]
checks=dict(unity_graphics_qa=qa['status']=='PASS' and qa['pathSeamsVerified'],source_preserved=not missing and not unexpected and all(x['baseline_exists'] and x['changed'] for x in originals),clone_source_and_art_sync=all(x['clone_equal'] for x in sync),settings_restored=all(x['equal'] for x in settings),temporary_tools_removed=not temp)
result=dict(status='PASS' if all(checks.values()) else 'FAIL',checks=checks,baseline_timing='Production snapshot after first renderer implementation, before first Unity compile; original two changed sources backed up separately.',baseline_files=len(base),changed_existing=originals,new_files=sorted(allowed-set(existing)),unexpected_changes=unexpected,missing=missing,source_sync=sync,settings=settings,remaining_temp_files=temp,geometry_maps=qa['previewMaps'],directed_gates=qa['previewDirectedGates'],qa_assertions=qa['assertions'],path_seam_pairs=qa['pathSeamPairs'],path_seam_pixels=qa['pathSeamPixels'],path_green_controls=qa['pathSeamGreenControls'],captures=qa['captures'],physical_device_tested=False,user_saves_accessed=False,production_editor_operated=False,scope='T3 first EastPasture art review; other26fields keep previous review shapes; traveler appearance provisional',overall_four_package_progress_percent=50)
(R/'final_verification.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
folder=Path(qa['folder'])
report=f'''# v33 東쪽 초장 첫 아트 적용 · 구현·검수 보고

2026-10-22. T3의 첫 필드인 동쪽 초장에 원본 손그림 아트를 적용했다. T3 전체 완료가 아니며, 나머지26필드는 이전 검토 도형을 유지한다. 타일맵4묶음 중 T1/T2 대표완료로 약50%를 유지한다. 최종 주인공 외형과 모든 지역의 최종아트 승인으로 취급하지 않는다.

## 1. 제작·적용한 내용

기존 폴더에는 완성 배경·NPC 초상·새싹 적은 있었으나 실제 지면/길/수풀 타일과 방향별 플레이어 시트는 없었다. 기존 밝은 봄 배경의 황록색 수목, 크림색 길, 부드러운 손그림 분위기를 참고해 built-in image_gen으로 새 원본4장을 생성했다. 제시된 타일맵 참고 이미지의 원본 자산을 찾았거나 그 시트를 그대로 사용했다고 주장하지 않는다.

|원본|실제 규격|Unity에서의 용도|
|---|---|---|
|grass.png|1254×1254 RGB|잔디 지면1칸|
|dirt.png|1254×1254 RGB|흙길 지면1칸·인접16방향 경계혼합|
|props.png|1254×1254 RGBA|나무/수풀/바위/꽃4개 Sprite|
|traveler.png|1448×1086 RGBA|남/서/동/북4방향×대기/걸음A/걸음B 12개 Sprite|

원본 저장: `N:/개인/0게임개발/UDT3/Art/Exploration/EastPasture_v01/`. Unity 사용본: `D:/unity/project/UDT3/UDT3/Assets/_UDT3/Art/Exploration/EastPasture_v01/`. 생성 원본은 변경 없이 복사했고 해시를 기록했다. 실제 생성 규격이 프롬프트 요청과 달라 가져오기에서 원본 크기를 유지했다. props는 규칙적인2×2가 아니므로 실제4개 실루엣에 맞춘 SpriteRect를 사용했다. traveler는362×362의4×3이며 발 위치별 pivot을 조정했다. PNG를 다시 그리거나 배경색으로 투명도를 대신하지 않았다.

실행 도구와 최종 프롬프트4개 전문은 generation_manifest.json, 실제 크기/투명도/원본해시는 art_analysis.json, 네이티브 SpriteRect/pivot은 atlas_manifest.json에 있다. 새로 만든 공통 여행자는 이동 표시를 검토하기 위한 외형이며, 기존 친구/NPC를 주인공으로 바꾸거나 캐릭터 생성 성별·외형을 확정한 것이 아니다.

## 2. 표시 규칙과 편집 위치

`Assets/_UDT3/Resources/Exploration/EastPastureTheme.asset`이 동쪽 초장에만 자동 적용된다. 원래 씬의 명시 Theme가 있으면 그것을 우선한다. 자동 테마의 useArtwork를 끄면 도형으로 돌아가며, 적용 필드·Sprite·색·크기·12개 인물 프레임은 Inspector에서 바꿀 수 있다. 원본이미지의 아트 디자인 변경과 Sprite 연결/크기 조정은 구별한다. 다른26필드·기존 독립 검토씬 이동/지도를 함께 보존했다.

잔디를 깔고 별도 흙길 레이어에서 인접칸 정보를 써 경계를 섞는다. 이동 확정 뒤 .14초 동안 표시만 보간하며 실제 시간/좌표/조우 명령은 기존 T2가 소유한다. 처음 저장 복원과 필드 변경은 즉시 위치를 맞춘다. 인물은 이동 방향과 대기/걸음 프레임으로 표시한다. 나무/수풀/바위와 인물은 발밑Y에 따라 앞뒤가 바뀐다. 막힌 칸의 길 인접면은 항상 바위나 수풀로 드러나게 해 보이지 않는 벽을 줄였다. 내부막힌지면도 어둡게 구분했다. 통행 가능한 칸이나 충돌·출입구 좌표는 바꾸지 않았다.

최초 실제 렌더에서 RGB로 전달한 길 연결 정보가 Unity 색상 처리에 영향을 받아 빗살 같은 풀 틈이 생겼다. 알파 채널의 별도 연결값으로 바꾸고 실제 표시 투명도와 분리했다. 수정 전 기능검수 PASS가 그림 품질 PASS를 뜻하지 않았으므로 최초 화면/JSON은 visual_runner_before_path_edge_fix.json과 첫 evidence폴더에 보존했다. 최종 픽셀 검사와 눈으로 본 화면에서 틈 해소를 확인했다.

## 3. 실제 Unity 검수와 한계

Unity6000.6.0f1 전체 컴파일·그래픽 실행 최종 exit0. {qa['previewMaps']}맵/{qa['previewDirectedGates']}방향 출구의 독립 미리보기 회귀, 가져온4이미지의 크기·실제알파·4소품/12프레임·지원셰이더·범위·발밑정렬,64회 재진입 캐시를 검사했다. 생성목록은28→28로 증가하지 않았다. 전역 메모리/모든 플랫폼 성능 보증으로 확대하지 않는다.

길 경계는 실제 카메라에서 {qa['pathSeamPairs']}쌍/{qa['pathSeamPixels']}개 흙길 픽셀과 {qa['pathSeamGreenControls']}개 바깥 잔디 대조점을 통과했다. 이 검사는 보존한 잘못된 화면의 풀 틈을 잡아내는 것도 확인했다. 실제04_InGame의 E2 새 탐방 화면, native InputSystem/EventSystem 합성Mouse의 화면조이스틱 이동·놓기, 지도열림 정지·복귀, 실제디스크와 상태일치를 확인했다. 실제1600×900 PNG {len(qa['captures'])}장을 남겼다.

단언 {qa['assertions']:,}개에는 프레임 대기 반복을 포함하므로 독립 시나리오 수로 세지 않는다. 본편 화면은 Play 이전 Current/가이드완료태그/확정탐방계획/E2 초기좌표를 선언한 fixture다. 자연육성으로 그 시점까지 온 증거가 아니다. Village 도형복귀·수풀 앞뒤 위치·길픽셀 검사는 별도 시각 fixture로 구분하며 합법 플레이 경로/실제 탐방 이동으로 부르지 않는다. 물리키보드·휴대폰터치·C01까지 자연전체동선·배포본 검수는 남았다.

최종 캡처 폴더: `{folder}`. `02_actual_host_1600x900.png`가 실제 본편 화면이다. 나머지 이미지 역할은 visual_runner_result.json의 captures[].role을 읽는다.

## 4. 보존 범위

기존 C#2개(Theme/Renderer)와 새 길 Shader/meta2개, 아트/Material/Theme/폴더meta15개만 작업 범위다. PNG4개·소품4개·인물12프레임이며 별도4개PNG를16개원본으로 세지 않는다. Map 정의·수동이동 런타임·저장 검증·보상·의뢰·원고·씬·기존 배경과 음악·사용자 저장은 변경하지 않았다. v32의 Save23/탐방형식4 및 진행중 구형식2/3의 운영을 유지한다. 이번에 v32의791단언이나 전체C01을 새로 돌렸다고 하지 않는다.

원본2개를 별도 보관했고 첫 컴파일직전 생산 {len(base)}파일의 해시와 허용 범위 밖 변경0을 확인했다. 새 아트/소스는 clone과 바이트 일치한다. 격리 QA 회사/제품 저장 공간만 사용하고 원본 Editor는 조작하지 않았다. 검수 후 clone 설정29파일을 생산본과 같게 복원하고 임시검수 소스/meta4파일을 제거했다. 재사용 clone의 기존 과거QA 도구는 보존했다.

## 5. 사용자가 확인할 순서와 다음 작업

빠른 화면검토: Unity ‘UDT3 → 탐방 → 타일맵 이동 검토본 열기 → Play’. 처음 동쪽 초장에 새 그림이 표시된다. 방향키/WASD·화면 조이스틱으로 네 방향을 걷고, 수풀 가까이/뒤쪽과 길 모서리를 확인한다. 서쪽 마을·동쪽 숲길·남쪽 초장으로 가면 그 필드는 아직 도형이다. 동쪽 초장으로 돌아오면 그림이 다시 적용된다.

본편에서는 동쪽 숲길(E2) 탐방을 새로 시작하면 동쪽 초장에서 이 그림으로 출발한다. 다른 목표 탐방은 지도상 동쪽 초장에 실제 도착했을 때 그림을 본다. 저장 삭제나 새 게임은 필요 없다. 기존 진행중 자동탐방은 v32의 보존 정책대로 끝낸 뒤 새 탐방부터 바뀐다.

이제 이 첫 필드의 색감·인물크기·길/수풀 밀도를 플레이하며 확인한다. 그 느낌을 기준으로 T3의 나머지 초장·숲·호수·광야·바다·성벽/성광장·북쪽 테마를 확대한다. 공통 여행자 외형은 별도 검토사항이다. T4 실제기기·전체데모/저장 재개·배포본과 본편39의뢰/고유지역 사건은 여전히 남아 있다. 전체타일맵은4묶음 기준50%, T3 진행 중이다. 임의 출시일을 추가하지 않았다.

근거: art_build_result.json, visual_runner_result.json, final_verification.json, published_art_manifest.json, generation_manifest.json, art_analysis.json, atlas_manifest.json, baseline/source/.
'''
report=report.replace('東쪽','동쪽')
(R/'구현_검수_보고.md').write_text(report,encoding='utf-8')
(R/'notion_detail_content.md').write_text(report.split('\n',1)[1].strip(),encoding='utf-8')
print(json.dumps(dict(status=result['status'],new_files=len(result['new_files']),changed_existing=len(existing),settings=len(settings),unexpected=unexpected,missing=missing,captures=len(qa['captures'])),ensure_ascii=False))
