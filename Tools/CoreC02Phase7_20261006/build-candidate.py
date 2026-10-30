"""Build a fresh latest-C02 JSON candidate; never mutate Unity assets or saves.

All displayed text is copied from the independently checked, frozen source plan.
No permanent dialogue/variant/text/speaker ID is authored. The one new Node must
already have explicit Owner adoption in the W3 ledger before this tool can run.
"""
from __future__ import annotations
from collections import Counter
from copy import deepcopy
import hashlib,json,re
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
TASK=Path(__file__).resolve().parent
REL='Tools/CoreC02Phase7_20261006/'
BASE='Assets/_UDT3/Data/CoreEvents/C02_Test.asset'
WIRING='Tools/CoreCanonStaging_20261006/exact-wiring-review.json'
PLAN=REL+'active-presentation-plan.json'
EXCERPTS=REL+'source-excerpts.json'
LEDGER=REL+'canon-source-ledger.json'
ADOPTION=REL+'adoption1.json'
CANDIDATE=REL+'c02-phase7-candidate.json'
MANIFEST=REL+'candidate-manifest.json'
FROZEN_PLAN='b34950d8bff46fe6bae75b298ff10bbc741ffe58163969f2a27c2110a69dd4be'
FROZEN_EXCERPTS='39fdf7b42401a83269eb2e726be61103006b970082ce8193a6745e3c1a59e364'
FROZEN_BASE='aa3c543ec76e3852a2da208bb36f4a3d8cbff9e4624e41b99ef5cefa1439c440'
EVENT='EV_CORE_C02'
NEW_NODE='N_C02_C_CLASSIFY'
JOBS={'A':'JOB_ARTISAN','B':'JOB_LEADER','C':'JOB_TRADER','D':'JOB_MESSENGER'}
AXES={'A':'AXIS_JP','B':'AXIS_TF','C':'AXIS_EI','D':'AXIS_JP'}
SIDES={'A':('J','P'),'B':('T','F'),'C':('E','I'),'D':('J','P')}
JOB_OPS={'A':'OP_C02_A_ADD_JOB','B':'OP_C02_B_ADD_JOB_LEADER','C':'OP_C02_C_ADD_JOB','D':'OP_C02_D_ADD_JOB_MESSENGER'}
LEGACY_NODES={'N_C02_RECONVERGE_90','N_C02_B_EXECUTE_E','N_C02_B_EXECUTE_I','N_C02_C_EXECUTE_J','N_C02_C_EXECUTE_P'}
def sha(v): return hashlib.sha256(v if isinstance(v,bytes) else v.encode('utf-8')).hexdigest()
def read(rel): return json.loads((ROOT/rel).read_text('utf-8'))
def sid(v=''): return {'value':v}
def get(d,k): return d.get(k,{}).get('value','')
def write(rel,v): (ROOT/rel).write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n','utf-8',newline='\n')
def require(v,msg):
    if not v:raise ValueError(msg)
def fingerprint(rel,expected=None):
    p=ROOT/rel
    require(p.is_file(),'Source file missing: '+str(p))
    actual=sha(p.read_bytes())
    if expected:require(actual==expected,'Source bytes changed: '+rel)
    return {'path':rel,'sha256':actual}
def all_strings(v):
    if isinstance(v,str):return {v}
    if isinstance(v,list):return set().union(*(all_strings(x) for x in v)) if v else set()
    if isinstance(v,dict):return set().union(*(all_strings(x) for x in v.values())) if v else set()
    return set()

