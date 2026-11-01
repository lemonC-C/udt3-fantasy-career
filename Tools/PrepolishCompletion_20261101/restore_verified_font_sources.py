"""Restore only the 17 proven-equivalent font copies in the owned audit clone.

All 3203 original production files and every expected clone delta must match before
the first write. Never writes production, gameplay data, settings, or a player save.
"""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json

ROOT=Path('D:/unity/project/UDT3/UDT3')
CLONE=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
REVIEW=ROOT.parent/'Review/prepolish_completion_20261101'
def read(path):return json.loads(path.read_text(encoding='utf-8-sig'))
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def need(value,message):
    if not value:raise RuntimeError(message)

def main():
    baseline=read(REVIEW/'build-input-source-fingerprints.json')
    differences=read(REVIEW/'post-build-source-differences.json')
    semantics=read(REVIEW/'font-serialization-semantics.json')
    need(semantics['status']=='SEMANTIC_EQUIVALENCE_OBSERVED' and semantics['pairs']==17,'Native equivalence proof for all17 required')
    for field in ['productionBaselineUnchangedBefore','productionBaselineUnchangedAfter','existingCloneAssetsUnchanged',
                  'allRawArraysDecodedAndMatched','allFontMeaningEqual','allTexturesEqual','allMaterialEffectiveStatesEqual','allTemporaryTextsConverged','temporaryAssetsDeleted']:
        need(semantics.get(field) is True,'Incomplete native proof: '+field)
    need(not semantics['unsupportedProperties'] and not semantics['importErrorsAndWarnings'] and not semantics['changedExistingClonePaths'],'Unresolved probe limitation or source mutation')
    delta={row['path']:row for row in differences['differences']}
    proofs={row['sourcePath']:row for row in semantics['results']}
    need(len(delta)==17 and set(delta)==set(proofs),'Exact17 source delta/proof identities required')
    expected={row['path']:row['sha256'] for row in baseline['sourceFingerprints']}
    need(len(expected)==3203,'Frozen3203 source file set required')
    # This independently runs after the probe Editor has fully exited. It checks
    # quitting callbacks too, instead of treating the probe's pre-exit check as final.
    for relative,digest in expected.items():
        source=(ROOT/relative).resolve();source.relative_to(ROOT.resolve())
        target=(CLONE/relative).resolve();target.relative_to(CLONE.resolve())
        need(source.is_file() and sha(source)==digest,'Production changed after initial build capture: '+relative)
        after=delta[relative]['cloneAfter'] if relative in delta else digest
        need(target.is_file() and sha(target)==after,'Unexpected post-exit clone mutation: '+relative)
    extra=baseline['extraOptInSmokeSource'];need(sha(Path(extra['path']))==extra['sha256'],'Injected opt-in runtime source changed since build capture')
    restored=[]
    for relative,row in delta.items():
        need(relative.startswith('Assets/_UDT3/UI/Fonts/') and relative.endswith('.asset'),'Non-font restoration refused')
        proof=proofs[relative]
        need(proof['beforeSha256']==row['before']==expected[relative] and proof['afterSha256']==row['cloneAfter'],'Literal before/after proof mismatch')
        for field in ['fontMeaningEqualBeforeReserialize','featureTableEqualBeforeReserialize','textureMeaningEqualBeforeReserialize',
                      'materialEffectiveStateEqualBeforeReserialize','fontMeaningEqualAfterReserialize','textureMeaningEqualAfterReserialize',
                      'materialEffectiveStateEqualAfterReserialize','beforeReserializationConvergesToAfterRaw','bothTemporaryTextsConverge']:
            need(proof.get(field) is True,'Font semantic mismatch: '+relative+' '+field)
        source,target=ROOT/relative,CLONE/relative
        target.write_bytes(source.read_bytes())
        need(sha(target)==expected[relative],'Exact clone font restoration failed')
        restored.append({'path':relative,'preBuildSourceSha256':expected[relative],'temporaryCloneSerializationSha256':row['cloneAfter'],'restoredSha256':sha(target)})
    for relative,digest in expected.items():
        need(sha(ROOT/relative)==digest and sha(CLONE/relative)==digest,'Final3203 parity failed: '+relative)
    report={'status':'PASS','completedUtc':datetime.now(timezone.utc).isoformat(),'sourceFilesChecked':3203,'restoredFontAssets':17,
            'postEditorExitGuardPassed':True,'productionUnchanged':True,'cloneRestoredExactly':True,
            'nativeSemanticEquivalenceVerified':True,'temporaryCanonicalSerializationConverged':True,
            'sourceMutationExceptionWaived':False,'ownerApprovalClaimed':False,'publicDeployment':False,
            'decision':'Accept the observed representation normalization only after exact native field/material/texture equality and temporary reserialization convergence for all17. Restore the disposable clone to original source bytes before sealing. No unexplained data difference is accepted.',
            'observedForms':['10 assets: identical decoded uint glyph arrays acquire a u suffix','9 assets: UNDERLAY_ON moves to invalid keyword metadata with equal effective native shader/material state;2 assets overlap'],
            'semanticsEvidence':'font-serialization-semantics.json','semanticsEvidenceSha256':sha(REVIEW/'font-serialization-semantics.json'),
            'rawDeltaEvidence':'post-build-source-differences.json','rawDeltaEvidenceSha256':sha(REVIEW/'post-build-source-differences.json'),
            'restored':restored}
    (REVIEW/'font-source-preservation.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'status':'PASS','sourceFilesChecked':3203,'restoredFontAssets':17,'productionWrites':0}))

if __name__=='__main__':main()
