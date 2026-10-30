from pathlib import Path
import collections, csv, hashlib, json, re
import yaml

ROOT=Path('D:/unity/project/UDT3/UDT3')
OUT=Path(__file__).resolve().parent
OUT.mkdir(parents=True,exist_ok=True)
def text(path): return (ROOT/path).read_text(encoding='utf-8-sig')
def yml(path):
    data='\n'.join(s for s in text(path).splitlines() if not s.startswith('%') and not s.startswith('---'))
    return yaml.safe_load(data)['MonoBehaviour']
def sid(data): return (data or {}).get('value') or ''
def line(path,needle):
    return next((i for i,s in enumerate(text(path).splitlines(),1) if needle in s),None)
def ref(path,needle=None): return dict(path=path,line=line(path,needle) if needle else 1)
def zero(reason,confounds=None):
    return dict(recommended_points=dict(E=0,I=0,S=0,N=0,T=0,F=0,J=0,P=0),recommendation='neutral',reason=reason,confounds=confounds or [])

CAT='Assets/_UDT3/Data/System/ActivityPlanCatalog.asset'
RES='Assets/_UDT3/Data/System/LifeResources_Prototype.asset'
NPC='Assets/_UDT3/Data/System/NpcPresentationMedia.asset'
GROWTH='Assets/_UDT3/Resources/Growth/ProgressionCurriculumV17.json'
catalog=yml(CAT);resources=yml(RES);npc={x['npcId']:x for x in yml(NPC)['entries']}
curriculum={x['activityId']:x for x in json.loads(text(GROWTH))['rows']}
costs={sid(x['modeId']):x for x in resources['modes']}
bindings={sid(x['activityId']):x for x in resources['cards']}
wages={sid(x['npcId']):x for x in resources['wages']}
labels={'STAT_STAMINA':'체력','STAT_AGILITY':'기민','STAT_CRAFT':'재주','STAT_KNOWLEDGE':'지식','STAT_OBSERVATION':'관찰','STAT_INTUITION':'예측','STAT_EMPATHY':'공감','STAT_LEADERSHIP':'리더십','STAT_CREATIVITY':'창의'}
locations={'NPC_CHIEF':'마을 광장','NPC_GUARD':'경비초소','NPC_SCRIBE':'도서관','NPC_STOREKEEPER':'공동창고','NPC_MERCHANT':'시장','NPC_HERBALIST':'약방','NPC_INNKEEPER':'여관','NPC_BLACKSMITH':'대장간','NPC_TAILOR':'가죽 공방','NPC_INSTRUCTOR':'훈련장','NPC_HUNTER':'오두막','NPC_MUSICIAN':'광장 무대','NPC_COACHMAN':'마구간'}
friend={'ACT_REST_FRIEND_URIYA':('우리야','마을 광장','산책','STAT_STAMINA'), 'ACT_REST_FRIEND_DEBORAH':('드보라','오두막','소풍','STAT_EMPATHY'),'ACT_REST_FRIEND_TIMOTHY':('디모데','여관','차와 대화','STAT_INTUITION')}
requirements=['None','InventoryItem','GlobalTag','RelationStage','PriorSuccessfulVisit','TrustQuestStars']
activities=[]
for card in catalog['cards']:
    key=sid(card['activityId']);mode=sid(card['modeId']);owner=sid(card.get('ownerNpcId'))
    declared=[]
    if sid(card.get('primaryStatId')): declared.append(dict(statId=sid(card['primaryStatId']),xp=card.get('primaryXp',0)))
    declared += [dict(statId=sid(x['statId']),xp=x['xp']) for x in card.get('secondaryXpRewards',[])]
    old=curriculum.get(key)
    current=old['current'] if old else declared
    legacy=old['legacy'] if old else declared
    for vector in (declared,current,legacy):
        for grant in vector: grant.setdefault('label',labels.get(grant['statId'],grant['statId']))
    rule=costs[mode];binding=bindings[key];gold=rule['goldDelta'];fatigue=rule['fatigueDelta']
    if rule['wageFromOwner']:
        wage=wages[sid(binding['ownerNpcId'])];gold=wage['baseWage'];fatigue=wage['fatigueDelta']
    elif binding['overrideGold']:gold=binding['goldDelta']
    req=card.get('requirementKind',0);state='implemented_gated' if req else 'implemented_selectable_subject_to_resources_and_guides'
    visible=True;demo=True
    if key=='ACT_REST_FRIEND':state='legacy_save_only_hidden_not_newly_selectable';visible=False;demo=False
    elif mode=='EXPLORE':state='implemented_demo_disabled';visible=False;demo=False
    score=zero('이 활동의 선택만으로 성격을 구별할 수 없다. 능력치 성장·가격·해금·의뢰 목적과 취향을 구별할 근거가 부족하다.', ['보상 최적화','기력·돈·피로','잠금·가이드','이미 아는 공략'])
    conditional=[]
    if mode=='REST_HOME':
        conditional=[dict(axis='EI',pole='I',points=.25,condition='자유활동이며 친구와 쉬기도 자원상 선택 가능하고, 피로 회복 필요 때문에 사실상 강제된 휴식이 아니며, 다른 선택과 동등한 보상인 상황에서 혼자 쉬기를 자발적으로 반복 선택할 때만',strength='weak_behavior',reason='혼자 보내는 휴식 선호라는 게임적 허용. 0G·기력0·피로-50의 경제적 이점 때문에 기본 가산 금지')]
    elif key in friend:
        conditional=[dict(axis='EI',pole='E',points=.25,condition='자유활동이고 집 휴식과 친구 휴식이 모두 가능한 기회 중 사회적 휴식 선호로 해석할 수 있는 상황만; XP12를 얻기 위한 최적화는 제외',strength='weak_behavior',reason='친구와 시간을 보내는 방식의 선호만 낮게 반영. 친구별 이름·배경·보상 능력치는 별도 MBTI 증거가 아니다')]
    flavor=[]
    if key=='ACT_TRAIN_SELF_OBSERVATION_BASIC':flavor=[dict(pole='S',points=.15,reason='구체적 관찰과 기록을 하는 활동의 분위기',warning='관찰 능력치 보상을 원하는 선택일 수 있으므로 현재 실제 가산은0 권장')]
    if key=='ACT_TRAIN_SELF_CREATIVITY_BASIC':flavor=[dict(pole='N',points=.15,reason='짧은 이야기·선율을 만드는 상상 활동의 분위기',warning='창의 성장·직업 준비 때문일 수 있으므로 현재 실제 가산은0 권장')]
    if key=='ACT_TRAIN_SELF_EMPATHY_BASIC':flavor=[dict(pole='F',points=.15,reason='다른 사람과의 대화를 되짚는 주제의 분위기',warning='공감 능력치=F로 등치하면 안 된다. 판단 이유를 직접 보여주는 선택이 아니므로 실제 가산은0 권장')]
    affinity=2 if mode=='WORK' else 4 if mode in ('LEARN','VISIT') else 0
    entry=dict(activityId=key,modeId=mode,name=card['displayName'],ownerNpcId=owner,npcName=npc.get(owner,{}).get('characterName',''),
        location=friend[key][1] if key in friend else locations.get(owner,'훈련장' if mode=='TRAIN_SELF' else '집' if mode=='REST_HOME' else ''),
        scene=friend[key][2] if key in friend else '',status=state,potentiallyListedInDemo=visible,potentiallyNewlySelectableInDemo=demo,
        actualAvailability='별도 해금·실제 가이드·현재 자원·세이브 상태를 만족해야 한다. 전체 목록은 시작 시 가용 목록이 아니다.',
        resource=dict(energy=rule['energyCost'],fatigueDelta=fatigue,goldDeltaBase=gold,isWage=bool(rule['wageFromOwner']),wageFormula='기본 임금 × 연차 비율 × 능률 보정. 현재 표의 G는 기본 임금이며 실제 확정 임금은 상태로 계산.' if rule['wageFromOwner'] else ''),
        xpCurrent=current,xpCurrentTotal=sum(x['xp']for x in current),xpLegacy=legacy,xpCatalogDeclared=declared,
        affinity=dict(nominal=affinity,rule='성공한 실제 대화 완료에만 적용, 부재/추가인사는 제외; 반달 대화기회 제한과100상한에 따라 실제증가량 변동' if mode=='VISIT' else '활동 완료 영수증에서 실제 증가·100상한 적용' if affinity else '등록된 친밀도 보상 없음'),
        prerequisite=dict(kind=requirements[req],requiredEvidenceId=sid(card.get('requiredEvidenceId')),requiredRelationStage=card.get('requiredRelationStage',0),requiredTrustStars=card.get('requiredTrustStars',0),lockReason=card.get('lockReason') or '',unlockHint=card.get('unlockHint') or ''),
        description=card.get('description',''),executionDescription=card.get('executionDescription') or card.get('description',''),
        resultTexts=[s for b in (card.get('resultDefinition')or{}).get('bands',[])for s in b.get('texts',[])],
        mbti=score,conditionalSignals=conditional,optionalGameFlavorOnly=flavor,
        source_refs=[ref(CAT,'value: '+key),ref(RES,'value: '+key),ref(GROWTH,key)] if old else [ref(CAT,'value: '+key),ref(RES,'value: '+key),ref('Assets/_UDT3/Scripts/Runtime/ProgressionActivityRules.cs','IsDirectActivity')])
    if req in (3,5):entry['freshDemoCaveat']='구현되어 있으나 신뢰 의뢰 완료/관계 증거가 필요하다. 탐방이 막힌 새 데모 회차에서 재료와 첫 신뢰별을 얻는 경로를 보장할 수 없다. 과거/테스트 세이브에 증거가 있으면 가용할 수 있다.'
    activities.append(entry)

