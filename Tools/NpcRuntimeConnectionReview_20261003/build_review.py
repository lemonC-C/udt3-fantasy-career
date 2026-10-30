"""Build owner-review candidates from the audited source edition. Never writes Assets or Save."""
from pathlib import Path
import json, re, hashlib, collections

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(__file__).resolve().parent
SOURCE = ROOT / 'Tools/NpcLifeDialogueRestored_20261003/출처와_원고색인.json'
INDEX = json.loads(SOURCE.read_text(encoding='utf-8'))
STATUS = 'CANDIDATE_ONLY_NOT_OWNER_ADOPTED_NOT_REGISTERED'
ROLES = {
 '이드로':('CHIEF','IDRO-1F',['VILLAGE_WORK','CHIEF_WORK','LOOKING_AROUND']),
 '뵈뵈':('HERBALIST','PHOEBE-F',['TALK','FRESH_HERBS','LOOK_AROUND']),
 '브나야':('GUARD','BEN-F',['SIGN','REPORT','PASSING']),
 '바룩':('SCRIBE','BARUCH-F',['RECORDS','FIND_RECORDS','READ_NOTICE']),
 '요안나':('STOREKEEPER','JOANNA-F',['ASK_SUPPLIES','LOOK_AROUND','LABELS']),
 '루디아':('MERCHANT','LYDIA-F',['LOCAL_CLOTH','BROWSE','REQUEST_ITEM']),
 '마르다':('INNKEEPER','MARTHA-F',['MEAL','SEAT','TRAVELERS']),
 '후람':('BLACKSMITH','HURAM-F',['SMALL_PARTS','REPAIR','WATCH_WORK']),
 '다비다':('TAILOR','TABITHA-F',['BAG_REPAIR','WATCH_WORK','ALTERATION']),
 '디도':('INSTRUCTOR','TITUS-F',['LESSONS','WATCH','ASK_TRAINING']),
 '에단':('HUNTER','ETHAN-F',['OUTSIDE','WORK','WATCH_MAINTENANCE']),
 '로다':('MUSICIAN','RHODA-F',['SONG','LISTEN','STRINGS']),
}

