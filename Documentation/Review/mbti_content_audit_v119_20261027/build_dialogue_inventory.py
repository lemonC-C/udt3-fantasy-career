from pathlib import Path
from collections import Counter,defaultdict
import json,re,hashlib,csv

root=Path('D:/unity/project/UDT3/UDT3')
res=root/'Assets/_UDT3/Resources'
out=Path(__file__).resolve().parent
catalog=(root/'Assets/_UDT3/Scripts/Core/RoutineDialogueProductionCatalog.cs').read_text(encoding='utf-8-sig')
production_paths=set(re.findall(r'new Entry\("[^"]+", "([^"]+)"',catalog))
old=json.loads((res/'Demo/LifeChoiceEvidenceV1.json').read_text(encoding='utf-8-sig'))
existing={r['choiceId']:r for r in old['entries']}
# All ratings below are a review draft for game flavour; no game files or score rules are written.
ratings={}
def group(prefix,rows):
    for suffix,side,weight,candidate,reason in rows:
        ratings[prefix+suffix]=(side,weight,candidate,reason)

group('CH_SCRIBE_FIRST_VISIT_',[
 ('RECORDS','',0,'N','기록의 범위를 묻는 폭넓은 호기심. 내용 문의라 N 판정 근거는 약하다.'),
 ('FIND_RECORDS','J',.5,'J','무엇부터 말할지 순서를 확인하는 정보 접근을 게임상 J 약신호로 해석할 수 있다.'),
 ('READ_NOTICE','S',.5,'S','추상 설명보다 안내문을 직접 살펴보려는 초점을 게임상 S로 해석한다.')])
group('CH_GUARD_FIRST_VISIT_',[
 ('SIGN','',0,'J','안내판 운영 조건을 묻지만 규칙 선호를 직접 표현하지는 않는다.'),
 ('REPORT','',0,'J','보고 절차의 확인은 가능하지만 안전 규칙을 누구나 물을 수 있다.'),
 ('PASSING','',0,'I','대화를 길게 하지 않겠다는 약한 후보. 단순 이동 목적·시간 제약과 구별되지 않는다.')])
group('CH_HUNTER_FIRST_VISIT_',[
 ('OUTSIDE','',0,'N','바깥 소식에 관심을 둘 수 있지만 단순 안부에 가까워 약후보만 둔다.'),
 ('WORK','',0,'T','업무의 내용을 묻는 실용적 초점으로 해석할 수 있으나 사고 판단 선호는 드러나지 않는다.'),
 ('WATCH_MAINTENANCE','S',.5,'S','실제 손질을 관찰하려는 직접 경험 초점이다.')])
group('CH_COACHMAN_FIRST_VISIT_',[
 ('TALK','E',1,'E','다른 용무보다 대화 자체를 위해 방문한다는 명시적 사회 접근 선택이다.'),
 ('WORK','S',.5,'S','수레가 멈춘 동안의 구체적 작업 과정에 초점을 둔다.'),
 ('HORSE','S',.5,'S','말을 직접 구경하는 경험을 선택한다. 혼자 보기라는 표현은 없어 I로는 단정하지 않는다.')])
group('CH_BLACKSMITH_FIRST_VISIT_',[
 ('SMALL_PARTS','S',.5,'S','눈앞의 작은 부품이라는 세부 관찰에 초점을 둔다.'),
 ('REPAIR','J',.5,'J','수리를 시작하기 전 필요한 절차를 먼저 확인하는 게임상 J 약신호다.'),
 ('WATCH_WORK','S',.5,'S','설명보다 실제 작업을 구경하는 직접 경험을 선택한다.')])
group('CH_CHIEF_FIRST_VISIT_',[
 ('VILLAGE_WORK','',0,'S','주민의 현재 활동을 관찰한 말이지만 성향을 비교할 근거는 약하다.'),
 ('CHIEF_WORK','',0,'T','역할과 업무에 대한 관심은 가능하지만 T/F 판단 기준을 직접 고르지는 않는다.'),
 ('LOOKING_AROUND','P',.5,'P','아직 답을 고정하지 않고 여러 곳을 둘러보는 개방적 탐색을 표현한다.')])