# Parse registered item-handover contracts, without executing Unity or inventing future quests.
QPATH='Assets/_UDT3/Scripts/Core/TrustQuestDefinition.cs';source=text(QPATH)
constants={m.group(1):json.loads(m.group(2)) for m in re.finditer(r'\b(\w+)\s*=\s*("(?:\\.|[^"\\])*")',source)}
def split_args(value):
    items=[];start=0;quoted=False;escape=False;depth=0
    for i,ch in enumerate(value):
        if quoted:
            if escape:escape=False
            elif ch=='\\':escape=True
            elif ch=='"':quoted=False
        elif ch=='"':quoted=True
        elif ch in '([{':depth+=1
        elif ch in ')]}':depth-=1
        elif ch==',' and depth==0:items.append(value[start:i].strip());start=i+1
    items.append(value[start:].strip());return items
def resolve(token):
    if token=='null':return None
    if token in constants:return constants[token]
    if re.fullmatch(r'-?\d+',token):return int(token)
    if token.startswith('"') and token.endswith('"'):
        try:return json.loads(token)
        except ValueError:pass
    return dict(expression=token)
quests=[]
for match in re.finditer(r'new TrustQuestDefinition\(',source):
    pos=match.end();depth=1;quoted=False;escape=False;i=pos
    while depth:
        ch=source[i]
        if quoted:
            if escape:escape=False
            elif ch=='\\':escape=True
            elif ch=='"':quoted=False
        elif ch=='"':quoted=True
        elif ch=='(':depth+=1
        elif ch==')':depth-=1
        i+=1
    args=[resolve(s)for s in split_args(source[pos:i-1])]
    assert len(args)==18,(len(args),args)
    names=('questId','npcId','npcName','title','resourceId','resourceName','unit','quantity','regionId','regionName','stage','minimumAffinity','previousQuestId','handoverSceneId','dialogueResourcePath','requestText','completionText','lessonDescription')
    row=dict(zip(names,args));row.update(status='registered_content_gated; arrival/details can appear in demo, natural collection/completion blocked by demo exploration restriction',completionAffinity=2,activitySlotsConsumed=0,
        mbti=zero('인계는 이미 수락한 의뢰의 기술적 완료이며, 선행 대사 선택을 대신하는 성격 증거가 아니다. 완료/추적 버튼을 반복 누른 횟수로 가산하지 않는다.'),
        source_refs=[dict(path=QPATH,line=source[:match.start()].count('\n')+1)])
    quests.append(row)

