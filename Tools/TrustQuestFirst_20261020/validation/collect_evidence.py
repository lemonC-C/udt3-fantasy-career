"""Collect exact Unity evidence and verify the audited source still matches production source files."""
from pathlib import Path
import datetime, hashlib, json, re, shutil
ROOT=Path('D:/unity/project/UDT3/UDT3')
ISOLATED=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT=ROOT/'Tools/TrustQuestFirst_20261020/validation'
manifest=json.loads((OUT/'isolated_source_manifest.json').read_text(encoding='utf-8'))
changed=[name for name,digest in manifest.items() if not (ROOT/name).exists() or hashlib.sha256((ROOT/name).read_bytes()).hexdigest()!=digest]
report=json.loads((ISOLATED/'TrustQuestEvidence/trust-quest-audit.json').read_text(encoding='utf-8'))
log=(OUT/'unity-trust-quest-audit-final.log').read_text(encoding='utf-8-sig',errors='replace')
assert '[UDT3] TRUST QUEST AUDIT PASS' in log and 'Application will exit with return code 0' in log
assert len(report['cases'])==18 and not changed,(report,changed)
assert not re.search(r'error CS\d+|TRUST QUEST AUDIT FAIL|^Exception:',log,re.M)
shutil.copyfile(ISOLATED/'TrustQuestEvidence/trust-quest-audit.json',OUT/'trust-quest-audit.json')
checks={'status':'PASS','captured_utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),
    'unity_version':'6000.6.0f1','unity_exit_code':0,'cases':len(report['cases']),'assertions':report['assertions'],
    'audited_source_files':len(manifest),'source_changed_after_audit':changed,'user_save_access':False,
    'production_editor_used':False,'host_public_apis_executed':True,'ui_visual_playthrough':False,
    'fixture_boundaries':['Host elapsed64h and material pickup are injected fixtures; W1 RNG generation is exercised separately.',
        'Host handover renderer receipt is injected; visual Repaint coverage is not claimed.',
        'Legacy20 frozen lesson is an explicit historical-input fixture; natural old-trust progression is not claimed.'],
    'regressions':['HalfMonthPlanAudit.Execute','MemoryCombatRuleAudit.FormulaMatrix','MemoryCombatRuleAudit.Outcomes',
        'MemoryCombatRuleAudit.InputOrdering','MemoryCombatRuleAudit.DefensiveCopies','MemoryCombatRuleAudit.OracleBattles'],
    'source_manifest_sha256':hashlib.sha256((OUT/'isolated_source_manifest.json').read_bytes()).hexdigest(),
    'final_log_sha256':hashlib.sha256((OUT/'unity-trust-quest-audit-final.log').read_bytes()).hexdigest(),
    'save20_fixture_sha256':hashlib.sha256((OUT/'genuine-save20-fixture.json').read_bytes()).hexdigest()}
(OUT/'final_verification.json').write_text(json.dumps(checks,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(checks,ensure_ascii=False,indent=2))