group('CH_STOREKEEPER_FIRST_VISIT_',[
 ('ASK_SUPPLIES','',0,'J','필요 물건의 문의 절차를 묻는다. 거래 목적의 영향이 크므로 약후보다.'),
 ('LOOK_AROUND','P',.5,'P','당장 목표를 정하기보다 둘러보며 가능성을 열어 두는 방식이다.'),
 ('LABELS','S',.5,'S','눈앞 상자의 표시라는 구체적인 세부 정보에 주목한다.')])
group('CH_MERCHANT_FIRST_VISIT_',[
 ('LOCAL_CLOTH','S',.5,'S','실제 물건의 제작 출처를 확인하는 구체적 사실 초점이다.'),
 ('BROWSE','P',.5,'P','구매 대상을 정하지 않은 채 둘러보겠다는 유연한 탐색이다.'),
 ('REQUEST_ITEM','N',.5,'N','현재 보이는 물건을 넘어 없는 물건의 가능성을 묻는 게임상 N 약신호다. 구매 필요라는 교란이 크다.')])
group('CH_INNKEEPER_FIRST_VISIT_',[
 ('MEAL','',0,'S','식사 가능 여부는 거래·생활 필요라 성향 득점에는 쓰지 않는 편이 좋다.'),
 ('SEAT','',0,'I','잠깐 쉬려는 행동은 약한 I 후보지만 혼자 쉬기인지·피로 때문인지 알 수 없다.'),
 ('TRAVELERS','E',.5,'E','머무는 사람들에 대한 사회적 관심을 드러낸다. 외향적 에너지와 같지는 않아 약하게 둔다.')])
group('CH_HERBALIST_FIRST_VISIT_',[
 ('TALK','E',1,'E','도구·물품 용무보다 사람과 이야기하러 왔다고 명시한다.'),
 ('FRESH_HERBS','S',.5,'S','현재 약초의 상태·채집 시점 같은 구체적 사실에 초점을 둔다.'),
 ('LOOK_AROUND','P',.5,'P','특정 용무 없이 열린 방식으로 구경한다. S 후보도 가능하나 한 축만 작게 둔다.')])
group('CH_MUSICIAN_FIRST_VISIT_',[
 ('SONG','',0,'N','곡의 의미나 배경에 대한 관심으로 읽을 수 있으나 제목 문의일 수도 있다.'),
 ('LISTEN','S',.5,'S','설명보다 지금 들리는 음악의 직접 경험을 더 택한다. 듣기만 한다고 I는 아니다.'),
 ('STRINGS','S',.5,'S','현별 음색 차이라는 감각적 세부에 주목한다.')])
group('CH_TAILOR_FIRST_VISIT_',[
 ('BAG_REPAIR','',0,'J','당장 필요한 수선 서비스 문의는 성격보다 필요에 좌우된다.'),
 ('WATCH_WORK','S',.5,'S','만드는 실제 과정을 관찰하겠다는 직접 경험 초점이다.'),
 ('ALTERATION','J',.5,'J','오기 전에 고칠 곳을 정해야 하는지 확인하는 사전 준비 초점이다.')])
group('CH_INSTRUCTOR_FIRST_VISIT_',[
 ('LESSONS','',0,'N','배울 수 있는 범위를 넓게 묻지만 단순 콘텐츠 확인과 구별하기 어렵다.'),
 ('WATCH','S',.5,'S','직접 배우기 전 현장을 구경하는 관찰형 접근이다.'),
 ('ASK_TRAINING','J',.5,'J','연습을 시작하기 전 절차를 확인한다. 게임상 J 약신호이며 의무 예절의 영향이 있다.')])

group('CH_BLACKSMITH_STAGE0_ROUTINE_A_OPTION_',[
 ('01','',0,'N','오래 쓴 흔적의 이야기를 떠올리는 후보지만 단순 미감일 수 있다.'),
 ('02','S',.5,'S','손에 맞는 도구라는 신체적·구체적 사용감에 초점을 둔다.'),
 ('03','',0,'T','수리 방식·작동 과정 관심을 T 후보로 읽을 수 있으나 모든 기술 질문이 T는 아니다.')])
