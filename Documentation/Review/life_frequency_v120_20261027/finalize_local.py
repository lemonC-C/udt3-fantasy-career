from pathlib import Path
import hashlib,json

root=Path('D:/unity/project/UDT3/UDT3')
out=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
audit=json.loads((out/'frequency_audit.json').read_text(encoding='utf-8-sig'))
build=json.loads((out/'build_report.json').read_text(encoding='utf-8-sig'))
assert audit['status']=='PASS' and audit['failed']==0
assert build['status']=='Succeeded' and build['errors']==0
sources=json.loads((out/'source_hash.json').read_text(encoding='utf-8-sig'))
for row in sources:
    assert sha(root/row['file'])==row['sha256'],row['file']
    assert (root/row['file']).read_bytes()==(Path('D:/Temp/UDT3TrustQuestAudit_20261020')/row['file']).read_bytes(),row['file']
prior=json.loads((root/'Tools/ContentLockV119_20261027/source_manifest.json').read_text(encoding='utf-8-sig'))
scope={row['file'] for row in sources}
changed=[]
for row in prior['files']:
    if sha(root/row['path'])!=row['sha256']:
        assert row['path'] in scope,row['path']
        changed.append(row['path'])
oldbuild=Path('D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v119')
oldmanifest=json.loads((root/'Tools/ContentLockV119_20261027/build_manifest.json').read_text(encoding='utf-8-sig'))
for row in oldmanifest['files']:
    assert sha(oldbuild/row['path'])==row['sha256'],row['path']
art=json.loads((out.parent/'extra_activity_art_v116_20261026/all_asset_manifest.json').read_text(encoding='utf-8-sig'))
for row in art['entries']:
    assert sha(root/row['assetPath'])==row['sha256'],row['assetPath']
folder=Path(build['output']).parent
newmanifest=[dict(path=p.relative_to(folder).as_posix(),bytes=p.stat().st_size,sha256=sha(p)) for p in sorted(folder.rglob('*')) if p.is_file()]
(out/'build_manifest.json').write_text(json.dumps(dict(version='v120',files=newmanifest),indent=2),encoding='utf-8')
receipt=dict(version='v120',auditCases=audit['passed'],assertions=audit['assertions'],build=build,
    verifiedScopedFiles=len(sources),changedExistingSourceFiles=changed,unchangedOtherFrozenSources=len(prior['files'])-len(changed),
    v119ReleaseFilesPreserved=len(oldmanifest['files']),artOriginalsPreserved=len(art['entries']),
    compiledCloneMatchesProduction=True,gameplaySaveVersion=23,observationSchema=2,
    ownerPlaythroughVerified=False,realUserSaveOrPlayerPrefsAccess=False)
