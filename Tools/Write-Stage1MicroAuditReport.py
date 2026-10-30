"""Produce exact source excerpts and a measured connection inventory; no runtime PASS inference."""
import collections
import json
import re
import sys
from pathlib import Path
sys.stdout.reconfigure(encoding='utf-8')
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Tools/LifeCompletion_20261004'
res=ROOT/'Assets/_UDT3/Resources'
catalog=json.loads((res/'DialogueRehearsal/GaiusCatalog.json').read_text(encoding='utf-8-sig'))
all_catalog=json.loads((res/'ManuscriptReview/NpcCatalog.json').read_text(encoding='utf-8-sig'))
runtime=[]
for folder in ['RoutineDialogues','RoutineSituationTests','Npc13SituationTests','Stage1RoutineTests','Stage1MemoryTests','Stage1EntryTests','Stage1MicroTests']:
    for p in (res/folder).glob('*.json'):
        d=json.loads(p.read_text(encoding='utf-8-sig'));runtime.append(d)
ids={d['sceneId'] for d in runtime}
pending=[s for s in catalog['scenes'] if s['sceneId']not in ids]
data=dict(authoringCatalogTotal=len(all_catalog['scenes']),runtimeSceneDefinitions=len(runtime),
    runtimeByNpc=dict(collections.Counter(d['npcId'] for d in runtime)),
    gaiusAuthoringScenes=len(catalog['scenes']),gaiusPendingScenes=[dict(sceneId=s['sceneId'],title=s['title'],group=s['group'],conditions=s['conditions'])for s in pending],
    sourceByNpc=dict(collections.Counter(s['npc']for s in all_catalog['scenes'])),
    currentScope='Data connection inventory including explicit test catalogs; not natural progression or Unity verification')
