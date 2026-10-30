from pathlib import Path
import hashlib,json,re,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,data):
 tmp=p.with_name(p.name+'.stage');assert not tmp.exists();tmp.write_bytes(data);os.replace(tmp,p);assert p.read_bytes()==data
before=json.loads((R/'baseline/production_before_first_compile.json').read_text('utf-8'))
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for d in ('Assets','ProjectSettings','Packages') for p in (P/d).rglob('*') if p.is_file()}
published=json.loads((R/'published_art_manifest.json').read_text('utf-8'));allowed={x['path'] for x in published}
copy_fix=json.loads((R/'copy_fix.json').read_text('utf-8'));data_path=copy_fix['path'];backup=Path(copy_fix['backup'])
assert before[data_path]==copy_fix['before']==sha(backup) and after[data_path]==copy_fix['after']
assert (P/data_path).read_bytes().replace(copy_fix['new'].encode('utf-8'),copy_fix['old'].encode('utf-8'))==backup.read_bytes()
delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)}
assert not set(delta)-(allowed|{data_path}),set(delta)-(allowed|{data_path})
sources=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewTheme.cs'];originals={}
for rel in sources:
 b=R/'baseline/source'/rel;assert b.exists() and sha(b)!=sha(P/rel);originals[rel]={'backup':str(b),'before':sha(b),'after':sha(P/rel)}
 old=b.read_text('utf-8');new=(P/rel).read_text('utf-8')
 if rel.endswith('/ExplorationPreviewTheme.cs'):
  addition='        [Header("마을 방향 출구 · 귀환 표지")]\n        public Sprite villageReturnSign;\n        [Min(.01f)] public float villageReturnSignScale=.9f;\n'
  assert new.replace(addition,'')==old
 else:
  restored=new.replace('                case PreviewMapId.Village:\n','').replace('                    if(next==PreviewMapId.Village)PlaceVillageReturnSign(exit,p,grid.transform);\n','')
  start=restored.index('        private void PlaceVillageReturnSign(');end=restored.index('        private void BuildTileBoundaries(',start)
  restored=restored[:start]+restored[end:];assert restored==old,'Renderer only whitelist/sign call/helper may change.'
sync=sources+[s+'.meta' for s in sources]+list(allowed)+[data_path,data_path+'.meta'];assert all(sha(P/s)==sha(C/s) for s in sync)
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
for name in ('VillageFinishV40Audit','VillageFinishV40Build'):
 for suffix in ('.cs','.cs.meta'):assert not (C/('Assets/_UDT3/Scripts/Editor/'+name+suffix)).exists()
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'));build=json.loads((R/'theme_build_result.json').read_text('utf-8'))
assert qa['status']==build['status']=='PASS' and not qa['errors'] and build['existingThemesPreserved'] and build['preservedThemeCount']==26
assert qa['artFields']==27 and qa['fallbackFields']==0 and qa['returnSigns']==4 and qa['generatedBeforeReload']==qa['generatedAfterReload']
assert all(qa[k] for k in ('nativeBorderPromptVerified','noExactStateVerified','yesReturnVerified','settlementOnceVerified','remainingPlanVerified','diskStateVerified','returnSignsVerified','actualHomeExitSignVerified'))
assert not re.search(r'error CS\d',(R/'unity_final.log').read_text('utf-8',errors='replace'))
oldthemes=[p for p in before if p.startswith('Assets/_UDT3/Resources/Exploration/') and re.search(r'Theme\.asset(?:\.meta)?$',p)]
assert len(oldthemes)==52 and all(before[p]==after[p] for p in oldthemes)
v={'status':'PASS','unityExitCode':0,'existingSourceChanged':sources,'sourceBackups':originals,'newFiles':sorted(allowed),
 'existingDataChanged':copy_fix,
 'productionBeforeCount':len(before),'productionAfterCount':len(after),'unexpectedProductionChanges':[],'relatedCloneHashMatches':len(sync),
 'oldThemesPreserved':26,'cloneSettingsRestored':len(settings),'temporaryQAFilesRemoved':4,'userSaveAccess':False,'originalEditorsOperated':False,
 'physicalDevicesTested':False,'naturalFullDemoTested':False,'artFields':27,'fallbackFields':0,'assertions':qa['assertions'],
 'returnSigns':qa['returnSigns'],'returnSignFallbackCases':qa['returnSignFallbackCases'],
 'cacheBefore':qa['generatedBeforeReload'],'cacheAfter':qa['generatedAfterReload'],'notionUpdated':False,
 'T3Implementation':'27/27 art connections complete; user review pending','approvedWorkPackages':'2/4 (50%); T3 awaiting user review, T4 remains',
 'firstAttempt':'QA-only TextureImporter.spriteMeshType API compile error CS1061; no builder/Play. Archived in attempt1_audit_compile. ReadTextureSettings compatibility fix; retry passed.'}