def dump(name, data):
    (OUT/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

def coordinate(row):
    return {k:v for k,v in row.items() if k!='text'}

def parse_lines(entry, start, end, pipe):
    rows=entry['rows']; result=[]; i=start
    while i<end:
        text=rows[i]['text']; beginning=i
        if not text.strip(): i+=1; continue
        if pipe:
            assert ' | ' in text, (entry['sourceLabel'],i,text)
            speaker,body=text.split(' | ',1); i+=1
            # Retain PDF wrapping verbatim. Do not guess missing spaces or polish dialogue.
            while i<end and rows[i]['text'].strip() and ' | ' not in rows[i]['text']:
                body+='\n'+rows[i]['text']; i+=1
        else:
            speaker=text; i+=1
            assert i<end, (entry['sourceLabel'],beginning)
            body=rows[i]['text']; i+=1
        assert speaker in [entry['npc'],'나','연출','주민'], (entry['sourceLabel'],speaker)
        role=ROLES[entry['npc']][0]
        kind='Narration' if speaker=='연출' else 'Dialogue'
        # Presentation-only local key; no new global NPC identity, relation, memory, or registry entry.
        speaker_id='' if kind=='Narration' else ('PLAYER' if speaker=='나' else
            'LOCAL:resident' if speaker=='주민' else 'NPC_'+role)
        result.append({'speakerKind':kind,'speakerId':speaker_id,'speakerLabel':speaker,'text':body,
                       'sourceRows':[coordinate(r) for r in rows[beginning:i]],
                       'sourceRowIndices':list(range(beginning,i))})
    return result

def parse_scene(entry):
    lines=[r['text'] for r in entry['rows']]; label=entry['sourceLabel']
    if label=='IDRO-1F':
        ranges=[(2,10),(15,22),(23,34),(35,42),(43,46)]
        choice_rows=[11,12,13]; pipe=True
    elif label=='PHOEBE-F':
        ranges=[(3,8),(13,16),(17,20),(21,24),(25,27)]
        choice_rows=[9,10,11]; pipe=True
    elif label=='ETHAN-F':
        ranges=[(6,10),(17,19),(21,24),(26,29),(31,32)]
        choice_rows=[12,13,14]; pipe=True
    else:
        opening=lines.index('도입')+1
        choose=next(i for i,s in enumerate(lines) if s.startswith('대화 선택 /'))
        replies=[next(i for i,s in enumerate(lines) if s.startswith('선택 '+str(n)+' 이후')) for n in [1,2,3]]
        close=lines.index('공통 마무리')
        note=next(i for i,s in enumerate(lines) if s.startswith('작성·연결 메모'))
        ranges=[(opening,choose),(replies[0]+1,replies[1]),(replies[1]+1,replies[2]),(replies[2]+1,close),(close+1,note)]
        choice_rows=[choose+2,choose+4,choose+6]; pipe=False
    blocks=[parse_lines(entry,a,b,pipe) for a,b in ranges]
    choices=[]
    for i in choice_rows:
        text=re.sub(r'^\d+\.\s*','',lines[i])
        choices.append({'text':text,'sourceRow':coordinate(entry['rows'][i]),'sourceRowIndex':i})
    assert len(choices)==3 and all(blocks)
    return blocks,choices

def runtime_line(line):
    return {k:line[k] for k in ['speakerKind','speakerId','speakerLabel','text']}

all_ids=[]; connections=[]; files=[]
for npc,(role,label,choice_names) in ROLES.items():
    entry=next(e for e in INDEX['entries'] if e['sourceLabel']==label)
    blocks,choices=parse_scene(entry)
    stem=role+'_FIRST_VISIT'; scene='DLG_'+stem
    node_names=['OPEN','CHOICE','REPLY_01','REPLY_02','REPLY_03','CLOSE']
    node_ids={n:'N_'+stem+'_'+n for n in node_names}
    choice_ids=['CH_'+stem+'_'+n for n in choice_names]
    ids=[{'id':scene,'kind':'DialogueScene'}]+[{'id':node_ids[n],'kind':'DialogueNode'} for n in node_names]+[
        {'id':c,'kind':'DialogueChoice'} for c in choice_ids]
    for item in ids: item.update({'status':STATUS,'npc':npc,'sourceLabel':label})
    all_ids.extend(ids)
    nodes=[]
    for position,block in zip(['OPEN','REPLY_01','REPLY_02','REPLY_03','CLOSE'],blocks):
        nodes.append({'nodeId':node_ids[position],'kind':'End' if position=='CLOSE' else 'Lines',
            'lines':[runtime_line(l) for l in block],'choices':[],
            'nextNodeId':'' if position=='CLOSE' else node_ids['CHOICE'] if position=='OPEN' else node_ids['CLOSE']})
    nodes.insert(1,{'nodeId':node_ids['CHOICE'],'kind':'Choice','lines':[],
        'choices':[{'choiceId':choice_ids[i],'text':choices[i]['text'],'nextNodeId':node_ids['REPLY_%02d'%(i+1)]} for i in range(3)],'nextNodeId':''})
    definition={'schemaVersion':1,'contentVersion':1,'sceneId':scene,'npcId':'NPC_'+role,
        'activityId':'ACT_VISIT_'+role,'openingNodeId':node_ids['OPEN'],'requiredStage':0,
        'requiresKnownFirstGeneralConversation':True,
        'completionGlobalTagId':'TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED','nodes':nodes,
        'authoringMetadata':{'title':entry['title'],'stableIdApprovalStatus':STATUS,
            'contentApprovalStatus':'OWNER_APPROVED_CONTENT_LOCK_20260930','sourceLabel':label,
            'sourceIndexSha256':hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
            'sourceApprovalPages':entry.get('approvalPages',[]),
            'productionEnabled':False,'requiresIndependentPromotionAfterOwnerIdAdoption':True,
            'presentationLocalSpeakerKeys':['LOCAL:resident'] if npc in ['이드로','루디아'] else [],
            'localSpeakerKeyContract':'LOCAL:resident is a scene-local display role, never an NPC registry, relation, memory or Save identity.',
            'requiredContext':'Actual first general conversation after onboarding, Stage 0, NPC present/not urgent, authored setting true. No inferred past history.',
            'saveVersionChange':False}}
    name=role.lower()+'-first-visit.CANDIDATE.json'
    dump(name,definition); files.append(name)
    connection={'npc':npc,'role':role,'sourceLabel':label,'title':entry['title'],'candidateSceneId':scene,
        'status':STATUS,'candidateFile':name,'sourceRows':entry['rows'],
        'nodes':dict(zip(['OPEN','REPLY_01','REPLY_02','REPLY_03','CLOSE'],blocks)),
        'choices':[dict(c,candidateId=choice_ids[i],responseNodeId=node_ids['REPLY_%02d'%(i+1)],closingNodeId=node_ids['CLOSE']) for i,c in enumerate(choices)],
        'runtimeLimitations':['Exact Stage 0; never downgrade existing Stage 1-3','One choice and one shared ending supported',
            'General-context/presence/world-setting provider remains required','Completed receipt alone does not grant conversation completion or Trust',
            'No familiarity or Trust value invented'],
        'firstVisitRequiredConditionRows':[r for r in entry['rows'] if r['text'].startswith('첫 일반 방문.')],
        'sourceNotes':entry.get('notes',[])}
    connections.append(connection)

assert len(all_ids)==120 and len({i['id'] for i in all_ids})==120
reused=['PLAYER','TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED']
for role,_,_ in ROLES.values(): reused+=['NPC_'+role,'ACT_VISIT_'+role]
dump('stable-id-candidates.json',{'status':STATUS,'scope':'12 first general visits only, excludes mandatory Idro onboarding and already-approved Gaius',
     'counts':{'scenes':12,'nodes':72,'choices':36,'total':120},'newOperations':0,'newMemoryOrTrustIds':0,
     'newGlobalNpcIds':0,'saveVersionChange':False,'reusedIds':reused,'entries':all_ids})
dump('first-visit-connections.json',{'status':STATUS,'contentSource':str(SOURCE),'scenes':connections})

inventory=[]
for e in INDEX['entries']:
    first=e['sourceLabel'] in [v[1] for v in ROLES.values()]
    disposition='FIRST_GENERAL_VISIT_CANDIDATE' if first else 'EXISTING_APPROVED_GAIUS_VOLUME' if e['kind']=='approved_volume' else 'SOURCE_ONLY_FUTURE_CONNECTION'
    inventory.append({'npc':e['npc'],'sourceLabel':e['sourceLabel'],'title':e['title'],'unitKind':e['kind'],
        'disposition':disposition,'sourceRows':len(e['rows']),'sources':sorted(set(r['source'] for r in e['rows'])),
        'approvalPages':e.get('approvalPages',[]),'runtimeStableId':None,
        'candidateRuntimeStableId':None if not first else 'DLG_'+ROLES[e['npc']][0]+'_FIRST_VISIT'})
dump('scene-inventory.json',{'status':'READ_ONLY_CONNECTION_INVENTORY','unitCounts':dict(collections.Counter(e['kind'] for e in INDEX['entries'])),
     'countsByNpc':INDEX['counts'],'entries':inventory,'gaiusAuxiliaryStatus':'12 source-preserved units; version alignment/Service UI treatment pending',
     'gaiusAuxiliary':INDEX['gaiusAuxiliary']})

report=['# 13 NPC 일반 방문 연결 검토 — 2026-10-03','','**신규 영구 ID 120개는 모두 승인 전 후보다. 등록·Unity 반영·Save 쓰기를 하지 않았다.**',
 '대사 콘텐츠는 기존 2026-09-30 전체 승인과 최종 패치를 유지한다. 대사 재승인 요청이 아니라 저장에서 참조할 12장면·72진행 노드·36선택 ID의 채택 대상이다.',
 '', '## 다음 구현 범위', '',
 '기존 가이오 첫 일반 방문과 같은 구조로 나머지 12명의 첫 일반 방문을 준비했다. 이드로의 게임 시작 필수 온보딩은 제외하고 `IDRO-1F`만 포함한다. 각 장면은 도입 → 원문 선택3개 → 선택한 응답 하나 → 공통 마무리 순서다.',
 '가장 작은 실제 연결 단위는 뵈뵈 첫 일반 방문 1장면(10개 ID)이다. 12장면 전체 후보는 120개다. 일괄 채택하더라도 1장면 검증 후 같은 형식을 차례로 확장한다.',
 '', '## 현재 Runtime에서 이미 지원하는 범위', '',
 '- `RoutineDialogueDefinition`: 선택 노드 정확히1개·End 정확히1개·순환 없음·빈 대사 없음·모든 분기 도달 검사.',
 '- `RoutineDialogueSession`: 활동 정산 receipt 소유권, 실제 Stage0, 알려진 대화 이력, 해당 NPC 첫 대화 여부, 중복 완료 방지, 선택·대사 위치 저장/재개.',
 '- 완료 효과는 기존 `TAG_LIFE_ROUTINE_CONVERSATION_COMPLETED`만 재사용한다. 메뉴/방문카드 클릭·Core 완료는 대화 완료로 기록하지 않는다.',
 '- 새 Operation·Memory·Trust·전역 NPC ID를 만들지 않는다. 저장 구조를 바꾸지 않는 범위이므로 이 후보는 SaveVersion9 유지다.',
 '', '## 이미 LOCK된 값과 남은 조건', '',
 '| 항목 | 판정 |', '|---|---|',
 '| 13 NPC 및 방문활동 ID·PLAYER·일반 대화 완료 태그 | 기존 Registry/Owner 승인 재사용 |',
 '| 첫 방문 대사·선택·분기·명시 연출 | 기존 CONTENT LOCK 원문만 사용 |',
 '| 나머지12 첫 방문 Scene/Node/Choice Stable ID | 아래120개 후보, Owner 채택 전 등록 금지 |',
 '| 같은 NPC 방문1·2회 효과,3회부터 효과0 | 관계 정본 LOCK. 이번 첫 방문 runner가 관계 효과를 지급한다는 뜻 아님 |',
 '| Familiarity 정확 threshold·승급식·최초Trust 경로 | 미확정. 새 수치·Core 자동Trust 부여 금지 |',
 '| 첫 필수 온보딩 이후라는 실제 상태·NPC 부재/긴급업무·장면 상황 | 현재 프로토타입은 명시 입력. 최종게임 상태 공급 필요 |',
 '| 이드로·루디아 도입의 주민 발화 | 원문 그대로 보존. `LOCAL:resident`는 그 장면 안의 표시 역할이며 14번째 NPC/영구ID가 아님 |',
 '', '주민 표시 역할은 `RoutineDialogueLine.speakerId`의 로컬 토큰으로만 둔다. 현재 Save는 definition.npcId와scene/node/choice를 저장하고 행의speakerId를 저장하지 않는다. NPC 관계·기억·초상화 조회에 이 토큰을 사용하지 않는다. 실제 데이터 채택 시 generic 표시 역할 계약을 문서화해야 한다.',
 '', '## 장면별 후보와 분기 연결', '',
 '| NPC / 원고 | 후보 Scene | 신규 수 | 원문 출처 |','|---|---|---:|---|']
for c in connections:
    pages=sorted(set(r['page'] for r in c['sourceRows'] if 'page' in r))
    where=('개발 단계 확인 채팅PDF ' if c['npc'] in ['이드로','뵈뵈'] else '통합v0.5 PDF ')+','.join(map(str,pages))+'쪽' if pages else '에단v0.6 전문TXT'
    report.append(f"| {c['npc']} / {c['sourceLabel']} | `{c['candidateSceneId']}` | 10 | {where} |")
for c in connections:
    stem=c['role']+'_FIRST_VISIT'
    report+=['',f"### {c['npc']} — {c['title']}",'',f"`N_{stem}_OPEN` → `N_{stem}_CHOICE`",'', '| 원문 선택 / ID 후보 | 응답 연결 |', '|---|---|']
    for ch in c['choices']:
        report.append(f"| {ch['text']}<br>`{ch['candidateId']}` | `{ch['responseNodeId']}` → `N_{stem}_CLOSE` |")
    if c['firstVisitRequiredConditionRows']:
        report+=['','장면 조건: '+ ' '.join(r['text'] for r in c['firstVisitRequiredConditionRows'])]
report+=['','## 가이오 보조12편의 좁은 쟁점','',
 '본문 자체는 보존돼 있다. `GAIUS-SERVICE`의 “안내된 활동을 계획에 넣는다.” / “지금은 이야기만 나눈다.”는 선택표와 `나` 발화 양쪽에 들어 있다. 이를 플레이어가 말하는 대사로 읽으면 실제 발화와 UI 행동을 분리한다는 후속 기준과 충돌한다.',
 '최소 검토안은 기존 문장을 고치지 않고 UI 행동 문구로만 표시하는 것이다. `나` 발화 행은 원문 부록에 그대로 남기되 게임 발화로 출력하지 않는다는 표시 계약이 필요하다. 새 주인공 대사를 만들거나 기존 행을 조용히 삭제하지 않는다. 이 조정은 이번 첫 방문120개 ID에 포함되지 않으며 실제 활동 내용·진행 시점·비용이 없는 상태에서는 실행 버튼을 만들지 않는다.',
 '', '## 검증 및 후속 경계', '',
 '기계 검증 결과는 `NpcRuntimeConnectionReview_20261003/validation.json`에 기록한다. 후보 JSON은 Tools 폴더에만 있으며 Resources에 복사되지 않았다. 파일 안의 `productionEnabled:false` 표지만으로 로더가 차단하는 것은 아니므로 승인 전 Resources 이동은 금지한다.',
 '12장면36분기 도달·원문행 연결·기존 ID 충돌을 검사한다. 실제 Unity 저장/재개와 Core 회귀 검증은 데이터 채택 후 별도로 수행한다. 현재 프로토타입의 NPC present/notUrgent=true를 실제 부재/긴급 상태 확인 완료로 해석하지 않는다.',
 '', '근거: `Assets/_UDT3/Scripts/Core/RoutineDialogueDefinition.cs`, `Assets/_UDT3/Scripts/Runtime/RoutineDialogueSession.cs`, `Assets/_UDT3/Scripts/State/RoutineDialogueState.cs`, `Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs`, `Tools/GAIUS-FIRST-VISIT-STABLE-ID-ADDENDUM.json`, `Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json`, `Tools/NpcFinalAudit_20261003/notion-relation.json`, `notion-firsttrust.json`, `Tools/NpcApprovedSources/notion-stable-id-registry.json`.',
 '', '[전체 승인 대장](https://app.notion.com/p/3eb5072731a78136acc7c4d88e37cf3f) · [관계 정본](https://app.notion.com/p/3d65072731a78155bec9ee552de6b68a) · [Stable ID Registry](https://app.notion.com/p/3da5072731a78130b8d4f9693ad11910)', '']
(ROOT/'Tools/NPC13-RUNTIME-CONNECTION-REVIEW.md').write_text('\n'.join(report),encoding='utf-8')

checks=[]
for file,c in zip(files,connections):
    d=json.loads((OUT/file).read_text(encoding='utf-8')); nodes={n['nodeId']:n for n in d['nodes']}
    assert len(nodes)==6 and sum(n['kind']=='Choice' for n in nodes.values())==1 and sum(n['kind']=='End' for n in nodes.values())==1
    assert nodes[d['openingNodeId']]['nextNodeId'] in nodes
    choice=next(n for n in nodes.values() if n['kind']=='Choice')
    seen=set([d['openingNodeId'],choice['nodeId']]); paths=[]
    for option in choice['choices']:
        n=nodes[option['nextNodeId']]; end=nodes[n['nextNodeId']]
        assert n['kind']=='Lines' and end['kind']=='End' and len(n['lines'])>0 and len(end['lines'])>0
        seen.update([n['nodeId'],end['nodeId']]); paths.append([d['openingNodeId'],choice['nodeId'],n['nodeId'],end['nodeId']])
    assert len(seen)==len(nodes)
    # Every displayed line preserves the audited source speaker/text, including wrapped PDF rows.
    for block_name,block in c['nodes'].items():
        expected=nodes['N_'+c['role']+'_FIRST_VISIT_'+block_name]['lines']
        assert expected==[runtime_line(l) for l in block]
        for line in block:
            raw=[c['sourceRows'][i]['text'] for i in line['sourceRowIndices']]
            if ' | ' in raw[0]: original=raw[0].split(' | ',1)[1]+('' if len(raw)==1 else '\n'+'\n'.join(raw[1:]))
            else: original=raw[1]
            assert original==line['text']
    checks.append({'npc':c['npc'],'sourceLabel':c['sourceLabel'],'graph':'PASS','sourceRowPreservation':'PASS','branches':3,'paths':paths,
        'lineCount':sum(len(n['lines']) for n in nodes.values()),'candidateSha256':hashlib.sha256((OUT/file).read_bytes()).hexdigest()})
existing=set()
for f in (ROOT/'Assets/_UDT3').rglob('*.json'):
    existing.update(re.findall(r'"((?:DLG|N|CH)_[A-Z0-9_]+)"',f.read_text(encoding='utf-8-sig')))
for f in [ROOT/'Tools/GAIUS-FIRST-VISIT-STABLE-ID-ADDENDUM.json',ROOT/'Tools/GAIUS-ALL-STABLE-ID-ADDENDUM.json']:
    existing.update(re.findall(r'"((?:DLG|N|CH)_[A-Z0-9_]+)"',f.read_text(encoding='utf-8-sig')))
collisions=sorted(existing.intersection(i['id'] for i in all_ids))
assert not collisions,collisions
dump('validation.json',{'status':'PASS_CANDIDATE_SOURCE_AND_GRAPH_CHECKS_ONLY','scenes':12,'branches':36,'newCandidateIds':120,
     'duplicateCandidateIds':0,'existingIdsCollisions':collisions,'newGlobalNpcIds':0,'newOperations':0,'productionActivated':False,
     'unitySaveOrPlaymodeTest':'NOT_RUN_CANDIDATE_ONLY','localDisplayRoleUsedIn':['IDRO-1F','LYDIA-F'],'details':checks})
print(json.dumps({'status':'PASS','candidateIds':120,'scenes':12,'branches':36,'files':files},ensure_ascii=False))
