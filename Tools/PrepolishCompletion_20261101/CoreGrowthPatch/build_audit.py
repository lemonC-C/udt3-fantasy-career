"""Prepare the actual-runner audit for root to install into the owned clone."""
from pathlib import Path
HERE=Path(__file__).resolve().parent
ROOT=Path('D:/unity/project/UDT3/UDT3')
def main():
    source=(ROOT/'Tools/CoreXpApply_20261031/CoreXpGrantPathAudit.cs').read_text(encoding='utf-8-sig')
    substitutions={
      'public static class CoreXpGrantPathAudit':'public static partial class PrepolishCoreXpAudit',
      '[Serializable] public sealed class Report':'[Serializable] public sealed partial class Report',
      'D:/unity/project/UDT3/Review/core_xp_apply_20261031':'D:/unity/project/UDT3/Review/prepolish_completion_20261101/core-growth',
      'synthetic initial stat40':'synthetic initial stat70',
      'all48 legal ending/method':'all242 legal ending/method',
      'rewards.FindEvent("EV_CORE_C05", 1) == null':'rewards.FindEvent("EV_CORE_C05", 1) != null && rewards.FindEvent("EV_CORE_C19", 1) == null && rewards.FindEvent("EV_CORE_C20", 1) == null',
      'Legacy C01 or C05 received an invented reward mapping.':'Legacy C01 or non-diagnostic finale reward scope differs.',
      'report.paths == 48 && report.aggregateFixtureXp == 984':'report.paths == 242 && report.aggregateFixtureXp == 8040',
      'All48 fixture totals differ.':'All242 mutually exclusive fixture totals differ.',
      'r.depth == "NONE") == 32':'r.depth == "NONE") == 144',
      'r.depth == "BASIC") == 12':'r.depth == "BASIC") == 74',
      'r.depth == "DEEP") == 4':'r.depth == "DEEP") == 24',
      '                InspectMandatoryCombat();':'                InspectCompatibility();\n                InspectMandatoryCombat();',
      '984 is the sum of48 mutually exclusive synthetic fixtures, not one run\'s reward.':'8040 is the sum of242 mutually exclusive synthetic fixtures, not one run\'s reward.',
      'player.SetStatValueForDebug(stat.StatId.Value, 40)':'player.SetStatValueForDebug(stat.StatId.Value, 70)',
      'receipt.BaseXp == 18':'receipt.BaseXp == route.BaseXp'
    }
    for old,new in substitutions.items():
        assert old in source,old
        source=source.replace(old,new)
    target=HERE/'Tests/PrepolishCoreXpAudit.cs';target.parent.mkdir(parents=True,exist_ok=True)
    target.write_text(source,encoding='utf-8',newline='\n')
    print('Prepared actual242-route runner audit. Root installs and executes; no Unity launched here.')
if __name__=='__main__':main()
