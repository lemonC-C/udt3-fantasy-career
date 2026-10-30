import json, re, hashlib
from pathlib import Path
p = Path(__file__).parent / 'NpcAutoSelection_20261003'
rows = json.loads((p / 'notion-manuscript-readback.json').read_text(encoding='utf-8'))
checks=[]
for r in rows:
    expected=json.loads((p / f'notion-upload-part-{r["index"]}.json').read_text(encoding='utf-8'))['pages'][0]['content']
    actual=r['result']['text']
    e=re.findall(r'```plain text\n(.*?)\n```',expected,re.S)
    a=re.findall(r'```plain text\n(.*?)\n```',actual,re.S)
    assert e and e==a, f'Notion readback differs: {r["index"]}'
    assert not r['result'].get('truncated',False), 'Truncated page'
    checks.append({'part':r['index'],'blocks':len(e),'characters':sum(map(len,e)), 'sha256':hashlib.sha256(''.join(a).encode()).hexdigest()})
assert len(checks)==44
jobs=json.loads((p/'notion-upload-jobs.json').read_text(encoding='utf-8'))
sources=[]
for index in range(15):
    manifest=json.loads((p/f'notion-manuscript-{index}.json').read_text(encoding='utf-8'))
    chunks=[]
    for job in jobs:
        if job['npcIndex']!=index:continue
        row=next(r for r in rows if r['index']==job['index'])
        chunks.extend(re.findall(r'```plain text\n(.*?)\n```',row['result']['text'],re.S))
    source=Path(__file__).resolve().parents[1]/manifest['localSource']
    original=source.read_text(encoding='utf-8-sig')
    assert ''.join(chunks)==original, f'Whole-source mismatch: {source}'
    sources.append({'source':manifest['localSource'],'sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'characters':len(original)})
report={'status':'PASS','sources':sources,'pages':44,'blocks':sum(x['blocks'] for x in checks),'characters':sum(x['characters'] for x in checks),'parts':checks}
(p / 'notion-manuscript-verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print({k:v for k,v in report.items() if k not in ('parts','sources')}, 'Whole original files:',len(sources))
