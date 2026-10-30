from pathlib import Path
import hashlib,json,re
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
before=json.loads((R/'baseline/production_before_first_compile.json').read_text('utf-8'))
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for d in ('Assets','ProjectSettings','Packages') for p in (P/d).rglob('*') if p.is_file()}
published=json.loads((R/'published_art_manifest.json').read_text('utf-8'));allowed={x['path'] for x in published}
delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)}
assert not set(delta)-allowed,set(delta)-allowed
sources=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs'];originals={}
for rel in sources:
 b=R/'baseline/source'/rel;assert b.exists() and sha(b)!=sha(P/rel);originals[rel]={'backup':str(b),'before':sha(b),'after':sha(P/rel)}
 old=b.read_text('utf-8');new=(P/rel).read_text('utf-8')
 assert new.replace('                case PreviewMapId.Wall:\n','').replace('                case PreviewMapId.CastleSquare:\n','')==old
sync=sources+[s+'.meta' for s in sources]+list(allowed);assert all(sha(P/s)==sha(C/s) for s in sync)
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
for name in ('WallSquareV38Audit','WallSquareV38Build'):
 for suffix in ('.cs','.cs.meta'):assert not (C/('Assets/_UDT3/Scripts/Editor/'+name+suffix)).exists()
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved'] and build['preservedThemeCount']==20
assert qa['artFields']==22 and qa['fallbackFields']==5 and qa['generatedBeforeReload']==qa['generatedAfterReload']
assert not re.search(r'error CS\d',(R/'unity_final.log').read_text('utf-8',errors='replace'))
oldthemes=[p for p in before if p.startswith('Assets/_UDT3/Resources/Exploration/') and re.search(r'Theme\.asset(?:\.meta)?$',p)]
assert len(oldthemes)==40 and all(before[p]==after[p] for p in oldthemes)
v={'status':'PASS','unityExitCode':0,'existingSourceChanged':sources,'sourceBackups':originals,'newFiles':sorted(allowed),
 'productionBeforeCount':len(before),'productionAfterCount':len(after),'unexpectedProductionChanges':[],'relatedCloneHashMatches':len(sync),
 'oldThemesPreserved':20,'cloneSettingsRestored':len(settings),'temporaryQAFilesRemoved':4,'userSaveAccess':False,'originalEditorsOperated':False,
 'physicalDevicesTested':False,'naturalFullDemoTested':False,'artFields':22,'fallbackFields':5,'assertions':qa['assertions'],
 'cacheBefore':qa['generatedBeforeReload'],'cacheAfter':qa['generatedAfterReload'],'notionUpdated':False}
