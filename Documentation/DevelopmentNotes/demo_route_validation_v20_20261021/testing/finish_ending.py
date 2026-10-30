from pathlib import Path
import sys,time,json,datetime,hashlib
sys.path.insert(0,str(Path(__file__).parent));from route_client import *
route=sys.argv[1];prefix=sys.argv[2];folder=Path('D:/CodexData/temp/UDT3-DemoRouteGui-20261021-'+route)
def utc():return datetime.datetime.now(datetime.timezone.utc).isoformat()
start=utc();time.sleep(8.2);send(route,'screenshot',file=prefix+'_narration_after8sec.png');issued=utc();s=send(route,'mouse-click',x=640,y=360,holdSeconds=.14)
observations=[];first=time.monotonic();mid=False
while time.monotonic()-first<15:
 s=status(route);texts=[t['text'] for t in s['texts'] if t['visible']];observations.append(dict(utc=s['utc'],frame=s['frame'],playing=s['playing'],texts=texts,diskSha=s.get('disk',{}).get('sha256')))
 if not s['playing']:break
 if not mid and time.monotonic()-first>=2.0:
  send(route,'screenshot',file=prefix+'_thanks_mid.png');mid=True
 time.sleep(.15)
else:raise RuntimeError('Demo did not end within observer limit')
s=send(route,'status');qa=Path(s['disk']['path']);raw=shared_bytes(qa);dest=OUT/'validation'/(prefix+'_completed_raw.json');dest.write_bytes(raw)
report=dict(scope='Actual resumed genuine ending,8.2sec narration wait then pointer input; no phase/time/state injection',waitBeganUtc=start,nextIssuedUtc=issued,observations=observations,completedObservedUtc=utc(),completedFileMtimeUtc=datetime.datetime.fromtimestamp(qa.stat().st_mtime,datetime.timezone.utc).isoformat(),completedRaw=str(dest),completedSha256=hashlib.sha256(raw).hexdigest(),statusDiskSha=s['disk']['sha256'],observerRequest=str(folder/'thanks_observation_request.json'),observerPng=str(folder/'screenshots/900_actual_thanks_observed.png'),gamePlayStopped=not s['playing'])
(OUT/'validation'/(prefix+'_ending_observation.json')).write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('Thanks actual visible?',any(any('감사' in t for t in o['texts']) for o in observations),'Play stopped',not s['playing'],'observer PNG',Path(report['observerPng']).exists(),flush=True)
if not any(any('감사' in t for t in o['texts']) for o in observations):raise RuntimeError('Thank-you popup was not observed; preserve evidence')
if not Path(report['observerPng']).exists():raise RuntimeError('Actual observer PNG missing')
send(route,'quit');print('Owned Editor quit requested',flush=True)
