from pathlib import Path
import json,re
base=Path(__file__).parent
library=json.loads((base/'library-index.json').read_text(encoding='utf-8'))
sourceindex=json.loads((base/'extracted-source-index.json').read_text(encoding='utf-8'))
events=[]
for i in range(1,14):
 text=(base/f'source-{i:02d}-full-text.txt').read_text(encoding='utf-8')
 if i==2:
  boundaries=[('GAIOS-EV1','01. 신뢰 사건 01 — 《말을 데려가기 전에》','02. 신뢰 사건 02 — 《돌아올 짐까지》'),('GAIOS-EV2','02. 신뢰 사건 02 — 《돌아올 짐까지》','06. 제작 메모')]
  for eid,start,end in boundaries:
   begin=text.index(start)
   ending=text.find(end,begin+len(start))
   if ending<0:ending=text.find('원문 끝',begin)
   body=text[begin:ending]
   events.append(dict(sourceIndex=i,eventId=eid,title=start,fullText=body,startLine=text[:begin].count('\n')+1))
 else:
  for match in re.finditer(r'(?m)^([A-Z]+-EV[12])\s*\|\s*(.+)$',text):
   begin=match.start();ending=text.find('\n원문 끝',begin)
   if ending<0:raise Exception('missing end '+match.group(1))
   body=text[begin:ending]
   if not any(x['eventId']==match.group(1) for x in events):
    events.append(dict(sourceIndex=i,eventId=match.group(1),title=match.group(2),fullText=body,startLine=text[:begin].count('\n')+1))
for event in events:
 parts=[]
 search=event['title'].split('《')[-1].split('》')[0]
 for part in sourceindex[event['sourceIndex']-1]['parts']:
  raw=json.loads((base/part['sourceFile']).read_text(encoding='utf-8'))['structuredContent']
  if search in raw['text']:
   parts.append(dict(title=raw['title'],url=raw['url'],file=part['sourceFile']))
 event['sourceParts']=parts
 lines=event['fullText'].splitlines()
 hits=[]
 for n,line in enumerate(lines):
  if re.search(r'조건|Stage\s*[0123]|신뢰|친밀|권한|허락|불가|거절|사양|제안|수치|보상|실제|범위|한정|완료|관계|메모|기록할|발동|해금|수락|XP|Gold|시간·비용|미정|원문',line):
   hits.append(dict(line=event['startLine']+n,text=line,context=lines[max(0,n-1):min(len(lines),n+3)]))
 event['formalLines']=hits
 (base/(event['eventId']+'-full.txt')).write_text(event['fullText'],encoding='utf-8')
 (base/(event['eventId']+'-formal.txt')).write_text('\n'.join(f"L{x['line']} {x['text']}" for x in hits),encoding='utf-8')
(base/'trust-events.json').write_text(json.dumps(events,ensure_ascii=False,indent=2),encoding='utf-8')
cameos=[]
for i in range(1,14):
 text=(base/f'source-{i:02d}-full-text.txt').read_text(encoding='utf-8')
 if i==2:continue
 seen=set();compact=[]
 for match in re.finditer(r'(?m)^([A-Z]+-CM[1-6])\s*\|\s*(.+)$',text):
  eid=match.group(1)
  if eid in seen:continue
  seen.add(eid);begin=match.start();end=text.find('\n원문 끝',begin)
  body=text[begin:end];lines=body.splitlines();parts=[]
  for part in sourceindex[i-1]['parts']:
   if eid in (base/part['sourceFile'].replace('.json','-text.txt')).read_text(encoding='utf-8'):
    parts.append(dict(title=part['title'],url=part['url'],file=part['sourceFile']))
  cameos.append(dict(sourceIndex=i,eventId=eid,title=match.group(2),sourceParts=parts,fullText=body,startLine=text[:begin].count('\n')+1))
  compact.append('\n'.join(lines[:11]+['[후반 메모]']+lines[-7:]))
 (base/f'source-{i:02d}-cameos-compact.txt').write_text('\n\n'.join(compact),encoding='utf-8')
gaios=(base/'source-02-full-text.txt').read_text(encoding='utf-8')
gaiosMatches=list(re.finditer(r'(?m)^(0[1-6]\. Cameo ([A-F]))\s*—\s*(.+)$',gaios))
for n,match in enumerate(gaiosMatches):
 begin=match.start()
 end=gaiosMatches[n+1].start() if n+1<len(gaiosMatches) else gaios.index('07. 여섯 장면의 구분과 반복용 짧은 말',begin)
 body=gaios[begin:end]
 cameos.append(dict(sourceIndex=2,eventId='GAIOS-CM'+str(n+1),title=match.group(3),sourceParts=[dict(title=sourceindex[1]['parts'][p-1]['title'],url=sourceindex[1]['parts'][p-1]['url'],file=sourceindex[1]['parts'][p-1]['sourceFile']) for p in [4,5]],fullText=body,startLine=gaios[:begin].count('\n')+1))
(base/'cameos.json').write_text(json.dumps(sorted(cameos,key=lambda c:(c['sourceIndex'],c['eventId'])),ensure_ascii=False,indent=2),encoding='utf-8')
assert len(cameos)==78,len(cameos)
assert len(events)==26,len(events)
print('events',len(events))
for e in events:
 print(e['eventId'],e['title'], 'chars',len(e['fullText']),'sources',len(e['sourceParts']))
