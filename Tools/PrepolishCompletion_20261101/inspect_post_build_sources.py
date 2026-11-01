from pathlib import Path
import hashlib,json,difflib
ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=ROOT.parent/'Review/prepolish_completion_20261101'
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest() if path.is_file() else 'MISSING'
baseline=json.loads((OUT/'build-input-source-fingerprints.json').read_text(encoding='utf-8'))
rows=[]
for row in baseline['sourceFingerprints']:
    relative=Path(row['path'])
    source=(ROOT/relative).resolve();source.relative_to(ROOT.resolve())
    clone=(CLONE/relative).resolve();clone.relative_to(CLONE.resolve())
    current,after=sha(source),sha(clone)
    if current!=row['sha256'] or after!=row['sha256']:
        value={'path':row['path'],'before':row['sha256'],'production':current,'cloneAfter':after,'productionUnchanged':current==row['sha256']}
        if source.is_file() and clone.is_file():
            a=source.read_text(encoding='utf-8-sig').splitlines();b=clone.read_text(encoding='utf-8-sig').splitlines()
            delta=list(difflib.unified_diff(a,b,fromfile='production',tofile='clone-after-build',n=2))
            value['diffLines']=len(delta)
            target=OUT/('post-build-source-diff-'+str(len(rows))+'.txt')
            target.write_text('\n'.join(delta)+'\n',encoding='utf-8')
            value['diffFile']=str(target)
        rows.append(value)
report={'status':'DIFFERENCES_REQUIRE_REVIEW' if rows else 'PASS','checked':len(baseline['sourceFingerprints']),'differences':rows,'productionUnchanged':all(r['productionUnchanged'] for r in rows)}
(OUT/'post-build-source-differences.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(report,ensure_ascii=False))