(OUT/'stage1-micro-inventory.json').write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
parts=['''# Stage1 Micro 원문·조건·구현 검수 — 2026-10-04

상태: 원문/ID 대조와 구현 파일 작성 완료. Unity 기반/Play 실행은 부모 에이전트의 단일 격리 프로젝트에서 수행한다. 이 보고만으로 실행 PASS를 주장하지 않는다.

## 승인 근거와 핵심 판정

- Notion [가이오 승인 기록 v1.6 LOCKED](https://app.notion.com/p/3e35072731a781478f8ecc7320bbd117): Micro01~08의 대사·선택·연출·조건 승인. 정확한 수치·빈도·장기 재사용 간격·자연 관계 승급은 미정.
- 승인 원본 `Tools/GaiusApprovedSources/Gaius_Micro_Visit_8_Dialogue_v1_0_LOCKED.txt` SHA256 `f6b2b3afb49a2ff9cae3d10dd2be4fe39e37b541eaf596d5d8db99624b564d7e`와 Notion 식별값 일치. 본문에 보존된 과거 CANDIDATE 문구는 승인 표지보다 우선하지 않는다.
- 기존 `Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json` OWNER_APPROVED 대장에 신규 연결3장면/3노드 총6ID가 이미 있다. 새 영구 ID 없음.
- 같은 반달의 두 번째 실제 대화 가능한 방문에만 사용한다. 첫 방문·세 번째 이후·부재/급한업무·미입력 상황에서는 실행하지 않는다. 두 번째 방문을 같은 날 두 번째로 단정하지 않는다.
- Micro03/04/06은 Stage1 이상. 기존01/02 기본형은 Stage0 이상. 기존 generic의 정확 단계 비교만으로는 상위 단계에서 잘못 차단되므로 명시된 `allowHigherStages` 데이터에만 범위를 허용했다. 기존 다른 대화의 정확 단계 조건은 보존했다.
- 추가 XP/Gold/피로 회복/친밀도/Trust/직업/Style 보상 없음. 기존 방문 활동 정산을 유지한다. Micro 때문에 새로운 친밀도 0 정책을 선언한 것이 아니라 현재 미확정 정산을 추가하지 않은 것이다.
- 새 RunState 저장 필드 없음. 현재 SaveVersion13 유지. 기존 상황/대사 커서/완료 이력 저장 구조를 그대로 사용한다.

## 최소 구현과 공통 구조

- 신규 데이터 `Assets/_UDT3/Resources/Stage1MicroTests/GaiusMicro03.json`, `04`, `06`: 선택 없는 종료 노드1개, 총22대사/연출 줄.
- `Build-GaiusStage1MicroTest.py`: 승인 hash, 카탈로그의 정확 행/화자/텍스트, 대장 ID 검증. 데이터 생성 후 원문 전문도 별도 보존.
- `RoutineDialogueDefinition.SupportsStage`: 기본은 정확한 Stage, `allowHigherStages=true`일 때만 최소 Stage부터3까지. `RoutineDialogueSession`의 시작/복원과 `RoutineVisitFacts` 후보필터 모두 같은 판단을 사용한다.
- 신규 `HalfMonthPlanPlayTest.Stage1Micro.cs`는 별도 테스트 설정 필드만 가진다. 공통 Runtime에는 가이오 이름/번호별 분기 없음.
- 전용 메뉴: **UDT3 → Play Tests → 가이오 Stage1 짧은 방문 테스트 실행 (별도 상황 설정)**. `Stage1MicroPlayTest.unity`, `stage1_micro_slot0.json`. 기존 Owner 저장을 초기화하지 않는다.
- 새 전용 저장만 Stage1/첫일반방문/정규방문을 명시적으로 준비한 fixture로 시작한다. 생활의 자연 관계승급 또는 실제 NPC 업무 생성으로 해석하지 않는다.
- 첫 반달 실제 테스트 상황 선택에서는 Micro01/02/03/04/06 다섯 후보. 선택은 상황을 시험하는 개발 UI이며 실제 날씨/업무 정보가 아니다. 처음3신규 장면을 진행한 뒤 다시 마구간2회를 편성하면 기존 Stage1 B/C 정규→Micro로 확인할 수 있다.

## 검증 실행 연결

1. `UDT3.EditorTools.Stage1MicroAudit.Execute`: 신규03/04/06 각Stage1/2/3 + 기본01/02 각Stage0/1/2/3, 총17경로. 모든 줄/완료에서 예상139회 디스크 복원, 범위 조건/후보필터/같은활동 중복/직전동일장면/첫·셋째 방문 차단/세계조건 필수/효과 불변 확인.
2. `UDT3.EditorTools.Stage1MicroPlayModeAudit.Execute`: 신규3장면, 화면1100×799·800×480, 상황/중앙지문/마지막줄 총12캡처 예정. 실제Play 재시작3회, 저장 실패3회 및 재시도, 원문 렌더링/발화자 이미지/달력복귀3회 확인.
3. 기존 Micro01/02·정확Stage B/C·전체Npc 자동선정·Core/생활 회귀는 부모의 최종 통합검사 범위.

## 확정된 조건별 원문 전문
''']
for number in ['03','04','06']:
    s=next(s for s in catalog['scenes']if s['sceneId']=='DLG_COACHMAN_MICRO_'+number)
    n=s['takes'][0]['nodes'][0]
    parts.append(f"\n### Micro{number} 《{s['title']}》\n\n장면ID `{s['sceneId']}` / 노드ID `{n['id']}` / Choice 없음.\n\n```text\n{s['conditions']}\n```\n\n")
    parts.append('```text\n'+'\n'.join(row['speaker']+' | '+row['text']for row in n['lines'])+'\n```\n')
