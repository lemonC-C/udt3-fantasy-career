"""Small work6->8 sensitivity; existing result files are never overwritten."""
from independent_model import simulate, write_csv
import json

rows = []
for label, targets, delay, shared_cap in (
    ("B_baseline_wait0", (1, 3, 5, 13), 0, None),
    ("B_expanded1_wait2", (3, 5, 13), 2, 1),
):
    for n in targets:
        for gain in (6, 8):
            result = simulate(n, 2, (60, 100, 140), 40, delay, 1, "work_mix", True,
                              event_limit_per_half=shared_cap, work_gain=gain)
            row = {k: v for k, v in result.items() if k != "trace"}
            row["scenario"] = label
            rows.append(row)
write_csv("work-gain6-vs8.csv", rows)
print(json.dumps([{key: row[key] for key in
                   ("scenario", "targets", "work_gain", "all_target_first_star_half",
                    "all_target_third_star_half", "final_stars", "gold", "rest")}
                  for row in rows], ensure_ascii=False))
