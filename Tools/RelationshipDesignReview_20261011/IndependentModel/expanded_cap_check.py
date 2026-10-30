"""Additional budget-sharing and deferred-first-event stress scenarios.

Expanded cap1 is a sensitivity assumption: not every Trust episode has been
classified as Expanded, and other Expanded episodes also share this budget.
"""
import json
from independent_model import simulate, write_csv, OUT

rows = []
for n in (3, 5, 13):
    for quota in (1, 2):
        for activity in ("visit", "work_mix"):
            for extra in (0, 1):
                for cap in (0, 40, None):
                    for event_limit in (None, 1):
                        result = simulate(n, quota, (60, 100, 140), cap, 2, extra,
                                          activity, True, event_limit_per_half=event_limit)
                        rows.append({k: v for k, v in result.items() if k != "trace"})
write_csv("expanded-cap1-sensitivity.csv", rows)

comparisons = []
for row in rows:
    if row["event_limit_per_half"] != 1:
        continue
    unlimited = next(candidate for candidate in rows if
                     all(candidate[key] == row[key] for key in
                         ("targets", "quota_per_half", "activity", "extra_event_slot", "bank_cap"))
                     and candidate["event_limit_per_half"] is None)
    for field in ("all_target_first_star_half", "all_target_third_star_half", "sum_stars"):
        before = unlimited[field]
        after = row[field]
        if before != after:
            comparisons.append({"targets": row["targets"], "quota": row["quota_per_half"],
                                "activity": row["activity"], "extra_event_slot": row["extra_event_slot"],
                                "bank_cap": row["bank_cap"], "field": field,
                                "without_cap": before, "cap1": after})
(OUT / "expanded-cap1-differences.json").write_text(json.dumps(comparisons, ensure_ascii=False, indent=2), encoding="utf-8")

stress = []
for activity in ("visit", "work_mix"):
    for quota in (2, 4):
        for bank in (0, 40, None):
            for shared_cap in (None, 1):
                for delays in ((6, 6, 6), (12, 0, 0), (24, 0, 0)):
                    result = simulate(1, quota, (60, 100, 140), bank, 0, 1,
                                      activity, False, shared_cap, delays)
                    stress.append({k: v for k, v in result.items() if k != "trace"})
write_csv("pending-first-event-stress.csv", stress)
print(json.dumps({"expanded_cap_cases": len(rows), "metrics_changed": len(comparisons),
                  "pending_first_event_stress_cases": len(stress)}, ensure_ascii=False))
