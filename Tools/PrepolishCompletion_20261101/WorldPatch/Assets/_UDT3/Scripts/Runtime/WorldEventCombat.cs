using System;
using System.Collections.Generic;
using System.Linq;
using UDT3.Core;
using UDT3.State;
using UnityEngine;
namespace UDT3.Runtime
{
    public sealed class WorldBattlePresentationInfo
    {
        public CombatEncounterDefinition Definition {get;internal set;}
        public string PlayerTeamLabel {get;internal set;}
        public string EnemyTeamLabel {get;internal set;}
        public IReadOnlyList<string> TeamMembers {get;internal set;}
        public int EnemyCount {get;internal set;}
    }
    [Serializable] internal sealed class WorldBattleCommand {public int turn,kind,axis,cardIndex;}
    [Serializable] internal sealed class WorldBattleState
    {
        public int version=1,matchOrdinal; public string context="TEAM",sourceKey="",definitionJson="";
        public int[] playerStats;public List<string> equippedCards=new List<string>();
        public List<string> availableCompanions=new List<string>(),companions=new List<string>(),enemyIds=new List<string>();
        public List<WorldBattleCommand> commands=new List<WorldBattleCommand>();
        public bool awaitingAdvance,finished;public int outcome;
    }
    public static partial class WorldEventService
    {
        static bool InitializeBattleSelection(RunState run,WorldEventOccurrenceState o,out string reason)
        {
            reason="WORLD_BATTLE_STATS_INVALID";if(!WorldActorProfiles.TryPlayer(run,out var stats))return false;
            var b=new WorldBattleState {sourceKey=o.occurrenceId,playerStats=stats};
            b.availableCompanions.AddRange(BirthdayDialogueCatalog.FixedFriendIds);
            b.availableCompanions.AddRange(WorldActorProfiles.Adults.Where(id=>BirthdayService.HasMet(run,id)));
            foreach(string id in run.MemoryCards.EquippedCardIds)if(!string.IsNullOrEmpty(id))b.equippedCards.Add(id);
            b.enemyIds.AddRange(new[]{"WORLD_VANGUARD","WORLD_LOOKOUT"});
            if(Draw(o.occurrenceId+"|enemy-count",2)==1)b.enemyIds.Add("WORLD_FLANKER");
            o.battleJson=JsonUtility.ToJson(b);reason=null;return true;
        }
        static WorldBattleState Battle(WorldEventOccurrenceState o)=>string.IsNullOrEmpty(o.battleJson)?null:JsonUtility.FromJson<WorldBattleState>(o.battleJson);
        static void SaveBattle(WorldEventOccurrenceState o,WorldBattleState b)=>o.battleJson=JsonUtility.ToJson(b);
        static IReadOnlyList<WorldChoiceView> TeamChoices(RunState run,WorldEventOccurrenceState o)
        {
            var b=Battle(o);var choices=b.availableCompanions.Select(id=>new WorldChoiceView("TEAM_PICK:"+id,
                WorldActorProfiles.Label(id)+" · "+RoleLabel(id),b.companions.Contains(id))).ToList();
            if(b.companions.Count>0)choices.Add(new WorldChoiceView("TEAM_START","이 동료들과 함께한다"));
            return choices.AsReadOnly();
        }
        public static string RoleLabel(string id)
        {
            int axis=SupportAxis(id);return axis==0?"앞에서 빈틈을 연다":axis==1?"움직임을 살핀다":"서로의 호흡을 맞춘다";
        }
        static int SupportAxis(string id)
        {
            if(id=="FRIEND_URIYA"||id=="NPC_GUARD"||id=="NPC_INSTRUCTOR"||id=="NPC_BLACKSMITH"||id=="NPC_COACHMAN")return 0;
            if(id=="FRIEND_TIMOTHY"||id=="NPC_HUNTER"||id=="NPC_SCRIBE"||id=="NPC_HERBALIST"||id=="NPC_STOREKEEPER")return 1;
            return 2;
        }
        static bool ChooseTeam(RunState run,WorldEventOccurrenceState o,string choice,out string reason)
        {
            var b=Battle(o);reason="WORLD_TEAM_CHOICE_INVALID";if(b==null)return false;
            if(choice.StartsWith("TEAM_PICK:",StringComparison.Ordinal))
            {
                string id=choice.Substring(10);if(!b.availableCompanions.Contains(id))return false;
                if(b.companions.Contains(id))b.companions.Remove(id);else {if(b.companions.Count>=2)return false;b.companions.Add(id);}
                SaveBattle(o,b);reason=null;return true;
            }
            if(choice!="TEAM_START"||b.companions.Count<1||b.companions.Count>2)return false;
            if(!BuildTeamDefinition(run,o,b,out var definition,out reason))return false;
            b.definitionJson=JsonUtility.ToJson(definition);SaveBattle(o,b);o.phase=WorldEventPhase.Battle;reason=null;return true;
        }
        static bool CapturedCards(RunState run,List<string> ids,out CombatCardDefinition[] cards,out string reason)
        {
            cards=null;reason="WORLD_BATTLE_CARD_SOURCE_INVALID";
            if(ids==null||ids.Count>8||ids.Distinct().Count()!=ids.Count)return false;
            var result=new List<CombatCardDefinition>();
            foreach(string id in ids)
            {
                var own=run.MemoryCards.Find(id);var content=MemoryCardLibrary.Find(id);
                if(own==null||content==null)return false;
                result.Add(new CombatCardDefinition(id,content.Title,content.Description,own.Imprint));
            }
            cards=result.ToArray();reason=null;return true;
        }
        static bool BuildTeamDefinition(RunState run,WorldEventOccurrenceState o,WorldBattleState b,
            out CombatEncounterDefinition definition,out string reason)
        {
            definition=null;if(!CapturedCards(run,b.equippedCards,out var cards,out reason))return false;
            var mine=WorldActorProfiles.CombatValues(b.playerStats);int[] own={mine.Execution,mine.Insight,mine.Connection};
            int composure=WorldActorProfiles.Composure(b.playerStats);
            foreach(string id in b.companions)
            {
                var values=WorldActorProfiles.Values(id,o.year);int axis=SupportAxis(id);
                var projected=WorldActorProfiles.CombatValues(values);
                own[axis]+=Math.Max(1,(projected.Get((CombatAxis)axis)+1)/2);
                composure+=WorldActorProfiles.Composure(values)/4;
            }
            // A small opposing team has authored year-based roles. It never reads the player's strengths.
            int strength=2+o.year;int[] opposition={strength-1,1,1};
            opposition[0]+=2;opposition[1]+=strength-1;opposition[2]+=2;
            if(b.enemyIds.Count==3){opposition[1]++;opposition[2]+=strength-2;}
            var enemy=new CombatVector(opposition[0],opposition[1],opposition[2]);
            int vigor=20+o.year*5+b.enemyIds.Count*3;
            var actions=Actions(o.occurrenceId,"길목을 가로막는 무리");
            definition=CombatEncounterDefinition.CreateAxisSelection(cards,actions,enemy,composure,vigor,
                new CombatVector(own[0],own[1],own[2]),CombatAxisComparison.EnemyActingAxis);
            reason=null;return true;
        }
        internal static CombatActionDefinition[] Actions(string source,string opponent)
        {
            var result=new CombatActionDefinition[7];
            string[] title={"낮게 파고들기","주변을 살피기","호흡 흔들기"};
            string[] description={"상대가 몸을 낮추고 거리를 좁힌다.","상대가 시선을 옮기며 움직일 틈을 찾는다.","상대가 기세를 높여 발걸음을 흔들려 한다."};
            for(int i=0;i<7;i++){int axis=Draw(source+"|action|"+i,3);result[i]=new CombatActionDefinition((CombatAxis)axis,title[axis],description[axis]);}
            return result;
        }
        internal static bool ReplayBattle(WorldBattleState b,out MemoryCombatSession session,out string reason)
        {
            session=null;reason="WORLD_BATTLE_COMMANDS_INVALID";
            if(b==null||b.version!=1||b.commands==null||b.commands.Count>7||string.IsNullOrEmpty(b.definitionJson))return false;
            CombatEncounterDefinition definition;
            try{definition=CombatEncounterDefinition.FromJson(b.definitionJson);}catch(ArgumentException){return false;}
            if(!MemoryCombatSession.TryCreate(definition,out session,out reason))return false;
            for(int i=0;i<b.commands.Count;i++)
            {
                var c=b.commands[i];if(c==null||c.turn!=i||c.kind<0||c.kind>1)return false;
                if(session.AwaitingAdvance&&!session.IsFinished&&!session.TryAdvanceTurn(out reason))return false;
                if(c.kind==0){if(!session.TryDecide(c.turn,(CombatAxis)c.axis,c.cardIndex,out _,out reason))return false;}
                else
                {
                    if(b.context!="TEAM"||c.axis!=-1||c.cardIndex!=-1)return false;
                    if(Draw(b.sourceKey+"|retreat|"+c.turn,100)<50)
                    {if(!session.TryRetreat(c.turn,out reason))return false;}
                    else if(!session.TryDecide(c.turn,(CombatAxis)(((int)session.CurrentAction.Axis+1)%3),-1,out _,out reason))return false;
                }
            }
            if(session.AwaitingAdvance&&!b.awaitingAdvance&&!session.IsFinished&&!session.TryAdvanceTurn(out reason))return false;
            if(session.AwaitingAdvance!=b.awaitingAdvance||session.IsFinished!=b.finished||(int)session.Outcome!=b.outcome)return false;
            reason=null;return true;
        }
        public static bool GetBattle(RunState run,out MemoryCombatSession session,out string reason)
        {
            session=null;var o=run?.WorldProgress?.Active;reason="WORLD_BATTLE_NOT_ACTIVE";
            if(o==null||o.phase!=WorldEventPhase.Battle)return false;
            return ReplayBattle(Battle(o),out session,out reason);
        }
        public static bool GetBattleDefinition(RunState run,out CombatEncounterDefinition definition,out string reason)
        {
            definition=null;if(!GetBattlePresentation(run,out var info,out reason))return false;
            definition=info.Definition.Copy();return true;
        }
        public static bool GetBattlePresentation(RunState run,out WorldBattlePresentationInfo info,out string reason)
        {
            info=null;
            if(!Validate(run,new LifeCalendar(3,5,4),out reason)||!GetBattle(run,out _,out reason))return false;
            var b=Battle(run.WorldProgress.Active);var members=new List<string>{"나"};
            foreach(string id in b.companions)members.Add(WorldActorProfiles.Label(id)+" · "+RoleLabel(id));
            info=new WorldBattlePresentationInfo{Definition=CombatEncounterDefinition.FromJson(b.definitionJson).Copy(),
                PlayerTeamLabel=b.context=="TEAM"?"함께하는 동료":"무예 대회",TeamMembers=members.AsReadOnly(),
                EnemyCount=b.enemyIds.Count,EnemyTeamLabel=b.context=="TEAM"?"길목을 가로막은 무리 · "+b.enemyIds.Count+"명":WorldActorProfiles.Label(b.enemyIds[0])};
            reason=null;return true;
        }
        public static bool DecideBattle(RunState run,string occurrenceId,int expectedTurn,CombatAxis axis,int cardIndex,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason)||!GetBattle(run,out var session,out reason))return false;
            if(!session.TryDecide(expectedTurn,axis,cardIndex,out _,out reason))return false;
            var b=Battle(o);b.commands.Add(new WorldBattleCommand{turn=expectedTurn,kind=0,axis=(int)axis,cardIndex=cardIndex});
            UpdateBattle(b,session);SaveBattle(o,b);return true;
        }
        public static bool AdvanceBattleTurn(RunState run,string occurrenceId,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason)||!GetBattle(run,out var session,out reason)||!session.TryAdvanceTurn(out reason))return false;
            var b=Battle(o);UpdateBattle(b,session);SaveBattle(o,b);return true;
        }
        public static bool TryEscapeBattleTurn(RunState run,string occurrenceId,int expectedTurn,out bool escaped,out string reason)
        {
            escaped=false;if(!Active(run,occurrenceId,out var o,out reason)||!GetBattle(run,out var session,out reason))return false;
            if(session.IsFinished||session.AwaitingAdvance||expectedTurn!=session.TurnIndex){reason="WORLD_STALE_ESCAPE";return false;}
            var b=Battle(o);if(b.context!="TEAM"){reason="WORLD_TOURNAMENT_NO_ESCAPE";return false;}
            escaped=Draw(b.sourceKey+"|retreat|"+expectedTurn,100)<50;
            if(escaped){if(!session.TryRetreat(expectedTurn,out reason))return false;}
            else if(!session.TryDecide(expectedTurn,(CombatAxis)(((int)session.CurrentAction.Axis+1)%3),-1,out _,out reason))return false;
            b.commands.Add(new WorldBattleCommand{turn=expectedTurn,kind=1,axis=-1,cardIndex=-1});UpdateBattle(b,session);SaveBattle(o,b);return true;
        }
        static void UpdateBattle(WorldBattleState b,MemoryCombatSession session)
        {b.awaitingAdvance=session.AwaitingAdvance;b.finished=session.IsFinished;b.outcome=(int)session.Outcome;}
        public static bool CompleteBattle(RunState run,string occurrenceId,out string reason)
        {
            if(!Active(run,occurrenceId,out var o,out reason)||!GetBattle(run,out var session,out reason)||!session.IsFinished)
            {reason="WORLD_BATTLE_RESULT_NOT_READY";return false;}
            var b=Battle(o);
            if(b.context=="FESTIVAL")return CompleteFestivalBattle(run,o,b,session,out reason);
            o.phase=WorldEventPhase.ReadyResult;reason=null;return true;
        }
        static string BattleSummary(WorldEventOccurrenceState o)
        {
            var b=Battle(o);if(b==null||!b.finished)return "동료와 역할을 나누어 길목을 통과한다.";
            string[] summaries={"","빈틈없이 호흡을 맞춰 길을 열었다.","서로의 빈자리를 맡아 길을 통과했다.","끝까지 버텨 동료와 안전을 확보했다.","서로를 놓치지 않고 안전한 길로 물러났다.","동료의 부축을 받으며 안전한 곳으로 돌아왔다."};
            return summaries[b.outcome];
        }
        static bool ValidateBattle(RunState run,WorldEventOccurrenceState o,out string reason)
        {
            reason="WORLD_BATTLE_SOURCE_INVALID";var b=Battle(o);
            if(b==null||b.context!="TEAM"||b.sourceKey!=o.occurrenceId||JsonUtility.ToJson(b)!=o.battleJson||
                b.playerStats==null||b.playerStats.Length!=9||b.playerStats.Any(v=>v<10||v>100)||
                b.availableCompanions==null||b.companions==null||b.enemyIds==null||b.companions.Count>2||
                b.companions.Distinct().Count()!=b.companions.Count||b.availableCompanions.Distinct().Count()!=b.availableCompanions.Count||
                b.companions.Any(id=>!b.availableCompanions.Contains(id))||b.availableCompanions.Any(id=>
                    !BirthdayDialogueCatalog.FixedFriendIds.Contains(id)&&!BirthdayService.HasMet(run,id)))return false;
            var expectedEnemies=new List<string>{"WORLD_VANGUARD","WORLD_LOOKOUT"};
            if(Draw(o.occurrenceId+"|enemy-count",2)==1)expectedEnemies.Add("WORLD_FLANKER");
            if(!b.enemyIds.SequenceEqual(expectedEnemies))return false;
            if(o.phase==WorldEventPhase.Dialogue||o.phase==WorldEventPhase.TeamSelection)
            {if(!string.IsNullOrEmpty(b.definitionJson)||b.commands.Count!=0||b.finished||b.awaitingAdvance||b.outcome!=0)return false;reason=null;return true;}
            if(b.companions.Count<1||!BuildTeamDefinition(run,o,b,out var definition,out reason)||JsonUtility.ToJson(definition)!=b.definitionJson||
                !ReplayBattle(b,out var session,out reason))return false;
            if(o.phase!=WorldEventPhase.Battle&&!session.IsFinished)return false;reason=null;return true;
        }
    }
}
