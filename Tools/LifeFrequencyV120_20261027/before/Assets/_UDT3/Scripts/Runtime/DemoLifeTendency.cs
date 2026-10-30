using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.State;
namespace UDT3.Runtime {
 public static class DemoLifeTendency {
  private const string Prefix="TAG_DEMO_LIFE_V1_";
  [Serializable]public sealed class Rule {public string questionId,choiceId,npcId,side,text,reason,source;public int weight;}
  [Serializable]public sealed class Rules {public int schemaVersion,coreWeight,npcAxisCap;public Rule[] entries;}
  private static Rules rules;
  public static Rules Catalog=>rules??(rules=Load());
  private static Rules Load(){var a=Resources.Load<TextAsset>("Demo/LifeChoiceEvidenceV1");if(a==null)throw new InvalidOperationException("생활 성향 관찰 규칙이 없습니다.");var r=JsonUtility.FromJson<Rules>(a.text);if(r?.entries==null||r.schemaVersion!=1)throw new InvalidOperationException("생활 성향 규칙 버전을 확인해 주세요.");return r;}
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]private static void Reset(){rules=null;}
  public static bool Record(RunState run,string choice){
   if(!DemoExperiencePolicy.Enabled||run?.MemoryState==null)return false;
   var r=Array.Find(Catalog.entries,x=>x.choiceId==choice);if(r==null)return false;
   foreach(var id in Observed(run)){var prior=Array.Find(Catalog.entries,x=>x.choiceId==id);if(prior!=null && prior.questionId==r.questionId)return false;}
   return run.MemoryState.SetGlobalTag(new StableId(Prefix+choice),true,out _);
  }
  private static List<string> Observed(RunState run){
   var ids=new List<string>();
   for(int i=1;i<=3;i++)if(run.MemoryState.ContainsGlobalTag("TAG_FLOW_CHIEF_ONBOARDING_FIRST_"+i))ids.Add("DEMO_CHIEF_FIRST_"+i);
   if(run.MemoryState.ContainsGlobalTag("TAG_FLOW_CHIEF_ONBOARDING_SECOND_1"))ids.Add("DEMO_CHIEF_SECOND_1");else if(run.MemoryState.ContainsGlobalTag("TAG_FLOW_CHIEF_ONBOARDING_SELF_PREPARATION"))ids.Add("DEMO_CHIEF_SECOND_2");
   if(run.RoutineDialogue?.Completed!=null)foreach(var c in run.RoutineDialogue.Completed)if(!string.IsNullOrEmpty(c.ChoiceId))ids.Add(c.ChoiceId);
   foreach(var tag in run.MemoryState.GlobalTags)if(tag.Value.StartsWith(Prefix,StringComparison.Ordinal))ids.Add(tag.Value.Substring(Prefix.Length));
   return ids;
  }
  public static string TypePreview(RunState run){
   if(run?.MemoryState==null)return "????";
   var scores=new Dictionary<char,int>();foreach(char c in "EISNTFJP")scores[c]=0;
   var usedQuestions=new HashSet<string>(StringComparer.Ordinal);var npcAxis=new Dictionary<string,int>(StringComparer.Ordinal);var seen=Observed(run);
   foreach(var id in seen){var r=Array.Find(Catalog.entries,x=>x.choiceId==id);if(r==null||!usedQuestions.Add(r.questionId)||r.weight<=0||string.IsNullOrEmpty(r.side))continue;char c=r.side[0];int index="EISNTFJP".IndexOf(c);if(index<0)continue;string key=r.npcId+":"+(index/2);npcAxis.TryGetValue(key,out int prior);int gain=Math.Min(r.weight,Math.Max(0,Catalog.npcAxisCap-prior));scores[c]+=gain;npcAxis[key]=prior+gain;}
   if(run.StyleState?.Observations!=null)foreach(var o in run.StyleState.Observations){string side=o.Side.Value;if(side.StartsWith("STYLE_")&&side.Length==7&&scores.ContainsKey(side[6]))scores[side[6]]+=Catalog.coreWeight;}
   var result=new System.Text.StringBuilder();foreach(string pair in new[]{"EI","SN","TF","JP"})result.Append(scores[pair[0]]==scores[pair[1]]?'?':scores[pair[0]]>scores[pair[1]]?pair[0]:pair[1]);return result.ToString();
  }
  public static string JobPreview(RunState run){
   var counts=new Dictionary<string,int>(StringComparer.Ordinal);if(run?.JobEvidenceState?.PrimarySelections!=null)foreach(var r in run.JobEvidenceState.PrimarySelections){counts.TryGetValue(r.JobId.Value,out int n);counts[r.JobId.Value]=n+1;}
   string best="";int max=0;bool tie=false;foreach(var x in counts){if(x.Value>max){max=x.Value;best=x.Key;tie=false;}else if(x.Value==max)tie=true;}if(tie)return "";
   switch(best){case "JOB_ARTISAN":return "제작자";case "JOB_GUARDIAN":return "수호자";case "JOB_TRADER":return "교역가";case "JOB_MESSENGER":return "전달자";default:return "";}
  }
  public static string EndingPreview(RunState run){string job=JobPreview(run);if(string.IsNullOrEmpty(job))return "아직은 성향과 직업의 가능성을 더 살펴봐야겠군요.";return "당신은 ‘"+TypePreview(run)+" 성향의 "+job+"’가 될 가능성이 보이는군요?";}
 }
}
