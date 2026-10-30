#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class BirthdayCinematicBatchAudit
    {
        public const string Review="D:/unity/project/UDT3/Review/birthday_cinematic_20261030";
        [Serializable] private sealed class Receipt
        {
            public string status,failure;public int rewardAssertions,planPreviewAssertions,timingAssertions;
            public bool birthdaySpriteImported,springSpriteImported,ownerSaveAccess;
        }
        public static void Execute()
        {
            Directory.CreateDirectory(Review);var report=new Receipt();int exit=1;
            try
            {
                if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                    throw new InvalidOperationException("Isolated audit clone required");
                var media=EventBackgroundCatalog.Load();
                if(media==null || media.birthday==null || media.springFestival==null || media.birthday==media.springFestival)
                    throw new InvalidOperationException("Distinct birthday and festival sprites must import successfully");
                report.birthdaySpriteImported=EventBackgroundCatalog.BirthdayOr(null)==media.birthday;
                report.springSpriteImported=EventBackgroundCatalog.SpringFestivalOr(null)==media.springFestival;
                report.timingAssertions=BirthdayCinematicTimingAudit.Run();
                DialogueReaderRegressionAudit.Execute();
                DialogueLogV122Audit.Execute();
                BirthdayDialogueCatalogAudit.Execute();
                BirthdayIntegrationAudit.ReservedWorkEnvelopeAudit=state=>BirthdayRewardPipelineAudit.AuditReservedWorkEnvelope(state);
                BirthdayIntegrationAudit.PaidUnconsumedWorkEnvelopeAudit=state=>BirthdayRewardPipelineAudit.AuditPaidUnconsumedWorkEnvelope(state);
                BirthdayIntegrationAudit.Execute();
                report.rewardAssertions=BirthdayRewardPipelineAudit.Run();
                var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
                var resources=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
                report.planPreviewAssertions=BirthdayPlanPreviewAudit.Run(catalog,resources);
                report.status="PASS";exit=0;
            }
            catch(Exception error){report.status="FAIL";report.failure=error.ToString();Debug.LogException(error);}
            finally
            {
                BirthdayIntegrationAudit.ReservedWorkEnvelopeAudit=null;
                BirthdayIntegrationAudit.PaidUnconsumedWorkEnvelopeAudit=null;
                File.WriteAllText(Review+"/batch-audit.json",JsonUtility.ToJson(report,true));EditorApplication.Exit(exit);
            }
        }
    }
}
#endif
