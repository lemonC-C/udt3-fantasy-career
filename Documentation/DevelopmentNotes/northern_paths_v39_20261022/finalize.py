from pathlib import Path
import hashlib,json,re,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,data):
 tmp=p.with_name(p.name+'.stage');assert not tmp.exists();tmp.write_bytes(data);os.replace(tmp,p);assert p.read_bytes()==data
before=json.loads((R/'baseline/production_before_first_compile.json').read_text('utf-8'))
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for d in ('Assets','ProjectSettings','Packages') for p in (P/d).rglob('*') if p.is_file()}
published=json.loads((R/'published_art_manifest.json').read_text('utf-8'));allowed={x['path'] for x in published}
delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)}
assert not set(delta)-allowed,set(delta)-allowed
sources=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs'];originals={}
for rel in sources:
 b=R/'baseline/source'/rel;assert b.exists() and sha(b)!=sha(P/rel);originals[rel]={'backup':str(b),'before':sha(b),'after':sha(P/rel)}
 old=b.read_text('utf-8');new=(P/rel).read_text('utf-8')
 for name in ('EveningStarPath','Golgotha','DeathPath','LightSkyPath'):new=new.replace('                case PreviewMapId.'+name+':\n','')
 assert new==old,'Renderer must change exactly four whitelist lines.'
sync=sources+[s+'.meta' for s in sources]+list(allowed);assert all(sha(P/s)==sha(C/s) for s in sync)
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
for name in ('NorthernPathsV39Audit','NorthernPathsV39Build'):
 for suffix in ('.cs','.cs.meta'):assert not (C/('Assets/_UDT3/Scripts/Editor/'+name+suffix)).exists()
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved'] and build['preservedThemeCount']==22
assert qa['artFields']==26 and qa['fallbackFields']==1 and qa['generatedBeforeReload']==qa['generatedAfterReload']
assert not re.search(r'error CS\d',(R/'unity_final.log').read_text('utf-8',errors='replace'))
oldthemes=[p for p in before if p.startswith('Assets/_UDT3/Resources/Exploration/') and re.search(r'Theme\.asset(?:\.meta)?$',p)]
assert len(oldthemes)==44 and all(before[p]==after[p] for p in oldthemes)
v={'status':'PASS','unityExitCode':0,'existingSourceChanged':sources,'sourceBackups':originals,'newFiles':sorted(allowed),
 'productionBeforeCount':len(before),'productionAfterCount':len(after),'unexpectedProductionChanges':[],'relatedCloneHashMatches':len(sync),
 'oldThemesPreserved':22,'cloneSettingsRestored':len(settings),'temporaryQAFilesRemoved':4,'userSaveAccess':False,'originalEditorsOperated':False,
 'physicalDevicesTested':False,'naturalFullDemoTested':False,'artFields':26,'fallbackFields':1,'assertions':qa['assertions'],
 'cacheBefore':qa['generatedBeforeReload'],'cacheAfter':qa['generatedAfterReload'],'notionUpdated':False,
 'firstAttempt':'Owned clone preparation was still running when Editor started. Exact identity guard rejected before creating themes/materials or entering Play. Failure archived in attempt1_identity_guard; retry waited until identity was verified.'}
