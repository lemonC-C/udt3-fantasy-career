"""Read-only source audit calculations. Does not load Unity, saves, or modify game data."""
from pathlib import Path
import json
import math

OUT = Path('D:/unity/project/UDT3/Review/exploration_xp_contract_20261031')

def awarded(elapsed, total):
    return min(24, math.floor(24 * elapsed / total + 1e-9))

def scale(total):
    original = (4, 12, 8)
    values = [amount * total // 24 for amount in original]
    order = sorted(range(3), key=lambda i: (-(original[i] * total % 24), i))
    for index in order[:total-sum(values)]:
        values[index] += 1
    assert sum(values) == total
    return dict(zip(('STAT_STAMINA', 'STAT_OBSERVATION', 'STAT_INTUITION'), values))

def main():
    report = {
        'status': 'SOURCE_AUDIT_AND_ARITHMETIC_COMPLETE',
        'scope': 'Read-only production source review, deterministic arithmetic, and review of the separately executed owned in-memory API probe. This generator does not execute Unity or access Owner saves. No physical UI/natural playthrough, approval of new XP amounts, or production mutation.',
        'stat_display_names': {
            'STAT_STAMINA': '체력',
            'STAT_OBSERVATION': '관찰',
            'STAT_INTUITION': '예측'
        },
        'current_rule': {
            'activity_id': 'ACT_EXPLORE_WEST_PASTURE',
            'manual_default': True,
            'manual_schema': 4,
            'total_hours': [72, 96],
            'source_of_hours': 'Actual calendar days assigned to one activity slot: 3 or 4 days times24.',
            'xp_formula': 'min(24, floor(24*elapsedHours/totalHours+1e-9))',
            'full_slot_xp': 24,
            'legacy_and_current_full_vector': scale(24),
            'resource_settlement': {'energy_cost': 38, 'fatigue_delta': 12, 'gold_delta': 0},
            'resource_proration': False,
            'partial_vector': 'Largest-remainder allocation proportional to frozen4/12/8, with original grant order breaking ties.',
            'later_wage_projection': 'Retains original confirmed24XP projection; partial actual XP does not lower a later promised wage.'
        },
        'time_sources': [
            {'command': 'Successful cardinal move or map exit crossing', 'hours': '24/(60+0.9*(frozenExecutionMean-10))', 'margin': '-0.1', 'move_count': '+1', 'xp_effect': 'Included in elapsed-time XP, including revisits.'},
            {'command': 'Encounter draw before moving', 'hours': 0, 'margin': 0, 'move_count': 0, 'xp_effect': 'Encounter alone has no immediate XP.'},
            {'command': 'Camp with at least6h remaining', 'hours': 6, 'margin': 'Refill to maximum even if already full', 'camp_count': '+1', 'xp_effect': 'Included exactly like walking time.'},
            {'command': 'Camp with less than6h remaining', 'hours': 'All remaining hours', 'margin': 'No refill performed by this branch', 'camp_count': 0, 'xp_effect': 'Forces finished/full24XP without incrementing campCount.'},
            {'command': 'Move when less than one step remains', 'hours': 'All remaining hours', 'move_count': 0, 'xp_effect': 'Forces finished/full24XP without completing the move.'},
            {'command': 'Combat entry, including zero-rounded-composure faint', 'hours': 1, 'xp_effect': 'Included in elapsed-time XP.'},
            {'command': 'Ordinary combat turn/decision/completion', 'hours': 0, 'xp_effect': 'No turn-based or outcome XP.'},
            {'command': 'Escape attempt before or during combat', 'hours': 0.25, 'xp_effect': 'Included in elapsed-time XP; failed pre-combat escape also enters combat for1h.'},
            {'command': 'Manual return confirmation or victory/retreat/faint completion', 'hours': 0, 'xp_effect': 'No separate XP; return/faint keeps elapsed hours, while normal time exhaustion fills the total.'},
            {'command': 'Wait in place, read popup, open map/items/menu, real elapsed time', 'hours': 0, 'xp_effect': 'Manual exploration does not award XP for wall-clock idle time.'}
        ],
        'standstill_camp_cases': [
            {'total_hours': h, 'moves': 0, 'camp_count': h//6, 'elapsed_hours': h,
             'encounters': 0, 'discoveries': 0, 'xp': awarded(h,h), 'vector': scale(awarded(h,h)),
             'proof': 'Camp has no missing-margin requirement, no move/encounter draw, and count12/16 is inside the saved cap16.'}
            for h in (72,96)
        ],
        'partial_time_examples': [
            {'total_hours': h, 'elapsed_hours': t, 'xp': awarded(t,h), 'vector': scale(awarded(t,h))}
            for h in (72,96) for t in (0,1,6,12,24,36,48,60,72) if t<=h
        ],
        'speed_examples': [
            {'frozen_execution_mean': e, 'tiles_per_day': 60+0.9*(e-10),
             'hours_per_successful_move': 24/(60+0.9*(e-10)),
             'encounter_probability_per_attempt': (24/(60+0.9*(e-10)))/(18.4+24/(60+0.9*(e-10))),
             'base_discovery_probability_per_eligible_new_cell_at_insight10': (24/(60+0.9*(e-10)))/(18.4/1.5)}
            for e in (10,40,100)
        ],
        'outcomes': {
            'discoveries': 'Immediate inventory receipt, quantity1 per unique-cell discovery. No extra XP or Gold.',
            'perfect_resolve_resolve_endure': 'Continue outing with composure loss reflected in margin. No extra XP/Gold/material grant.',
            'retreat_or_escape': 'Continue outing with remaining margin. No separate XP penalty or bonus.',
            'faint': 'Finish at current elapsed time and keep acquired materials. Same partial-XP formula and full frozen energy/fatigue charge. Recovery dialogue grants innkeeper affinity1 once; no XP grant or global fatigue clearing in that recovery path.',
            'early_return': 'Only through village/its boundary in manual UI. No additional travel hour on confirmation; partial XP and acquired materials retained. Entire activity slot is settled.'
        },
        'loops_and_discoveries': {
            'revisit': 'Successful repeat moves/map crossings increase movedTiles and elapsed hours, hence XP, until the slot cap.',
            'one_time_materials': 'Only firstVisit cells draw material drops; surveyedCells persists across fields in the outing. A failed first draw is not retried on revisiting.',
            'pickup_key': 'map:<runId>:<halfMonth>:<slot>:<field:x:y>',
            'initial_spawn': 'Already surveyed, so it is not a new discovery step.',
            'new_outing': 'The map survey resets for a new slot; the occurrence key contains the new half/slot, so repeat collection in another outing is an intended new occurrence.',
            'material_probability': 'min(1, tileHours/(18.4/1.5)*clamp(1+0.04*(insight-10),1,4.6))',
            'quest_priority': 'Conditional on a discovery:60% chooses among currently missing available-quest materials, weighted by deficit; remaining selection uses the map pool.'
        },
        'persistent_evidence': {
            'available': ['elapsedHours,totalHours', 'movedTiles', 'campCount', 'encounters', 'frozen execution/insight/connection and combat bases', 'current margin and RNG state', 'current field and tile', 'unique surveyedCells', 'cell pickup receipts joined to TrustQuest inventory receipts', 'current/last combat definition, decisions, outcome and escaped flag'],
            'partially_derivable': ['Nominal walking hours=movedTiles*24/TilesPerDay under this frozen schema.', 'New-cell successful moves=surveyedCells.Count-1; revisit count=movedTiles-(surveyedCells.Count-1).'],
            'not_recoverable_exactly': ['Total rest hours including final truncated camp', 'Cumulative combat entries and combat/escape hours', 'Cumulative successful/failed escape attempts', 'Win/retreat history of overwritten earlier encounters', 'Ordered movement path or map-crossing count', 'Stable finish-reason enum'],
            'important_limit': 'elapsedHours-campCount*6 is not actual contribution time. Current map and combat counters are structurally validated, not a complete replay of every movement/RNG draw.'
        },
        'save_boundary': {
            'normal_call_path': 'FinishExplorationActivity → TryResolveExplorationSlot(nextSlot,state.AwardedXp) → ApplySlotXp → capture life → MarkSettled → recovery or results → one checkpoint.',
            'double_award_guards': 'Exact next slot and same run/half/slot; finished-not-settled; one outcome per slot with same-XP idempotence; ordered life receipts; material occurrence uniqueness; recovery affinity occurrence uniqueness.',
            'restoration_arithmetic': 'Outcome retains original confirmed24XP input and actual0..24; actual grants must equal frozen largest-remainder scaling; ordinary growth/receipt/resource arithmetic remains validated.',
            'evidence_gap': 'No restore cross-check currently ties outcome.awardedXp to ExplorationProgress.AwardedXp. The normal runtime caller supplies it, but historical outcomes do not retain an independent contribution/time proof; the next outing overwrites ExplorationProgress.',
            'claim_limit': 'Source finding plus separately executed owned in-memory API evidence. The normal production UI supplies state.AwardedXp. Synthetic quote checks only establish the need for a future policy/source cross-check; physical UI input and natural playthrough were not tested.'
        },
        'new_contract_requirements_not_approved_tuning': [
            'Choose what counts as contribution before choosing new XP amounts; unique exploration, repeat travel, combat and rest should be explicit categories.',
            'Freeze XP policy id/version/hash and maximum/promised vector at Begin, independently of later live edits.',
            'For the proposed movement-only policy, reuse movedTiles, frozen execution mean andH under a pinned manual speed rule. No new rest/combat/hour buckets are needed. Separate buckets would be needed only if a later policy explicitly rewards those categories.',
            'If battle outcomes are rewarded, retain per-encounter occurrence, replay/result evidence and paid-component receipts; encounterCount alone is insufficient.',
            'For new policy1 outcomes, persist slot-specific contribution evidence and XP breakdown, validate against the current outing before settlement, then retain it after the outing state is replaced. Existing policy0 completed outcomes keep their original ledger validation; do not invent missing historical causes.',
            'Keep previously paid outcomes unchanged and let old in-progress outings finish under their original time24 rule rather than invent missing past contribution.',
            'Keep original promised wage/resource projections frozen; early-return/faint XP and full energy/fatigue charging need a separately stated policy.',
            'Any revised total must reconcile the current three hardcoded24 checks in AwardedXp, TryResolveExplorationSlot and Outcome.Matches/Scale, plus strict old/new save envelopes.'
        ],
        'sources': [
            'State/ExplorationProgressState.cs:17-28,68-71,77-110,187-248',
            'State/ExplorationMapState.cs:24-80',
            'Runtime/ManualExplorationSession.cs:48-175',
            'Runtime/ExplorationSlotSession.cs:44-55,116-368',
            'Runtime/ExplorationMaterialDrops.cs:22,50-101',
            'Debug/HalfMonthPlanPlayTest.TrustQuests.cs:417-518',
            'Debug/HalfMonthPlanPlayTest.ManualExploration.cs:96-116',
            'Debug/HalfMonthPlanPlayTest.ExplorationHud.cs:34-53',
            'Runtime/PlanXpSettlement.cs:201-219',
            'State/ExplorationXpOutcomeState.cs:25-55',
            'Runtime/ExplorationXpOutcomeSaveEnvelope.cs:11-65',
            'Resources/Growth/ProgressionCurriculumV17.json:ACT_EXPLORE_WEST_PASTURE',
            'Data/System/LifeResources_Prototype.asset:EXPLORE'
        ]
    }
    report['unapproved_movement_candidate'] = {
        'status': 'REVIEW_CANDIDATE_ONLY_NO_PRODUCTION_APPROVAL',
        'scope': 'New manual-map outings only; automatic schema3 remains old time-based policy0.',
        'formula': 'capacity=floor(H*(510+3*S)/240); awarded=min(24,floor(24*MovedTiles/capacity)); S=integer sum of the three frozen execution stats=round(3*frozenExecutionMean).',
        'normalization': 'Counts completed successful moves against the maximum whole tiles achievable in the slot. Walking revisits/map transitions count. Camping/combat/escape/tail padding do not add moves or direct XP.',
        'integer_contract': 'For new manual policy, require frozenExecutionMean*3 to match an integerS in30..300 within explicit floating tolerance; capacity is then computed by integer arithmetic.',
        'reason_for_capacity': 'The exact-time floor variant can produce23XP for a full uninterrupted outing due solely to an unwalkable fractional last tile; capacity normalization removes that discretization penalty.',
        'boundary_example': {'H':72,'sum_execution_stats':75,'execution_mean':25,'tiles_per_day':73.5,'capacity':220,'moves':220,
            'walking_hours':220*24/73.5,'remaining_tail_hours':72-220*24/73.5,
            'rejected_exact_time_variant_xp':awarded(220*24/73.5,72),'capacity_variant_xp':24},
        'minimum_additional_state': 'Independent XP policy marker0/1, not a map schema bump; existing MovedTiles/frozen execution/H are sufficient for live calculations.',
        'minimum_outcome_evidence': 'Version/hash identifying manual movement policy, movedTiles, frozenExecutionMean,totalHours; existing slot/context, awardedXp and original confirmed input remain. A stable policy ID/version can imply the manual speed formula; no movement route, win list or new hour buckets are required.',
        'latest_source_binding': 'For new policy1 outcomes, before settlement compare outcome policy/M/E/H/Xp to this run/half/slot ExplorationProgress and validate nominal moved hours<=elapsed<=H. Retain sufficient causes so historical policy1 outcomes can be rederived after Progress is overwritten. Existing completed policy0 outcomes retain original ledger validation, without adding or inferring missing contribution causes.',
        'migration': 'Old paid outcomes stay unchanged. Old in-progress manual schema4 with policy0 finishes under time24. Only new manual outings obtain policy1; no historical contribution is inferred.',
        'unchanged': 'Max24,4/12/8 vector, largest-remainder scaling, original wage projections, loot, ordinary/mandatory combat XP0 and existing resource costs. No curriculum/profile hash change is required by the outcome-policy formula alone.'
    }
    probe_path = OUT/'actual-api-probe.json'
    if probe_path.exists():
        probe = json.loads(probe_path.read_text(encoding='utf-8-sig'))
        report['reviewed_actual_api_probe'] = {
            'source_file': str(probe_path),
            'status': probe['status'],
            'checks': probe['checks'],
            'route_count': len(probe['routes']),
            'production_changed': probe['productionChanged'],
            'owner_save_access': probe['ownerSaveAccess'],
            'physical_ui_input_executed': probe['physicalUiInputExecuted'],
            'host_combat_unlock_modeled': probe['hostCombatUnlockModeled'],
            'scope': probe['scope'],
            'host_gate_limit': probe['hostGateLimit'],
            'early_return_and_faint_routes': [
                {key: route[key] for key in (
                    'name', 'lastOutcome', 'scope', 'totalHours', 'moved', 'elapsed',
                    'currentXp', 'activeXp', 'settledXp', 'valid', 'roundTrip', 'lifeRestored')}
                for route in probe['routes']
                if route['name'].startswith(('early-return-', 'faint-wrong-axis-'))
            ],
            'settlement_crosschecks': [
                {key: case[key] for key in (
                    'stateDerivedXp', 'quotedXp', 'paidXp', 'actualApiQuoteAccepted',
                    'settled', 'serialized', 'deserialized', 'upgraded', 'lifeRestored')}
                for case in probe['settlementCrosschecks']
            ],
            'interpretation': 'Owned synthetic public-domain API fixtures accepted quotes0/12/24 while source state derived24 and retained arithmetic-valid settlement/serialize/restore. The normal production UI supplies state.AwardedXp; this is evidence only for a future minimal policy/source cross-check, not a physical UI or natural-play result.',
            'future_minimum_crosscheck': 'For new policy1, bind the latest outcome to exact run/half/slot Progress and frozen policy/M/E/H/XP before settlement and at both save boundaries; retain sufficient inputs to rederive historical policy1 outcomes. Preserve existing completed policy0 ledger rules without requiring missing contribution inputs retroactively.'
        }
    OUT.mkdir(parents=True,exist_ok=True)
    (OUT/'mechanics-audit.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'status':report['status'],'camp_full_xp_cases':len(report['standstill_camp_cases']),
        'partial_time_examples':len(report['partial_time_examples']),'production_changed':False},ensure_ascii=False))

if __name__=='__main__':
    main()
