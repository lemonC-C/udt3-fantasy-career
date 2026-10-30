#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace UDT3.EditorTools
{
    public static class BirthdayBatchAudit
    {
        [Serializable] private sealed class Receipt { public string status,failure; public int rewardPipelineAssertions; }
        public static void Execute()
        {
            var report=new Receipt();int exit=1;
            try
            {
                if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                    throw new InvalidOperationException("Isolated birthday audit project required.");
                BirthdayDialogueCatalogAudit.Execute();
                BirthdayIntegrationAudit.ReservedWorkEnvelopeAudit = state => BirthdayRewardPipelineAudit.AuditReservedWorkEnvelope(state);
                BirthdayIntegrationAudit.PaidUnconsumedWorkEnvelopeAudit = state => BirthdayRewardPipelineAudit.AuditPaidUnconsumedWorkEnvelope(state);
                BirthdayIntegrationAudit.Execute();
                BirthdayIntegrationAudit.ReservedWorkEnvelopeAudit = null;
                BirthdayIntegrationAudit.PaidUnconsumedWorkEnvelopeAudit = null;
                report.rewardPipelineAssertions=BirthdayRewardPipelineAudit.Run();
                report.status="PASS";exit=0;
            }
            catch(Exception error){report.status="FAIL";report.failure=error.ToString();Debug.LogException(error);}
            finally
            {
                var folder="D:/unity/project/UDT3/Review/birthday_integration_20261030";Directory.CreateDirectory(folder);
                File.WriteAllText(folder+"/batch-audit.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);
            }
        }
    }
}
#endif