maps=[]
MPATH='Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewMap.cs'
for m in re.finditer(r'new PreviewMapDefinition\(PreviewMapId\.(\w+),\s*(-?\d+),\s*(-?\d+),\s*"([^"]*)",\s*"([^"]*)",\s*PreviewBiome\.(\w+)',text(MPATH)):
    maps.append(dict(mapId=m[1],gridX=int(m[2]),gridY=int(m[3]),name=m[4],difficultyLabel=m[5],biome=m[6],status='implemented_preview_or_full_exploration; demo exploration disabled',mbti=zero('장소·위협·퀘스트 물품에 따른 이동 선택이므로 동서남북 자체에는 MBTI를 배정하지 않는다.'),source_refs=[ref(MPATH,m.group(0))]))

system_actions=[]
def action(key,category,label,status,why,path,method,options=None,signals=None):
    system_actions.append(dict(actionKey=key,category=category,label=label,status=status,options=options or [],mbti=zero(why),conditionalSignals=signals or [],source_refs=[ref(path,method)]))
DBG='Assets/_UDT3/Scripts/Debug/'
UI='Assets/_UDT3/Scripts/UI/'
action('SYS_TITLE_NEW','진입','새로 하기','demo_playable','회차 시작은 성격 선택이 아니다.',UI+'TitleScreenView.cs','NewGame')
action('SYS_TITLE_CONTINUE','진입','이어하기/저장 확인','demo_playable','저장 파일과 생활 시간의 편의 문제다.',UI+'FlowSceneController.cs','Continue')
action('SYS_TITLE_QUIT','진입','그만하기 예/아니오','demo_playable','앱 종료 확인은 성격 증거가 아니다.',UI+'TitleScreenView.Quit.cs','ShowQuitConfirmation', ['예','아니오'])
action('SYS_CHARACTER_NAME','캐릭터','이름 입력','demo_playable','이름·철자·입력 길이는 성격을 뜻하지 않는다.',UI+'FlowSceneController.cs','nameInput')
action('SYS_CHARACTER_BIRTHDAY','캐릭터','생월/생일 선택','demo_playable','생일·별자리로 MBTI를 추론하지 않는다.',UI+'FlowSceneController.cs','monthWheel')
for key,label,needle in [('STATS','능력치 확인','Stats'),('ITEMS','아이템 목록 확인','HomeItemRows'),('RELATIONS','관계도 확인','DrawHomeRelationsFourColumns'),('MEMORIES','기억카드 확인','MemoryCards')]:
    action('SYS_HOME_'+key,'홈',label,'demo_playable','정보 확인·UI 탐색 행동만으로 J/S/T/I를 추론하지 않는다.',DBG+'HalfMonthPlanPlayTest.Home.cs',needle)
