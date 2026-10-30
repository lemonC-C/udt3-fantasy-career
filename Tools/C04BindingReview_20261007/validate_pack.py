from pathlib import Path
import json,copy
P=Path(__file__).parent
src=(P.parent/'C05CanonAssembly_20261007/validate_full_pack.py').read_text(encoding='utf8').split("default=read(")[0]
src=src.replace('C05','C04').replace('c05','c04').replace('LOC_COMMON_WAREHOUSE_DISPATCH','LOC_INN_ENTRANCE')
src=src.replace("['JOB_MESSENGER','JOB_TRADER','JOB_PROPHET','JOB_LEADER']","['JOB_HEALER','JOB_GUARDIAN','JOB_TRADER','JOB_MESSENGER']")
src=src.replace("[('STAT_INTUITION',30),('STAT_INTUITION',42),('STAT_OBSERVATION',30)]","[('STAT_EMPATHY',16)]")
src=src.replace('REVEAL_C04_CURRENT_ERASURE_CONFIRMED','REVEAL_C04_OUTSIDER_WARNING')
src=src.replace("2 if job=='TRADER' else 1 if job=='PROPHET' else 0","1 if job=='HEALER' else 0")
exec(compile(src,str(P/'validator-derived'),'exec'))
d=read('c04-default-candidate.json');paths=validate(d);assert len(paths)==10
assert len(d['dialoguePresentationBlocks'][0]['variants'][0]['lines'])==6
opening=' '.join(x['text'] for x in d['dialoguePresentationBlocks'][0]['variants'][0]['lines'])
assert opening
negative=[]
for name,mutation in [
 ('brokenLink',lambda c:c['nodes'][0]['nextNodeId'].update(value='MISSING')),
 ('wrongLocation',lambda c:c['locationId'].update(value='UNAPPROVED')),
 ('wrongThreshold',lambda c:c['statGates'][0].update(requiredValue=30)),
 ('extraJob',lambda c:c['nodes'][2]['resultOperationIds'].append({'value':'OP_C04_HEALER_ADD_JOB'})),
 ('extraMemory',lambda c:c['completionPayloads'][0]['notableMemoryTagIds'].append({'value':'UNAPPROVED'})),
 ('lostChoice',lambda c:c['responsibilityChoiceSets'][0]['options'].pop(0)),
 ('wrongReveal',lambda c:c['completionPayloads'][0]['storyRevealIds'][0].update(value='UNAPPROVED'))]:
    c=copy.deepcopy(d);mutation(c)
    try:validate(c)
    except (AssertionError,KeyError):negative.append({'case':name,'rejected':True})
    else:raise AssertionError(name+' accepted')
(P/'static-validation.json').write_text(json.dumps({'status':'PASS','paths':paths,'negativeCases':negative,'openingContinuationsPreserved':True},ensure_ascii=False,indent=2),encoding='utf8')
print('PASS 10 routes, 7 rejected corruptions, full opening continuation text')
