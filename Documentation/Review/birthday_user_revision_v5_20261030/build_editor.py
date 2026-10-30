from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parent
review=(root/'review.html').read_text(encoding='utf-8')
source,_=json.JSONDecoder().raw_decode(review.split('const data=',1)[1])
entries=[]
for n,scene in source['scenes'].items():
    for i,block in enumerate(scene['text'].split('\n\n')):
        if block.startswith('[참석 NPC '):continue
        speaker,text=block.split('\n',1)
        entries.append(dict(id=f'scene:{n}:{i}',kind='scene',group=n,title=scene['title'],speaker=speaker,text=text))
for ident,npc in source['npcs'].items():
    for count,line in npc['lines'].items():
        entries.append(dict(id=f'npc:{ident}:{count}',kind='npc',group=ident,title=npc['name'],speaker=npc['name'],attendance=int(count),text=line))
fingerprint=hashlib.sha256(json.dumps(entries,ensure_ascii=False,sort_keys=True).encode()).hexdigest()
data=json.dumps(dict(schemaVersion=1,source='birthday_user_revision_v5_20261030',fingerprint=fingerprint,entries=entries,scenes=source['scenes'],npcs=source['npcs']),ensure_ascii=False).replace('</','<\\/')
template=(root/'editor.template.html').read_text(encoding='utf-8')
(root/'editor.html').write_text(template.replace('__DATA__',data),encoding='utf-8')
(root/'editor_baseline.json').write_text(json.dumps({'source':'birthday_user_revision_v5_20261030','fingerprint':fingerprint,'entries':entries},ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'editableEntries':len(entries),'npcLines':65,'sourceFingerprint':fingerprint}))
