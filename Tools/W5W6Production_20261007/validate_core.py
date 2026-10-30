from pathlib import Path
import json,copy,re,sys
from compile_core import ROOT,CHOICES,JOBS,section
def validate(d):
    event=d['eventId']['value'][8:]
    nodes={n['nodeId']['value']:n for n in d['nodes']};assert len(nodes)==len(d['nodes'])
    ops={x['operationId']['value']:x for x in d['resultOperations']}
    styles={x['choiceSetId']['value']:x for x in d['styleChoiceSets']}
    gates={x['gateId']['value']:x for x in d['statGates']}
    texts={x['sourceId']['value']:x['text'] for x in d['presentationTexts']}
    payload={x['sourceResultNodeId']['value']:x for x in d['completionPayloads']}
    options=d['responsibilityChoiceSets'][0]['options'];assert len(options)==4
    _,source=section(CHOICES.read_text(encoding='utf8'),event)
    parts=re.findall(r'(?ms)^\d\. \[([^]]+)\] (.*?)(?=^\d\. \[|\Z)',source)
    assert [o['jobId']['value'] for o in options]==['JOB_'+JOBS[k] for k,p in parts]
    assert d['locationId']['value']=='LOC_CORE_'+event+'_PRIMARY'
    assert all(o['type']['value'] in ['ADD_JOB_SELECTION','ADD_STYLE_OBSERVATION']+(['SET_MEMORY_TAG'] if event in ['C09','C18'] else []) for o in ops.values())
    assert len(ops)==(13 if event in ['C09','C18'] else 12)
    assert all(n['nextNodeId']['value']=='' or n['nextNodeId']['value'] in nodes for n in nodes.values())
    assert all(o['value'] in ops for n in nodes.values() for o in n['resultOperationIds'])
    if event=='C09':assert all(not p['storyRevealIds'] and p['notableMemoryTagIds']==[{'value':'MEM_C09_HATA_TESTIMONY_RECORDED'}] for p in payload.values())
    elif event=='C18':assert not gates and all(not p['notableMemoryTagIds'] and not p['storyRevealIds'] for p in payload.values())
    else:assert all(not p['notableMemoryTagIds'] and len(p['storyRevealIds'])==1 for p in payload.values())
    paths=[]
    for option,(korean,part) in zip(options,parts):
        job=JOBS[korean];assert texts[option['choiceId']['value']]==part.splitlines()[0].strip()
        expectedgates=re.findall(r'(?:Basic Stat|Same-stat Deep): \[([^\d]+)(\d+)\]',part)
        actualgates=[g for g in gates.values() if g['gateId']['value'].startswith('GATE_'+event+'_'+job+'_')]
        assert len(actualgates)==len(expectedgates)
        assert [g['requiredValue'] for g in actualgates]==[int(v) for k,v in expectedgates]
        for side in [0,1]:
            for depth in range(len(actualgates)+1):
                current=d['openingNodeId']['value'];visited=[];jobops=styleops=0;basic=False
                for step in range(100):
                    n=nodes[current];visited.append(current)
                    for oid in n['resultOperationIds']:
                        op=ops[oid['value']];assert op['sourceEventId']==d['eventId']
                        if op['type']['value']=='ADD_JOB_SELECTION':jobops+=1;assert op['key']==option['jobId'] and op['sourceChoiceId']==option['choiceId']
                        elif op['type']['value']=='ADD_STYLE_OBSERVATION':styleops+=1
                    kind=n['nodeType']['value']
                    if kind=='COMPLETE':break
                    if kind=='RESPONSIBILITY_CHOICE':current=option['nextNodeId']['value']
                    elif kind=='STYLE_CHOICE':
                        st=styles[n['choiceSetId']['value']];selected=st['optionLeft' if side==0 else 'optionRight']
                        assert texts[selected['choiceId']['value']]==re.search(r'(?m)^   '+'AB'[side]+r'\. ([^\n]+)',part)[1]
                        current=selected['nextNodeId']['value']
                    elif kind.startswith('STAT_GATE_'):
                        g=gates[n['conditionRoutes'][0]['value']];gd=2 if g['stage']['value']=='DEEP' else 1
                        assert gd==1 or basic
                        current=g['enabledNextNodeId' if depth>=gd else 'lockedNextNodeId']['value']
                    else:
                        if kind=='STAT_ACTION_BASIC':basic=True
                        if kind=='RESULT':assert payload[current]['resultStateId']['value']=='RES_'+event+'_'+job+'_'+['BASE','BASIC','DEEP'][depth]
                        current=n['nextNodeId']['value']
                else:raise AssertionError('cycle')
                assert jobops==styleops==1
                assert visited.count('N_'+event+'_REVEAL')==visited.count('N_'+event+'_COMPLETE')==1
                paths.append({'job':job,'side':side,'depth':depth,'nodes':visited})
    return paths
if __name__=='__main__':
    event=f'C{int(sys.argv[1]):02}';p=ROOT/event;d=json.loads((p/(event.lower()+'-candidate.json')).read_text(encoding='utf8'));paths=validate(d)
    negatives=[]
    for name,mutate in [('brokenLink',lambda x:x['nodes'][0]['nextNodeId'].update(value='MISSING')),('lostResponsibility',lambda x:x['responsibilityChoiceSets'][0]['options'].pop()),('extraJob',lambda x:x['nodes'][2]['resultOperationIds'].append(x['nodes'][5]['resultOperationIds'][0])),('changedText',lambda x:x['presentationTexts'][0].update(text='CHANGED')),('extraReward',lambda x:x['resultOperations'][0]['type'].update(value='ADD_REWARD'))]:
        c=copy.deepcopy(d);mutate(c)
        try:validate(c)
        except (AssertionError,KeyError):negatives.append(name)
        else:raise AssertionError('corruption accepted '+name)
    (p/'static-validation.json').write_text(json.dumps({'status':'PASS','routes':len(paths),'rejectedCorruptions':negatives,'paths':paths},ensure_ascii=False,indent=2),encoding='utf8')
    print(event,'STATIC PASS',len(paths),'routes',len(negatives),'corruptions rejected')