def main():
    fingerprint(PLAN,FROZEN_PLAN);fingerprint(EXCERPTS,FROZEN_EXCERPTS);fingerprint(BASE,FROZEN_BASE)
    plan=read(PLAN);sources=read(EXCERPTS);ledger=read(LEDGER);adoption=read(ADOPTION);wiring=read(WIRING)
    require(plan['counts']['displayLines']==208 and plan['counts']['presentationGroups']==41,'Expected reviewed208-line/41-group source plan.')
    require(plan['sourceInputs']['sourceExcerptsSha256']==FROZEN_EXCERPTS,'Source plan recovered-source binding differs.')
    require(sources['sourceTextEdits'] is False,'Recovered source cannot have authored text edits.')
    require(adoption['status']=='OwnerApprovedCurrent' and len(adoption['entries'])==1,'One exact Owner adoption is required.')
    adopted=adoption['entries'][0]
    require(adopted['id']==NEW_NODE and adopted['kind']=='Node','Only the approved neutral C action Node may be new.')
    require(adopted.get('status','OwnerApprovedCurrent')=='OwnerApprovedCurrent','New Node adoption is not approved.')
    approved={(v['kind'],v['id']):v for v in ledger['entries'] if v['status']=='ApprovedExisting'}
    def typed(kind,value):
        require((kind,value) in approved,f'Missing exact typed approved ID: {kind}/{value}')
        return value
    typed('Node',NEW_NODE)
    payload=adopted['payload']
    require(payload.get('eventId',payload.get('sourceEventId'))==EVENT and payload.get('nodeType')=='SCENE' and payload.get('nextNodeId')=='N_C02_C_RESULT','Neutral C action adopted meaning differs.')
    require(all((e.get('payload',{}).get('nodeType','SCENE')=='SCENE') for e in adoption['entries']),'New Node must be neutral SCENE.')
    require(next(a for a in wiring['localAssets'] if a['path']==BASE)['sha256']==FROZEN_BASE,'Reviewed baseline fingerprint differs.')
    runtime=next(p['text'] for p in sources['notionPages'] if p['id']=='3e65072731a781de987ac24e63363ec0')
    require('locationId: `LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03`' in runtime,'Original approved C02 Location missing.')
    core_contract=next(s['content'] for s in wiring['sources'] if s.get('id')=='3da5072731a7811ca02ae026a536d3ec')
    require(re.search(r'fitness\s*//\s*현행 콘텐츠는 3 STRONG PASS를 기준',core_contract),'Generic approved fitness3 source missing; cannot infer from C01.')
    # All source input bytes are checked before any packet is produced.
    fingerprint(sources['pdf']['path'],sources['pdf']['sha256'])
    fingerprint(sources['finalChoicesTxt']['path'],sources['finalChoicesTxt']['sha256'])
    pdf={p['physicalPage']:p['text'] for p in sources['pdf']['excerpts']}
    notion={p['id']:p['text'] for p in sources['notionPages']}
    def check_span(text,proof):
        raw=pdf[proof['physicalPage']] if proof['kind']=='PDF' else notion[proof['notionPageId']] if proof['kind']=='NOTION' else sources['finalChoicesTxt']['text']
        actual=raw[proof['startCharacter']:proof['endCharacterExclusive']]
        require(actual==proof['rawSpan'] and sha(actual)==proof['rawSpanSha256'],'Exact original span changed.')
        require(' '.join(actual.split())==text and sha(text)==proof['displayTextSha256'],'Source display text changed.')
        require(sha(raw)==proof['coordinateTextSha256'],'Source coordinate base changed.')
    for g in plan['presentationGroups']:
        for l in g['lines']:check_span(l['text'],l['source'])
        for b in g.get('sourceMeaningBindings',[]):check_span(' '.join(b['proof']['rawSpan'].split()),b['proof'])
    for t in plan['uiTexts']:check_span(t['text'],t['source'])
    for t in plan['historicalExclusions']:check_span(t['text'],t['source'])
    rows={r['target']['branchId']['value']:r['target'] for r in wiring['rows'] if r['eventId']==EVENT}
    require(set(rows)==set(JOBS),'Expected source-backed four current C02 responsibilities.')
    packet={'eventId':sid(typed('CoreEvent',EVENT)),'coreOrder':2,'displayName':'내 이름을 걸고','contentSchemaVersion':2,'contentVersion':2,'locationId':sid(typed('Location','LOC_COMMON_WAREHOUSE_SOUTH_GENERAL_03')),'openingNodeId':sid(typed('Node','N_C02_OPEN_00')),'nodes':[],'responsibilityChoiceSets':[],'styleChoiceSets':[],'statGates':[],'resultOperations':[],'dialoguePresentationBlocks':[],'presentationTexts':[],'completionPayloads':[]}
    require('C02 《내 이름을 걸고》' in sources['finalChoicesTxt']['text'],'Event title must already be approved.')
    nodes={}
    def node(ident,kind='SCENE',nxt='',choice='',ops=(),cues=()):
        typed('Node',ident)
        if nxt:typed('Node',nxt)
        if choice:typed('ChoiceSet' if kind in ['RESPONSIBILITY_CHOICE','STYLE_CHOICE'] else 'StatGate',choice)
        for op in ops:typed('ResultOperation',op)
        for cue in cues:typed('SceneCue',cue)
        require(ident not in nodes,'Duplicate graph Node.')
        is_gate=kind in ['STAT_GATE_BASIC','STAT_GATE_DEEP']
        v={'nodeId':sid(ident),'nodeType':sid(kind),'sceneLocationId':sid(),'dialogueBlockId':sid(),'sceneCueIds':[sid(c) for c in cues],'choiceSetId':sid('' if is_gate else choice),'conditionRoutes':[sid(choice)] if is_gate else [],'resultOperationIds':[sid(o) for o in ops],'nextNodeId':sid(nxt)}
        nodes[ident]=v;packet['nodes'].append(v)
    node('N_C02_OPEN_00',nxt='N_C02_ASSIGN_01')
    node('N_C02_ASSIGN_01',nxt='N_C02_STATE_02')
    node('N_C02_STATE_02',nxt='N_C02_VISUAL_SEED_03',cues=['CUE_C02_SHELF_WOBBLE','CUE_C02_DAMP_BACK_FLOOR','CUE_C02_OLD_LABELS','CUE_C02_BOXES_IN_AISLE'])
    node('N_C02_VISUAL_SEED_03',nxt='N_C02_RESP_04',cues=['CUE_C02_ERASED_MARK_01'])
    node('N_C02_RESP_04','RESPONSIBILITY_CHOICE',choice='SET_C02_RESP')
    entry_next={'A':'N_C02_A_STYLE','B':'N_C02_B_TEAM_SETUP','C':'N_C02_C_PREP_AM','D':'N_C02_D_TEMP_NOTE_AM'}
    for br in JOBS:node('N_C02_'+br+'_ENTER',nxt=entry_next[br],ops=[JOB_OPS[br]])
    sets={br:'SET_C02_'+br+'_STYLE_'+AXES[br].removeprefix('AXIS_') for br in JOBS}
    for br in JOBS:node('N_C02_'+br+'_STYLE','STYLE_CHOICE',choice=sets[br])
    node('N_C02_A_PREP_J',nxt='N_C02_A_REPAIR_BASE');node('N_C02_A_PREP_P',nxt='N_C02_A_REPAIR_BASE')
    node('N_C02_A_REPAIR_BASE',nxt='N_C02_A_CRAFT16_GATE')
    node('N_C02_A_CRAFT16_GATE','STAT_GATE_BASIC',choice='GATE_C02_A_CRAFT_BASIC')
    node('N_C02_A_CRAFT16_ACTION','STAT_ACTION_BASIC',nxt='N_C02_A_CRAFT28_GATE')
    node('N_C02_A_CRAFT28_GATE','STAT_GATE_DEEP',choice='GATE_C02_A_CRAFT_DEEP')
    node('N_C02_A_CRAFT28_ACTION','STAT_ACTION_DEEP',nxt='N_C02_A_RESULT_DEEP')
    for suffix in ['BASE','BASIC','DEEP']:node('N_C02_A_RESULT_'+suffix,'RESULT',nxt='N_C02_PM_ARRIVAL_80')
    node('N_C02_B_TEAM_SETUP',nxt='N_C02_B_STYLE');node('N_C02_B_COORDINATE',nxt='N_C02_B_RESULT');node('N_C02_B_RESULT','RESULT',nxt='N_C02_PM_ARRIVAL_80')
    node('N_C02_C_PREP_AM',nxt='N_C02_C_PM_ARRIVAL');node('N_C02_C_PM_ARRIVAL',nxt='N_C02_C_STYLE')
    node(NEW_NODE,nxt='N_C02_C_RESULT');node('N_C02_C_RESULT','RESULT',nxt='N_C02_CLOSE_90')
    node('N_C02_D_TEMP_NOTE_AM',nxt='N_C02_D_PM_ARRIVAL');node('N_C02_D_PM_ARRIVAL',nxt='N_C02_D_FINAL_PLACEMENT');node('N_C02_D_FINAL_PLACEMENT',nxt='N_C02_D_STYLE')
    node('N_C02_D_RECORD_J',nxt='N_C02_D_COMPARE');node('N_C02_D_RECORD_P',nxt='N_C02_D_COMPARE');node('N_C02_D_COMPARE',nxt='N_C02_D_HANDOFF');node('N_C02_D_HANDOFF',nxt='N_C02_D_RESULT');node('N_C02_D_RESULT','RESULT',nxt='N_C02_CLOSE_90')
    node('N_C02_PM_ARRIVAL_80',nxt='N_C02_CLOSE_90');node('N_C02_CLOSE_90','RECONVERGE',nxt='N_C02_COMPLETE_99')
    node('N_C02_COMPLETE_99','COMPLETE',ops=['OP_C02_SET_NAMED_ZONE_COMPLETED'])
    # Unsupported native WRITE operation is provenance only: CompletionPayload
    # -> CoreCompletionCommitter -> EventMemoryCommitter is the existing bridge.
    typed('ResultOperation','OP_C02_WRITE_EVENT_MEMORY')
    resp_options=[]
    for br,row in rows.items():
        choice=row['responsibilityChoiceId']['value'];job=row['jobId']['value']
        require(choice=='CHO_C02_RESP_'+br and job==JOBS[br],'Latest Branch/Job semantic source mismatch.')
        typed('Choice',choice);typed('Job',job);typed('Branch','BRANCH_'+br)
        resp_options.append({'choiceId':sid(choice),'branchId':br,'displayTextKey':sid(),'jobId':sid(job),'nextNodeId':sid('N_C02_'+br+'_ENTER')})
        op=row['jobOperation']['value']
        require(op['operationId']==JOB_OPS[br] and op['type']=='ADD_JOB_SELECTION' and op['key']==job and op['sourceEventId']==EVENT and op['sourceChoiceId']==choice and op['applyAtNodeId']=='N_C02_'+br+'_ENTER','Job operation sourceidentity mismatch.')
        packet['resultOperations'].append({'operationId':sid(typed('ResultOperation',op['operationId'])),'type':sid(op['type']),'key':sid(job),'value':op['value'],'sourceEventId':sid(EVENT),'sourceChoiceId':sid(choice)})
    packet['responsibilityChoiceSets']=[{'choiceSetId':sid('SET_C02_RESP'),'options':sorted(resp_options,key=lambda o:o['branchId'])}]
    for br,row in rows.items():
        require(row['styleChoiceSetId']['value']==sets[br] and row['axisId']['value']==AXES[br],'Latest Style Set/Axis source mismatch.')
        style={'choiceSetId':sid(typed('ChoiceSet',sets[br])),'branchId':br,'axis':sid(typed('StyleAxis',AXES[br])),'fitness':3}
        for field,side,method in zip(['optionLeft','optionRight'],SIDES[br],row['methods']):
            ch=method['choiceId']['value'];op=method['operation']['value'];dest='N_C02_A_PREP_'+side if br=='A' else 'N_C02_B_COORDINATE' if br=='B' else NEW_NODE if br=='C' else 'N_C02_D_RECORD_'+side
            require(ch=='CHO_C02_'+br+'_STYLE_'+side and method['sideId']['value']=='STYLE_'+side,'Current Method Choice/Side mismatch.')
            typed('Choice',ch);typed('StyleSide','STYLE_'+side)
            style[field]={'choiceId':sid(ch),'displayTextKey':sid(),'actionDescriptionKey':sid(),'styleSide':sid('STYLE_'+side),'nextNodeId':sid(dest)}
            require(op['operationId']=='OP_C02_'+br+'_STYLE_'+side and op['type']=='ADD_STYLE_OBSERVATION' and op['key']==AXES[br] and op['value']=='STYLE_'+side and op['sourceEventId']==EVENT and op['sourceChoiceId']==ch,'Current Method Operation sourceidentity mismatch.')
            packet['resultOperations'].append({'operationId':sid(typed('ResultOperation',op['operationId'])),'type':sid(op['type']),'key':sid(op['key']),'value':op['value'],'sourceEventId':sid(EVENT),'sourceChoiceId':sid(ch)})
        packet['styleChoiceSets'].append(style)
    packet['resultOperations'].append({'operationId':sid('OP_C02_SET_NAMED_ZONE_COMPLETED'),'type':sid('SET_MEMORY_TAG'),'key':sid(typed('Memory','MEM_C02_NAMED_ZONE_COMPLETED')),'value':'true','sourceEventId':sid(EVENT),'sourceChoiceId':sid()})
    for stage,minimum,enabled,alternative in [('BASIC',16,'N_C02_A_CRAFT16_ACTION','N_C02_A_RESULT_BASE'),('DEEP',28,'N_C02_A_CRAFT28_ACTION','N_C02_A_RESULT_BASIC')]:
        gate='GATE_C02_A_CRAFT_'+stage
        packet['statGates'].append({'gateId':sid(typed('StatGate',gate)),'stage':sid(stage),'statId':sid(typed('Stat','STAT_CRAFT')),'requiredValue':minimum,'displayWhenLocked':True,'publicRequirementTextKey':sid(),'enabledNextNodeId':sid(enabled),'lockedNextNodeId':sid(alternative)})
    for br,row in rows.items():
        for result in row['resultStates']['value']:
            node_id=result['existingResultNodeId'];result_id=result['existingResultStateId'];depth=result['depth']
            require(nodes[node_id]['nodeType']['value']=='RESULT','Completion payload is not a real Result Node.')
            typed('ResultState',result_id)
            packet['completionPayloads'].append({'sourceResultNodeId':sid(node_id),'resultStateId':sid(result_id),'statVariantId':sid(result_id if depth in ['BASIC','DEEP'] else ''),'notableMemoryTagIds':[sid('MEM_C02_NAMED_ZONE_COMPLETED')],'storyRevealIds':[],'npcMemoryOperationId':sid(),'npcMemoryNpcId':sid(),'npcMemoryTagId':sid()})
    block_by_node={};presentation_mapping=[]
    for gi,g in enumerate(plan['presentationGroups']):
        ident=g['targetExistingNodeId'] or g['pendingOwnerNodeCandidate']
        require(ident in nodes,'Source group target is not an adopted candidate Node.')
        if not g['lines']:continue
        cond=g['condition'];choice=cond.get('chosenChoiceId')
        is_resp=bool(cond.get('responsibilityBranch'))
        if is_resp:choice='CHO_C02_RESP_'+cond['responsibilityBranch']
        if choice:typed('Choice',choice)
        if ident not in block_by_node:
            block_by_node[ident]={'dialogueBlockId':sid(),'sourceNodeId':sid(ident),'variants':[]}
            packet['dialoguePresentationBlocks'].append(block_by_node[ident])
        block=block_by_node[ident]
        variant={'variantId':sid(),'priority':10 if choice else 0,'conditionType':'ACTIVE_RESPONSIBILITY_EQUALS' if is_resp else 'ACTIVE_STYLE_CHOICE_EQUALS' if choice else 'ALWAYS','conditionKey':sid(choice or ''),'conditionValue':'','secondaryConditionType':'','secondaryConditionKey':sid(),'secondaryConditionValue':'','fallback':not bool(choice),'lines':[]}
        for l in g['lines']:
            require(l['speakerId'] in ['', 'PLAYER','NPC_STOREKEEPER'],'Unapproved permanent speaker identity.')
            variant['lines'].append({'speakerId':sid(l['speakerId']),'speakerLabel':l['speakerLabel'],'text':l['text']})
        presentation_mapping.append({'sourcePlanGroupIndex':gi,'sourcePlanLineIndices':[l['index'] for l in g['lines']],'sourceNodeId':ident,'variantIndex':len(block['variants']),'conditionType':variant['conditionType'],'conditionKey':choice or ''})
        block['variants'].append(variant)
    for t in plan['uiTexts']:
        ident=t.get('existingChoiceId')
        if not ident:ident=t['existingGateId'] if t['destinationNodeId'].endswith('_ACTION') else t['destinationNodeId']
        require(ident is not None,'UI source authority is missing.')
        packet['presentationTexts'].append({'sourceId':sid(ident),'text':t['text']})
    counts={'nodes':len(nodes),'responsibilityChoiceSets':1,'styleChoiceSets':len(packet['styleChoiceSets']),'statGates':len(packet['statGates']),'resultOperations':len(packet['resultOperations']),'completionPayloads':len(packet['completionPayloads']),'dialoguePresentationBlocks':len(packet['dialoguePresentationBlocks']),'dialoguePresentationVariants':sum(len(b['variants']) for b in packet['dialoguePresentationBlocks']),'dialoguePresentationLines':sum(len(v['lines']) for b in packet['dialoguePresentationBlocks'] for v in b['variants']),'presentationTexts':len(packet['presentationTexts'])}
    require(counts=={'nodes':41,'responsibilityChoiceSets':1,'styleChoiceSets':4,'statGates':2,'resultOperations':13,'completionPayloads':6,'dialoguePresentationBlocks':33,'dialoguePresentationVariants':39,'dialoguePresentationLines':208,'presentationTexts':16},'Unexpected candidate scope/counts: '+str(counts))
    require(not (LEGACY_NODES&set(nodes)),'Historical Method Node is reachable.')
    require('OP_C02_WRITE_EVENT_MEMORY' not in all_strings(packet),'Unsupported Operation must be provenance only.')
    require(len({get(t,'sourceId') for t in packet['presentationTexts']})==16,'Duplicate presentation authority.')
    # Enumerate all current graph terminal paths; standard12 routes, six results.
    terminal=[]
    def walk(ident,visited,path):
        require(ident not in visited,'Graph cycle detected.')
        n=nodes[ident];trail=path+[ident];kind=get(n,'nodeType')
        if kind=='COMPLETE':terminal.append(trail);return
        if kind=='RESPONSIBILITY_CHOICE':targets=[get(o,'nextNodeId') for o in packet['responsibilityChoiceSets'][0]['options']]
        elif kind=='STYLE_CHOICE':s=next(s for s in packet['styleChoiceSets'] if get(s,'choiceSetId')==get(n,'choiceSetId'));targets=[get(s['optionLeft'],'nextNodeId'),get(s['optionRight'],'nextNodeId')]
        elif kind in ['STAT_GATE_BASIC','STAT_GATE_DEEP']:
            require(not get(n,'choiceSetId') and len(n['conditionRoutes'])==1,'Stat Gate must use conditionRoutes1 and no ChoiceSet.')
            s=next(s for s in packet['statGates'] if get(s,'gateId')==n['conditionRoutes'][0]['value']);targets=[get(s,'enabledNextNodeId'),get(s,'lockedNextNodeId')]
        else:targets=[get(n,'nextNodeId')]
        for dest in targets:require(dest in nodes,'Dangling graph target: '+dest);walk(dest,visited|{ident},trail)
    walk('N_C02_OPEN_00',set(),[])
    require(len(terminal)==12,'Expected exactly12 routes.')
    require(set().union(*(set(p) for p in terminal))==set(nodes),'Unreachable authored graph node.')
    for path in terminal:
        require(path.count('N_C02_PM_ARRIVAL_80')+(1 if 'N_C02_C_PM_ARRIVAL' in path else 0)+(1 if 'N_C02_D_PM_ARRIVAL' in path else 0)==1,'Afternoon arrival must be shown exactly once.')
        if 'N_C02_A_CRAFT28_ACTION' in path:require(path.index('N_C02_A_CRAFT16_ACTION')<path.index('N_C02_A_CRAFT28_ACTION'),'Deep requires actual Basic first.')
        if NEW_NODE in path:require(path.index('N_C02_C_STYLE')<path.index(NEW_NODE)<path.index('N_C02_C_RESULT'),'C actual Method must precede Result checkpoint.')
    write(CANDIDATE,packet)
    evidence=[WIRING,LEDGER,ADOPTION,PLAN,EXCERPTS,REL+'source-excerpts.txt',REL+'SOURCE-READING-REPORT.md',REL+'ACTIVE-FULL-MANUSCRIPT-PLAN.md',REL+'DIALOGUE-TIMING-REVIEW.md',REL+'ID-COVERAGE.json',REL+'build-candidate.py','Assets/_UDT3/Scripts/Editor/C02Phase7CandidateBuilder.cs','Assets/_UDT3/Scripts/Editor/C02Phase7CandidateBuilder.cs.meta','Tools/CoreC01Phase7_20261006/adoption29.json','Tools/CoreC01Phase7_20261006/canon-source-ledger.json',sources['pdf']['path'],sources['finalChoicesTxt']['path']]
    # Owner record filename is set by Root; JSON adoption and typed ledger remain
    # the required machine inputs. Include the concrete review when available.
    for extra in [REL+'OWNER-ID-ADOPTION.md',REL+'OWNER-ID-ADOPTION-1.md',REL+'C02-C-ACTION-BOUNDARY-REVIEW.md']:
        if (ROOT/extra).is_file():evidence.append(extra)
    manifest={'scope':'LATEST_C02_CANDIDATE','candidatePath':CANDIDATE,'candidateSha256':fingerprint(CANDIDATE)['sha256'],'baseAssetPath':BASE,'baseAssetSha256':FROZEN_BASE,'ledgerPath':LEDGER,'ledgerSha256':fingerprint(LEDGER)['sha256'],'adoption1Path':ADOPTION,'adoption1Sha256':fingerprint(ADOPTION)['sha256'],'sourcePlanPath':PLAN,'sourcePlanSha256':FROZEN_PLAN,'sourceExcerptPath':EXCERPTS,'sourceExcerptSha256':FROZEN_EXCERPTS,'sources':[fingerprint(x) for x in dict.fromkeys(evidence)],'liveImportAccepted':False,'blockingGaps':['C02_12_ROUTES_6_RESULTS_RUNTIME_DISK_RESUME_AND_RENDER_ACCEPTANCE_PENDING','LIVE_CATALOG_AND_SAVE_MEANING_MIGRATION_NOT_ACCEPTED'],'preparationStatus':'SOURCE_BOUND_LATEST_C02_OWNER_ACTION_ADOPTED_RUNTIME_AND_RENDER_ACCEPTANCE_PENDING','payloadSha256':fingerprint(CANDIDATE)['sha256'],'candidateCounts':counts,'expectedRoutes':12,'expectedResults':6,'stableBranchJobs':JOBS,'branchAxes':AXES,'sourcePresentationMapping':presentation_mapping,'completionBridge':{'provenanceOperationId':'OP_C02_WRITE_EVENT_MEMORY','nativeNodeOperationRegistered':False,'implementation':'CoreCompletionPayloadData -> CoreCompletionCommitter -> EventMemoryCommitter','commonMemoryId':'MEM_C02_NAMED_ZONE_COMPLETED','setterOperationId':'OP_C02_SET_NAMED_ZONE_COMPLETED','setterAtNodeId':'N_C02_COMPLETE_99'},'fitnessEvidence':{'value':3,'sourcePath':WIRING,'sourcePageId':'3da5072731a7811ca02ae026a536d3ec','exactSourceFragment':re.search(r'[^\n]*fitness\s*//\s*현행 콘텐츠는 3 STRONG PASS를 기준[^\n]*',core_contract).group(),'notInferredFromC01':True},'graphPaths':terminal,'excludedHistoricalNodeIds':sorted(LEGACY_NODES),'sourceContentPolicy':'Verbatim208 lines/16 UI strings. Blank permanent Dialogue/Variant/Text IDs, SourceNode fallback. Full approved/historical sources remain untouched.','contentRevisionPolicy':'Schema2/revision2 is isolated technical candidate metadata, not a Save migration or live import.'}
    write(MANIFEST,manifest)
    print(json.dumps({'candidate':CANDIDATE,'sha256':manifest['candidateSha256'],'counts':counts,'routes':len(terminal),'liveImportAccepted':False},ensure_ascii=False))

if __name__=='__main__':main()
