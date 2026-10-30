using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UDT3.UI;

namespace UDT3.Rework
{
    // Opt-in G2 scene. Its content and save namespace are independent of production Core history.
    public sealed class C01ReworkPlayTest : MonoBehaviour
    {
        public GameTypography typography;
        public NpcMediaCatalog npcMedia;
        public C01ReworkContent Content { get; private set; }
        public C01ReworkSession Session { get; private set; }
        public string PresentedText { get; private set; } = "";
        public string PresentedSpeaker { get; private set; } = "";
        public int DrawCount { get; private set; }
        public bool TextFits { get; private set; } = true;
        public string OverflowDetail { get; private set; } = "";
        public bool IsSetup => setup;
        public bool AnimationComplete => Time.unscaledTime - beatStarted >= .55f;
        public bool CanContinue => Session != null && SaveFailure=="" && AnimationComplete && Session.CanAdvance;
        public Rect[] ChoiceRects { get; private set; } = Array.Empty<Rect>();
        public Rect AdvanceRect => new Rect(1110, 615, 112, 48);
        public IReadOnlyCollection<string> VisualState => visual;
        public string SavePath => Path.Combine(Application.persistentDataPath,"Technical","CoreRework","C01_G1_review.json");
        public string SaveFailure { get; private set; } = "";
        const float W=1280, H=720;
        readonly HashSet<string> visual = new HashSet<string>(StringComparer.Ordinal);
        readonly Dictionary<string,C01ReworkBeat> beats = new Dictionary<string,C01ReworkBeat>(StringComparer.Ordinal);
        string playerName="플레이어", failure="", observedCursor="";
        int craft=10, stamina=10, fixtureIndex;
        bool nameKnown, setup=true, settings, worldConfirmed, allowBasic=true, allowDeep=true, drawingStage;
        float beatStarted, beganAt;
        Texture2D circle;
        GUIStyle title, label, small, story, choice, button, speaker;
        static readonly Color Ink=new Color(.14f,.21f,.24f), Teal=new Color(.14f,.44f,.43f), Cream=new Color(.97f,.96f,.90f);

