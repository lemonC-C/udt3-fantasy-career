using UnityEngine;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class MemoryCombatPlayTest
    {
        // Presentation only. The encounter, decision values and hit rectangles are unchanged.
        private GUIStyle[] axisSurfaces, chosenAxisSurfaces;
        private GUIStyle[,] memorySurfaces;
        private GUIStyle primaryCombatButton, softShadow, panelSurface;
        private Texture2D meterTrack, meterShine, groundShadow, groundSurface, cornerWash;
        private Texture2D cardDiamond;
        private readonly System.Collections.Generic.Dictionary<Color,GUIStyle> cardOrnaments = new System.Collections.Generic.Dictionary<Color,GUIStyle>();
        private Color combatInk, combatMuted;
        [SerializeField] private Sprite battleBackground;
        public Sprite PresentedBattleBackground => battleBackground;
        private static readonly Color[] ActionAccents = {
            new Color32(217,119,104,255), new Color32(102,151,186,255),
            new Color32(188,155,75,255), new Color32(114,157,121,255)
        };

        private GUIStyle SurfaceStyle(Color fill, Color border, float thickness=1.15f)
            => new GUIStyle { normal={background=SurfaceTexture(fill,border,16,thickness)}, border=new RectOffset(16,16,16,16) };

        private void InitializeCombatPresentation(Color ink, Color muted)
        {
            combatInk=ink; combatMuted=muted;
            if(battleBackground==null)battleBackground=EncounterBackgroundCatalog.Load()?.battle;
            softShadow=SurfaceStyle(new Color(.22f,.28f,.21f,.075f),Color.clear,0);
            panelSurface=SurfaceStyle(new Color32(255,253,247,247),new Color32(218,220,204,235));
            meterTrack=Texture(new Color32(224,229,216,255),24);
            meterShine=Texture(new Color(1,1,1,.35f),16);
            groundShadow=OvalTexture(new Color(.28f,.36f,.24f,.16f),true);
            groundSurface=OvalTexture(new Color(185/255f,203/255f,153/255f,.7f),false);
            cornerWash=OvalTexture(new Color32(214,225,204,80),true);
            axisSurfaces=new GUIStyle[4];chosenAxisSurfaces=new GUIStyle[4];
            memorySurfaces=new GUIStyle[4,3];
            for(int i=0;i<4;i++)
            {
                Color accent=ActionAccents[i];
                axisSurfaces[i]=PresentationButton(Color.Lerp(Color.white,accent,.055f),Color.Lerp(Color.white,accent,.23f),Color.Lerp(Color.white,accent,.32f),Color.Lerp(Color.white,accent,.55f));
                chosenAxisSurfaces[i]=PresentationButton(Color.Lerp(Color.white,accent,.21f),Color.Lerp(Color.white,accent,.3f),Color.Lerp(Color.white,accent,.38f),accent,1.8f);
            }
            primaryCombatButton=PresentationButton(new Color32(121,158,120,255),new Color32(137,173,133,255),new Color32(102,140,103,255),new Color32(105,141,103,255));
            primaryCombatButton.fontSize=16;
            primaryCombatButton.normal.textColor=primaryCombatButton.hover.textColor=primaryCombatButton.active.textColor=Color.white;
        }

        private GUIStyle PresentationButton(Color fill,Color hover,Color pressed,Color border,float thickness=1.15f)
        {
            var s=ButtonStyle(SurfaceTexture(fill,border,16,thickness),SurfaceTexture(hover,border,16,thickness),SurfaceTexture(pressed,border,16,thickness));
            s.font=typography.InterfaceFont;s.fontSize=14;s.alignment=TextAnchor.MiddleCenter;
            s.normal.textColor=s.hover.textColor=s.active.textColor=combatInk;
            s.border=new RectOffset(16,16,16,16);return s;
        }

        private Texture2D SurfaceTexture(Color fill,Color border,float radius,float thickness)
        {
            var texture=new Texture2D(64,64,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Bilinear};
            var pixels=new Color[4096];
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            {
                Vector2 q=new Vector2(Mathf.Abs(x+.5f-32)-(32-radius),Mathf.Abs(y+.5f-32)-(32-radius));
                float d=new Vector2(Mathf.Max(q.x,0),Mathf.Max(q.y,0)).magnitude+Mathf.Min(Mathf.Max(q.x,q.y),0)-radius;
                Color tint=Color.Lerp(fill,new Color(1,1,1,fill.a),y/63f*.035f);
                Color color=thickness>0?Color.Lerp(tint,border,Mathf.Clamp01(d+thickness+.5f)):tint;
                color.a*=Mathf.Clamp01(.5f-d);pixels[y*64+x]=color;
            }
            texture.SetPixels(pixels);texture.Apply();textures.Add(texture);return texture;
        }

        private Texture2D OvalTexture(Color tint,bool soft)
        {
            var texture=new Texture2D(96,96,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave,filterMode=FilterMode.Bilinear};
            var pixels=new Color[96*96];
            for(int y=0;y<96;y++)for(int x=0;x<96;x++)
            {
                float r=new Vector2((x+.5f-48)/48,(y+.5f-48)/48).magnitude;
                float alpha=soft?Mathf.Pow(Mathf.Clamp01(1-r*r),2):Mathf.Clamp01((1-r)*48);
                Color color=Color.Lerp(tint,new Color(1,1,1,tint.a),y/95f*.08f);color.a*=alpha;pixels[y*96+x]=color;
            }
            texture.SetPixels(pixels);texture.Apply();textures.Add(texture);return texture;
        }

        private void CombatShadow(Rect rect)
            => SceneUiDrawing.Box(new Rect(rect.x,rect.y+3,rect.width,rect.height+2),GUIContent.none,softShadow);

        private GUIStyle MemorySurface(UDT3.Core.CombatCardDefinition card,bool used,bool chosen)
        {
            int e=card.Values.Execution,i=card.Values.Insight,c=card.Values.Connection;
            int axis=e>i&&e>c?0:i>e&&i>c?1:c>e&&c>i?2:3,state=used?2:chosen?1:0;
            if(memorySurfaces[axis,state]==null)
            {
                Color accent=MemoryDeckView.BorderColor(e,i,c);
                if(used)accent=Color.Lerp(accent,new Color32(208,215,201,255),.65f);
                memorySurfaces[axis,state]=new GUIStyle{normal={background=SurfaceTexture(accent,accent,3,0)},border=new RectOffset(3,3,3,3)};
            }
            return memorySurfaces[axis,state];
        }

        private void ActionAccent(Rect rect,int index,bool chosen)
        {
            // Inside the existing button: a quiet color cue, without adding text or a new hit target.
            var before=GUI.color;GUI.color=before*ActionAccents[index];
            SceneUiDrawing.DrawTexture(new Rect(rect.x+1.5f,rect.y+15,3,rect.height-30),Texture2D.whiteTexture);
            if(chosen)SceneUiDrawing.DrawTexture(new Rect(rect.xMax-15,rect.y+10,5,5),threatBadge);
            GUI.color=before;
        }

        private bool PresentationHovered(Rect rect)
        {
            if(!Application.isFocused || UnityEngine.InputSystem.Mouse.current==null)return false;
            Vector2 mouse=UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            return rect.Contains(new Vector2((mouse.x-area.x)/scale,(Screen.height-mouse.y-area.y)/scale));
        }

        private void ReleaseCombatPresentation()
        {
            cardOrnaments.Clear();cardDiamond=null;
            axisSurfaces=chosenAxisSurfaces=null;memorySurfaces=null;primaryCombatButton=softShadow=panelSurface=null;
            meterTrack=meterShine=groundShadow=groundSurface=cornerWash=null;
        }

        private void DrawMemoryCardFace(Rect rect,UDT3.Core.CombatCardDefinition card,bool used)
        {
            var previous=GUI.color;if(used)GUI.color=new Color(previous.r,previous.g,previous.b,previous.a*.55f);
            MemoryCardFace.Draw(rect,card.Title,card.Values,UDT3.Runtime.MemoryCardLibrary.Artwork(card.Key),1,false,
                (name,area,color,diamond)=>{
                    if(diamond)
                    {
                        if(cardDiamond==null){cardDiamond=new Texture2D(32,32,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};var pixels=new Color[1024];for(int y=0;y<32;y++)for(int x=0;x<32;x++)pixels[y*32+x]=new Color(1,1,1,Mathf.Clamp01(16-Mathf.Abs(x-15.5f)-Mathf.Abs(y-15.5f)));cardDiamond.SetPixels(pixels);cardDiamond.Apply();textures.Add(cardDiamond);}
                        var old=GUI.color;GUI.color*=color;SceneUiDrawing.DrawTexture(area,cardDiamond);GUI.color=old;
                    }
                    else
                    {
                        if(!cardOrnaments.TryGetValue(color,out var style)){style=new GUIStyle{normal={background=SurfaceTexture(color,Color.clear,3,0)},border=new RectOffset(3,3,3,3)};cardOrnaments.Add(color,style);}
                        if(SceneUiRenderer.Current!=null){using(SceneUiRenderer.Current.PanelScope(area,style,"CardFaceOrnament")){} }
                        else SceneUiDrawing.Box(area,GUIContent.none,style);
                    }
                },
                (name,text,area,fontSize,color)=>{
                    var style=new GUIStyle(center){font=typography.InterfaceFont,fontSize=fontSize,wordWrap=true,normal={textColor=color}};
                    while(style.fontSize>7&&style.CalcHeight(new GUIContent(text),area.width)>area.height)style.fontSize--;
                    if(Event.current.type==EventType.Repaint&&style.CalcHeight(new GUIContent(text),area.width)>area.height+.5f)CardTextFits=false;
                    Label(area,text,style);
                },
                (area,art)=>{var old=GUI.color;GUI.color*=new Color(1,.97f,.91f);SceneUiDrawing.DrawSprite(area,art,ScaleMode.ScaleAndCrop);GUI.color=old;});
            GUI.color=previous;
            if(used)Label(new Rect(rect.x+8,rect.center.y-12,rect.width-16,24),"사용한 기억",new GUIStyle(center){fontSize=14});
        }
    }
}
