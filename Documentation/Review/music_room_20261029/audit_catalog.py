from pathlib import Path
import re,json
root=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3')
refs={}
for p in root.rglob('*'):
    if p.suffix not in ('.asset','.unity','.prefab'): continue
    try: t=p.read_text(encoding='utf-8-sig')
    except Exception: continue
    for g in set(re.findall(r'guid: ([0-9a-f]{32})',t)):
        refs.setdefault(g,[]).append(str(p.relative_to(root)))
rows=[]
for p in sorted((root/'Audio/Bgm').rglob('*.mp3')):
    m=re.search(r'guid: ([0-9a-f]{32})',Path(str(p)+'.meta').read_text())
    if not m: continue
    g=m[1]; paths=refs.get(g,[])
    rows.append(dict(id=g,name=p.stem,path=str(p.relative_to(root)),refs=paths))
out=Path('D:/unity/project/UDT3/Review/music_room_20261029/audio-reference-audit.json')
out.write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
for r in rows: print(r['id'],r['name'],len(r['refs']),';'.join(r['refs'][:3]))