(out/'completion_verification.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
notes=f'''기준일: <date start="2026-10-27" />

<callout icon="✅" color="blue_bg">
IMPLEMENTED v120 — 사용자 승인: 0.25 약후보까지 포함하고 가중치 없이 선택 횟수로 수집한다. 생활·온보딩 80개 선택지/27질문을 적용했다. 코어도 1회다. 자동 검증 {audit['passed']}묶음·{audit['assertions']}항목 PASS, Windows 빌드 성공 오류{build['errors']}·경고{build['warnings']}. Owner 실제 플레이 확인은 아직이다.
</callout>

## 승인과 적용 범위

- 승인 흐름: v119 콘텐츠 잠금 → 전체 선택지 검토 → 약후보까지 동일 1회 수집 제안 → 사용자 “좋아. 적용해보자.”
- [보존된 v119 LOCK](https://app.notion.com/p/4055072731a781b8a464f9ee47218575)
- [v119 전수 검토 원본](https://app.notion.com/p/4055072731a7814f8ffdd96299eecd58)
- v119 실행 파일과 잠금 대장 보존. v120 별도 실행 파일: `{build['output']}`.
- 적용 카탈로그: `Assets/_UDT3/Resources/Demo/LifeChoiceObservationsV2.json`.
- 해석 버전: `GAME_FREQUENCY_V2_20261027`. 과거 `LifeChoiceEvidenceV1.json` 218행은 역사 자료로 보존하고 신규 횟수 집계에는 사용하지 않는다.
- 기존 대사·선택지 원문을 바꾸거나 선택지를 추가하지 않았다. 별도 테스트 선택138개, 일반 활동 선택, 책 구매·기능 버튼·전투 명령·능력 사용은 생활 관찰 대상에 넣지 않았다. 기존 코어의 직접적인 Style 선택만 별도 출처로 합산한다.

## 횟수 규칙

1. 성향이 직접적인8개, 문맥 후보43개, 약한 후보29개 모두 선택하면 정확히1회다. `strong/contextual/weak`는 해석 근거 메타데이터이며 결과 가중치가 아니다.
2. 선택마다 주된 축 하나·성향 하나를 기록한다. 기존 NPC·축 상한2와 코어 가중치2는 엔딩 집계에서 제거했다.
3. 원자료는 반달·슬롯·장면·질문별 발생을 보존한다. 동일 발생의 재명령은 중복 기록하지 않는다. 다른 발생에서 같은 질문에 다시 답하면 원자료는 남기고, 결과에는 그 질문의 첫 답변만1회 반영한다.
4. 코어는 현재 `StyleState.Observations`에서 사건별1회로 센다. 과거 보관 관찰이나 직업·능력·전투 행동으로 중복 합산하지 않는다.
5. 강제 선택·알려진 선택지가1개인 상황은 제외한다. 제외 발생도 별도 표시하여 저장·재개 후 Active/Completed 복원으로 재유입되지 않게 했다. 자유롭게 답하는 온보딩 두 질문은 포함한다.
6. E/I, S/N, T/F, J/P의 각 횟수를 비교한다. 미관측과 동점은 `?`. 새 최소 표본 문턱이나 확률 표시는 도입하지 않았다. 직업 결과는 기존 책임 선택 기록을 그대로 사용한다.

| 축 | 카탈로그 태그 후보 수 |
| --- | --- |
| E / I | 4 / 5 |
| S / N | 22 / 11 |
| T / F | 8 / 6 |
| J / P | 16 / 8 |

위 숫자는 전체80옵션의 태그 분포이며 한 플레이에서 얻는 횟수나 실제 유저 비율이 아니다. 콘텐츠·노출에 따른 S/J 편향 가능성은 유지되는 게임적 해석의 한계다. 횟수를 성격 확률로 표현하지 않는다.

## 저장과 기존 세이브

- `RunState`에 선택 이력 `demoChoiceHistory`를 선택적으로 추가했다. 게임 저장 버전23은 유지하며 관찰 이력 자체는schema2다. 구형 JSON의 필드 누락/null/schema0 빈 객체를 허용하고 첫 새 기록 때schema2로 초기화한다.
- 새 자유 선택은 선택ID·의미상 질문ID·장면/노드·NPC·활동·반달/슬롯·콘텐츠 버전·실제로 제시된 대안·태그·출처·근거 강도·해석 버전을 저장한다.
- 기존 저장에서 확인되는 온보딩 태그, V1 태그, 일반 대화 Active/Completed의 선택은 V2 기준으로 재해석한다. 기존에 무득점이던 선택도 새 태그로 관찰될 수 있다. `legacy_reconstructed` 출처를 표시하며 과거 노출 대안이나 알 수 없는 시점은 만들어내지 않는다.
- `BuildSnapshot`은 원자료와 결과에 반영한 관찰을 구분하고, 조회만으로 세이브를 변경하지 않는다. 신규 기록은 일반 대화 선택 저장·온보딩 완료 저장에 함께 실린다.
- 잘못된 축/성향·근거·출처·발생ID 등 신규 이력 손상은 공식 저장·로드 검증에서 거부한다. 이번 작업은 게임 저장 내 수집이며 외부 서버 전송을 추가하지 않았다.

## 검증과 영향 범위

- 검증 클론: `D:/Temp/UDT3TrustQuestAudit_20261020`, Unity `6000.6.0f1`, batch edit-mode.
- `LifeFrequencyV120Audit.Execute`: {audit['passed']}묶음/{audit['assertions']}항목 통과. 모든80후보1회, 질문 중복·반복 원자료·동점, 같은NPC 독립질문, 코어1회, 실제 대안 복사, 공식JSON왕복, 기존 저장 복원, 강제 제외의 저장·Active/Completed 복원, 손상 이력 거부, 다른 상태 불변, 데모/정식 정책을 확인했다.
- 신규 raw자료가 없는 기존 저장은 가상 Save23 자료로 검증했다. 테스트가 실제 사용자 저장·PlayerPrefs를 읽거나 바꾸지 않았다.
- 실제 소스와 컴파일한 클론의 변경10파일 해시 일치. 기존 소스 {len(changed)}개만 의도적으로 변경했고 나머지{len(prior['files'])-len(changed)}개는 v119 기준과 같다. 활동 보상·기력·피로·친밀도·성장 규칙과 그림 원본{len(art['entries'])}개를 보존했다.
- v119 릴리스{len(oldmanifest['files'])}개 파일의 SHA-256이 잠금 대장과 일치한다.
- 빌드 `WindowsV120Build.Release`: Succeeded, 오류{build['errors']}·경고{build['warnings']}. 자동 검증은 API/자원/JSON 범위이며 실제 화면 클릭을 포함한 전체 데모 플레이 검수는 별도다.
- 증거: `D:/unity/project/UDT3/Review/life_frequency_v120_20261027/`의 `frequency_audit.json`, `build_report.json`, `completion_verification.json`, `source_hash.json`, `changes.diff`, `applied_choices.csv`, `build_manifest.json`.

## 적용한80선택 전문

아래의 관찰 횟수1은 해당 옵션을 자유롭게 선택했을 때의 값이다. 한 질문의 모든 옵션을 합산하지 않는다. 근거 강도는 가중치가 아니다.

'''
notes+=(out/'applied_choices_notion.txt').read_text(encoding='utf-8')
(out/'notion_implementation.txt').write_text(notes,encoding='utf-8')
(out/'README.txt').write_text('UDT3 v120 — MBTI choice frequency implementation\n'+build['output']+'\n'+
    f'Automatic audit: {audit["passed"]} cases / {audit["assertions"]} assertions PASS. Build: 0 errors / 0 warnings.\n'+
    'All80 life/onboarding choices count1; unique question first answer; current Core style also count1; ties/unobserved ?.\n'+
    'Existing confirmed choices reinterpreted with V2 and marked legacy_reconstructed. New occurrence metadata persists in optional Save23 ledger.\n'+
    'Owner rendered playthrough remains unverified. v119 release preserved.\n',encoding='utf-8')
print(json.dumps(receipt,ensure_ascii=False))
