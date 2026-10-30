from pathlib import Path
import collections, hashlib, json, re
import yaml

ROOT=Path('D:/unity/project/UDT3/UDT3')
OUT=Path(__file__).resolve().parent

def read_yaml(path):
    text=path.read_text(encoding='utf-8-sig')
    text=re.sub(r'^%.*\n','',text,flags=re.M)
    text=re.sub(r'^--- !u!.*$','---',text,flags=re.M)
    return yaml.safe_load(text)['MonoBehaviour']

def sid(value):
    return (value.get('value') or '') if isinstance(value,dict) else (value or '')

def source(path):
    return path.relative_to(ROOT).as_posix()

def text_map(data):
    return {sid(row.get('sourceId')):row.get('text','') for row in data.get('presentationTexts',[])}

def parse_event(data,path,status,active=False):
    texts=text_map(data); event_id=sid(data['eventId'])
    result={'event_id':event_id,'title':data['displayName'],'content_version':data.get('contentVersion'),
        'content_schema_version':data.get('contentSchemaVersion'),'source':source(path),
        'source_sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'status':status,
        'demo_reachable':active,'node_count':len(data.get('nodes',[])),
        'dialogue_block_count':len(data.get('dialoguePresentationBlocks',[])),
        'responsibility_set_count':len(data.get('responsibilityChoiceSets',[])),
        'style_set_count':len(data.get('styleChoiceSets',[])),
        'stat_gate_count':len(data.get('statGates',[])),'options':[]}
    for group in data.get('responsibilityChoiceSets',[]):
        for opt in group.get('options',[]):
            key=sid(opt['choiceId'])
            result['options'].append({'id':key,'group_id':sid(group['choiceSetId']),'stage':'responsibility_job',
                'branch':opt.get('branchId'),'text':texts.get(key,''),'job_id':sid(opt.get('jobId')),
                'next_node':sid(opt.get('nextNodeId')),'source':source(path),'status':status,
                'existing_mbti':[],'proposal':[], 'recommended_weight':0,
                'reason':'선택한 역할과 직업 관심의 증거다. 제작/보호/교역/전달 업무를 성격 축으로 자동 치환하지 않는다. 직업 증거와 MBTI 방법 증거를 분리한다.'})
    for group in data.get('styleChoiceSets',[]):
        axis=sid(group.get('axis'))
        for side_key in ('optionLeft','optionRight'):
            opt=group.get(side_key)
            if not opt: continue
            key=sid(opt['choiceId']);side=sid(opt.get('styleSide')).removeprefix('STYLE_')
            result['options'].append({'id':key,'group_id':sid(group['choiceSetId']),'stage':'mbti_method',
                'branch':group.get('branchId'),'text':texts.get(key,''),'axis':axis,'side':side,
                'next_node':sid(opt.get('nextNodeId')),'source':source(path),'status':status,
                'existing_mbti':[{'axis':axis,'side':side,'style_state_weight':1,'demo_ending_weight':2}],
                'declared_fitness':group.get('fitness'), 'proposal':[], 'recommended_additional_weight':0,
                'reason':'이미 Core StyleState에 기록하는 방법 선택이다. 기존 관찰값을 한 번만 사용하고 생활 선택 증거 표에 재등록해 이중 가산하지 않는다.'})
    for gate in data.get('statGates',[]):
        key=sid(gate['gateId']);skip_node=sid(gate.get('lockedNextNodeId'))
        for take in (True,False):
            result['options'].append({'id':key+(':TAKE' if take else ':CONTINUE'),'group_id':key,
                'stage':'stat_'+sid(gate.get('stage')).lower(),'branch':'A' if '_A_' in key else 'B' if '_B_' in key else '',
                'text':texts.get(key,'') if take else texts.get(skip_node,'계속'),
                'stat_id':sid(gate.get('statId')),'required_value':gate.get('requiredValue'),
                'availability':'stat_threshold_and_earlier_gate_condition' if take else 'always_when_gate_present',
                'next_node':sid(gate.get('enabledNextNodeId')) if take else skip_node,
                'source':source(path),'status':status,'existing_mbti':[],'proposal':[],'recommended_weight':0,
                'reason':'능력치 문턱과 이전 수행에 의해 선택 가능 여부가 달라진다. 추가 수행/마무리를 성향으로 점수화하면 능력치·최적화·재도전 의도를 성격으로 오해한다.'})
    result['option_count']=len(result['options'])
    result['missing_option_text_ids']=[opt['id'] for opt in result['options'] if not opt['text']]
    return result

