using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    /// <summary>Isolated manuscript rehearsal. Never creates or loads a player save.</summary>
    public sealed class DialogueRehearsalPlayTest : MonoBehaviour
    {
        public GameTypography typography;
        public string resourcePath = "DialogueRehearsal/GaiusCatalog";
        public DialogueRehearsalCatalog Catalog { get; private set; }
        public DialogueGraphPlayback Playback { get; private set; }
        public DialogueRehearsalScene Selected { get; private set; }
        public int TakeIndex { get; private set; }
        public int DrawCount { get; private set; }
        public string PresentedText { get; private set; }
        public bool TextFits { get; private set; } = true;
        public string OverflowDetail { get; private set; } = "";
        private readonly List<string> groups = new List<string>();
        private readonly List<Rect> drawn = new List<Rect>();
        public IReadOnlyList<Rect> DrawnRects => drawn.AsReadOnly();
        private string selectedGroup, failure = "", reviewName = "플레이어";
        private bool reviewing, conditions;
        private GUIStyle heading, label, story, button, small;
        private Texture2D rounded;
        private float fadeStarted;
        private const float W = 1100, H = 660;

        private void Awake()
        {
            try
            {
                typography.Validate();
                var asset = Resources.Load<TextAsset>(resourcePath);
                if (asset == null) throw new InvalidOperationException("Rehearsal catalog is missing.");
                Catalog = DialogueRehearsalCatalog.Parse(asset.text);
                foreach (var scene in Catalog.scenes) if (!groups.Contains(scene.group)) groups.Add(scene.group);
                selectedGroup = groups[0];
            }
            catch (Exception exception) { failure = exception.Message; Debug.LogError("[UDT3] Rehearsal initialization failed: " + failure); }
        }
        public void SelectScene(int index)
        {
            if (Catalog == null || index < 0 || index >= Catalog.scenes.Length) throw new ArgumentOutOfRangeException(nameof(index));
            Selected = Catalog.scenes[index]; TakeIndex = 0; Playback = null; reviewing = false; conditions = false;
        }
        public void SelectTake(int index)
        {
            if (Selected == null || index < 0 || index >= Selected.takes.Length) throw new ArgumentOutOfRangeException(nameof(index));
            TakeIndex = index; Playback = null; reviewing = false;
        }
        public void BeginReview()
        {
            if (Selected == null || string.IsNullOrWhiteSpace(reviewName)) return;
            Playback = new DialogueGraphPlayback(Selected.takes[TakeIndex]); reviewing = true; conditions = false;
            fadeStarted = Time.unscaledTime;
        }
        public bool Next() => Playback != null && Playback.Advance(Playback.NodeId, Playback.LineIndex);
        public bool Choose(string id) => Playback != null && Playback.Choose(Playback.NodeId, id);
        public void BackToList() { Selected = null; Playback = null; reviewing = false; conditions = false; }
        private void OnDestroy() { if (rounded != null) Destroy(rounded); }

        private void Styles()
        {
            if (label != null) return;
            label = typography.CreateStyle(GUI.skin.label, GameTextRole.Interface);
            label.fontSize = 14; label.wordWrap = true; label.normal.textColor = new Color(.22f,.25f,.30f);
            heading = new GUIStyle(label) { font = typography.TitleFont, fontSize = 14};
            small = new GUIStyle(label) { fontSize = 14};
            story = new GUIStyle(label) { font = typography.StoryFont, fontSize = 16};
            rounded = new Texture2D(32,32,TextureFormat.RGBA32,false);
            for (int y=0;y<32;y++) for(int x=0;x<32;x++)
            {
                float cx=Mathf.Clamp(x,9,22), cy=Mathf.Clamp(y,9,22);
                float alpha=Mathf.Clamp01(9.5f-Vector2.Distance(new Vector2(x,y),new Vector2(cx,cy)));
                rounded.SetPixel(x,y,new Color(1,1,1,alpha));
            }
            rounded.Apply();
            button = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset(14,14,4,4), border = new RectOffset(10,10,10,10) };
            button.normal.background=rounded;button.hover.background=rounded;button.active.background=rounded;
            button.normal.textColor=label.normal.textColor;button.hover.textColor=Color.black;button.active.textColor=Color.black;
        }
        private void Panel(Rect r, Color color)
        {
            var old=GUI.backgroundColor;GUI.backgroundColor=color;GUI.Box(r,GUIContent.none,button);GUI.backgroundColor=old;
        }
        private void Text(Rect r,string text,GUIStyle style)
        {
            GUI.Label(r,text,style);
            if(Event.current.type==EventType.Repaint)
            {
                drawn.Add(r);
                CheckFit(r,text,style);
            }
        }
        private bool Button(Rect r,string text,bool accent=false,bool choice=false)
        {
            var color=GUI.backgroundColor;
            bool over=r.Contains(Event.current.mousePosition);
            GUI.backgroundColor=accent ? new Color(.64f,.83f,.75f) : new Color(.88f,.91f,.94f);
            if(over) GUI.backgroundColor*=.94f;
            bool pressed=GUIUtility.hotControl!=0 && over;
            var box=pressed ? new Rect(r.x+2,r.y+2,r.width-4,r.height-3) : r;
            var style = choice ? new GUIStyle(button) { font = typography.ChoiceFont, fontSize = 14} : button;
            bool clicked=GUI.Button(box,text,style);GUI.backgroundColor=color;
            if(Event.current.type==EventType.Repaint) { drawn.Add(r);CheckFit(r,text,style); }
            return clicked;
        }
        private void CheckFit(Rect r,string text,GUIStyle style)
        {
            float needed=style.CalcHeight(new GUIContent(text),r.width);
            if(needed<=r.height+3)return;
            TextFits=false;OverflowDetail=text+" needs "+needed+" in "+r;
        }
        private void OnGUI()
        {
            if (Catalog == null) { GUI.Label(new Rect(24,24,900,100),failure); return; }
            Styles();
            float scale=Mathf.Min(Screen.width/W,Screen.height/H);
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-W*scale)/2,(Screen.height-H*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(Event.current.type==EventType.Repaint){drawn.Clear();TextFits=true;OverflowDetail="";PresentedText="";DrawCount++;}
            var prior=GUI.color;GUI.color=new Color(.94f,.95f,.92f);GUI.DrawTexture(new Rect(0,0,W,H),Texture2D.whiteTexture);GUI.color=prior;
            Text(new Rect(30,18,760,48),"가이오 · 대화 원고 검토",heading);
            Text(new Rect(30,70,1020,26),"검토 전용 · 생활 저장과 관계·시간·보상은 바뀌지 않습니다.",small);
            if(Selected==null) DrawList();
            else if(!reviewing) DrawSetup();
            else DrawDialogue();
            GUI.matrix=old;
        }
        private void DrawList()
        {
            for(int i=0;i<groups.Count;i++)
                if(Button(new Rect(30+(i%4)*263,102+(i/4)*48,253,40),groups[i],selectedGroup==groups[i])) selectedGroup=groups[i];
            int count=0;
            for(int i=0;i<Catalog.scenes.Length;i++)
            {
                var scene=Catalog.scenes[i];if(scene.group!=selectedGroup)continue;
                var r=new Rect(60+(count%4)*247,243+(count/4)*118,234,100);count++;
                if(Button(r,scene.title)){SelectScene(i);break;}
            }
            Text(new Rect(60,580,980,55),"원고를 고른 뒤 조건별 버전을 선택하세요. 같은 원고의 반복 문구와 미완성 분기는 별도로 표시합니다.",label);
        }
        private void DrawSetup()
        {
            Text(new Rect(60,106,980,70),Selected.title,heading);
            if(conditions)
            {
                Text(new Rect(60,190,975,370),Selected.conditions,label);
                if(Button(new Rect(60,604,220,40),"조건 닫기"))conditions=false;
                return;
            }
            Text(new Rect(60,186,970,54),"검토 조건: "+Selected.takes[TakeIndex].label,label);
            if(Button(new Rect(60,252,180,44),"이전 버전")) SelectTake((TakeIndex+Selected.takes.Length-1)%Selected.takes.Length);
            Text(new Rect(255,260,130,30),(TakeIndex+1)+" / "+Selected.takes.Length,label);
            if(Button(new Rect(395,252,180,44),"다음 버전")) SelectTake((TakeIndex+1)%Selected.takes.Length);
            Text(new Rect(620,258,180,32),"검토용 이름",label);
            reviewName=GUI.TextField(new Rect(805,252,230,42),reviewName,20,button);
            string note=Selected.takes[TakeIndex].notice;
            Text(new Rect(60,326,980,105),string.IsNullOrEmpty(note)?"선택한 조건이 충족된 상황을 가정해 원문을 재생합니다. 실제 게임의 해금 여부와는 별개입니다.":note,label);
            if(Button(new Rect(60,454,975,42),"장면 조건 보기")) conditions=!conditions;
            if(Button(new Rect(60,604,190,40),"목록으로"))BackToList();
            bool enabled=GUI.enabled;GUI.enabled=!string.IsNullOrWhiteSpace(reviewName);
            if(Button(new Rect(815,604,220,40),"이 조건으로 시작",true))BeginReview();GUI.enabled=enabled;
        }
        private void DrawDialogue()
        {
            var graph=Playback;
            Text(new Rect(30,96,1020,44),Selected.title,label);
            Text(new Rect(30,142,1020,34),Selected.takes[TakeIndex].label,small);
            Panel(new Rect(330,188,440,130),new Color(.83f,.87f,.82f,.78f));
            Text(new Rect(360,204,380,55),"장소 · 인물 이미지 준비 중",label);
            Text(new Rect(360,270,380,48),graph.Line?.speaker=="연출"?"":graph.Line?.speaker??"",heading);
            string notice=string.IsNullOrEmpty(graph.Node.notice)?Selected.takes[TakeIndex].notice:graph.Node.notice;
            Text(new Rect(32,326,1036,56),notice,small);
            if(graph.Complete)
            {
                Text(new Rect(60,470,970,60),"이 원문 검토를 마쳤습니다.",heading);
                if(Button(new Rect(810,600,250,42),"조건·버전으로")){reviewing=false;Playback=null;}
            }
            else if(graph.Node.choices.Length>0)
            {
                string expected=graph.NodeId;
                for(int i=0;i<graph.Node.choices.Length;i++)
                {
                    var option=graph.Node.choices[i];
                    string text=option.text+(string.IsNullOrEmpty(option.preview)?"":"\n"+option.preview);
                    if(Button(new Rect(60,390+i*68,980,64),text,true,true)) {graph.Choose(expected,option.id);break;}
                }
            }
            else
            {
                Panel(new Rect(30,444,1040,135),new Color(1,1,1,.9f));
                string speaker=graph.Line.speaker=="연출"?"":graph.Line.speaker;
                Text(new Rect(50,449,980,30),speaker,label);
                string text=graph.Line.text.Replace("[플레이어 이름]",reviewName).Replace("[PLAYER_NAME]",reviewName);
                Text(new Rect(50,486,980,85),text,story);
                if(Event.current.type==EventType.Repaint)PresentedText=text;
                if(Button(new Rect(855,600,205,42),"다음",true))Next();
            }
            if(Button(new Rect(30,600,175,42),"목록으로"))BackToList();
            if(Button(new Rect(220,600,175,42),"처음부터"))BeginReview();
            float fade=Mathf.Clamp01(1-(Time.unscaledTime-fadeStarted)/.3f);
            if(fade>0){var old=GUI.color;GUI.color=new Color(0,0,0,fade);GUI.DrawTexture(new Rect(0,90,W,H-90),Texture2D.whiteTexture);GUI.color=old;}
        }
    }
}
