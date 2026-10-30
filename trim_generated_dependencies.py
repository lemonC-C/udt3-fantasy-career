from pathlib import Path
import json
root=Path(__file__).resolve().parent
manifest=json.loads((root/'SNAPSHOT_MANIFEST.json').read_text(encoding='utf-8'))
excluded=[]
for row in manifest['sourceFiles']:
    parts={p.lower() for p in Path(row['path']).parts}
    if parts & {'analysis_deps','.venv','venv','site-packages'}:
        p=(root/row['path']).resolve();assert p.is_relative_to(root.resolve())
        if p.exists():p.unlink()
        excluded.append(row)
paths={x['path'] for x in excluded}
manifest['sourceFiles']=[x for x in manifest['sourceFiles'] if x['path'] not in paths]
manifest['fileCount']=len(manifest['sourceFiles']);manifest['bytes']=sum(x['bytes'] for x in manifest['sourceFiles'])
manifest['excludedInstalledAnalysisDependencies']={'files':len(excluded),'bytes':sum(x['bytes'] for x in excluded),'examples':[x['path'] for x in excluded[:8]]}
(root/'SNAPSHOT_MANIFEST.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2),encoding='utf-8')
ignore=(root/'.gitignore').read_text(encoding='utf-8')+'\n**/analysis_deps/**\n**/.venv/**\n**/venv/**\n**/site-packages/**\n'
(root/'.gitignore').write_text(ignore,encoding='utf-8')
print(json.dumps({'excludedInstalledDependencyFiles':len(excluded),'MiB':round(sum(x['bytes'] for x in excluded)/1048576,1),'remainingFiles':manifest['fileCount'],'remainingGiB':round(manifest['bytes']/1073741824,3)}))
