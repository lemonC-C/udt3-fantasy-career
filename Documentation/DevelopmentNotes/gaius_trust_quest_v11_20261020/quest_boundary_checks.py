"""Pure v11 proposed-contract checks, NOT Unity/runtime validation.

No original game data, v6/v10 result, save or Notion page is written.
Run this file to print the independently checked boundary examples.
"""
from __future__ import annotations

from dataclasses import asdict, dataclass, replace
import json


@dataclass(frozen=True)
class State:
    affinity_quarters: int = 120
    stars: int = 0
    material_stock: int = 0
    issued: bool = False
    arrival_receipts: int = 0
    completed: bool = False
    in_town: bool = True
    npc_available: bool = True
    recovering_from_faint: bool = False
    presentation_safe: bool = True
    gold: int = 60
    life_energy: int = 100
    elapsed_seconds: int = 0
    awarded_xp: int = 0
    outings: int = 0
    memory_card_owned: bool = False
    memory_card_receipts: int = 0


def can_issue(s: State) -> bool:
    return s.affinity_quarters >= 120 and s.stars == 0 and not s.completed and not s.issued


def issue_at_threshold(s: State) -> State:
    """Arrival ledger is independent of location, NPC presence and consciousness."""
    return replace(s,issued=True,arrival_receipts=s.arrival_receipts+1) if can_issue(s) else s


def can_display_arrival(s: State) -> bool:
    """Presentation can wait for a safe boundary; field location is not a gate."""
    return s.issued and not s.completed and s.presentation_safe


def delivery_ready(s: State) -> bool:
    return (s.issued and s.affinity_quarters >= 120 and s.stars == 0
            and not s.completed and s.material_stock >= 3 and s.in_town
            and s.npc_available and s.presentation_safe and not s.recovering_from_faint)


def confirm_delivery(current: State, player_confirmed: bool) -> tuple[State,str]:
    """One atomic current-state transaction; caller must not use a stale UI copy."""
    if not player_confirmed:
        return current,'postponed_without_change'
    if current.completed or current.stars >= 1:
        return current,'already_completed_no_duplicate_reward'
    if not delivery_ready(current):
        return current,'requirements_recheck_failed_no_commit'
    committed=replace(current,material_stock=current.material_stock-3,stars=1,completed=True)
    return grant_affinity(committed,8),'committed'


def grant_affinity(s: State,quarters: int) -> State:
    """Shared cap/card ledger; neither star nor a normal-visit reward is implied."""
    new=min(400,s.affinity_quarters+quarters)
    award=new==400 and not s.memory_card_owned
    committed=replace(s,affinity_quarters=new,memory_card_owned=s.memory_card_owned or award,
                      memory_card_receipts=s.memory_card_receipts+int(award))
    return issue_at_threshold(committed)


def lesson_qualified(s: State) -> bool:
    return s.stars>=1


def ordinary_find(s: State) -> State:
    """Already-successful W1 find, bundle3; no roll or guaranteed drop implied."""
    return replace(s,material_stock=s.material_stock+3)


def return_after(s: State, outcome: str) -> tuple[State,dict]:
    if outcome == 'EscapeSuccess':
        return s,dict(field_continues=True,skip_remaining_half=False)
    if outcome == 'Retreat':
        return replace(s,in_town=True),dict(field_continues=False,skip_remaining_half=False)
    if outcome == 'Faint':
        return replace(s,in_town=True,recovering_from_faint=True,presentation_safe=False),dict(field_continues=False,skip_remaining_half=True)
    raise ValueError(outcome)


@dataclass(frozen=True)
class PlanSnapshot:
    stars_at_confirmation: int
    projected_gold_before_lesson: int
    energy_before_lesson: int

    def can_reserve_gaius_basic_lesson(self) -> bool:
        return self.stars_at_confirmation >= 1 and self.projected_gold_before_lesson >= 60 and self.energy_before_lesson >= 24


def snapshot(s: State) -> PlanSnapshot:
    return PlanSnapshot(s.stars,s.gold,s.life_energy)


def explicitly_edit_unstarted_plan(s: State,*,explicit_edit: bool,next_slot: int) -> PlanSnapshot|None:
    # No calendar-half cooldown. An already executing/finished plan is immutable.
    return snapshot(s) if explicit_edit and next_slot==0 and not s.recovering_from_faint else None


