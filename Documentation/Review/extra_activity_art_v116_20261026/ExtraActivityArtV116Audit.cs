#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;
public static class ExtraActivityArtV116Audit
{
    const string Evidence="D:/unity/project/UDT3/Review/extra_activity_art_v116_20261026/";
    [Serializable]class ArtRow {public string activityId,title,assetPath,stagePath;}
    [Serializable]class ArtManifest {public int count;public List<ArtRow> entries;}
    public static void Execute()
    {
        try
        {
            if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new Exception("Owned clone and batch mode required.");
            var manifest=JsonUtility.FromJson<ArtManifest>(File.ReadAllText(Evidence+"asset_manifest.json"));
            if(manifest.count!=2 || manifest.entries.Count!=2)throw new Exception("Expected two supplemental illustrations.");
            var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            string before=EditorJsonUtility.ToJson(catalog);
            foreach(var row in manifest.entries)
            {
                var importer=AssetImporter.GetAtPath(row.assetPath) as TextureImporter;
                if(importer==null)throw new Exception("Missing importer: "+row.assetPath);
                importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;
                importer.sRGBTexture=true;importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.alphaIsTransparency=true;
                importer.mipmapEnabled=false;importer.isReadable=false;importer.npotScale=TextureImporterNPOTScale.None;
                importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;importer.maxTextureSize=1024;
                importer.textureCompression=TextureImporterCompression.Uncompressed;importer.anisoLevel=1;importer.SaveAndReimport();
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var textures=new HashSet<Texture2D>();
            using(var media=new ActivityIllustrationMedia())
                foreach(var row in manifest.entries)
                {
                    var texture=media.ForActivity(row.activityId);
                    if(texture==null || !ReferenceEquals(texture,media.ForActivity(row.activityId)))throw new Exception("Supplemental art load/cache failed: "+row.activityId);
                    if(texture.width>1024 || texture.height>1024 || Mathf.Abs(texture.width/(float)texture.height-16f/9f)>.04f || texture.filterMode!=FilterMode.Bilinear || texture.wrapMode!=TextureWrapMode.Clamp || texture.mipmapCount!=1)throw new Exception("Import settings failed: "+row.activityId);
                    textures.Add(texture);
                }
            if(textures.Count!=2 || EditorJsonUtility.ToJson(catalog)!=before)throw new Exception("Art duplicated or activity catalog changed.");
            ExportContactSheet(manifest);
            File.WriteAllText(Evidence+"art_audit.txt","PASS | Two distinct supplemental RGBA illustrations | Texture2D | 16:9 | Max1024 | Bilinear | Clamp | No mipmaps | Stable resource cache | Activity catalog writes:NONE | No menus/activities enabled");
            EditorApplication.Exit(0);
        }
        catch(Exception ex){File.WriteAllText(Evidence+"art_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    static void ExportContactSheet(ArtManifest manifest)
    {
        const int columns=2,w=320,h=180,gap=12;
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
}
#endif

