#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;

public static class WindowsV114Build
{
    const string Evidence="D:/unity/project/UDT3/Review/anonymous_activity_art_v114_20261026/";
    [Serializable]class ArtRow { public string activityId,title,modeId,assetPath,stagePath; }
    [Serializable]class ArtManifest { public int count;public List<ArtRow> entries; }
    [Serializable]class Receipt { public string status,output;public int errors,warnings; }
    static void Guard()
    {
        if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
            throw new Exception("Owned clone and batch mode required.");
    }
    public static void Preview()
    {
        try
        {
            Guard();
            var manifest=JsonUtility.FromJson<ArtManifest>(File.ReadAllText(Evidence+"asset_manifest.json"));
            if(manifest.count!=29 || manifest.entries.Count!=29)throw new Exception("Expected 29 illustrations.");
            foreach(var row in manifest.entries)
            {
                var importer=AssetImporter.GetAtPath(row.assetPath) as TextureImporter;
                if(importer==null)throw new Exception("Missing TextureImporter: "+row.assetPath);
                importer.textureType=TextureImporterType.Default;
                importer.textureShape=TextureImporterShape.Texture2D;
                importer.sRGBTexture=true;
                importer.alphaSource=TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency=true;
                importer.mipmapEnabled=false;
                importer.isReadable=false;
                importer.npotScale=TextureImporterNPOTScale.None;
                importer.filterMode=FilterMode.Bilinear;
                importer.wrapMode=TextureWrapMode.Clamp;
                importer.maxTextureSize=1024;
                importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.anisoLevel=1;
                importer.SaveAndReimport();
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            AuditRuntime(manifest);
            ExportContactSheet(manifest);
            File.WriteAllText(Evidence+"preview_pass.txt","PASS | 29 imported RGBA illustrations, 41 activity bindings, lazy cache, safe disposal, dimensions/filtering and contact sheet.");
            EditorApplication.Exit(0);
        }
        catch(Exception ex){File.WriteAllText(Evidence+"preview_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    static void AuditRuntime(ArtManifest manifest)
    {
        var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        catalog.Validate();
        string before=EditorJsonUtility.ToJson(catalog);
        var media=new ActivityIllustrationMedia();
        var distinct=new HashSet<Texture2D>();
        int bindings=0;
        Texture2D first=null;
        foreach(var card in catalog.Cards)
        {
            if(card.ModeId.Value!="TRAIN_SELF" && card.ModeId.Value!="WORK" && card.ModeId.Value!="LEARN" && card.ModeId.Value!="REST_HOME" && card.ModeId.Value!="VISIT")continue;
            var texture=media.ForActivity(card.ActivityId.Value);
            if(texture==null)
            {
                string resourcePath=ActivityIllustrationMedia.ResourcePathFor(card.ActivityId.Value);
                var direct=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_UDT3/Resources/"+resourcePath+".png");
                var raw=Resources.Load(resourcePath);
                throw new Exception("Missing illustration binding: "+card.ActivityId.Value+" | Resource:"+resourcePath+" | AssetDatabase:"+(direct==null?"null":direct.name+" "+direct.width+"x"+direct.height)+" | RawResource:"+(raw==null?"null":raw.GetType().FullName));
            }
            if(!ReferenceEquals(texture,media.ForActivity(card.ActivityId.Value)))throw new Exception("Illustration cache changed.");
            if(texture.width>1024 || texture.height>1024 || Mathf.Abs(texture.width/(float)texture.height-16f/9f)>.04f)
                throw new Exception("Illustration dimensions do not fit 16:9 panel: "+card.ActivityId.Value);
            if(texture.filterMode!=FilterMode.Bilinear || texture.wrapMode!=TextureWrapMode.Clamp || texture.mipmapCount!=1)
                throw new Exception("Unexpected illustration display settings: "+card.ActivityId.Value);
            distinct.Add(texture);bindings++;if(first==null)first=texture;
        }
        if(bindings!=41 || distinct.Count!=29)throw new Exception("Expected 41 bindings / 29 illustrations.");
        if(media.ForActivity(null)!=null || media.ForActivity(" ")!=null || media.ForActivity("ACT_AUDIT_MISSING")!=null)
            throw new Exception("Missing art must allow the existing silhouette fallback.");
        media.Dispose();
        if(first==null)throw new Exception("Disposal destroyed a shared imported texture.");
        bool rejected=false;
        try{media.ForActivity("ACT_REST_HOME");}catch(ObjectDisposedException){rejected=true;}
        if(!rejected)throw new Exception("Disposed illustration cache was reused.");
        using(var again=new ActivityIllustrationMedia())
            if(again.ForActivity("ACT_REST_HOME")==null)throw new Exception("Reopening presentation lost imported resources.");
        if(EditorJsonUtility.ToJson(catalog)!=before)throw new Exception("Loading illustrations changed gameplay data.");
        File.WriteAllText(Evidence+"illustration_audit.txt","PASS | Imported illustrations:29 | Activity bindings:41 | 16:9 | Max1024 | Bilinear | Clamp | No mipmaps | Stable cache | Safe shared-resource disposal | Missing-art fallback | Catalog writes:NONE");
    }
    static void ExportContactSheet(ArtManifest manifest)
    {
        const int columns=3,w=320,h=180,gap=12;
        int rows=(manifest.entries.Count+columns-1)/columns;
        int width=columns*w+(columns+1)*gap,height=rows*h+(rows+1)*gap;
        var pixels=new Color32[width*height];for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32(255,255,255,255);
        for(int i=0;i<manifest.entries.Count;i++)
        {
            var row=manifest.entries[i];var source=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try
            {
                if(!source.LoadImage(File.ReadAllBytes(row.stagePath)))throw new Exception("Cannot decode artwork: "+row.activityId);
                var data=source.GetPixels32();
                int left=gap+i%columns*(w+gap),bottom=height-gap-(i/columns+1)*h-i/columns*gap;
                for(int y=0;y<h;y++)for(int x=0;x<w;x++)
                {
                    int sx=Mathf.Min(source.width-1,(int)((x+.5f)*source.width/w));
                    int sy=Mathf.Min(source.height-1,(int)((y+.5f)*source.height/h));
                    Color32 color=data[sy*source.width+sx];float a=color.a/255f;
                    pixels[(bottom+y)*width+left+x]=new Color32((byte)Mathf.RoundToInt(Mathf.Lerp(255,color.r,a)),(byte)Mathf.RoundToInt(Mathf.Lerp(255,color.g,a)),(byte)Mathf.RoundToInt(Mathf.Lerp(255,color.b,a)),255);
                }
            }
            finally{UnityEngine.Object.DestroyImmediate(source);}
        }
        var sheet=new Texture2D(width,height,TextureFormat.RGBA32,false);
        try{sheet.SetPixels32(pixels);sheet.Apply();File.WriteAllBytes(Evidence+"illustration_contact_sheet.png",sheet.EncodeToPNG());}
        finally{UnityEngine.Object.DestroyImmediate(sheet);}
    }
    public static void Release()
    {
        try
        {
            Guard();
            if(!File.Exists(Evidence+"preview_pass.txt"))throw new Exception("Inspect imported illustration preview before release.");
            PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3_Demo_RC5";
            PlayerSettings.bundleVersion="0.1.0-demo.rc5";PlayerSettings.runInBackground=false;
            EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
            const string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC5_v114/UDT3Demo_RC5.exe";
            if(Directory.Exists(Path.GetDirectoryName(output)))throw new Exception("Fresh release output required.");
            var build=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            File.WriteAllText(Evidence+"build_report.json",JsonUtility.ToJson(new Receipt{status=build.summary.result.ToString(),output=output,errors=build.summary.totalErrors,warnings=build.summary.totalWarnings},true));
            EditorApplication.Exit(build.summary.result==BuildResult.Succeeded?0:1);
        }
        catch(Exception ex){File.WriteAllText(Evidence+"build_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
}
#endif
