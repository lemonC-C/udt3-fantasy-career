"""Read-only checks for the recommendation tables; not a Unity integration test."""
from pathlib import Path
import csv
import json
import math

base = Path(__file__).resolve().parent
sim = base / "IndependentModel"
cases = []
counts = {}
for filename in ("calendar-sensitivity.csv", "expanded-cap1-sensitivity.csv",
                 "pending-first-event-stress.csv", "work-gain6-vs8.csv"):
    with (sim / filename).open(encoding="utf-8-sig", newline="") as f:
        rows = list(csv.DictReader(f))
    counts[filename] = len(rows)
    cases.extend(rows)
    for row in rows:
        total = sum(int(row[k]) for k in ("visit", "work", "train", "rest", "event_extra"))
        assert total == 480, (filename, total)
        stars = [int(v) for v in row["final_stars"].split("/")]
        assert all(0 <= value <= 3 for value in stars)
        assert sum(stars) == int(row["sum_stars"])
        assert int(row["event_extra"]) + int(row["event_embedded"]) == sum(stars)
        if row.get("event_limit_per_half") == "1" and row.get("star_dates"):
            dates = [int(v) for group in row["star_dates"].split("/") for v in group.split(",") if v]
            assert len(dates) == len(set(dates)), (filename, dates)

with (sim / "work-gain6-vs8.csv").open(encoding="utf-8-sig", newline="") as f:
    work_rows = list(csv.DictReader(f))
actual = {int(r["targets"]): r for r in work_rows
          if r["scenario"] == "B_baseline_wait0" and r["work_gain"] == "8"}
assert {n: actual[n]["all_target_third_star_half"] for n in (1, 3, 5, 13)} == {
    1: "20", 3: "60", 5: "100", 13: ""}
assert actual[13]["final_stars"] == "/".join(["1"] * 8 + ["2"] * 5)

# Independent numeric lower bound: contact gain12, thresholds total300,
# spill retained and three distinct events charged one activity each.
lower_bound_per_npc = math.ceil(sum((60, 100, 140)) / 12) + 3
assert lower_bound_per_npc == 28
assert lower_bound_per_npc * 13 == 364
assert math.ceil(60 / 12.25) == math.ceil(60 / 14) == 5
assert 120 * 4 == 480
assert 18 + 25 + 4 + 10 + 16 + 8 + 8 + 7 == 96

result = {
    "date": "2026-10-11", "cases_by_file": counts,
    "validated_case_count": len(cases), "all_480_activity_totals": True,
    "stars_0_to_3": True, "distinct_completion_count_matches_stars": True,
    "shared_limit1_dates_do_not_overlap": True,
    "work8_table_matches_output": True,
    "independent_spread_visit_lower_bound_per_npc": lower_bound_per_npc,
    "whole_game_runtime_test": False,
    "warning": "All gain/threshold/event availability/cost assumptions are REVIEW, not approved balance."
}
(base / "recommendation-verification.json").write_text(
    json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
print(json.dumps(result, ensure_ascii=False))