        void Awake()
        {
            try
            {
                typography.Validate();
                var asset=Resources.Load<TextAsset>("CoreRework/C01_G1");
                if(asset==null) throw new InvalidOperationException("승인한 C01 검토 자료를 찾을 수 없습니다.");
                Content=C01ReworkContent.Parse(asset.text);
                foreach(var route in Content.goldenRoutes) foreach(var beat in route.beats) if(!beats.ContainsKey(beat.id)) beats.Add(beat.id,beat);
                foreach(var beat in Content.namePrefix) if(!beats.ContainsKey(beat.id)) beats.Add(beat.id,beat);
                foreach(var callback in Content.callbacks)
                {
                    foreach(var beat in callback.confirmed) if(!beats.ContainsKey(beat.id)) beats.Add(beat.id,beat);
                    foreach(var beat in callback.fallback) if(!beats.ContainsKey(beat.id)) beats.Add(beat.id,beat);
                }
                circle=new Texture2D(64,64,TextureFormat.RGBA32,false);
                for(int y=0;y<64;y++)for(int x=0;x<64;x++)circle.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(31.5f-Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f)))));
                circle.Apply();
            }
            catch(Exception e){failure=e.Message;Debug.LogError("[UDT3 G2] "+failure);}
        }
        void OnDestroy(){if(circle!=null)Destroy(circle);}

        public void SetReviewConditions(string name,int craftValue,int staminaValue,bool knowsName)
        {
            if(!setup)throw new InvalidOperationException("진행 중 검토 조건을 바꿀 수 없습니다.");
            playerName=name;craft=craftValue;stamina=staminaValue;nameKnown=knowsName;
        }
        public void BeginReview()
        {
            if(Content==null||string.IsNullOrWhiteSpace(playerName))return;
            Session=C01ReworkSession.New(Content,playerName.Trim(),craft,stamina,nameKnown,"fixture",allowBasic,allowDeep);
            setup=false;settings=false;failure="";visual.Clear();observedCursor="";beganAt=Time.unscaledTime;ObserveCursor();SaveReview();
        }
        public void SetReviewSafety(bool basicAllowed,bool deepAllowed)
        {if(!setup)throw new InvalidOperationException("진행 중 수행 조건을 바꿀 수 없습니다.");allowBasic=basicAllowed;allowDeep=deepAllowed;}
        public bool ResumeReview()
        {
            if(!C01ReworkSaveStore.TryLoad(Content,SavePath,out var restored,out string reason)){SaveFailure=reason;return false;}
            Session=restored;setup=false;settings=false;failure="";visual.Clear();
            foreach(string id in Session.State.performedBeatIds)if(beats.TryGetValue(id,out var beat))ApplyVisual(beat);
            observedCursor="";ObserveCursor();return true;
        }
        public bool SaveReview()
        {
            if(Session==null)return false;
            bool ok=C01ReworkSaveStore.Save(Session,SavePath,out string reason);SaveFailure=ok?"":reason;return ok;
        }
        public bool ChooseRole(string id)
        {
            if(Session==null||SaveFailure!=""||!Session.ChooseRole(Session.CursorKey,id))return false;
            ObserveCursor();SaveReview();return true;
        }
        public bool ChooseMethod(string side)
        {
            if(Session==null||SaveFailure!=""||!Session.ChooseMethod(Session.CursorKey,side))return false;
            ObserveCursor();SaveReview();return true;
        }
        public bool Next()
        {
            if(!CanContinue)return false;
            if(!Session.Advance(Session.CursorKey))return false;
            ObserveCursor();SaveReview();return true;
        }
        public bool VisitGaius(bool confirmed)
        {
            if(Session==null||SaveFailure!=""||!Session.BeginLifeVisit(Session.CursorKey,confirmed))return false;
            observedCursor="";ObserveCursor();SaveReview();return true;
        }
        public void BackToSetup(){setup=true;settings=false;Session=null;visual.Clear();PresentedText="";observedCursor="";allowBasic=allowDeep=true;}
        void Update()
        {
            if(setup||Session==null||SaveFailure!="")return;
            ObserveCursor();
            if(Session.CurrentBeat!=null&&!Session.CanAdvance&&AnimationComplete&&Session.PerformCurrentBeat(Session.CursorKey))
            {ApplyVisual(Session.CurrentBeat);SaveReview();}
        }
        void ObserveCursor()
        {
            if(Session==null||Session.CursorKey==observedCursor)return;
            observedCursor=Session.CursorKey;beatStarted=Time.unscaledTime;
        }
        void ApplyVisual(C01ReworkBeat beat){if(beat?.id=="O06")visual.Add("FLOOD");if(beat?.visual!=null)foreach(string tag in beat.visual)visual.Add(tag);}
        string TextOf(C01ReworkBeat beat)=>beat==null?"":beat.text.Replace("[PLAYER_NAME]",Session.State.playerName);
        string SpeakerOf(C01ReworkBeat beat)=>beat?.speaker=="PLAYER"?Session.State.playerName:beat?.speaker??"";
        bool Has(string tag)=>visual.Contains(tag);

        void Styles()
        {
            if(label!=null)return;
            label=typography.CreateStyle(GUI.skin.label,GameTextRole.Interface);label.fontSize=19;label.wordWrap=true;label.normal.textColor=Ink;
            small=new GUIStyle(label){fontSize=16};
            title=new GUIStyle(label){font=typography.TitleFont,fontSize=28};
            speaker=new GUIStyle(label){fontSize=20};speaker.normal.textColor=Teal;
            story=typography.CreateStyle(GUI.skin.label,GameTextRole.Story);story.fontSize=26;story.wordWrap=true;story.normal.textColor=Ink;
            button=typography.CreateStyle(GUI.skin.button,GameTextRole.Interface);button.fontSize=19;button.wordWrap=true;button.padding=new RectOffset(14,14,8,8);button.normal.textColor=Ink;
            button.border=new RectOffset(0,0,0,0);button.normal.background=button.hover.background=button.active.background=button.focused.background=Texture2D.whiteTexture;
            button.hover.textColor=button.active.textColor=button.focused.textColor=Ink;
            choice=new GUIStyle(button){font=typography.ChoiceFont,fontSize=23};
        }
        void Fit(Rect r,string text,GUIStyle style)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(style.CalcHeight(new GUIContent(text),r.width)>r.height+2){TextFits=false;OverflowDetail=text+" at "+r;}
        }
        void Label(Rect r,string text,GUIStyle style){GUI.Label(r,text,style);Fit(r,text,style);}
        bool Button(Rect r,string text,bool accent=false,GUIStyle style=null)
        {
            var prior=GUI.backgroundColor;GUI.backgroundColor=accent?new Color(.64f,.82f,.74f):new Color(.92f,.93f,.87f);
            var s=style??button;bool value=GUI.Button(r,text,s);GUI.backgroundColor=prior;Fit(r,text,s);return value;
        }
        void OnGUI()
        {
            if(Content==null){GUI.Label(new Rect(30,30,1000,100),failure);return;}
            Styles();var priorMatrix=GUI.matrix;var priorColor=GUI.color;
            float scale=Mathf.Min(Screen.width/W,Screen.height/H);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-W*scale)*.5f,(Screen.height-H*scale)*.5f,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(Event.current.type==EventType.Repaint){TextFits=true;OverflowDetail="";DrawCount++;PresentedText="";PresentedSpeaker="";}
            Fill(new Rect(0,0,W,H),Cream);
            if(setup)DrawSetup();else DrawPlay();
            GUI.matrix=priorMatrix;GUI.color=priorColor;
        }
        void DrawSetup()
        {
            Label(new Rect(78,52,1090,48),"C01 · 봄비 뒤의 농로",title);
            Label(new Rect(80,112,1080,65),"승인 원고를 실제 선택과 장면 변화로 플레이합니다. 아래 조건을 고른 뒤 시작하세요.",label);
            Label(new Rect(80,213,240,32),"플레이어 이름",label);playerName=GUI.TextField(new Rect(330,200,700,52),playerName,24,button);
            Label(new Rect(80,292,240,36),"숙련 검토 조건",label);
            string[] names={"시작 능력 10","기본 숙련 16 · 주입","심화 재주 28 · 주입"};
            for(int i=0;i<3;i++)if(Button(new Rect(330+i*285,280,270,66),names[i],fixtureIndex==i))
            {fixtureIndex=i;craft=i==0?10:i==1?16:28;stamina=i==0?10:16;}
            if(Button(new Rect(330,373,560,56),nameKnown?"가이오가 이전에 이름을 들었다":"가이오에게 아직 이름을 소개하지 않았다",nameKnown))nameKnown=!nameKnown;
            Label(new Rect(80,467,1090,80),"주입 조건은 결과 장면을 검수하기 위한 것입니다. 정상 육성으로 같은 능력에 도달했다는 뜻은 아닙니다. 이 검토는 전용 파일에 저장됩니다.",small);
            if(Button(new Rect(80,591,235,62),"저장한 검토 이어하기"))ResumeReview();
            if(Button(new Rect(915,591,285,62),"농로에서 시작",true))BeginReview();
            if(SaveFailure!="")Label(new Rect(80,667,1120,43),SaveFailure,small);
        }
        void DrawPlay()
        {
            Label(new Rect(34,19,880,42),Session.Phase=="LifeReady"||Session.Phase=="Callback"||Session.Phase=="Complete"?"다음 생활 · 가이오의 수레장":"봄비 뒤의 농로",title);
            if(Button(new Rect(1110,18,135,42),"검토 설정"))settings=!settings;
            bool life=Session.Phase=="LifeReady"||Session.Phase=="Callback"||Session.Phase=="Complete";
            if(life)DrawStable();else DrawFarm();
            if(Session.Phase=="RoleChoice")DrawRoles();
            else if(Session.Phase=="MethodChoice")DrawMethods();
            else if(Session.CurrentBeat!=null)DrawBeat();
            else if(Session.Phase=="LifeReady")DrawLifeReady();
            else if(Session.Phase=="Complete")DrawComplete();
            if(settings)DrawSettings();
            if(SaveFailure!="")
            {
                Fill(new Rect(24,68,1232,59),Cream);
                Label(new Rect(44,79,1000,36),"검토 저장을 쓰지 못했습니다. 재시도한 뒤 이어갈 수 있습니다.",label);
                if(Button(new Rect(1085,76,148,44),"저장 재시도",true))SaveReview();
            }
        }
        void DrawRoles()
        {
            Fill(new Rect(24,447,1232,244),Cream);
            Label(new Rect(48,461,1170,38),Content.responsibilityPrompt,speaker);
            ChoiceRects=new Rect[Content.roles.Length];
            for(int i=0;i<Content.roles.Length;i++)
            {
                var role=Content.roles[i];var r=new Rect(48+(i%2)*595,512+(i/2)*80,576,66);ChoiceRects[i]=r;
                if(Button(r,role.button,false,choice)){ChooseRole(role.id);break;}
            }
        }
        void DrawMethods()
        {
            Fill(new Rect(24,447,1232,244),Cream);var role=Session.CurrentRole;
            Label(new Rect(48,461,1170,38),role.methodPrompt,speaker);ChoiceRects=new Rect[role.methods.Length];
            for(int i=0;i<role.methods.Length;i++)
            {var method=role.methods[i];var r=new Rect(48+i*595,520,576,124);ChoiceRects[i]=r;if(Button(r,method.button,false,choice)){ChooseMethod(method.side);break;}}
        }
        void DrawBeat()
        {
            var beat=Session.CurrentBeat;string text=TextOf(beat),who=SpeakerOf(beat);
            Fill(new Rect(24,461,1232,233),Cream);Line(new Vector2(24,461),new Vector2(1256,461),2,new Color(.61f,.68f,.61f));
            if(who!="")Label(new Rect(50,475,1010,36),who,speaker);
            Label(new Rect(50,who!=""?519:490,1022,136),text,story);
            if(Event.current.type==EventType.Repaint){PresentedText=text;PresentedSpeaker=who;}
            bool prior=GUI.enabled;GUI.enabled=CanContinue;
            if(Button(AdvanceRect,"다음",true))Next();GUI.enabled=prior;
            if(Event.current.type==EventType.KeyDown&&(Event.current.keyCode==KeyCode.Space||Event.current.keyCode==KeyCode.Return)&&CanContinue)
            {Next();Event.current.Use();}
        }
        void DrawLifeReady()
        {
            Fill(new Rect(24,461,1232,233),Cream);
            Label(new Rect(50,479,1150,41),"일상으로 돌아왔다.",speaker);
            Label(new Rect(50,526,1150,62),"다음 만남에서 가이오가 무엇을 기억하는지 확인해 보자.",story);
            if(Button(new Rect(48,609,395,56),"수레장에 들른다",true))VisitGaius(worldConfirmed);
        }
        void DrawComplete()
        {
            Fill(new Rect(24,461,1232,233),Cream);
            Label(new Rect(50,485,1150,42),"가이오가 오늘의 준비를 이어 간다.",speaker);
            Label(new Rect(50,543,1140,53),"지난번에 맡았던 일이 다음 만남으로 이어졌다.",story);
            if(Button(new Rect(48,618,320,52),"다른 선택으로 다시 시작"))BackToSetup();
        }
        void DrawSettings()
        {
            Fill(new Rect(752,65,499,379),new Color(.97f,.97f,.94f));
            Label(new Rect(775,83,444,49),"검토용 저장·후속 조건",speaker);
            Label(new Rect(775,137,445,69),"전용 검토 파일만 사용합니다. 생활 저장 슬롯과 기존 사건 기록은 별도로 유지됩니다.",small);
            if(Button(new Rect(775,217,210,45),"지금 저장"))SaveReview();
            if(Button(new Rect(995,217,230,45),"저장 상태 재개"))ResumeReview();
            if(Button(new Rect(775,277,450,58),worldConfirmed?"후속 정비·도착을 확인한 만남":"후속 정비·도착을 미확인한 만남",worldConfirmed))worldConfirmed=!worldConfirmed;
            if(Button(new Rect(775,350,210,48),"조건 선택으로"))BackToSetup();
            if(Button(new Rect(995,350,230,48),"닫기"))settings=false;
            if(SaveFailure!="")Label(new Rect(775,404,440,36),SaveFailure,small);
        }

        // The G2 stage is an animated spatial sketch. Persistent changes come only from performed beat cues.
        void Fill(Rect r,Color color){var prior=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=prior;}
        void Oval(Rect r,Color color){var prior=GUI.color;GUI.color=color;GUI.DrawTexture(r,circle);GUI.color=prior;}
        void Line(Vector2 a,Vector2 b,float width,Color color)
        {
            if(drawingStage&&!ClipStageLine(ref a,ref b,width))return;
            var matrix=GUI.matrix;Vector2 delta=b-a;
            GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(a.x,a.y,0),Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg),Vector3.one);
            Fill(new Rect(0,-width*.5f,delta.magnitude,width),color);GUI.matrix=matrix;
        }
        static bool ClipStageLine(ref Vector2 a,ref Vector2 b,float width)
        {
            float minX=24+width*.5f,maxX=1256-width*.5f,minY=70+width*.5f,maxY=439-width*.5f;
            int Code(Vector2 p)=>(p.x<minX?1:p.x>maxX?2:0)|(p.y<minY?4:p.y>maxY?8:0);
            for(int guard=0;guard<8;guard++)
            {
                int ca=Code(a),cb=Code(b);if((ca|cb)==0)return true;if((ca&cb)!=0)return false;
                int code=ca!=0?ca:cb;Vector2 p;
                if((code&8)!=0)p=new Vector2(a.x+(b.x-a.x)*(maxY-a.y)/(b.y-a.y),maxY);
                else if((code&4)!=0)p=new Vector2(a.x+(b.x-a.x)*(minY-a.y)/(b.y-a.y),minY);
                else if((code&2)!=0)p=new Vector2(maxX,a.y+(b.y-a.y)*(maxX-a.x)/(b.x-a.x));
                else p=new Vector2(minX,a.y+(b.y-a.y)*(minX-a.x)/(b.x-a.x));
                if(ca!=0)a=p;else b=p;
            }
            return false;
        }
        void DrawFarm()
        {
            drawingStage=true;
            Fill(new Rect(24,70,1232,369),new Color(.77f,.85f,.72f));
            Fill(new Rect(24,70,1232,85),new Color(.80f,.89f,.91f));
            Oval(new Rect(36,99,260,73),new Color(.53f,.70f,.67f));Oval(new Rect(695,105,250,63),new Color(.57f,.73f,.60f));
            Fill(new Rect(28,160,1224,79),new Color(.57f,.72f,.52f));
            for(int x=55;x<1250;x+=90)Line(new Vector2(x,160),new Vector2(x-70,241),4,new Color(.48f,.64f,.42f));
            DrawMill(150,111);
            Fill(new Rect(24,242,1232,174),new Color(.59f,.47f,.31f));
            Fill(new Rect(24,271,1232,45),new Color(.73f,.66f,.45f));
            bool flood=Has("FLOOD")&&!Has("WATER_FLOW");
            Fill(new Rect(24,342,1232,97),new Color(.28f,.58f,.62f));
            if(flood)Fill(new Rect(190,329,550,27),new Color(.36f,.65f,.65f,.68f));
            float wave=Time.unscaledTime*22;
            for(int x=30;x<1280;x+=72)Line(new Vector2(x+(wave%45),375),new Vector2(x+30+(wave%45),371),2,new Color(.68f,.84f,.77f,.8f));
            DrawGate();DrawSupport();
            DrawCart(980,285,false,false);DrawHorse(874,285);
            bool shipped=Has("CARGO_SENT");DrawCart(shipped?555:741,311,true,shipped);
            DrawCart(1133,227,true,false);
            if(Has("SECOND_CART_ARRIVED"))DrawCart(1220,216,true,false);
            if(Has("CARGO_FIRST_SENT")&&!shipped)
            {Oval(new Rect(674,298,23,13),new Color(.75f,.63f,.43f));Line(new Vector2(671,304),new Vector2(706,317),4,new Color(.60f,.48f,.28f));}
            DrawPerson(924,255,new Color(.45f,.32f,.22f),"가이오");
            DrawPerson(611,296,new Color(.37f,.50f,.32f),"우리야");
            DrawPerson(730,268,new Color(.43f,.38f,.53f),"드보라");
            DrawPerson(414,315,new Color(.28f,.44f,.56f),"디모데");
            string role=Session?.CurrentRole?.id;
            float px=role=="A"?313:role=="B"?492:role=="C"?659:role=="D"?1075:542;
            DrawPerson(px,309,new Color(.28f,.45f,.43f),Session?.State.playerName??"플레이어",true);
            if(Has("QUEUE_MARKED"))
            {
                for(int x=1050;x<=1190;x+=70)Line(new Vector2(x,248),new Vector2(x,265),4,Cream);
                Line(new Vector2(1090,271),new Vector2(1090,219),4,new Color(.57f,.42f,.25f));Fill(new Rect(1090,220,30,18),new Color(.78f,.61f,.36f));
            }
            if(Has("BRANCH_MARKED"))Fill(new Rect(255,337,14,25),new Color(.88f,.72f,.35f));
            if(Has("BANK_MARKED"))for(int x=456;x<567;x+=37)Fill(new Rect(x,321,8,17),new Color(.90f,.75f,.43f));
            if(Session?.Phase=="Method")
            {
                Vector2 target=new Vector2(px,341);
                if(Has("PLAN_SEQUENCE"))
                {
                    for(int i=0;i<3;i++)
                    {Oval(new Rect(target.x-34+i*32,target.y-22,20,11),new Color(.96f,.85f,.49f));if(i<2)Line(new Vector2(target.x-22+i*32,target.y-16),new Vector2(target.x+7+i*32,target.y-16),2,Cream);}
                }
                if(Has("ADAPT_SEQUENCE"))Ring(target.x+Mathf.Sin(Time.unscaledTime*2)*18,target.y-5);
            }
            if(Has("HELPED_RESIDENT"))DrawPerson(803,260,new Color(.60f,.44f,.41f),"주민");
            if(Session?.Phase=="RoleChoice")
            {
                Ring(315,342);Ring(496,344);Ring(742,309);Ring(1090,254);
            }
            drawingStage=false;
        }
        void DrawGate()
        {
            var wood=new Color(.38f,.29f,.19f);
            Fill(new Rect(240,316,19,91),wood);Fill(new Rect(342,316,19,91),wood);Fill(new Rect(240,310,121,12),wood);
            if(Has("FLOOD")&&!Has("BRANCH_REMOVED"))
            {Line(new Vector2(250,368),new Vector2(343,341),11,wood);Line(new Vector2(290,356),new Vector2(272,335),5,wood);}
            if(!Has("WATER_FLOW"))for(int i=0;i<4;i++)Line(new Vector2(265+i*17,363),new Vector2(253+i*17,342),4,new Color(.44f,.35f,.24f));
            bool moving=Has("GATE_WORKING");
            float offset=moving?Mathf.Sin(Time.unscaledTime*2.8f)*7:0;
            Fill(new Rect(294,310+offset,14,43),wood);Line(new Vector2(301,310+offset),new Vector2(326,300+offset),5,wood);
        }
        void DrawSupport()
        {
            Fill(new Rect(461,315,94,26),new Color(.37f,.31f,.23f));
            if(Has("SUPPORT_SET"))Fill(new Rect(454,307,110,12),new Color(.72f,.59f,.39f));
            if(Has("SUPPORT_STONE"))Oval(new Rect(474,321,74,32),new Color(.55f,.57f,.52f));
            else Line(new Vector2(470,340),new Vector2(554,340),3,new Color(.75f,.63f,.43f));
        }
        void DrawMill(float x,float y)
        {
            Fill(new Rect(x+15,y+10,27,72),new Color(.90f,.83f,.64f));
            Line(new Vector2(x+29,y+17),new Vector2(x+29,y-22),6,new Color(.40f,.37f,.29f));
            Line(new Vector2(x+9,y-4),new Vector2(x+49,y-4),6,new Color(.40f,.37f,.29f));
            Fill(new Rect(x+24,y+54,13,28),new Color(.38f,.35f,.27f));
        }
        void DrawCart(float x,float y,bool smallCart,bool moved)
        {
            float size=smallCart ? .57f : 1;
            Fill(new Rect(x-66*size,y-42*size,127*size,48*size),new Color(.40f,.28f,.17f));
            Fill(new Rect(x-64*size,y-39*size,123*size,23*size),new Color(.64f,.47f,.27f));
            int bags=!smallCart&&(Has("CARGO_FIRST_SENT")||Has("CARGO_SENT"))?1:3;
            for(int i=0;i<bags;i++)Fill(new Rect(x-50*size+i*33*size,y-61*size,27*size,28*size),new Color(.89f,.79f,.54f));
            Oval(new Rect(x-51*size,y-10*size,25*size,25*size),new Color(.25f,.24f,.21f));Oval(new Rect(x+24*size,y-10*size,25*size,25*size),new Color(.25f,.24f,.21f));
            Line(new Vector2(x-60*size,y),new Vector2(x-114*size,y-4),5*size,new Color(.49f,.36f,.22f));
            if(!smallCart)Fill(new Rect(x-31,y+12,15,8),new Color(.34f,.28f,.21f));
        }
        void DrawHorse(float x,float y)
        {
            Fill(new Rect(x-34,y-42,65,22),new Color(.48f,.35f,.24f));Fill(new Rect(x-34,y-67,17,29),new Color(.48f,.35f,.24f));
            Oval(new Rect(x-46,y-69,28,21),new Color(.47f,.34f,.23f));
            for(int i=0;i<3;i++)Line(new Vector2(x-24+i*23,y-21),new Vector2(x-27+i*23,y+4),6,new Color(.40f,.29f,.20f));
        }
        void DrawPerson(float x,float y,Color coat,string name,bool player=false)
        {
            Oval(new Rect(x-10,y-49,20,20),new Color(.86f,.72f,.55f));Fill(new Rect(x-12,y-29,24,26),coat);
            Line(new Vector2(x-6,y-3),new Vector2(x-8,y+11),5,Ink);Line(new Vector2(x+6,y-3),new Vector2(x+8,y+11),5,Ink);
            var textStyle=new GUIStyle(small){alignment=TextAnchor.MiddleCenter};
            if(player)Oval(new Rect(x-28,y+14,56,7),new Color(.93f,.83f,.56f));
            bool speaking=Session?.CurrentBeat!=null&&(player?Session.CurrentBeat.speaker=="PLAYER":Session.CurrentBeat.speaker==name);
            bool choosing=player&&(Session?.Phase=="RoleChoice"||Session?.Phase=="MethodChoice");
            if(speaking||choosing)Label(new Rect(x-76,y-77,152,27),name.Length>8?name.Substring(0,8)+"…":name,textStyle);
        }
        void Ring(float x,float y)
        {
            float pulse=.65f+.2f*Mathf.Sin(Time.unscaledTime*3);
            Oval(new Rect(x-36,y-14,72,23),new Color(.93f,.87f,.56f,pulse));
        }
        void DrawStable()
        {
            drawingStage=true;
            Fill(new Rect(24,70,1232,369),new Color(.72f,.81f,.64f));
            Fill(new Rect(40,211,1200,228),new Color(.74f,.65f,.46f));
            Fill(new Rect(95,103,250,188),new Color(.59f,.43f,.28f));
            Fill(new Rect(121,135,66,152),new Color(.35f,.28f,.19f));Fill(new Rect(205,135,106,76),new Color(.82f,.76f,.55f));
            for(int x=415;x<1235;x+=85)Fill(new Rect(x,197,10,114),new Color(.52f,.39f,.25f));
            Fill(new Rect(415,215,820,8),new Color(.58f,.44f,.27f));Fill(new Rect(415,266,820,8),new Color(.58f,.44f,.27f));
            DrawCart(840,329,false,false);DrawHorse(680,330);DrawPerson(924,350,new Color(.45f,.32f,.22f),"가이오");
            DrawPerson(547,352,new Color(.28f,.45f,.43f),Session.State.playerName,true);
            bool remembered=Session.Phase=="Callback"||Session.Phase=="Complete";
            if(remembered)
            {
                string role=Session.CurrentRole?.id;
                if(role=="A")Fill(new Rect(958,341,26,12),new Color(.86f,.72f,.37f));
                else if(role=="B")Line(new Vector2(780,379),new Vector2(855,379),3,new Color(.87f,.77f,.51f));
                else if(role=="C")for(int i=0;i<3;i++)Fill(new Rect(990+i*38,353,32,32),new Color(.83f,.73f,.48f));
                else if(role=="D")Line(new Vector2(955,327),new Vector2(969,355),4,new Color(.55f,.39f,.26f));
            }
            drawingStage=false;
        }
    }
}