for key,label,method in [('SLOT','계획의 활동칸 선택','SelectSlot'),('REPLACE','기존 활동을 다른 활동으로 교체','ChooseActivity'),('CLEAR','선택한 칸 비우기','ClearSelectedSlot'),('CONFIRM','계획 실행','ConfirmPlan'),('EDIT','확정 후 실행 전 계획 편집','BeginEdit'),('COPY','이전 일정 복사','CopyPreviousSchedule')]:
    action('SYS_PLAN_'+key,'활동계획',label,'demo_playable_subject_to_guide_and_state','필수 계획 절차·수정 실수·편의·비용 계산과 성격을 혼동할 수 있다. 계획칸4개 채우기는 의무이므로 J 가산 근거가 아니다.',DBG+'HalfMonthPlanPlayTest.cs',method)
action('SYS_VISIT_DESTINATION','방문','13곳 중 장소 선택','demo_playable_subject_to_affordability_and_guides','NPC 이름·직업·배경으로 플레이어의 MBTI를 정하지 않는다. 방문 선택에 의뢰·해금 목적이 크게 작용한다.',DBG+'HalfMonthPlanPlayTest.VisitMap.cs','ActivateVisitMapLocation',list(locations.values()))
action('SYS_VISIT_CONFIRM','방문','선택하겠습니까? 예/아니오','demo_playable','장소 선택을 확정하는 동일 행동의 확인이다. 앞선 선택과 이중 가산 금지.',DBG+'HalfMonthPlanPlayTest.DemoFeedback.cs','ConfirmDemoVisit',['예','아니오'])
books=json.loads(text('Assets/_UDT3/Resources/VisitPurchases/Books.json'))
for seller in books['sellers']:
    for book in books['items']:
        action('SYS_BUY_'+seller['npcId']+'_'+book['itemId'],'책 구매',book['title']+' / '+npc[seller['npcId']]['characterName']+' '+str(seller['price'])+'G','demo_playable_when_seller_stage_and_remaining_plan_budget_allow',
            '책은 특정 수련을 해금하는 기능성 구매다. 학문책=N, 관찰책=S로 바로 가산하면 해금과 보상 취향을 성격으로 오인한다.',DBG+'HalfMonthPlanPlayTest.VisitPurchase.cs','PurchaseVisitItem')
