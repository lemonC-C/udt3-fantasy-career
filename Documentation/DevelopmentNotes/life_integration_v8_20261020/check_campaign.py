"""Meaningful boundary checks for the new v8 campaign adapter."""
from collections import Counter
import json
from pathlib import Path
import campaign_model as m

def main():
    checks=[]
    assert len(m.CALENDAR)==480 and sum(r['days'] for r in m.CALENDAR)==1825
    assert Counter(r['days'] for r in m.CALENDAR)=={4:385,3:95}
    checks.append('calendar480slots/1825days/385four-day+95three-day')
    assert sum(sum(e['xp']) for e in m.EVENTS)==930
    assert Counter(e['kind'] for e in m.EVENTS)=={'core':18,'closing_core_unassigned_cast':2,'season':20,'festival':5,'birthday':5,'return':6}
    checks.append('common930and20cores/noXPdoublepayment')
    cost=0
    for stat in range(10,101):
        assert m.xp_to_stat(cost)==stat
        if stat>10:assert m.xp_to_stat(cost-1)==stat-1
        if stat<100:cost+=6+(stat-10)//5
    assert cost==1305
    checks.append('all91growthinverseboundaries')
    c=m.Campaign(7,combat_enabled=False)
    r=m.CALENDAR[0]
    c.affinity['이드로']=396
    c.gain_affinity('이드로',4,r,'test')
    c.gain_affinity('이드로',16,r,'test_duplicate')
    assert len(c.card_awards)==1 and c.card_awards[0]['stars_at_award']==0
    assert c.affinity['이드로']==400
    checks.append('affinity100cardwithoutstars/onceonly/cap400quarters')
    c=m.Campaign(8,combat_enabled=False)
    c.affinity['이드로']=360
    c.unlock_quests(r)
    assert [q['stage'] for q in c.active_quests() if q['npc']=='이드로']==[1]
    q1,q2,q3=m.Q_BY_NPC['이드로']
    for q in [q1,q2,q3]:c.inventory[q['resource_id']]+=q['quantity']
    c.handin(r)
    assert c.stars['이드로']==3
    assert [h['stage'] for h in c.handoffs]==[1,2,3]
    assert [g['previous_stars'] for g in c.gates if g['key'].startswith('이드로_')]==[0,1,2]
    assert all(h['resource_before']-h['consumed']==h['resource_after'] for h in c.handoffs)
    checks.append('30/60/90sequentialgates/autorecheck/actualinventoryconsumption')
    c=m.Campaign(9,combat_enabled=False)
    a={'name':'집휴식_XP없음','mode':'home','owner':None,'xp':[0]*9}
    out=c.replay({'id':'boundary_home','targets':[],'relation_targets':[],'actions':[a.copy() for _ in range(480)]})
    assert out['events_awarded']==56 and out['final']['total_awarded_xp']==930
    assert out['final']['gold']==0 and out['final']['cap_waste_xp']==0
    assert len(out['actions'])==480 and len(out['year_ends'])==5 and len(out['festivals'])==5
    assert sum(out['counts'].get('completed_'+mode,0) for mode in m.ENERGY)==480
    checks.append('480reservedslots/commonevents-once/5yearends+5pre-festivalcheckpoints')
    # A named job before a real previous-half visit is replaced by a visit;
    # no wage or 14XP can be claimed from the locked job.
    c=m.Campaign(10,combat_enabled=False)
    job={'name':'후람_일하기','mode':'work','owner':'후람','xp':[4,0,10,0,0,0,0,0,0]}
    plan=[job]+[a.copy() for _ in range(479)]
    out=c.replay({'id':'boundary_job','targets':[],'relation_targets':[],'actions':plan})
    assert out['actions'][0]['mode']=='visit' and out['actions'][0]['xp_awarded']==0
    assert out['actions'][0]['gold_after']==0
    checks.append('firstvisitjobgate/no-unearnedwage-orXP')
    # Early exploration must retain exact field-speed fractions; no forced
    # rounding of daily tiles for a mean such as 10+1/3.
    for raw in ([10]*9,[20]*9,[30]*9,[11,10,10,10,10,10,10,10,10]):
        c=m.Campaign(12,combat_enabled=False)
        costs=[]
        for stat in raw:
            costs.append(sum(6+(s-10)//5 for s in range(10,stat)))
        c.xp=costs;c.allocated=costs.copy()
        c.target=lambda row:('E3',[])
        c.exploration(m.CALENDAR[0])
        speed=(170+sum(raw[:3]))/2
        maximum=sum(raw)//9
        hours=96
        feasible=max(min(int((hours-6*k)*speed/24+1e-9),10*maximum*(k+1)) for k in range(17) if hours>=6*k)
        assert c.outings[-1]['moved_tiles']==feasible
        assert not c.parcels # no active quest, even at parcel nodes
        assert 0<=c.outings[-1]['field_margin']<=maximum
    checks.append('fourdayoutingvsindependentdistanceboundincludingfractionalspeed/noinactiveparcels')
    output={'status':'PASS','checks':checks,'count':len(checks)}
    Path(__file__).with_name('campaign_checks.json').write_text(json.dumps(output,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(output,ensure_ascii=True))

if __name__=='__main__':main()
