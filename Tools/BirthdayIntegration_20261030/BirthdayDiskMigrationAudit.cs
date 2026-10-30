#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UDT3.Runtime;
using UDT3.State;
namespace UDT3.EditorTools
{
    public static class BirthdayDiskMigrationAudit
    {
        [Serializable] private sealed class Receipt { public string status,failure;public bool oldBytesPreserved,newVersionLoaded,ownerSaveAccess; }
        public static void Execute()
        {
            var proof=new Receipt();int exit=1;
            try
            {
                if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
                    throw new InvalidOperationException("Isolated migration fixture required.");
                var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
                if(!RunStateJsonSerializer.TrySerialize(run,out string current))throw new InvalidOperationException("Fresh fixture serialization failed.");
                string old=current.Replace("\"birthdayProgress\":"+JsonUtility.ToJson(run.Birthdays)+",","")
                    .Replace("\"saveVersion\":24","\"saveVersion\":23");
                if(old==current || old.Contains("\"birthdayProgress\""))throw new InvalidOperationException("Legacy fixture extraction failed.");
                string directory="D:/Temp/UDT3BirthdayMigration_20261030/"+Guid.NewGuid().ToString("N");
                Directory.CreateDirectory(directory);string path=directory+"/synthetic_legacy23.json";
                byte[] original=new UTF8Encoding(false).GetBytes(old);File.WriteAllBytes(path,original);
                if(!RunStateFileStore.TryLoad(path,out var loaded,out _) || loaded.SaveVersion!=24 ||
                    loaded.Birthdays.EligibleFromHalfMonthOffset!=1 || !RunStateFileStore.TrySave(loaded,path,out _))
                    throw new InvalidOperationException("Legacy load/write failed.");
                var snapshot=Directory.GetFiles(directory+"/LegacySnapshots","*.v23.*.json");
                proof.oldBytesPreserved=snapshot.Length==1&&File.ReadAllBytes(snapshot[0]).SequenceEqual(original);
                proof.newVersionLoaded=RunStateFileStore.TryLoad(path,out var restored,out _)&&restored.SaveVersion==24&&
                    restored.Birthdays.EligibleFromHalfMonthOffset==1&&restored.Birthdays.Occurrences.Count==0;
                if(!proof.oldBytesPreserved||!proof.newVersionLoaded)throw new InvalidOperationException("Legacy bytes/new envelope mismatch.");
                if(!RunStateFileStore.TrySave(restored,path,out _) || Directory.GetFiles(directory+"/LegacySnapshots","*.v23.*.json").Length!=1)
                    throw new InvalidOperationException("Repeated saving changed the immutable backup.");
                proof.status="PASS";exit=0;
            }
            catch(Exception error){proof.status="FAIL";proof.failure=error.ToString();Debug.LogException(error);}
            finally
            {
                File.WriteAllText("D:/unity/project/UDT3/Review/birthday_integration_20261030/disk-migration.json",JsonUtility.ToJson(proof,true));
                EditorApplication.Exit(exit);
            }
        }
    }
}
#endif