group('CH_CHIEF_STAGE0_ROUTINE_A_OPTION_',[
 ('01','N',1,'N','개별 사람보다 마을 전체의 상호 연결 패턴을 포착한다.'),
 ('02','',0,'P','답을 아직 정하지 않았다는 말은 P 후보지만 자기 불확실성과 구별되지 않는다.'),
 ('03','N',.5,'N','둘러볼수록 질문과 가능성이 넓어졌다는 탐색적 초점이다.')])
group('CH_GUARD_STAGE0_ROUTINE_A_OPTION_',[
 ('01','',0,'F','무사함을 다행으로 여기는 반응은 보편적이므로 F를 강하게 주지 않는다.'),
 ('02','',0,'J','일정의 규칙성을 묻는 후보지만 본인의 계획 선호를 말한 것은 아니다.'),
 ('03','',0,'S','소요 시간의 구체 정보 문의지만 성향 비교의 근거는 약하다.')])
group('CH_HERBALIST_STAGE0_ROUTINE_A_OPTION_',[
 ('01','S',.5,'S','눈으로 비교한 비슷함이라는 감각 정보에 반응한다.'),
 ('02','T',.5,'T','분리해야 하는 이유·원리를 묻는 접근을 게임상 논리 초점으로 작게 분류한다.'),
 ('03','S',.5,'S','향으로 구분하는 감각적 확인 방식에 관심을 둔다.')])
group('CH_HUNTER_STAGE0_ROUTINE_B_OPTION_',[
 ('01','S',.5,'S','추측보다 현장을 직접 확인하는 방식을 묻는다.'),
 ('02','T',.5,'T','소리만으로 판단할 때의 증거 한계를 확인하는 분석적 초점이다.'),
 ('03','',0,'J','들은 시점을 기준으로 정리하는 후보지만 J/P 생활 구조 선호와는 거리가 있다.')])
group('CH_INNKEEPER_STAGE0_ROUTINE_A_OPTION_',[
 ('01','F',.5,'F','배치 자체보다 그릇을 옮기는 사람의 편의를 먼저 짚는 관점이다.'),
 ('02','',0,'P','배치 변경의 유연성에 대한 관심 후보지만 상대의 운영을 묻는 데 그친다.'),
 ('03','',0,'I','작은 자리를 선호할 가능성은 있으나 조용함·독립성을 명시하지는 않는다.')])
group('CH_INSTRUCTOR_STAGE0_ROUTINE_A_OPTION_',[
 ('01','S',.5,'S','눈에 보이는 작은 표식을 통한 구체적 도움을 짚는다.'),
 ('02','J',.5,'J','공통 위치·규칙의 적용을 먼저 확인하는 게임상 구조 초점이다.'),
 ('03','',0,'F','준비하는 사람의 수고에 대한 관심 후보지만 단순 업무 질문일 수 있다.')])
group('CH_MERCHANT_STAGE0_ROUTINE_A_OPTION_',[
 ('01','S',.5,'S','현재 보이는 진열의 시각적 변화를 언급한다.'),
 ('02','T',.5,'T','묶음 구성과 가격이 달라지는 원리를 묻는 분석적 초점이다.'),
 ('03','',0,'J','가격표 작성·정리 방식에 대한 관심은 약한 J 후보에 머문다.')])
group('CH_MUSICIAN_STAGE0_ROUTINE_A_OPTION_',[
 ('01','P',.5,'P','이름과 분류가 정해지지 않아도 경험을 즐기는 개방적 태도다.'),
 ('02','N',.5,'N','박자가 떠오른 계기·영감에 주목하는 가능성 중심의 질문이다.'),
 ('03','I',1,'I','적극 대화 대신 지금은 조용히 듣겠다는 명시적 수용 선택이다.')])