action('SYS_BOOK_DECLINE','책 구매','대화 마치기/미구매','demo_playable','돈 부족·남은 계획 비용·이미 보유·해금 필요 없음이 이유일 수 있다. 미구매=T/I/P 같은 음의 추론 금지.',DBG+'HalfMonthPlanPlayTest.VisitPurchase.cs','CloseVisitPurchaseMenu')
action('SYS_MEMORY_TOGGLE','기억카드','장착/해제 (8슬롯)','demo_playable_but_initial_guide_forced_and_only_one_registered_card','장착은 전투 효율과 가이드 이행이다. 현재 귀환의 날1개만 정식 등록되어 선호를 비교할 선택 폭이 없다.',DBG+'HalfMonthPlanPlayTest.MemoryCards.cs','ToggleMemoryCard')
action('SYS_MEMORY_SAVE','기억카드','카드 편성 저장','demo_playable','필수 저장 버튼과 가이드 요구를 J로 가산하지 않는다.',DBG+'HalfMonthPlanPlayTest.MemoryCards.cs','SaveMemoryDeck')
action('SYS_QUEST_SELECT','의뢰','도착한 의뢰 확인','demo_playable_when_arrived','내용을 읽는 조작은성격판단근거가아니다.',DBG+'HalfMonthPlanPlayTest.MultiQuests.cs','DrawTrustQuestList')
action('SYS_QUEST_TRACK','의뢰','추적하기/추적 해제 (최대3개)','demo_playable_when_arrived','진행 UI 정리와 물품 확보를 위한 편의 기능이다. J/P 점수로 직접 환산하지 않는다.',DBG+'HalfMonthPlanPlayTest.MultiQuests.cs','추적 해제',['추적하기','추적 해제'])
action('SYS_QUEST_LISTEN','의뢰','부탁 내용 듣기','demo_playable_when_request_available','대본을 여는 기술적 버튼은0; 그 안의 실제 응답 선택은 별도 대화목록에서 검토한다.',DBG+'HalfMonthPlanPlayTest.MultiQuests.cs','부탁 내용 듣기')
action('SYS_QUEST_ADD_EXPLORE','의뢰','탐방 계획에 넣기','demo_blocked_toast_only','현재 데모는 준비중 안내만 표시하므로 실제 탐방 선호로 집계할 수 없다.',DBG+'HalfMonthPlanPlayTest.MultiQuests.cs','탐방 계획에 넣기')
action('SYS_QUEST_HANDOVER','의뢰','인계하기','implemented_but_normal_fresh_demo_material_path_blocked','보유 물품 인계는 의뢰 완료 기술적 행동이며 슬롯0·친밀도2 보상/수업 해금이 있어 도덕성·F의 직접 증거가 아니다.',DBG+'HalfMonthPlanPlayTest.MultiQuests.cs','인계하기')
action('SYS_COMBAT_EXECUTION','전투','실행','demo_ending_battle_playable','상대 행동에 대응하는 정답 축·능력치 우위 선택이다. 실행=S/T/E로 등치하지 않는다.',DBG+'MemoryCombatPlayTest.FourMenus.cs','ChooseAxis')
action('SYS_COMBAT_INSIGHT','전투','통찰','demo_ending_battle_playable','위협 대응 축 선택이다. 통찰=N/T로 등치하지 않는다.',DBG+'MemoryCombatPlayTest.FourMenus.cs','ChooseAxis')
action('SYS_COMBAT_CONNECTION','전투','연결','demo_ending_battle_playable','위협 대응 축 선택이다. 연결=F/E로 등치하지 않는다.',DBG+'MemoryCombatPlayTest.FourMenus.cs','ChooseAxis')
action('SYS_COMBAT_MEMORY','전투','기억카드 열기/선택/강화 예약','demo_ending_battle_playable','카드 자원 최적화이며 선택 카드도 정식1종뿐이다. 사용/아끼기를 P/J 또는 F로 가산하지 않는다.',DBG+'MemoryCombatPlayTest.FourMenus.cs','OpenMemoryMenu')
action('SYS_COMBAT_CONFIRM','전투','결정/다음 턴/결과 확인','demo_ending_battle_playable','이미 고른 대응을 실행/진행하는 기술적 확인이다. 이중 가산 금지.',DBG+'MemoryCombatPlayTest.FourMenus.cs','CommitDecision')
action('SYS_COMBAT_HISTORY','전투','전투 기록 열기/닫기','demo_ending_battle_playable','규칙 이해·기억력·접근성·공략 확인과 섞인다. 기록 조회 횟수를 S/T/J로 가산하지 않는다.',DBG+'MemoryCombatPlayTest.cs','OpenHistory')
for key,label,method in [('FIGHT','싸운다','ChooseExplorationBattleEntry'),('FLEE','도망친다','ChooseExplorationBattleEntry'),('ESCAPE_TURN','매턴 도망치기','EscapeExplorationTurn')]:
    action('SYS_EXPLORE_COMBAT_'+key,'탐방전투',label,'implemented_demo_disabled_exploration_only','현재 데모 마지막 전투에는 노출되지 않는다. 정식 탐방에서도 패배 위험·보상·피로에 따른 전략이므로 용기=E/T, 도주=I/F 같은 배점 금지.',DBG+'MemoryCombatPlayTest.ExplorationControls.cs',method)
