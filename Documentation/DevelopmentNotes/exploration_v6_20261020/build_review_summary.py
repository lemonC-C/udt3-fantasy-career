import json, hashlib
from pathlib import Path
ROOT=Path(__file__).resolve().parent
p=json.loads((ROOT/"simulation_v6_results.json").read_text(encoding="utf-8"))
profiles={r["name"]:r for r in p["profiles"]}
baseline=[]
for name in profiles:
    rs=[r for r in p["baseline_no_encounter"] if r["profile"]["name"]==name and r["target_region"]=="E3"]
    baseline.append({"profile":profiles[name],"rows":[{k:r[k] for k in ["hours","distance","camps","target_search_tiles"]} for r in rs]})
solo=[{"profile":r["profile"]["name"],**{k:r.get(k) for k in ["quest","hours","status","target_region","target_search_tiles","required_quantity","bundle_proposal","minimum_successful_grants","pickup_distance","completion_probability_by_outing","expected_outings"]}} for r in p["solo_quests_no_encounter"]]
groups=[{"profile":r["profile"]["name"],**{k:r.get(k) for k in ["group","quest_keys","hours","distance","target_search_tiles","type","minimum_successful_grants","requirements_aggregated","surplus_after_minimum_grants_and_all_handovers","all_completion_probability_by_outing","expected_outings_all","status"]}} for r in p["three_quest_groups_no_encounter"]]
combats=[{"profile":r["profile"]["name"],**{k:r.get(k) for k in ["hours","target_region","policy_callback_at_encounter_menu","conditional_loss_integer","prescribed_battle_outcome","distance_without_encounter","exact_first_encounter_probability","expected_distance","expected_target_search_tiles","script_induced_faint_probability","prescribed_retreat_probability","expected_general_find_events_retained","expected_new_chest_gold_starting_all_unopened","target_reach_probability","parcel_node_reach_probability_if_active"]}} for r in p["conditional_ordered_combat"] if r["hours"]==96 and r["profile"]["name"] in ["balanced_10","balanced_30","connection70","connection70_execution20"]]
source_checks={}
for file,digest in p["source_sha256"].items():
    source_checks[file]=hashlib.sha256((ROOT/file).read_bytes()).hexdigest()==digest
assert all(source_checks.values()),source_checks
summary={"status":p["status"],"method":p["method"],"counts":{k:len(p[k]) for k in ["profiles","baseline_no_encounter","solo_quests_no_encounter","three_quest_groups_no_encounter","conditional_ordered_combat","independent_ordered_engine_examples"]},"source_hash_checks":source_checks,"baselines":baseline,"solo":solo,"groups":groups,"focus_comparison":p["focus_weight_comparison"],"combat_examples":combats,"connection_comparison":p["connection_specialist_prepared_reach_comparison"],"ordered_examples":p["independent_ordered_engine_examples"],"formulas":p["formulas"],"limits":p["limits"],"checks":p["checks_passed"]}
(ROOT/"compact_summary.json").write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding="utf-8")
small={k:summary[k] for k in ["status","method","counts","source_hash_checks","baselines","formulas","limits","checks"]}
small["solo_4d"]=[{"profile":r["profile"],"quest":r["quest"],"status":r["status"],"p":r["completion_probability_by_outing"],"mean":r["expected_outings"]} for r in solo if r["hours"]==96 and r["profile"] in ["balanced_10","balanced_20","balanced_30"]]
small["groups"]=[{k:r[k] for k in ["profile","group","hours","target_search_tiles","all_completion_probability_by_outing","expected_outings_all","status"]} for r in groups]
small["focus_comparison"]=[{"quest":r["quest"],"without_p":r["without_focus"]["completion_probability_by_outing"]["1"],"with_p":r["with_focus"]["completion_probability_by_outing"]["1"],"without_mean":r["without_focus"]["expected_outings"],"with_mean":r["with_focus"]["expected_outings"]} for r in summary["focus_comparison"]]
small["combat_examples"]=[r for r in combats if r["target_region"]=="N4" and r["profile"]=="balanced_30"]
small["connection_comparison"]=summary["connection_comparison"]
small["ordered_examples"]=summary["ordered_examples"]
(ROOT/"notion_summary.json").write_text(json.dumps(small,ensure_ascii=False,separators=(",",":")),encoding="utf-8")
print(json.dumps({"counts":summary["counts"],"source_hash_checks":source_checks}))
