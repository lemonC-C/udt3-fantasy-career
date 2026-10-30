from pathlib import Path
import hashlib
import json

here = Path(__file__).resolve().parent
repo = here.parents[1]
audit = here / 'audit-01'
sha = lambda path: hashlib.sha256(path.read_bytes()).hexdigest()
load = lambda path: json.loads(path.read_text(encoding='utf-8-sig'))
before = load(audit / 'source-manifest-before.json')
after = load(audit / 'source-manifest-after.json')
assert before == after
allowed = {'Tools/CoreC02Phase7_20261006/independent-candidate-verification.py',
           'Tools/CoreC02Phase7_20261006/independent-candidate-verification.json',
           'Tools/CoreC02Phase7_20261006/independent-candidate-verification.md'}
changed = []
for row in after:
    path = Path(row['path'])
    if not path.is_absolute():
        path = repo / path
    assert path.is_file(), f'Protected input disappeared: {row["path"]}'
    if sha(path) != row['sha256']:
        changed.append(row['path'])
assert set(changed) == allowed, changed
manifest = load(here / 'candidate-manifest.json')
for row in manifest['sources']:
    path = Path(row['path'])
    if not path.is_absolute():
        path = repo / path
    assert path.is_file() and sha(path) == row['sha256'], row['path']
assert sha(here / 'c02-phase7-candidate.json') == manifest['candidateSha256']
# Use the same PowerShell tick/order/encoding implementation as the guarded
# execution. A second timestamp implementation is not an equivalent fingerprint.
owner_check = load(audit / 'owner-save-final-check.json')
assert owner_check['status'] == 'UNCHANGED'
assert (audit / 'owner-save-fingerprint-final.txt').read_bytes() == (audit / 'owner-save-fingerprint-before.txt').read_bytes()
receipt = load(here / 'CANDIDATE-ACCEPTANCE.json')
assert receipt['independentReportSha256'] == sha(here / 'independent-candidate-verification.json')
assert receipt['manifestSha256'] == sha(here / 'candidate-manifest.json')
assert receipt['runtimeReportSha256'] == sha(audit / 'core-c02-phase7-report.json')
result = {'status': 'PASS', 'executedAuditBeforeAfterProtectedFiles': len(after),
          'unchangedCapturedInputsNow': len(after) - len(changed), 'allowedPostAuditEvidenceUpdates': changed,
          'candidateSourcesCurrent': len(manifest['sources']), 'candidateAndManifestCurrent': True,
          'currentOwnerSaveFingerprintMatchesPreAudit': True, 'ownerSaveJsonOrBackupFileCount': owner_check['fileCount'],
          'ownerSaveVerificationMethod': owner_check['comparisonMethod'],
          'saveVersion': 14, 'productionImportAccepted': False,
          'scope': 'Root post-audit source/packet/receipt and Owner-save fingerprints; three independent evidence files were intentionally finalized after the protected Unity execution. New documentary receipts and publication caches are additional non-runtime files.'}
(here / 'FINAL-PRESERVATION.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(json.dumps(result, ensure_ascii=True, indent=2))
