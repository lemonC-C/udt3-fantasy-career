from pathlib import Path
import json,re,hashlib
P=Path(__file__).parent
packet=json.loads((P/'content-review.json').read_text(encoding='utf-8'))
previous=json.loads((P.parent/'C05ResonancePilot_20261007/pilot-packet.json').read_text(encoding='utf-8'))
sources=json.loads((P/'notion-source-snapshots.json').read_text(encoding='utf-8'))
doc=(P/'OWNER-REVIEW.md').read_text(encoding='utf-8')
checks=[]
def check(value,label):
    assert value,label
    checks.append(label)
def fetched(key):
    r=next(x['response'] for x in sources['reads'] if x['key']==key)
    check(not r.get('isError',False),'Fetched source successful: '+key)
    text=json.loads(r['content'][0]['text'])['text']
    return re.search(r'<content>\n([\s\S]*?)\n</content>',text)[1]
final=fetched('c05-current-source-6')
final=final[final.index('# C05'):final.index('# C06')]
rows=[re.findall(r'<td>([\s\S]*?)</td>',row) for row in re.findall(r'<tr>[\s\S]*?</tr>',final)]
cells=[(row[0],row[1][2:-2]) for row in rows if len(row)==4 and row[1].startswith('**') and row[1].endswith('**')]
check([x[1] for x in cells]==[c['text'] for c in previous['originalChoices']],'Fresh Notion Final4 exact text/order matches preserved packet')
check([x[0] for x in cells]==['전령','상인','예언자','지도자'],'Fresh Final4 Job order exact')
check(packet['jobId'] not in [c['jobId'] for c in previous['originalChoices']],'Guardian not duplicated in Final4')
check(final in doc,'Full Final4 source excerpt preserved')
method=fetched('c05-new-source-4');method=method[method.index('# C05'):method.index('# C06')]
check(method in doc,'Existing C05 eight Method execution full text preserved')
check(len(re.findall(r'^### [AB] —',method,re.M))==8,'Exactly eight original Method variants in preserved appendix')
wiring=fetched('c05-current-source-5')
check(wiring in doc,'C05 Wiring complete body preserved')
bank=fetched('c05-new-source-3')
row=next(r for r in re.findall(r'<tr>[\s\S]*?</tr>',bank) if '<td>C05 ' in r)
check(previous['reserveSource']['text'] in row and '<td>R</td>' in row and previous['reserveSource']['guard'] in row,'C05 Guardian hook/Fit/guard exact source')
check(packet['effectiveFit']=='R','Draft not promoted to automatic P')
check(packet['authorization']['scope']=='국소 검토 원고 작성 및 연결 계약 제안','Authoring scope distinguished from content lock')
check(all(v is None for v in packet['contentLock'].values()),'No draft silently copied into content lock')
check(all(v is None for v in packet['stableBindings'].values()),'No unapproved stable binding')
check(all(v is None for v in previous['content'].values()),'Previous outline packet remains unchanged and unfilled')
check(all(packet['parameters'][k] is None for k in ['threshold','interestWindow','cooldown','weights']),'No numerical preset adopted')
d=packet['drafts'];check(d['status']=='AUTHORING_REVIEW_NOT_OWNER_LOCKED','All draft wording is explicitly review')
check(d['responsibility'].endswith('야 한다.'),'Primary responsibility obligation form respected, including contracted Korean verbs')
check(len(d['methods'])==2 and d['methods'][0]['button']!=d['methods'][1]['button'],'Two distinct Method choices')
check(d['methods'][0]['immediateAction']!=d['methods'][1]['immediateAction'],'Two distinct immediate actions')
check(d['methods'][0]['response']==d['methods'][1]['response'],'Same visible basic success response')
check(d['methods'][0]['narration'][-1]==d['methods'][1]['narration'][-1],'Same execution completion outcome')
for text in d['opening']+[d['responsibility'],d['confirm'],d['methodContext']]+d['result']+[d['rejoin']]+[x for m in d['methods'] for x in [m['button']]+m['narration']]:
    check(text in doc,'Complete proposed wording exists in owner review')
    check(not re.search(r'범인은|키로|하타|익투스|[JNESTFPI]/[JNESTFPI]|JobEvidence|공명',text),'Player text does not invent culprit/reveal/diagnostic label')