def run_checks() -> list[dict]:
    checks=[]
    def record(key,explanation,before,after,**extra):
        checks.append(dict(id=key,status='PASS',explanation=explanation,before=asdict(before),after=asdict(after),**extra))
    s=State(affinity_quarters=119,material_stock=9)
    t=issue_at_threshold(s);u,status=confirm_delivery(t,True)
    assert u==s and not can_issue(s)
    record('01_below30_with_stock','29.75 affinity cannot issue/complete even with9 stock.',s,u,delivery_status=status)
    s=State(material_stock=0);t=issue_at_threshold(s)
    assert t.issued and not t.completed and not delivery_ready(t)
    record('02_exact30_no_stock','Exactly30 issues quest; inventory0 does not complete it.',s,t)
    s=State(material_stock=3);t=issue_at_threshold(s);u,status=confirm_delivery(t,True)
    assert u.material_stock==0 and u.stars==1 and u.outings==0 and u.completed
    record('03_existing_stock_no_forced_expedition','Existing3 units can be delivered during the issued scene without a new expedition.',s,u,delivery_status=status)
    s=State(material_stock=2,issued=True);u,status=confirm_delivery(s,True)
    assert u==s
    record('04_stock2_no_partial_commit','Insufficient stock cannot consume partial goods or give a star.',s,u,delivery_status=status)
    s=State(affinity_quarters=128,material_stock=9,issued=True);u,status=confirm_delivery(s,True)
    assert (u.material_stock,u.stars,u.affinity_quarters)==(6,1,136)
    assert (s.gold,s.life_energy,s.elapsed_seconds,s.awarded_xp,s.outings)==(u.gold,u.life_energy,u.elapsed_seconds,u.awarded_xp,u.outings)
    record('05_v10_9_to6_atomic_delivery','9→6, star0→1, affinity32→34; delivery adds0time/0slot/0XP/0Gold.',s,u,delivery_status=status)
    s=State(material_stock=9,issued=True);u,status=confirm_delivery(s,False)
    assert u==s
    record('06_postpone_confirmation','Closing/postponing the offer preserves stock and leaves quest incomplete.',s,u,delivery_status=status)
    t,_=confirm_delivery(s,True);u,status=confirm_delivery(t,True)
    assert u==t and u.material_stock==6 and u.stars==1
    record('07_double_submit_idempotent','A second confirmation on the current completed state has no duplicate reward.',t,u,delivery_status=status)
    s=State(material_stock=9,issued=True);t=replace(s,material_stock=2);u,status=confirm_delivery(t,True)
    assert u==t
    record('08_shared_stock_changed_while_ui_open','If another use reduced stock9→2, current-state recheck rejects stale confirmation.',t,u,previously_displayed_stock=9,delivery_status=status)
    s=State(material_stock=6,issued=True,in_town=False);u=ordinary_find(s)
    assert u.material_stock==9 and u.elapsed_seconds==s.elapsed_seconds and u.awarded_xp==s.awarded_xp
    record('09_auto_find_bundle3','After a successful find, add the ordinary3-unit bundle automatically with0search time.',s,u)
    s=State(material_stock=9,issued=True,in_town=False);t,flow=return_after(s,'EscapeSuccess')
    assert t.material_stock==9 and not t.in_town and flow['field_continues']
    record('10_escape_preserves_and_continues','Successful escape preserves stock and continues the field activity.',s,t,flow=flow)
    t,flow=return_after(s,'Retreat');u,status=confirm_delivery(t,True)
    assert u.material_stock==6 and u.stars==1 and not flow['skip_remaining_half']
    record('11_retreat_preserves_delivery','Retreat preserves collected9; after town return, confirmed delivery may complete.',s,u,flow=flow,delivery_status=status)
    t,flow=return_after(s,'Faint');blocked,status=confirm_delivery(t,True)
    assert blocked==t and blocked.material_stock==9 and blocked.stars==0 and flow['skip_remaining_half']
    recovered=replace(t,recovering_from_faint=False,presentation_safe=True);u,_=confirm_delivery(recovered,True)
    assert u.material_stock==6 and u.stars==1
    record('12_faint_preserves_but_defers','Faint preserves stock, skips the remaining half, and defers confirmation until recovery.',s,u,blocked_state=asdict(blocked),flow=flow,blocked_delivery_status=status)
    s=State(material_stock=3,issued=True);frozen=snapshot(s);t,_=confirm_delivery(s,True)
    edited=explicitly_edit_unstarted_plan(t,explicit_edit=True,next_slot=0)
    assert lesson_qualified(t) and not frozen.can_reserve_gaius_basic_lesson() and edited.can_reserve_gaius_basic_lesson()
    assert explicitly_edit_unstarted_plan(t,explicit_edit=False,next_slot=0) is None
    assert explicitly_edit_unstarted_plan(t,explicit_edit=True,next_slot=1) is None
    assert explicitly_edit_unstarted_plan(t,explicit_edit=True,next_slot=4) is None
    record('13_frozen_plan_vs_explicit_editor','Star qualifies immediately. Explicitly editing an unstarted NextSlot0 draft may re-confirm in the SAME half; existing snapshot/executed slots never change.',s,t,old_snapshot=asdict(frozen),new_snapshot=asdict(edited))
    s=State(stars=1,completed=True,gold=59);assert not snapshot(s).can_reserve_gaius_basic_lesson()
    assert lesson_qualified(s)
    t=replace(s,gold=60,life_energy=23);assert not snapshot(t).can_reserve_gaius_basic_lesson()
    u=replace(t,life_energy=24);assert snapshot(u).can_reserve_gaius_basic_lesson()
    record('14_lesson60gold24energy','First trust star does not waive lesson60Gold/24energy.',s,u,intermediate=asdict(t))
    s=State(material_stock=9,issued=True);loaded=State(**json.loads(json.dumps(asdict(s))))
    assert loaded==s and not loaded.completed
    t,_=confirm_delivery(loaded,True);reloaded=State(**json.loads(json.dumps(asdict(t))));u,status=confirm_delivery(reloaded,True)
    assert u==t
    record('15_save_load_no_autocommit_or_repay','Loading a ready quest does not consume goods; loading a completed quest does not repay.',s,u,delivery_status=status)
    s=State(material_stock=9,issued=True,npc_available=False);u,status=confirm_delivery(s,True)
    assert u==s
    record('16_npc_unavailable_no_ghost_handover','If Gaius cannot participate in the handover scene, preserve stock and postpone without a ghost transaction.',s,u,delivery_status=status)
    s=State(affinity_quarters=396,material_stock=9,issued=True);u,status=confirm_delivery(s,True)
    assert u.affinity_quarters==400 and (u.affinity_quarters-s.affinity_quarters)/4==1
    assert u.memory_card_owned and u.memory_card_receipts==1
    t,status=confirm_delivery(u,True);assert t==u
    record('17_cap99_to100_actual_popup_and_single_card','Nominal delivery+2 is capped:99→100 shows actual+1; card receipt issued once, duplicate confirmation does not repeat it.',s,u,actual_affinity_delta=1,delivery_status=status)
    s=State(affinity_quarters=400,material_stock=9,issued=True,memory_card_owned=True,memory_card_receipts=1);u,status=confirm_delivery(s,True)
    assert u.affinity_quarters==400 and u.memory_card_receipts==1 and u.material_stock==6
    record('18_already100_no_gain_popup','Already100 still permits first quest delivery, actual affinity+0/no rise popup/no second memory receipt.',s,u,actual_affinity_delta=0,delivery_status=status)
    s=State(affinity_quarters=396,stars=0,issued=False);u=grant_affinity(s,16)
    assert u.memory_card_owned and u.memory_card_receipts==1 and u.stars==0
    record('19_memory100_independent_of_stars','A separate normal affinity commit can award the100-card at zero stars; it does not complete this quest.',s,u)
    s=State(affinity_quarters=116,in_town=False,npc_available=False,recovering_from_faint=True,presentation_safe=False)
    t=grant_affinity(s,4)
    assert t.issued and t.arrival_receipts==1 and not can_display_arrival(t)
    assert issue_at_threshold(t)==t
    safe_result=replace(t,presentation_safe=True)
    assert can_display_arrival(safe_result) and not delivery_ready(safe_result)
    recovered=replace(t,recovering_from_faint=False,presentation_safe=True)
    assert can_display_arrival(recovered) and not delivery_ready(recovered)
    record('20_arrival_during_field_core_or_faint','Affinity30 commits arrival once even in field/unsafe scene/faint. Presentation waits; safe field presentation needs no NPC/town gate, but delivery still does.',s,recovered,pending_state=asdict(t))
    s=State(stars=1,completed=True,issued=False);u=issue_at_threshold(s)
    assert u==s and not can_issue(s)
    record('21_completed_quest_no_new_arrival','Already-rewarded first quest never arrives again even if a stale arrival flag is absent.',s,u)
    return checks


if __name__=='__main__':
    result=run_checks()
    print(json.dumps(dict(status='PROPOSED_CONTRACT_BOUNDARIES_NOT_UNITY_PASS',passed=len(result),cases=result),ensure_ascii=False,indent=2))
