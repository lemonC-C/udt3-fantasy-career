from pathlib import Path
import json,hashlib,shutil,datetime
OUT=Path('N:/개인/0게임개발/UDT3/output/affinity_popup_fix_v19_20261021');V=OUT/'validation'
SRC=Path('D:/unity/project/UDT3/UDT3');CL=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
BASE=Path('N:/개인/0게임개발/UDT3/output/multi_quest_implementation_v18_20261021')
def h(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def write(p,v):p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(v,ensure_ascii=False,indent=2),encoding='utf-8')
assert not (CL/'Temp/UnityLockfile').exists(),'Owned Editor must exit before restoration'
restored=[]
for p in sorted((OUT/'before/clone/ProjectSettings').rglob('*')):
    if not p.is_file():continue
    rel=p.relative_to(OUT/'before/clone');dst=CL/rel;before=h(dst);shutil.copy2(p,dst)
    restored.append(dict(path=rel.as_posix(),beforeSha256=before,baselineSha256=h(p),restoredSha256=h(dst),baselineByteEqual=p.read_bytes()==dst.read_bytes(),productionByteEqual=(SRC/rel).read_bytes()==dst.read_bytes()))
assert len(restored)==29 and all(x['baselineByteEqual'] for x in restored)
write(V/'clone_settings_restoration.json',dict(status='PASS',scope='All 29 pre-test owned-clone settings files restored byte-for-byte after final Editor exit; no subsequent Editor launch',files=restored,settingsAssetSha256=h(CL/'ProjectSettings/ProjectSettings.asset'),productionSettingsEdited=False))
adapts=json.loads((BASE/'testing/source_sync_manifest.json').read_text(encoding='utf-8-sig'))['cloneOnlyAuditAdaptations']
baseline=json.loads((BASE/'validation/post_ui_source_manifest.json').read_text(encoding='utf-8-sig'))['files'];old={x['path']:x['sourceSha256'] for x in baseline}
rows=[];unexpected=[];changed=[];exceptions=[]
for folder in ['Assets','Packages','ProjectSettings']:
    for p in sorted((SRC/folder).rglob('*')):
        if not p.is_file():continue
        rel=p.relative_to(SRC).as_posix();c=CL/rel;row=dict(path=rel,sourceSha256=h(p),cloneSha256=h(c) if c.exists() else None,byteEqual=c.exists() and p.read_bytes()==c.read_bytes())
        if row['sourceSha256']!=old.get(rel):changed.append(row)
        if not row['byteEqual']:
            aa=[a for a in adapts if a['path']==rel];expected=p.read_text(encoding='utf-8-sig') if aa else None
            for a in aa:
                assert expected.count(a['old'])==a['count'];expected=expected.replace(a['old'],a['new'])
            if expected is not None and c.read_bytes()==expected.encode('utf-8'):row['allowedCloneOnlyAuditAdaptation']=True;exceptions.append(rel)
            else:unexpected.append(row)
        rows.append(row)
extras=[];paths={x['path'] for x in rows}
for folder in ['Assets','Packages','ProjectSettings']:
    for p in sorted((CL/folder).rglob('*')):
        if p.is_file() and p.relative_to(CL).as_posix() not in paths:extras.append(dict(path=p.relative_to(CL).as_posix(),sha256=h(p)))
assert not unexpected,unexpected
assert len(changed)==11 and all(x['path'].endswith('.cs') for x in changed),changed
write(V/'source_sync_manifest_final.json',dict(status='PASS',utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),productionFiles=len(rows),productionChangesFromV18=changed,unchangedProductionFilesFromV18=len(rows)-len(changed),unexpectedCloneDifferences=unexpected,allowedCloneOnlyAuditFiles=exceptions,cloneOnlyAuditAdaptations=adapts,files=rows,cloneOnlyExtraFiles=extras,scope='Final11 production C# files match owned clone byte-for-byte; two existing Editor regression source adaptations remain explicitly isolated; all other 3009 production files preserve v18 bytes',originalEditorUsed=False,userSaveAccess=False))
for variant in ['Lifecycle','Geometry']:
    src=Path('D:/CodexData/temp/UDT3-'+variant+'Visual-20261021-shared');dst=V/(variant.lower()+'_native')
    shutil.copytree(src,dst,dirs_exist_ok=True)
for path in [Path('D:/CodexData/temp/UDT3-AffinityToastVisual-20261021-shared'),Path('D:/CodexData/temp/UDT3-AffinityBoundaryVisual-20261021-shared')]:
    for p in (path/'screenshots').glob('*.png'):
        d=V/'screenshots'/p.name
        if not d.exists():shutil.copy2(p,d)
