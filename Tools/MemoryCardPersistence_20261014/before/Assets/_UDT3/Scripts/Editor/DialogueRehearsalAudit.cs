#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class DialogueRehearsalAudit
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            var catalog=DialogueRehearsalCatalog.Parse(Resources.Load<TextAsset>("DialogueRehearsal/GaiusCatalog").text);
            string sourceRoot=Argument("-gaiusSourceRoot");
            Check(Directory.Exists(sourceRoot),"Source folder is required for verbatim audit.");
            var files=new Dictionary<string,string[]>();
            foreach(var source in catalog.sources)
            {
                string path=Path.Combine(sourceRoot,source.file);
                using(var sha=SHA256.Create())Check(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","").ToLowerInvariant()==source.sha256,"Source hash mismatch.");
                files.Add(source.file,File.ReadAllLines(path));
            }
            Check(catalog.scenes.Length==43,"Expected 43 manuscript containers.");
            int takes=0,routes=0,steps=0;
            var usedIds=new HashSet<string>();
            foreach(var scene in catalog.scenes)
            {
                Check(!scene.productionReady,"Unresolved content must not auto-start in life play.");
                usedIds.Add(scene.sceneId);
                foreach(var take in scene.takes)
                {
                    takes++;
                    foreach(var node in take.nodes)
                    {
                        usedIds.Add(node.id);
                        foreach(var line in node.lines)
                        {
                            Check(files[line.sourceFile][line.sourceLine-1].Contains(line.text),"Text is not in its source line.");
                            Check(!line.text.StartsWith("[실제"),"Unresolved editorial insertion leaked into dialogue.");
                            if(!string.IsNullOrEmpty(line.partId))usedIds.Add(line.partId);
                        }
                        foreach(var option in node.choices)
                        {
                            usedIds.Add(option.id);
                            Check(option.reviewControl || files[option.sourceFile][option.sourceLine-1].Contains(option.text),"Choice differs from source.");
                            Check(string.IsNullOrEmpty(option.preview) || files[option.sourceFile][option.sourceLine-1].Contains(option.preview),"Consequence preview differs from source.");
                        }
                    }
                    var pending=new Queue<List<string>>();pending.Enqueue(new List<string>());
                    while(pending.Count>0)
                    {
                        var prefix=pending.Dequeue();var playback=new DialogueGraphPlayback(take);int choiceIndex=0,guard=0;
                        while(!playback.Complete)
                        {
                            Check(++guard<500,"Graph did not terminate.");
                            string node=playback.NodeId;int line=playback.LineIndex;
                            if(playback.Node.choices.Length>0)
                            {
                                Check(!playback.Advance(node,line),"Decision bypass accepted.");
                                Check(!playback.Choose(node,"INVALID"),"Unknown choice accepted.");
                                if(choiceIndex==prefix.Count)
                                {
                                    foreach(var option in playback.Node.choices){var next=new List<string>(prefix){option.id};pending.Enqueue(next);}
                                    break;
                                }
                                string selected=prefix[choiceIndex++];
                                Check(playback.Choose(node,selected),"Valid branch rejected.");
                                Check(!playback.Choose(node,selected),"Stale decision accepted.");
                            }
                            else
                            {
                                Check(!playback.Advance("STALE",line),"Stale line accepted.");
                                Check(string.IsNullOrEmpty(playback.Line.whenChoiceId)||Contains(playback.Decisions,playback.Line.whenChoiceId),"Unselected outcome displayed.");
                                Check(playback.Advance(node,line),"Valid line advance rejected.");steps++;
                                Check(!playback.Advance(node,line),"Repeated old line advance accepted.");
                            }
                        }
                        if(playback.Complete)
                        {
                            routes++;Check(choiceIndex==prefix.Count,"Unused decisions in path.");
                            Check(!playback.Advance(playback.NodeId,playback.LineIndex),"Completed graph advanced twice.");
                            Check(playback.Decisions.Count==prefix.Count,"Multiple choices were lost.");
                        }
                    }
                }
            }
            Check(takes==73&&usedIds.Count==322,"Catalog scope changed unexpectedly.");
            // Explicit malformed graph regression: missing target and cyclic content must fail.
            var bad=JsonUtility.FromJson<DialogueTake>(JsonUtility.ToJson(catalog.scenes[0].takes[0]));
            bad.nodes[0].nextNodeId="MISSING";Reject(bad);
            bad=JsonUtility.FromJson<DialogueTake>(JsonUtility.ToJson(catalog.scenes[0].takes[0]));
            bad.nodes[0].nextNodeId=bad.nodes[0].id;Reject(bad);
            Check(RunState.CurrentSaveVersion == 17,"Rehearsal must not change SaveVersion.");
            RoutineDialogueAudit.Execute();
            // Batch Unity starts with an untitled empty scene. Only the already
            // verified isolated audit may replace it; the Owner editor is never touched.
            if (Application.isBatchMode && string.IsNullOrEmpty(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path))
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(HalfMonthPlanPlayTestMenu.ScenePath);
            DialogueRehearsalSceneBuilder.EnsureScene();
            Debug.Log("[UDT3] GAIUS CATALOG AUDIT PASS | Scenes:43 | Takes:"+takes+" | Routes:"+routes+" | TraversedLines:"+steps+" | ApprovedIDs:"+usedIds.Count+" | Source:VERBATIM | SaveVersion:17 | NoEffects:BY_CONSTRUCTION");
        }
        private static void Reject(DialogueTake take)
        {bool rejected=false;try{take.Validate();}catch(ArgumentException){rejected=true;}Check(rejected,"Malformed graph accepted.");}
        private static bool Contains(IReadOnlyList<string> values,string value){foreach(var v in values)if(v==value)return true;return false;}
        internal static string Argument(string name){var args=Environment.GetCommandLineArgs();for(int i=0;i+1<args.Length;i++)if(args[i]==name)return args[i+1];return "";}
        internal static void Check(bool valid,string message){if(!valid)throw new InvalidOperationException(message);}
    }
}
#endif
