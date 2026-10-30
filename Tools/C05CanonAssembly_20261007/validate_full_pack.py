from pathlib import Path
import json,copy,hashlib
P=Path(__file__).parent
def read(n):return json.loads((P/n).read_text(encoding='utf-8'))
def validate(d):
    nodes={n['nodeId']['value']:n for n in d['nodes']};assert len(nodes)==len(d['nodes'])
    ops={o['operationId']['value']:o for o in d['resultOperations']};gates={g['gateId']['value']:g for g in d['statGates']}
    styles={s['choiceSetId']['value']:s for s in d['styleChoiceSets']};resp=d['responsibilityChoiceSets'][0]['options']
    payload={p['sourceResultNodeId']['value']:p for p in d['completionPayloads']}
    assert d['locationId']['value']=='LOC_COMMON_WAREHOUSE_DISPATCH'
    assert [o['jobId']['value'] for o in resp[:4]]==['JOB_MESSENGER','JOB_TRADER','JOB_PROPHET','JOB_LEADER']
    assert all(o['type']['value'] in ['ADD_JOB_SELECTION','ADD_STYLE_OBSERVATION'] for o in ops.values())
    assert len(ops)==3*len(resp)
    assert sorted((g['statId']['value'],g['requiredValue']) for g in gates.values())==[('STAT_INTUITION',30),('STAT_INTUITION',42),('STAT_OBSERVATION',30)]
    assert all(p['storyRevealIds']==[{'value':'REVEAL_C05_CURRENT_ERASURE_CONFIRMED'}] and not p['notableMemoryTagIds'] for p in payload.values())
    for n in nodes.values():
        assert not n['nextNodeId']['value'] or n['nextNodeId']['value'] in nodes
        assert all(o['value'] in ops for o in n['resultOperationIds'])
        assert all(g['value'] in gates for g in n['conditionRoutes'])
    paths=[]
    for option in resp:
        job=option['branchId'];maxdepth=2 if job=='TRADER' else 1 if job=='PROPHET' else 0
        for side in [0,1]:
            for targetdepth in range(maxdepth+1):
                current=d['openingNodeId']['value'];seen=[];jobops=styleops=0;basic=False;result=''
                for _ in range(100):
                    n=nodes[current];seen.append(current)
                    for operation in n['resultOperationIds']:
                        op=ops[operation['value']]
                        assert op['sourceEventId']==d['eventId']
                        if op['type']['value']=='ADD_JOB_SELECTION':jobops+=1;assert op['sourceChoiceId']==option['choiceId']
                        else:styleops+=1
                    kind=n['nodeType']['value']
                    if kind=='COMPLETE':break
                    if kind=='RESPONSIBILITY_CHOICE':current=option['nextNodeId']['value']
                    elif kind=='STYLE_CHOICE':current=styles[n['choiceSetId']['value']]['optionLeft' if side==0 else 'optionRight']['nextNodeId']['value']
                    elif kind.startswith('STAT_GATE_'):
                        gate=gates[n['conditionRoutes'][0]['value']];depth=2 if gate['stage']['value']=='DEEP' else 1
                        assert depth==1 or basic
                        current=gate['enabledNextNodeId' if targetdepth>=depth else 'lockedNextNodeId']['value']
                    else:
                        if kind=='STAT_ACTION_BASIC':basic=True
                        if kind=='RESULT':result=payload[current]['resultStateId']['value']
                        current=n['nextNodeId']['value']
                else:raise AssertionError('Graph does not terminate')
                assert jobops==1 and styleops==1
                assert result=='RES_C05_'+job+'_'+['BASE','BASIC','DEEP'][targetdepth]
                assert seen.count('N_C05_REVEAL')==1 and seen.count('N_C05_COMPLETE')==1
                paths.append({'branch':job,'side':side,'depth':targetdepth,'result':result,'nodes':seen})
    return paths
default=read('c05-default-candidate.json');bonus=read('c05-bonus-audit-candidate.json')
paths=validate(default);bonuspaths=validate(bonus);assert len(paths)==14 and len(bonuspaths)==16
assert default['responsibilityChoiceSets'][0]['options']==bonus['responsibilityChoiceSets'][0]['options'][:4]
negatives=[]
for name,mutate in [
 ('brokenRejoin',lambda d:next(n for n in d['nodes'] if n['nodeId']['value']=='N_C05_COMMON_RESULT')['nextNodeId'].update(value='MISSING')),
 ('wrongLocation',lambda d:d['locationId'].update(value='LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03')),
 ('changedThreshold',lambda d:d['statGates'][0].update(requiredValue=16)),
 ('extraJobReceipt',lambda d:d['nodes'][2]['resultOperationIds'].append({'value':'OP_C05_TRADER_ADD_JOB'})),
 ('deepBeforeBasic',lambda d:next(n for n in d['nodes'] if n['nodeId']['value']=='N_C05_TRADER_EXECUTE_E')['nextNodeId'].update(value='N_C05_TRADER_DEEP_GATE')),
 ('extraMemoryTag',lambda d:d['completionPayloads'][0]['notableMemoryTagIds'].append({'value':'UNAPPROVED'})),
 ('lostFinal4',lambda d:d['responsibilityChoiceSets'][0]['options'].pop(0))]:
    changed=copy.deepcopy(default);mutate(changed)
    try:validate(changed)
    except (AssertionError,KeyError):negatives.append({'name':name,'rejected':True})
    else:raise AssertionError('Mutation accepted: '+name)
assets=P.parents[1]/'Assets';before=read('production-before.json');after={str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()}
assert before==after
report={'status':'STATIC_FULL_PACK_PASS__UNITY_PENDING','defaultPaths':14,'bonusAuditPaths':16,'defaultResults':7,'bonusAuditResults':8,'negativeCases':negatives,'defaultRouteRows':paths,'bonusRouteRows':bonuspaths,'production1013Unchanged':len(after)==1013,'saveVersion':16,'liveImportAccepted':False,'fPolicyActivated':False}
(P/'full-pack-static-validation.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if not k.endswith('Rows')},ensure_ascii=False))
