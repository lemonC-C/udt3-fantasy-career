#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEngine;
using UDT3.DebugTools;
using UDT3.Runtime;
namespace UDT3.EditorTools
{
    internal static class Npc13Stage0LayoutAudit
    {
        internal static void CheckAll(HalfMonthPlanPlayTest ui)
        {
            GUIStyle body=Style(ui,"body"),button=Style(ui,"button");
            int lines=0,choices=0,minFont=20;
            foreach(var d in Npc13Stage0Audit.Definitions())
            {
                float pickerWidth=Mathf.Min(740,Screen.width-64);
                var pickerStyle=new GUIStyle(button){fontSize=16,wordWrap=true};
                Check(pickerStyle.CalcHeight(new GUIContent(d.SituationTitle),(pickerWidth-40)/2)<=90,"Situation title clips: "+d.SceneId);
                foreach(var n in d.Nodes)
                {
                    foreach(var line in n.Lines)
                    {
                        string text=DialogueTextTokenResolver.Resolve(line.Text,ui.LifeRunState);
                        var style=new GUIStyle(body){font=ui.Typography.StoryFont,fontSize=20,wordWrap=true};
                        float width=Screen.width-64-170,height=150-(line.SpeakerKind=="Narration"?22:44)-14;
                        // ResultLabel applies exactly this existing minimum-font fitting rule.
                        while(style.fontSize>11&&style.CalcHeight(new GUIContent(text),width)>height)style.fontSize--;
                        Check(style.CalcHeight(new GUIContent(text),width)<=height+1,"Source line clips: "+d.SceneId+" / "+n.NodeId);
                        minFont=Math.Min(minFont,style.fontSize);lines++;
                    }
                    if(n.Kind!="Choice")continue;
                    float cw=Mathf.Min(710,Screen.width-64)-32,rh=42;
                    var cs=new GUIStyle(button){font=ui.Typography.StoryFont,fontSize=19,wordWrap=true,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(18,18,8,8)};
                    foreach(var c in n.Choices){rh=Mathf.Max(rh,cs.CalcHeight(new GUIContent(c.Text),cw));choices++;}
                    Check(32+n.Choices.Count*(rh+8)+24<=Screen.height,"Choice panel escapes viewport: "+d.SceneId);
                }
            }
            Debug.Log("[UDT3] NPC13 STAGE0 LAYOUT AUDIT PASS | Viewport:"+Screen.width+"x"+Screen.height+" | AllSourceLines:"+lines+" | AllChoices:"+choices+" | MinimumFittedFont:"+minFont);
        }
        private static GUIStyle Style(HalfMonthPlanPlayTest ui,string name)=>(GUIStyle)typeof(HalfMonthPlanPlayTest).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
        private static void Check(bool value,string reason)=>RoutineDialogueAudit.Check(value,reason);
    }
}
#endif
