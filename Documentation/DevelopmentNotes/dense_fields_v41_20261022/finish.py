from pathlib import Path
import json,hashlib,shutil,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
q=json.loads((R/'visual_runner_result.json').read_text('utf-8'));assert q['status']=='PASS' and q['assertions']==563 and not q['errors']
folder=Path(q['folder']);d=json.loads((folder/'density_contract.json').read_text('utf-8'));assert len(d['fields'])==17
assert all(q[k] for k in ('nativeBorderPromptVerified','noExactStateVerified','yesReturnVerified','settlementOnceVerified','remainingPlanVerified','diskStateVerified','collisionInvariantVerified'))
changed=json.loads((R/'changed_sources.json').read_text('utf-8'));before=json.loads((R/'baseline/production_before.json').read_text('utf-8'))
after={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
delta={p:[before.get(p),after.get(p)] for p in before.keys()|after.keys() if before.get(p)!=after.get(p)};assert set(delta)==set(changed)
assert all(sha(R/'baseline/source'/p)==before[p] for p in changed)
# Post-test comment correction only, to avoid describing the new initializer as layout1.
rel='Assets/_UDT3/Scripts/State/ExplorationMapState.cs';tested=(C/rel).read_text('utf-8');final=(P/rel).read_text('utf-8')
assert tested.replace('exact empty sentinel; only InitializeManual creates a version-one map.','exact empty sentinel; InitializeManual creates the current layout version.')==final
shutil.copy2(P/rel,C/rel)
assert all(sha(P/p)==sha(C/p) for p in changed+[p+'.meta' for p in changed])
for name in ('DenseFieldsV41Audit','LegacyMapV40'):
 for suffix in ('.cs','.cs.meta'):
  p=C/('Assets/_UDT3/Scripts/Editor/'+name+suffix);assert p.resolve().is_relative_to(C.resolve())
  assert p.exists();p.unlink()
shutil.copy2(R/'baseline/clone_settings.asset',C/'ProjectSettings/ProjectSettings.asset')
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()];assert all(sha(p)==sha(C/p.relative_to(P)) for p in settings)
shutil.copy2('D:/CodexData/temp/dense-fields-v41-attempt1.log',R/'unity_final.log')
for name in ('dense_EastForestEasy','dense_EastPasture','legacy_EastForestEasy','legacy_EastPasture'):
 shutil.copy2(folder/(name+'.png'),R/(name+'.png'))
shutil.copy2(folder/'density_contract.json',R/'density_contract.json')
v={'status':'PASS','unityExit':0,'assertions':563,'changedSources':changed,'delta':delta,'sourceBackups':'baseline/source','productionFilesBefore':len(before),'productionFilesAfter':len(after),'unexpectedChanges':[],
 'newAssets':0,'densityFields':17,'allMaps':27,'directedGates':76,'oldLayoutAllCellsAndPathsEqual':True,'oldLayoutSavedPositionRoundtrip':True,'newLayoutRoundtrip':True,'unsupportedLayoutRejected':True,
 'sameFieldVersionRenderSwitchVerified':True,'actualNativeReturnAndRemainingPlanVerified':True,'physicalInputTested':False,'naturalFullPlayTested':False,'userSaveAccess':False,'originalEditorOperated':False,
 'layoutVersionNewOutings':2,'legacyLayout':1,'outerSaveVersion':23,'manualSchemaVersion':4,'cameraSize':5.5,'tileScaleUnchanged':True,'cacheBefore':q['generatedBeforeReload'],'cacheAfter':q['generatedAfterReload'],
 'settingsRestored':len(settings),'temporaryQaFilesRemoved':4,'relatedCloneHashes':12,'notionUpdated':False,'handoffUpdated':False,'postTestChanges':'One comment correction only; exact semantic source match verified.'}
