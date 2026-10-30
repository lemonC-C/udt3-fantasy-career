"""Validate planning evidence and unchanged inspected Unity source files."""
from collections import Counter
import hashlib
import json
from pathlib import Path

HERE=Path(__file__).resolve().parent
PROJECT=Path('D:/unity/project/UDT3/UDT3')
read=lambda name:json.loads((HERE/name).read_text(encoding='utf-8-sig'))
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()


def path_for(key):
    # One imported audit serialized doubled backslashes in literal path keys.
    path=Path(key.replace('\\\\','\\'))
    if path.is_absolute():
        return path
    return PROJECT/path if path.parts[0] in ['Assets','ProjectSettings','Packages','Tools'] else HERE.parent.parent/path


def main():
    source_checks=[]
    for name in ['unity_architecture_audit.json','lesson_access_audit.json','curriculum_audit.json',
                 'chronological_sensitivity.json','reallocated_chronology.json']:
        d=read(name)
        checked=0
        for key,expected in d['source_sha256'].items():
            p=path_for(key)
            assert p.is_file(),str(p)
            assert digest(p)==expected,str(p)
            checked+=1
        source_checks.append(dict(artifact=name,source_files_checked=checked,unchanged=True))
    p=read('curriculum_proposal.json')
    assert len(p['options'])==29 and len(p['cooperative_options_optional'])==4
    assert Counter(a['mode'] for a in p['options'])==dict(work=8,learn=12,train=9)
    for a in p['options']+p['cooperative_options_optional']:
        assert sum(a['xp'])==p['xp_totals'][a['mode']]
        assert len(a['xp'])==9
    runs=0
    for name in ['chronological_sensitivity.json','reallocated_chronology.json']:
        d=read(name)
        assert d['runs']==len(d['seed_results'])
        runs+=d['runs']
        for r in d['representatives']:
            assert len(r['actions'])==480
            assert all(a['gold_after']>=0 and a['energy_left']>=0 for a in r['actions'])
            assert r['final']['total_awarded_xp']==sum(r['final']['xp'])+r['final']['cap_waste_xp']
    assert runs==320
    boundaries=read('curriculum_audit.json')['replay_boundary_review']['cases']
    assert len(boundaries)==6 and all(c['passed'] for c in boundaries)
    for name in ['unity_architecture_notes.md','lesson_access_notes.md','curriculum_notes.md',
                 '기획_및_프로젝트학습_보고.md','notion_append_growth_v9.md','notion_append_rules_v9.md']:
        assert (HERE/name).is_file()
        assert '\ufffd' not in (HERE/name).read_text(encoding='utf-8')
    result=dict(status='PASS_PLANNING_ARTIFACTS_NOT_UNITY_EXECUTION',source_checks=source_checks,
                base_options=29,optional_cooperative_options=4,conditional_runs=runs,
                independent_boundary_cases_passed=6,production_source_changed=False,
                limits='Representative action invariants and all final seed records counted; no Unity/test/save execution.')
    (HERE/'artifact_checks.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(result,ensure_ascii=True))


if __name__=='__main__':main()