group('CH_SCRIBE_STAGE0_ROUTINE_A_OPTION_',[
 ('01','J',.5,'J','나중의 검색을 위해 정리하는 효용을 먼저 짚는다.'),
 ('02','T',.5,'T','날짜라는 근거가 없을 때의 처리 기준을 묻는 분석적 초점이다.'),
 ('03','J',.5,'J','오늘 관찰을 바로 한 줄 기록하겠다는 정리 행동을 택한다.')])
group('CH_STOREKEEPER_STAGE0_ROUTINE_A_OPTION_',[
 ('01','N',.5,'N','빈칸도 역할이 있다는 보이지 않는 기능·관계에 주목한다.'),
 ('02','J',.5,'J','들어오는 시간과 계획 정보의 정리를 확인한다.'),
 ('03','J',1,'J','정리된 상태를 보고 마음이 편해진다고 직접 표현한다.')])
group('CH_TAILOR_STAGE0_ROUTINE_A_OPTION_',[
 ('01','F',1,'F','물건의 성능보다 소유자에게 갖는 개인적 의미를 먼저 짚는다.'),
 ('02','F',.5,'F','수선 대상자의 남기고 싶은 의사를 확인하는 가치 존중 초점이다.'),
 ('03','',0,'F','예쁘다는 미감은 감정 판단 선호와 동일하지 않아 약후보만 둔다.')])

onboard={
 'DEMO_CHIEF_FIRST_1':('',0,'N','다섯 해 뒤의 원정을 상상하는 미래 가능성 태그는 가능하지만 단순 목표 선언이라 강한 성향 근거는 아니다.'),
 'DEMO_CHIEF_FIRST_2':('',0,'P','아직 답을 고정하지 않았다는 약한 후보. 자기 불확실성·초심자의 정보 부족을 P로 확정하지 않는다.'),
 'DEMO_CHIEF_FIRST_3':('',0,'T','성공 여부와 이름을 새기는 기준 사이의 이유를 묻는 논리 초점 후보다. 스토리 정보 탐색일 수도 있다.'),
 'DEMO_CHIEF_SECOND_1':('E',1,'E','사람들을 먼저 만나겠다는 직접적인 사회 접근 선호다.'),
 'DEMO_CHIEF_SECOND_2':('I',1,'I','혼자 할 수 있는 준비부터 하겠다는 독립적 시작 선호다. 준비라는 단어만으로 J도 중복 부여하지 않는다.')}

npc_names={'NPC_CHIEF':'이드로','NPC_HERBALIST':'뵈뵈','NPC_GUARD':'브나야','NPC_SCRIBE':'바룩','NPC_STOREKEEPER':'요안나','NPC_MERCHANT':'루디아','NPC_INNKEEPER':'마르다','NPC_COACHMAN':'가이오','NPC_BLACKSMITH':'후람','NPC_TAILOR':'다비다','NPC_INSTRUCTOR':'디도','NPC_HUNTER':'에단','NPC_MUSICIAN':'로다'}
def axis(side):return next((p for p in ('EI','SN','TF','JP')if side in p),'') if side else ''
def display_text(text):
    value=text.strip()
    return value[1:-1] if len(value)>=2 and ((value[0]=='“' and value[-1]=='”')or(value[0]=='"'and value[-1]=='"'))else value
def score_record(choiceid,production):
    previous=existing.get(choiceid,{})
    side,weight,candidate,reason=(onboard.get(choiceid) or ratings.get(choiceid) or ('',0,'','테스트 전용 콘텐츠는 현행 데모에 점수를 추가하지 않는다.'))
    if not production:
        side,weight,candidate,reason='',0,'','별도 테스트 소스이며 현재 데모의 사용자 선택으로 수집하지 않는다. 기존 규칙이 있어도 실제 노출을 확인하기 전 적용하지 않는다.'
    return dict(existing=dict(side=previous.get('side',''),weight=previous.get('weight',0),reason=previous.get('reason',''),questionId=previous.get('questionId','')),
                recommendedGameDraft=dict(axis=axis(side),side=side,weight=weight,confidence='game_medium' if weight==1 else 'game_weak' if weight else 'neutral'),
                optionalGameFlavorCandidate=dict(axis=axis(candidate),side=candidate,weight=.25) if candidate else None,
                proposalReason=reason,
                confound='관심 주제·정보 부족·예절·당장 필요한 일·플레이 목표가 성향과 섞인다. 이 배점은 게임 해석 초안이며 실제 배점에 반영하지 않았다.')