atomic(R/'final_verification.json',(json.dumps(v,ensure_ascii=False,indent=2)+'\n').encode('utf-8'))
text='''# v41 초장·숲길의 구조물 밀도와 좁은 길 / 2026-10-22

## 적용

사용자 요청에 따라 타일크기·카메라5.5·네방향 한칸이동·이동속도는 유지하고 초장/숲길17필드의 새 탐방 지형을 개편했다. 기존 시트의 나무·바위·덤불을 더 촘촘히 배치했다. 새그림을 생성하지 않았다. 흙길은 주로1칸/일부2칸,작은 공터에서 갈라지며 일부 구간은 풀밭으로 끊겨 이어진다. 시각상 흙길 단절은 통행 단절을 의미하지 않는다.

장식만 늘리지 않고 실제 통행판정과 렌더링을 함께 변경했다. 연결된 기본경로에 좁은 어깨길·작은 공터를 더하고 중심에서 도달하지 못하는 고립된 바닥은 제거했다. 기존 지역좌표/출입구76개/진입위치/마을귀환질문은 그대로다. 호수/바다/북쪽/마을/광야/성벽/성광장 지형은 기존과 같다. 폭포·다리·새건물이나 모든27필드의 손설계 고유지형을 추가한 것은 아니다.

초장17필드 합산이 아니라 초장·숲길17필드 합산 통행칸7688→2506,큰나무 배치점403→2973이다. 감소한 바닥만큼 실제 장애물이 늘어난다. 나무/바위 발밑의 Y정렬을 유지했다. 실제 화면 숲길은 dense_EastForestEasy.png,초장은 dense_EastPasture.png,동일줌 이전비교 legacy_*.png다. 모두 별도 선언한 지도중앙(20,12) 검토캡처이며 자연도달 증거는 아니다.

## 저장 호환

기존 지형에서 저장된 위치·조사한칸이 새 장애물로 바뀌면 저장 자체가 거부될 수 있어 layoutVersion1 지형을 보존했다. 새 탐방은 layoutVersion2를 기록한다. 현재탐방의 버전을 실제이동/상태검증/렌더링이 함께 사용한다. 기존탐방은 완료할 때까지 기존배치,다음 새탐방부터 새배치다. 저장삭제·새게임 불필요. 외부Save23·수동탐방schema4/보상·조우·시간단가·위협은 변경하지 않았다. 새배치의 통행칸/경로가 줄어드는 변화는 있지만 별도 균형 수치를 조절하지 않았다.

## 검수

Unity6000.6.0f1 격리복제 첫 실행 전체컴파일/그래픽Play exit0·563단언PASS·수집된게임실행오류0.

- 변경 전 C#지형을 별도 QA클래스로 컴파일해27맵×40×24의 모든칸 통행/길 판정이 layout1과 정확히 일치하는지 비교했다.
- 새지형27맵 전칸의 도달가능성,초장·숲길17곳 바닥축소/흙길보다넓은풀바닥/큰나무증가,27맵76방향출입구·왕복진입/4귀환질문을 확인했다.
- 새로운 배치에서는 막힌 과거 좌표를 layout1 저장으로 선언하고 전체Run JSON 직렬화·검증·복원을 통과했다. layout2 JSON복원/미지원layout3거부/같은필드의버전전환시렌더충돌재생성을 확인했다.
- 본편04_InGame1600×900 native합성Mouse로 출구입력→질문→아니오/전체Run불변→새입력→예→정산1회→결과→남은예정휴식·같은반달/격리디스크일치를 확인했다. 사전선언Current/가이드완료/탐방+휴식3/E2목표·원래시작문구/동초장(0,12)·이동0·시간0·획득0이며 실제기기나 자연보행검수는 아니다. XP0·비어있는획득 조건이다.
- 전필드 렌더러의 타일중심 충돌과 지형판정 일치,물/물가 레이어/마스크·재질,27테마,귀환표지4곳과폴백,12재진입 캐시558→558을 확인했다.

사용자저장·원본Editor조작0,실제키보드/터치·자연전구간플레이·전체의뢰·전체데모/빌드는 미검증이다. 플레이중위치/시간/RNG/보상/이동명령주입0. 테스트외 변경은 설명주석1줄뿐이며 테스트소스와의미동일함을확인했다.

## 보존·진행

기존6소스만수정하고전체원본을baseline/source에보존했다. 새아트/메타/에셋0,전체3186파일스냅샷허용밖변경0,관련12clone해시일치,설정29복원/임시QA4파일제거. final_verification.json과density_contract.json,visual_runner_result.json,unity_final.log가근거다.

T3 그림연결27/27(100%)은 유지되며 이번밀도수정은 구현·격리검수완료/사용자화면검토대기다. 승인작업묶음 T1/T2의2/4(50%)와전체게임완성률은다르다. 다음은 이번배치확인후T4실제조작·자연수집/전투/도주/기절/귀환/의뢰인계/수업해금·저장재개와전체데모/배포검수다.
'''
atomic(R/'구현_검수_보고.md',text.encode('utf-8'))
assert json.loads((R/'final_verification.json').read_text('utf-8'))==v
print('Final PASS: six sources only; legacy+new geometry,563 assertions,17dense fields; settings and QA cleanup verified.')
