from pathlib import Path
import hashlib,json,re
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
before=json.loads((R/'baseline/production_before_first_compile.json').read_text('utf-8'))
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for d in ('Assets','ProjectSettings','Packages') for p in (P/d).rglob('*') if p.is_file()}
published=json.loads((R/'published_art_manifest.json').read_text('utf-8'));allowed={x['path'] for x in published}
delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)}
assert not set(delta)-allowed,set(delta)-allowed
sources=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewTheme.cs'];originals={}
for rel in sources:
 b=R/'baseline/source'/rel;assert b.exists() and sha(b)!=sha(P/rel);originals[rel]={'backup':str(b),'before':sha(b),'after':sha(P/rel)}
sync=sources+[s+'.meta' for s in sources]+list(allowed);assert all(sha(P/s)==sha(C/s) for s in sync)
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
for name in ('WildernessSeaV37Audit','WildernessSeaV37Build'):
 for suffix in ('.cs','.cs.meta'):assert not (C/('Assets/_UDT3/Scripts/Editor/'+name+suffix)).exists()
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved'] and build['preservedThemeCount']==18
assert qa['artFields']==20 and qa['fallbackFields']==7 and qa['generatedBeforeReload']==qa['generatedAfterReload']
assert not re.search(r'error CS\d',(R/'unity_final.log').read_text('utf-8',errors='replace'))
v={'status':'PASS','unityExitCode':0,'existingSourceChanged':sources,'sourceBackups':originals,'newFiles':sorted(allowed),
 'productionBeforeCount':len(before),'productionAfterCount':len(after),'unexpectedProductionChanges':[],'relatedCloneHashMatches':len(sync),
 'oldThemesPreserved':18,'cloneSettingsRestored':len(settings),'temporaryQAFilesRemoved':4,'userSaveAccess':False,'originalEditorsOperated':False,
 'physicalDevicesTested':False,'naturalFullDemoTested':False,'artFields':20,'fallbackFields':7,'assertions':qa['assertions'],
 'shoreShaderSamples':qa['shoreShaderSamples'],'cacheBefore':qa['generatedBeforeReload'],'cacheAfter':qa['generatedAfterReload'],'notionUpdated':False}
