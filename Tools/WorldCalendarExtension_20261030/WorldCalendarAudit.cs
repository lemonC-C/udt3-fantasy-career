#if UNITY_EDITOR
using System;using System.Collections.Generic;using System.Linq;using System.IO;using System.Reflection;
using UnityEditor;using UnityEngine;using UDT3.Core;using UDT3.Runtime;using UDT3.State;
namespace UDT3.EditorTools {
 public static class WorldCalendarAudit {
 const string R="D:/unity/project/UDT3/Review/world_calendar_extension_20261030";
 static int assertions,cases;static readonly LifeCalendar Calendar=new LifeCalendar(3,5,4);
 static LifeCoreScheduleDefinition schedule;
 [Serializable]class Receipt{public string status,error,scope;public int cases,assertions;public double seconds;}
 [Serializable]class Gallery{public string status="PLANNING_PREVIEW_NOT_GAME_CONTENT";public List<Example> examples=new List<Example>();}
 [Serializable]class Example{public int seed,birthdayMonth,birthdayDay;public string frozenCoreHash;public List<CoreDate> cores;public WorldCalendarSnapshot world;}
 [Serializable]class CoreDate{public string id,title;public int offset;}
 public static void Execute(){var report=new Receipt();var start=DateTime.UtcNow;int exit=1;
 try{
  Need(Application.isBatchMode&&Application.dataPath.Replace('\\','/').StartsWith("D:/Temp/UDT3TrustQuestAudit_20261020/"),"Owned audit only");
  schedule=AssetDatabase.LoadAssetAtPath<LifeCoreScheduleDefinition>("Assets/_UDT3/Data/System/LifeCoreSchedule_Full18.asset");Need(schedule!=null&&schedule.Entries.Count==18,"Production Core18 schedule");
  var gallery=new Gallery();
  foreach(int seed in Enumerable.Range(-64,128))for(int month=1;month<=12;month++)for(int half=1;half<=2;half++){
   int day=half==1?15:16;var core=Core(seed,month,day);string before=JsonUtility.ToJson(core);
   var def=Definition(2);string run="preview:"+seed;var a=WorldCalendarPlanner.Create(def,core,run,seed,month,day);var b=WorldCalendarPlanner.Create(def,core,run,seed,month,day);
   Need(JsonUtility.ToJson(a)==JsonUtility.ToJson(b),"Same seed changed");
   Need(before==JsonUtility.ToJson(core),"Frozen Core moved");
   var restored=JsonUtility.FromJson<WorldCalendarSnapshot>(JsonUtility.ToJson(a));
   Need(WorldCalendarPlanner.TryValidate(restored,def,core,run,seed,month,day,out _),"Round trip rejected");
   Need(a.reservations.Count(x=>x.kind==WorldCalendarKind.Festival)==5&&a.reservations.Count(x=>x.kind==WorldCalendarKind.Birthday)==5,"Annual anchors");
   Need(a.conflicts.Count==0,"Default festival conflicts with frozen Core");
   Need(a.unplaced.Count(x=>x.ruleId=="PREVIEW_SEASONAL_Y5_WINTER")==1,"Missing C20 must stay unresolved");
   Need(!a.RequiredWindowsPlaced,"Unwritten final Core falsely ready");
   var used=new HashSet<int>(core.Placements.Select(x=>x.HalfMonthOffset));
   foreach(var p in a.placements){Need(used.Add(p.offset),"Major half-month overlap");Need(!a.reservations.Any(x=>x.kind==WorldCalendarKind.Festival&&x.offset==p.offset),"Festival overwritten");
    Need(p.kind!=WorldCalendarKind.Return||Calendar.GetDate(p.offset).Year>=2,"Early Return");Need(p.kind!=WorldCalendarKind.Combat||Calendar.GetDate(p.offset).Year>=3,"Early calendar combat");}
   var orderChanged=new WorldCalendarDefinition(Calendar,2,def.Rules.Reverse(),finalCoreEventId:"EV_CORE_C20");Need(JsonUtility.ToJson(WorldCalendarPlanner.Create(orderChanged,core,run,seed,month,day))==JsonUtility.ToJson(a),"Input ordering changes snapshot");
   if(seed>=0&&seed<16)gallery.examples.Add(Export(seed,month,day,core,a));
   if(seed==-64&&month==1&&half==1)RejectionCases(core,a,def,run,seed,month,day);
   cases++;
  }
  // Signed seed edges and a valid common-year February boundary.
  foreach(int seed in new[]{int.MinValue,int.MaxValue,0}){var c=Core(seed,2,28);Need(WorldCalendarPlanner.Create(Definition(2),c,"edge:"+seed,seed,2,28).conflicts.Count==0,"Seed edge");cases++;}
  WeightCases();ContractCases();
  File.WriteAllText(R+"/examples.json",JsonUtility.ToJson(gallery,true));
  report.status="PASS";report.scope="Pure window planner; actual Core18 frozen inputs. 3072 seed/birthday combinations plus3 signed seed edges. No story playback, actual-day birthday deferral, rewards, Save23 migration or Owner file writes.";exit=0;
 }catch(Exception e){report.status="FAIL";report.error=e.ToString();Debug.LogException(e);}
 finally{report.assertions=assertions;report.cases=cases;report.seconds=(DateTime.UtcNow-start).TotalSeconds;File.WriteAllText(R+"/audit.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);}}
 static void Need(bool ok,string why){assertions++;if(!ok)throw new Exception(why);}
 static CalendarPlacementState Core(int seed,int month,int day){var state=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");Set(state,"runSeed",seed);Set(state.PlayerState,"birthday",month.ToString("00")+"-"+day.ToString("00"));return SeededCoreCalendarResolver.Create(schedule,Calendar,state);}
 static void Set(object o,string name,object value)=>o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,value);
 static Example Export(int seed,int month,int day,CalendarPlacementState core,WorldCalendarSnapshot world)=>new Example{seed=seed,birthdayMonth=month,birthdayDay=day,frozenCoreHash=world.frozenCoreFingerprint,world=world,cores=core.Placements.Select(p=>new CoreDate{id=p.EventId,title=schedule.Entries.Single(x=>x.CoreEvent.EventId.Value==p.EventId).CoreEvent.DisplayName,offset=p.HalfMonthOffset}).ToList()};
 public static WorldCalendarDefinition Definition(int festivalHalf){var rules=new List<WorldCalendarRule>();var seasons=new[]{new[]{3,4,5},new[]{6,7,8},new[]{9,10,11},new[]{12,1,2}};string[] keys={"SPRING","SUMMER","FALL","WINTER"};
  for(int year=1;year<=5;year++)for(int s=0;s<4;s++){bool final=year==5&&s==3;var windows=new List<WorldCalendarWindow>();foreach(int month in seasons[s])for(int h=1;h<=2;h++)windows.Add(new WorldCalendarWindow(Calendar.GetOffset(year,month,h)));
   rules.Add(new WorldCalendarRule("PREVIEW_SEASONAL_Y"+year+"_"+keys[s],WorldCalendarKind.Seasonal,year*4+s,windows,"SEASON_"+keys[s],true,final?new[]{"EV_CORE_C20"}:null,final));}
  foreach(var tuple in new[]{(WorldCalendarKind.Return,6,2),(WorldCalendarKind.Combat,6,3)})for(int i=0;i<tuple.Item2;i++){var windows=new List<WorldCalendarWindow>();for(int y=tuple.Item3;y<=5;y++)foreach(var months in seasons)foreach(int m in months)for(int h=1;h<=2;h++)windows.Add(new WorldCalendarWindow(Calendar.GetOffset(y,m,h)));rules.Add(new WorldCalendarRule("PREVIEW_"+tuple.Item1.ToString().ToUpperInvariant()+"_"+(i+1),tuple.Item1,i,windows,tuple.Item1.ToString(),false));}
  return new WorldCalendarDefinition(Calendar,festivalHalf,rules,finalCoreEventId:"EV_CORE_C20");
 }
 static void RejectionCases(CalendarPlacementState core,WorldCalendarSnapshot a,WorldCalendarDefinition d,string run,int seed,int month,int day){
  WorldCalendarSnapshot Clone()=>JsonUtility.FromJson<WorldCalendarSnapshot>(JsonUtility.ToJson(a));
  var wrong=Clone();wrong.placements[0].offset++;Need(!WorldCalendarPlanner.TryValidate(wrong,d,core,run,seed,month,day,out _),"Altered date accepted");
  wrong=Clone();wrong.placements[0].selectedWeight++;Need(!WorldCalendarPlanner.TryValidate(wrong,d,core,run,seed,month,day,out _),"Altered weight accepted");
  wrong=Clone();wrong.placements[0].occurrenceId="other";Need(!WorldCalendarPlanner.TryValidate(wrong,d,core,run,seed,month,day,out _),"Altered occurrence accepted");
  wrong=Clone();wrong.reservations.Clear();Need(!WorldCalendarPlanner.TryValidate(wrong,d,core,run,seed,month,day,out _),"Removed anchor accepted");
  Need(!WorldCalendarPlanner.TryValidate(a,d,core,"other-run",seed,month,day,out _),"Wrong run accepted");
  Need(!WorldCalendarPlanner.TryValidate(a,d,core,run,seed+1,month,day,out _),"Wrong seed accepted");
  Need(!WorldCalendarPlanner.TryValidate(a,Definition(1),core,run,seed,month,day,out _),"Changed festival anchor accepted");
  Need(!WorldCalendarPlanner.TryValidate(a,d,core,run,seed,2,29,out _),"Invalid recurring birthday accepted");
  Need(!WorldCalendarPlanner.TryValidate(a,null,core,run,seed,month,day,out _),"Null definition accepted");
  var another=WorldCalendarPlanner.Create(d,core,"another-run",seed,month,day);Need(another.placements[0].offset==a.placements[0].offset&&another.placements[0].occurrenceId!=a.placements[0].occurrenceId,"Seed reproducibility confused with occurrence ownership");
 }
 static void WeightCases(){Need(WorldCalendarPlanner.Weight(0,false,false,false)==100,"Base weight");Need(WorldCalendarPlanner.Weight(0,true,false,false)==40,"Birthday -60");Need(WorldCalendarPlanner.Weight(0,false,true,false)==70,"Previous year -30");Need(WorldCalendarPlanner.Weight(0,false,false,true)==60,"Month -40");Need(WorldCalendarPlanner.Weight(80,false,false,false)==180,"Story+80");Need(WorldCalendarPlanner.Weight(0,true,true,true)==0,"Negative weight floor");}
 static void ContractCases(){
  var core=Core(7,4,16);string run="contracts";
  // A genuinely exhausted required window is reported; it is never silently moved.
  var r=new WorldCalendarRule("AUDIT_BLOCKED",WorldCalendarKind.Seasonal,0,new[]{new WorldCalendarWindow(5)});
  var d=new WorldCalendarDefinition(Calendar,2,new[]{r});var p=WorldCalendarPlanner.Create(d,core,run,7,4,16);Need(!p.RequiredWindowsPlaced&&p.unplaced.Single().reason=="NO_ELIGIBLE_WINDOW","Required block disappeared");
  // Birthday and Festival reservations may share a window, without creating a second reward.
  Need(p.reservations.Count(x=>x.offset==3&&(x.kind==WorldCalendarKind.Birthday||x.kind==WorldCalendarKind.Festival))==2,"Birthday Festival merge eligibility lost");
  // Optional events prefer another eligible window over the birthday even if its story bonus is high.
  int birthday=Calendar.GetOffset(2,4,2),other=Calendar.GetOffset(2,3,1);while(core.Placements.Any(x=>x.HalfMonthOffset==other))other++;
  r=new WorldCalendarRule("AUDIT_OPTIONAL",WorldCalendarKind.Return,0,new[]{new WorldCalendarWindow(birthday,80),new WorldCalendarWindow(other)},required:false);
  p=WorldCalendarPlanner.Create(new WorldCalendarDefinition(Calendar,1,new[]{r}),core,run,7,4,16);Need(p.placements.Single().offset==other,"Optional did not prefer birthday alternative");
  // A synthetic final prerequisite tests the planner only, not a new playable C20.
  var frozen=new CalendarPlacementState(7,core.RulesFingerprint,core.BirthdaySnapshot,core.Placements.Concat(new[]{new CalendarPlacement("AUDIT_FINAL","AUDIT_FINAL_WINDOW",Calendar.GetOffset(5,1,2))}).ToList());
  r=new WorldCalendarRule("AUDIT_AFTERMATH",WorldCalendarKind.Seasonal,0,new[]{new WorldCalendarWindow(118),new WorldCalendarWindow(119)},afterEventIds:new[]{"AUDIT_FINAL"},allowFinalAftermath:true);
  p=WorldCalendarPlanner.Create(new WorldCalendarDefinition(Calendar,2,new[]{r},finalCoreEventId:"AUDIT_FINAL"),frozen,run,7,4,16);Need(p.RequiredWindowsPlaced&&p.placements.Single().finalAftermath,"Short aftermath blocked");
  // Frozen Core and festival clashes are visible blockers; neither is discarded or relocated.
  frozen=new CalendarPlacementState(7,core.RulesFingerprint,core.BirthdaySnapshot,core.Placements.Concat(new[]{new CalendarPlacement("AUDIT_ANCHOR_CONFLICT","AUDIT_CONFLICT_WINDOW",3)}).ToList());
  p=WorldCalendarPlanner.Create(new WorldCalendarDefinition(Calendar,2,Array.Empty<WorldCalendarRule>()),frozen,run,7,4,16);Need(p.conflicts.Any(x=>x=="FESTIVAL_CORE_WINDOW:3")&&!p.RequiredWindowsPlaced,"Frozen anchor conflict hidden");
  bool rejected=false;try{WorldCalendarPlanner.Create(new WorldCalendarDefinition(Calendar,2,Array.Empty<WorldCalendarRule>(),finalCoreEventId:"EV_CORE_C01"),core,run,7,4,16);}catch(ArgumentException){rejected=true;}Need(rejected,"Early Core accepted as final aftermath prerequisite");
  rejected=false;try{WorldCalendarPlanner.Create(new WorldCalendarDefinition(Calendar,2,new[]{new WorldCalendarRule("AUDIT_EARLY_COMBAT",WorldCalendarKind.Combat,0,new[]{new WorldCalendarWindow(24)})}),core,run,7,4,16);}catch(ArgumentException){rejected=true;}Need(rejected,"Year2 calendar combat accepted");
 }
 }
}
#endif
