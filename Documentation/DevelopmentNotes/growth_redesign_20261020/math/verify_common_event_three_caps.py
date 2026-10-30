"""Ordinary three-cap witness without conditional friendship/NPC event XP."""
from pathlib import Path
import json

from verify_temporal_curriculum import solve_case
from verify_curriculum_milp import STATS, curriculum, event_catalog

HERE = Path(__file__).resolve().parent


def main() -> None:
    case = solve_case("normal", [0, 1, 2], [14, 42, 61, 76, 90], True, common_only=True)
    attempts = [case]
    if not case["witness_found"]:
        case = solve_case("normal", [0, 1, 2], [14, 42, 61, 76, 90], False, common_only=True)
        attempts.append(case)
    assert case["witness_found"], attempts
    assert case["total_xp"] == 7040
    assert case["final_stats"][:3] == [100, 100, 100]
    events = [e for e in event_catalog(list(range(9)))
              if not e["name"].startswith(("friend_growth_", "npc_personal_"))]
    assert sum(e["total"] for e in events) == 930
    assert [sum(e["total"] for e in events if e["year"] == y) for y in range(1, 6)] == [180, 210, 195, 210, 135]
    output = {
        "date": "2026-10-20", "status": "Proposal curriculum witness; no runtime or Notion writes",
        "stat_order": STATS,
        "activity_xp_total": 6110, "event_xp_total": 930,
        "conditional_friend_npc_event_xp": 0,
        "event_xp_by_year": [180, 210, 195, 210, 135],
        "fixed_event_catalog": events,
        "old_seven_train_curriculum_plus_proposed_other_modes": curriculum(False),
        "attempts": attempts, "verified_case": case,
        "limitations": [
            "The same ordinary480mode schedule and old7training patterns are retained.",
            "The full fixed uniform control event catalog has its conditional15events removed; common event vectors are not retargeted or increased.",
            "Common event opportunities930XP are assumed completed, paid at year end; conditional270XP is absent.",
            "This single integer witness reaches final three caps and the same April target-stat bands together, with cap overflow discarded.",
            "All other reward curricula are proposed. Actual NPC-specific wages, unlocks, availability and event conditions are not proved.",
            "This is an attainable specialized ordinary-play path, not a guarantee for arbitrary player choices.",
        ],
    }
    path = HERE / "common_event_three_caps_verification.json"
    path.write_text(json.dumps(output, ensure_ascii=False, indent=2), encoding="utf-8")
    assert json.loads(path.read_text(encoding="utf-8"))["verified_case"]["total_xp"] == 7040
    print(json.dumps({"total_xp": case["total_xp"], "final_stats": case["final_stats"],
                      "cap_waste_xp": case["cap_waste_xp"],
                      "festival_snapshots": [r["stats"] for r in case["festival_snapshots"]],
                      "optimizer_status": case["optimizer_status"], "side_band_tolerance": case["side_band_tolerance"]}, ensure_ascii=False))


if __name__ == "__main__":
    main()
