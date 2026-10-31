"""Verify design evidence and copy only audit tools/reports to the private backup.

No production, save, public hosting, or build files are changed.
"""
from pathlib import Path
import hashlib,json,shutil
ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
OUT=Path('D:/unity/project/UDT3/Review/exploration_xp_contract_20261031')
REPO=Path('D:/GitHub/udt3-fantasy-career')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(name):return json.loads((OUT/name).read_text(encoding='utf-8-sig'))
def main():
    names=['actual-api-probe.json','independent_comparison.json','independent_actual_comparison.json',
           'mechanics-audit.json','browser_verification.json','proposal.json','source_manifest_after.json','notion-publication.json']
    evidence={name:read(name) for name in names}
    assert evidence['actual-api-probe.json']['status']=='PASS'
    assert evidence['independent_actual_comparison.json']['status']=='PASS'
    assert evidence['browser_verification.json']['status']=='PASS'
    assert evidence['proposal.json']['status']=='REVIEW_NOT_APPROVED_NOT_APPLIED'
    assert evidence['source_manifest_after.json']['status']=='UNCHANGED'
    assert evidence['notion-publication.json']['status']=='PUBLISHED_READBACK_VERIFIED'
    for name,digest in evidence['independent_actual_comparison.json']['inputSha256'].items():
        assert sha(Path(name))==digest,('independentEvidenceStale',name)
    baseline=read('source_manifest_before.json')
    for row in baseline['files']:
        assert sha(ROOT/row['path'])==row['sha256'],('productionChanged',row['path'])
        assert sha(REPO/row['path'])==row['sha256'],('backupBaselineChanged',row['path'])
    receipt={'status':'REVIEW_VERIFIED_NOT_APPROVED_NOT_APPLIED','baselineCommit':baseline['baselineCommit'],
      'productionFilesVerifiedUnchanged':len(baseline['files']),'saveVersion':25,'newBuildCreated':False,
      'publicDemoUpdated':False,'ownerSaveAccess':False,'seasonalEventsHold':True,
      'actualDomainVerification':{'routes':len(evidence['actual-api-probe.json']['routes']),
        'checks':evidence['actual-api-probe.json']['checks'],'syntheticQuoteCases':3,
        'policyPaid':'Existing elapsed-time XP only; candidate calculations do not pay XP',
        'fixture':'RunSeed0/DEBUG_U2/owned-memory/synthetic stats/one field',
        'physicalUiOrHostUnlockClaim':False},
      'independentActualChecks':evidence['independent_actual_comparison.json']['assertions'],
      'independentArithmeticChecks':evidence['independent_comparison.json']['assertions'],
      'browserChecks':evidence['browser_verification.json']['checks'],
      'proposedPolicy':'Success-count / frozen whole-step capacity, cap24, existing4:12:8 vector',
      'futureMigration':'Old policy0 retained; new manual outings policy1 only after approval; candidate Save26 with Core feature boundary25 retained',
      'evidenceSha256':{name:sha(OUT/name) for name in names},
      'limits':['No natural-player mean or statistical encounter forecast',
        'No actual new-policy settlement/UI/save implementation','No C05-C18 or five-year growth signoff',
        'Active outdoor patrol can still earn XP; no claim of eliminating all repetition'],
      'next':'Owner policy review, then implementation/save migration/result UI regression'}
    (OUT/'audit_receipt.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
    for p in HERE.rglob('*'):
        if not p.is_file() or '__pycache__' in p.parts or (p.suffix not in ['.cs','.py','.ps1','.cjs','.txt'] and p.name!='.gitattributes'):continue
        target=REPO/p.relative_to(ROOT);target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target)
    for p in OUT.iterdir():
        if not p.is_file() or (p.suffix not in ['.json','.txt','.html','.png'] and p.name!='.gitattributes'):continue
        target=REPO/'Documentation/Review/exploration_xp_contract_20261031'/p.name
        target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target)
    print(json.dumps({k:receipt[k] for k in ['status','productionFilesVerifiedUnchanged','saveVersion','newBuildCreated','publicDemoUpdated']},ensure_ascii=False))
if __name__=='__main__':main()