qa=Path('C:/Users/미디어사역자/AppData/LocalLow/UDT3_AutomatedAudit/AffinitySaveLifecycle20261021/UDT3_DebugSave')
assert qa.parts[-3:]==('UDT3_AutomatedAudit','AffinitySaveLifecycle20261021','UDT3_DebugSave')
shutil.copytree(qa,V/'lifecycle_saved_state',dirs_exist_ok=True)
logs=[]
for name in ['v19-affinity-native.log','v19-affinity-boundary.log','v19-save-focused.log','v19-native-reload.log','v19-native-geometry.log']:
    p=Path('D:/CodexData/temp/UDT3-ProgressionProfile-20261021')/name;dst=V/'logs'/name;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dst);logs.append(dict(path=str(dst),sha256=h(dst)))
write(V/'evidence_copy_receipt.json',dict(status='PASS',logs=logs,finalProductionFiles=len(rows),finalChangedCSharp=len(changed),restoredSettings=len(restored),overallFinalVerificationOwnedByRoot=True))
report='''# v19 실제 검수 결과

정해진 범위에서 친밀 한 줄 안내, 명시 수동 저장 교체, 실행 중 스크립트 리로드 복원을 확인했습니다. 사용자 저장·원본 Editor를 조작하지 않았으며, 모든 실행은 독립 QA 회사·제품명에서 수행했습니다.

## 친밀 안내

- 방문 친밀 +4 안내를 바깥 화면의 실제 EventSystem 포인터로 닫았습니다. 다음 마르다 +1 안내는 입력 없이 완전 표시 약 5.14초 후 자동 ACK되었습니다(0.1초 관찰 간격).
- 별도의 확인/닫기 버튼과 dim 없이 기존 한 줄 팝업 규격으로 선명하게 표시됐습니다. 각 ACK가 저장되고, 독립 의뢰 도착 안내는 다음에 그대로 나타났습니다.
- Play 재시작 후 친밀 재지급·알림 반복 없이 가이오 33·마르다 1·영수증 2개가 유지됐고, 스케줄 포인터로 달력에 진입했습니다.
- 별도 승인된 C# AwaitAffinity 표시 경계에서 실제 완료 영수증의 +2 안내→포인터 ACK→CompletionSummary까지 확인했습니다. 인계 대화 전체는 batch의 기존 전경 입력 보호 때문에 직접 완주하지 않았습니다. 그 이후 출처 불명 입력은 완주 PASS에 포함하지 않았습니다.
- 상세 한계와 초기 샘플 재시작 초기화는 `popup_scope_report.md`에 기록했습니다. 초기 자동 시간값은 재시작 전 실제 도구로 추출한 측정 요약이며, 원본 전체 시간 샘플이 남았다고 주장하지 않습니다.

## 저장 focused API — 9그룹·230단언 통과

`selected_save/selected-snapshot-report.json`에서 확인할 수 있습니다. 예상 거절 오류 로그 7건은 테스트가 의도적으로 만든 입력이며, 예상 밖 오류는 0입니다. 사용자 첨부 로그의 비차단 경고 7건과는 다른 집계입니다.

- 일반 체크포인트는 다른 회차 또는 다른 프로필을 덮어쓰지 않고 기존 파일 바이트를 보존합니다.
- 명시적인 수동 저장 교체는 Legacy/Current 간 회차 교체를 허용하고 기존 대상의 정확한 원문을 content-addressed 스냅샷으로 보존합니다.
- 손상·BOM 포함·빈 대상도 원문 그대로 보관합니다. 잘못된 후보, 백업 폴더의 파일 충돌, 손상된 기존 digest 스냅샷은 교체를 거절하고 대상을 유지합니다.
- 실제 FlowSaveSlots.Read/Restore(1)에서 선택한 수동 회차로 QA 자동 저장이 교체되고, 새 프로필이 정확히 복원되며 이후 일반 체크포인트가 성공했습니다.
- 첫 시도는 깊은 QA case+GUID 경로가 Windows Mono 길이 제한에 걸렸습니다. QA 경로 두 줄만 단축한 뒤 통과했습니다. 생산 FileStore 검증을 완화하지 않았으며 첫 실패와 정확한 도구 적응을 별도 보존했습니다.

## 실제 전투 중 리로드

`lifecycle_comparison.json`은 실제 EditorUtility.RequestScriptReload 전후 비교입니다. 첫 기억카드를 실제 capture/equip하고, 강화 사용 1턴과 다음 턴 이동을 실제 전투 계산으로 만든 사전 저장 fixture입니다. 자연 육성·실제 C01 완주의 증거는 아닙니다.

- 전체 Run JSON, Combat JSON, 확정 상대 정의, 디스크 저장 바이트, runSeed, 턴과 사용 카드가 동일했습니다.
- 같은 전투 GameObject와 같은 네 검정 여백 Image에 다시 연결됐고, 전투 객체·여백 overlay는 각각 하나였습니다. 생활 owner는 저장 복원 후 전투 중 비활성 상태로 돌아왔습니다.
- 실제 리로드 뒤 메뉴→저장→슬롯1 포인터를 눌러 ‘슬롯 1에 저장했습니다.’ 문구와 QA 수동 파일을 확인했습니다.
- 다시 전투로 돌아와 실행 축→결정을 실제 포인터로 선택했습니다. 전투 기록 2, D/L 표시, 여유 8/10으로 진행되어 버튼 입력과 체크포인트 연결도 확인했습니다.
- 비교 전후 동일 경로의 중복 이름은 훈련/관계 등의 기존 반복 텍스트를 포함하므로 전체 중복 0이라고 주장하지 않습니다. 전투 epoch의 새 그룹은 별도 세션 표시 그룹입니다. 리로드 전후 실제 화면이 겹치지 않고, 메뉴와 축 입력이 정상 작동했습니다.

전투 리로드는 마지막 SceneUiControl 직렬화 변경 직전의 최종 10파일로 실행했습니다. 마지막 1파일은 다음의 홈 geometry 리로드로 별도 검증했고, 최종 11파일 전체가 실제 컴파일됐습니다. UI와 관계없는 저장 9그룹 전체는 반복하지 않았습니다.

## 비제로 보정과 원시 Rect 보존

`geometry_comparison.json`은 실제 홈 화면의 기존 날짜 control을 사용한 별도 표시 fixture입니다.

- positionOffset=(7,-3), sizeOffset=(4,2)를 적용했습니다.
- 원시 Rect 보정=(3,-2), 크기 보정=(2,1)을 기존 authoring 수집 경로에 반영했습니다.
- 실제 RequestScriptReload 전후 같은 control entity, 같은 anchoredPosition·sizeDelta, 명시 offset·authored offset·generated geometry, 전체 Run JSON을 유지했습니다.
- 활성 동명 부모 그룹은 전후 1개이고, 오류는 0입니다. 보정이 이중 합산되지 않았습니다.

## 최종 소스·환경 보존

- `source_sync_manifest_final.json`: 생산 3020파일을 비교했습니다. v18 대비 허용된 C# 11개만 바뀌고 나머지 3009개는 동일합니다. 최종 생산 코드와 clone은 바이트 동일이며, 과거 감사의 clone 전용 2파일·8개 적응만 예외로 명시했습니다.
- `clone_settings_restoration.json`: 사전 clone ProjectSettings 29파일을 모두 바이트 그대로 복원했습니다. ProjectSettings.asset SHA256은 `ae3ad1e1bf9f8abf11fb616485cc3aeb127e5b52bd99716421429e08121eedc9`입니다. 복원 후 Editor를 다시 실행하지 않았습니다.
- 초기 도구의 GetInstanceID 금지 오류는 GetEntityId로 수정했습니다. 이는 생산 오류와 구분해 보존했습니다.
- owned Editor 정상 종료·원본 프로세스 미조작은 `process_preservation.json` 및 `../testing/*_exit.json`에서 확인합니다. 사용자 저장 접근은 0입니다.

최종 PNG는 `screenshots/`에 있습니다. 핵심은 `103_manual_slot_saved_after_reload.png`, `104_axis_decision_after_reload.png`, `201_nonzero_offsets_before_reload.png`, `202_nonzero_offsets_after_reload.png`입니다. 전체 게임·모든 해상도·기절 구조 대화 완주를 검증했다는 의미는 아닙니다.

최종 사용자 보고·노션·인계·전체 final_verification.json은 root 담당입니다.
'''
(V/'test_report.md').write_text(report,encoding='utf-8')
print(json.dumps(dict(status='PASS',productionFiles=len(rows),changedCSharp=len(changed),unchanged=len(rows)-len(changed),settingsRestored=len(restored),settingsHash=h(CL/'ProjectSettings/ProjectSettings.asset'),report=str(V/'test_report.md')),ensure_ascii=False))
