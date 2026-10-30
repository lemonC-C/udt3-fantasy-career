"""Verify frozen evidence and the planning/report/browser cross references."""
from collections import Counter
import hashlib
import json
from pathlib import Path

HERE=Path(__file__).resolve().parent
read=lambda name:json.loads((HERE/name).read_text(encoding='utf-8-sig'))
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()

def main():
    data=read('year_plan_results.json')
    review=read('year_plan_independent_review.json')
    ui=read('ui_qa/ui_check_result.json')
    source_hash=digest(HERE/'year_plan_results.json')
    assert source_hash=='318b23948001137aaa26d4dd11b87c0fde5776fc9723323ad70e2797912e601e'
    assert review['result_sha256']==ui['source_sha256']==source_hash
    assert review['status']=='PASS_CONDITIONAL_LEDGER_AND_STATIC_REVIEW'
    assert not review['errors'] and not review['recorded_source_manifest_mismatches']
    assert all(c['passed'] for c in ui['checks']) and not ui['errors']
    sources={}
    sources.update(read('onboarding_quest_guide_audit.json')['source_sha256'])
    sources.update(data['source_sha256'])
    sources.update(review['current_source_sha256'])
    for record in read('event_schedule_audit.json')['scope']['source_hashes'].values():
        sources[record['path']]=record['sha256']
    planned_document_updates=[]
    for key,expected in sources.items():
        p=Path(key.replace('\\\\','\\'))
        assert p.is_file(),str(p)
        if p.resolve()==(HERE.parent.parent/'PROJECT_CONTEXT.md').resolve():
            planned_document_updates.append(dict(path=str(p),read_snapshot_sha256=expected,
                current_sha256=digest(p),reason='Root appended the sourced v10 project-learning section after the read-only audit.'))
            continue
        assert digest(p)==expected,str(p)
    f=data['first_year']
    assert len(f['actions'])==96 and len(f['half_plans'])==24
    assert sum(a['days'] for a in f['actions'])==365
    assert Counter(a['mode'] for a in f['actions'])==dict(visit=10,train=19,work=25,learn=3,home=16,friend=8,explore=15)
    assert all(a['preconfirm_repair'] is None for a in f['actions'])
    assert all(a['gold_after']>=0 and a['energy_left']>=0 for a in f['actions'])
    assert f['final']['gold']==289+36-180-40-50==55
    assert f['final']['total_awarded_xp']==304+350+120+64+352+180==1370
    assert next(g['sequence'] for g in f['quest_gates'] if g['key']=='가이오_1')==21
    assert next(g['sequence'] for g in f['handins'] if g['key']=='가이오_1')==28
    assert f['first_lessons'][0]['sequence']==37
    assert sum(s['runs'] for s in data['summaries'])==64
    assert not data['planner_failures']
    for s in data['summaries']:
        assert s['stat_success']==s['runs']==32
        assert s['relation_success']==(32 if s['id']=='synthetic_scene_affinity' else 0)
    stories=read('event_story_briefs_v10.json')
    cards=stories['selected_seasonal_briefs']
    assert len(cards)==4 and len({c['source_candidate_id'] for c in cards})==4
    assert all(sum(c['fixed_xp_proposal'].values())==12 for c in cards)
    assert stories['birthday_brief']['xp']==0
    assert all(c['affinity_delta'] is None and c['trust_star_award']==0 for c in cards)
    for name in ['first_year_review.html','첫해_생활표_이벤트_연결_보고.md','notion_append_growth_v10.md',
                 'notion_append_rules_v10.md','event_schedule_notes.md','onboarding_quest_guide_notes.md']:
        assert '\ufffd' not in (HERE/name).read_text(encoding='utf-8-sig')
    result=dict(status='PASS_FROZEN_PLANNING_ARTIFACTS_NOT_UNITY_EXECUTION',
                result_sha256=source_hash,source_files_verified=len(sources)-len(planned_document_updates),
                planned_document_updates=planned_document_updates,
                conditional_campaigns=64,independent_ledger_checks=review['check_count'],
                browser_checks=len(ui['checks']),first_year_actions=96,half_plans=24,
                authored_seasonal_briefs=4,production_files_changed=False,user_save_accessed=False,
                limits='Conditional redesign model and proposed story briefs. No Unity execution, authored event-cast guarantee, five-cap or festival championship proof.')
    (HERE/'artifact_checks.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(result,ensure_ascii=True))

if __name__=='__main__':main()
