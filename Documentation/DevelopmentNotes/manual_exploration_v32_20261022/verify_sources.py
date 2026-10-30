from pathlib import Path
import hashlib,json

R=Path(__file__).resolve().parent
P=Path('D:/unity/project/UDT3/UDT3')
C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
existing=['State/ExplorationProgressState.cs','Runtime/ExplorationSaveEnvelope.cs','Runtime/ExplorationSlotSession.cs','Core/TrustQuestDefinition.cs','Debug/HalfMonthPlanPlayTest.TrustQuests.cs','Debug/HalfMonthPlanPlayTest.cs','ExplorationPreview/ExplorationTilemapPreview.cs','UI/SceneUiRenderer.cs']
added=['State/ExplorationMapState.cs','Runtime/ManualExplorationSession.cs','UI/ManualExplorationMapView.cs','Debug/HalfMonthPlanPlayTest.ManualExploration.cs']
changed={'Assets/_UDT3/Scripts/'+n for n in existing}
new={'Assets/_UDT3/Scripts/'+n+s for n in added for s in ('','.meta')}
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
clone_base={k.replace('\\','/'):v for k,v in json.loads((R/'baseline/clone_manifest.json').read_text(encoding='utf-8-sig')).items()}
# The reused QA clone already contained older audit-only tools. Its manifest is
# useful for the eight owned original sources, not a production-file inventory.
base={k.replace('\\','/'):v for k,v in json.loads((R/'production_manifest_at_first_compile.json').read_text(encoding='utf-8-sig')).items()}
actual_changes=[]; missing=[]
for rel,h in base.items():
 p=P/rel
 if not p.exists():missing.append(rel)
 elif sha(p)!=h:actual_changes.append(rel)
current={str(p.relative_to(P)).replace('\\','/') for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()}
actual_new=sorted(current-set(base))
unexpected=sorted(set(actual_changes)-changed-new)
sync=[]
for rel in sorted(changed|new):
 sync.append(dict(path=rel,production_sha256=sha(P/rel),clone_sha256=sha(C/rel),equal=sha(P/rel)==sha(C/rel)))
owned_changes=[]
for rel in sorted(changed):
 original=R/'baseline/old'/rel.removeprefix('Assets/_UDT3/Scripts/')
 owned_changes.append(dict(path=rel,original_baseline_matches_clone_manifest=original.exists() and sha(original)==clone_base.get(rel),changed=original.exists() and sha(original)!=sha(P/rel)))
report=dict(status='PASS' if not missing and not unexpected and not actual_new and all(x['equal'] for x in sync) and all(x['original_baseline_matches_clone_manifest'] and x['changed'] for x in owned_changes) else 'FAIL',baseline_files=len(base),baseline_timing='production snapshot after first T2 source installation, before first Unity compile; eight owned original sources separately preserved from pre-T2 clone hashes',changed_since_first_compile=sorted(actual_changes),changed_existing=owned_changes,new_files=sorted(new),unaccounted_new_files=actual_new,missing=missing,unexpected_changes=unexpected,expected_existing=sorted(changed),expected_new=sorted(new),source_sync=sync)
(R/'source_preservation.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
(R/'installed_sources.json').write_text(json.dumps(dict(existing=existing,added=added,paths=sorted(changed|new)),ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:report[k] for k in ('status','baseline_files','changed_existing','new_files','missing','unexpected_changes')},ensure_ascii=False))
