#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    // All card/scene/evidence IDs below are disposable test fixtures, never production content.
    public static class MemoryCardPersistenceAudit
    {
        public static void ExecuteCoreRegression()
        {
            RoutineDialogueAudit.RequireIsolated();
            string[] paths={"Assets/_UDT3/Data/CoreEvents/C01_Test.asset","Assets/_UDT3/Data/CoreEvents/C02_Test.asset",
                CoreEventCatalogBuilder.CatalogPath,"Assets/Scenes/Bootstrap.unity"};
            var bytes=new byte[paths.Length][];
            for(int i=0;i<paths.Length;i++)bytes[i]=File.ReadAllBytes(paths[i]);
            try
            {
                // Reuse the existing guarded legacy-control setup; never reinterpret the current 18-event catalog.
                typeof(CoreProductionAuditEntry).GetMethod("BindLegacyControlCatalog",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
                C02Phase7Audit.Execute();
                Debug.Log("[UDT3] MEMORY SAVE18 CORE REGRESSION PASS | CurrentC01:14 | CurrentC02:12 | Legacy:C01/C02 | ProductionInputs:RESTORED_IN_FINALLY");
            }
            finally
            {
                UnityEditor.AssetDatabase.SaveAssets();
                for(int i=0;i<paths.Length;i++)
                { File.WriteAllBytes(paths[i],bytes[i]); UnityEditor.AssetDatabase.ImportAsset(paths[i],UnityEditor.ImportAssetOptions.ForceUpdate); }
            }
        }
        private static int checks;
        private static void Check(bool okay, string message)
        { checks++; if (!okay) throw new InvalidOperationException(message); }
        private static RunState Fresh() => RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00");
        private static RunState Copy(RunState source) => JsonUtility.FromJson<RunState>(JsonUtility.ToJson(source));
        private static void Field(object target, string name, object value) => target.GetType()
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        private static MemoryCardContent Card(string id, int e=4, int i=1, int c=0) =>
            new MemoryCardContent(id, "검수용 기억", "제품 원고가 아닌 저장 검수용", "fixture", new[]{new MemoryCaptureRoute("fixture-route",new CombatVector(e,i,c))});
        private static void Capture(RunState run, string id, string scene)
        { Check(run.MemoryCards.TryCapture(Card(id),"fixture-route",scene,"fixture-evidence",out _) == MemoryCaptureResult.Captured,"Capture failed."); }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated(); checks=0;
            string directory = Path.Combine(Application.temporaryCachePath,"UDT3_MemorySave18",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                Check(RunState.CurrentSaveVersion==18,"Card ownership must be persisted in Save18.");
                var run=Fresh(); Check(run.TryUpgradeLegacyVersion() && run.MemoryCards.Entries.Count==0,"Fresh ownership was inferred.");
                string unrelated=JsonUtility.ToJson(run.PlayerState)+JsonUtility.ToJson(run.MemoryState)+
                    JsonUtility.ToJson(run.ActiveCoreEventState)+JsonUtility.ToJson(run.EventStates);
                Capture(run,"fixture-card","fixture-scene");
                var first=run.MemoryCards.Entries[0];
                string path=Path.Combine(directory,"slot.json");
                Check(RunStateFileStore.TrySave(run,path,out long written) && written>0,"Disk write failed.");
                Check(RunStateFileStore.TryLoad(path,out var restored,out _) && restored.SaveVersion==18,"Disk resume failed.");
                Check(!ReferenceEquals(first,restored.MemoryCards.Entries[0]) && JsonUtility.ToJson(run)==JsonUtility.ToJson(restored),"Actual disk round trip changed ownership.");
                for(int retry=0;retry<30;retry++)
                    Check(restored.MemoryCards.TryCapture(Card("fixture-card",1,1,3),"fixture-route","fixture-scene-new","fixture-new-evidence",out var owned)==MemoryCaptureResult.AlreadyOwned &&
                        owned.RouteId=="fixture-route" && owned.SceneOccurrenceId=="fixture-scene" && owned.CompletionEvidenceId=="fixture-evidence" && owned.Imprint.Execution==4,"Replay rewrote the first memory.");
                Check(restored.MemoryCards.TryCapture(Card("fixture-other"),"fixture-route","fixture-scene","fixture-evidence",out _)==MemoryCaptureResult.SceneAlreadyCaptured,"One scene gave two cards after reload.");
                Check(restored.MemoryCards.TryCapture(Card("fixture-other"),"unknown","fixture-scene-new","fixture-evidence",out _)==MemoryCaptureResult.UnknownRoute,"Unknown route was accepted.");
                Capture(restored,"fixture-other","fixture-scene-new");
                Check(unrelated==JsonUtility.ToJson(restored.PlayerState)+JsonUtility.ToJson(restored.MemoryState)+
                    JsonUtility.ToJson(restored.ActiveCoreEventState)+JsonUtility.ToJson(restored.EventStates),"Acquisition mutated unrelated state.");
                Check(RunStateFileStore.TrySave(restored,path,out _) && RunStateFileStore.TryLoad(path,out restored,out _) && restored.MemoryCards.Entries.Count==2,"Second durable acquisition failed.");
                var nextRun=Fresh(); Check(nextRun.MemoryCards.Entries.Count==0,"Another run inherited ownership.");
                var legacy=Copy(restored); Field(legacy,"saveVersion",17);
                string spoof=JsonUtility.ToJson(legacy);
                Check(!legacy.TryUpgradeLegacyVersion() && JsonUtility.ToJson(legacy)==spoof,"Save17 smuggled card history or was silently repaired.");
                foreach(int version in new[]{3,8,14,15,16,17})
                {
                    legacy=Fresh(); Field(legacy,"saveVersion",version); Field(legacy,"memoryCards",null);
                    string legacyPath=Path.Combine(directory,"legacy-"+version+".json");
                    string original=RoutineDialogueAudit.WithoutProperty(JsonUtility.ToJson(legacy),"memoryCards");
                    if(version<9) original=RoutineDialogueAudit.WithoutProperty(original,"routineDialogue");
                    File.WriteAllText(legacyPath,original);
                    Check(RunStateFileStore.TryLoad(legacyPath,out var upgraded,out _) && upgraded.SaveVersion==18 && upgraded.MemoryCards.Entries.Count==0,"Old empty schema failed or retroactively awarded cards: "+version);
                    string once=JsonUtility.ToJson(upgraded);
                    Check(upgraded.TryUpgradeLegacyVersion() && once==JsonUtility.ToJson(upgraded),"Migration repeated effects: "+version);
                    Check(File.ReadAllText(legacyPath)==original,"Read-only load rewrote the old file.");
                    Check(RunStateFileStore.TrySave(upgraded,legacyPath,out _) && RunStateFileStore.TryLoad(legacyPath,out var second,out _) && JsonUtility.ToJson(second)==once,"Upgraded save failed: "+version);
                    bool preserved=false; foreach(string old in Directory.GetFiles(Path.Combine(directory,"LegacySnapshots")))
                        if(Path.GetFileName(old).StartsWith("legacy-"+version+".json.v"+version+".") && File.ReadAllText(old)==original) preserved=true;
                    Check(preserved,"First upgrade write did not retain original legacy bytes: "+version);
                }
                // Restore validates stable IDs and stored Imprint without requiring today's card catalog.
                var unknown=Copy(restored); Field(unknown.MemoryCards.Entries[0],"cardId","fixture-no-current-definition");
                Check(unknown.TryUpgradeLegacyVersion(),"Historical ID was erased/rejected solely because current content is absent.");
                string withoutCards=RoutineDialogueAudit.WithoutProperty(JsonUtility.ToJson(restored),"memoryCards");
                Check(!RunStateJsonSerializer.TryDeserialize(withoutCards,out var missing) && missing==null,"Current disk schema without ownership was initialized silently.");
                foreach(string payload in new[]{"null","{}","{\"entries\":null}","{\"entries\":[null]}","{\"entries\":[{}]}"})
                {
                    string corruptJson=withoutCards.Substring(0,withoutCards.Length-1)+",\"memoryCards\":"+payload+"}";
                    Check(!RunStateJsonSerializer.TryDeserialize(corruptJson,out var corrupt) && corrupt==null,"Malformed raw disk ownership was silently initialized: "+payload);
                }
                string validJson=JsonUtility.ToJson(restored), recordJson=JsonUtility.ToJson(restored.MemoryCards.Entries[0]);
                foreach(string field in new[]{"cardId","routeId","sceneOccurrenceId","completionEvidenceId","imprint"})
                    Check(!RunStateJsonSerializer.TryDeserialize(validJson.Replace(recordJson,RoutineDialogueAudit.WithoutProperty(recordJson,field)),out _),"Missing raw acquisition field was inferred: "+field);
                string imprintJson=JsonUtility.ToJson(restored.MemoryCards.Entries[0].Imprint);
                foreach(string field in new[]{"execution","insight","connection"})
                    Check(!RunStateJsonSerializer.TryDeserialize(validJson.Replace(imprintJson,RoutineDialogueAudit.WithoutProperty(imprintJson,field)),out _),"Missing raw Imprint field was inferred: "+field);
                Check(!RunStateJsonSerializer.TryDeserialize(validJson.Replace("\"execution\":4","\"execution\":4.0"),out _),"Fractional raw Imprint was truncated into an integer.");
                Check(!RunStateJsonSerializer.TryDeserialize(validJson.Replace("\"execution\":4","\"execution\":4,\"execution\":4"),out _),"Duplicate raw Imprint field was accepted.");
                string collectionJson=JsonUtility.ToJson(restored.MemoryCards);
                Check(!RunStateJsonSerializer.TryDeserialize(withoutCards.Substring(0,withoutCards.Length-1)+",\"memoryCards\":"+collectionJson+",\"memoryCards\":"+collectionJson+"}",out _),"Duplicate ownership field was accepted.");
                var escaped=Copy(restored); Field(escaped.MemoryCards.Entries[0],"completionEvidenceId","fixture-evidence-\"memoryCards\":{\"entries\":null}");
                string escapedJson=JsonUtility.ToJson(escaped);
                Check(RunStateJsonSerializer.TryDeserialize(escapedJson,out var decoded) && decoded.TryUpgradeLegacyVersion() && JsonUtility.ToJson(decoded)==escapedJson,"Escaped string contents were mistaken for actual fields.");
                foreach(string patch in new[]{"{\"cardId\":\" \"}","{\"routeId\":\" bad \"}","{\"sceneOccurrenceId\":\"\"}","{\"completionEvidenceId\":null}",
                    "{\"imprint\":{\"execution\":1,\"insight\":1,\"connection\":1}}","{\"imprint\":{\"execution\":-1,\"insight\":3,\"connection\":3}}",
                    "{\"imprint\":{\"execution\":2147483647,\"insight\":2147483647,\"connection\":0}}"})
                {
                    var corrupt=Copy(restored); JsonUtility.FromJsonOverwrite(patch,corrupt.MemoryCards.Entries[0]);
                    string before=JsonUtility.ToJson(corrupt);
                    Check(!corrupt.TryUpgradeLegacyVersion() && JsonUtility.ToJson(corrupt)==before,"Bad ownership was accepted/repaired: "+patch);
                    Check(corrupt.MemoryCards.TryCapture(Card("fixture-new"),"fixture-route","fixture-new-scene","fixture-evidence",out _)==MemoryCaptureResult.InvalidRequest && JsonUtility.ToJson(corrupt)==before,"Malformed history allowed capture.");
                }
                foreach(int malformed in new[]{0,1,2,3,4})
                {
                    var corrupt=Copy(restored);
                    if(malformed==0) Field(corrupt,"memoryCards",null);
                    if(malformed==1) Field(corrupt.MemoryCards,"entries",null);
                    if(malformed==2) Field(corrupt.MemoryCards,"entries",new List<CapturedMemory>{null});
                    if(malformed==3) Field(corrupt.MemoryCards.Entries[1],"cardId",corrupt.MemoryCards.Entries[0].CardId);
                    if(malformed==4) Field(corrupt.MemoryCards.Entries[1],"sceneOccurrenceId",corrupt.MemoryCards.Entries[0].SceneOccurrenceId);
                    string before=JsonUtility.ToJson(corrupt);
                    Check(!corrupt.TryUpgradeLegacyVersion() && JsonUtility.ToJson(corrupt)==before,"Null/duplicate history was repaired.");
                    byte[] disk=File.ReadAllBytes(path);
                    using(var expected=new ExpectedSerializationError())
                        Check(!RunStateFileStore.TrySave(corrupt,path,out _) && expected.Count==1,"Invalid save did not fail closed.");
                    Check(Convert.ToBase64String(disk)==Convert.ToBase64String(File.ReadAllBytes(path)),"Failed serialization replaced the valid disk slot.");
                }
                for(int e=0;e<=5;e++)for(int i=0;i<=5-e;i++)
                {
                    var shape=Fresh(); Check(shape.MemoryCards.TryCapture(Card("shape",e,i,5-e-i),"fixture-route","shape-scene","shape-evidence",out _)==MemoryCaptureResult.Captured,"Valid shape failed.");
                    var copy=Copy(shape); Check(copy.TryUpgradeLegacyVersion() && copy.MemoryCards.Entries[0].Imprint.Execution==e && copy.MemoryCards.Entries[0].Imprint.Insight==i,"Imprint shape changed on restore.");
                }
                var list=(IList<CapturedMemory>)restored.MemoryCards.Entries;
                bool readOnly=false; try{list.Clear();}catch(NotSupportedException){readOnly=true;} Check(readOnly && list.Count==2,"Public ownership list is mutable.");
                Debug.Log("[UDT3] MEMORY CARD PERSISTENCE AUDIT PASS | Assertions:"+checks+" | SaveVersion:18 | ActualDiskResume:PASS | Legacy:3/8/14/15/16/17 | Shapes:21 | Replays:30 | SpoofAndCorruption:REJECTED | FirstImprint:FROZEN | UnrelatedState:UNCHANGED | ProductionGrant:NONE");
                MemoryCollectionAudit.Execute();
                TrainingMultiStatAudit.Execute();
                RoutineDialogueAudit.Execute();
                CombatStatConversionAudit.Execute();
                Debug.Log("[UDT3] MEMORY SAVE18 REGRESSION SUITE PASS");
            }
            finally { Debug.Log("[UDT3] Disposable memory audit evidence retained: "+directory); }
        }
        private sealed class ExpectedSerializationError : ILogHandler, IDisposable
        {
            private readonly ILogHandler previous=Debug.unityLogger.logHandler;
            public int Count { get; private set; }
            public ExpectedSerializationError(){Debug.unityLogger.logHandler=this;}
            public void LogFormat(LogType type, UnityEngine.Object context, string format, params object[] args)
            {
                string message=string.Format(format,args);
                if(type==LogType.Error && message=="[UDT3] RunState JSON Serialize 실패 | 기억 카드 저장 이력이 유효하지 않습니다.")
                {Count++;previous.LogFormat(LogType.Log,context,"[UDT3] EXPECTED INVALID-SAVE REJECTION: {0}",message);}
                else previous.LogFormat(type,context,format,args);
            }
            public void LogException(Exception e,UnityEngine.Object c)=>previous.LogException(e,c);
            public void Dispose(){Debug.unityLogger.logHandler=previous;}
        }
    }
}
#endif
