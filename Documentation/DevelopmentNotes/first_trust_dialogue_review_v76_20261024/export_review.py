from pathlib import Path
import json,os
folder=Path(__file__).resolve().parent
packet=json.loads((folder/'first12_dialogue_REVIEW.json').read_text(encoding='utf-8-sig'))
p=folder/'첫_신뢰의뢰_12건_대사_검토본.txt'
header=p.read_text(encoding='utf-8-sig').split('='*60)[0]
parts=[header]
assert len(packet['records'])==12
for i,row in enumerate(packet['records'],1):
 c=row['contract'];parts.append(f"{'='*60}\n{i:02}. {row['npc']} — {c['title']}\n목표: {c['region']} / {c['item']} {c['quantity']}{c['unit']}\n조건: 친밀도 30 / 보상: 신뢰 ★1·완료 친밀도 +2\n\n")
 for key,label in [('request','부탁'),('handover','인계 전'),('completed','완료 후')]:
  parts.append('['+label+']\n')
  for line in row['blocks'][key]:
   assert '\n' not in line['text'];parts.append(line['speaker']+' | '+line['text']+'\n')
  parts.append('\n')
data=''.join(parts).encode('utf-8-sig');stage=p.with_name(p.name+'.stage');assert not stage.exists();stage.write_bytes(data);os.replace(stage,p);assert p.read_bytes()==data
print('Exported12 review manuscripts; no game files changed.')
