"""Reproduce a small, read-only comparison of two public-information card policies.

Only card_policy_sensitivity.json is written. The existing kernel, proposal and
published result files are imported/read without modification. Run with Python 3.10+.
"""
from __future__ import annotations

from dataclasses import asdict, dataclass
import hashlib
import importlib.util
import itertools
import json
import math
from pathlib import Path
import sys

sys.dont_write_bytecode = True
HERE = Path(__file__).resolve().parent
OUTPUT = HERE / "card_policy_sensitivity.json"
SOURCE_NAMES = (
    "combat_balance_calculate.py", "balance_proposal.json",
    "combat_balance_results.json", "engine_contract.json",
)


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


@dataclass(frozen=True)
class PublicCardInputs:
    selected_axis: int
    own_base: int
    estimated_enemy_axis: int
    available_card_values: tuple[tuple[int, int, int], ...]
    used_mask: int
    rescue_required_boost: int


def highest_if_needed(info: PublicCardInputs) -> int:
    """Pure chooser: no enemy vector, action sequence, error flag or turn index."""
    need = max(info.estimated_enemy_axis - info.own_base,
               info.rescue_required_boost)
    if need <= 0:
        return -1
    available = [(i, card[info.selected_axis])
                 for i, card in enumerate(info.available_card_values)
                 if not (info.used_mask & (1 << i)) and card[info.selected_axis] > 0]
    return min(available, key=lambda item: (-item[1], item[0]))[0] if available else -1


def public_replay(kernel, encounter, public_threat: int, error_turn=None, wrong=1,
                  include_trace=False):
    """Keep the baseline's cue/bar learning and rescue rule; replace its chooser.

    The harness supplies only the CURRENT cue, assumed correctly interpreted
    except at the deliberately forced stress position. Neither the future order
    nor actual hidden numeric axes enter highest_if_needed().
    """
    assert public_threat == sum(encounter.enemy)
    state = kernel.BattleState(0, encounter.initial_composure, encounter.initial_vigor)
    estimates = [math.ceil(public_threat / 3)] * 3
    trace, injected = [], False
    while kernel.outcome(state) == "Pending":
        cue = encounter.actions[state.turn]  # only this turn's authored cue
        selected = cue
        if state.turn == error_turn:
            selected = (cue + wrong) % 3
            injected = True
        rescue = 0
        if state.has_lost_composure and state.composure <= state.enemy_vigor:
            rescue = max(0, state.enemy_vigor - state.composure + 1
                         - (encounter.base[selected] - estimates[selected]))
        info = PublicCardInputs(
            selected, encounter.base[selected], estimates[selected],
            tuple(card.values for card in encounter.cards), state.used_mask, rescue)
        card_index = highest_if_needed(info)
        child, receipt = kernel.step(encounter, state, kernel.Decision(selected, card_index))
        own_loss = state.composure - child.composure
        enemy_loss = state.enemy_vigor - child.enemy_vigor
        if kernel.outcome(child) == "Pending":
            if selected != cue:
                estimates[cue] = own_loss
            elif own_loss:
                estimates[cue] = receipt["response"] + own_loss
            elif enemy_loss:
                estimates[cue] = receipt["response"] - enemy_loss
            else:
                estimates[cue] = receipt["response"]
        if include_trace:
            trace.append({
                "turn_index": state.turn,
                "current_cue_axis": cue,
                "chooser_inputs": asdict(info),
                "chosen_card_index": card_index,
                "visible_bars_before": [state.composure, state.enemy_vigor],
                "visible_bars_after": [child.composure, child.enemy_vigor],
            })
        state = child
    return {
        "outcome": kernel.outcome(state), "ending_composure": state.composure,
        "ending_enemy_vigor": state.enemy_vigor,
        "composure_lost": encounter.initial_composure - state.composure,
        "completed_turns": state.turn, "cards_used": state.used_mask.bit_count(),
        "stress_error_actually_injected": injected, "trace": trace,
    }


def compact(aggregate):
    result = aggregate.final()
    return {key: result[key] for key in (
        "outcome_probabilities", "continue_probability", "resolve_probability",
        "expected", "evaluated_scripted_battles")}