text=f'''# v40 — 마을 그림·귀환 표지 / 2026-10-22

## 적용 결과

사용자 승인에 따라 마지막 마을 필드를 그림으로 연결하고 마을 방향 출구를 집 그림 나무 표지로 구분했다. VillageTheme을 추가해 자동 그림 연결27/27필드다. 기존26Theme.asset/meta52파일은 해시 그대로 보존했다. T3 그림 연결은 구현 완료/사용자 검토 대기다. T1/T2 사용자 확인 완료2/4(50%)와 T3 그림27/27(100%)은 서로 다른 분모다. T4 실제기기·자연동선/저장재개·전체데모/배포는 남는다.

마을은 기존 초장 잔디와 성 광장 포석을 공유하고 작은 집·울타리·화단·꽃 소품을 새로 연결했다. 탐방 검토용 마을 필드의 표시다. 본편에서는 마을 방향 출구에서 기존 질문을 보여준 뒤 귀환 정산으로 이어지는 흐름을 유지한다. 마을 안 자유보행·새 NPC/새 활동을 추가한 것은 아니다.

마을 귀환 표지는 동쪽 초장→서쪽,서쪽 초장→동쪽,남쪽 초장→북쪽,저녁 별길→남쪽의 네 곳에만 나타난다. 기존 노란 출구 표시를 유지하며 집 표지는 통로 옆에 둔다. 표지 전체 bounds가40×24지도 안 .08칸 여백을 지키도록 위치/크기를 제한한다. Collider/Button/입력처리가 없는 수동 표시다. 이동·비용·난수·보상에는 영향을 주지 않는다.

VillageTheme의 그림이 꺼지거나,artworkMap이 맞지 않거나,표지 Sprite를 비우면 기존 노란 표시만 쓴다. 명시 테마의 기존 우선계약도 유지한다.

## 원본과 편집

새2PNG는 built-in image_gen으로 생성했다. 소품은 기존 CastleSquare 그림체와 사용자의 월드맵 여관 이미지를 각각 그림체/건축 분위기 참고로 사용했다. 집 모양 귀환표지는 새 생성이다. 원본 픽셀을 코드로 바꾸지 않았다.

기획원본 N:/개인/0게임개발/UDT3/Art/Exploration/Village_v01/props.png 및 return_sign.png.
Unity원본 D:/unity/project/UDT3/UDT3/Assets/_UDT3/Art/Exploration/Village_v01의 동일파일.
도구·전체프롬프트·참조역할·생성/저장경로·해시 generation_manifest.json,분할/알파·발밑pivot atlas_manifest.json을 보존했다. 기획/Unity 원본 SHA가 같다.

소품1254×1254/실제투명알파/PPU300/4Sprite/발밑pivot. 분리선 유의미 알파0·네Rect가 전체시트를 겹침 없이 덮는다. 집scale.85·생울타리.40·울타리.42·꽃.25. 집 실그림 약1.71×1.69칸,길가소품 폭 .85칸 이하다.

귀환표지1164×1351/실제투명알파/fullRect단일Sprite/PPU1164=전체width1칸/발밑pivot(.50128866,.12583272)/scale.9이다. 실제불투명그림은 약.52×.73칸이다.

Resources/Exploration/VillageTheme.asset에서 소품과 villageReturnSign/villageReturnSignScale을 편집한다. 새 VillagePathBlend.mat._Color(.98/.95/.84)로 포석길 색을 편집하며 기존 혼합 셰이더를 재사용한다. 기존 잔디·포석·인물12프레임 원본은 공유한다.

## Unity 검수

첫실행은 검수전용 TextureImporter.spriteMeshType 직접접근의 API 호환 오류CS1061로 컴파일 단계에서 중단됐다(빌더/Play진입0). 당시소스/로그는 attempt1_audit_compile에 보존했다. 게임코드 변경 없이 QA의 읽기 검사를 기존 ReadTextureSettings 패턴으로 수정했다.

재실행 Unity6000.6.0f1 격리복제 전체컴파일→그림빌드→그래픽Play exit0,{qa['assertions']}단언PASS/실행오류0.

두번째 실행은439단언PASS였으나 캡처에서 결과문이 다른 지역에서도 서쪽 초장으로 나오는 기존 정적 원고를 발견했다. attempt2_pass_before_copy_fix에 당시 소스/로그/결과와 격리저장만 보존했다. ActivityPlanCatalog.asset의 탐방 결과 한 문장만 “탐방을 마치고 마을로 돌아왔다.”로 바꾸고 전체 원본을 백업했다. 활동 ID·선택키·XP·정산 코드와 Inspector 편집 기능은 그대로다. 세번째 실행은 빌더 재실행 없이 실제 귀환 결과문 단언을 추가해440단언PASS했다.

- 27맵76방향출입구 가벼운 회귀,검토본 마을확인4곳,27아트/자동도형0.
- 모든필드 모든칸 중심의 기존Map 충돌과 화면판정 일치,기존 호수/바다 레이어·마스크·물가소품/충돌 보존.
- 새2PNG 실제alpha·PPU·소품4+표지1Sprite·테마/재질 참조와 기존26Theme/meta 보존.
- 마을표지4곳의 실제sprite/균등scale/bounds·비상호작용·노란표시 공존. 누락·비활성·명시테마 등{qa['returnSignFallbackCases']}조건의 노란표시 폴백과 복원.
- 마을/동초장/북쪽/호수12재진입 캐시 {qa['generatedBeforeReload']}→{qa['generatedAfterReload']} 증가0.
- 실제04_InGame1600×900에서 native 합성Mouse로 왼쪽출구입력→질문→아니오→전체Run JSON불변·정지→새입력→예→귀환결과1회정산→다음예정휴식→같은반달 남은계획/격리저장일치.
- 질문과 선택지 간격·메뉴/지도/패드 입력차단·기존누름/대기입력 제거를 확인했다.

본편 검수는 사전선언 Current/가이드완료/확정 탐방+휴식3/E2목표·원래초기문구유지/동초장(0,12)·이동0/시간0/획득0 체크포인트다. 자연스레 경계까지 걸어간 증거는 아니다. 첫귀환 영수증{qa['resultReceiptsBeforeNext']}개·0XP 조건,다음휴식후 영수증{qa['resultReceiptsAfterNext']}개로 같은반달을 확인했다. 비어있지않은재고/탐방XP의 전체정산이나 실제 저장쓰기실패는 새로 재검수하지 않았다.

Play중 위치/시간/난수/보상/이동명령 주입0. 사용자저장·원본Editor조작0. 물리기기·자연전체데모/전체의뢰·배포 검수는 남는다.

home_exit_review.png는 실제본편카메라의 마을방향표지/출구 출력이다. return_prompt_review.png/return_result_review.png/remaining_plan_review.png는 실제본편 팝업/결과/다음활동 캡처다. village_review.png는 별도선언 마을5.5 시각검토본이며 실제 마을내 자유보행 증거는 아니다. 전체{len(qa['captures'])}장과 역할은 visual_runner_result.json.

## 보존과 다음

Renderer와Theme 두소스 및 ActivityPlanCatalog.asset의 결과문 한 문장을 변경했다. 기존전체파일 원본백업·정확diff검사를 보존했다. Renderer는Village리소스대상/표지호출·배치helper,Theme은선택적표지Sprite/scale필드만추가했다. Map/Runtime/실제귀환정산/UI/씬/대화원고/기존아트·음악/게임수치/Save23/수동탐방형식4는 변경하지 않았다. 사용자 편집을 보존하기 위해 새 결과문 분기를 코드에 추가하지 않았다.

새그림/폴더meta/재질/테마{len(allowed)}파일,첫컴파일전 {len(before)}→{len(after)}스냅샷 허용밖변화0,관련{len(sync)}clone해시일치,설정{len(settings)}복원/임시검수4제거를 확인했다.

컴파일후 Play재시작,탐방의 마을방향출구에서 확인한다. 저장삭제/새게임 불필요,구자동탐방은 완료뒤 다음새수동탐방부터다.

다음은 이번마을표시 사용자확인후 T4: 실제기기 조작,자연탐방·수집/전투·도주/기절·귀환·의뢰인계/수업해금,저장재개와전체데모끝/배포 검수다. 확정 출시일을 새로 정하지 않는다.
'''
atomic(R/'구현_검수_보고.md',text.encode('utf-8'))
atomic(R/'final_verification.json',(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
assert (R/'구현_검수_보고.md').read_text('utf-8')==text and json.loads((R/'final_verification.json').read_text('utf-8'))==v
print(json.dumps({k:v[k] for k in ('status','productionBeforeCount','productionAfterCount','relatedCloneHashMatches','artFields','returnSigns','assertions')},ensure_ascii=False))

