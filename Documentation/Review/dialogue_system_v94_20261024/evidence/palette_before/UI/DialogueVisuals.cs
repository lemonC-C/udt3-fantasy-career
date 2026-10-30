using System;
using UnityEngine;
namespace UDT3.UI {
 public static class DialogueVisuals {
  static NpcMediaCatalog media; static Texture2D next;
  public static Rect Panel(Vector2 size,bool narration,string text="") {
   float w=Mathf.Min(760,Mathf.Max(420,size.x*.48f));w=Mathf.Min(w,size.x-48);
   float lines=Mathf.Ceil((text??"").Length/Mathf.Max(1,(w-88)/16));
   float h=Mathf.Clamp(lines*21+(narration?44:65),150,Mathf.Min(300,size.y*.48f));
   return new Rect((size.x-w)/2,narration?(size.y-h)*.5f:size.y-h-24,w,h);
  }
  public static string Role(string name,string id="") {
   if(media==null)media=Resources.Load<NpcMediaCatalog>("Prologue/ReturnDayPortraits");
   var entry=media?.Find(id);if(entry==null && media!=null)entry=media.entries.Find(e=>e!=null&&e.characterName==name);
   return entry!=null && entry.displayName!=name ? entry.displayName??"" : "";
  }
  public static void Header(Rect panel,string name,GUIStyle basis,string id="") {
   var title=new GUIStyle(basis){fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft,wordWrap=false};
   SceneUiDrawing.Label(new Rect(panel.x+20,panel.y+12,panel.width-40,28),name,title,"DialogueSpeakerName");
   string role=Role(name,id);if(string.IsNullOrEmpty(role))return;
   float x=panel.x+20+Mathf.Min(panel.width*.5f,title.CalcSize(new GUIContent(name)).x)+14;
   var job=new GUIStyle(basis){fontSize=13,fontStyle=FontStyle.Normal,alignment=TextAnchor.MiddleLeft};GameGuiTheme.SetTextColors(job,new Color(.42f,.49f,.32f));
   SceneUiDrawing.Label(new Rect(x,panel.y+16,Mathf.Max(1,panel.xMax-x-18),22),role,job,"DialogueSpeakerJob");
  }
  public static Rect Body(Rect panel,bool spoken)=>new Rect(panel.x+20,panel.y+(spoken?46:22),panel.width-78,panel.height-(spoken?60:44));
  public static Texture2D NextTexture {get{if(next==null)next=Icon(3);return next;}}
  public static void Next(Rect panel,bool complete) {if(!complete)return;SceneUiDrawing.DrawTexture(new Rect(panel.xMax-45,panel.yMax-44,28,28),NextTexture,ScaleMode.ScaleToFit,"DialogueNextChevron");}
  public static Texture2D Icon(int kind){
   const int n=96;var t=new Texture2D(n,n,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,name="Dialogue icon "+kind};var p=new Color[n*n];
   for(int y=0;y<n;y++)for(int x=0;x<n;x++){
    float a=0;var v=new Vector2(x+.5f,y+.5f);float radius=(v-new Vector2(48,48)).magnitude;
    if(kind==0||kind==3)a=Mathf.Clamp01(2.5f-Mathf.Abs(radius-39));
    if(kind==0)a=Mathf.Max(a,Line(v,new Vector2(39,31),new Vector2(60,48),3),Line(v,new Vector2(60,48),new Vector2(39,65),3));
    if(kind==1){for(int k=0;k<3;k++)a=Mathf.Max(a,Line(v,new Vector2(25,31+k*17),new Vector2(72,31+k*17),3));a=Mathf.Max(a,Line(v,new Vector2(15,24),new Vector2(15,76),3));}
    if(kind==2){for(int k=0;k<2;k++){float l=19+k*28;if(v.x>=l&&v.x<=l+23&&Mathf.Abs(v.y-48)<(l+23-v.x))a=1;}a=Mathf.Max(a,Line(v,new Vector2(81,22),new Vector2(81,74),3));}
    if(kind==3)a=Mathf.Max(a,Line(v,new Vector2(38,27),new Vector2(60,48),3),Line(v,new Vector2(60,48),new Vector2(38,69),3));
    p[y*n+x]=new Color(.26f,.40f,.34f,a);
   }t.SetPixels(p);t.Apply();return t;
  }
  static float Line(Vector2 p,Vector2 a,Vector2 b,float width){var v=b-a;float q=Mathf.Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude);return Mathf.Clamp01(width+.5f-(p-a-v*q).magnitude);}
 }
}