for code,name,threat in [('E1','동쪽','3~4'),('W1','서쪽','4'),('S1','남쪽','4'),('N1','북쪽','7')]:
    action('SYS_EXPLORE_DIRECTION_'+code,'탐방',name+' · 위협 '+threat,'implemented_demo_disabled','필요 재료·난이도·이동거리에 따른 선택이다. 방향을 MBTI와 결부하지 않는다.',DBG+'HalfMonthPlanPlayTest.ActivityCards.cs','DrawExplorationDirectionCards')
for key,label,method in [('MOVE','지도 이동/방향키/화면터치','CanMoveManualExploration'),('REST','휴식 예/아니오','ConfirmExplorationRest'),('MAP','지도 열기/닫기','OpenExplorationHudMenu'),('ITEMS','아이템 팝업 목록 보기','OpenExplorationHudMenu'),('PICKUP','물품 발견 문구 확인','IsManualPickupPopupOpen'),('PREPARED','지정 의뢰 물품 인수 예/아니오','ConfirmPreparedQuestCollection'),('RETURN','마을 귀환/탐방 종료','FinishExplorationActivity')]:
    path='HalfMonthPlanPlayTest.PreparedItems.cs' if key=='PREPARED' else 'HalfMonthPlanPlayTest.ManualExploration.cs' if key=='MOVE' else 'HalfMonthPlanPlayTest.TrustQuests.cs' if key=='RETURN' else 'HalfMonthPlanPlayTest.ExplorationHud.cs'
    action('SYS_EXPLORE_'+key,'탐방',label,'implemented_demo_disabled','이동·물품 획득·자원 회복·위치 확인의 기능적 행동이다. 피로0 휴식 강제나 자동 발견은 플레이어의 자발적 선호가 아니다.',DBG+path,method)
for key,label in [('AUTO','대화 자동 진행'),('LOG','대화 로그'),('SKIP','대화 스킵'),('REVEAL','글자 즉시 표시 클릭/터치'),('NEXT','대화 다음/결과 다음'),('SETTINGS','메뉴/설정/볼륨/저장/타이틀 이동')]:
    action('SYS_UI_'+key,'표시·접근성',label,'demo_playable_except_prologue_reader_controls_hidden','읽기 속도·접근성·실제 생활 시간·편의·재플레이 이유를 성격으로 오인하므로 MBTI0 권장.',UI+'DialogueReaderUI.cs' if key in ('AUTO','LOG','SKIP') else DBG+'HalfMonthPlanPlayTest.DialoguePointer.cs','')

