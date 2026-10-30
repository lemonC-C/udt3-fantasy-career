#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UDT3.EditorTools
{
    public static class BaruchRevisitV23Runner
    {
        [Serializable] sealed class Receipt
        {
            public bool passed;
            public string utc, company, product, persistent, reportPath, exception;
        }
        public static void Execute()
        {
            var result=new Receipt();
            try
            {
                if(!Application.isBatchMode || EditorApplication.isPlaying ||
                   Application.dataPath.Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets" ||
                   Application.companyName!="UDT3_AutomatedAudit" ||
                   Application.productName!="BaruchRevisitV2320261021")
                    throw new InvalidOperationException("Only the dedicated owned clone and QA identity are allowed.");
                result.passed=BaruchRevisitV23Audit.Run();
                result.reportPath=BaruchRevisitV23Audit.LastReportPath;
            }
            catch(Exception error)
            {
                result.exception=error.ToString();
                Debug.LogException(error);
            }
            finally
            {
                result.utc=DateTime.UtcNow.ToString("o");
                result.company=Application.companyName;
                result.product=Application.productName;
                result.persistent=Application.persistentDataPath;
                const string output="N:/개인/0게임개발/UDT3/output/baruch_revisit_v23_20261021/validation/batch_runner_result.json";
                Directory.CreateDirectory(Path.GetDirectoryName(output));
                File.WriteAllText(output,JsonUtility.ToJson(result,true),new System.Text.UTF8Encoding(false));
                EditorApplication.Exit(result.passed?0:1);
            }
        }
    }
}
#endif
