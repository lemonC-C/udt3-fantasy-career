#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>One synchronous isolated batch launch; no Play entry or editor exit callbacks.</summary>
    public static class LifeCompletionCompositeAudit
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            Check(!EditorApplication.isPlayingOrWillChangePlaymode, "Composite foundation requires Edit Mode.");
            string original=RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath());
            int passed=0;
            string current="initialization";
            double start=EditorApplication.timeSinceStartup;
            void Run(string name,Action audit)
            {
                current=name;
                Debug.Log("[UDT3] LIFE COMPOSITE UNIT START | "+name);
                audit();
                passed++;
                Debug.Log("[UDT3] LIFE COMPOSITE UNIT PASS | "+name);
            }
            try
            {
                Run("Learning and landscape rules",LifeCompletionAudit.Execute);
                Run("Purchase transactions and Save13 migration",VisitPurchaseAudit.Execute);
                Run("Final purchase and Core resource handoff",VisitPurchaseBoundaryAudit.Execute);
                Run("Stage1 Micro and approved higher-stage gates",Stage1MicroAudit.Execute);

                // This existing wrapper already includes settlement, growth, catalog, plan,
                // calendar, persistence, resource policy and the existing C01/C02 regression.
                // Do not call those nested suites again. C02 uses the disposable default save;
                // preserve its pre-run main/tmp/bak state around the entire wrapper.
                Run("Existing Core and life regression chain",RunExistingCoreLifeRegression);

                // Automatic selection already invokes VisitAbsenceAudit and RoutineVisitFactsAudit.
                Run("NPC automatic selection, absence and saved facts",NpcAutomaticAudit.Execute);
                Run("Stage1 exact-stage routines",Stage1RoutineAudit.Execute);
                Run("Stage1 entry and legacy cursors",Stage1EntryAudit.Execute);
                Run("First-choice memory and provenance",Stage1MemoryAudit.Execute);
                Run("Work preludes and legacy absence/cursor saves",VisitPreludeAudit.Execute);
                Run("Thirteen first visits and completion evidence",NpcFirstVisitAudit.Execute);

                Check(passed==11,"Composite unit count changed.");
                Check(original==RoutineDialogueAudit.Fingerprint(RunStateFileStore.GetDebugSavePath()),
                    "Composite changed the isolated default save.");
                Debug.Log("[UDT3] LIFE COMPLETION COMPOSITE AUDIT PASS | Units:"+passed+
                    " | Sequential:PASS | ExistingCoreAndLifeChain:ONCE | DefaultSave:RESTORED"+
                    " | SaveVersion:"+RunState.CurrentSaveVersion+" | ElapsedSeconds:"+
                    (EditorApplication.timeSinceStartup-start).ToString("F2",System.Globalization.CultureInfo.InvariantCulture));
            }
            catch(Exception exception)
            {
                Debug.LogError("[UDT3] LIFE COMPLETION COMPOSITE AUDIT FAIL | Unit:"+current+
                    " | Passed:"+passed+" | "+exception.Message);
                throw;
            }
        }

        private static void RunExistingCoreLifeRegression()
        {
            string path=RunStateFileStore.GetDebugSavePath();
            var files=new[]{new SavedFile(path),new SavedFile(path+".tmp"),new SavedFile(path+".bak")};
            string original=RoutineDialogueAudit.Fingerprint(path);
            try { LifePresentationPlayModeAudit.ExecuteFoundationWithRegression(); }
            finally { foreach(var file in files)file.Restore(); }
            Check(original==RoutineDialogueAudit.Fingerprint(path),"Core wrapper did not restore original isolated save bytes/timestamps.");
        }

        private sealed class SavedFile
        {
            private readonly string path;
            private readonly bool exists;
            private readonly byte[] bytes;
            private readonly DateTime written;
            public SavedFile(string file)
            {
                path=file;
                Check(!Directory.Exists(path),"Unexpected directory at the isolated save path.");
                exists=File.Exists(path);
                if(exists){bytes=File.ReadAllBytes(path);written=File.GetLastWriteTimeUtc(path);}
            }
            public void Restore()
            {
                if(!exists){if(File.Exists(path))File.Delete(path);return;}
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(path,bytes);File.SetLastWriteTimeUtc(path,written);
            }
        }
        private static void Check(bool okay,string reason)=>RoutineDialogueAudit.Check(okay,reason);
    }
}
#endif
