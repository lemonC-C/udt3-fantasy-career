using System;
using System.Collections.Generic;
using System.Linq;
using UDT3.Core;
using UDT3.State;
using UnityEngine;
namespace UDT3.Runtime
{
    [Serializable] internal sealed class FestivalContestState
    {
        public int kind,tick;public bool complete;public List<string> roster=new List<string>();
        public List<WorldTournamentMatch> matches=new List<WorldTournamentMatch>();
    }
    [Serializable] internal sealed class WorldTournamentMatch
    {
        public int index;public string leftId,rightId,winnerId,loserId,battleJson;
    }
    [Serializable] internal sealed class WorldFestivalState
    {
        public int version=1,selected=-1;public int[] playerStats;public List<FestivalContestState> contests=new List<FestivalContestState>();
    }
    public sealed class WorldCompetitionRow
    {
        public string ActorId,Label;public int Rank,Score,First,Second,Third,Stamina;
        public int[] JudgeScores;public string Record;
    }
    public sealed class WorldCompetitionView
    {
        public int Kind,Tick,MaximumTick=32;public string Title,FirstLabel,SecondLabel,ThirdLabel;
        public bool Completed;public IReadOnlyList<WorldCompetitionRow> Rows;
        public IReadOnlyList<WorldCompetitionRow> Overall;
    }
    public static partial class WorldEventService
    {
        static readonly string[] ContestNames={"후람의 장작패기","에단의 낚시","로다의 음악회","무예 대회"};
        static WorldFestivalState Festival(WorldEventOccurrenceState o)=>string.IsNullOrEmpty(o.festivalJson)?null:JsonUtility.FromJson<WorldFestivalState>(o.festivalJson);
        static void SaveFestival(WorldEventOccurrenceState o,WorldFestivalState f)=>o.festivalJson=JsonUtility.ToJson(f);
        static bool InitializeFestival(RunState run,WorldEventOccurrenceState o,out string reason)
        {
            reason="WORLD_FESTIVAL_PLAYER_SOURCE_INVALID";if(!WorldActorProfiles.TryPlayer(run,out var stats))return false;
            var f=new WorldFestivalState{playerStats=stats};
            for(int kind=0;kind<4;kind++)
            {
                var c=new FestivalContestState{kind=kind};c.roster.Add("PLAYER");c.roster.AddRange(BirthdayDialogueCatalog.FixedFriendIds);
                c.roster=FestivalRoster(o.occurrenceId,kind);f.contests.Add(c);
            }
            SaveFestival(o,f);reason=null;return true;
        }
        static List<string> FestivalRoster(string occurrence,int kind)
        {
            var excluded=kind==0?new[]{"NPC_BLACKSMITH"}:kind==1?new[]{"NPC_HUNTER"}:
                kind==2?new[]{"NPC_MUSICIAN","NPC_CHIEF","NPC_SCRIBE"}:new[]{"NPC_INSTRUCTOR"};
            var result=new List<string>{"PLAYER"};result.AddRange(BirthdayDialogueCatalog.FixedFriendIds);
            result.AddRange(WorldActorProfiles.Adults.Where(id=>!excluded.Contains(id))
                .OrderBy(id=>Draw(occurrence+"|roster|"+kind+"|"+id,int.MaxValue)).ThenBy(id=>id,StringComparer.Ordinal).Take(kind==3?4:2));
            return result;
        }
        static IReadOnlyList<WorldChoiceView> FestivalChoices(WorldEventOccurrenceState o)
        {
            var f=Festival(o);var result=f.contests.Where(c=>!c.complete)
                .Select(c=>new WorldChoiceView("FESTIVAL_CONTEST:"+c.kind,ContestNames[c.kind])).ToList();
            if(f.contests.All(c=>c.complete))result.Add(new WorldChoiceView("FESTIVAL_FINISH","축제를 마친다"));return result.AsReadOnly();
        }
        static bool ChooseFestival(RunState run,WorldEventOccurrenceState o,string choice,out string reason)
        {
            var f=Festival(o);reason="WORLD_FESTIVAL_CHOICE_INVALID";if(f==null)return false;
            if(choice=="FESTIVAL_FINISH")
            {if(!f.contests.All(c=>c.complete))return false;o.phase=WorldEventPhase.ReadyResult;reason=null;return true;}
            if(!choice.StartsWith("FESTIVAL_CONTEST:",StringComparison.Ordinal)||!int.TryParse(choice.Substring(17),out int kind)||kind<0||kind>3||f.contests[kind].complete)return false;
            f.selected=kind;SaveFestival(o,f);
            if(kind==3)return ContinueTournament(run,o,f,out reason);
            o.phase=WorldEventPhase.CompetitionPlayback;reason=null;return true;
        }
        public static bool TickCompetition(RunState run,string occurrenceId,int expectedTick,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason)||o.phase!=WorldEventPhase.CompetitionPlayback)return false;
            var f=Festival(o);var c=f.contests[f.selected];reason="WORLD_STALE_COMPETITION_TICK";
            if(c.kind==3||c.complete||c.tick!=expectedTick||c.tick>=32)return false;c.tick++;SaveFestival(o,f);reason=null;return true;
        }
        public static bool ResolveCompetition(RunState run,string occurrenceId,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason)||o.phase!=WorldEventPhase.CompetitionPlayback)return false;
            var f=Festival(o);var c=f.contests[f.selected];reason="WORLD_COMPETITION_NOT_FINISHED";
            if(c.kind==3||c.tick!=32)return false;c.complete=true;SaveFestival(o,f);o.phase=WorldEventPhase.CompetitionSelection;reason=null;return true;
        }
        public static WorldCompetitionView GetCompetitionView(RunState run)
        {
            var o=run?.WorldProgress?.Active;if(o==null||o.kind!=WorldCalendarKind.Festival)return null;var f=Festival(o);
            if(f==null)return null;int selected=Math.Max(0,f.selected);var c=f.contests[selected];
            var view=new WorldCompetitionView{Kind=selected,Tick=c.tick,Title=ContestNames[selected],Completed=c.complete,
                FirstLabel=selected==0?"유효 장작":selected==1?"잡은 물고기":"하트",
                SecondLabel=selected==0?"빗맞힘":selected==1?"놓친 입질":"관객 참여",
                ThirdLabel=selected==0?"시도":selected==1?"입질":"놀라움",
                Rows=Rows(o,f,c,c.complete?32:c.tick).AsReadOnly(),Overall=Overall(o,f).AsReadOnly()};
            return view;
        }
        static int[] ContestStats(WorldFestivalState f,string id,int year)=>id=="PLAYER"?(int[])f.playerStats.Clone():WorldActorProfiles.Values(id,year);
        static List<WorldCompetitionRow> Rows(WorldEventOccurrenceState o,WorldFestivalState f,FestivalContestState c,int tick)
        {
            if(c.kind==3)return TournamentRows(c);
            var rows=new List<WorldCompetitionRow>();
            foreach(string id in c.roster)
            {
                int[] v=ContestStats(f,id,o.year);var row=new WorldCompetitionRow{ActorId=id,Label=WorldActorProfiles.Label(id)};
                string key=o.occurrenceId+"|contest|"+c.kind+"|"+id;int budget=v[0]*3;
                for(int t=1;t<=tick;t++)
                {
                    if(c.kind==0)
                    {
                        int interval=Math.Max(1,6-v[1]/20);if(t%interval!=0||budget<5)continue;
                        budget-=5;row.Third++;
                        if(Draw(key+"|hit|"+t,10000)<Math.Min(9200,2000+v[2]*56))row.First++;else row.Second++;
                    }
                    else if(c.kind==1)
                    {
                        int interval=Math.Max(2,6-v[4]/25);if(t%interval!=0)continue;row.Third++;
                        bool bait=Draw(key+"|bait|"+t,10000)<Math.Min(9100,2500+v[3]*65);
                        bool place=Draw(key+"|place|"+t,10000)<Math.Min(9500,2000+v[5]*75);
                        if(bait&&place)row.First++;else row.Second++;
                    }
                    else
                    {
                        if(Draw(key+"|heart|"+t,100)<v[6])row.First++;
                        if(Draw(key+"|join|"+t,100)<v[7])row.Second++;
                        if(Draw(key+"|surprise|"+t,100)<v[8])row.Third++;
                    }
                }
                row.Stamina=Math.Max(0,budget);row.Score=row.First;
                if(c.kind==2)
                {
                    row.JudgeScores=new[]{(v[6]+v[8])/2,(v[6]+v[7])/2,(v[7]+v[8])/2};
                    // Audience60%+three judges40%, all in integer units. Counters are performance records, not stat gains.
                    row.Score=(row.First+row.Second+row.Third)*100*60/96+row.JudgeScores.Sum()*40*tick/96;
                    row.Record=$"하트 {row.First} · 참여 {row.Second} · 놀라움 {row.Third} / 심사 {string.Join(" · ",row.JudgeScores)}";
                }
                else row.Record=c.kind==0?$"장작 {row.First}개 / 시도 {row.Third}회":$"물고기 {row.First}마리 / 입질 {row.Third}회";
                rows.Add(row);
            }
            // Ties use a run-frozen fair draw, not click order, list order or the player's identity.
            rows=rows.OrderByDescending(x=>x.Score).ThenBy(x=>Draw(o.occurrenceId+"|tie|"+c.kind+"|"+x.ActorId,int.MaxValue)).ThenBy(x=>x.ActorId,StringComparer.Ordinal).ToList();
            for(int n=0;n<rows.Count;n++)rows[n].Rank=n+1;return rows;
        }
        static List<WorldCompetitionRow> Overall(WorldEventOccurrenceState o,WorldFestivalState f)
        {
            var totals=new Dictionary<string,WorldCompetitionRow>(StringComparer.Ordinal);
            foreach(var c in f.contests.Where(c=>c.complete))foreach(var row in Rows(o,f,c,32))
            {
                if(!totals.TryGetValue(row.ActorId,out var r)){r=new WorldCompetitionRow{ActorId=row.ActorId,Label=row.Label};totals.Add(row.ActorId,r);}
                r.Score+=row.Rank==1?5:row.Rank==2?3:row.Rank==3?1:0;
            }
            var list=totals.Values.OrderByDescending(x=>x.Score).ThenBy(x=>Draw(o.occurrenceId+"|overall-tie|"+x.ActorId,int.MaxValue)).ThenBy(x=>x.ActorId,StringComparer.Ordinal).ToList();
            for(int n=0;n<list.Count;n++){list[n].Rank=n+1;list[n].Record=list[n].Score+" 점";}return list;
        }
        static bool ContinueTournament(RunState run,WorldEventOccurrenceState o,WorldFestivalState f,out string reason)
        {
            var c=f.contests[3];reason=null;
            for(int index=c.matches.Count;index<8;index++)
            {
                if(index==7&&!c.matches[4].loserId.Equals("PLAYER",StringComparison.Ordinal)&&!c.matches[5].loserId.Equals("PLAYER",StringComparison.Ordinal))
                { /* Bronze is still simulated for the actual semifinal losers. */ }
                string left,right;
                if(index<4){left=c.roster[index*2];right=c.roster[index*2+1];}
                else if(index<6){left=c.matches[(index-4)*2].winnerId;right=c.matches[(index-4)*2+1].winnerId;}
                else if(index==6){left=c.matches[4].winnerId;right=c.matches[5].winnerId;}
                else{left=c.matches[4].loserId;right=c.matches[5].loserId;}
                var match=new WorldTournamentMatch{index=index,leftId=left,rightId=right,battleJson=""};
                if(left=="PLAYER"||right=="PLAYER")
                {
                    string opponent=left=="PLAYER"?right:left;
                    var b=new WorldBattleState{context="FESTIVAL",sourceKey=o.occurrenceId+"|martial|"+index,matchOrdinal=index,playerStats=(int[])f.playerStats.Clone()};
                    foreach(string id in run.MemoryCards.EquippedCardIds)if(!string.IsNullOrEmpty(id))b.equippedCards.Add(id);
                    b.enemyIds.Add(opponent);
                    if(!BuildFestivalBattle(run,o,b,out var definition,out reason))return false;
                    b.definitionJson=JsonUtility.ToJson(definition);SaveBattle(o,b);SaveFestival(o,f);o.phase=WorldEventPhase.Battle;return true;
                }
                if(!SimulateTournamentMatch(run,o,f,match,out reason))return false;c.matches.Add(match);
            }
            c.complete=true;c.tick=32;SaveFestival(o,f);o.phase=WorldEventPhase.CompetitionSelection;return true;
        }
        static bool BuildFestivalBattle(RunState run,WorldEventOccurrenceState o,WorldBattleState b,out CombatEncounterDefinition definition,out string reason)
        {
            definition=null;if(!CapturedCards(run,b.equippedCards,out var cards,out reason)||b.enemyIds.Count!=1)return false;
            int[] other=WorldActorProfiles.Values(b.enemyIds[0],o.year);
            definition=CombatEncounterDefinition.CreateAxisSelection(cards,Actions(b.sourceKey,b.enemyIds[0]),WorldActorProfiles.CombatValues(other),
                WorldActorProfiles.Composure(b.playerStats),WorldActorProfiles.Composure(other),WorldActorProfiles.CombatValues(b.playerStats),CombatAxisComparison.EnemyActingAxis);return true;
        }
        static bool SimulateTournamentMatch(RunState run,WorldEventOccurrenceState o,WorldFestivalState f,WorldTournamentMatch match,out string reason)
        {
            string key=o.occurrenceId+"|martial|"+match.index;int[] left=WorldActorProfiles.Values(match.leftId,o.year),right=WorldActorProfiles.Values(match.rightId,o.year);
            var def=CombatEncounterDefinition.CreateAxisSelection(Array.Empty<CombatCardDefinition>(),Actions(key,match.rightId),WorldActorProfiles.CombatValues(right),
                WorldActorProfiles.Composure(left),WorldActorProfiles.Composure(right),WorldActorProfiles.CombatValues(left),CombatAxisComparison.EnemyActingAxis);
            if(!MemoryCombatSession.TryCreate(def,out var battle,out reason))return false;
            var record=new WorldBattleState{context="NPC_FESTIVAL",sourceKey=key,matchOrdinal=match.index,playerStats=left,definitionJson=JsonUtility.ToJson(def)};
            record.enemyIds.Add(match.rightId);
            while(!battle.IsFinished)
            {
                if(battle.AwaitingAdvance)battle.TryAdvanceTurn(out _);
                int turn=battle.TurnIndex;bool read=Draw(key+"|AI|"+turn,100)<Math.Min(95,45+left[4]/2);
                var axis=read?battle.CurrentAction.Axis:(CombatAxis)(((int)battle.CurrentAction.Axis+1)%3);
                if(!battle.TryDecide(turn,axis,-1,out _,out reason))return false;
                record.commands.Add(new WorldBattleCommand{turn=turn,kind=0,axis=(int)axis,cardIndex=-1});
            }
            UpdateBattle(record,battle);match.battleJson=JsonUtility.ToJson(record);AssignWinner(match,battle.Outcome,key);return true;
        }
        static void AssignWinner(WorldTournamentMatch match,CombatOutcome outcome,string key)
        {
            bool leftWins=outcome==CombatOutcome.PerfectResolve||outcome==CombatOutcome.Resolve||outcome==CombatOutcome.Endure&&Draw(key+"|sudden-death",2)==0;
            match.winnerId=leftWins?match.leftId:match.rightId;match.loserId=leftWins?match.rightId:match.leftId;
        }
        static bool CompleteFestivalBattle(RunState run,WorldEventOccurrenceState o,WorldBattleState b,MemoryCombatSession session,out string reason)
        {
            var f=Festival(o);var c=f.contests[3];reason="WORLD_TOURNAMENT_MATCH_MISMATCH";
            if(b.matchOrdinal!=c.matches.Count||b.enemyIds.Count!=1)return false;
            var match=new WorldTournamentMatch{index=b.matchOrdinal,leftId="PLAYER",rightId=b.enemyIds[0],battleJson=JsonUtility.ToJson(b)};
            AssignWinner(match,session.Outcome,b.sourceKey);c.matches.Add(match);SaveFestival(o,f);o.battleJson="";
            return ContinueTournament(run,o,f,out reason);
        }
        static List<WorldCompetitionRow> TournamentRows(FestivalContestState c)
        {
            var rows=c.roster.Select(id=>new WorldCompetitionRow{ActorId=id,Label=WorldActorProfiles.Label(id),Rank=5,Record="8강"}).ToList();
            if(c.matches.Count>=7){rows.Find(r=>r.ActorId==c.matches[6].winnerId).Rank=1;rows.Find(r=>r.ActorId==c.matches[6].loserId).Rank=2;}
            if(c.matches.Count>=8){rows.Find(r=>r.ActorId==c.matches[7].winnerId).Rank=3;rows.Find(r=>r.ActorId==c.matches[7].loserId).Rank=4;}
            foreach(var row in rows){row.Score=row.Rank==1?5:row.Rank==2?3:row.Rank==3?1:0;row.Record=row.Rank<=3?row.Rank+"위":row.Rank==4?"4위":"8강";}
            return rows.OrderBy(r=>r.Rank).ThenBy(r=>r.ActorId,StringComparer.Ordinal).ToList();
        }
        static string FestivalSummary(WorldEventOccurrenceState o)
        {var f=Festival(o);if(f==null)return "네 가지 대회에서 솜씨를 겨룬다.";var overall=Overall(o,f);var player=overall.Find(x=>x.ActorId=="PLAYER");return player==null?"새봄의 광장에서 함께 솜씨를 겨룬다.":$"네 가지 대회를 마쳤다. 종합 {player.Rank}위 · {player.Score}점";}
        static bool ValidateFestival(RunState run,WorldEventOccurrenceState o,out string reason)
        {
            reason="WORLD_FESTIVAL_ENVELOPE_INVALID";var f=Festival(o);
            if(f==null||JsonUtility.ToJson(f)!=o.festivalJson||f.version!=1||f.playerStats==null||f.playerStats.Length!=9||f.playerStats.Any(v=>v<10||v>100)||
                f.selected< -1||f.selected>3||f.contests==null||f.contests.Count!=4)return false;
            for(int kind=0;kind<4;kind++)
            {
                var c=f.contests[kind];if(c==null||c.kind!=kind||c.tick<0||c.tick>32||c.roster==null||c.roster.Count!=(kind==3?8:6)||
                    !c.roster.SequenceEqual(FestivalRoster(o.occurrenceId,kind))||
                    c.roster.Distinct().Count()!=c.roster.Count||c.roster[0]!="PLAYER"||c.matches==null||c.matches.Count>8||
                    c.roster.Skip(1).Any(id=>!BirthdayDialogueCatalog.FixedFriendIds.Contains(id)&&!WorldActorProfiles.Adults.Contains(id)))return false;
                if(kind<3){if(c.matches.Count!=0||c.complete&&c.tick!=32)return false;continue;}
                for(int n=0;n<c.matches.Count;n++)
                {
                    var m=c.matches[n];if(m==null||m.index!=n||m.leftId==m.rightId||!c.roster.Contains(m.leftId)||!c.roster.Contains(m.rightId))return false;
                    string left,right;if(n<4){left=c.roster[n*2];right=c.roster[n*2+1];}
                    else if(n<6){left=c.matches[(n-4)*2].winnerId;right=c.matches[(n-4)*2+1].winnerId;}
                    else if(n==6){left=c.matches[4].winnerId;right=c.matches[5].winnerId;}else{left=c.matches[4].loserId;right=c.matches[5].loserId;}
                    if(!new[]{left,right}.OrderBy(x=>x).SequenceEqual(new[]{m.leftId,m.rightId}.OrderBy(x=>x)))return false;
                    if(m.leftId=="PLAYER")
                    {
                        var b=JsonUtility.FromJson<WorldBattleState>(m.battleJson);
                        if(JsonUtility.ToJson(b)!=m.battleJson||!ValidateFestivalPlayerBattle(run,o,f,b,n,out var battle,out reason)||!battle.IsFinished)return false;
                        var expected=new WorldTournamentMatch{leftId=m.leftId,rightId=m.rightId};AssignWinner(expected,battle.Outcome,b.sourceKey);
                        if(expected.winnerId!=m.winnerId||expected.loserId!=m.loserId)return false;
                    }
                    else
                    {
                        var expected=new WorldTournamentMatch{index=n,leftId=m.leftId,rightId=m.rightId};
                        if(!SimulateTournamentMatch(run,o,f,expected,out reason)||expected.battleJson!=m.battleJson||expected.winnerId!=m.winnerId||expected.loserId!=m.loserId)return false;
                    }
                }
                if(c.complete!=(c.matches.Count==8)||c.complete&&c.tick!=32)return false;
            }
            if(o.phase==WorldEventPhase.CompetitionPlayback&&(f.selected<0||f.selected>2||f.contests[f.selected].complete))return false;
            if(o.phase==WorldEventPhase.Battle)
            {var b=Battle(o);if(f.selected!=3||JsonUtility.ToJson(b)!=o.battleJson||!ValidateFestivalPlayerBattle(run,o,f,b,f.contests[3].matches.Count,out _,out reason))return false;}
            if((o.phase==WorldEventPhase.ReadyResult||o.completed)&&!f.contests.All(c=>c.complete))return false;
            reason=null;return true;
        }
        static bool ValidateFestivalPlayerBattle(RunState run,WorldEventOccurrenceState o,WorldFestivalState f,WorldBattleState b,int ordinal,out MemoryCombatSession session,out string reason)
        {
            session=null;reason="WORLD_FESTIVAL_BATTLE_INVALID";
            if(b==null||b.context!="FESTIVAL"||b.matchOrdinal!=ordinal||b.sourceKey!=o.occurrenceId+"|martial|"+ordinal||
                !b.playerStats.SequenceEqual(f.playerStats)||!BuildFestivalBattle(run,o,b,out var def,out reason)||JsonUtility.ToJson(def)!=b.definitionJson)return false;
            return ReplayBattle(b,out session,out reason);
        }
    }
}
