from pathlib import Path
import hashlib,json,re

R=Path(__file__).resolve().parent
P=Path('D:/unity/project/UDT3/UDT3')
C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
first=json.loads((R/'baseline/production_before_first_compile.json').read_text('utf-8'))
now={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
diff={k:[first.get(k),now.get(k)] for k in first.keys()|now.keys() if first.get(k)!=now.get(k)}
allowed={'Assets/_UDT3/Scenes/ExplorationTilemapReview.unity'}
names=['ExplorationCardinalKeyboard','ExplorationDirectionalPad','ExplorationDirectionKey']
allowed.update('Assets/_UDT3/Scripts/ExplorationPreview/'+n+'.cs.meta' for n in names)
assert not (set(diff)-allowed),set(diff)-allowed
existing=['Assets/_UDT3/Scripts/UI/ManualExplorationMapView.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs','Assets/_UDT3/Scenes/ExplorationTilemapReview.unity']
new=['Assets/_UDT3/Scripts/ExplorationPreview/'+n+'.cs' for n in names]
sync=existing+new+[s+'.meta' for s in existing+new]
assert all(sha(P/s)==sha(C/s) for s in sync)
originals={}
for s in existing:
    backup=R/'baseline/source'/s
    if not backup.exists(): backup=R/'before'/s
    assert backup.exists(),s
    originals[s]={'backup':str(backup),'before':sha(backup),'after':sha(P/s)}
settings=[p for p in (P/'ProjectSettings').rglob('*') if p.is_file()]
settings_diff=[str(p.relative_to(P)) for p in settings if not (C/p.relative_to(P)).exists() or sha(p)!=sha(C/p.relative_to(P))]
assert not settings_diff,settings_diff
assert not (C/'Assets/_UDT3/Scripts/Editor/GridExplorationV34Audit.cs').exists()
qa=json.loads((R/'visual_runner_result.json').read_text('utf-8'))
assert qa['status']=='PASS' and not qa['errors'] and qa['actualSinglePresses']==4
log=(R/'unity_final.log').read_text('utf-8',errors='replace')
compile_errors=re.findall(r'^.*error CS.*$',log,re.M)
assert not compile_errors
evidence={'status':'PASS','unityExitCode':0,'productionExistingChanged':existing,'productionAdded':new+[s+'.meta' for s in new],
    'existingOriginalBackups':originals,'productionSnapshotCount':len(first),'changesAfterFirstCompileSnapshot':diff,
    'unexpectedProductionChanges':[],'syncedSourceAndMetaCount':len(sync),'cloneSettingsRestored':len(settings),
    'temporaryAuditFilesRemoved':2,'auditRuntimeErrors':qa['errors'],'compileErrors':compile_errors,
    'legacyEditorWarningsPresent':bool(re.search(r'warning CS',log)),'userSaveAccess':False,'originalEditorOperated':False,
    'assertions':qa['assertions'],'independentScenarioCountNotClaimed':True,'physicalDevicesTested':False,
    'actualSinglePresses':qa['actualSinglePresses'],'actualHoldSteps':qa['actualHoldSteps'],
    'previewMaps':qa['previewMaps'],'previewDirectedGates':qa['previewDirectedGates'],'notionUpdated':False}
(R/'final_verification.json').write_text(json.dumps(evidence,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
report=f'''# v34 — 탐방 한 칸 이동·네 방향 버튼·가까운 카메라 / 2026-10-22

본편 수동 탐방과 독립 타일맵 검토본을 함께 수정했다. 검토본의 자유 연속 이동은 타일 중심 사이의 동서남북 이동으로 교체했고, 본편은 기존 정수 칸 이동 규칙에 같은 입력과 표시를 연결했다. 원형 조이스틱은 두 화면에서 생성하지 않는다.

## 적용 내용

- 방향키/WASD 또는 좌측 하단 십자 배치의 사각 키캡 4개로 이동한다. 짧게 한 번 누르면 한 칸, 계속 누르면 기본 0.20초 간격으로 한 칸씩 반복한다. 이미 확정된 한 칸을 0.14초 동안 직선으로 보여주므로 대각선이나 칸 사이에 멈추지 않는다.
- 동시에 여러 방향을 누르면 마지막에 누른 방향만 따른다. 짧은 입력은 최대 하나만 대기시키고, 버튼을 놓아도 이전 이동 간격을 초기화하지 않아 급한 연타로 진행 중인 한 칸을 중간에 꺾지 않는다.
- 지도/모달·비활성화·포커스 해제에서 누름과 대기 입력을 지운다. 키보드는 누른 채였던 이동 키를 모두 놓은 뒤 다시 받아 이동 재개가 새 입력을 요구하도록 했다.
- 카메라 orthographicSize 8.5 → 5.5. 같은 화면에서 타일과 인물이 약 1.55배 크게 보인다. 걸을 수 있는 바닥에는 올리브색 alpha0.18·폭0.014의 경계선을 얇게 그린다. 나무·수풀·인물은 경계선 위에 표시된다.
- 검토본에서도 출구 타일에 선 뒤 바깥 방향으로 한 칸 입력해야 연결 필드로 넘어간다. 27필드/38쌍 연결 구조는 유지했다.
- 검토 씬의 기존 walkingSpeed 직렬화값만 4→5로 맞췄다. 게임플로우 씬·원고·아트·음악·생활/조우/재료/여유/시간/보상 규칙·Save23/탐방형식4는 변경하지 않았다.

## 실제 검수

Unity6000.6.0f1 격리 복제 프로젝트에서 전체 컴파일과 그래픽 Play 실행 exit0. 생산 코드와 실제 04_InGame 화면을 사용했다.

- 독립 검토본: {qa['previewMaps']}맵/{qa['previewDirectedGates']}방향 출입구, {qa['previewPathSteps']}경로 이동, 27막힘/27대각 입력 억제, 합법적 중심 좌표, 카메라5.5·격자·아날로그 미생성.
- 합성 Keyboard: 마지막 유지 키 우선·키 해제/초기화9사례. 별도 선언된 입력 구성에서 짧은 포인터 탭 보관·소비·초기화3사례.
- 실제 본편: 1600×900 렌더, native InputSystem/EventSystem으로 합성 Mouse를 전달해 오른쪽/왼쪽/위/아래 각각 한 칸과 놓은 뒤 정지를 확인했다. 오른쪽 유지 {qa['actualHoldSteps']}칸 반복과 M으로 전체 지도 열기/정지/누른 입력 해제/닫은 뒤 자동 이동하지 않음도 확인했다.
- 한 칸당 기존 시간·여유 소모, 실제 좌표와 렌더 위치의 안정 후 일치, 격리 디스크 저장 일치 PASS. 합계 {qa['assertions']:,}단언은 경로 반복을 포함하며 독립 시나리오 수가 아니다.
- 최종 PNG {len(qa['captures'])}장. grid_movement_review.png는 실제 본편 화면이다. 전체 필드 조감도는 별도 시각 fixture이며 실제 확대 카메라 화면이나 자연 플레이 기록으로 부르지 않는다.

초기 검수 두 번은 이동 커밋 직후의 렌더 갱신 전 프레임, 지도 토글 직후의 UI 갱신 전 프레임을 검사해 실패했다. 생산 코드를 억지로 변경하지 않고, 위치·모달 상태의 안정 후 검사로 타이밍을 바로잡았다. 첫/둘째 실행 소스·실패 결과·로그·격리 저장과 캡처는 각각 before_renderer_timing_fix/before_modal_timing_fix에 보존했다. 최종 실행의 기능/렌더 검사를 다시 통과했다.

물리 키보드·실제 휴대폰 터치, 자연 육성 전체 데모, 배포 실행은 미검수다. 실제 본편 Play는 사전 선언한 Current 프로필·가이드 완료·확정 탐방 계획·초기 E2 좌표/난수 fixture다. Play 중 이동·시간·난수·보상 주입은 없다. 동쪽 초장만 실제 그림이며 다른26필드는 기존 도형 상태다.

## 보존과 확인 방법

생산 기존 파일3개(소스2·독립 검토씬1) 원본 백업, 신규 C#3/meta3. 첫 컴파일 직전 {len(first):,}파일 스냅샷 이후 허용 밖 변화0, 해당 소스/메타 {len(sync)}개 복제본 일치, clone 설정 {len(settings)}파일 복원, 임시 감사 소스/meta2개 제거를 확인했다. 사용자 저장에 접근하지 않고 원본 Editor를 조작하지 않았다. 기존 Editor/API 사용중단 경고는 별도 잔여이며 새 컴파일 오류나 실행 오류는 없다.

Unity 컴파일 후 Play를 다시 시작한다. 독립 검토는 UDT3→탐방→타일맵 이동 검토본 열기→Play. 본편은 새 수동 탐방에서 확인하며 기존 구형 자동 탐방은 마친 다음 새 탐방부터 적용된다. 저장 삭제나 새 게임은 필요 없다. 검토 오브젝트 Inspector의 카메라 크기·타일 경계색/폭을 조절할 수 있다.

진행: T3 첫 필드의 이동·표시 수정 완료/사용자 검토 대기. 타일맵4묶음 중 T1/T2완료 기준 약50% 유지. T3 전체 완료나 게임/출시 완성률이 아니다. 다음은 이 배율과 타일감 확인 후 다른 지역 테마로 확대하며, T4 실제 기기·자연 동선·저장재개·전체 데모/배포 검수는 남는다.
'''
(R/'구현_검수_보고.md').write_text(report,encoding='utf-8')
print(json.dumps({k:evidence[k] for k in ('status','productionSnapshotCount','unexpectedProductionChanges','syncedSourceAndMetaCount','cloneSettingsRestored','assertions')},ensure_ascii=False))
