"""Adopt approved Stage0 content under Owner's explicit implementation delegation.
No authored prose is generated. Every displayed line/choice retains source row coordinates.
"""
import collections, hashlib, json, re, sys, uuid
from pathlib import Path
sys.stdout.reconfigure(encoding='utf-8')
ROOT=Path(__file__).resolve().parents[1]
SOURCE=ROOT/'Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json'
OUT=ROOT/'Tools/Npc13Stage0Verification_20261003'
DEST=ROOT/'Assets/_UDT3/Resources/Npc13SituationTests'
ROLES={'이드로':'CHIEF','뵈뵈':'HERBALIST','브나야':'GUARD','바룩':'SCRIBE','요안나':'STOREKEEPER','루디아':'MERCHANT',
       '마르다':'INNKEEPER','후람':'BLACKSMITH','다비다':'TAILOR','디도':'INSTRUCTOR','에단':'HUNTER','로다':'MUSICIAN'}
MICRO={'IDRO':[1,2,5],'PHOEBE':[1,4],'BEN':[1,5],'BARUCH':[1],'JOANNA':[1],'LYDIA':[1],
       'MARTHA':[1,5],'HURAM':[1],'TABITHA':[1],'TITUS':[1,5],'ETHAN':[1,4],'RHODA':[1]}
IDRO={
 'IDRO-S0A':([(2,6),(12,20),(22,27),(29,36),(37,41)],[(7,8),(8,9),(9,10)]),
 'IDRO-S0B':([(3,8),(16,22),(24,29),(31,39),(41,43)],[(10,11),(11,12),(12,14)]),
 'IDRO-S0C':([(2,12),(17,21),(22,26),(27,31),(32,37)],[(13,14),(14,15),(15,16)]),
 # Chat page399 explicitly says '기존 공통 마무리 교체' before normalizedLine23.
 'IDRO-S0D':([(2,5),(13,21),(23,29),(31,36),(36,42)],[(7,8),(8,9),(9,11)])}
SPEAKERS=list(ROLES)+['나','연출','주민 A','주민 B','주민','지나가던 주민']
SKIP={'화자 내용','화자/연출 내용'}
def write(p,v):
    p.parent.mkdir(parents=True,exist_ok=True)
    content=json.dumps(v,ensure_ascii=False,indent=2)+'\n'
    if not p.exists() or p.read_text(encoding='utf-8')!=content:p.write_text(content,encoding='utf-8')
def meta(p):
    m=Path(str(p)+'.meta')
    if not m.exists():m.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n'+('folderAsset: yes\nDefaultImporter:\n' if p.is_dir() else 'TextScriptImporter:\n')+'  externalObjects: {}\n',encoding='utf-8')
def speaker_start(t, inline=False):
    if t in SPEAKERS:return t,''
    for s in sorted(SPEAKERS,key=len,reverse=True):
        if t.startswith(s+' | '):return s,t[len(s)+3:]
        if inline and t.startswith(s+' '):return s,t[len(s)+1:]
    return None
def parse(e,a,b):
    rows=e['rows'];result=[];i=a
    while i<b:
        if not rows[i]['text'].strip() or rows[i]['text'] in SKIP:i+=1;continue
        match=speaker_start(rows[i]['text'],e['npc']=='이드로');assert match,(e['sourceLabel'],i,rows[i]['text'])
        sp,body=match;indices=[i];i+=1
        while i<b and not speaker_start(rows[i]['text'],e['npc']=='이드로') and rows[i]['text'] not in SKIP:
            if rows[i]['text'].strip():body+=('\n' if body else '')+rows[i]['text'];indices.append(i)
            i+=1
        assert body,(e['sourceLabel'],indices)
        role=ROLES[e['npc']]
        key='' if sp=='연출' else 'PLAYER' if sp=='나' else 'NPC_'+role if sp==e['npc'] else 'LOCAL:'+{'주민':'resident','주민 A':'resident_a','주민 B':'resident_b','지나가던 주민':'passing_resident'}[sp]
        result.append(dict(speakerKind='Narration' if sp=='연출' else 'Dialogue',speakerId=key,speakerLabel='' if sp=='연출' else sp,
                           text=body,sourceRowIndices=indices))
    assert result,(e['sourceLabel'],a,b)
    return result
def choice(e,a,b):
    text='\n'.join(r['text'] for r in e['rows'][a:b])
    return dict(text=re.sub(r'^(?:[123]\.|[①②③])\s*','',text),sourceRowIndices=list(range(a,b)))