check(packet['preflight']['baselineSafetyBothMethods'] and packet['preflight']['cargoAlreadySeparated'],'Both methods start from the same baseline safe isolation')
check(packet['preflight']['routeVisibleBeforeChoice'] and packet['preflight']['noNewToolRequired'],'Comparison is visible before choice without new tools')
check(packet['preflight']['existingActorAllocationUnchanged'] and packet['preflight']['noCulpritInference'],'Actor and truth scope preserved in draft contract')
c=packet['resultContract']
check(c['primaryEvidencePerActualChoice']==1 and c['primaryEvidenceOnDisplay']==0,'Evidence only on actual choice')
ops=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/Core/ResultOperationTypeIds.cs').read_text(encoding='utf-8-sig')
check('"'+c['addJobOperationType']+'"' in ops and c['addJobOperationType']=='ADD_JOB_SELECTION','Existing operation type reused as planned reference')
check(c['styleScoringUntilApproval']==0 and packet['style']['approvedAxis'] is None and packet['style']['cannotUseForScoring'],'Axis hypothesis not scoreable')
check(c['rewardPolicy']=='NONE' and c['newGold']==c['newTrust']==c['newCards']==0 and not c['statGates'],'No new reward/Trust/card/stat gate')
check(not c['npcNewDialogue'] and c['branchReveal'] is None,'No invented NPC dialogue or branch reveal')
check(c['commonRevealStableBinding'] is None and not c['claimNewRevealIdApproved'],'Common reveal example is source reference only')
nodes=packet['connections'];graph={x['reviewLabel']:x for x in nodes}
check(len(graph)==len(nodes)==10,'Connection roles are unique and complete')
check(all(n['newStableId'] is None for n in nodes),'Document graph roles are not Stable IDs')
check(all(dst in graph for n in nodes for dst in n['next']),'No dangling connection role')
paths=[]
def walk(label,path):
    assert label not in path,'Unexpected cycle'
    path=path+[label]
    if not graph[label]['next']:paths.append(path)
    else:
        for dst in graph[label]['next']:walk(dst,path)
walk(nodes[0]['reviewLabel'],[])
check(len(paths)==2,'Exactly two intended Method paths')
check(set(x for p in paths for x in p)==set(graph),'All roles reachable')
check(all(p.count('책임 확인')==1 and p.count('수호자 결과')==1 and p.count('기존 공통 결과·공개')==1 and p[-1]=='기존 완료·저장' for p in paths),'Both paths pass one confirm/result/shared reveal/terminal')
check(all(p.index('책임 확인')<p.index('방법 선택')<p.index('수호자 결과')<p.index('기존 공통 결과·공개') for p in paths),'Contract ordering correct on both paths')
check(packet['runtimeReady'] is False and packet['runtimeActivated'] is False and packet['saveVersion']==16,'Runtime and Save scope unchanged')
check(packet['workflow']['stage']=='W5.5' and packet['workflow']['completedStages']==5 and packet['workflow']['totalStages']==13,'Workflow completion not inflated')
check(len(packet['remainingGaps'])==8,'Eight remaining approval/runtime gaps disclosed')
result={'status':'PASS_AUTHORING_SOURCE_AND_BOUNDARY_AUDIT','checks':len(checks),'details':checks,'draftVersion':'0.1','fullSourceAppendices':['C05 Final4','C05 Method8','C05 Wiring'],'connectionPaths':paths,'runtimeReady':False,'ownerContentLocked':False,'newGameStableIds':0,'productionActivated':False,'saveVersion':16,'remainingGaps':packet['remainingGaps'],'packetSHA256':hashlib.sha256((P/'content-review.json').read_bytes()).hexdigest(),'reviewSHA256':hashlib.sha256((P/'OWNER-REVIEW.md').read_bytes()).hexdigest(),'limits':'Static document/source/graph checks. Does not establish human readability, Style validity, Unity execution, or runtime exactly-once PASS.'}
(P/'validation.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in result.items() if k not in ['details','connectionPaths']},ensure_ascii=True))