(R/'final_verification.json').write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
text=f'''# v38 — 성벽·성 광장 그림 테마 / 2026-10-22

## 적용

사용자가 v37 뒤 다음 진행을 승인해 예고한 성벽·성 광장을 연결했다. WallTheme / CastleSquareTheme 두 개를 새로 만들고 기존 20개 Theme.asset/meta는 해시 그대로 보존했다. 그림 연결은 22/27필드이며 마을·북쪽 4구간이 남았다.

성벽에는 이끼 낀 불규칙 포석, 담쟁이가 붙은 벽조각·낮은 관목·석재 잔해·작은 파편을 쓴다. 성 광장은 더 밝고 정돈된 석재 바닥과 작은 표석·화단·짐 상자·꽃을 쓴다. 기존 흙길과 이동 경로를 유지한 테마 작업이다. 지역 고유 사건·새 NPC·손설계 성곽 지형을 추가한 것은 아니다.

큰 벽조각/표석은 기존 배치 규칙에 따라 막힌 구역 안쪽에, 낮은 소품은 막힌 길가에 둔다. Sprite의 실제 불투명 외곽과 PPU300으로 크기를 맞췄다. 벽조각은 약 1.93×1.47칸, 길가 관목/잔해는 폭 약 .85칸 이하다. 소품 자체로 새로운 충돌을 만들지 않는다.

## 그림·편집

새 원본 4PNG는 built-in image_gen으로 제작했다. 두 지면은 새 생성, 두 소품 시트는 기존 Wilderness 소품을 스타일 참조한 비파괴 변형이다. 모두 1254×1254이며 지면은 완전 불투명, 소품은 실제 투명 알파다. 원본 픽셀을 코드로 바꾸지 않았다.

- 기획 원본: N:/개인/0게임개발/UDT3/Art/Exploration/Wall_v01/{{ground,props}}.png
- 기획 원본: N:/개인/0게임개발/UDT3/Art/Exploration/CastleSquare_v01/{{ground,props}}.png
- Unity 원본: D:/unity/project/UDT3/UDT3/Assets/_UDT3/Art/Exploration/의 동일 두 폴더.
- 프롬프트·도구·생성/저장 경로·해시: generation_manifest.json.
- SpriteRect·발밑 pivot·실제 알파 외곽·분리선 검사: atlas_manifest.json.
- 실제 GUID/fileID와 재질 연결: theme_build_result.json.

바닥 PPU는 실제 이미지 폭1254로 설정해 한 칸이다. 소품은 각4Sprite/PPU300/발밑pivot을 사용한다. 두 시트의 가로·세로 분리선 유의미 알파는 0픽셀이고, 네 SpriteRect는 각 시트 전체를 겹침 없이 덮는다. Scale(tree/shrub/rock/flowers)은 Wall .90/.48/.43/.28, CastleSquare .95/.45/.43/.30이다.

새 WallPathBlend.mat / SquarePathBlend.mat은 기존 경로 혼합 셰이더를 재사용한다. 흙길 색은 각각 Material._Color(.86/.86/.80, .98/.96/.90)로 편집한다. 막힌 바닥은 테마 blockedTint로 어둡게 구분한다. 물 표현은 두 신규 테마에서 사용하지 않는다. 인물12프레임은 기존 것을 공유한다.

## 검수

Unity6000.6.0f1 격리 복제에서 전체 컴파일→그림/테마 빌드→그래픽 Play 첫 실행 exit0, {qa['assertions']}단언 PASS/실행 오류0.

- 27맵·76방향 출입구의 가벼운 회귀, 검토본 마을 귀환 확인4곳, 22아트/5도형 범위.
- 모든 필드의 모든 칸 중심에서 충돌 판정과 기존 Map의 일치 검사.
- 새4PNG 실제 알파·PPU·8Sprite 이름/연결, 기존20테마와 메타데이터 보존.
- 자동테마 해제/불일치와 명시테마 우선, 기본 도형 폴백 계약.
- 기존 호수/바다 레이어·물가 이웃 마스크·소품 위치/충돌 보존. 이전 GPU80표본은 이번에 반복하지 않았다.
- 성벽/성 광장10재진입 시 생성 캐시 {qa['generatedBeforeReload']}→{qa['generatedAfterReload']} 증가0.
- 실제04_InGame1600×900에서 native InputSystem/EventSystem 합성 Mouse/Keyboard로 한 칸 이동→입력 해제/정지→M지도 정지/재개→기존 시간/여유 비용→격리 저장 일치 PASS.

본편 테스트는 사전 선언 Current/가이드 완료/확정 탐방+휴식3/E2목표와 원래 문구 유지/CastleSquare(20,12)·이동0/시간0/획득0 체크포인트다. 자연적으로 성 광장까지 도달하거나 새 의뢰가 열린 증거가 아니다. Play중 위치/시간/난수/보상/이동명령 주입0. 물리 기기·자연 전체 데모/모든 의뢰·배포 검수는 남는다. 기존 귀환 승인 후 정산/다음계획 전체 흐름을 이번에 새로 검사했다고 하지 않는다.

square_review.png는 실제 본편 카메라의 지도 출력이다. wall_review.png는 별도 선언 성벽5.5 시각 검토본, square_layout_review.png는 별도 성 광장12 조감도다. 별도 검토본을 실제 자연 도달이나 본편 배율로 부르지 않는다. 전체 캡처 {len(qa['captures'])}장과 역할은 visual_runner_result.json에 남겼다.

## 보존·다음

기존 Renderer 한 파일에서 자동 테마 대상 두 줄만 추가했다. 원본 백업과 비교 기록을 보존한다. 새 그림/폴더meta/재질/테마 {len(allowed)}파일만 추가했다. 첫 컴파일 전 {len(before)}파일 스냅샷 이후 허용 밖 변화0, 관련{len(sync)}파일 clone 해시 일치, ProjectSettings {len(settings)}파일 복원, 임시 검수4파일 제거를 확인했다.

사용자 저장·원본 Editor 조작0. 기존 Map/Runtime/씬/원고/아트·음악/성장·조우·보상 수치·Save23/수동탐방 형식4를 보존했다. 기존 clone의 예전 추가 검수도구까지 프로젝트 전체 동일하다는 뜻은 아니다.

컴파일 후 Play를 재시작해 기존 연결 필드에서 확인한다. 저장 삭제나 새 게임은 필요 없다. 진행 중 구 자동탐방은 마친 뒤 다음 새 수동탐방부터다.

T3 그림 연결22/27필드, 이번 두 테마는 사용자 검토 대기다. 타일맵4묶음 중 T1/T2 완료 기준50%이며 전체 게임/출시율이 아니다. 다음은 북쪽4지역, 그 뒤 마을 표시다. T4 실제 기기·자연 동선/저장 재개·전체 데모/배포 검수는 남는다. 출시일을 새로 정하지 않는다.
'''
(R/'구현_검수_보고.md').write_text(text,encoding='utf-8')
print(json.dumps({k:v[k] for k in ('status','productionBeforeCount','productionAfterCount','relatedCloneHashMatches','artFields','assertions')},ensure_ascii=False))

