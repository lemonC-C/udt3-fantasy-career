"""Validate planning artifacts, frozen sources and pure boundary examples only."""
import hashlib
import json
from pathlib import Path
import re
import runpy

HERE = Path(__file__).resolve().parent
read = lambda name: json.loads((HERE / name).read_text(encoding='utf-8-sig'))
sha = lambda path: hashlib.sha256(Path(path).read_bytes()).hexdigest()
draft = read('gaius_dialogue_draft.json')
flow = read('quest_flow_review.json')
contract = read('quest_state_contract.json')
source_refs = {}
for data in (draft, flow, contract):
    for path, expected in data['source_sha256'].items():
        assert sha(path) == expected, path
        source_refs[str(Path(path).resolve())] = expected
helper = HERE / 'quest_boundary_checks.py'
assert sha(helper) == flow['independent_boundary_checks']['helper_sha256']
cases = runpy.run_path(str(helper))['run_checks']()
assert len(cases) == 21
assert len(draft['draft_nodes']) == 9
assert len(draft['routine_revisit_drafts']) == 3
assert draft['quest_identity']['required_item']['quantity'] == 3
spec = (HERE / '가이오_첫_신뢰의뢰_제작명세.md').read_text(encoding='utf-8')
assert 'AppliedAwaitingSave' in spec and 'Pending' in spec
assert '99→100이면 실제1' in spec
assert '이미3묶음 이상 보유' in spec
assert '현재 Unity 수업은 구 Stage2+신뢰증거 조건·20XP' in spec
assert len(contract['acceptance_cases_not_executed']) == 24
for name in ('가이오_첫_신뢰의뢰_제작명세.md', 'notion_append_quest_v11.md',
             'notion_append_rules_v11.md'):
    text = (HERE / name).read_text(encoding='utf-8')
    assert '\ufffd' not in text
    assert not re.search(r'[\u3040-\u30ff]', text), name
summary = {
    'date': '2026-10-20',
    'status': 'PLANNING_ARTIFACT_CHECKS_PASS_NOT_UNITY',
    'unique_unchanged_source_files': len(source_refs),
    'source_hashes': source_refs,
    'pure_proposed_boundary_examples_pass': len(cases),
    'runtime_acceptance_cases_written_not_executed': 24,
    'quest_dialogue_nodes': 9,
    'ordinary_revisit_variants': 3,
    'unicode_and_master_contract_checks': 'PASS',
    'unity_execution_or_production_edit': False,
    'limits': ['No real disk atomicity, migration or Unity interaction tested.',
               'No new growth optimization performed.'],
    'artifact_sha256': {p.name: sha(p) for p in HERE.iterdir()
                       if p.suffix in ('.json', '.md', '.py')
                       and p.name not in ('artifact_checks.json', 'notion_record_receipt.json')}
}
(HERE / 'artifact_checks.json').write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in summary.items()
                  if k not in ('source_hashes', 'artifact_sha256')}, ensure_ascii=True))
