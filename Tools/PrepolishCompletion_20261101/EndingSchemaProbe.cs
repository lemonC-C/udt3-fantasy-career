#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    public static class EndingSchemaProbe
    {
        [Serializable] sealed class R{public bool serialized,restored,originalPayload,rawPayload,rawValid;public string original,raw,reason;}
        public static void Execute()
        {
            int exit=1;
            try
            {
                if(!Application.isBatchMode||Application.companyName!="UDT3_AutomatedAudit")throw new InvalidOperationException("Owned clone");
                var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00",PlayerState.CreateLifeInitialState(0));
                if(!run.TryInitializeProgressionProfile(ProgressionProfiles.Current))throw new InvalidOperationException("Bind fresh current");
                var r=new R();r.original=JsonUtility.ToJson(run.EndingProgress);r.originalPayload=run.EndingProgress.HasPayload;
                r.serialized=RunStateJsonSerializer.TrySerialize(run,out var json,true);
                var copy=JsonUtility.FromJson<RunState>(json);r.raw=JsonUtility.ToJson(copy.EndingProgress);r.rawPayload=copy.EndingProgress.HasPayload;
                r.rawValid=EndingSaveEnvelope.ValidateRaw(json,copy,out r.reason);r.restored=RunStateJsonSerializer.TryDeserialize(json,out _);
                File.WriteAllText("D:/unity/project/UDT3/Review/prepolish_completion_20261101/ending-schema-probe.json",JsonUtility.ToJson(r,true));exit=0;
            }
            finally{EditorApplication.Exit(exit);}
        }
    }
}
#endif
