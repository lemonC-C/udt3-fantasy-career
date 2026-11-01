from pathlib import Path

ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
OLD=ROOT/'Tools/ExplorationXpContract_20261031'
def body(name):
    s=(OLD/name).read_text(encoding='utf-8-sig')
    start=s.index('public static partial class ExplorationCurrentAudit')
    start=s.index('{',start)+1
    return s[start:s.rfind('\n    }\n}\n#endif')]
def replace(s,old,new):
    assert s.count(old)==1,(old,s.count(old))
    return s.replace(old,new)

a=body('ExplorationCurrentAudit.cs')
a=replace(a,'const string Review = "D:/unity/project/UDT3/Review/exploration_xp_contract_20261031";','const string Review = "D:/unity/project/UDT3/Review/prepolish_completion_20261101";')
a=replace(a,'public int checks;','public int checks,rejectedPayloads;\n            public List<ControlCase> controls=new List<ControlCase>();\n            public List<ControlCase> legacyCases=new List<ControlCase>();\n            public List<ControlCase> mutations=new List<ControlCase>();\n            public List<BoundaryCase> boundaries=new List<BoundaryCase>();')
a=replace(a,'string scope = "Actual ManualExplorationSession/ExplorationSlotSession/ExplorationProgressState and HalfMonthXpProgression APIs over fresh, registered, owned in-memory fixtures. Native UI button/coroutine was source-reviewed, not clicked. No Owner saves accessed.";','string scope = "Applied A1 production helper/state/owner-bound settlement/JSON restore over owned fresh and genuine old-source Save25 fixtures. No physical UI, natural player mean or host combat-unlock claim. No Owner save accessed.";')
start=a.index('                report.conclusion = "REPRODUCED:');end=a.index('\n                RunPolicyCases();',start)
a=a[:start]+'                report.conclusion = "Applied manual-whole-step XP checked, legacy time policy retained; actual engine and serializer tests, no physical UI claim.";'+a[end:]
a=replace(a,'                RunPolicyCases();','                Need(RunState.CurrentSaveVersion==26,"Applied Save26 required");\n                BoundaryArithmetic();RunPolicyCases();AtomicityAndQuotes();MultipleOutingsAndWages();LegacyCases();CorruptionCases();')
a=replace(a,'Review + "/actual-api-probe.json"','Review + "/exploration-policy-api-audit.json"')
a=replace(a,'Need(state.AwardedXp == (int)Math.Floor(24.0 * ((i + 1) * 6) / totalHours + 1e-9),\n                    "Actual elapsed-hours XP differs from formula.");','Need(state.XpPolicyVersion==1&&state.AwardedXp==0,"Applied stationary camping must not earn XP.");')
a=replace(a,'state.ElapsedHours == totalHours && row.finalXp == 24','state.ElapsedHours == totalHours && row.finalXp == 0')
a=replace(a,'life.Settlement.TryResolveExplorationSlot(0, state.AwardedXp, out var resolveFailure)','life.Settlement.TryResolveExplorationSlot(run, out var resolveFailure)')
a=replace(a,'receipt.TotalAwardedXp == 24 && receipt.StatChanges.Count == 3 &&\n                receipt.StatChanges[0].AwardedXp == 4 && receipt.StatChanges[1].AwardedXp == 12 &&\n                receipt.StatChanges[2].AwardedXp == 8','receipt.TotalAwardedXp == 0 && receipt.StatChanges.Count == 3 &&\n                receipt.StatChanges.All(x=>x.AwardedXp==0)')
a=a.replace('Stationary actual XP vector differs from4/12/8.','Stationary applied XP vector must contain zero grants.').replace('Stationary camping did not reach full-time/full-XP finish.','Stationary camping did not reach full-time/zero-XP finish.')
a=replace(a,'Need(row.domainStateValid, "Settled camp-only outing does not validate.");','Need(row.domainStateValid, "Settled camp-only outing does not validate.");\n            var restarted=Restart(run,out _);Need(restarted.ExplorationProgress.XpPolicyVersion==1&&restarted.ExplorationProgress.AwardedXp==0,"Camping policy/XP changed after actual restart");')

b=body('ExplorationCurrentAudit.PolicyProbes.cs')
b=replace(b,'public bool valid,roundTrip,lifeRestored;','public bool valid,roundTrip,lifeRestored,midwayResume;')
b=replace(b,'            foreach(int quote in new[]{0,12,24})RunQuote(quote);','')
start=b.index('        static void RunQuote(int quote)');end=b.index('        static void RoundTripCurrent(',start);b=b[:start]+b[end:]
b=replace(b,'            bool ended=false;','            bool ended=false;')
b=replace(b,'                Need(s.Phase==ExplorationPhase.Moving,"Unexpected real phase");','                Need(s.Phase==ExplorationPhase.Moving,"Unexpected real phase");\n                if(!row.midwayResume&&s.MovedTiles>=20)\n                {run=Restart(run,out life);s=run.ExplorationProgress;row.midwayResume=true;Need(s.XpPolicyVersion==1,"Midway restart lost applied policy");}')
b=replace(b,'Need(life.Settlement.TryResolveExplorationSlot(0,row.currentXp,out _),"Actual current route quote");','Need(row.currentXp==row.normalizedMovementXp,"Applied production XP differs from independent whole-step formula");\n            Need(life.Settlement.TryResolveExplorationSlot(run,out _),"Applied owner-bound route resolve");')
b=replace(b,'            row.valid=ExplorationProgressState.Validate(run);Need(row.valid,"Paid current route invalid");','            row.valid=ExplorationProgressState.Validate(run);Need(row.valid,"Paid applied route invalid");\n            var outcome=run.LifeProgress.Settlement.ExplorationOutcomes.Single(x=>x.SlotIndex==s.SlotIndex);\n            Need(outcome.XpPolicyVersion==1&&outcome.SourceMovedTiles==s.MovedTiles&&outcome.SourceTotalHours==s.TotalHours&&outcome.SourceExecution==s.FrozenExecution,"Applied route provenance differs");\n            string paid=PlayerKey(run);Need(!life.TryApplySlot(life.Plan,s.SlotIndex,out _,out _)&&PlayerKey(run)==paid,"Applied route duplicate payment changed player");')

extras=(HERE/'exploration_audit_extras.fragment.txt').read_text(encoding='utf-8')
extras=replace(extras,'Need(Value(coreSource,"saveVersion")=="25"&&RunStateJsonSerializer.TryDeserialize(coreSource,out var core),"Genuine positive Core Save25 fixture rejected");','Need(Value(coreSource,"saveVersion")=="25","Positive Core fixture must be genuine Save25");\n            Need(RunStateJsonSerializer.TryDeserialize(coreSource,out var core),"Genuine positive Core Save25 fixture rejected");')
extras=replace(extras,'Need(PlayerKey(core)==corePlayer&&core.CoreXpRewards.Receipts.Count==count,"ACK repaid migrated Core");Restart(core,out _);','Need(PlayerKey(core)==corePlayer&&core.CoreXpRewards.Receipts.Count==count,"ACK repaid migrated Core");core.SetLifeProgress(core.LifeProgress,core.HalfMonthIndex,false);Restart(core,out _);')

header='''#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.ExplorationPreview;
namespace UDT3.EditorTools
{
    public static class ExplorationPolicyAudit
    {'''
(HERE/'ExplorationPolicyAudit.cs').write_text(header+a+'\n'+b+'\n'+extras+'\n    }\n}\n#endif\n',encoding='utf-8',newline='\n')
print('Generated ExplorationPolicyAudit.cs')