def stop_note(text):
    return next((i for i,t in enumerate(text) if re.match(r'\[?(작성|편집)',t)),len(text))
def make_blocks(e):
    text=[r['text'] for r in e['rows']];label=e['sourceLabel'];is_micro='-M' in label
    if is_micro:
        if label=='IDRO-M01':return [parse(e,2,7)+parse(e,8,10)],[]
        if label=='IDRO-M02':return [parse(e,2,11)],[]
        if label=='IDRO-M05':return [parse(e,3,16)],[]
        start=next(i for i,t in enumerate(text[1:],1) if speaker_start(t))
        return [parse(e,start,stop_note(text))],[]
    if label in IDRO:
        ranges,choices=IDRO[label];return [parse(e,a,b) for a,b in ranges],[choice(e,a,b) for a,b in choices]
    if e['npc']=='뵈뵈':
        choose=text.index('선택');replies=[text.index(str(n),choose+4) for n in [1,2,3]];close=text.index('[공통]')
        ranges=[(2,choose)]+[(replies[i]+1,replies[i+1] if i<2 else close) for i in range(3)]+[(close+1,len(text))]
        return [parse(e,a,b) for a,b in ranges],[choice(e,choose+n,choose+n+1) for n in [1,2,3]]
    choose=next(i for i,t in enumerate(text) if re.match(r'\[?대화 선택',t))
    replies=[next(i for i,t in enumerate(text) if re.match(r'\[?선택 '+str(n)+r' 이후',t)) for n in [1,2,3]]
    close=next(i for i,t in enumerate(text) if re.match(r'(\[?공통|이하 공통)',t))
    start=next(i for i,t in enumerate(text[1:choose],1) if speaker_start(t))
    ranges=[(start,choose)]+[(replies[i]+1,replies[i+1] if i<2 else close) for i in range(3)]+[(close+1,stop_note(text))]
    options=[choice(e,choose+n,choose+n+1) for n in ([1,2,3] if e['npc']=='에단' else [2,4,6])]
    groups=[g for g in e['choiceGroups'] if g.get('choices')]
    assert len(groups)==1,(label,groups)
    assert [x['text'] for x in options]==[x['text'] for x in groups[0]['choices']],label
    return [parse(e,a,b) for a,b in ranges],options