production_choices=[];test_choices=[];files=[]
groups=['RoutineDialogues','Npc13SituationTests','RoutineSituationTests','Stage1EntryTests','Stage1MemoryTests','Stage1MicroTests','Stage1RoutineTests']
for group_name in groups:
    for p in sorted((res/group_name).glob('*.json')):
        data=json.loads(p.read_text(encoding='utf-8-sig'))
        resource=p.relative_to(res).with_suffix('').as_posix()
        production=group_name=='RoutineDialogues' or resource in production_paths
        options_count=sum(len(n.get('choices',[]))for n in data.get('nodes',[]))
        files.append(dict(source=p.relative_to(root).as_posix(),resource=resource,sceneId=data.get('sceneId'),npcId=data.get('npcId'),
                          runtimeLoaded=production,reachability='production_conditional' if production else 'test_only_not_loaded_by_demo',
                          requiredStage=data.get('requiredStage'),ordinaryRevisit=bool(data.get('ordinaryRevisit')),
                          afterFirstTrust=bool(data.get('afterFirstTrust')),nodeCount=len(data.get('nodes',[])),choiceOptions=options_count,
                          dialogueLines=sum(len(n.get('lines',[]))for n in data.get('nodes',[])),sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
        for node in data.get('nodes',[]):
            for index,choice in enumerate(node.get('choices',[])):
                predecessors=[n for n in data.get('nodes',[])if n.get('nextNodeId')==node.get('nodeId')]
                context=[line.get('text','')for pred in predecessors for line in pred.get('lines',[])][-4:]
                row=dict(choiceId=choice['choiceId'],text=choice['text'],displayText=display_text(choice['text']),questionId=data['sceneId']+':'+node['nodeId'],sceneId=data['sceneId'],
                         npcId=data['npcId'],npcName=npc_names.get(data['npcId'],data['npcId']),nodeId=node['nodeId'],optionIndex=index+1,
                         sourceFile=p.relative_to(root).as_posix(),nextNodeId=choice.get('nextNodeId'),precedingDialogue=context,
                         category='first_visit' if group_name=='RoutineDialogues' and 'FirstVisit' in p.name else 'ordinary_visit' if group_name=='RoutineDialogues' else 'production_stage0_routine' if production else 'test_dialogue',
                         reachability='production_conditional' if production else 'test_only_not_loaded_by_demo',
                         freelyExpressed=True,forcedSpecificOption=False,**score_record(choice['choiceId'],production))
                (production_choices if production else test_choices).append(row)

p=res/'FlowOnboarding/ChiefOnboarding.json';data=json.loads(p.read_text(encoding='utf-8-sig'))
for node in data['nodes']:
    for index,text in enumerate(node.get('options',[])):
        choiceid=('DEMO_CHIEF_FIRST_' if node['id']=='FIRST' else 'DEMO_CHIEF_SECOND_')+str(index+1)
        production_choices.append(dict(choiceId=choiceid,text=text,displayText=display_text(text),questionId='ONBOARDING_FIRST' if node['id']=='FIRST' else 'ONBOARDING_SECOND',
            sceneId='IDRO_ONBOARDING',npcId='NPC_CHIEF',npcName='이드로',nodeId=node['id'],optionIndex=index+1,
            sourceFile=p.relative_to(root).as_posix(),nextNodeId=node['targets'][index],precedingDialogue=node.get('lines',[])[-4:],
            category='onboarding',reachability='demo_mandatory_scene_free_expression',freelyExpressed=True,forcedSpecificOption=False,
            duplicateSemanticChoice=node['id'].startswith('SECOND'),**score_record(choiceid,True)))
unique={}
for row in production_choices:unique.setdefault(row['choiceId'],row)
assert len(production_choices)==84 and len(unique)==80 and len(test_choices)==138
assert set(existing)==set(unique)|{r['choiceId']for r in test_choices},(len(existing),len(unique))
linear=[]
for group_name in ('Prologue','FlowOnboarding','TrustQuests','VisitGreetings','VisitPreludes'):
    for p in sorted((res/group_name).glob('*.json')):
        d=json.loads(p.read_text(encoding='utf-8-sig'))
        if p.name=='ChiefOnboarding.json':continue
        linear.append(dict(sourceFile=p.relative_to(root).as_posix(),category=group_name,pages=len(d.get('pages',[])),
            nodes=len(d.get('nodes',[])),lineCount=len(d.get('lines',[]))+sum(len(n.get('lines',[]))for n in d.get('nodes',[])),
            explicitNarrativeChoiceCount=0,mbtiRecommendation='no_signal',sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
counts=Counter(row['recommendedGameDraft']['side'] or 'neutral' for row in unique.values())
weights=Counter()
for row in unique.values():weights[row['recommendedGameDraft']['side'] or 'neutral']+=row['recommendedGameDraft']['weight']
old_prod=Counter(row['existing']['side']or'neutral' for row in unique.values() if row['existing']['weight']>0)
summary=dict(productionRoutineFiles=sum(x['runtimeLoaded']for x in files),productionRoutineSceneCount=41,
    productionRoutineQuestionCount=len({r['questionId']for r in production_choices if r['category']!='onboarding'}),productionRoutineOptionCount=75,
    onboardingBranchButtonOccurrences=9,onboardingSemanticQuestionCount=2,onboardingUniqueSemanticOptionCount=5,
    productionOptionOccurrences=84,productionUniqueOptionCount=80,testOnlyOptions=138,totalUniqueSourceOptions=218,
    prologuePages=39,trustDialogueFiles=39,trustDialogueNodes=351,trustDialogueLines=558,trustNarrativeOptions=0,
    existingRuleRows=len(existing),existingPositiveRuleRows=sum(r['weight']>0 for r in existing.values()),
    existingProductionPositiveOptions=sum(v for v in old_prod.values()),existingPositiveProductionBySide=dict(old_prod),
    proposedRecommendedOptionCounts=dict(counts),proposedRecommendedWeights=dict(weights),
    forcedGuideSpecificButtonsScored=False,
    sourceReachabilityEvidence=['Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs:LoadRoutineDefinitions',
        'Assets/_UDT3/Scripts/Core/RoutineDialogueProductionCatalog.cs',
        'Assets/_UDT3/Scenes/GameFlow/04_InGame.unity:enableRoutineSituationTest=0; all Stage1 test flags=0'])
payload=dict(version=1,date='2026-10-27',status='REVIEW_PROPOSAL_ONLY_GAMEPLAY_FROZEN_V119',
    scope='현재 데모가 기본 로더로 연결하는 비코어 대화·온보딩과 소스에만 남은 별도 테스트 선택지를 구분한다. 생산 연결은 로더 근거이며 모든 장면을 한 플레이에서 도달했다는 실행 검수는 아니다.',
    interpretation='실제 심리검사 판정이 아닌 게임적 말투·접근 방식의 약한 태그 초안. 생존·경제·정보/해금 조건으로 선택이 강제되면 실제 집계에서 제외해야 한다.',
    summary=summary,productionChoices=production_choices,uniqueProductionChoices=list(unique.values()),testOnlyChoices=test_choices,
    dialogueFiles=files,linearContentFiles=linear,
    existingAggregation=dict(coreWeight=old['coreWeight'],npcAxisCap=old['npcAxisCap'],deduplicate='questionId',
        unknownAxes='equal or unobserved scores => ?',actualScoringChanged=False,
        implementation='Assets/_UDT3/Scripts/Runtime/DemoLifeTendency.cs'),
    caution=['sourceText에 남은 구원고의 온보딩3개 응답과 실제nodes의2개 응답을 혼동하지 않는다.',
        'Npc13SituationTests 전체67장면은 생산 연결24장면과 같지 않다.',
        'Stage1 테스트의 I양수2항목은 데모 기본로더가 불러오지 않는다.',
        '단순 정보 문의를 느슨하게 태깅하면 S/J에 유리한 문항이 많아진다. 선택지별 태그가 존재한다는 사실은 네 축을 균등하게 관측한다는 뜻이 아니다.',
        '약후보0.25는 설명용 대안이며 실제 누적 점수와 섞지 않았다. 한 선택에 여러 축을 중복 확정하지 않는 것을 기본으로 한다.',
        'TrustQuests39파일은 서술 대사이며 수락/인계/나중에 등의 버튼은 호스트거래UI이다. 선택지 소설 문항 수에 더하지 않는다.'])
(out/'dialogue_inventory.json').write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding='utf-8')
with (out/'dialogue_options.csv').open('w',encoding='utf-8-sig',newline='')as stream:
    writer=csv.writer(stream);writer.writerow(['choice_id','category','npc','question','text','existing_side','existing_weight','draft_side','draft_weight','optional_side','optional_weight','reason','source'])
    for row in unique.values():
        draft=row['recommendedGameDraft'];optional=row['optionalGameFlavorCandidate']or{}
        writer.writerow([row['choiceId'],row['category'],row['npcName'],row['questionId'],row['displayText'],row['existing']['side'],row['existing']['weight'],draft['side'],draft['weight'],optional.get('side',''),optional.get('weight',0),row['proposalReason'],row['sourceFile']])
notes='''비코어 대화·선택지 검토 범위 — v119 고정, 게임 배점 미수정

1. 생산 연결 대화41장면 = RoutineDialogues17 + 명시적 생산Stage0Routine/Micro24.
   선택은 첫방문13장면39옵션 + 재방문Routine12장면36옵션 = 25문항75옵션이다.
2. 온보딩은 현재nodes에서FIRST3 + SECOND1/2/3각2 = 9개 버튼 출현이다.
   의미상 두 질문·5개 선택지다. 반복되는 SECOND1/2/3은 같은 E/I 질문으로 중복 집계하지 않는다.
3. 생산 대화+온보딩은 고유80선택지(84출현)이다.
4. 테스트 소스에만 있는138선택지를 별도 배열에 보존했다. Npc13SituationTests는67JSON이지만 기본 로더는24개만 생산 연결한다.
5. 기존 MBTI 규칙218행 가운데 양수10행, 0점208행. 실제 생산 고유80선택지 중 양수8개, 나머지 양수2개는Stage1테스트 전용이다.
6. 프롤로그39페이지, 의뢰 대화39파일·351노드·558대사줄에는 대사형 선택지 필드가 없다. 강제진행·수락·거래 버튼은 심리선택으로 더하지 않는다.
7. 원고sourceText의 온보딩구버전에는SECOND3개선택이 있으나 현재nodes는2개다. 실행nodes가 이 검토의 기준이다.
8. proposal의recommendedGameDraft는 게임 허용을 넓힌0/0.5/1점 초안이다. optionalGameFlavorCandidate는0.25점 해석 후보로 실제 합산에 추가하지 않았다.
9. 느슨한 관찰·절차 질문까지 모두 점수화하면 S/J가 늘어나고 I·T/F의 대칭 문항은 적다. 게임 행동 스타일 보고서로 쓰는 편이 적절하며 임상·검사 정확도는 주장하지 않는다.

실제 가중치 초안 요약: '''+json.dumps(dict(counts),ensure_ascii=False)+'\n합계 가중치: '+json.dumps(dict(weights),ensure_ascii=False)+'''\n
자료: dialogue_inventory.json에는 선택지 원문과 앞 대화·ID·정확한 소스파일·현행/제안/약후보·근거·노출 구분을 보존했다.
dialogue_options.csv는 실제 생산 고유80항목 전체의 검토표다. Assets, Unity프로젝트, 기존배점은 변경하지 않았다.
'''
(out/'dialogue_notes.txt').write_text(notes,encoding='utf-8')
print(json.dumps(summary,ensure_ascii=False))
