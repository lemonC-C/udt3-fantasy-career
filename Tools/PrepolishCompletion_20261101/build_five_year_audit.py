from pathlib import Path
src=Path('D:/unity/project/UDT3/UDT3/Tools/CoreXpApply_20261031/CoreXpFirstYearAudit.cs').read_text(encoding='utf-8-sig')
out=Path('D:/unity/project/UDT3/UDT3/Tools/PrepolishCompletion_20261101/PrepolishFiveYearAudit.cs')
s=src.replace('public static class CoreXpFirstYearAudit','public static partial class PrepolishFiveYearAudit')
s=s.replace('const string Review="D:/unity/project/UDT3/Review/core_xp_apply_20261031";','const string Review="D:/unity/project/UDT3/Review/prepolish_completion_20261101";')
s=s.replace('// Controlled, evidence-gated domain routes. This is not a natural UI playthrough\n    // of every Core/quest/encounter branch. The first eight slots come from a real UI run.','// Actual domain API policies from fresh initial values. Controlled inputs replace native UI clicks.\n    // This harness does not claim natural onboarding, all possible choices or player probability coverage.')
s=s.replace('public int half,year,slot,amount,wageProjectionValue;','public int half,year,slot,amount,wageProjectionValue;public int explorationMoves,explorationCapacity,explorationXp,explorationHours;public double explorationExecution;')
s=s.replace('public int half,budget,startGold,reservedGold,energy,unusedEnergy;','public int half,budget,startGold,reservedGold,energy,unusedEnergy;public List<int> projectedWageStats=new List<int>();')
s=s.replace('public int explorationXp,birthdayOffset,fullYearSlots=96,tutorialSlots=8,modeledSlots;','public int explorationXp,birthdayOffset,fullYearSlots=480,tutorialSlots=0,modeledSlots,seed,birthdayCount,worldCount,memoryCount;public string endingDigest,endingType,endingMode;public int bonusWorkConsumed,bonusLearnConsumed;')
s=s.replace('public int assertions,tutorialXp=70,xpToMaximum;','public int assertions,tutorialXp=0,xpToMaximum,baseCost,stepSize;public List<int> wageYearPercents=new List<int>(),efficiencyThresholds=new List<int>();public int efficiencyBonusPerTierPercent;')
start=s.index('            public string scope="Actual tutorial seed8')
end=s.index('\n            public List<Activity>',start)
s=s[:start]+'''            public string scope="Eight controlled fresh current-profile runs: four actual-gated policies x two seeds, 480 paid activities each; real Full18 calendars, Core runners and actual performance gates, birthdays, A1 manual exploration, memory supply, World and C19/C20. No direct Owner save, synthetic stat boost, fabricated XP or native UI/guide claim. Model results are deterministic route evidence, not all players or observed human probabilities. Completed-prologue ReturnDay capture uses its real authored request as a declared domain fixture.";'''+s[end:]
# Keep useful source APIs but replace public execution / model / planner / core independently.
def method_span(text,signature):
 start=text.index(signature);brace=text.index('{',start);depth=1;i=brace+1
 while depth:
  if text[i]=='{':depth+=1
  elif text[i]=='}':depth-=1
  i+=1
 return start,i
for sig in ['        public static void Execute()','        static Scenario Simulate(','        static string[] ChoosePlan(','        static void CompleteDueCore(']:
 a,b=method_span(s,sig);s=s[:a]+s[b:]
# Core + activity rows enter one chronologically ordered ledger.
s=s.replace('s.rows.Add(row);s.awardedXp+=receipt.TotalAwardedXp;s.modeledSlots++;','s.rows.Add(row);s.awardedXp+=receipt.TotalAwardedXp;s.modeledSlots++;')
# Core checkpoint frequency is intentional; raw restarts are at declared safe boundaries.
s=s.replace('Need(receiptCount==','Need(receiptCount==')
# Birthday verify exact attendees and add explicit counters.
s=s.replace('Need(BirthdayService.TryBegin(run,calendar,out var occurrence,out var reason),"Actual birthday begin "+reason);', '''var expected=BirthdayDialogueCatalog.RegularNpcIds.Where(id=>BirthdayService.HasMet(run,id))
                .OrderByDescending(id=>run.RelationStates.GetFamiliarityOrDefault(id)).ThenBy(id=>id,StringComparer.Ordinal).Take(2).ToArray();
            Need(BirthdayService.TryBegin(run,calendar,out var occurrence,out var reason),"Actual birthday begin "+reason);
            Need(occurrence.Attendees.Where(x=>!x.IsFriend).Select(x=>x.ParticipantId).SequenceEqual(expected),"Birthday NPC top-two actual met/familiarity ranking");
            Need(occurrence.Attendees.Count(x=>x.IsFriend)==3,"Birthday fixed three friends");''')
s=s.replace('var after=Snap(run,progress.ResourceBudgetLimit);\n            Need(BirthdayService.TryComplete','var after=Snap(run,progress.ResourceBudgetLimit);Need(after.fatigue==0,"Birthday recovery must clear actual fatigue");s.birthdayCount++;\n            Need(BirthdayService.TryComplete')
s=s.replace('static void RoundTrip(ref RunState run,ref HalfMonthXpProgression progress,Scenario scenario)','static void RoundTrip(ref RunState run,ref HalfMonthXpProgression progress,Scenario scenario)')
s=s.replace('run=loaded;progress=restored;Bind(run,progress);scenario.roundTrips++;','Need(FullGameMemorySupply.ValidateState(loaded,out var memoryWhy),"Restored memory provenance: "+memoryWhy);\n            Need(WorldEventService.Validate(loaded,calendar,out var worldWhy),"Restored World state: "+worldWhy);\n            run=loaded;progress=restored;Bind(run,progress);scenario.roundTrips++;')
# First battle wrong axis is controlled, intentionally leaves rewards untouched.
s=s.replace('"Actual first-year owned Core "','"Five year actual Core "')
s=s.replace('namespace UDT3.EditorTools','namespace UDT3.EditorTools')
out.write_text(s,encoding='utf-8')
print(out)
