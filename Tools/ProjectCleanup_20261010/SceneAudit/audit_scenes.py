from pathlib import Path
from collections import Counter, defaultdict
import re, json, sys, shutil

ROOT = Path('D:/unity/project/UDT3/UDT3')
OUT = ROOT / 'Tools/ProjectCleanup_20261010/SceneAudit'
OUT.mkdir(parents=True, exist_ok=True)
FINAL = '--final' in sys.argv
guid_map = defaultdict(list)
for base in ['Assets', 'Packages', 'Library/PackageCache']:
    for p in (ROOT / base).rglob('*.meta'):
        match = re.search(r'^guid: ([a-f0-9]{32})', p.read_text(encoding='utf-8-sig', errors='replace'), re.M)
        if match:
            guid_map[match[1]].append(str(p.relative_to(ROOT))[:-5].replace('\\', '/'))

def value(body, field, default=''):
    m = re.search(r'^  ' + re.escape(field) + r': (.*)$', body, re.M)
    result=m[1] if m else default
    if result.startswith('"') and result.endswith('"'):
        result=result[1:-1]
        result=re.sub(r'\\u([a-fA-F0-9]{4})',lambda x:chr(int(x[1],16)),result)
        result=re.sub(r'\\x([a-fA-F0-9]{2})',lambda x:chr(int(x[1],16)),result)
        result=result.replace('\\n','\n').replace('\\"','"')
    return result

def reference(body, field):
    m = re.search(r'^  ' + re.escape(field) + r': \{fileID: (-?\d+)', body, re.M)
    return int(m[1]) if m else 0

