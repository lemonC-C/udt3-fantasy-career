from pathlib import Path
import json,hashlib
P=Path(__file__).parent
packet=json.loads((P/'pilot-packet.json').read_text(encoding='utf-8'))
dataset=json.loads(Path('N:/개인/0게임개발/UDT3/Resonance_F_v0_2/20261007/data-v01.json').read_text(encoding='utf-8'))
event=next(e for e in dataset['events'] if e['id']==packet['eventId'].replace('EV_CORE_',''))
checks=[]
def check(value,label):
    assert value,label
    checks.append(label)
check(packet['originalChoices']==[{'jobId':dataset['jobs'][c['job']]['tieKey'],'text':c['text'],'source':c['source']} for c in event['choices']],'Final4 text/order/source preserved')
check(len(set(c['jobId'] for c in packet['originalChoices']))==4,'Four distinct original Jobs')
check(packet['jobId'] not in [c['jobId'] for c in packet['originalChoices']],'Bonus does not duplicate Final4')
j=next(j['index'] for j in dataset['jobs'] if j['tieKey']==packet['jobId'])
check(packet['reserveSource']['text']==event['candidates'][j]['hook'],'Candidate source exact quote')
check(packet['reserveSource']['effectiveFit']==event['candidates'][j]['effectiveFit']=='R','Reserve remains content gated')
for key in ['preserveFinal4','noDuplicateJob','actualChoiceOnlyEvidence','actualDisplayedOpportunity','restoreDisplayedSnapshot']:
    check(packet['structure'][key],key)
check(packet['structure']['maximumBonus']==1,'Maximum one Bonus')
check(not packet['structure']['absenceIsRejection'],'No exposure is not rejection')
check(packet['parameters']['status']=='REVIEW' and all(packet['parameters'][k] is None for k in ['threshold','interestWindow','cooldown','weights']),'Numeric preset not silently adopted')
check(all(v is None for v in packet['newStableIds'].values()),'No new game Stable ID adopted')
check(all(v is None for v in packet['content'].values()),'No fabricated canonical dialogue or style')
check(len(packet['executionReview']['methods'])==2 and packet['executionReview']['status']=='AUTHORING_OUTLINE_NOT_CANON','Two distinct execution outlines are only review proposals')
check(all(packet['guards'].values()),'All separation and truth guards retained')
c=packet['resultContract']
check(c['newJobEvidenceOnChoice']==1 and c['newJobEvidenceOnDisplay']==0,'Actual choice Evidence exactly once')
check(c['rewardPolicy']=='NONE' and c['newGold']==c['newTrust']==c['newStatEvidence']==0,'No unsolicited rewards or diagnostic gates')
check(c['commonRevealOnlyAtReconvergence'] and not c['resumeReapplyEvidence'],'Common reveal and resume boundary retained')
check(not packet['runtimeActivated'] and packet['saveVersion']==16,'Runtime inactive Save16')
check(packet['workflow']['completedStages']==5 and packet['workflow']['totalStages']==13,'Workflow does not inflate completion')
gaps=[k for k,v in packet['content'].items() if v is None]+['stableIdBinding','actualExposureLedger','entrySnapshotMigration','approvedCandidateWhitelist','numericPolicyAdoption','UnityPilotQA']
result={'status':'PASS_PREPARATION_NOT_RUNTIME','checks':len(checks),'runtimeReady':False,'canonHandoffGaps':gaps,'newGameStableIds':0,'productionActivated':False,'packetSha256':hashlib.sha256((P/'pilot-packet.json').read_bytes()).hexdigest()}
(P/'validation.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(result,ensure_ascii=False))