parts.append('''
## 전체 승인 원고와 남은 연결의 구분

카탈로그 전체686원고 단위는 원문 복원/읽기용 집계다. 자동 세계 진행 완료 수가 아니다. 이번 신규3개를 포함한 실행 정의는95개(기존92+3), 업무도입12개와 CTX3 표시인사12개는 별도다. 자연 관계승급·전체상황 자동공급·13인상위단계 완성을 뜻하지 않는다.

### 가이오

총43원고 장면 중 현재16개 실행 정의, 아래27개 미연결. 별도 take의 가까운관계 대체인사/반복형은 장면수에 중복 집계하지 않는다. 현재 Stage1 진입1+Routine A3+B/C2 총6장면은 명시적 별도 테스트에 연결되었다.

| 그룹 | 미연결 장면 수 | 다음 조건 |
|---|---:|---|
| Stage2 | 4 | 실제 최초Trust와 관계문턱, 실제 사건/초대 참여 연결 |
| Stage3/Personal | 4 | 관계/Promise/Trust 및 실제 공유 과거 근거 |
| 친밀 Cameo | 6 | 실제 활동·위치·수치·비용·발생빈도 계약 |
| Micro05/07/08 | 3 | Stage2+, 물/저녁 실제 상황;08의 잦은방문 정확 문턱/재사용 빈도 미정 |
| Trust Optional/Personal | 2 | 실제 수락·시간비용·현장진행·신뢰 근거 계약 |
| Memory Callback | 8 | 실제 Core/생활 선택 및 NPC 지식 범위. Core 책임/MBTI 수정 보류와 교차됨 |

Micro01 Stage2 가까운사이 변형은 이전 같은자리 경험이 필요하므로 기본형과 무조건 합치지 않는다. Micro05 Stage3 마지막말과08재생용인사도 각기 조건을 따라야 한다.

### 나머지12명

원문 총643단위. 첫방문12·Stage0정규48·Stage0 Micro19=79개 실행 정의가 있으며 업무도입12·CTX3인사12가 별도 연결되었다. 원문 중 미연결 상위/부가 범위는 다음과 같다. 아래 수치는 원고 단위 수이며 모두 즉시 자동 실행 가능하다는 뜻이 아니다.

| 범위 | 원고 단위 | 판단 |
|---|---:|---|
| Stage1 진입/정규 | 50 | 승인 문안 존재. 실제 이름/선행선택/상황을 장면별 연결해야 함 |
| Stage2 진입/정규 | 48 | 최초Trust·문턱과 장면조건 확인 필요 |
| Stage3 진입/정규 및 Personal | 48 | 상위 관계·개인사 경험/약속 조건 확인 필요 |
| 나머지 Micro | 77 | 관계/상황/이력 전제별 분리 필요 |
| 친밀 Cameo | 72 | 실제 활동/수치/비용 및 중복방지 계약 필요 |
| Memory Callback | 96 | 실제 이전 선택과 지식범위, Core 보류 영향 검사 |
| Optional/Personal 사건 | 24 | 의뢰 수락·시간비용·진행·보상 계약 필요 |
| Training 원고 | 48 | 배우기 콘텐츠와 Stage2/Trust/비용 연결 필요 |
| 계절 원고 | 48 | 실제 달력 계절과 상황 조건 확인 필요 |
| Service 원고 | 12 | 서비스 UI와 대화 분리, 무조건 발화 금지 |
| 바룩·루디아 책제안/확인 | 4 | 실제 책 구매/가격/영구소유 정산 연결 필요 |
| 이드로 필수온보딩 | 1 | 기존 첫 일반방문과 별개 |
| CTX1 부재원고 | 12 | 현재 부재 비용·시스템안내와 승인원고 연출 연결 구분 |

### Canon Handoff Gap

[현행17-3](https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a)는 정확 Familiarity 점수/단계 임계치가 미정임을 명시한다. Stage1→2는 Familiarity+최소1Trust, Stage2→3은 복수Trust 또는 지정 Personal/Promise 조건이다. `NAME_KNOWN=Stage1 이상`은 기호 해석이지 수치 문턱이 아니다.

가이오 승인기록의2026-09-30 현재 지시는 **C01 완료만으로 첫Trust/Stage2 지급 금지**, 별도 최초신뢰경로와 정확문턱 미정이다. 전체 개발 권한 위임을 대사·세계사실·수치의 임의 확정으로 확대하지 않는다. 현재 C01~C18 직업책임/MBTI방법 선택과 그 종속 분기는 보류한다.

## 근거 파일

- `stage1-micro-source-validation.json`:22문장/기존ID6개 정확 행 대조.
- `stage1-micro-inventory.json`:원고/실행 정의 및 가이오 잔여27장면의 실제 조건.
- `stage1-micro-notion-evidence.json`:승인/관계/방문동기 Notion 재조회 본문.
- `Gaius-Micro-Approved-Full-Source.txt`:승인 표지와 Micro01~08 조건/대사/선택/제작메모 **전문**. 원본은 변경하지 않았다.
''')
(OUT/'stage1-micro-audit.md').write_text(''.join(parts),encoding='utf-8')
print('Audit report and inventory written; runtime execution remains separately verifiable.')