def compare_condition(kernel, profile, region, deck, expanded=False):
    maximum = profile["M"]
    margin_tenths = maximum * 10  # all ten declared conditions use full margin
    cards = kernel.proposed_cards(deck)
    aggregates = {
        policy: {metric: kernel.WeightedResults(margin_tenths, maximum)
                 for metric in (["no_error"] if expanded else ["no_error", "one_error_stress"])}
        for policy in ("least_adequate", "highest_if_needed")
    }
    for actions, action_weight in kernel.weighted_action_orders(region, expanded):
        for hidden in region["hidden_pool"]:
            for bonus, bonus_weight in zip(region["vigor_bonus_values"], region["vigor_bonus_weights"]):
                weight = action_weight * hidden["weight"] * bonus_weight
                encounter = kernel.Encounter(
                    tuple(profile["combat_axes"]), tuple(hidden["axes"]), actions,
                    maximum, maximum + bonus, cards)
                encounter.validate()
                cases = [("no_error", None, 1, weight)]
                if not expanded:
                    cases += [("one_error_stress", turn, wrong, weight / 14)
                              for turn, wrong in itertools.product(range(7), (1, 2))]
                for metric, error_turn, wrong, case_weight in cases:
                    baseline = kernel.visible_policy_replay(
                        encounter, "visible_estimate", error_turn, wrong,
                        include_receipts=False, validate_encounter=False)
                    alternative = public_replay(
                        kernel, encounter, region["public_threat"], error_turn, wrong)
                    aggregates["least_adequate"][metric].add(baseline, case_weight)
                    aggregates["highest_if_needed"][metric].add(alternative, case_weight)
    policies = {policy: {metric: compact(aggregate)
                         for metric, aggregate in metrics.items()}
                for policy, metrics in aggregates.items()}
    deltas = {}
    for metric in policies["least_adequate"]:
        baseline = policies["least_adequate"][metric]
        alternative = policies["highest_if_needed"][metric]
        deltas[metric] = {
            "continue_percentage_points": 100 * (alternative["continue_probability"]
                                                   - baseline["continue_probability"]),
            "resolve_percentage_points": 100 * (alternative["resolve_probability"]
                                                  - baseline["resolve_probability"]),
            "expected_composure_lost": alternative["expected"]["composure_lost"]
                                        - baseline["expected"]["composure_lost"],
        }
    return {
        "profile_id": profile["id"], "combat_axes": profile["combat_axes"],
        "M": maximum, "region_id": region["region_id"], "actor": region["actor"],
        "deck_id": deck["id"], "deck_status": deck["availability_status"],
        "margin_id": "full", "entry_composure": maximum,
        "sequence_model": "1218_legal_orders_conditional_product_weight" if expanded
                          else "3_cyclic_orders_equal_weight",
        "stress_assessed": not expanded, "policies": policies,
        "highest_minus_least": deltas,
    }


