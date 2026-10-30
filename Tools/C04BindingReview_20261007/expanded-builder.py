from pathlib import Path
import json,re,copy,hashlib
P=Path(__file__).parent
def read(n):return json.loads((P/n).read_text(encoding='utf-8'))
def write(n,d):(P/n).write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
sid=lambda s='':{'value':s}
sources={k:read(v) for k,v in [('responsibility','responsibility-y1.json'),('style','style-y1.json'),('methods','methods-y1b.json')]}
excerpts={'excerpts':read('pdf-c04-source-pages.json')['pages']}

def rows(name):
    result=[]
    raw=sources[name]['text']
    if name=='responsibility':raw=raw.split('# C04')[1].split('# C05')[0]
    for row in re.findall(r'<tr>(.*?)</tr>',raw,re.S):
        cells=re.findall(r'<td>(.*?)</td>',row,re.S)
        if cells and (cells[0]=='C04' or name=='responsibility' and cells[0] in ['치유자','수호자','상인','전령']):result.append([c.replace('**','') for c in cells])
    return result
write('c04-table-source-rows.json',{n:rows(n) for n in ['responsibility','style']})
jobs=[('HEALER','치유자','EI',['BASE','BASIC']),('GUARDIAN','수호자','JP',['BASE']),('TRADER','상인','JP',['BASE']),('MESSENGER','전령','SN',['BASE'])]
d={'eventId':sid('EV_CORE_C04'),'coreOrder':4,'displayName':'첫눈의 손님','contentSchemaVersion':2,'contentVersion':1,'locationId':sid(),'openingNodeId':sid('N_C04_OPEN')}
for key in ['nodes','responsibilityChoiceSets','styleChoiceSets','statGates','resultOperations','dialoguePresentationBlocks','presentationTexts','completionPayloads']:d[key]=[]
def node(name,kind='SCENE',next='',choice='',ops=(),gate=''):
    d['nodes'].append({'nodeId':sid(name),'nodeType':sid(kind),'sceneLocationId':sid(),'dialogueBlockId':sid(),'sceneCueIds':[],'choiceSetId':sid(choice),'conditionRoutes':[sid(gate)] if gate else [],'resultOperationIds':[sid(x) for x in ops],'nextNodeId':sid(next)})
def text(source,text):d['presentationTexts'].append({'sourceId':sid(source),'text':text})
def line(text,label='연출',speaker=''):return {'speakerId':sid(speaker),'speakerLabel':label,'displayRole':'NARRATION' if label=='연출' else '', 'text':text}
def block(source,lines):
    if lines:d['dialoguePresentationBlocks'].append({'dialogueBlockId':sid(),'sourceNodeId':sid(source),'variants':[{'variantId':sid(),'priority':0,'conditionType':'ALWAYS','conditionKey':sid(),'conditionValue':'','secondaryConditionType':'','secondaryConditionKey':sid(),'secondaryConditionValue':'','fallback':True,'lines':lines}]})
def operation(id,type,key,value,choice):d['resultOperations'].append({'operationId':sid(id),'type':sid(type),'key':sid(key),'value':value,'sourceEventId':sid('EV_CORE_C04'),'sourceChoiceId':sid(choice)})
def payload(nodeid,result,depth='BASE'):
    d['completionPayloads'].append({'sourceResultNodeId':sid(nodeid),'resultStateId':sid(result),'statVariantId':sid(result if depth!='BASE' else ''),'notableMemoryTagIds':[],'storyRevealIds':[sid('REVEAL_C04_OUTSIDER_WARNING')],'npcMemoryOperationId':sid(),'npcMemoryNpcId':sid(),'npcMemoryTagId':sid()})
node('N_C04_OPEN',next='N_C04_RESP');node('N_C04_RESP','RESPONSIBILITY_CHOICE',choice='SET_C04_RESP')
node('N_C04_COMMON_RESULT','RECONVERGE',next='N_C04_REVEAL');node('N_C04_REVEAL',next='N_C04_COMPLETE');node('N_C04_COMPLETE','COMPLETE')
pdf={e['physicalPage']:e['text'] for e in excerpts['excerpts']}
def pdf_lines(section):
    out=[]; label=None; parts=[]
    def flush():
        if label:
            out.append(line(' '.join(parts).strip().strip('“”'),label,{'나':'PLAYER','여관 주인':'NPC_INNKEEPER','드보라':'NPC_HERBALIST'}.get(label,'')))
    for raw in section.splitlines():
        match=re.match(r'^\s*(연출|나|여관 주인|드보라|외지 노인)\s+(.+)$',raw)
        if match:
            flush();label=match.group(1);parts=[match.group(2).strip()]
        elif label and raw.strip():parts.append(raw.strip())
    flush();return out

