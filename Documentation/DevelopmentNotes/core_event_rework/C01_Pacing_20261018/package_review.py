from pathlib import Path
import hashlib
import json
import zipfile

HERE = Path(__file__).resolve().parent


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    candidate = json.loads((HERE/'presentation_candidate.json').read_text(encoding='utf-8'))
    ledger = json.loads((HERE/'workflow_state_v2.json').read_text(encoding='utf-8'))
    proof_names = ['presentation_verification.json','browser_verification.json','browser_native_verification.json']
    proofs = {n:json.loads((HERE/n).read_text(encoding='utf-8')) for n in proof_names}
    assert all(x['status']=='PASS' for x in proofs.values())
    html_sha = digest(HERE/'index.html')
    for name in proof_names[1:]:
        assert proofs[name]['htmlSha256']==html_sha, name+' is stale'
    baseline_manifest = json.loads((HERE.parent/'G2_20261017/final_source_manifest.json').read_text(encoding='utf-8-sig'))
    preservation=[]
    for original in baseline_manifest['files']:
        path=Path(original['path'])
        preservation.append({'path':str(path),'expectedSha256':original['sha256'],'currentSha256':digest(path),'unchanged':digest(path)==original['sha256']})
    assert all(x['unchanged'] for x in preservation), 'G2 baseline changed; inspect before packaging'
    assert digest(Path(candidate['source']['path']))==candidate['source']['sha256']
    (HERE/'preservation_check.json').write_text(json.dumps({'status':'PASS','files':preservation,'approvedSourceUnchanged':True,'scope':'18 files from G2 final source manifest and approved G1 source. Not a full production workspace scan.'},ensure_ascii=False,indent=2),encoding='utf-8')
    package={
        'version':2,'createdDate':'2026-10-18','status':'P1_AWAITING_USER_REVIEW',
        'directionApproved':True,'presentationUserApproved':False,'unityV2Implemented':False,
        'entryPoint':str(HERE/'index.html'),'candidate':str(HERE/'presentation_candidate.json'),
        'source':candidate['source'],'metrics':candidate['metrics'],
        'notion':{'workflow':'https://app.notion.com/p/3fc5072731a781d3ae96d33eaafd49cc','presentation':'https://app.notion.com/p/3fc5072731a7811b87c6d472a31e8efa'},
        'progress':ledger['current'],
        'verification':{n:{'status':p['status'],'path':str(HERE/n)} for n,p in proofs.items()},
        'limitations':['HTML presentation/input review only','No Unity v2 execution or RunState writes','No new dialogue','No XP/Gold/Trust/card changes','No normal growth reachability proof','No production life callback integration','No reading time or fun measurement'],
        'reviewQuestions':['상황과 네 책임을 이해할 수 있는가?','역할·방법·능력 차이와 즉시 성과가 보이는가?','남은 대사 밀도와 화면 묶음을 어떻게 수정할까?']
    }
    selected=[p for p in HERE.iterdir() if p.is_file() and p.suffix in {'.py','.json','.html','.txt'} and p.name not in {'review_package_v2.json','package_integrity.json'}]
    selected+=list((HERE/'assets').glob('*'))+list((HERE/'screenshots').glob('*.png'))
    package['files']=[{'path':str(p.relative_to(HERE)),'bytes':p.stat().st_size,'sha256':digest(p)} for p in sorted(selected)]
    package_path=HERE/'review_package_v2.json'
    package_path.write_text(json.dumps(package,ensure_ascii=False,indent=2),encoding='utf-8')
    archive=HERE/'C01_Pacing_Review_v2_20261018.zip'
    with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED) as z:
        for p in selected+[package_path]:z.write(p,p.relative_to(HERE))
    with zipfile.ZipFile(archive) as z:
        assert z.testzip() is None
        members=len(z.namelist())
    receipt={'status':'PASS','archive':str(archive),'sha256':digest(archive),'members':members,'htmlSha256':html_sha,'package':str(package_path),'production':ledger['current']['overallProductionPercent'],'approval':ledger['current']['overallApprovalPercent']}
    (HERE/'package_integrity.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(receipt,ensure_ascii=False))


if __name__=='__main__':main()
