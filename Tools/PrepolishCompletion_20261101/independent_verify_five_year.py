"""Independent integer ledger verification of PrepolishFiveYearAudit output.
Reads emitted actual API receipts/snapshots. It does not execute Unity, rewrite source,
open Owner saves, or count a deterministic route model as player/UI coverage.
"""
from pathlib import Path
import argparse,json

def need(ok, message):
    if not ok: raise AssertionError(message)

def grow(value,xp,award,base,step):
    need(10<=value<=100 and xp>=0 and award>=0,'XP input range')
    if value<100: need(xp<base+(value-10)//step,'XP remainder range')
    remaining=xp+award
    while value<100:
        cost=base+(value-10)//step
        if remaining<cost: break
        remaining-=cost;value+=1
    return value,0 if value==100 else remaining,remaining if value==100 else 0

def stats(s): return {x['statId']:(x['value'],x['xp']) for x in s['stats']}
def budget(fatigue): return 100 if fatigue<30 else 80 if fatigue<60 else 50 if fatigue<80 else 20

def verify(path):
    d=json.loads(path.read_text(encoding='utf-8-sig'));need(d['status']=='PASS','Unity domain audit did not PASS')
    acts={x['id']:x for x in d['activities']};base=d['baseCost'];step=d['stepSize'];n=0;totals=[]
    need(len(d['scenarios']) in (8,9),'Expected original4 strategies x2 seeds, optionally plus final-birthday route')
    expected_ids={f'seed{seed}-strategy{strategy}' for seed in (17,271828) for strategy in range(4)}
    need(expected_ids.issubset({x['id'] for x in d['scenarios']}),'Original eight scenarios must be retained')
    if len(d['scenarios'])==9: need(sum(x['id']=='FINAL_BIRTHDAY' for x in d['scenarios'])==1,'Exactly one final-birthday route')
    for s in d['scenarios']:
        label=s['id'];previous=s['initial'];activity_rows={};core_xp=life_xp=gold_in=gold_out=discarded=0
        need(s['modeledSlots']==480 and s['coreCompletedCount']==18 and s['birthdayCount']==5,label+' counts')
        need(previous['gold']==0 and all(v==(10,0) for v in stats(previous).values()),label+' must be fresh10/gold0')
        for i,row in enumerate(s['rows']):
            tag=f'{label} row{i} {row["kind"]} half{row["half"]} slot{row["slot"]}'
            b=row['before'];a=row['after'];kind=row['kind'];n+=1
            # budget metadata may change only when starting a plan.
            need(b==previous,tag+' discontinuous numerical ledger')
            expected=stats(b);awards={g['statId']:g['xp'] for g in row['grants']}
            for key in expected:
                v,x,extra=grow(*expected[key],awards.get(key,0),base,step);expected[key]=(v,x);discarded+=extra
            need(expected==stats(a),tag+' independent XP growth mismatch')
            before=(b['gold'],b['energy'],b['fatigue']);after=(a['gold'],a['energy'],a['fatigue'])
            if kind=='activity':
                r=row['resource'];delta=r['goldDeltaBase']
                if r['isWage']:
                    tier=sum(row['wageProjectionValue']>=x for x in d['efficiencyThresholds'])
                    delta=(delta*d['wageYearPercents'][row['year']-1]*(100+tier*d['efficiencyBonusPerTierPercent'])+5000)//10000
                    delta+=delta*r['wageBonusPercent']//100
                want=(b['gold']+delta,b['energy']-r['energyCost'],min(100,max(0,b['fatigue']+r['fatigueDelta'])))
                need(after==want,tag+' wage/energy/fatigue mismatch')
                if row['explorationHours']:
                    h=row['explorationHours'];moves=row['explorationMoves'];es=round(3*row['explorationExecution']);capacity=h*(510+3*es)//240
                    xp=min(24,24*moves//capacity)
                    need(capacity==row['explorationCapacity'] and xp==row['explorationXp'] and xp==sum(awards.values()),tag+' A1 movement XP')
                    need(h in (72,96) and 0<=moves<=capacity,tag+' A1 capacity/time')
                activity_rows[row['half'],row['slot']]=row;life_xp+=sum(awards.values())
                gold_in+=max(0,delta);gold_out+=max(0,-delta)
            elif kind=='purchase':
                need(after==(b['gold']-row['amount'],b['energy'],b['fatigue']),tag+' purchase charge');gold_out+=row['amount']
            elif kind=='birthday': need(after==(b['gold'],b['energy'],0),tag+' birthday recovery')
            elif kind=='plan_start': need(after==(b['gold'],budget(b['fatigue']),b['fatigue']) and a['energyBudget']==budget(b['fatigue']),tag+' new budget')
            else: need(after==before,tag+' unexpected resource change')
            if kind=='core': core_xp+=sum(awards.values())
            need(a['gold']>=0 and 0<=a['energy']<=a['energyBudget'] and 0<=a['fatigue']<=100,tag+' bounds')
            previous=a
        month=s.get('birthdayMonth',5);day=s.get('birthdayDay',31)
        birthday_halves=[r['half'] for r in s['rows'] if r['kind']=='birthday']
        expected_birthdays=[((month-3)%12)*2+(0 if day<=15 else 1)+24*y for y in range(5)]
        need(birthday_halves==expected_birthdays,label+' recurring birthday half-month order')
        if 'birthdayHalves' in s:
            need(s['birthdayHalves']==birthday_halves and s['lastBirthdayHalf']==birthday_halves[-1],label+' birthday occurrence ledger')
        if 'beforeC19NoPendingVested' in s:
            fences=[(i,r) for i,r in enumerate(s['rows']) if r['kind']=='before_c19']
            need(len(fences)==1 and fences[0][1]['half']==119 and fences[0][1]['amount']==0 and s['beforeC19NoPendingVested'],label+' C19 vested-memory fence')
            need(s['finalVestedClaimsAfter']==0 and s['finalVestedClaimsBefore']==s['finalVestedCaptured'],label+' final actual entitlement accounting')
            need(s['finalVestedCaptured']==sum(r['amount'] for r in s['rows'] if r['kind']=='final_vested_memory'),label+' final memory receipt rows')
        if label=='FINAL_BIRTHDAY':
            need(month==2 and day==28 and birthday_halves[-1]==119 and s['finalBirthdayScenario'] and s['finalBirthdayBeforeEnding'],label+' final birthday premise')
            activity_index=max(i for i,r in enumerate(s['rows']) if r['kind']=='activity' and r['half']==119 and r['slot']==3)
            birthday_index=max(i for i,r in enumerate(s['rows']) if r['kind']=='birthday' and r['half']==119)
            need(activity_index<birthday_index<fences[0][0],label+' paid slot480 -> birthday5 -> vested-drain -> C19 order')
            verify_final_birthday_checkpoint(path.parent/'ui-fixtures/final-birthday-before-c19.json')
        need(previous==s['final'],label+' final snapshot differs from ledger')
        need(len(activity_rows)==480 and set(activity_rows)=={(h,k) for h in range(120) for k in range(4)},label+' one receipt each slot')
        need(life_xp==s['awardedXp'] and core_xp==s['coreAwardedXp'],label+' award totals')
        need(s['final']['gold']==gold_in-gold_out,label+' gold accounting')
        for p in s['plans']:
            h=p['half'];st=stats(activity_rows[h,0]['before']);used=reserved=0
            for slot,id in enumerate(p['activities']):
                card=acts[id];r=card['resource'];used+=r['energyCost'];reserved+=max(0,-r['goldDeltaBase'])
                need(p['projectedWageStats'][slot]==(st[r['efficiencyStatId']][0] if r['isWage'] else 0),label+f' h{h} promised wage stats')
                # Confirmed full exploration grants are frozen for wage projection. Its actual walking XP is a later source.
                grants=card['grants']
                for g in grants:
                    award=g['xp']
                    if activity_rows[h,slot]['birthdayXpBonus']: award+=award//4
                    v,x,_=grow(*st[g['statId']],award,base,step);st[g['statId']]=(v,x)
            need(used==p['energy']<=p['budget'] and reserved==p['reservedGold']<=p['startGold'],label+f' h{h} current budget/tuition reserve')
            need(p['unusedEnergy']==activity_rows[h,3]['after']['energy'],label+f' h{h} unused energy')
        totals.append({'id':label,'activities':480,'lifeXp':life_xp,'coreXp':core_xp,'discardedXp':discarded,'income':gold_in,'spending':gold_out,'finalGold':s['final']['gold'],'finalFatigue':s['final']['fatigue'],'world':s['worldCount'],'cards':s['memoryCount']})
    return {'status':'PASS','source':str(path),'independentNumericalRows':n,'activities':480*len(totals),'finalBirthdayScenarioVerified':any(x['id']=='FINAL_BIRTHDAY' for x in totals),'scenarios':totals,'scope':'Independent integer XP/cap, promised-wage projection, gold ledger, tuition reservation, fatigue clamps, budget tiers and A1 movement XP. Domain script supplies actual sources; native UI and player probabilities remain outside this proof.'}

def verify_final_birthday_checkpoint(path):
    need(path.exists(),'Actual final-birthday before-C19 checkpoint missing')
    d=json.loads(path.read_text(encoding='utf-8-sig'))
    need(d['halfMonthIndex']==119 and d['playerState']['birthday']=='02-28','Final-birthday checkpoint date')
    occurrences=d['birthdayProgress']['occurrences']
    need(len(occurrences)==5 and [o['halfMonthOffset'] for o in occurrences]==[23,47,71,95,119],'Actual five birthday occurrences')
    fifth=occurrences[-1]
    need(fifth['rewardsCommitted'] and fifth['celebrationNumber']==5 and d['playerState']['fatigue']==0,'Final birthday actual recovery commit')
    need(not any(t['occurrenceId']==fifth['occurrenceId'] for t in d['birthdayProgress']['bonusTokens']),'No unusable half120 final-birthday bonus')
    life=d['lifeProgress'];settlement=life['settlement'];history=life['activityHistory']
    need(life['halfMonthOffset']==119 and settlement['nextSlotIndex']==4 and len(settlement['receipts'])==4,'Actual last four paid slots')
    need(history['historyKnownFromOffset']==0 and history['skippedSlots']==0 and sum(c['count'] for c in history['counts'])+4==480,'Actual480 activity history')
    owned=d['memoryCards']['entries'];scenes={m['sceneOccurrenceId'] for m in owned}
    claims=d['trustQuests']['pendingMemoryCardClaims']
    need(all('NPC_MEMORY_BEAT:'+c['claimId'] in scenes for c in claims),'Every actual vested NPC claim received before C19')
    ending=d['endingProgress']
    need(ending['phase']==0 and not ending['endingSnapshots'] and ending['c19Half']==-1,'C19/C20 genuinely unstarted at exported checkpoint')
    completed={e['value'] for e in d['eventStates']['completedEventIds']}
    need('EV_CORE_C18' in completed and 'EV_CORE_C19' not in completed and 'EV_CORE_C20' not in completed,'Story order before C19')

if __name__=='__main__':
    parser=argparse.ArgumentParser();parser.add_argument('report',nargs='?',default='D:/unity/project/UDT3/Review/prepolish_completion_20261101/five-year-models.json');parser.add_argument('--out',default='D:/unity/project/UDT3/Review/prepolish_completion_20261101/five-year-independent-verification.json');a=parser.parse_args()
    try: result=verify(Path(a.report))
    except Exception as e: result={'status':'FAIL','source':a.report,'reason':str(e)}
    Path(a.out).write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(result,ensure_ascii=False));raise SystemExit(0 if result['status']=='PASS' else 1)
