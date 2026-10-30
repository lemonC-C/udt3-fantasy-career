from pathlib import Path
import hashlib,json

root=Path('D:/unity/project/UDT3/UDT3');out=Path(__file__).resolve().parent
load=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
activity=load(out/'activity_frequency_audit.json');dialogue=load(out/'life_frequency_v120_regression.json');build=load(out/'build_report.json')
assert activity['status']==dialogue['status']=='PASS' and build['status']=='Succeeded' and build['errors']==0
scope=load(out/'source_hash.json');baseline=load(out/'v120_baseline_sources.json');changed=[]
scoped={r['file'] for r in scope}
for row in scope:
    assert sha(root/row['file'])==row['sha256'],row['file']
    assert (root/row['file']).read_bytes()==(Path('D:/Temp/UDT3TrustQuestAudit_20261020')/row['file']).read_bytes(),row['file']
for relative,expected in baseline.items():
    if sha(root/relative)!=expected:
        assert relative in scoped,relative
        changed.append(relative)
prior=load(out.parent/'life_frequency_v120_20261027/build_manifest.json')
release=Path('D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v120')
for row in prior['files']:assert sha(release/row['path'])==row['sha256'],row['path']
art=load(out.parent/'extra_activity_art_v116_20261026/all_asset_manifest.json')
for row in art['entries']:assert sha(root/row['assetPath'])==row['sha256'],row['assetPath']
folder=Path(build['output']).parent
manifest=[dict(path=p.relative_to(folder).as_posix(),bytes=p.stat().st_size,sha256=sha(p))for p in sorted(folder.rglob('*'))if p.is_file()]
(out/'build_manifest.json').write_text(json.dumps(dict(version='v121',files=manifest),indent=2),encoding='utf-8')
receipt=dict(version='v121',activityCases=activity['passed'],activityAssertions=activity['assertions'],dialogueRegressionCases=dialogue['passed'],
 dialogueRegressionAssertions=dialogue['assertions'],totalAssertions=activity['assertions']+dialogue['assertions'],build=build,
 activityRules=46,activityRepeatAllowed=True,activityCountUnit='committed_halfmonth_slot',dialogueUniqueQuestionRulePreserved=True,
 legacyActivityBackfill=False,verifiedScopedFiles=len(scope),changedExistingFiles=changed,unchangedOtherSources=len(baseline)-len(changed),
 v120ReleaseFilesPreserved=len(prior['files']),artOriginalsPreserved=len(art['entries']),ownerRenderedPlaythroughVerified=False,userSaveOrPlayerPrefsAccess=False)
