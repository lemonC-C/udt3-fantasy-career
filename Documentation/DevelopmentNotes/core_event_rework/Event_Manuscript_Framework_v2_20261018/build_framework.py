from pathlib import Path
import json, hashlib, html, re

BASE = Path(__file__).resolve().parent
ROOT = BASE.parent

def load(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))

def save(name, data):
    (BASE / name).write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

LABELS = {
    'sourceCoreId':'기존 사건', 'existingRuntimeEventId':'기존 런타임 ID(참조)',
    'title':'제목', 'period':'시기', 'status':'상태', 'sourceIdentity':'원본 식별과 버전',
    'function':'사건 기능', 'designFunction':'사건의 변화', 'form':'경험 형식',
    'presentProblem':'눈앞의 문제', 'cast':'등장인물의 필요와 행동', 'casting':'등장인물과 인지',
    'knowledge':'아는 사실과 아직 모르는 것', 'roles':'맡을 일·방법·숙련',
    'proposedRoles':'G1 역할 후보와 산물', 'currentResult':'현재 성과',
    'lifeReturn':'다음 생활 반환', 'nextLifeReturnSource':'G1 후속 반환 근거',
    'presentation':'나레이션·대사·그림', 'removeDuplicates':'줄일 중복',
    'sources':'출처', 'sourceEvidence':'상세 출처', 'openQuestions':'남은 결정',
    'rewriteKinds':'수정 종류', 'diagnosticBoundary':'직업·성향 기록 경계',
    'originalPerformanceRecovery':'최초 승인 수행·산물 회수 대조',
    'G1NonScoringChoice':'분류하지 않는 서사 선택', 'writingStatus':'집필 상태',
    'sourcePdfPhysicalPages':'후속 PDF 물리 쪽 범위',
    'editorialProposal':'이번 집필 연결 후보',
    'authorization':'작업 승인 범위', 'targetExperience':'목표 경험',
    'writingOrder':'집필 순서', 'sceneContract':'장면 작성 기준',
    'decisionContract':'책임·방법·능력 연결 기준',
    'presentationContract':'표시와 시각 자료 기준', 'rewardContract':'성과와 보상 기준',
    'characterContract':'인물 기준', 'futureEventBoundary':'생활 이벤트와의 경계',
    'writerReviewQuestions':'본문 검토 질문', 'validationBoundary':'검사 범위',
    'responsibility':'1차 책임', 'method':'2차 방법', 'abilityBasic':'3차 능력 활용',
    'abilityDeep':'4차 심화 활용',
    'startingState':'처음 보이는 상태', 'actorNeeds':'인물별 필요와 이미 하는 일',
    'playerPriorKnowledge':'플레이어의 사전 인지', 'requiredDisclosure':'공통 필수 공개',
    'choiceConnection':'책임·방법·능력의 연결', 'stateSequence':'실제 상태 변화',
    'completionAndReturn':'현재 완료와 다음 생활 반환', 'visualMaterials':'시각 자료 요구',
    'trimDuplicates':'줄일 반복', 'openDecisions':'집필 전후의 남은 결정',
    'changeKinds':'유지·수정·삭제·회수의 구분', 'abilityChangeBoundary':'능력 단계 변경의 경계',
    'requiredEvidenceSpecification':'C11 최소 원자료 요구', 'independentWitnessContract':'독립 증언 보존 기준',
    'actor':'인물', 'name':'이름', 'need':'현재 필요', 'alreadyDoing':'이미 하는 일',
    'canKnow':'알 수 있는 것', 'cannotKnow':'알 수 없는 것', 'knowledgeBoundary':'인지 범위',
    'castingStatus':'등장 배치 상태', 'canonNeedOrWant':'근거 있는 필요·욕구',
    'sourceActorLabel':'기존 출처 인물 표기', 'jobScoring':'직업 기록',
    'styleObservation':'성향 관찰', 'axisProposal':'성향 축 설계',
    'order':'순서', 'deliverable':'산출물', 'doneWhen':'완료 기준',
    'progressTreatment':'진척 반영', 'check':'검수 항목', 'decision':'판단',
    'event':'관련 사건', 'needed':'필요한 후속', 'nextConcreteWritingInput':'다음 전문 집필 입력',
    'rootEditorialChecks':'통합 편집 검수', 'openEditorialDependencies':'남은 집필 의존사항'
}

def keylabel(k):
    return LABELS.get(k, k)

