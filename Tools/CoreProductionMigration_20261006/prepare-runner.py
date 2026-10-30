from pathlib import Path
import uuid

meta = Path('Assets/_UDT3/Scripts/Editor/CoreProductionAuditEntry.cs.meta')
if not meta.exists():
    meta.write_text('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n', encoding='utf-8')
s = Path('Tools/Run-CoreC02Phase7Audit.ps1').read_text(encoding='utf-8')
s = s.replace('C02 Phase7', 'Core Production Migration')
s = s.replace('D:/CodexData/temp/UDT3-STAGE1-20261004/Project', 'D:/CodexData/temp/UDT3-W4-20261006/Project')
s = s.replace('UDT3-STAGE1-20261004 isolated project', 'UDT3-W4-20261006 isolated project')
s = s.replace('c02-phase7.log', 'core-production.log')
s = s.replace('UDT3.EditorTools.C02Phase7Audit.Execute', 'UDT3.EditorTools.CoreProductionAuditEntry.Execute')
s = s.replace("'-registryEvidence',", "'-coreMigrationEvidenceDirectory',")
s = s.replace("'-coreMigrationEvidenceDirectory',", "'-registryEvidence',('\"'+(Join-Path $evidenceRoot 'current-regression')+'\"'),'-coreMigrationEvidenceDirectory',")
s = s.replace("'-coreMigrationEvidenceDirectory',('\"'+$evidenceRoot+'\"')", "'-coreMigrationEvidenceDirectory',('\"'+(Join-Path $evidenceRoot 'migration')+'\"')")
s = s.replace("'-logFile',", "'-npcFirstVisitEvidence',('\"'+(Join-Path $evidenceRoot 'npc-first-visit')+'\"'),'-logFile',")
needle = "$inputRelativePaths += 'Tools/Run-CoreC02Phase7Audit.ps1'"
addition = r'''
$w4Files = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot 'Tools/CoreProductionMigration_20261006') -Recurse -File | Where-Object {
    $_.FullName -notmatch '[\\/]audit-[0-9]+[\\/]' -and $_.FullName -notmatch '[\\/]notion-'
} | ForEach-Object { $_.FullName.Substring($repoRoot.Length + 1).Replace('\','/') })
$inputRelativePaths += $w4Files
$inputRelativePaths += 'Tools/Run-CoreProductionMigrationAudit.ps1'
'''
assert needle in s
s = s.replace(needle, needle + addition)
s = s.replace("$markers = @('C02 PHASE7 CANDIDATE AUDIT PASS'", "$markers = @('CORE PRODUCTION MIGRATION AUDIT PASS', 'CORE PRODUCTION INTEGRATION AUDIT PASS', 'LIFE COMPLETION COMPOSITE AUDIT PASS', 'MEMORY COMBAT RULE AUDIT PASS', 'C02 PHASE7 CANDIDATE AUDIT PASS'")
s = s.replace("Join-Path $evidenceRoot 'core-c01-phase7-report.json'", "Join-Path $evidenceRoot 'current-regression/core-c01-phase7-report.json'")
s = s.replace("Join-Path $evidenceRoot 'core-c02-phase7-report.json'", "Join-Path $evidenceRoot 'current-regression/core-c02-phase7-report.json'")
s = s.replace('liveImportAccepted=$false;', 'liveImportAccepted=$false; isolatedPromotionAccepted=$true;')
s = s.replace('This audit does not promote Catalog or migrate Save.', 'This audit promotes only the isolated Catalog and verifies synthetic Save15 migrations. Owner production promotion follows separately.')
s = s.replace('Live Catalog remains unchanged. Evidence:', 'Production Catalog remains unchanged; isolated promotion was tested. Evidence:')
Path('Tools/Run-CoreProductionMigrationAudit.ps1').write_text(s, encoding='utf-8')
print('Guarded W4 runner prepared; no Unity process launched.')