def main():
    catalog=json.loads(SOURCE.read_text(encoding='utf-8-sig'));DEST.mkdir(parents=True,exist_ok=True);OUT.mkdir(parents=True,exist_ok=True);meta(DEST)
    ids=[];connections=[];excluded=[]
    for e in catalog['scenes']:
        if e['npc'] not in ROLES:continue
        label=e['sourceLabel'];prefix=label.split('-')[0]
        regular=bool(re.search(r'-S0[A-D]$',label));micro=bool(re.search(r'-M\d\d$',label))
        if not regular and not micro:continue
        if micro and int(label[-2:]) not in MICRO[prefix]:
            excluded.append(dict(npc=e['npc'],sourceLabel=label,reason='Stage1+ / higher relationship variant; outside approved Stage0 implementation scope',conditionRows=e['rows'][:6]));continue
        assert hashlib.sha256('\n'.join(r['text'] for r in e['rows']).encode()).hexdigest()==e['sourceTextSha256'],label
        blocks,choices=make_blocks(e);role=ROLES[e['npc']]
        stem=role+('_MICRO_'+label[-2:] if micro else '_STAGE0_ROUTINE_'+label[-1])
        scene='DLG_'+stem;names=['BODY'] if micro else ['OPEN','REPLY_01','REPLY_02','REPLY_03','CLOSE']
        nodes=[]
        for name,block in zip(names,blocks):
            nodes.append(dict(nodeId='N_'+stem+'_'+name,kind='End' if name in ['BODY','CLOSE'] else 'Lines',
                lines=[{k:v for k,v in line.items() if k!='sourceRowIndices'} for line in block],choices=[],
                nextNodeId='' if name in ['BODY','CLOSE'] else 'N_'+stem+('_CHOICE' if name=='OPEN' else '_CLOSE')))
        if not micro:nodes.insert(1,dict(nodeId='N_'+stem+'_CHOICE',kind='Choice',lines=[],choices=[dict(choiceId='CH_'+stem+'_OPTION_0'+str(i+1),text=ch['text'],nextNodeId='N_'+stem+'_REPLY_0'+str(i+1)) for i,ch in enumerate(choices)],nextNodeId=''))
        firstrow=min(x['sourceRowIndices'][0] for x in blocks[0]);conditions='\n'.join(r['text'] for r in e['rows'][1:firstrow] if r['text'].strip() and 'REVIEW' not in r['text'] and r['text'] not in ['도입','[도입]','[장면]','화자/연출 내용'])
        # The source opening supplies the explicit test setting where no separate condition paragraph exists.
        situation=(conditions+'\n' if conditions else '')+'\n'.join(x['text'] for x in blocks[0])
        definition=dict(schemaVersion=1,contentVersion=1,sceneId=scene,npcId='NPC_'+role,activityId='ACT_VISIT_'+role,
            openingNodeId=nodes[0]['nodeId'],requiredStage=0,requiresKnownFirstGeneralConversation=False,completionGlobalTagId='',repeatable=True,
            choiceFree=micro,avoidImmediateRepeat=micro,requiredCompletedSceneId='DLG_'+role+'_FIRST_VISIT',
            situationTitle=e['title'],situationText=situation,requiredVisitOrdinal=2 if micro else 1,nodes=nodes,
            authoringMetadata=dict(sourceLabel=label,sourceTextSha256=e['sourceTextSha256'],adoption='OWNER_DELEGATED_IMPLEMENTATION',
            effects='No new relation/Trust/Memory/Job/Style/resource effects',context='Explicit situation test only',notes=e['notes']))
        allids=[(scene,'DialogueScene')]+[(n['nodeId'],'DialogueNode') for n in nodes]+[(ch['choiceId'],'DialogueChoice') for n in nodes for ch in n['choices']]
        ids.extend(dict(id=id,kind=kind,sourceLabel=label,npc=e['npc']) for id,kind in allids)
        path=DEST/(stem+'.json');write(path,definition);meta(path)
        rendered={i for block in blocks for x in block for i in x['sourceRowIndices']}
        connection=dict(npc=e['npc'],sourceLabel=label,sceneId=scene,sourceRows=e['rows'],blocks=blocks,choices=choices,
            sourceTextSha256=e['sourceTextSha256'],asset=path.relative_to(ROOT).as_posix(),excludedSourceRows=[dict(index=i,**r) for i,r in enumerate(e['rows']) if i not in rendered],
            boundaryEvidence='Chat original p399: existing shared ending replacement begins normalizedLine23' if label=='IDRO-S0D' else 'Explicit source headings / Stage0 base variant')
        connections.append(connection)
    assert len(connections)==67,(len(connections),collections.Counter(x['npc'] for x in connections))
    assert len(ids)==len({x['id'] for x in ids})==518
    existing=set()
    for folder in ['RoutineDialogues','RoutineSituationTests','DialogueRehearsal']:
        for p in (ROOT/'Assets/_UDT3/Resources'/folder).glob('*.json'):
            existing.update(re.findall(r'"((?:DLG|N|CH)_[A-Z0-9_]+)"',p.read_text(encoding='utf-8-sig')))
    assert not existing.intersection(x['id'] for x in ids),'Stable ID collision'
    write(ROOT/'Tools/NPC13-STAGE0-STABLE-ID-ADDENDUM.json',dict(status='ADOPTED_UNDER_OWNER_DELEGATED_AUTHORITY',
        ownerReply='좋아 모든 작업에 대한 권한을 위임할게. 승인할테니 진행해보지.',scope='13 NPC Stage0 routines and Stage0 second-visit Micro; retain existing Gaius IDs',
        contentAuthority='2026-09-30 CONTENT LOCK + approved restored source edition',newSceneCount=67,newNodeCount=307,newChoiceCount=144,totalNewIds=518,
        sourceEditionSha256=hashlib.sha256(SOURCE.read_bytes()).hexdigest(),entries=ids))
    write(OUT/'connections.json',dict(status='SOURCE_MAPPED',scenes=connections,excludedHigherStageMicro=excluded))
    write(OUT/'source-validation.json',dict(status='PASS_SOURCE_GRAPH_MAPPING_ONLY',newScenes=67,newIds=518,regular=48,micro=19,
        totalWithExistingGaius=dict(npcs=13,scenes=73,regular=52,micro=21),displayedLines=sum(len(b) for s in connections for b in s['blocks']),
        sourceEditionSha256=hashlib.sha256(SOURCE.read_bytes()).hexdigest(),newOperations=0,newMemoryIds=0,saveVersion=10))
    print('Source import: 67 new scenes (48 regular + 19 Micro), 518 delegated IDs; including Gaius: 73 scenes / 13 NPCs.')
if __name__=='__main__':main()