def render(value, depth=2):
    if isinstance(value, dict):
        out=[]
        for k,v in value.items():
            if isinstance(v,(dict,list)):
                out.append('#'*min(depth,4)+' '+keylabel(k))
                out.append(render(v,depth+1))
            else:
                out.append('**'+keylabel(k)+'**: '+scalar(v))
        return '\n\n'.join(out)
    if isinstance(value,list):
        out=[]
        for i,v in enumerate(value):
            if isinstance(v,dict):
                out.append('### '+str(i+1))
                out.append(render(v,depth+1))
            elif isinstance(v,list):
                out.append(render(v,depth+1))
            else:
                out.append('- '+scalar(v))
        return '\n\n'.join(out)
    return scalar(value)

def scalar(v):
    if v is True:return 'true'
    if v is False:return 'false'
    if v is None:return '미정'
    return str(v)

def eid(e):
    s=e.get('sourceCoreId') or e.get('eventId') or e.get('id')
    if not s:
        s=e.get('sourceIdentity',{}).get('sourceCoreId') or e.get('sourceIdentity',{}).get('eventId')
    return s

def event_title(e):
    si=e.get('sourceIdentity',{})
    return e.get('title') or si.get('title') or si.get('sourceTitle') or ''

def event_period(e):
    return e.get('period') or e.get('sourceIdentity',{}).get('period') or ''

parts=[load(BASE/'events_c01_c08.json'),load(BASE/'events_c09_c18.json')]
events=[e for p in parts for e in p['events']]
ids=[eid(e) for e in events]
assert ids==['C%02d'%i for i in range(1,19)], ids
contract=load(BASE/'writing_contract.json')
overview=load(BASE/'editorial_overview.json')
framework={
    'schemaVersion':2,'date':'2026-10-18',
    'status':'MANUSCRIPT_FRAMEWORK_REVIEW_NOT_RUNTIME_APPLIED',
    'scope':'18사건 기능·인물 필요·1~4차 선택-수행-성과·생활 반환의 집필용 연결표',
    'authorization':contract['authorization'],
    'workingContract':contract,
    'editorialOverview':overview,
    'sourcePartMetadata':[{k:v for k,v in p.items() if k!='events'} for p in parts],
    'events':events,
    'newRuntimeStableIds':[],
    'newRewardAmounts':[],
    'progressImpact':0,
    'progress':{'WF02':55,'WF03':40,'overallProduction':34,'overallApproval':22},
    'verificationBoundary':'내부 편집 검사. 전문 완성·실제 플레이·정상 육성·재미·심리 측정 타당성·사용자 제작물 승인은 별도.'
}
save('event_manuscript_framework_v2_REVIEW.json',framework)

opening='''집필 작업 시작 · 코어이벤트 C01~C18 사건·선택·성과 연결표 v2
2026-10-18 / REVIEW / 신규 Unity 적용 없음

이번 사용자 지시는 앞선 종합 검토의 권장 순서로 원고 개편에 집중하라는 실행 승인이다. 이 문서는 첫 산출물인 18개 사건의 집필 연결표다. 새 전문 대사 18편의 완성이 아니며 세부 후보를 자동 승인하지 않는다.

현재 원고 WF02 55% · 구현 WF03 40% · 전체 개편 제작34% · 제작물 승인22%. 이번 기준표는 기존 설계의 구체화여서 신규 배점0이다. 게임 전체 또는 데모 완성률을 뜻하지 않는다.

현재 C01 원고와 C08 검토본에서 유효한 성과는 재사용한다. 최초 확정본의 수행과 산물도 회수하되 G1의 개편 역할에 맞는지 다시 대조한다. 같은 사건의 다른 버전 문장을 혼합해 새 승인본으로 만들지 않는다.
'''

main_sections=[]
for entry in overview['eventOverview']:
    main_sections.append('## '+entry['id']+' · '+entry['title']+' / '+entry['period']+'\n\n'+entry['experience']+'\n\n'+entry['writingPriority'])

contract_text=render({k:v for k,v in contract.items() if k not in ['schemaVersion','date','status']},2)
event_texts=[]
for e in events:
    event_texts.append('# '+eid(e)+' · '+event_title(e)+'\n\n'+render(e,2))
full='\n\n'.join([opening,'# 18개 사건 한눈에 보기','\n\n'.join(main_sections),'# 공통 집필 기준',contract_text,'# 전체 상세 연결표','\n\n'.join(event_texts)])
(BASE/'코어원고_18사건_집필연결표_v2_20261018.txt').write_text(full+'\n',encoding='utf-8')

