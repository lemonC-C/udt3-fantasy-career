from pathlib import Path
import json,copy,hashlib
P=Path(__file__).parent
read=lambda p:json.loads(p.read_text(encoding='utf-8'))
adoption=read(P/'adoption.json'); fragment=read(P/'c05-guardian-fragment.json')
content=read(P.parent/'C05ResonanceBindingReview_20261007/content-lock.json')['content']
def require(value,message):
    if not value: raise ValueError(message)
def validate(d):
    approved={r['candidate'] for r in adoption['candidates']}
    nodes={n['nodeId']['value']:n for n in d['nodes']}
    require(len(nodes)==len(d['nodes'])==7,'duplicate/missing node')
    require(set(nodes)<=approved,'unapproved node')
    operations={o['operationId']['value']:o for o in d['resultOperations']}
    require(len(operations)==3,'duplicate/missing operation')
    require(set(operations)<=approved,'unapproved operation')
    choice=d['responsibilityOption']; style=d['styleChoiceSets'][0]
    require(choice['choiceId']['value']=='CHO_C05_RESP_GUARDIAN_BONUS','responsibility ID changed')
    require(choice['jobId']['value']=='JOB_GUARDIAN','responsibility job changed')
    require(choice['branchId']==style['branchId']=='GUARDIAN_BONUS','branch alias changed')
    require(style['axis']['value']=='AXIS_JP','axis changed')
    require(style['optionLeft']['styleSide']['value']=='STYLE_J' and style['optionRight']['styleSide']['value']=='STYLE_P','axis sides changed')
    for n in nodes.values():
        nxt=n['nextNodeId']['value']
        require(not nxt or nxt in nodes,'dangling internal node')
        for op in n['resultOperationIds']:require(op['value'] in operations,'dangling operation')
    prefix='N_C05_GUARDIAN_BONUS_'
    require(nodes[prefix+'REJOIN']['nextNodeId']['value']=='','unapproved common endpoint')
    for option in [style['optionLeft'],style['optionRight']]:
        side=option['styleSide']['value'][-1]
        visited=[]; current=choice['nextNodeId']['value']; seen=[]
        while current:
            require(current not in visited,'cycle')
            visited.append(current)
            node=nodes[current]
            seen.extend(o['value'] for o in node['resultOperationIds'])
            current=option['nextNodeId']['value'] if node['nodeType']['value']=='STYLE_CHOICE' else node['nextNodeId']['value']
        require(visited==[prefix+s for s in ['ENTER','ANCHOR','STYLE','EXECUTE_'+side,'RESULT','REJOIN']],'unexpected branch path')
        require(seen==['OP_C05_GUARDIAN_BONUS_ADD_JOB','OP_C05_GUARDIAN_BONUS_STYLE_'+side],'wrong/repeated operation path')
        op=operations[seen[1]]
        require(op['type']['value']=='ADD_STYLE_OBSERVATION' and op['key']['value']=='AXIS_JP' and op['value']=='STYLE_'+side,'style payload mismatch')
        require(op['sourceChoiceId']==option['choiceId'],'style evidence belongs to other choice')
    job=operations['OP_C05_GUARDIAN_BONUS_ADD_JOB']
    require(job['type']['value']=='ADD_JOB_SELECTION' and job['key']['value']=='JOB_GUARDIAN' and job['sourceChoiceId']==choice['choiceId'],'wrong job evidence')
    require(all(o['sourceEventId']['value']=='EV_CORE_C05' for o in operations.values()),'wrong source event')
    expectedLines={'ENTER':[content['confirm']],'ANCHOR':[content['methodContext']],'STYLE':[content['methodContext']],'EXECUTE_J':content['methods'][0]['narration'],'EXECUTE_P':content['methods'][1]['narration'],'RESULT':content['result'],'REJOIN':[content['rejoin']]}
    for block in d['dialoguePresentationBlocks']:
        suffix=block['sourceNodeId']['value'].replace(prefix,'')
        variant=block['variants'][0]
        expected=expectedLines[suffix]
        if isinstance(expected,str):expected=[expected]
        require([x['text'] for x in variant['lines']]==expected,'approved narration changed')
        require(all(x['displayRole']=='NARRATION' and x['speakerId']['value']=='' for x in variant['lines']),'new NPC speech invented')
        require(block['dialogueBlockId']['value']==variant['variantId']['value']=='','unapproved dialogue ID')
    texts={x['sourceId']['value']:x['text'] for x in d['presentationTexts']}
    require(texts[choice['choiceId']['value']]==content['responsibility'],'UI responsibility lookup missing')
    for i,option in enumerate([style['optionLeft'],style['optionRight']]):require(texts[option['choiceId']['value']]==content['methods'][i]['button'],'UI method lookup missing')
    require(d['integration']['rewardPolicy']=='NONE' and d['integration']['revealRecordedHere'] is False,'new reward/reveal in branch')
    require(d['integration']['runtimeReady'] is False and d['integration']['liveImportAccepted'] is False,'incomplete fragment import allowed')
    require(d['integration']['commonNextNodeId'] is None and d['integration']['responsibilitySetId'] is None,'unapproved external binding')
    return True
validate(fragment)
results=[{'case':'approved fragment','passed':True}]
mutations=[('duplicate node',lambda d:d['nodes'].append(copy.deepcopy(d['nodes'][0]))),('wrong style axis',lambda d:d['styleChoiceSets'][0]['axis'].update(value='AXIS_EI')),('wrong source choice',lambda d:d['resultOperations'][1]['sourceChoiceId'].update(value='CHO_C05_GUARDIAN_BONUS_STYLE_P')),('dangling node',lambda d:d['nodes'][0]['nextNodeId'].update(value='N_UNAPPROVED')),('altered locked narration',lambda d:d['dialoguePresentationBlocks'][0]['variants'][0]['lines'][0].update(text='changed')),('premature import',lambda d:d['integration'].update(liveImportAccepted=True)),('extra reward',lambda d:d['integration'].update(rewardPolicy='GOLD')),('repeated job evidence',lambda d:d['nodes'][1]['resultOperationIds'].append({'value':'OP_C05_GUARDIAN_BONUS_ADD_JOB'}))]
for label,mutate in mutations:
    broken=copy.deepcopy(fragment);mutate(broken)
    try:validate(broken)
    except ValueError as e:results.append({'case':label,'passed':True,'rejectedReason':str(e)})
    else:raise AssertionError('bad fragment accepted: '+label)
assets=P.parents[1]/'Assets';before=read(P/'production-before.json')
after={str(f.relative_to(assets)).replace('\\','/'):hashlib.sha256(f.read_bytes()).hexdigest() for f in assets.rglob('*') if f.is_file()}
require(before==after,'production modified')
report={'status':'PASS_STATIC_FRAGMENT_VALIDATION_NOT_UNITY','positiveCases':1,'rejectedNegativeCases':len(mutations),'twoStaticPathsChecked':True,'adoptedIds':27,'assetsCompared':len(after),'changedAssets':0,'saveVersion':16,'runtimeActivated':False,'cases':results}
(P/'validation.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in report.items() if k!='cases'}))
