"""Reproduce the historical attachment's growth curve; no game data is edited.

Usage: python calculate_growth.py [optional_attachment_html_path]
Calendar samples are a sensitivity analysis, not an approved festival date.
"""
from __future__ import annotations

import hashlib
import json
import re
import sys
from fractions import Fraction
from pathlib import Path

DEFAULT_SOURCE = Path(r"C:\Users\미디어사역자\Downloads\FF\udt_growth_curve_10to100_v03_locked_xp.html")
SOURCE = Path(sys.argv[1]) if len(sys.argv) > 1 else DEFAULT_SOURCE
OUTPUT = Path(__file__).resolve().parent


def cost(stat: int) -> int:
    assert 10 <= stat < 100
    return 8 + (stat - 10) // 2


def cumulative_xp(target: int) -> int:
    assert 10 <= target <= 100
    return sum(cost(s) for s in range(10, target))


def stat_from_xp(xp: Fraction) -> dict:
    assert xp >= 0
    stat, remainder = 10, xp
    while stat < 100 and remainder >= cost(stat):
        remainder -= cost(stat)
        stat += 1
    return {"stat": stat, "xp": float(xp), "remainder": float(remainder),
            "next_cost": cost(stat) if stat < 100 else 0}


def profile_at(total_xp: Fraction, shares: list[Fraction]) -> dict:
    assert len(shares) == 9 and sum(shares) == 1
    stats = [stat_from_xp(total_xp * share)["stat"] for share in shares]
    spent = sum(cumulative_xp(s) for s in stats)
    assert spent <= total_xp
    return {"stats": stats, "spent_xp_to_displayed_stats": spent,
            "fractional_xp_in_progress": float(total_xp - spent),
            "primary_field_mean": sum(stats[:3]) / 3,
            "all_nine_mean": sum(stats) / 9}