opening=pdf[31].split('COMMON OPENING · 스토리/대사/나레이션')[1].split('1차 Responsibility Choice')[0]
reveal=pdf[35].split('COMMON REVEAL · 모든 Branch 공통')[1].split('COMMON CLOSING')[0]
closing=pdf[35].split('COMMON CLOSING · 사건 마무리')[1].split('Continuity / Canon Guard')[0]
block('N_C04_OPEN',pdf_lines(opening));block('N_C04_REVEAL',pdf_lines(reveal)+pdf_lines(closing))
method=sources['methods']['text'].split('# C04')[1].split('</content>')[0]
rs=rows('responsibility'); styles=rows('style')
assert len(styles)==4
resp_options=[]; provenance=[]
for job,korean,axis,depths in jobs:
    prefix='N_C04_'+job+'_';choice='CHO_C04_RESP_'+job
    # Canonical current table columns are inspected by names, not UI letter position.
    matches=[r for r in rs if korean in r]
    assert len(matches)==1,(job,matches)
    r=matches[0]
    responsibility=r[1]
    resp_options.append({'choiceId':sid(choice),'branchId':job,'displayTextKey':sid(),'jobId':sid('JOB_'+job),'nextNodeId':sid(prefix+'ENTER')});text(choice,responsibility)
    operation('OP_C04_'+job+'_ADD_JOB','ADD_JOB_SELECTION','JOB_'+job,'',choice)
    node(prefix+'ENTER',next=prefix+'ANCHOR',ops=['OP_C04_'+job+'_ADD_JOB']);node(prefix+'ANCHOR',next=prefix+'STYLE')
    st=next(r for r in styles if r[1]==korean)
    section=re.search(r'(?m)^## \d+\. '+korean+r'[^\n]*\n([\s\S]*?)(?=^## \d|\Z)',method).group(1)
    trigger=re.search(r'\*\*Trigger:\*\* ([^\n]+)',section).group(1)
    block(prefix+'ANCHOR',[line(trigger)])
    node(prefix+'STYLE','STYLE_CHOICE',choice='SET_C04_'+job+'_STYLE_'+axis)
    options=[]
    for i,side in enumerate(axis):
        sc='CHO_C04_'+job+'_STYLE_'+side;ex=prefix+'EXECUTE_'+side
        options.append({'choiceId':sid(sc),'displayTextKey':sid(),'actionDescriptionKey':sid(),'styleSide':sid('STYLE_'+side),'nextNodeId':sid(ex)})
        text(sc,st[4+i]);operation('OP_C04_'+job+'_STYLE_'+side,'ADD_STYLE_OBSERVATION','AXIS_'+axis,'STYLE_'+side,sc)
        node(ex,next=prefix+('BASIC_GATE' if len(depths)>1 else 'RESULT_BASE'),ops=['OP_C04_'+job+'_STYLE_'+side])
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
    d['styleChoiceSets'].append({'choiceSetId':sid('SET_C04_'+job+'_STYLE_'+axis),'branchId':job,'axis':sid('AXIS_'+axis),'fitness':3,'optionLeft':options[0],'optionRight':options[1]})
    for depth in depths:
        rn=prefix+'RESULT_'+depth;node(rn,'RESULT',next='N_C04_COMMON_RESULT');payload(rn,'RES_C04_'+job+'_'+depth,depth)
    for depth in depths[1:]:
        stat='STAT_EMPATHY';threshold=16
        gate='GATE_C04_'+job+'_'+depth;action=prefix+depth+'_ACTION'
        node(prefix+depth+'_GATE','STAT_GATE_'+depth,gate=gate)
        node(action,'STAT_ACTION_'+depth,next=prefix+('DEEP_GATE' if job=='TRADER' and depth=='BASIC' else 'RESULT_'+depth))
        d['statGates'].append({'gateId':sid(gate),'stage':sid(depth),'statId':sid(stat),'requiredValue':threshold,'displayWhenLocked':True,'publicRequirementTextKey':sid(),'enabledNextNodeId':sid(action),'lockedNextNodeId':sid(prefix+'RESULT_'+('BASIC' if depth=='DEEP' else 'BASE'))})
        actiontext='현재 상황을 짧게 설명하고 호흡과 말 속도에 맞춰, 손님이 스스로 침상에서 쉴 수 있게 안정시킨다.'
        text(gate,'공감'+str(threshold)+' · '+actiontext);block(action,[line(actiontext)])
        text(prefix+'RESULT_'+('BASIC' if depth=='DEEP' else 'BASE'),'예비 묶음만 준비한 상태로 마무리한다.' if depth=='DEEP' else '지금 상태로 작업을 마무리한다.')
d['responsibilityChoiceSets']=[{'choiceSetId':sid('SET_C04_RESP'),'options':resp_options}]
write('c04-default-candidate.json',d)

write('method-source-provenance.json',provenance)
print(json.dumps({'nodes':len(d['nodes']),'paths':12,'results':len(d['completionPayloads']),'locationPending':True,'liveImport':False}))
