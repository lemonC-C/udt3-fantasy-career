#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;

public static class ActivitySilhouetteExport
{
    const string Evidence="D:/unity/project/UDT3/Review/pixel_silhouettes_v113_20261026/";
    [Serializable]class Entry {public string activityId,title,normalPng,alternatePng,sha256;public int changedPixels,filledPixels;}
    [Serializable]class Report {public string status="PASS";public List<Entry> entries=new List<Entry>();public int supportedCatalogCards;}
    public static void Execute(){try{Export();EditorApplication.Exit(0);}catch(Exception ex){File.WriteAllText(Evidence+"silhouette_failure.txt",ex.ToString());EditorApplication.Exit(1);}}
    public static void Export()
    {
        if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new Exception("Owned clone and batch mode required.");
        string directory=Evidence+"silhouettes/";Directory.CreateDirectory(directory);
        var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
        var report=new Report();var rendered=new List<Texture2D>();var unique=new HashSet<string>(StringComparer.Ordinal);
        var visuals=new ActivitySilhouetteVisuals();
        try
        {
            foreach(var mode in new[]{"TRAIN_SELF","WORK","LEARN","REST_HOME","VISIT"})
            {
                bool visitRendered=false;
                foreach(var card in catalog.Cards)
                {
                    if(card.ModeId.Value!=mode)continue;
                    string id=card.ActivityId.Value;
                    if(!ActivitySilhouetteVisuals.Supports(id))throw new Exception("Missing activity silhouette: "+id);
                    report.supportedCatalogCards++;
                    if(mode=="VISIT"&&visitRendered)continue;
                    visitRendered=true;
                    var normal=visuals.ForActivity(id);var alternate=visuals.ForActivity(id,true);
                    if(normal.width!=384||normal.height!=216||alternate.width!=384||alternate.height!=216)throw new Exception("Silhouette aspect changed: "+id);
                    if(!ReferenceEquals(normal,visuals.ForActivity(id))||!ReferenceEquals(alternate,visuals.ForActivity(id,true)))throw new Exception("Silhouette was not cached: "+id);
                    if(normal.filterMode!=FilterMode.Point || alternate.filterMode!=FilterMode.Point)throw new Exception("Pixel art filtering must stay Point: "+id);
                    var first=normal.GetPixels32();var second=alternate.GetPixels32();int changes=0,filled=0;
                    for(int i=0;i<first.Length;i++)
                    {
                        if(!first[i].Equals(second[i]))changes++;
                        if(first[i].a>0)filled++;
                        int x=i%384,y=i/384;
                        int anchor=(y-y%ActivitySilhouetteVisuals.PixelSize)*384+x-x%ActivitySilhouetteVisuals.PixelSize;
                        if(!first[i].Equals(first[anchor]) || !second[i].Equals(second[anchor]))throw new Exception("Pixel cell is not uniform: "+id);
                        foreach(var color in new[]{first[i],second[i]})
                        {
                            if(color.a!=0 && color.a!=38 && color.a!=180 && color.a!=255)throw new Exception("Antialias fringe retained: "+id);
                            Color32 ink=GameUiPalette.Navy,blue=GameUiPalette.Blue;
                            if(color.a>0 && !(color.r==ink.r&&color.g==ink.g&&color.b==ink.b) && !(color.r==blue.r&&color.g==blue.g&&color.b==blue.b))
                                throw new Exception("Pixel palette changed: "+id);
                        }
                        if((first[i].a>0||second[i].a>0)&&(x==0||y==0||x==383||y==215))throw new Exception("Silhouette touches its edge: "+id);
                    }
                    if(changes==0||filled<1000||filled>first.Length*.65f)throw new Exception("Empty/unchanged/overfilled silhouette: "+id);
                    byte[] png=normal.EncodeToPNG(),other=alternate.EncodeToPNG();
                    string hash;using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(png)).Replace("-","").ToLowerInvariant();
                    if(!unique.Add(hash))throw new Exception("Different activities share the same illustration: "+id);
                    string normalPath=directory+id+".png",otherPath=directory+id+"-alternate.png";
                    File.WriteAllBytes(normalPath,png);File.WriteAllBytes(otherPath,other);
                    report.entries.Add(new Entry{activityId=id,title=mode=="VISIT"?"방문":card.DisplayName,normalPng=normalPath,alternatePng=otherPath,sha256=hash,changedPixels=changes,filledPixels=filled});
                    rendered.Add(normal);
                }
            }
            const int columns=3,gutter=12;int rows=(rendered.Count+columns-1)/columns;
            int width=columns*384+(columns+1)*gutter,height=rows*216+(rows+1)*gutter;
            var sheet=new Texture2D(width,height,TextureFormat.RGBA32,false);var pixels=new Color32[width*height];
            for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32(255,255,255,255);
            sheet.SetPixels32(pixels);
            for(int i=0;i<rendered.Count;i++)
            {
                int x=gutter+i%columns*(384+gutter),y=height-gutter-(i/columns+1)*216-i/columns*gutter;
                var source=rendered[i].GetPixels32();
                for(int p=0;p<source.Length;p++)
                {
                    var color=source[p];float alpha=color.a/255f;
                    source[p]=new Color32((byte)Mathf.RoundToInt(Mathf.Lerp(255,color.r,alpha)),(byte)Mathf.RoundToInt(Mathf.Lerp(255,color.g,alpha)),(byte)Mathf.RoundToInt(Mathf.Lerp(255,color.b,alpha)),255);
                }
                sheet.SetPixels32(x,y,384,216,source);
            }
            sheet.Apply();File.WriteAllBytes(Evidence+"silhouette_contact_sheet.png",sheet.EncodeToPNG());UnityEngine.Object.DestroyImmediate(sheet);
            File.WriteAllText(Evidence+"silhouette_report.json",JsonUtility.ToJson(report,true));
            File.WriteAllText(Evidence+"silhouette_audit.txt","PASS | Unique illustrations:"+report.entries.Count+" | Catalog cards supported:"+report.supportedCatalogCards+" | Two-frame cache and transparent margins | Uniform2x2cells; Point filtering; exact navy/blue and native opacity levels");
        }
        finally{visuals.Dispose();}
    }
}
#endif