def main() -> None:
    raw = SOURCE.read_bytes()
    html = raw.decode("utf-8-sig")
    assert "return 8+Math.floor((s-10)/2)" in html
    modes = [{"key": key, "label": label, "xp": int(xp), "count": int(count)}
             for key, label, xp, count in re.findall(
                 r'(\w+):\{label:"([^"]+)",xp:(\d+),count:(\d+)\}', html)]
    routes = [{"key": key, "label": label, "share_percent": int(share), "description": desc}
              for key, label, share, desc in re.findall(
                  r'(\w+):\{label:"([^"]+)",share:(\d+),desc:"([^"]+)"\}', html)]
    assert len(modes) == 8 and len(routes) == 4
    slots = sum(mode["count"] for mode in modes)
    annual = sum(mode["count"] * mode["xp"] for mode in modes)
    assert slots == 96 and annual == 725
    assert cumulative_xp(100) == 2700
    # Check the complete inverse mapping at every level boundary.
    for target in range(10, 101):
        assert stat_from_xp(Fraction(cumulative_xp(target)))["stat"] == target
        if target > 10:
            assert stat_from_xp(Fraction(cumulative_xp(target)) - Fraction(1, 100))["stat"] == target - 1

    profiles = {
        "all_nine_equal": [Fraction(1, 9)] * 9,
        "field_60_percent_three_equal": [Fraction(1, 5)] * 3 + [Fraction(1, 15)] * 6,
        "field_75_percent_three_equal": [Fraction(1, 4)] * 3 + [Fraction(1, 24)] * 6,
        "field_90_percent_three_equal": [Fraction(3, 10)] * 3 + [Fraction(1, 60)] * 6,
        "field_100_percent_three_equal_upper_bound": [Fraction(1, 3)] * 3 + [Fraction(0)] * 6,
    }
    result = {
        "source": {"path": str(SOURCE), "sha256": hashlib.sha256(raw).hexdigest(),
                   "title": "UDT 10→100 성장곡선 Simulator v0.3",
                   "activity_primary_xp_status": "LOCKED per source",
                   "growth_formula_status": "CANDIDATE per source; economy not validated",
                   "formula": "NextXP(S)=8+floor((S-10)/2)",
                   "start_stat": 10, "stat_cap": 100},
        "latest_notion_reconciliation": {
            "verification": "Current Notion documents directly fetched by parent agent; not fetched by this script.",
            "growth_formula_status": "The same formula is now LOCKED in current Notion, although this HTML labels it CANDIDATE.",
            "personal_training_current_split": {"primary": 4, "secondary_1": 2, "secondary_2": 2},
            "annual_primary_xp_current": 653,
            "annual_secondary_xp_current": 72,
            "annual_total_stat_xp_current": 725,
            "sources": [
                "https://app.notion.com/p/3d65072731a7815db452e26b753858d7",
                "https://app.notion.com/p/3d65072731a781d2bc19fb92bca46462",
                "https://app.notion.com/p/3f85072731a78112a184c2795356de54",
            ],
        },
        "assumptions": [
            "The attachment labels the growth formula CANDIDATE, but current Notion directly fetched by parent agent locks the identical formula.",
            "Annual activity counts are the attachment's validation preset, not mandatory player activity counts.",
            "Total stat XP accrues uniformly with activity slots for the festival-date sensitivity samples.",
            "Historical calendar is March through February; April-start is 8 elapsed slots, April-end is 16, midpoint is 12.",
            "Exact festival half-month and current calendar approval must be confirmed separately.",
            "Route percentages apply to ONE stat, not to the combined three stats in a field.",
            "The attachment calls all 725 annual XP Primary; current Notion's personal-training split instead yields 653 Primary plus 72 secondary with the same 725 total.",
            "Allocation percentages use the shared total stat-XP budget for comparability, not a claim that all XP can freely target one chosen stat.",
            "Actual activity availability, forced secondary allocation, currency, prerequisites and other rewards are not validated.",
            "Hypothetical field profiles allocate a single shared budget across all nine stats; they are not extra XP grants.",
        ],
        "modes": modes, "annual_slots": slots, "annual_primary_xp": annual,
        "five_year_primary_xp": annual * 5,
        "anchors": [{"stat": stat, "cumulative_xp_from_10": cumulative_xp(stat)}
                    for stat in range(10, 101, 5)],
        "html_core_checkpoint": {"elapsed_years": 0.25, "elapsed_slots": 24,
                                 "meaning": "Attachment checkpoint, not the April festival date."},
        "routes": [], "nine_stat_profiles": {}, "static_field_thresholds": [],
    }
    for route in routes:
        share = Fraction(route["share_percent"], 100)
        item = dict(route)
        item["attachment_core_checkpoint"] = stat_from_xp(Fraction(annual, 4) * share)
        item["year_end"] = [{"year": year, "elapsed_slots": year * 96,
                              **stat_from_xp(annual * year * share)} for year in range(1, 6)]
        item["april_festival"] = []
        for year in range(1, 6):
            samples = {}
            for label, offset in [("april_start", 8), ("april_midpoint", 12), ("april_end", 16)]:
                elapsed_slots = (year - 1) * 96 + offset
                samples[label] = {"elapsed_slots": elapsed_slots,
                                  **stat_from_xp(Fraction(annual * elapsed_slots, 96) * share)}
            item["april_festival"].append({"year": year, **samples})
        result["routes"].append(item)

    for name, shares in profiles.items():
        result["nine_stat_profiles"][name] = {
            "shares": [float(share) for share in shares],
            "year_end": [{"year": year, **profile_at(Fraction(annual * year), shares)}
                         for year in range(1, 6)],
            "april_festival_midpoint": [
                {"year": year, "elapsed_slots": (year - 1) * 96 + 12,
                 **profile_at(Fraction(annual * ((year - 1) * 96 + 12), 96), shares)}
                for year in range(1, 6)],
            "april_festival_start_and_end": [
                {"year": year,
                 "start": profile_at(Fraction(annual * ((year - 1) * 96 + 8), 96), shares),
                 "end": profile_at(Fraction(annual * ((year - 1) * 96 + 16), 96), shares)}
                for year in range(1, 6)],
        }

    five_year_budget = annual * 5
    for stat in [15, 20, 25, 30, 35, 40, 45, 50, 55, 60, 65, 70, 75, 80, 90, 100]:
        xp = cumulative_xp(stat)
        result["static_field_thresholds"].append({
            "each_of_three_stats": stat, "single_stat_xp": xp,
            "three_stat_xp": 3 * xp,
            "three_stat_fraction_of_five_year_budget": 3 * xp / five_year_budget,
            "all_nine_xp": 9 * xp,
            "all_nine_fraction_of_five_year_budget": 9 * xp / five_year_budget,
        })

    # Boundary checks that catch the key design confusions.
    assert 3 * cumulative_xp(70) > five_year_budget  # Three simultaneous 70s are not a normal 5-year preset.
    assert 9 * cumulative_xp(40) > five_year_budget  # Nine simultaneous 40s also exceed this preset.
    assert result["routes"][-1]["year_end"][-1]["stat"] == 100
    assert result["routes"][-1]["april_festival"][-1]["april_end"]["stat"] < 100
    OUTPUT.mkdir(parents=True, exist_ok=True)
    target = OUTPUT / "growth_calculations.json"
    target.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({"output": str(target), "annual_xp": annual,
                      "five_year_xp": five_year_budget, "assertions": "passed"}, ensure_ascii=False))


if __name__ == "__main__":
    main()
