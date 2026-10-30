from pathlib import Path
import sys,json,hashlib,datetime
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
source=Path(sys.argv[1]).resolve();prefix=sys.argv[2];s=status('visit');qa=Path(s['disk']['path']);normalized=str(qa).replace('\\','/')
if '/UDT3_AutomatedAudit/DemoRouteV20_visit_normal/UDT3_DebugSave/game_flow_prototype_slot0.json' not in normalized:raise RuntimeError('Not exact owned QA auto namespace')
if not source.is_relative_to(OUT.resolve()):raise RuntimeError('Checkpoint outside v20')
raw=source.read_bytes();d=json.loads(raw.decode('utf-8-sig'))
if d['runId']!='b1bdb7975cb641598890288892d84a89' or d['saveVersion']!=23:raise RuntimeError('Not genuine A Save23')
old=qa.read_bytes();backup=OUT/'validation/checkpoints'/(prefix+'_previous_QA_auto.json')
if backup.exists():raise RuntimeError('Existing preservation file')
backup.write_bytes(old);qa.write_bytes(raw)
if qa.read_bytes()!=raw:raise RuntimeError('Replay bytes differ')
report={'scope':'Approved byte-exact replay of a genuine A checkpoint in only owned QA auto slot; no JSON field/score/tag/time/RNG edits; not a new natural 24-activity run','utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'checkpoint':str(source),'checkpointSha':hashlib.sha256(raw).hexdigest(),'priorOwnAutoArchive':str(backup),'priorSha':hashlib.sha256(old).hexdigest(),'ownAutoShaAfter':hashlib.sha256(qa.read_bytes()).hexdigest(),'runId':d['runId'],'phase':d['combatProgress']['phase'],'half':d['halfMonthIndex']}
(OUT/'validation'/(prefix+'_checkpoint_replay.json')).write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('Prepared',prefix,'phase',d['combatProgress']['phase'],'byte exact',True)