yeargroups={'Y1':range(1,5),'Y2':range(5,9),'Y3':range(9,13),'Y4':range(13,17),'Y5':range(17,19)}
payloads=[]
for year,nums in yeargroups.items():
    indexes=[i-1 for i in nums]
    content='**REVIEW · 집필 연결 후보 / 전문 대사·Unity 적용 완료 아님.**\n\n'+\
        '공통 기준과 버전 관계는 상위 연결표를 따른다. 기존 영구 ID는 출처 참조이며 새 등록이 아니다. 각 사건의 실제 공개·기본 성과·숙련·후속 인지 조건을 함께 읽는다.\n\n'+\
        '\n\n'.join(event_texts[i] for i in indexes)
    name=f'notion_{year}_content.txt'
    (BASE/name).write_text(content,encoding='utf-8')
    payloads.append({'year':year,'title':f'집필 연결표 · {year} / C{min(nums):02d}–C{max(nums):02d} · 현장·인물·선택·성과·반환', 'contentFile':name,'characters':len(content)})
save('notion_child_payloads.json',payloads)

table=['<table header-row="true">','<tr>','<td>사건</td>','<td>플레이 경험과 바뀐 상태</td>','<td>집필 우선점</td>','</tr>']
for e in overview['eventOverview']:
    table+=['<tr>','<td>'+html.escape(e['id']+' '+e['title'])+'</td>','<td>'+html.escape(e['experience'])+'</td>','<td>'+html.escape(e['writingPriority'])+'</td>','</tr>']
table+=['</table>']
main='''## 이번 작업의 결과와 상태
**18/18 사건의 집필용 연결표를 작성했다. REVIEW이며 새 대사 전문이나 Unity 적용 완료가 아니다.**
사용자의 “권장 순서대로 코어이벤트 원고 개편과 수정에 전념” 지시를 받아 원고 작업을 실행한다. 지금은 사건마다 무엇을 보고, 무엇을 맡고, 실제로 무엇을 바꾸며, 다음 생활에서 무엇을 기억할지 연결했다.
**진척: 원고 WF02 55% · 구현 WF03 40% · 코어 개편 제작34% · 제작물 승인22%.** 이미 반영한 설계의 집필 구체화는 중복 배점을 추가하지 않는다. 이 수치는 게임 전체·데모 완성률이 아니다.

## 이전 버전과 이번 표의 관계
최초 확정본206쪽과 후속 통합본168쪽을 근거로 삼되 현재 C01 직접 2단계 원고와 C08 REVIEW의 유효한 개선을 보존한다. 이전 산물·요구치는 출처이고 새 역할로의 재사용은 별도 대조한다. 사건 제목·캐스트·원인·수치의 차이는 후보/미정으로 표시한다.
G1 전체 설계와 C01 v1 원고의 기존 승인, 이번 집필 실행, 새 개정 전문 문구 승인, 실제 구현 검증을 구별한다. C08 전문을 이번 “진행”만으로 일괄 승인하지 않는다.

## 18개 사건의 서로 다른 역할
'''+ '\n'.join(table)+'\n\n## 실제 집필 순서\n\n'+render(contract['writingOrder'],3)+'\n\n## 집필 공통 기준\n\n'+contract_text+'\n\n## 통합 편집 검수와 남은 결정\n\n'+render({k:v for k,v in overview.items() if k!='eventOverview'},3)+'''

## 근거 문서
앞선 종합 검토: <mention-page url="https://app.notion.com/p/3fd5072731a78186bfa0f8f7e827f2f7"/>
G1 승인 설계: <mention-page url="https://app.notion.com/p/3fc5072731a78106aba2d2d370b3d321"/>
현재 C01: <mention-page url="https://app.notion.com/p/3fd5072731a781a9adefd5777401094f"/>
현재 C08 REVIEW: <mention-page url="https://app.notion.com/p/3fd5072731a781c99c6be95fbe71dca8"/>
세부 출처와 PDF 물리 쪽은 연도별 하위표 및 로컬 JSON에 보존한다. 현재 전문 원고 페이지는 이전 기록으로 이동하거나 덮어쓰지 않는다.

## 전체 상세 연결표
아래 연도별 하위 페이지에 생략하지 않은 연결표를 보존한다. 요약만 읽고 능력 사용 조건이나 인물 인지 조건을 확정하지 않는다.
'''
(BASE/'notion_main_content.txt').write_text(main,encoding='utf-8')

print(json.dumps({'events':len(events),'fullTextCharacters':len(full),'mainNotionCharacters':len(main),'yearPages':payloads},ensure_ascii=False,indent=2))
