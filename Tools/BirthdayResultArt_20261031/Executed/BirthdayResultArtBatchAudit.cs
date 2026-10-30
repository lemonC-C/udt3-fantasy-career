#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class BirthdayResultArtBatchAudit
    {
        const string Review="D:/unity/project/UDT3/Review/birthday_result_art_20261031";
        [Serializable] sealed class Receipt {public string status,failure,artPath;public int width,height;public bool separateArt,ownerSaveAccess;}
        public static void Execute()
        {
            var result=new Receipt();int code=1;
            try
            {
                if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new InvalidOperationException("Isolated clone required");
                var catalog=EventBackgroundCatalog.Load();var art=EventBackgroundCatalog.BirthdayResultOr(null);
                if(art==null || art!=catalog.birthdayResult || art==catalog.birthday || art==catalog.springFestival)throw new InvalidOperationException("Separate birthday result Sprite must be imported and bound");
                result.artPath=AssetDatabase.GetAssetPath(art);
                if(result.artPath!="Assets/_UDT3/Resources/ActivityIllustrations/Anonymous/ART_BIRTHDAY_CELEBRATION_v1.png")throw new InvalidOperationException("Wrong result asset");
                if(EventBackgroundCatalog.BirthdayOr(null)!=catalog.birthday)throw new InvalidOperationException("Dialogue background must retain its existing art");
                result.width=art.texture.width;result.height=art.texture.height;result.separateArt=true;result.status="PASS";code=0;
            }
            catch(Exception error){result.status="FAIL";result.failure=error.ToString();Debug.LogException(error);}
            finally{Directory.CreateDirectory(Review);File.WriteAllText(Review+"/batch-audit.json",JsonUtility.ToJson(result,true));EditorApplication.Exit(code);}
        }
    }
}
#endif