text=f'''# v39 — 북쪽 네 지역 그림 연결 / 2026-10-22

## 적용

사용자가 v38 확인 뒤 다음 단계를 승인해 저녁 별길·골고다·죽음길·빛의 하늘길에 그림을 연결했다. 자동 테마는26/27필드이며 마을 검토용 표시1곳이 남았다. 기존22개 Theme.asset/meta44파일은 해시 그대로 보존했다.

기존 11테마 Bible의 북쪽 분위기를 재확인했다.
https://app.notion.com/p/3bd5072731a7812ca7a9ebb559377f58
저녁별길의 별·구름, 골고다의 거친 돌길과 절제된 분위기, 죽음길의 짙은 보라 어둠, 빛의 하늘길의 흰색·금빛·연한 푸름을 참고했다. 이 문서는 원작 러너의 지형·계층·장애물 규칙도 포함하므로 이번에는 시각 분위기만 사용했다. 원작 러너 규칙과 옛 수치·새 이야기를 도입하지 않았다. design_basis.json에 출처·추출 구간·범위를 보존했다.

- 저녁 별길: 짙은 네이비 별하늘 위의 보라빛 구름 길, 구름·별 소품.
- 골고다: 채도를 낮춘 회색/보라 돌길과 바위·마른 관목·고목·작은 돌.
- 죽음길: 같은 암석 시트를 더 어둡고 보라색으로 보정해 경로와 막힌 바닥의 명도를 구분.
- 빛의 하늘길: 연한 파란 하늘 위의 흰 구름 길과 은은한 금빛.

네 지역 모두 기존40×24 지형·충돌·출입구를 그대로 사용한다. 구름과 암석은 공유 이미지와 지역별 색 보정이며 네 개의 독립된 사건/손설계 지형을 완성한 것은 아니다. 골고다의 종교적 상징/러너 장식 전체, 죽음길 늪 규칙, 하늘길 최종전은 이번 범위가 아니다. 지도에 남은 ‘최종전?’ 메모나 빈 난이도 표기도 변경하지 않았다. 별 소품은 그림이며 신규 보상/수집물이 아니다.

## 원본과 편집

새6PNG는 built-in image_gen으로 제작했다. 구름·밤하늘·낮하늘·돌 바닥4장은 새 생성, 두 소품 시트는 기존 Wall 소품의 그림체를 참조한 새 변형이다. 모두1254×1254. 지면/하늘은 완전 불투명, 소품은 실제 투명 알파다. 원본 픽셀은 코드로 수정하지 않았다.

기획 원본: N:/개인/0게임개발/UDT3/Art/Exploration/NorthernPaths_v01
Unity 원본: D:/unity/project/UDT3/UDT3/Assets/_UDT3/Art/Exploration/NorthernPaths_v01

파일은 cloud.png / night_sky.png / day_sky.png / stone.png / cloud_props.png / stone_props.png다. generation_manifest.json에 모든 프롬프트·도구·생성/저장 경로와 해시, atlas_manifest.json에 SpriteRect·투명도·실제 외곽/발밑pivot을 남겼다. 두 소품 시트의 가로/세로 분할선 알파0을 확인했고 네Rect가 각각 전체시트를 겹침 없이 덮는다.

지면/하늘4종 PPU1254=한칸. 소품 각4Sprite/PPU300/발밑pivot. 구름계열 scale .85/.40/.40/.24, 돌계열 .85/.42/.42/.28. 가장큰 구름은 약1.41×1.49칸, 바위는1.63×1.54칸이며 길가소품은 폭 .75칸 이하다.

Resources/Exploration의 EveningStarPathTheme/GolgothaTheme/DeathPathTheme/LightSkyPathTheme에서 groundTint·blockedTint·소품 scale을 편집한다. 새 NorthernPaths_v01/*PathBlend.mat 네 개의 _Color로 경로 색을 조절한다. 혼합 셰이더는 기존 것을 재사용하고 새 테마는 물 표현을 사용하지 않는다. 인물12프레임도 기존 것을 공유한다.

## Unity 검수

첫 실행은 검수 프로젝트 준비가 끝나기 전에 Editor가 시작되어 전용 식별 보호검사에서 중단됐다. 새테마/재질 생성0·Play 진입0이며 실패로그·당시소스·설정은 attempt1_identity_guard에 보존했다. 준비 완료를 확인한 재실행은 전체 컴파일→그림 빌드→그래픽Play exit0, {qa['assertions']}단언PASS/실행오류0이다.

- 27맵76방향출입구 가벼운 회귀, 검토본 마을 확인4곳,26아트/1도형 범위.
- 모든 필드의 모든 칸 중심에서 기존 Map 충돌과 화면 판정 일치.
- 새6PNG 실제 알파·PPU·8Sprite·네 테마의 구름/하늘 또는 암석 참조·기존22테마/meta 보존.
- 자동테마 해제/불일치·명시테마 우선·기본 도형 폴백 계약.
- 기존 호수/바다 레이어·이웃마스크·물가소품/충돌 보존. 이전 GPU80검사는 반복하지 않았다.
- 북쪽4지역12재진입 생성 캐시 {qa['generatedBeforeReload']}→{qa['generatedAfterReload']} 증가0.
- 실제04_InGame1600×900에서 native InputSystem/EventSystem 합성 Mouse/Keyboard 한칸→입력해제/정지→M지도정지/재개→기존 시간/여유 비용→격리디스크 일치PASS.

실제 본편은 사전선언 Current/가이드완료/탐방+휴식3/E2목표·원래초기문구유지/EveningStarPath(20,12) 이동0·시간0·획득0 체크포인트다. 자연 북쪽 도달/의뢰해금의 증거가 아니다. Play중 위치/시간/난수/보상/이동명령 주입0. 물리기기·자연전체데모/전체의뢰·배포 검수는 남는다.

evening_review.png는 실제 본편카메라 지도출력. golgotha_review.png/death_review.png/light_review.png는 각각 별도선언5.5 시각검토본으로 자연 도달 증거는 아니다. 총 캡처{len(qa['captures'])}장과 역할을 visual_runner_result.json에 남겼다.

## 보존과 다음

기존 Renderer 한 파일에서 자동테마 대상4줄만 추가했다. 원본백업/정확비교를 보존했다. 새 PNG/폴더meta/재질/테마{len(allowed)}파일을 추가했다. 첫컴파일전 {len(before)}→{len(after)}스냅샷의 허용밖 변화0/관련{len(sync)}clone해시일치/설정{len(settings)}복원/임시검수4파일 제거를 확인했다. 사용자저장·원본Editor조작0. 기존 Map/Runtime/씬/원고/기존아트·음악/성장·조우·위협·보상·Save23/수동탐방형식4는 변경하지 않았다.

컴파일 후 Play 재시작으로 기존 연결필드에서 확인한다. 저장삭제/새게임 불필요, 구자동탐방은 완료뒤 다음 새수동탐방부터다.

T3 그림26/27필드이며 이번 북쪽4테마는 사용자 검토 대기다. 타일맵4묶음 중T1/T2완료기준50%를 유지한다. 전체 게임/출시율이 아니다. 다음은 마을 진입 표시, 이후 T4 실제기기·자연동선/저장재개·전체데모/배포 검수다. 출시일을 새로 정하지 않는다.
'''
atomic(R/'구현_검수_보고.md',text.encode('utf-8'))
atomic(R/'final_verification.json',(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
assert (R/'구현_검수_보고.md').read_text('utf-8')==text and json.loads((R/'final_verification.json').read_text('utf-8'))==v
print(json.dumps({k:v[k] for k in ('status','productionBeforeCount','productionAfterCount','relatedCloneHashMatches','artFields','assertions')},ensure_ascii=False))

