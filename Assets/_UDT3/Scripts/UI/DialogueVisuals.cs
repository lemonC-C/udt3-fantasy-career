using System;
using UnityEngine;
namespace UDT3.UI {
 public static class DialogueVisuals {
  public const int PrologueNarrationReferencePoints=27;
  public const float PrologueNarrationLogicalPoints=PrologueNarrationReferencePoints*1120f/1920f;
  static NpcMediaCatalog media; static Texture2D next,whiteNext;
  public const float PanelTop=.71f,PanelBottom=.88f,PanelWidth=.48f;
  static GUIStyle surface,affinitySurface;
  public static GUIStyle AffinitySurface {get{if(affinitySurface==null){affinitySurface=new GUIStyle{border=new RectOffset(20,20,20,20)};affinitySurface.normal.background=GameGuiTheme.CreateTexture(new Color32(242,106,141,255),true,20);}return affinitySurface;}}
  public static GUIStyle Surface {get{if(surface==null||surface.normal.background==null){surface=new GUIStyle{border=new RectOffset(20,20,20,20)};surface.normal.background=GameGuiTheme.CreateTexture(GameGuiTheme.PanelColor,true,20);}return surface;}}
  public static GUIStyle TextStyle(GUIStyle basis){var s=new GUIStyle(basis){name="UDT3.DialogueBody",fontSize=13};return s;}
  public static Rect Panel(Vector2 size,bool narration,string text="") {
   float w=size.x*PanelWidth;float h=size.y*(PanelBottom-PanelTop);
   return new Rect((size.x-w)/2,narration?(size.y-h)*.5f:size.y*PanelTop,w,h);
  }
  public static string Role(string name,string id="") {
   if(media==null)media=Resources.Load<NpcMediaCatalog>("Prologue/ReturnDayPortraits");
   var entry=media?.Find(id);if(entry==null && media!=null)entry=media.entries.Find(e=>e!=null&&e.characterName==name);
   return entry!=null && entry.displayName!=name ? entry.displayName??"" : "";
  }
  public static void Header(Rect panel,string name,GUIStyle basis,string id="") {
   var title=new GUIStyle(basis){name="UDT3.DialogueHeader",fontSize=20,fontStyle=FontStyle.Normal,alignment=TextAnchor.LowerLeft,wordWrap=false};
   GameGuiTheme.SetTextColors(title,GameGuiTheme.Ink);
   string role=Role(name,id);
   SceneUiDrawing.Label(new Rect(panel.x+20,panel.y+12,panel.width-40,28),HeaderText(name,role,13),title,"DialogueSpeakerName");
  }
  public static string HeaderText(string name,string role,int jobSize)=>"<b>"+Escape(name)+"</b>"+(string.IsNullOrEmpty(role)?"":"  <size="+jobSize+"><color=#1098F7>"+Escape(role)+"</color></size>");
  static string Escape(string value)=>(value??"").Replace("<","‹").Replace(">","›");
  public static Rect Body(Rect panel,bool spoken)=>new Rect(panel.x+20,panel.y+(spoken?46:22),panel.width-78,panel.height-(spoken?60:44));
  public static Texture2D WhiteNextTexture {get{if(whiteNext==null)whiteNext=Icon(3,true);return whiteNext;}}
  public static Texture2D NextTexture {get{if(next==null)next=Icon(3);return next;}}
  public static void Next(Rect panel,bool complete) {if(!complete)return;SceneUiDrawing.DrawTexture(new Rect(panel.xMax-39.4f,panel.yMax-38.4f,20.16f,20.16f),NextTexture,ScaleMode.ScaleToFit,"DialogueNextChevron");}
  public static Texture2D Icon(int kind,bool white=false){
   const int n=96;var t=new Texture2D(n,n,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,name="Dialogue icon "+kind};var p=new Color[n*n];
   for(int y=0;y<n;y++)for(int x=0;x<n;x++){
    float a=0;var v=new Vector2(x+.5f,y+.5f);float radius=(v-new Vector2(48,48)).magnitude;
    if(kind==3){
     float edge=Mathf.Clamp01(40.5f-radius);
     float rim=Mathf.Clamp01(radius-36.5f);
     float chevron=Mathf.Max(Line(v,new Vector2(38,29),new Vector2(59,48),5),Line(v,new Vector2(59,48),new Vector2(38,67),5));
     var color=Color.Lerp(GameUiPalette.Blue,Color.white,Mathf.Max(rim,chevron));color.a=edge;p[y*n+x]=color;continue;
    }
    if(kind==0){
     // Auto: central A enclosed by a circular arrow, matching the approved reference silhouette.
     float angle=Mathf.Atan2(v.y-48,v.x-48)*Mathf.Rad2Deg;if(angle<0)angle+=360;
     if(angle>=32&&angle<=330)a=Mathf.Clamp01(2.7f-Mathf.Abs(radius-37));
     a=Mathf.Max(a,Line(v,new Vector2(80,67),new Vector2(72,68),2.7f),Line(v,new Vector2(80,67),new Vector2(82,76),2.7f));
     a=Mathf.Max(a,Line(v,new Vector2(35,31),new Vector2(48,66),3),Line(v,new Vector2(48,66),new Vector2(61,31),3));
     a=Mathf.Max(a,Line(v,new Vector2(40,44),new Vector2(56,44),2.7f));
    }
    if(kind==1){for(int k=0;k<3;k++)a=Mathf.Max(a,Line(v,new Vector2(25,31+k*17),new Vector2(72,31+k*17),3));a=Mathf.Max(a,Line(v,new Vector2(15,24),new Vector2(15,76),3));}
    if(kind==2){for(int k=0;k<2;k++){float l=19+k*28;if(v.x>=l&&v.x<=l+23&&Mathf.Abs(v.y-48)<(l+23-v.x))a=1;}a=Mathf.Max(a,Line(v,new Vector2(81,22),new Vector2(81,74),3));}
    if(kind==3)a=Mathf.Max(a,Line(v,new Vector2(38,27),new Vector2(60,48),3),Line(v,new Vector2(60,48),new Vector2(38,69),3));
    p[y*n+x]=GameUiPalette.Alpha(white?GameUiPalette.White:GameUiPalette.Navy,a);
   }t.SetPixels(p);t.Apply();return t;
  }
  static float Line(Vector2 p,Vector2 a,Vector2 b,float width){var v=b-a;float q=Mathf.Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude);return Mathf.Clamp01(width+.5f-(p-a-v*q).magnitude);}
 }
}
