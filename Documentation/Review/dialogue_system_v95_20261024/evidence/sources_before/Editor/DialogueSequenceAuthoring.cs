using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools {
    public static class DialogueSequenceAuthoring {
        public static string Target(UnityEngine.Object source,string path,out string speaker,out string npc,out bool spoken) {
            speaker=npc="";spoken=false;
            if(source is UDT3.Core.CoreEventDefinition core){
                var match=Regex.Match(path,@"^(dialoguePresentationBlocks\.Array\.data\[\d+\])\.(variants\.Array\.data\[\d+\])\.lines\.Array\.data\[(\d+)\]\.text$");
                if(!match.Success)return null;
                var so=new SerializedObject(core);string block=match.Groups[1].Value;string variant=block+"."+match.Groups[2].Value;string line=path.Substring(0,path.Length-5);
                speaker=so.FindProperty(line+".speakerLabel").stringValue;npc=so.FindProperty(line+".speakerId.value").stringValue;
                string role=so.FindProperty(line+".displayRole").stringValue;
                spoken=role=="NPC_DIALOGUE"||role=="PLAYER_DIALOGUE"||role=="SPOKEN_DIALOGUE"||(string.IsNullOrEmpty(role)&&!string.IsNullOrEmpty(npc));
                var indices=Regex.Matches(path,@"data\[(\d+)\]");
                var selectedBlock=core.DialoguePresentationBlocks[int.Parse(indices[0].Groups[1].Value)];
                var selectedVariant=selectedBlock.Variants[int.Parse(indices[1].Groups[1].Value)];
                return DialogueSequenceIdentity.ForCore(core,selectedBlock,selectedVariant,int.Parse(match.Groups[3].Value));
            }
            if(!(source is TextAsset))return null;
            var values=DialogueManuscriptIO.Parse(File.ReadAllText(AssetDatabase.GetAssetPath(source))).ToDictionary(t=>t.path,t=>t.value);
            string Get(string key)=>values.TryGetValue(key,out string result)?result:"";
            var m=Regex.Match(path,@"^/nodes\[(\d+)\]/(conditionalOpening/)?lines\[(\d+)\]/text$");
            if(m.Success && values.ContainsKey("/sceneId")){
                string parent=path.Substring(0,path.Length-5);speaker=Get(parent+"/speakerLabel");npc=Get(parent+"/speakerId");spoken=Get(parent+"/speakerKind")=="Dialogue";
                return "routine:"+Get("/sceneId")+":"+Get("/nodes["+m.Groups[1].Value+"]/nodeId")+":"+(m.Groups[2].Success?"opening:":"lines:")+m.Groups[3].Value;
            }
            m=Regex.Match(path,@"^/lines\[(\d+)\]/text$");
            if(m.Success && (values.ContainsKey("/preludeId")||values.ContainsKey("/greetingId"))){
                string parent=path.Substring(0,path.Length-5);speaker=Get(parent+"/speakerLabel");npc=Get(parent+"/speakerId");spoken=Get(parent+"/speakerKind")=="Dialogue";
                return values.ContainsKey("/preludeId")?"prelude:"+Get("/preludeId")+":"+m.Groups[1].Value:"greeting:"+Get("/greetingId")+":"+m.Groups[1].Value;
            }
            m=Regex.Match(path,@"^/nodes\[(\d+)\]/lines\[(\d+)\]$");
            if(m.Success && AssetDatabase.GetAssetPath(source).Contains("/FlowOnboarding/")) {
                string raw=Get(path);int split=raw.IndexOf(" | ",StringComparison.Ordinal);speaker=split<0?"":raw.Substring(0,split);
                if(split<0){if(raw.StartsWith("이드로 “"))speaker="이드로";else if(raw.StartsWith("나 “"))speaker="나";}
                spoken=speaker!=""&&speaker!="연출"&&speaker!="안내";npc=speaker=="이드로"?"NPC_CHIEF":speaker=="나"?"PLAYER":"";
                return "chief:"+Get("/nodes["+m.Groups[1].Value+"]/id")+":"+m.Groups[2].Value;
            }
            return null;
        }
        public static void Open(UnityEngine.Object source,string path,string original) {
            string key=Target(source,path,out string speaker,out string npc,out bool spoken);if(key==null)return;
            DialogueSequenceManuscript.Reload();var asset=DialogueSequenceManuscript.Find(key,null);
            if(asset==null){
                asset=ScriptableObject.CreateInstance<DialogueSequenceManuscript>();asset.targetKey=key;asset.sourceText=original;asset.letterboxHeight=0;
                var prologue=Resources.Load<PrologueManuscript>("Prologue/ReturnDayContent");asset.font=prologue?.font;asset.portraits=prologue?.portraits;asset.backgrounds=new Sprite[1];
                string text=original;if(key.StartsWith("chief:")){int split=text.IndexOf(" | ",StringComparison.Ordinal);if(split>=0)text=text.Substring(split+3);}
                if(key.StartsWith("chief:")&&spoken&&text.StartsWith(speaker+" “"))text=text.Substring(speaker.Length+2).TrimEnd('”');
                asset.pages=new[]{new PrologueScreenView.Page{section=1,background=0,text=text,speaker=spoken?speaker:"",npcId=npc,dialogue=spoken}};
                using(var hash=SHA256.Create()){
                    string name=BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(key))).Replace("-","").Substring(0,24);
                    string dir="Assets/_UDT3/Resources/DialogueSequences";Directory.CreateDirectory(dir);AssetDatabase.Refresh();
                    AssetDatabase.CreateAsset(asset,dir+"/Dialogue_"+name+".asset");AssetDatabase.SaveAssets();
                }
                DialogueSequenceManuscript.Reload();
            }
            Selection.activeObject=asset;EditorGUIUtility.PingObject(asset);
        }
    }
}
