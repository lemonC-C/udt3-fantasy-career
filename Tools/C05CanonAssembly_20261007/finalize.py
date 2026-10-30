from pathlib import Path
import json,hashlib,shutil,re
P=Path(__file__).parent
def read(n):return json.loads((P/n).read_text(encoding='utf-8'))
def save(n,d):(P/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
runtime=read('evidence-final/runtime-report.json');assert runtime['status']=='PASS' and len(runtime['routes'])==16
assets=P.parents[1]/'Assets';before=read('production-before.json')
assert all((assets/name).is_file() and hashlib.sha256((assets/name).read_bytes()).hexdigest()==digest for name,digest in before.items())
log=(P/'unity-audit-ui.log').read_text(encoding='utf-8',errors='replace');assert 'C05 FULL PACK RUNTIME AUDIT PASS' in log and not re.search(r'error CS\d+',log)
checks={'old1013FilesUnchanged':True,'compileErrors':0,'saveVersion':16,'runtimeAssertions':runtime['checks'],'nodeDiskResumeChecks':runtime['resumes'],'ownedRuntimeCheckpointWrites':runtime['checkpoints'],'canonicalC05Routes':16,'defaultC05Routes':14,'negativeGraphCases':7,'defaultNodes':38,'bonusNodes':45,'fullC05ScheduledLifeIntegration':False,'fAutomaticAppearanceActivated':False,'liveCatalogImported':False}
save('FINAL-VERIFICATION.json',{'status':'CHECKED_C05_REHEARSAL_READY__SCHEDULED_LIFE_INTEGRATION_PENDING','checks':checks,'currentStage':'W5/W5.5','completedMajorStages':5,'majorStageCount':13,'majorStagePercent':38.46,'c05CompletedCheckpoints':6,'c05CheckpointCount':7,'c05CheckpointPercent':85.71})
workflow=P.parent/'WorkflowCurrent_20261007/WORKFLOW-CURRENT.json'
shutil.copy2(workflow,P/'workflow-before.json')
w=json.loads(workflow.read_text(encoding='utf-8'));w.update(currentC05CheckpointCompleted=6,currentC05CheckpointPercent=85.71,c05BaseIdsPendingAdoption=0,c05BaseIdsAdopted=78,c05LocationIdAdopted='LOC_COMMON_WAREHOUSE_DISPATCH',c05UnityCheckedPackPassed=True,c05UnityComplete=False,nextUnit='C05 isolated Owner scene/choice review; scheduled life entry/return remains dependent on chronological production integration',latestEvidence='Tools/C05CanonAssembly_20261007/FINAL-VERIFICATION.json')
workflow.write_text(json.dumps(w,ensure_ascii=False,indent=2),encoding='utf-8')
tables=read('c05-table-source-rows.json')
report=f'''## 현재 상태 · 2026-10-07

W5/W5.5. 대단계 W0–W4 완료, 5/13=38.46%. C05 6/7=85.71%. 이는 단계/검수 항목 수의 비율이며 제품 완성도나 남은 시간 비율이 아니다.

## 승인과 구현 범위

Owner ‘승인할게. 진행해줘.’로 LOC_COMMON_WAREHOUSE_DISPATCH — 공동창고 출고 구역을 채택했다. 이전 기본78·수호자27과 합쳐106개 채택 범위다. 새 대사나 미제시 Stable ID를 추가하지 않았다. 장소를 C02 남측 일반3구역과 구분했다. 승인 전 자료는 원본 그대로 보존했다.

기본4책임은38노드·7결과·14경로, 수호자를 포함한 별도 검수 데이터는45노드·8결과·16경로다. 기본4책임을 삭제하거나 교체하지 않았다. 새 JSON은 Tools에 보존하고 Production Catalog에는 아직 등록하지 않는다. 신규 Editor 검수 메뉴가 기존 generic CoreEventRunner와 CorePresentationView를 그대로 사용한다. C05 조건문을 공통 Runtime에 넣지 않았다. 수호자 fitness는 승인 fragment에 필드가 없어 기존0 기본값으로 유지하며 별도 수치 채택으로 간주하지 않는다. 현행 Runner에서 해당 필드는 진단 로그용이며 이번 검증은 이를 Style 점수 가중치로 활성화하지 않는다.

## 정본 원고 연결

공통 도입6줄과 Reveal/Closing6줄은 배포 PDF 물리36/40페이지를 사용했다. 요안나 NPC_STOREKEEPER·가이오 NPC_COACHMAN·주인공 PLAYER는 기존 ID를 재사용한다. 익명 작업자에게 신규 NPC ID를 만들지 않았다. 책임/방법은 CURRENT Notion 문구를 우선한다. 방법 실행은 승인된 Immediate Action·Execution·Response·Basic Success·Residue를 연결하고, Guard 같은 검수 항목은 새 대사로 노출하지 않는다. B의 ‘A와 동일’ 참조는 승인된 같은 성공 문장으로 연결한다. 인과·책임·방법 의미는 유지한다.

전령/지도자는 NO STAT. 상인은 직감30으로 예비 묶음, 실제 Basic 뒤 직감42로 우선 투입편. 예언자는 관찰30으로 한 묶음 추가 격리. Basic 대안 ‘지금 상태로 작업을 마무리한다.’, 상인 Deep 대안 ‘예비 묶음만 준비한 상태로 마무리한다.’를 기존 Node ID에 연결했다. 신규 대안 Choice ID를 만들지 않았다.

## 검증 결과

- Unity6000.6.0f1 별도 프로젝트에서 C05 정본16경로 PASS.
- 실제 Runner 검사 {runtime['checks']}개, 디스크를 통한 Node 저장/복원 {runtime['resumes']}회, caller-owned 실제 확인 저장 {runtime['checkpoints']}회.
- 일반 Node snapshot은 검사용 수동 저장이다. 모든 일반 Node를 본편이 자동 저장한다는 의미가 아니다. RESPONSIBILITY/STYLE/STAT/COMPLETE의 caller-owned writer 호출과 수동 snapshot 횟수를 구분한다.
- 직감/관찰29·30·41·42 경계, 높은 능력에서도 자발적 건너뛰기, 실제 Basic 뒤 Deep, Job/Style 각각1회, Node Operation 재호출과 Resume 중복 적용 방지 PASS.
- 공통 Reveal은 완료 EventMemory에1개, 실제 선택 Job과 결과 깊이를 기록한다. 새 Trust/Gold/MemoryTag/카드 보상을 만들지 않는다.
- 기존 C01/C02 최신 candidate를 동일 Runner에서 각24개 side/depth 탐색 조합으로 재검증했다. 일부 조합은 같은 정상 경로로 합류한다. 48개가 서로 다른 Canon 경로라는 뜻은 아니다.
- 같은 UI/지정 Typography 결합과 Editor 검수 Component 부착을 점검했다. 실제 화면 미감·읽기 피로·5선택 체감은 Owner 플레이 검토 대상이다.
- 끊긴 합류/다른 장소/옛 문턱/추가 Job Operation/Basic 이전 Deep/새 MemoryTag/Final4 손실 오류7사례 모두 차단.
- Compile Error0. 원래 Assets1013개 SHA256 불변, SaveVersion16 유지. 추가 파일은 Editor 검수 메뉴뿐이며 원래 Runtime/Catalog를 수정하지 않았다.

## Unity 플레이 방법

컴파일 완료 후 Play를 끈 상태에서 UDT3 → Play Tests → C05 정본 → 기본4책임 새 검수 또는 수호자 포함5책임 새 검수를 실행한다. 기존 씬의 Edit 상태는 유지하고 실행 중 검수 UI를 분리한다. 기술 검수 기록은 Technical/CheckedCoreRehearsal/c05_default.json 또는 c05_bonus.json에만 저장한다. 새 검수는 기존 기술 기록을 .previous로 보존한다. Play 종료 후 직전 검수 이어하기로 확인한다. 해당 검수의 직감/관찰은42로 준비되어 추가 행동/건너뛰기를 모두 볼 수 있다. 본편 능력이나 생활 저장은 변경하지 않는다.

Owner 확인은 원고 흐름·대사/중앙 지문·선택4개/5개 가독성·추가 행동을 했을 때 실제 차이·중단 재개에 집중한다. 완료 버튼은 검수를 종료한다. 생활 달력 복귀로 표시하지 않는다.

## 아직 남은7번과 다음 작업

정규5년 플레이에서 C05 예약 진입·완료 뒤 달력 복귀는 아직 미적용이다. 현재 실제 Production Catalog는 C01/C02이며 C03/C04를 건너뛰어 C05가 이어지는 것으로 만들지 않는다. 이 결과는 C05 데이터/실행 단독 checked pack과 체감 검수 준비다. W5/W5.5 체감 Gate 및 F 출현 정책 승인 이후 W6의 시간순 Core 이식과 함께 본편 생활 호출/복귀를 닫는다.

F 출현 문턱·최근 Window·Whitelist는 계속 REVIEW다. 검수 메뉴의5책임 표시는 명시적으로 선택한 테스트 상황이며 본편 자동 정책이 아니다. RunState 구조나 새 F 노출 저장 구조를 추가하지 않았다.

## 책임·방법 버튼 원문 전문

'''
for r in tables['responsibility']:report+='### '+r[0]+'\n\n'+r[1]+'\n\n'
for r in tables['style']:report+='### '+r[1]+' · '+r[3]+'\n\nA. '+r[4]+'\n\nB. '+r[5]+'\n\n'
report+='## 이전 정본 대조·승인 전 원고 전문\n\n<mention-page url="https://app.notion.com/p/3f25072731a781e8a0fff96286ae2c3e"/>\n'
(P/'FINAL-REPORT.md').write_text(report,encoding='utf-8')
print(json.dumps(checks,ensure_ascii=False))