def parse_asset(path):
    text = path.read_text(encoding='utf-8-sig', errors='replace')
    pieces = re.split(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\s*$', text, flags=re.M)
    objects = {}
    for i in range(1, len(pieces), 3):
        kind, oid, body = int(pieces[i]), int(pieces[i+1]), pieces[i+2]
        entry = dict(id=oid, typeId=kind, type=body.lstrip().split(':',1)[0], body=body)
        entry['gameObject'] = reference(body, 'm_GameObject')
        entry['enabled'] = value(body, 'm_Enabled', '1')
        entry['name'] = value(body, 'm_Name')
        if kind == 114:
            m = re.search(r'm_Script: \{fileID: (-?\d+)(?:, guid: ([a-f0-9]{32}))?', body)
            entry['scriptGuid'] = m[2] if m and m[2] else ''
            entry['script'] = guid_map.get(entry['scriptGuid'], [value(body,'m_EditorClassIdentifier') or 'UNKNOWN'])[0]
        objects[oid] = entry
    game_objects = {i: o for i,o in objects.items() if o['typeId']==1}
    transforms = {i: o for i,o in objects.items() if o['typeId'] in [4,224]}
    transform_by_go = {o['gameObject']: o for o in transforms.values()}
    def hierarchy(go_id, seen=None):
        seen = set() if seen is None else seen
        if go_id in seen: return '[cycle]'
        seen.add(go_id)
        go = game_objects.get(go_id)
        if not go: return '[stripped]' if go_id in objects else '[missing]'
        tr = transform_by_go.get(go_id)
        parent_tr = reference(tr['body'],'m_Father') if tr else 0
        parent_go = transforms.get(parent_tr,{}).get('gameObject',0)
        return (hierarchy(parent_go,seen)+'/' if parent_go else '') + go['name']
    missing_local = []
    for oid, obj in objects.items():
        for m in re.finditer(r'(?m)^([^\n]*?)\{fileID: (-?\d+)\}', obj['body']):
            rid = int(m[2])
            if rid != 0 and rid not in objects:
                missing_local.append(dict(object=oid, field=m[1].strip(), reference=rid))
    missing_external=[]
    for guid in sorted(set(re.findall(r'guid: ([a-f0-9]{32})',text))):
        if guid not in guid_map and not guid.startswith('0000000000000000'):
            missing_external.append(guid)
    missing_scripts=[]
    for o in objects.values():
        if o['typeId']==114 and (not o.get('scriptGuid') or (o['scriptGuid'] not in guid_map and not o['scriptGuid'].startswith('0000000000000000'))):
            missing_scripts.append(dict(id=o['id'],object=hierarchy(o['gameObject']),guid=o.get('scriptGuid'),script=o.get('script')))
    nodes=[]
    for gid,go in game_objects.items():
        components=[]
        for cm in re.finditer(r'- component: \{fileID: (-?\d+)\}', go['body']):
            cid=int(cm[1]); comp=objects.get(cid)
            components.append(dict(id=cid,type=comp.get('script',comp['type']) if comp else 'MISSING_COMPONENT',enabled=comp['enabled'] if comp else '',key=value(comp['body'],'key') if comp else '',group=value(comp['body'],'group') if comp else ''))
        tr=transform_by_go.get(gid)
        nodes.append(dict(id=gid,path=hierarchy(gid),name=go['name'],active=value(go['body'],'m_IsActive'),parent=reference(tr['body'],'m_Father') if tr else 0,position=value(tr['body'],'m_AnchoredPosition') if tr else '',size=value(tr['body'],'m_SizeDelta') if tr else '',components=components))
    counts=Counter((o.get('script') or o['type']) for o in objects.values())
    controls=[dict(id=o['id'],object=hierarchy(o['gameObject']),key=value(o['body'],'key'),group=value(o['body'],'group'),body=o['body']) for o in objects.values() if o.get('script','').endswith('/SceneUiControl.cs')]
    return dict(path=str(path.relative_to(ROOT)).replace('\\','/'),gameObjects=len(nodes),yamlObjects=len(objects),inactiveGameObjects=sum(n['active']=='0' for n in nodes),prefabInstances=sum(o['typeId']==1001 for o in objects.values()),componentCounts=dict(counts),missingLocalReferences=missing_local,missingExternalGuids=missing_external,missingScripts=missing_scripts,nodes=nodes,controls=controls)

assets=sorted(list((ROOT/'Assets').rglob('*.unity'))+list((ROOT/'Assets').rglob('*.prefab')))
reports=[parse_asset(p) for p in assets]
out=dict(summary=dict(scenes=sum(p.suffix=='.unity' for p in assets),prefabs=sum(p.suffix=='.prefab' for p in assets),gameObjects=sum(r['gameObjects'] for r in reports),missingLocalReferences=sum(len(r['missingLocalReferences']) for r in reports),missingExternalGuids=sum(len(r['missingExternalGuids']) for r in reports),missingScripts=sum(len(r['missingScripts']) for r in reports)),duplicateGuids={k:v for k,v in guid_map.items() if len(v)>1},assets=reports)
(OUT/('final-scene-inventory.json' if FINAL else 'scene-inventory.json')).write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
for report in reports:
    if '/GameFlow/' in report['path']:
        lines=[]
        for node in report['nodes']:
            comps=', '.join((Path(c['type']).name if '/' in c['type'] else c['type'])+(' [disabled]' if c['enabled']=='0' else '') for c in node['components'])
            lines.append(f"{node['path']} | active={node['active']} | {comps}")
        destination=OUT/(Path(report['path']).stem+'-hierarchy.txt')
        if FINAL and destination.exists():
            before=OUT/'BeforeCleanupHierarchy'
            before.mkdir(exist_ok=True)
            backup=before/destination.name
            if not backup.exists():shutil.copy2(destination,backup)
        destination.write_text('\n'.join(lines),encoding='utf-8')
print(json.dumps(out['summary'],ensure_ascii=False))
print('Duplicate GUIDs:',len(out['duplicateGuids']))
for r in reports:
    if '/GameFlow/' in r['path'] or r['missingScripts'] or r['missingLocalReferences'] or r['missingExternalGuids']:
        print(r['path'], 'objects',r['gameObjects'],'inactive',r['inactiveGameObjects'],'prefabInstances',r['prefabInstances'],'missing',len(r['missingLocalReferences']),len(r['missingExternalGuids']),len(r['missingScripts']))