active_path=ROOT/'Assets/_UDT3/Resources/CoreEvents/C01_SequentialV3.seed.json'
active=parse_event(json.loads(active_path.read_text(encoding='utf-8-sig')),active_path,'demo_current_c01_v3',True)
catalog_path=ROOT/'Assets/_UDT3/Data/CoreEvents/CoreEventCatalog_Full18.asset'
catalog=read_yaml(catalog_path)
guid_paths={}
for p in (ROOT/'Assets/_UDT3/Data/CoreEvents').glob('*.meta'):
    m=re.search(r'(?m)^guid: ([0-9a-f]+)',p.read_text(encoding='utf-8-sig'))
    if m:guid_paths[m.group(1)]=Path(str(p)[:-5])
scheduled=[]
for ref in catalog['coreEvents']:
    path=guid_paths[ref['guid']];data=read_yaml(path)
    status='legacy_c01_phase7_replaced_for_new_entry' if sid(data['eventId'])=='EV_CORE_C01' else 'full18_catalog_schedule_connected_beyond_current_demo_end'
    scheduled.append(parse_event(data,path,status))

rules_path=ROOT/'Assets/_UDT3/Resources/Demo/LifeChoiceEvidenceV1.json'
rules=json.loads(rules_path.read_text(encoding='utf-8-sig'))
nonzero=[x for x in rules['entries'] if x.get('weight',0)>0 and x.get('side')]
rule_counts=dict(collections.Counter(x['side'] for x in nonzero))
question_counts=dict(collections.Counter('EI' if x['side'] in 'EI' else 'SN' if x['side'] in 'SN' else 'TF' if x['side'] in 'TF' else 'JP' for x in nonzero))
axis_by_event={}
for event in scheduled:
    axes=collections.Counter(opt.get('axis','') for opt in event['options'] if opt['stage']=='mbti_method')
    axis_by_event[event['event_id']]={key:count//2 for key,count in axes.items()}
effective_axis_counts=collections.Counter()
effective_events=[active if event['event_id']=='EV_CORE_C01' else event for event in scheduled]
for event in effective_events:
    for option in event['options']:
        if option['stage']=='mbti_method':effective_axis_counts[option['axis']]+=1
effective_axis_counts={axis:count//2 for axis,count in effective_axis_counts.items()}

battle=[
    ('COMBAT_EXECUTION','실행','axis_response'),('COMBAT_INSIGHT','통찰','axis_response'),('COMBAT_CONNECTION','연결','axis_response'),
    ('COMBAT_MEMORY_MENU','기억카드','optional_boost_menu'),('COMBAT_SELECT_RETURN_DAY','귀환의 날','memory_card_selection'),
    ('COMBAT_MEMORY_CONFIRM','이 기억으로 강화','reserve_memory_boost'),('COMBAT_MEMORY_BACK','뒤로','return_to_actions'),
    ('COMBAT_DECISION_CONFIRM','결정','commit_selected_response'),('COMBAT_NEXT_TURN','다음 턴','navigation'),
    ('COMBAT_RESULT_CONFIRM','결과 확인','navigation'),('COMBAT_HISTORY','전투 기록','history_menu')]
battle_rows=[{'id':key,'text':text,'stage':stage,'status':'demo_current_final_battle','source':
    'Assets/_UDT3/Scripts/Debug/MemoryCombatPlayTest.FourMenus.cs' if key in ['COMBAT_EXECUTION','COMBAT_INSIGHT','COMBAT_CONNECTION','COMBAT_MEMORY_MENU','COMBAT_MEMORY_CONFIRM','COMBAT_MEMORY_BACK'] else
    'Assets/_UDT3/Scripts/Debug/MemoryCombatPlayTest.cs','proposal':[],'recommended_weight':0,
    'reason':'승리 조건·상성·남은 여유·카드 보유량에 따른 전략 선택 또는 진행 UI다. 실행=S/T, 통찰=N/T, 연결=E/F로 치환하지 않는다. 정보와 자원이 동일한 상황의 반복 행동 경향을 별도 연구할 수는 있으나 현재 MBTI 가산 근거는 약하다.'} for key,text,stage in battle]
battle_data=json.loads((ROOT/'Assets/_UDT3/Resources/Combat/DemoFirstEncounter.json').read_text(encoding='utf-8-sig'))
for i,action in enumerate(battle_data['actions']):
    battle_rows.append({'id':'DEMO_ENEMY_TURN_'+str(i+1),'text':action['title'],'description':action['description'],'enemy_axis':action['axis'],
        'stage':'enemy_nonplayer_action','status':'demo_current_final_battle','source':'Assets/_UDT3/Resources/Combat/DemoFirstEncounter.json',
        'is_player_choice':False,'recommended_weight':0,'reason':'적의 행동은 플레이어 선택이 아니며 의뢰/퀘스트 행위나 플레이어 성향 증거로 수집하지 않는다.'})
explore_only=[{'id':key,'text':text,'status':'exploration_only_disabled_in_demo','recommended_weight':0,
    'source':'Assets/_UDT3/Scripts/Debug/MemoryCombatPlayTest.ExplorationControls.cs',
    'reason':'현재 데모 마지막 전투에는 이 버튼이 나타나지 않는다. 탐방 전투에서만 유효하며 전투/회피 역시 자원과 위험에 따른 선택이다.'}
    for key,text in [('EXPLORATION_FIGHT','싸운다'),('EXPLORATION_FLEE','도망친다'),('EXPLORATION_ESCAPE_TURN','도망치기')]]

evidence={
    'title':'v119 Core/event and MBTI coverage audit','date':'2026-10-27','status':'review_only_no_runtime_or_scoring_changes',
    'scope_notes':[
        '현재 새 회차 C01 진입은 C01ContentVersionResolver.ForNewEntry가 C01_SequentialV3로 대체한다. 기존 저장은 원래 definition을 보존한다.',
        '04_InGame.unity는 Full18 Catalog와 Full18 Schedule을 참조한다. 이것은 18개 최종 개편 원고의 데모 도달/최종 검수 완료를 뜻하지 않는다.',
        '현재 Demo/ExperiencePolicy는 demo=true. C01 완료 후 DemoCombatFlow가 첫 전투를 시작하며 7턴 완료 후 엔딩/타이틀로 돌아간다. C02~C18은 현재 일반 데모 동선으로 도달하지 않는다.',
        '생활 선택지의 코어 제외와 엔딩 합산의 코어 제외는 다르다. 현재 TypePreview는 코어 StyleState도 합산한다.',
        '본 파일은 선택지 발췌 목록과 연결 상태 검토이며 승인 원고 전문이나 콘텐츠 승인을 대체하지 않는다.'],
    'current_demo_core':active,'scheduled_catalog_definitions':scheduled,
    'demo_battle':battle_rows,'exploration_only_battle_controls':explore_only,
    'existing_demo_inference':{
        'source':'Assets/_UDT3/Scripts/Runtime/DemoLifeTendency.cs','rules_source':source(rules_path),
        'life_rule_entries':len(rules['entries']),'life_rule_nonzero_options':len(nonzero),
        'nonzero_option_counts_by_side':rule_counts,'nonzero_option_counts_by_axis':question_counts,
        'question_deduplication':True,'npc_axis_cap':rules['npcAxisCap'],'core_weight':rules['coreWeight'],
        'style_state_weight_per_observation':1,'style_fitness_used_for_demo_points':False,
        'live_style_observation_limit':'at most one per event; duplicate operation/event rejected',
        'type_decision':'for each EI/SN/TF/JP pair larger count wins; tie or no evidence -> ?; no minimum observation count or confidence threshold',
        'job_decision':'PrimarySelections mode by jobId, ties -> empty/fallback sentence; job independent from type',
        'new_c01_job_labels':['제작자','수호자','교역가','전달자'],
        'current_c01_axis':'JP only, one observation per completed event; J+2 or P+2 in ending',
        'full18_declared_style_sets_by_event':axis_by_event,
        'effective_full18_style_set_counts_by_axis_with_c01_v3':effective_axis_counts,
        'fresh_demo_axis_bias':'Current fresh C01V3 runs have no positive S or T evidence rules. Life has N1/F1 but no S/T; C01 supplies JP only. Legacy saves with older Core style evidence can differ.',
        'double_counting_risk':'do not add already-recorded Core choices to LifeChoiceEvidenceV1 as new observations'},
    'counts':{'current_demo_core_options':active['option_count'],'current_demo_core_choice_groups':8,
        'current_demo_responsibility_options':4,'current_demo_style_options':8,'current_demo_gate_options':6,
        'per_run_decision_groups_minimum':2,'per_run_decision_groups_maximum':4,
        'scheduled_catalog_events':len(scheduled),'scheduled_catalog_options':sum(e['option_count'] for e in scheduled),
        'effective_catalog_options_with_current_c01':active['option_count']+sum(e['option_count'] for e in scheduled if e['event_id']!='EV_CORE_C01'),
        'battle_player_controls':len(battle),'battle_enemy_actions_nonchoices':len(battle_data['actions'])},
    'recommendations':[
        '기존 Core Style 선택의 한 번 기록은 보존하고, 생활 측의 제안 점수는 별도 evidence namespace에서 검토한다.',
        'Core 책임·직업 역할과 BASIC/DEEP 능력 사용에는 추가 MBTI 점수를 주지 않는다. 역할/능력 선호와 성격 축을 분리한다.',
        '현재 C01만으로 JP를 관측하고 EI/SN/TF는 생활에서 공급해야 한다. 한 번의 약한 관찰만으로 확정하는 현재 TypePreview는 게임적 경향값이지 검사가 아니다.',
        '게임적 허용으로 매핑 범위를 넓히더라도 중립0, 강제/잠김 선택 제외, 분기·NPC·같은 질문 반복 상한, 축별 증거량 공개를 유지한다.',
        '싸운다/도망친다를 E/I 또는T/F로 판정하거나 적의 행동문구를 플레이어 성향/퀘스트 수집 사건으로 취급하지 않는다.']}
OUT.mkdir(parents=True,exist_ok=True)
(OUT/'core_inventory.json').write_text(json.dumps(evidence,ensure_ascii=False,indent=2),encoding='utf-8')
notes='''v119 Core/MBTI 연결 현황 — 검토만, 게임 수정 없음

현재 C01 v3: 책임 선택4 + 분기별 J/P선택8 + 능력 gate3의 수행/계속6 = 18옵션(선택그룹8).
1회 플레이는 책임1회 + 방법1회 + 조건에 따라 능력0~2회로2~4개 그룹을 선택한다.
책임직업4종은 제작자/수호자/교역가/전달자다. 성격과 직업은 별도 축이다.
네 책임분기의 방법 선택은 전부 JP축이다. 이 이벤트가 끝나면 그중1개 StyleObservation만 기록되어 엔딩에 J+2 또는P+2를 공급한다.
gate는 재주16,재주28,체력16이다. 능력/잠금/최적화에 따른 옵션이므로 추가MBTI0점을 권고한다.

장편 자료와 현재 데모 구분
04_InGame.unity는CoreEventCatalog_Full18와LifeCoreSchedule_Full18를연결한다.
새 C01진입은C01ContentVersionResolver가SequentialV3로대체하며기존저장은그정의를유지한다.
C02~C18의개별Phase7자료와고정/시드후보일정은존재하나현재데모는C01후첫전투7턴에서엔딩으로가므로도달하지않는다.
18개콘텐츠의최신원고최종검수완료로확대해석하지않는다.

기존 엔딩 추론
생활 규칙은질문당한번과NPC×축cap2,Core StyleState에는coreWeight2를합산한다.
코어선택을생활표에재등록하면이중가산이된다. 이전'생활선택지표에서코어제외'와'엔딩에서코어를배제'를구분해야한다.
StyleState자체관찰가중치1이며fitness3은엔딩2점계산에곱해지지않는다.
동점/미관측은?,한쪽1점만있어도현재는글자가출력된다.관찰개수최소치/확신도/백분율은없다.
직업은JobEvidenceState의최빈책임직업이다.동률은직업가능성표시대신유보문구다.

데모 마지막 전투
실행/통찰/연결을선택하고기억카드로강화한뒤결정한다.진행/기록열람은0점이다.
싸운다/도망친다/턴도주는탐방전투전용이며현재데모마지막전투에는없다.
적의7행동은플레이어선택이아니며성향이나의뢰획득기록으로수집하지않는다.

증거와개별선택문구전체는core_inventory.json에있다.이는선택지발췌목록이며승인원고전문대체가아니다。
'''
notes+='\nCOUNTS '+json.dumps(evidence['counts'],ensure_ascii=False)+'\nNONZERO LIFE '+json.dumps(rule_counts,ensure_ascii=False)+'\n'
notes+='현재 새 데모 회차의 편향: 생활 유득점 선택지는 E3/I4/N1/J1/F1, S/T/P는0이다. 새 C01V3는JP만공급하므로 새회차데모의현재규칙으로S와T는도출할수없다. 구형Core이력이남아있는저장은별도다.\n'
notes+='EFFECTIVE FULL18 AXIS SETS '+json.dumps(effective_axis_counts,ensure_ascii=False)+'\n'
notes+='\n현재 C01 v3 선택지 전체(분기 전체 목록이며 1회 플레이 선택 수 아님)\n'
for option in active['options']:
    notes+=option['id']+' | '+option['stage']+' | '+option['text']+' | 기존성향: '+str(option.get('side','0'))+'\n'
notes+='\n장편 카탈로그 연결 정의 목록(현재 데모 도달은 C01뿐)\n'
for event in effective_events:
    notes+=event['event_id']+' | '+event['title']+' | 옵션 '+str(event['option_count'])+' | nodes '+str(event['node_count'])+' | '+event['status']+'\n'
(OUT/'core_notes.txt').write_text(notes,encoding='utf-8')
print(json.dumps({'counts':evidence['counts'],'life_nonzero_by_side':rule_counts,'full18_style_axes':axis_by_event},ensure_ascii=False))
