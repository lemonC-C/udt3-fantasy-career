from pathlib import Path
import hashlib,json,re
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
before=json.loads((R/'baseline/production_before_first_compile.json').read_text('utf-8'))
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for d in ('Assets','ProjectSettings','Packages') for p in (P/d).rglob('*') if p.is_file()}
published=json.loads((R/'published_art_manifest.json').read_text('utf-8'));allowed={x['path'] for x in published}
changed={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)}
assert not set(changed)-allowed,set(changed)-allowed
sources=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewTheme.cs']
originals={}
for rel in sources:
 b=R/'baseline/source'/rel;assert b.exists() and sha(b)!=sha(P/rel)
 originals[rel]={'backup':str(b),'before':sha(b),'after':sha(P/rel)}
sync=sources+[s+'.meta' for s in sources]+list(allowed)
assert all(sha(P/s)==sha(C/s) for s in sync)
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()]
assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
for name in ('ForestLakeV36Audit','ForestLakeV36Build'):
 for suffix in ('.cs','.cs.meta'):assert not (C/('Assets/_UDT3/Scripts/Editor/'+name+suffix)).exists()
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved']
assert qa['artFields']==18 and qa['fallbackFields']==9 and qa['generatedBeforeReload']==qa['generatedAfterReload']
assert not re.search(r'error CS\d',(R/'unity_final.log').read_text('utf-8',errors='replace'))
v={'status':'PASS','unityExitCode':0,'existingSourceChanged':sources,'sourceBackups':originals,'newFiles':sorted(allowed),
 'productionBeforeCount':len(before),'productionAfterCount':len(after),'unexpectedProductionChanges':[],
 'sourceAndMetaAndArtSyncedCount':len(sync),'oldSevenThemesPreserved':True,'cloneSettingsRestored':len(settings),
 'temporaryQAFilesRemoved':4,'userSaveAccess':False,'originalEditorOperated':False,'physicalDevicesTested':False,
 'naturalFullDemoTested':False,'artFields':qa['artFields'],'fallbackFields':qa['fallbackFields'],'assertions':qa['assertions'],
 'shaderSamples':qa['shoreShaderSamples'],'cacheBefore':qa['generatedBeforeReload'],'cacheAfter':qa['generatedAfterReload'],'notionUpdated':False}