(R/'final_verification.json').write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
text=f'''# v37 — 광야·갈라진 바다 그림 테마 / 2026-10-22

## 적용

사용자가 v36 뒤 다음 진행을 승인해 예고한 광야·갈라진 바다를 연결했다. WildernessTheme/DividedSeaTheme 2개를 새로 만들고 기존18Theme.asset/meta는 해시 그대로 보존했다. 그림 연결20/27필드다. 남은7필드는 마을·성벽·성 광장·북쪽4구간이다.

광야는 새 마른 흙 지면과 층진 사암바위·마른 관목·고목·작은 자갈/마른풀4소품을 쓴다. 기존 흙길을 별도 WildernessPathBlend.mat으로 색 보정한다. 막힌 바닥은 더 진한 흙색으로 구분한다. 이번 작업은 기존 지형에 그림을 입힌 것이며 새로운 손설계 이동 경로나 지역 사건을 추가하지 않았다.

갈라진 바다는 호수보다 푸른 물과 마른 지면/통로, 해안 바위·해안풀·유목·조개/작은 포말4소품을 쓴다. 기존 호수 물/육지 표시를 Lake 또는 DividedSea에만 적용하도록 일반화했다. shorelineBlendMaterial이 지정된 두 필드만 물0/육지1/길2/타일선3/장식·인물 순서를 쓴다. 소품은 물가의 기존 막힌 칸에만 배치한다. 호수의 기존 레이어/마스크/장식 동작을 보존했다. 물결은 정지 타일이다.

## 그림·편집

이미지4장은 built-in image_gen으로 제작했다. 광야 지면과 바닷물은 새 생성, 두 소품 시트는 기존 호수 소품을 참조한 비파괴 변형이다. 각각1254×1254, 지면/물은 완전 불투명·소품은 실제 투명 배경이다. 원본 Art/Exploration/Wilderness_v01/{{ground,props}}.png 및 Art/Exploration/DividedSea_v01/{{water,props}}.png. Unity는 Assets/_UDT3/Art/Exploration/의 동일 폴더를 사용한다. 양쪽 원본 픽셀/해시가 같으며 이미지 픽셀을 코드로 바꾸지 않았다.

물/지면은 실제width를PPU로설정해1칸,두소품시트는PPU300·각4Sprite/발밑pivot으로가져왔다. 광야 상단 분할x698/하단720,바다720에서 실제분리열알파검사0픽셀로이웃그림이분할에섞이지않음을확인했다. SpriteRect전체밖유의미알파도0. 전체프롬프트/도구/경로 generation_manifest.json,분할/알파/해시 atlas_manifest.json,실제연결GUID/fileID theme_build_result.json을참조한다.

새재질3개는 WildernessPathBlend.mat / SeaShorelineBlend.mat / SeaPathBlend.mat이다. 기존셰이더를재사용하므로경로/물가색은각Material._Color로편집한다(광야길 .90/.82/.68,바다물가 흰색,바다길 .99/.94/.84). Theme.pathTint만으로혼합경로색을바꾸는구조는아니다. 바다의육지는새광야지면을공유하고인물12프레임도기존것을공유한다.

## 검수

Unity6000.6.0f1격리복제에서전체컴파일→그림/테마빌드→그래픽Play 첫실행exit0,{qa['assertions']}단언PASS/실행오류0.

- 27맵76방향출입구가벼운회귀와검토본마을확인4곳,20아트/7도형적용범위.
- 새4PNG실제크기/알파/PPU/8Sprite참조,기존18Theme/meta보존. 기존명시테마/자동테마fallback계약을유지했다.
- 모든필드모든칸의충돌불변을집계검사하고호수/바다각각물·육지/길레이어·이웃마스크·물가소품위치를확인했다. 기존Map/Runtime/위협/보상/Save23/탐방형식4는미변경이다.
- 새Sea재질에서실제GPU16마스크중앙16+가장자리64={qa['shoreShaderSamples']}표본PASS.셰이더본체는변경하지않았다.
- 호수/바다를번갈아10재진입하며생성캐시 {qa['generatedBeforeReload']}→{qa['generatedAfterReload']} 증가0.
- 실제04_InGame1600×900에서native InputSystem/EventSystem합성Mouse/Keyboard로왼쪽1칸→놓기/정지→M지도정지/재개→기존시간/여유비용→격리디스크일치PASS.

본편은사전선언Current/가이드완료/확정탐방+휴식3/E2목표·원래E2초기문구유지/DividedSea(20,12)·이동0/시간0/획득0fixture다. 자연스러운바다도달·새의뢰해금·원고변경증거가아니다. Play중위치/시간/난수/보상/이동명령주입0. 물리기기·자연전체데모/전체의뢰·실제배포는미검수이며v35실제귀환전체흐름을새로검사했다고하지않는다.

sea_review.png는실제본편카메라의지도출력이다. wilderness_review.png는별도선언광야5.5시각fixture,sea_layout_review.png는별도바다12조감도다.후자들을본편자연이동/실제배율로설명하지않는다. 전체캡처{len(qa['captures'])}장과근거는 visual_runner_result.json에구분했다.

## 보존·다음

기존Renderer/Theme2소스원본백업,새그림/폴더meta/재질/테마20파일추가.첫컴파일전{len(before)}파일스냅샷이후허용밖변화0,관련{len(sync)}파일clone해시일치,설정{len(settings)}파일복원/임시감사4파일제거.사용자저장/원본Editor조작0.기존씬/Map/Runtime/원고/아트/음악/게임수치를보존했다.재사용clone의과거추가QA도구는범위밖이므로프로젝트전체동일주장은하지않는다.

컴파일후Play재시작으로새테마를읽는다.기존연결지도에서광야/갈라진바다로이동해확인한다.저장삭제/새게임불필요,진행중구자동탐방은마친뒤다음새수동탐방부터다.

T3그림연결20/27필드·이번2테마검토대기다.타일맵4묶음T1/T2완료기준50%(전체게임/출시율아님).다음은성벽·성광장,그뒤북쪽4/마을표시다.T4실제기기·자연동선/저장재개·전체데모/배포검수는남는다.
'''
(R/'구현_검수_보고.md').write_text(text,encoding='utf-8')
print(json.dumps({k:v[k] for k in ('status','productionBeforeCount','productionAfterCount','relatedCloneHashMatches','artFields','assertions')},ensure_ascii=False))