def main():
    source_hashes = {name: sha256(HERE / name) for name in SOURCE_NAMES}
    spec = importlib.util.spec_from_file_location(
        "card_sensitivity_readonly_kernel", HERE / "combat_balance_calculate.py")
    kernel = importlib.util.module_from_spec(spec)
    sys.modules[spec.name] = kernel
    spec.loader.exec_module(kernel)  # __main__ is not run; bytecode writes are disabled
    proposal = json.loads((HERE / "balance_proposal.json").read_text(encoding="utf-8-sig"))
    published = json.loads((HERE / "combat_balance_results.json").read_text(encoding="utf-8-sig"))
    profiles = {item["id"]: item for item in proposal["profiles"]}
    regions = {item["region_id"]: item for item in proposal["regions"]}
    decks = {item["id"]: item for item in proposal["decks"]}
    index = {(row["profile_id"], row["region_id"], row["deck_id"], row["margin_id"]): row
             for row in published["cyclic_reference"]}
    conditions = [(pid, rid, did, False)
                  for pid, rid in [("balanced20", "S3"), ("balanced30", "N1"),
                                   ("balanced30", "W3"), ("balanced30", "S3")]
                  for did in ("standard3_benchmark", "fixture8_benchmark")]
    conditions += [("balanced20", "S3", "standard3_benchmark", True),
                   ("balanced30", "N1", "standard3_benchmark", True)]
    rows, checked_metrics = [], 0
    for pid, rid, did, expanded in conditions:
        row = compare_condition(kernel, profiles[pid], regions[rid], decks[did], expanded)
        if not expanded:
            reference = index[pid, rid, did, "full"]
            for metric, actual in row["policies"]["least_adequate"].items():
                expected = reference[metric]
                for key in ("continue_probability", "resolve_probability"):
                    assert abs(actual[key] - expected[key]) < 1e-9
                for key in actual["outcome_probabilities"]:
                    assert abs(actual["outcome_probabilities"][key]
                               - expected["outcome_probabilities"][key]) < 1e-9
                for key in actual["expected"]:
                    assert abs(actual["expected"][key] - expected["expected"][key]) < 1e-9
                checked_metrics += 1
        rows.append(row)

    # Independent first-choice check: hidden values and future order differ while
    # all currently exposed information (including the current cue) stays equal.
    cards = kernel.proposed_cards(decks["standard3_benchmark"])
    witnesses = [kernel.Encounter((2, 2, 2), enemy, actions, 20, 21, cards)
                 for enemy, actions in [((4, 3, 2), (1, 0, 2, 0, 1, 2, 0)),
                                        ((2, 4, 3), (1, 2, 0, 2, 1, 0, 1))]]
    first_traces = [public_replay(kernel, encounter, 9, include_trace=True)["trace"][0]
                    for encounter in witnesses]
    assert first_traces[0]["chooser_inputs"] == first_traces[1]["chooser_inputs"]
    assert first_traces[0]["chosen_card_index"] == first_traces[1]["chosen_card_index"]
    # After the execution-oriented first card has already been spent, the +1
    # insight correction on 014 competes with the +4 insight correction on 041.
    public_input = PublicCardInputs(1, 2, 3, tuple(card.values for card in cards), 1, 0)
    least_choice = kernel.visible_card_choice(1, 2, 3, cards, 1, 0)
    highest_choice = highest_if_needed(public_input)
    assert least_choice == 2 and highest_choice == 1

    after_hashes = {name: sha256(HERE / name) for name in SOURCE_NAMES}
    assert source_hashes == after_hashes, "A read-only input changed during evaluation"
    count = sum(metric["evaluated_scripted_battles"]
                for row in rows for policy in row["policies"].values()
                for metric in policy.values())
    result = {
        "date": proposal["date"],
        "status": "CONDITIONAL_POLICY_SENSITIVITY_NOT_OPTIMAL_PLAY_NOT_MEASURED_PLAYER_WIN_RATES",
        "reproduce": "python output/combat_exploration_v7_20261020/card_policy_sensitivity.py",
        "script_sha256": sha256(Path(__file__)),
        "source_sha256_before": source_hashes, "source_sha256_after": after_hashes,
        "source_files_unchanged": True,
        "policy_definitions": {
            "least_adequate": published["policy_definitions"]["visible_estimate"],
            "highest_if_needed": "Keep the same estimated deficit/rescue trigger, current-cue assumption, visible-bar learning and fixed deck-order tie break; when the trigger is positive, select the unused card with the largest positive correction on the CURRENT selected axis. This is a comparison policy, not an optimality claim.",
            "continue": "PerfectResolve + Resolve + Endure; not synonymous with defeating the enemy.",
            "resolve": "PerfectResolve + Resolve; excludes Endure.",
            "stress": "Fourteen equally weighted attempted single wrong-axis responses per scripted battle (7 positions x 2 wrong axes). An early-ended fight may never reach its requested error. This is not measured player error frequency.",
        },
        "checks": {
            "condition_count": len(rows), "cyclic_conditions": 8, "expanded_conditions": 2,
            "published_cyclic_baseline_metric_sets_matched": checked_metrics,
            "baseline_match_tolerance": 1e-9,
            "evaluated_scripted_battles_both_policies_total": count,
            "chooser_input_fields": list(PublicCardInputs.__dataclass_fields__),
            "hidden_values_and_future_order_noninterference_first_choice": "PASS for two encounters with identical current public inputs and different hidden vectors/future orders; this is a limited witness, not a formal proof.",
            "first_choice_witnesses": first_traces,
            "fixture_order_and_cross_axis_spend_example": {
                "context": "The first (410) card is already used; a remaining insight deficit of one can consume the connection-oriented 014 card.",
                "public_inputs": asdict(public_input),
                "least_adequate_index": least_choice,
                "least_adequate_card": cards[least_choice].values,
                "highest_if_needed_index": highest_choice,
                "highest_if_needed_card": cards[highest_choice].values,
            },
        },
        "limits": [
            "All enemy pools, regional k weights, sequence distributions and profiles are initial proposals; the outputs are exact weighted comparisons conditional on those assumptions, not measured player win rates.",
            "Both policies assume correct interpretation of the current authored cue except the deliberately forced stress response. Neither receives hidden numeric axes or future action order for card selection.",
            "The replay harness and battle kernel necessarily hold hidden data to resolve a turn. Only the declared public input record is passed to the alternative card chooser; published baseline uses the same public-total/bar estimator.",
            "Neither policy is an optimal strategy or a guaranteed lower/upper bound. The highest-current-axis alternative is not being adopted as gameplay AI.",
            "Fixture selection order is a separate limitation: ties follow the original fixed list order, and extra cards change the greedy choices. The 3-versus-8 comparison changes count, composition and ordering, so it cannot identify a guaranteed benefit from card count alone.",
            "All 3/8-card decks here are TEST-ONLY fixture vectors; they are not registered attainable production loadouts. ReturnDay222 is the only currently production-defined card, conditional on acquisition/equipment, and is not part of these policy comparisons.",
            "Eight conditions use only three equally weighted cyclic orders. The two expanded conditions use the proposed product weights conditioned on all three axes appearing and no three identical consecutive axes; single-error stress is not evaluated for those expanded conditions.",
            "The original normal-action seven-turn kernel and visible-state rescue trigger are retained. REVIEW ordinary/special extra effects are not executed.",
            "This audit does not establish five-year XP reachability, actual memory-card acquisition, human cue-reading accuracy, UI behavior or in-Unity performance.",
        ],
        "conditions": rows,
    }
    OUTPUT.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"Wrote {OUTPUT.name}: {len(rows)} conditions, {count} scripted battle evaluations; original sources unchanged.")
    for row in rows:
        least = row["policies"]["least_adequate"]
        highest = row["policies"]["highest_if_needed"]
        values = "; ".join(f"{metric}: {100 * least[metric]['continue_probability']:.6f}% -> "
                           f"{100 * highest[metric]['continue_probability']:.6f}%"
                           for metric in least)
        print(row["profile_id"], row["region_id"], row["deck_id"], row["sequence_model"], values)


if __name__ == "__main__":
    main()