(R/'final_verification.json').write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
report=f'''# v36 — 남은 초장·숲길·호수 테마 / 2026-10-22

## 적용 범위

사용자가 v35 뒤 다음 진행을 승인해 T3 지역 테마를 확장했다. 기존7테마는 그대로 보존하고 남동쪽 쉬운 초장1곳·남은 숲길9곳·호수1곳에 새 Theme.asset을 추가했다. 총 초장5/숲길12/호수1=18필드에 그림이 연결됐다. 공유 소품/타일과 색 보정 테마이며 18개의 독립 고유 아트 시트를 새로 제작한 것은 아니다.

남은9필드는 마을·광야·갈라진 바다·성벽·성 광장·북쪽4구간이다. 기존 도형을 유지한다. 숲길 SouthForest의 미정 난이도 공란을 임의로 중간/어려움으로 확정하지 않았다. 기존 지도27필드/38양방향 연결·동서남북 한 칸 이동·카메라5.5·타일경계·마을 귀환확인은 보존했다.

## 호수 표시

기존 걷기 가능한348칸은 그대로 두고, 바닥 전체960칸에 물을 깐 다음 육지348칸을 별도 레이어로 표시한다. 물로만 보이는612칸은 기존 막힌 칸과 같다. 물가 근처의 막힌 칸에만 바위·갈대·유목·수련을 배치했다. 깊은 물에 나무/땅 장식을 뿌리지 않는다. 현재 모양은 기존 이동 지형을 물로 구분한 검토본이며, 새 손설계 호수 동선/낚시/수영/호수 퀘스트 추가가 아니다.

선택적 ExplorationPreviewTheme.shorelineBlendMaterial이 켜진 호수만 물/육지 표시를 사용한다. 물0→육지1→흙길2→타일선3→장식/인물 순서다. 기존 Path Blend 셰이더를 그대로 재사용하고 육지의 동서남북 이웃16마스크로 가장자리 투명도를 부드럽게 섞는다. 연결 마스크는 색 변환 영향을 받지 않는 vertex alpha에 저장하고 실제 보이는 투명도와 분리했다. 셰이더 vertexRGB가 색을 쓰지 않으므로 호수 육지 색은 LakeShorelineBlend.mat의 _Color(.82,.95,.88)로 조절한다. Inspector의 Theme.groundTint와 초기값은 같지만, 실제 물가 색 편집은 이 재질 값을 사용한다.

필드별 테마 로딩은18필드 명시 목록이며 없거나 비활성인 자산은 도형으로 돌아간다. 기존 명시 테마 우선/비아트 명시 테마 전체 필드 적용 계약은 유지했다. 물가 타일16종은 테마별로 한 번 만들어 재사용한다. 셰이더 파일을 수정하거나 매 프레임 재질 복제는 하지 않았다.

## 새 그림과 파일

built-in image_gen으로 물결1PNG를 새로 생성하고 기존 숲 소품 시트를 참조해 호숫가 소품4종이 든 투명 시트1PNG를 비파괴 변형으로 만들었다. 원본 Art/Exploration/Lake_v01/water.png, props.png. Unity 실제경로 Assets/_UDT3/Art/Exploration/Lake_v01/이며 양쪽 원본 픽셀이 일치한다. 각각1254×1254, 물은 완전 불투명, 소품은 실제 알파 배경이다. 이미지 픽셀을 코드로 수정하지 않았고 native SpriteRect/발밑pivot으로4종을 분할했다. 물은PPU1254로1칸, 소품은PPU300이다. 기존 풀/흙/인물12프레임은 공유한다.

전체 프롬프트/도구/원본경로는 generation_manifest.json, SpriteRect·알파·원본해시/물경계측정은 lake_atlas_manifest.json, 새29파일해시는 published_art_manifest.json에 기록했다. 물 원본은 가장자리 평균RGB차 X5.77/Y5.92(인접픽셀평균2.79)로 기계적으로 완벽한 무봉제 이미지는 아니다. 실제 반복 화면에서 확인했으며 픽셀 재가공 없이 사용했다.

새 테마11개와 LakeShorelineBlend.mat은 기존 파일을 덮지 않고 생성했다. 기존7Theme.asset/meta 해시는 빌드 전후 일치한다. 나머지 초장·숲은 기존 소품을 공유하고 색감/장식크기를 지역별로 조정했다. 의뢰/재료·성장/조우/위협/보상·Save23/수동탐방형식4를 바꾸지 않았다.

## 검수

Unity6000.6.0f1 격리 복제에서 전체컴파일→새Sprite/테마빌드→그래픽Play 첫실행 exit0. {qa['assertions']}단언 PASS, 실행오류0.

- 27필드/76방향출입구의 가벼운 연결 회귀와 마을방향4곳의 검토본 확인창. v35 실제 귀환 전체 흐름을 이번에 다시 실행했다고 하지 않는다.
- 18아트/9도형 범위·Sprite 실제GUID/fileID·물1칸크기·소품 알파·호수 물/육지/흙길의 타일 수·모든 칸의 표시/충돌 일치·물가 장식 위치를 확인했다.
- 실제GPU로16마스크의 중앙16점+연결 가장자리64점={qa['shoreShaderSamples']}표본을 검사했다. 중앙이 반투명이 되거나 연결면에 틈이 생기는 오류를 막는다.
- 테마별 생성 캐시 {qa['generatedBeforeReload']}→{qa['generatedAfterReload']},10재진입 증가0.
- 실제04_InGame1600×900의 호수 표시와 합성Mouse/Keyboard를 native InputSystem/EventSystem으로 전달한 왼쪽한칸→놓기/정지→M지도정지/재개→격리디스크저장 일치 PASS. 한칸당 기존 시간/여유 비용도 같다.

본편 검수는 사전선언 Current/가이드완료/확정탐방+휴식3/E2목표유지/실제필드Lake좌표(20,12)·이동0/시간0/획득0 fixture다. 자연스럽게 호수에 도착하거나 호수 의뢰가 새로 해금된 증거가 아니다. 그 때문에 HUD의 목표/초기 활동 문구는 원래 E2 탐방 상태다. Play중 위치/시간/난수/보상/이동명령 주입 없이 native 입력만 사용했다. 물리키보드/휴대폰·자연 전체데모·전체의뢰/재고·실제 배포본은 미검수다.

lake_review.png는 실제 본편 호수 카메라의 지도 출력, lake_host_review.png는 그 HUD 전체다. forest_review.png는 별도 선언한 중간 숲 렌더, lake_layout_review.png는 별도 ortho12 전체조감도다. 두 별도시각fixture를 본편 자연 도착/실제 카메라 배율로 설명하지 않는다. 최종 PNG{len(qa['captures'])}장을 구분해 보관했다.

## 보존·진행

기존 소스2개(Renderer/Theme) 원본 백업과 새그림/재질/테마/meta29개. 첫컴파일전{len(before)}파일스냅샷이후허용밖변화0,관련{len(sync)}파일clone동기화일치. clone설정{len(settings)}파일복원·임시검수4파일제거. 생산에 있던 다른사용자수정파일은최신그대로복제해검수했으며되돌리지않았다. 사용자저장/원본Editor조작0. Map/Runtime/게임플로우씬/원고/기존아트/음악미수정. 재사용clone의추가과거QA도구때문에clone전체가생산과같다고주장하지않는다.

Unity컴파일후Play를다시시작하면새테마를읽는다. 실제탐방에서연결된필드로이동해확인하며,저장삭제/새게임은불필요하다. 기존구자동탐방은마친뒤다음새수동탐방부터다.

T3 진행중,그림연결18/27필드(공유테마포함). 타일맵4묶음중T1/T2완료기준50%유지이며전체게임/출시율이아니다. 다음은이번호수/숲색감과밀도확인후광야·갈라진바다·성벽/성광장·북쪽및마을표시로확대한다. T4 실제기기·자연동선/저장재개·전체데모/배포검수는남는다.
'''
(R/'구현_검수_보고.md').write_text(report,encoding='utf-8')
print(json.dumps({k:v[k] for k in ('status','productionBeforeCount','productionAfterCount','sourceAndMetaAndArtSyncedCount','artFields','assertions')},ensure_ascii=False))
