#if UNITY_EDITOR
using System;using System.IO;using System.Reflection;using UnityEditor;using UnityEngine;using UDT3.UI;using UDT3.DebugTools;
public static class DialogueUiV94Audit {
 public static void Run(){int checks=0;Action<bool,string> check=(ok,text)=>{if(!ok)throw new Exception(text);checks++;};
  foreach(var size in new[]{new Vector2(1120,630),new Vector2(960,540),new Vector2(1920,1080)})foreach(bool narration in new[]{false,true})foreach(int length in new[]{12,90,260}){
   var r=DialogueVisuals.Panel(size,narration,new string('가',length));check(Mathf.Abs(r.center.x-size.x*.5f)<.1f,"Panel not centered");check(r.xMin>=0&&r.xMax<=size.x&&r.yMin>=0&&r.yMax<=size.y,"Panel outside viewport");check(r.width<size.x*.6f,"Dialogue panel still too wide");
  }
  var media=Resources.Load<NpcMediaCatalog>("Prologue/ReturnDayPortraits");check(media!=null,"NPC media missing");foreach(var npc in media.entries)if(!string.IsNullOrEmpty(npc.characterName)&&!string.IsNullOrEmpty(npc.displayName)&&npc.displayName!=npc.characterName)check(DialogueVisuals.Role(npc.characterName,npc.npcId)==npc.displayName,"Speaker job differs from authored media");
  var go=new GameObject("Owned v94 reveal audit");try{var ui=go.AddComponent<HalfMonthPlanPlayTest>();var type=typeof(HalfMonthPlanPlayTest);const BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;var count=type.GetField("revealCount",f);type.GetField("revealElements",f).SetValue(ui,new int[200]);var step=type.GetMethod("StepVisitTextReveal",f);count.SetValue(ui,0f);step.Invoke(ui,new object[]{.4f,false});float normal=(float)count.GetValue(ui);count.SetValue(ui,0f);step.Invoke(ui,new object[]{.4f,true});check(Mathf.Abs(normal-(float)count.GetValue(ui))<.001f,"Holding still speeds up reveal");check(normal>0&&normal<200,"Normal typewriter progression broken");step.Invoke(ui,new object[]{100f,true});check((float)count.GetValue(ui)==200,"Reveal overflow/cap broken");}finally{UnityEngine.Object.DestroyImmediate(go);}
  File.WriteAllText("D:/Temp/UDT3DialogueV94Evidence/logic_audit.json","{\"pass\":true,\"checks\":"+checks+"}");
 }
}
#endif