memory=json.loads(text('Assets/_UDT3/Resources/MemoryCards/ReturnDay.json'))
counts=collections.Counter(x['modeId']for x in activities)
inventory=dict(schemaVersion=1,date='2026-10-27',baseline='v119 LOCK review; no runtime scoring modifications',
    scope='생산 카탈로그·원래 자원/XP 정의·실제 메뉴 필터·보조 시스템의 현재 구현 조사. 대화 옵션과 코어 이벤트 상세는 다른 조사 파일의 소관.',
    counts=dict(modes=len(catalog['modes']),catalogCards=len(activities),modeCardCounts=dict(counts),hiddenLegacyCards=1,demoDisabledCatalogCards=1,demoPolicyEligibleCardIdentities=44,
        warning='44는 해금/자원/가이드/새 데모에서의 도달 가능성을 제거한 이론상 카탈로그 후보 수이며 시작 시 가용 목록이나 한회차 도달가능 수가 아니다.',
        questDefinitions=len(quests),explorationMapDefinitions=len(maps),registeredProductionMemoryCards=1,bookItems=2,bookSellerOffers=4,systemActionFamilies=len(system_actions)),
    modes=[dict(modeId=sid(x['modeId']),name=x['displayName'],catalogCardCount=counts[sid(x['modeId'])],resources=costs[sid(x['modeId'])],status='menu_only_no_cooperation_card' if sid(x['modeId'])=='REQUEST_WORK' else 'demo_disabled' if sid(x['modeId'])=='EXPLORE' else 'implemented')for x in catalog['modes']],
    activities=activities,system_actions=system_actions,books=books,memoryCards=[memory],quests=quests,explorationMaps=maps,
    guidedOpportunityBudget=dict(calendar='1225년3월전반~5월후반',halfMonths=6,slotsPerHalfMonth=4,totalSlots=24,
        ordinaryFreshRouteModeForcedSlots=4,ordinaryFreshRouteModeFreeSlots=20,
        guidedModeSlots=[dict(halfMonth=0,month='3월 전반',slots=[0,1],modes=['VISIT','TRAIN_SELF'],order='온보딩의 사람먼저/혼자준비 선택에 따라 순서만 반전'),dict(halfMonth=1,month='3월 후반',slots=[0,1],modes=['WORK','LEARN'])],
        caveats=['첫VISIT/TRAIN_SELF의 실제 세부 카드에는 일부 자유가 있으나 모드 선택은 강제다.','촌장 온보딩은 별도 비정기 만남이며 24활동칸을 차지하지 않는다.','일하기 가능 NPC와 실제 만남 증거가 없으면 경제 가이드는 연기될 수 있어4/20은 정상 fresh 경로 수치다.','온보딩 선택과 그 선택에 의해 정해진 첫 활동 순서를 서로 독립된 MBTI증거로 두 번 집계하지 않는다.','4월기억카드 선택/저장은 가이드 강제이며 선택권 수로 합산하지 않는다.']),
    scoringPolicy=dict(default='일반 활동·UI 조작은0. 서사 응답과 다른 기회로 취급한다.',conditionalBehaviorWeight=.25,optionalFlavorMaxWeight=.15,
        familyCaps='동일 활동/휴식 선호는 반달 또는 관찰기회당1회만. XP파밍 반복은 추가 성격 증거를 만들지 않는다.',
        noInference=['능력치=MBTI 등치 금지','NPC 자체의 MBTI를 그 NPC를 선택한 플레이어에게 복사 금지','필수 스케줄등록/저장/확인/가이드 클릭에 가산 금지','기본행동을 하지않았다는 이유로반대축가산 금지','이동/반응속도/스킵/로그사용을성격으로추정 금지','자원이없어대안선택을못한행동은관찰기회에서제외'],
        liveCollection='이번 파일은 제안/분석이다. 추가 데이터 수집·서버 전송·게임 배점 변경은 구현하지 않았다.'),
    sourceHashes=[dict(path=p,sha256=hashlib.sha256((ROOT/p).read_bytes()).hexdigest())for p in (CAT,RES,NPC,GROWTH,'Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ChiefGuide.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.EconomyGuide.cs','Assets/_UDT3/Resources/Demo/ExperiencePolicy.json',QPATH)])