(out/'completion_verification.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
cat=load(root/'Assets/_UDT3/Resources/Demo/ActivityTendencyObservationsV1.json')
counts={s:sum(r['side']==s for r in cat['entries'])for s in 'EISNTFJP'}
body=f'''기준일: <date start="2026-10-27" />

<callout icon="✅" color="blue_bg">
IMPLEMENTED v121 — 활동별 성향 태그와 같은 활동의 반복 집계를 추가했다. 실제 일정 슬롯 완료1건마다 동일1회이며, 취소·미수행·강제 가이드·동일 영수증 재처리는 제외한다. 기존 대화는 질문별 첫 답변1회 규칙을 유지한다. 자동 검증 {activity['passed']+dialogue['passed']}묶음/{receipt['totalAssertions']}항목 PASS, 빌드 오류{build['errors']}·경고{build['warnings']}. Owner 실제 플레이 검수는 아직이다.
</callout>

## 승인과 최종 동작

사용자 승인: “추가하자 활동별 성항 태그와 반복 집계도 허용이야.” 직전 v120은 생활·온보딩 대화80선택과 코어의 성향 선택만 집계했고 활동 선택 자체는 제외했었다. 이번에 실제 완료된 활동을 별도 출처로 추가했다.

- [기존 v120 생활·온보딩 횟수 규칙과 전문](https://app.notion.com/p/4055072731a781fd871df4879ab77584)
- [보존된 v119 LOCK](https://app.notion.com/p/4055072731a781b8a464f9ee47218575)
- 새 실행 파일: `{build['output']}`. v120 릴리스{len(prior['files'])}파일 SHA-256 보존 확인.
- 모든46활동 카드에 주된 축·성향 하나를 부여했다. 같은 활동을 다른 슬롯·반달에서 완료하면 매번1회다. 근거 강도 `weak`는 해석 메타데이터이며 횟수 가중치는 아니다.
- 예: 혼자 쉬기를4슬롯 수행하고 다음반달1슬롯에서 다시 수행하면 I5회. 같은 완료 영수증의 재저장·로드·결과 화면 재진입은 추가 집계0회다.
- 계획 카드 클릭·등록·취소·계획 확정만으로는 집계하지 않는다. 실제 XP/자원 정산 영수증이 확정된 일정 슬롯을 완료1건으로 본다. 수행 화면의 'N일째' 연출이나 하루마다 별도로 가산하지 않는다.
- 강제 온보딩 활동은 제외한다. 기존 `IsChiefGuidedSlotLocked`를 사용하므로 첫반달 방문/수련2칸과 경제가이드 일/배움2칸을 식별하며, 경제가이드가 나중 반달로 미뤄져도 실제 계획 태그를 따른다.
- 생활·코어·활동 횟수를 합산해 네 축을 비교한다. 미관측·동점은 `?`. 대화 반복은 여전히 같은 의미의 질문에서 첫 답변1회이며, 이번 반복 허용은 활동 완료에 적용한다.

## 활동 태그

방문13종과 친구와 쉬기4종(숨긴 구형1종 포함)은 E, 혼자 쉬기는 I다. 개인수련7·일하기8·배우기12는 수행 문구의 접근 방식을 게임적으로 해석했다. 친구별 XP 차이를 서로 다른 MBTI로 바꾸지 않았다. 능력치·직업·실제 성격과 동일시하는 판정이 아니다.

| 축 | 전체46카드의 태그 분포 |
| --- | --- |
| E / I | {counts['E']} / {counts['I']} |
| S / N | {counts['S']} / {counts['N']} |
| T / F | {counts['T']} / {counts['F']} |
| J / P | {counts['J']} / {counts['P']} |

카탈로그 분포가 실제 유저 비율이나 확률을 뜻하지는 않는다. 방문과 친구쉼 선택이 많을수록 E 관찰이 늘어나는 게임 규칙이다. 반복 활동과 자원·해금 조건의 영향은 이번 승인 범위에서 허용한다.

- 탐방1카드의 태그도 준비했지만 데모 비활성화는 유지했다. 탐방 실제 완료/회복 경로의 별도 플레이 검수는 이번 자동 활동45종 범위에 포함하지 않았다.
- 새 목록에서 숨긴 구형 친구1카드는 저장 호환 대상으로 유지한다. 모든46카드가 새 데모에서 시작부터 해금되어 있다는 뜻은 아니다.
- 의뢰·공동작업 메뉴는 현재 실제 활동카드0개이며 의뢰 열람/추적/인계/탐방 배치를 연다. 메뉴 클릭이나 활동칸을 소모하지 않는 인계는 활동 완료로 가산하지 않는다.

## 구현·저장

- 새 리소스: `Assets/_UDT3/Resources/Demo/ActivityTendencyObservationsV1.json` (schema1, 해석 버전 `GAME_ACTIVITY_FREQUENCY_V1_20261027`).
- 새 런타임 `DemoActivityTendency.RecordCompleted`가 동일 플레이어, 현재 반달·계획·활동·슬롯, 실제 정산 영수증 참조를 대조한다. 임의 복제 영수증이나 다른 플레이어의 영수증은 거부한다.
- `HalfMonthPlanPlayTest.ApplySlotXp`의 친밀도/부재 처리 성공 이후, 결과 화면 표시와 기존 저장 직전에 기록한다. 탐방도 최종 정산 때 같은 경로를 통과한다.
- 기존 `RunState.demoChoiceHistory`의schema2에 활동 버전을 구별해 저장한다. 발생ID는 `ACTIVITY:반달:슬롯`, 질문 구분은 `ACTIVITY_COMPLETION`, 선택/활동ID와 태그·근거 강도·출처를 보존한다. 완료 시점에는 계획 당시 대안을 알 수 없으므로 노출 목록은 미관측으로 남긴다.
- `DemoLifeTendency.ValidateHistory`는 생활V2/활동V1의 각 메타데이터를 대조하고, `BuildSnapshot`은 활동을 질문 중복 제거 밖에서 발생별로 합산한다. 조회만으로 원자료나 다른 보상을 바꾸지 않는다.
- 저장 버전23과 기존 대화 이력은 유지한다. **이전 버전에서 이미 끝난 활동은 소급 추정하지 않고, 업데이트 이후 실제 완료분부터 기록한다.** 과거 활동별 합계만으로는 가이드 강제 여부와 개별 발생을 확정할 수 없기 때문이다.
- 새 외부 전송이나 서버는 추가하지 않았다. 원자료는 기존 게임 저장에 포함된다.

## 검증과 영향 범위

- Unity `6000.6.0f1`, 검증 클론 `D:/Temp/UDT3TrustQuestAudit_20261020`, batch edit-mode.
- 활동 자동 검증: {activity['passed']}묶음/{activity['assertions']}항목 PASS. 카드46개 정합, 탐방 제외45카드의 실제 정산 API, 반복4+다음반달1, 공식 저장·복원, 취소/미실행 제외, 영수증 증명, 강제 가이드4칸·지연 경제가이드, 비활성 UI 컴포넌트의 완료 연결, 대화/코어/활동 합산, 메타데이터 복사·손상 거부, 소급 집계 없음.
- 기존 v120 대화/코어 회귀: {dialogue['passed']}묶음/{dialogue['assertions']}항목 PASS. 원래 v120 증거를 덮어쓰지 않고 v121 폴더에 새 회귀 증거를 남겼다.
- 합계 {receipt['totalAssertions']}항목 통과. 자동 API/자원/공식JSON/컴포넌트 검증이며, 실제 실행 파일에서 마우스로 전체 데모를 플레이한 검수는 아직이다.
- 실제 소스와 컴파일 클론의 변경6파일 해시 일치. v120 기존파일2개만 수정하고 신규런타임/리소스와meta4개를 추가했다. 그 외{len(baseline)-len(changed)}소스, 활동 보상/XP·기력·피로·친밀도와 그림 원본{len(art['entries'])}개를 보존했다.
- 테스트가 실제 사용자 세이브·PlayerPrefs를 읽거나 변경하지 않았다. 정식 모드에서 새 데모 성향 기록을 하지 않는 기존 정책도 유지한다.
- 빌드 성공, 오류{build['errors']}·경고{build['warnings']}. 증거 경로: `D:/unity/project/UDT3/Review/activity_frequency_v121_20261027/`.
- 핵심 증거: `activity_frequency_audit.json`, `life_frequency_v120_regression.json`, `build_report.json`, `completion_verification.json`, `changes.diff`, `activity_tags.csv`, `source_hash.json`, `build_manifest.json`.

## 적용46활동 전문

아래 수행 문구는 기존 원문을 보존했다. 문구나 보상을 바꾸지 않고 해석 태그만 추가했다.

'''
body+=(out/'activity_tags_notion.txt').read_text(encoding='utf-8')
(out/'notion_implementation.txt').write_text(body,encoding='utf-8')
(out/'README.txt').write_text('UDT3 v121 — Completed activity frequency\n'+build['output']+'\n'+
 f'Activity audit {activity["assertions"]} + dialogue regression {dialogue["assertions"]} = {receipt["totalAssertions"]} assertions PASS. Build0 errors0 warnings.\n'+
 'One tag per activity; each committed halfmonth/slot counts1, repeats allowed. Forced guides/uncompleted/drafts/replayed receipts excluded.\n'+
 'Dialogue first-answer dedup remains. Old activities not backfilled; new completions only. Owner rendered playthrough unverified.\n',encoding='utf-8')
print(json.dumps(receipt,ensure_ascii=False))
