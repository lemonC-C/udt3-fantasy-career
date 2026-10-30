from pathlib import Path
import json,re,copy,hashlib
P=Path(__file__).parent
def read(n):return json.loads((P/n).read_text(encoding='utf-8'))
def write(n,d):(P/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sid=lambda s='':{'value':s}
sources=read('notion-sources.json'); excerpts=read('pdf-source-excerpts.json')
write('location-adoption.json',{'id':'LOC_COMMON_WAREHOUSE_DISPATCH','displayName':'공동창고 출고 구역','status':'OWNER_ADOPTED_NOT_LIVE_IMPORTED','ownerReplyExact':'승인할게. 진행해줘.','scope':'직전 최종 질문의 장소 ID 후보1개 채택','date':'2026-10-07'})
def rows(name):
    result=[]
    raw=sources[name]['text']
    if name=='responsibility':raw=raw.split('# C05')[1].split('# C06')[0]
    for row in re.findall(r'<tr>(.*?)</tr>',raw,re.S):
        cells=re.findall(r'<td>(.*?)</td>',row,re.S)
        if cells and (cells[0]=='C05' or name=='responsibility' and cells[0] in ['전령','상인','예언자','지도자']):result.append([c.replace('**','') for c in cells])
    return result
write('c05-table-source-rows.json',{n:rows(n) for n in ['responsibility','style']})
jobs=[('MESSENGER','전령','TF',['BASE']),('TRADER','상인','EI',['BASE','BASIC','DEEP']),('PROPHET','예언자','SN',['BASE','BASIC']),('LEADER','지도자','TF',['BASE'])]
d={'eventId':sid('EV_CORE_C05'),'coreOrder':5,'displayName':'없어진 목적지','contentSchemaVersion':2,'contentVersion':1,'locationId':sid('LOC_COMMON_WAREHOUSE_DISPATCH'),'openingNodeId':sid('N_C05_OPEN')}
for key in ['nodes','responsibilityChoiceSets','styleChoiceSets','statGates','resultOperations','dialoguePresentationBlocks','presentationTexts','completionPayloads']:d[key]=[]
def node(name,kind='SCENE',next='',choice='',ops=(),gate=''):
    d['nodes'].append({'nodeId':sid(name),'nodeType':sid(kind),'sceneLocationId':sid(),'dialogueBlockId':sid(),'sceneCueIds':[],'choiceSetId':sid(choice),'conditionRoutes':[sid(gate)] if gate else [],'resultOperationIds':[sid(x) for x in ops],'nextNodeId':sid(next)})
def text(source,text):d['presentationTexts'].append({'sourceId':sid(source),'text':text})
def line(text,label='연출',speaker=''):return {'speakerId':sid(speaker),'speakerLabel':label,'displayRole':'NARRATION' if label=='연출' else '', 'text':text}
def block(source,lines):
    if lines:d['dialoguePresentationBlocks'].append({'dialogueBlockId':sid(),'sourceNodeId':sid(source),'variants':[{'variantId':sid(),'priority':0,'conditionType':'ALWAYS','conditionKey':sid(),'conditionValue':'','secondaryConditionType':'','secondaryConditionKey':sid(),'secondaryConditionValue':'','fallback':True,'lines':lines}]})
def operation(id,type,key,value,choice):d['resultOperations'].append({'operationId':sid(id),'type':sid(type),'key':sid(key),'value':value,'sourceEventId':sid('EV_CORE_C05'),'sourceChoiceId':sid(choice)})
def payload(nodeid,result,depth='BASE'):
    d['completionPayloads'].append({'sourceResultNodeId':sid(nodeid),'resultStateId':sid(result),'statVariantId':sid(result if depth!='BASE' else ''),'notableMemoryTagIds':[],'storyRevealIds':[sid('REVEAL_C05_CURRENT_ERASURE_CONFIRMED')],'npcMemoryOperationId':sid(),'npcMemoryNpcId':sid(),'npcMemoryTagId':sid()})
node('N_C05_OPEN',next='N_C05_RESP');node('N_C05_RESP','RESPONSIBILITY_CHOICE',choice='SET_C05_RESP')
node('N_C05_COMMON_RESULT','RECONVERGE',next='N_C05_REVEAL');node('N_C05_REVEAL',next='N_C05_COMPLETE');node('N_C05_COMPLETE','COMPLETE')
pdf={e['physicalPage']:e['text'] for e in excerpts['excerpts']}
def pdf_lines(section):
    out=[]
    for label,txt in re.findall(r'(?m)^\s*(연출|나|가이오|요안나)\s+(.+)$',section):
        speaker={'나':'PLAYER','요안나':'NPC_STOREKEEPER','가이오':'NPC_COACHMAN'}.get(label,'')
        out.append(line(txt.strip().strip('“”'),label,speaker))
    return out
opening=pdf[36].split('COMMON OPENING · 스토리/대사/나레이션')[1].split('1차 Responsibility Choice')[0]
reveal=pdf[40].split('COMMON REVEAL · 모든 Branch 공통')[1].split('COMMON CLOSING')[0]
closing=pdf[40].split('COMMON CLOSING · 사건 마무리')[1].split('Continuity / Canon Guard')[0]
block('N_C05_OPEN',pdf_lines(opening));block('N_C05_REVEAL',pdf_lines(reveal)+pdf_lines(closing))
method=read('c05-current-source-sections.json')['methods']['verbatim']
rs=rows('responsibility'); styles=rows('style')
assert len(styles)==4
resp_options=[]; provenance=[]
for job,korean,axis,depths in jobs:
    prefix='N_C05_'+job+'_';choice='CHO_C05_RESP_'+job
    # Canonical current table columns are inspected by names, not UI letter position.
    matches=[r for r in rs if korean in r]
    assert len(matches)==1,(job,matches)
    r=matches[0]
    responsibility=r[1]
    resp_options.append({'choiceId':sid(choice),'branchId':job,'displayTextKey':sid(),'jobId':sid('JOB_'+job),'nextNodeId':sid(prefix+'ENTER')});text(choice,responsibility)
    operation('OP_C05_'+job+'_ADD_JOB','ADD_JOB_SELECTION','JOB_'+job,'',choice)
    node(prefix+'ENTER',next=prefix+'ANCHOR',ops=['OP_C05_'+job+'_ADD_JOB']);node(prefix+'ANCHOR',next=prefix+'STYLE')
    st=next(r for r in styles if r[1]==korean)
    section=re.search(r'(?m)^## \d+\. '+korean+r'[^\n]*\n([\s\S]*?)(?=^## \d|\Z)',method).group(1)
    trigger=re.search(r'\*\*Trigger:\*\* ([^\n]+)',section).group(1)
    block(prefix+'ANCHOR',[line(trigger)])
    node(prefix+'STYLE','STYLE_CHOICE',choice='SET_C05_'+job+'_STYLE_'+axis)
    options=[]
    for i,side in enumerate(axis):
        sc='CHO_C05_'+job+'_STYLE_'+side;ex=prefix+'EXECUTE_'+side
        options.append({'choiceId':sid(sc),'displayTextKey':sid(),'actionDescriptionKey':sid(),'styleSide':sid('STYLE_'+side),'nextNodeId':sid(ex)})
        text(sc,st[4+i]);operation('OP_C05_'+job+'_STYLE_'+side,'ADD_STYLE_OBSERVATION','AXIS_'+axis,'STYLE_'+side,sc)
        node(ex,next=prefix+('BASIC_GATE' if len(depths)>1 else 'RESULT_BASE'),ops=['OP_C05_'+job+'_STYLE_'+side])
        part=re.search(r'(?m)^### '+('A' if i==0 else 'B')+r'[^\n]*\n([\s\S]*?)(?=^### |\Z)',section).group(1)
        fields=dict(re.findall(r'- \*\*([^*]+):\*\* ([^\n]+)',part))
        # Only approved action/response content is shown. Guard and audit labels remain metadata.
        lines=[line(fields['Immediate Action']),line(fields['Execution']),line(fields['Response'])]
        if i==0:lines.append(line(fields['Basic Success']))
        else:
            first=re.search(r'(?m)^### A[^\n]*\n([\s\S]*?)(?=^### B)',section).group(1)
            success=dict(re.findall(r'- \*\*([^*]+):\*\* ([^\n]+)',first))['Basic Success']
            # Resolve "A와 동일" editorial cross-reference to the approved shared success.
            lines.append(line(success if fields['Basic Success'].startswith('A와 동일') else fields['Basic Success']))
        if 'Residue' in fields:lines.append(line(fields['Residue']))
        block(ex,lines)
        provenance.append({'node':ex,'source':sources['methods']['url'],'approvedFields':fields})
    d['styleChoiceSets'].append({'choiceSetId':sid('SET_C05_'+job+'_STYLE_'+axis),'branchId':job,'axis':sid('AXIS_'+axis),'fitness':3,'optionLeft':options[0],'optionRight':options[1]})
    for depth in depths:
        rn=prefix+'RESULT_'+depth;node(rn,'RESULT',next='N_C05_COMMON_RESULT');payload(rn,'RES_C05_'+job+'_'+depth,depth)
    for depth in depths[1:]:
        stat='STAT_INTUITION' if job=='TRADER' else 'STAT_OBSERVATION';threshold=42 if depth=='DEEP' else 30
        gate='GATE_C05_'+job+'_'+depth;action=prefix+depth+'_ACTION'
        node(prefix+depth+'_GATE','STAT_GATE_'+depth,gate=gate)
        node(action,'STAT_ACTION_'+depth,next=prefix+('DEEP_GATE' if job=='TRADER' and depth=='BASIC' else 'RESULT_'+depth))
        d['statGates'].append({'gateId':sid(gate),'stage':sid(depth),'statId':sid(stat),'requiredValue':threshold,'displayWhenLocked':True,'publicRequirementTextKey':sid(),'enabledNextNodeId':sid(action),'lockedNextNodeId':sid(prefix+'RESULT_'+('BASIC' if depth=='DEEP' else 'BASE'))})
        if job=='TRADER' and depth=='BASIC':actiontext='남은 재고·다음 출발 시각·필수 기능을 보고, 지연이 생겼을 때 바로 바꿔 넣을 수 있는 예비 대체 묶음 하나를 미리 분리해 둔다.'
        elif job=='PROPHET':actiontext='종이 섬유의 긁힌 방향·라벨의 지워진 높이를 다시 비교해, 같은 방식으로 훼손됐을 가능성이 높은 묶음 하나를 추가 격리 표시한다.'
        else:actiontext='두 운송편의 여유와 출발 순서를 맞춰, 예비 묶음이 들어갈 우선 편을 미리 정한다.'
        text(gate,('직감' if job=='TRADER' else '관찰')+str(threshold)+' · '+actiontext);block(action,[line(actiontext)])
        text(prefix+'RESULT_'+('BASIC' if depth=='DEEP' else 'BASE'),'예비 묶음만 준비한 상태로 마무리한다.' if depth=='DEEP' else '지금 상태로 작업을 마무리한다.')
d['responsibilityChoiceSets']=[{'choiceSetId':sid('SET_C05_RESP'),'options':resp_options}]
write('c05-default-candidate.json',d)
bonus=copy.deepcopy(d);g=json.loads((P.parent/'C05ResonanceStaging_20261007/c05-guardian-fragment.json').read_text(encoding='utf-8'))
for key in ['nodes','styleChoiceSets','resultOperations','dialoguePresentationBlocks','presentationTexts','completionPayloads']:bonus[key]+=copy.deepcopy(g[key])
bonus['responsibilityChoiceSets'][0]['options'].append(g['responsibilityOption'])
next(n for n in bonus['nodes'] if n['nodeId']['value']=='N_C05_GUARDIAN_BONUS_REJOIN')['nextNodeId']=sid('N_C05_COMMON_RESULT')
bonus['completionPayloads'][-1]['storyRevealIds']=[sid('REVEAL_C05_CURRENT_ERASURE_CONFIRMED')]
write('c05-bonus-audit-candidate.json',bonus);write('method-source-provenance.json',provenance)
write('full-pack-manifest.json',{'status':'CANDIDATE_ASSEMBLED__RUNTIME_AUDIT_PENDING','location':'LOC_COMMON_WAREHOUSE_DISPATCH','defaultOptions':4,'bonusAuditOptions':5,'bonusProductionActivated':False,'saveVersion':16,'liveImportAccepted':False,'files':{name:hashlib.sha256((P/name).read_bytes()).hexdigest() for name in ['c05-default-candidate.json','c05-bonus-audit-candidate.json','location-adoption.json','method-source-provenance.json']}})
print(json.dumps({'defaultNodes':len(d['nodes']),'bonusNodes':len(bonus['nodes']),'defaultResults':len(d['completionPayloads']),'bonusResults':len(bonus['completionPayloads']),'productionImport':False}))