(OUT/'activities_inventory.json').write_text(json.dumps(inventory,ensure_ascii=False,indent=2),encoding='utf-8')
with (OUT/'activities_catalog.csv').open('w',encoding='utf-8-sig',newline='')as f:
    writer=csv.writer(f);writer.writerow(['ID','모드','활동','인물','장소','상태','기력','피로','기본G','현재회차XP','잠금','MBTI권장점수'])
    for a in activities:writer.writerow([a['activityId'],a['modeId'],a['name'],a['npcName'],a['location'],a['status'],a['resource']['energy'],a['resource']['fatigueDelta'],a['resource']['goldDeltaBase'],' / '.join(x['label']+str(x['xp'])for x in a['xpCurrent']),a['prerequisite']['lockReason'],'0; 조건부후보는JSON참조'])
notes=f'''v119 활동·기능 콘텐츠 전수 목록 — 2026-10-27
생산 데이터 기준: 8모드 /46카드. 분포: {dict(counts)}.
구형 친구1카드는 기존 저장만 지원하고 새 목록에서 숨긴다. 탐방1카드는 데모 비활성화.
따라서 모드/구형 필터만 적용한 후보44개이며, 시작 시44개를 선택할 수 있다는 뜻은 아니다.
배우기12종 중 디도 기초체력1종만 무조건; 나머지11종은 신뢰/관계증거가 필요하며 새 데모의 탐방 차단 때문에 자연해금이 보장되지 않는다.
친구3선택: 우리야=리더십8+체력4/광장, 드보라=리더십8+공감4/오두막, 디모데=리더십8+예측4/여관. 비용8기력/5G/피로-20.
현재회차XP는 카탈로그의기존선언값과다를수있다. ProgressionCurriculumV17.current를기준으로분리했다. 수련16XP, 배우기40XP, 친구12XP.
일하기8종은 실제 첫 일반 만남 이후 다음반달부터, 임금은11~14G기본에연차/능률보정. 강제일하기를E/T/J로가산하면왜곡된다.
데모3~5월:24활동칸, 정상경로4칸모드가이드고정/20칸모드자유. 첫모드의순서는온보딩응답결과이므로그응답과중복집계금지.
의뢰등록정의{len(quests)}개, 탐방맵정의{len(maps)}개. 의뢰읽기/추적은가능해도탐방물품수집/완료가fresh데모에서가능하다는뜻은아니다.
실제정식기억카드는귀환의날1종, 편성슬롯은8. NPC100 친밀도의카드claim기록은존재하지만 NPC카드 실제등록/지급연결은발견하지못했다.
데모마지막전투는실행/통찰/연결·기억강화·결정/다음7턴. 싸운다/도망친다/턴도주UI는탐방전용이고현재데모에서비활성화.
홈아이템은보유목록읽기UI이며사용/장착/버리기선택은발견하지못했다. 책2종/판매자2명(시장32G,서기관Stage1이상18G).
MBTI: 모든행동에양수점수를줄필요가없다. 기본0점을권고하고, 동등한자발적휴식선호만E/I0.25조건부후보로둔다. 세친구간선택은XP보상최적화와분리하기어려우므로인물별MBTI가산0.
관찰수련S/창의수련N/대화회상F는엄밀한추론아닌게임분위기후보0.15이하로만별도기재했다. 현재적용권고는0이다.
UI조작·확인·가이드·전투정답대응·읽기속도·스킵·로그·생일/이름에는MBTI0을권고한다.
자원제약/해금여부/가이드여부를저장해관찰기회분모를만들지않으면성향보다경제·공략을측정하게된다.
원본/배점/추가데이터수집은변경하지않았다. 파일은정적조사와제안이다.
'''
(OUT/'activities_notes.txt').write_text(notes,encoding='utf-8')
print(json.dumps(inventory['counts'],ensure_ascii=True))
