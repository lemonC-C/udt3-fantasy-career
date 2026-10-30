using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UDT3.UI;

namespace UDT3.DebugTools
{
    [Serializable] public sealed class ManuscriptReviewRow { public string text, source; public int page, line; }
    [Serializable] public sealed class ManuscriptReviewEntry
    {
        public string npc, sourceLabel, title, notice;
        public ManuscriptReviewRow[] rows;
    }
    [Serializable] public sealed class ManuscriptReviewCatalog
    {
        public int schemaVersion;
        public bool readOnly;
        public ManuscriptReviewEntry[] scenes;
        public static ManuscriptReviewCatalog Parse(string json)
        {
            var value = JsonUtility.FromJson<ManuscriptReviewCatalog>(json);
            if (value == null || value.schemaVersion != 1 || !value.readOnly || value.scenes == null || value.scenes.Length == 0)
                throw new ArgumentException("Invalid manuscript review catalog.");
            var labels = new HashSet<string>(StringComparer.Ordinal);
            foreach (var scene in value.scenes)
            {
                if (scene == null || string.IsNullOrWhiteSpace(scene.npc) || string.IsNullOrWhiteSpace(scene.title) ||
                    string.IsNullOrWhiteSpace(scene.sourceLabel) || !labels.Add(scene.npc + ":" + scene.sourceLabel) || scene.rows == null || scene.rows.Length == 0)
                    throw new ArgumentException("Invalid source manuscript entry.");
                foreach (var row in scene.rows)
                    if (row == null || row.text == null || string.IsNullOrWhiteSpace(row.source) || (row.page <= 0 && row.line <= 0))
                        throw new ArgumentException("Manuscript row lacks source coordinates.");
            }
            return value;
        }
    }

    /// <summary>Source reader only. Authoring labels are never Save IDs; no RunState or production loader dependency.</summary>
    public sealed class NpcManuscriptBrowser : MonoBehaviour
    {
        public GameTypography typography;
        [field: NonSerialized] public ManuscriptReviewCatalog Catalog { get; private set; }
        [field: NonSerialized] public ManuscriptReviewEntry Selected { get; private set; }
        public IReadOnlyList<string> Npcs => npcs.AsReadOnly();
        public IReadOnlyList<string> Pages => pages.AsReadOnly();
        public int VisibleSceneCount => filtered.Count;
        public string CurrentText => pages.Count == 0 ? "" : pages[pageIndex];
        public int DrawCount { get; private set; }
        public bool TextFits { get; private set; } = true;
        public string Failure { get; private set; } = "";
        private readonly List<string> npcs = new List<string>();
        private readonly List<string> pages = new List<string>();
        private readonly List<int> filtered = new List<int>();
        private string selectedNpc, query = "";
        private int listPage, pageIndex;
        private int selectedSceneIndex = -1;
        private GUIStyle title, label, small, story, button;
        private Texture2D rounded;
        private const float W = 1100, H = 660, BodyWidth = 992, BodyHeight = 385;
        private const int PerListPage = 12;

        private void OnEnable()
        {
            if(!Application.isPlaying)return;
            try
            {
                typography.Validate();
                var asset = Resources.Load<TextAsset>("ManuscriptReview/NpcCatalog");
                if (asset == null) throw new InvalidOperationException("Manuscript source catalog is missing.");
                Catalog = ManuscriptReviewCatalog.Parse(asset.text);
                npcs.Clear();pages.Clear();
                foreach (var item in Catalog.scenes) if (!npcs.Contains(item.npc)) npcs.Add(item.npc);
                // Rebuild nonserialized caches after a script reload; preserve only source indices.
                Selected=selectedSceneIndex>=0 && selectedSceneIndex<Catalog.scenes.Length?Catalog.scenes[selectedSceneIndex]:null;
                if(string.IsNullOrEmpty(selectedNpc))selectedNpc=npcs[0];
                Filter();
            }
            catch (Exception error) { Failure = error.Message; Debug.LogError("[UDT3] Manuscript reader failed: " + Failure); }
        }
        public void SelectNpc(int index)
        {
            if (index < 0 || index >= npcs.Count) throw new ArgumentOutOfRangeException(nameof(index));
            selectedNpc = npcs[index]; Selected = null; selectedSceneIndex=-1; pages.Clear(); query = ""; listPage = 0; Filter();
        }
        public void SelectScene(int index)
        {
            if (Catalog == null || index < 0 || index >= Catalog.scenes.Length) throw new ArgumentOutOfRangeException(nameof(index));
            selectedSceneIndex=index; Selected = Catalog.scenes[index]; selectedNpc = Selected.npc; pageIndex = 0; pages.Clear();
        }
        public void SetPage(int index)
        {
            if (index < 0 || index >= pages.Count) throw new ArgumentOutOfRangeException(nameof(index));
            pageIndex = index;
        }
        public void Back() { Selected = null; selectedSceneIndex=-1; pages.Clear(); Filter(); }
        public static string SourceText(ManuscriptReviewEntry scene)
        {
            var text = new StringBuilder();
            for (int i = 0; i < scene.rows.Length; i++) { if (i > 0) text.Append('\n'); text.Append(scene.rows[i].text); }
            return text.ToString();
        }
        public bool ValidatePagination()
        {
            if(Selected==null || pages.Count==0 || string.Concat(pages)!=SourceText(Selected))return false;
            foreach(var page in pages)if(story.CalcHeight(new GUIContent(page),BodyWidth)>BodyHeight+1)return false;
            return true;
        }
        private void Filter()
        {
            filtered.Clear();
            for (int i = 0; i < Catalog.scenes.Length; i++)
            {
                var scene = Catalog.scenes[i];
                if (scene.npc == selectedNpc && (string.IsNullOrEmpty(query) ||
                    (scene.title + " " + scene.sourceLabel).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)) filtered.Add(i);
            }
            listPage = Mathf.Clamp(listPage, 0, Math.Max(0, (filtered.Count - 1) / PerListPage));
        }
        private void Styles()
        {
            if (label != null) return;
            label = typography.CreateStyle(GUI.skin.label, GameTextRole.Interface);
            label.fontSize = 14; label.wordWrap = true; label.normal.textColor = new Color(.20f,.25f,.29f);
            title = new GUIStyle(label) { font = typography.TitleFont, fontSize = 14};
            small = new GUIStyle(label) { fontSize = 14};
            story = new GUIStyle(label) { font = typography.StoryFont, fontSize = 16};
            rounded = new Texture2D(32,32,TextureFormat.RGBA32,false);
            for (int y=0;y<32;y++) for(int x=0;x<32;x++)
            {
                float cx=Mathf.Clamp(x,8,23),cy=Mathf.Clamp(y,8,23);
                rounded.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(8.5f-Vector2.Distance(new Vector2(x,y),new Vector2(cx,cy)))));
            }
            rounded.Apply();
            button = new GUIStyle(label) { alignment=TextAnchor.MiddleCenter, padding=new RectOffset(10,10,4,4), border=new RectOffset(9,9,9,9) };
            button.normal.background=rounded; button.hover.background=rounded; button.active.background=rounded;
        }
        private void Paginate()
        {
            if (Selected == null || pages.Count != 0) return;
            string text = SourceText(Selected);
            int offset = 0;
            while (offset < text.Length)
            {
                int low=1,high=text.Length-offset,best=0;
                while(low<=high)
                {
                    int mid=(low+high)/2;
                    if (story.CalcHeight(new GUIContent(text.Substring(offset,mid)),BodyWidth)<=BodyHeight)
                    { best=mid;low=mid+1; } else high=mid-1;
                }
                if(best<=0) throw new InvalidOperationException("Manuscript page cannot fit one character.");
                if(offset+best<text.Length)
                {
                    // Prefer a source line boundary; never insert, strip, or rewrite dialogue.
                    int line=text.LastIndexOf('\n',offset+best-1,best);
                    if(line>=offset && line-offset+1>best/2)best=line-offset+1;
                    if(char.IsHighSurrogate(text[offset+best-1]))best--;
                }
                pages.Add(text.Substring(offset,best));offset+=best;
            }
            if(pages.Count==0)pages.Add("");
            pageIndex=Mathf.Clamp(pageIndex,0,pages.Count-1);
        }
        private void Text(Rect rect,string text,GUIStyle style)
        {
            GUI.Label(rect,text,style);
            if(Event.current.type==EventType.Repaint && style.CalcHeight(new GUIContent(text),rect.width)>rect.height+2)TextFits=false;
        }
        private bool Button(Rect rect,string text,bool accent=false)
        {
            Color old=GUI.backgroundColor;
            GUI.backgroundColor=accent?new Color(.65f,.83f,.77f):new Color(.89f,.91f,.93f);
            if(rect.Contains(Event.current.mousePosition))GUI.backgroundColor*=.94f;
            bool result=GUI.Button(rect,text,button);GUI.backgroundColor=old;return result;
        }
        private void OnGUI()
        {
            if(Catalog==null){GUI.Label(new Rect(20,20,900,100),Failure);return;}
            Styles();Paginate();
            var old=GUI.matrix;float scale=Mathf.Min(Screen.width/W,Screen.height/H);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-W*scale)/2,(Screen.height-H*scale)/2),Quaternion.identity,new Vector3(scale,scale,1));
            if(Event.current.type==EventType.Repaint){DrawCount++;TextFits=true;}
            var color=GUI.color;GUI.color=new Color(.95f,.95f,.92f);GUI.DrawTexture(new Rect(0,0,W,H),Texture2D.whiteTexture);GUI.color=color;
            Text(new Rect(30,16,1040,40),"13인 생활대화 · 승인 원문 확인",title);
            Text(new Rect(30,60,1040,32),"원문 읽기 전용 · 분기와 조건을 함께 표시합니다. 생활 진행과 저장에는 반영되지 않습니다.",small);
            if(Selected==null)DrawList();else DrawSource();
            GUI.matrix=old;
        }
        private void DrawList()
        {
            for(int i=0;i<npcs.Count;i++)if(Button(new Rect(30+i*80,102,73,38),npcs[i],selectedNpc==npcs[i]))SelectNpc(i);
            Text(new Rect(30,155,150,34),selectedNpc+" · 원고 찾기",label);
            string next=GUI.TextField(new Rect(180,150,450,36),query,50,button);
            if(next!=query){query=next;listPage=0;Filter();}
            Text(new Rect(660,155,400,32),filtered.Count+"개 · "+(listPage+1)+" / "+Math.Max(1,(filtered.Count+11)/12),small);
            for(int i=listPage*PerListPage;i<Math.Min(filtered.Count,(listPage+1)*PerListPage);i++)
            {
                int pos=i%PerListPage,index=filtered[i];var scene=Catalog.scenes[index];
                if(Button(new Rect(30+(pos%4)*264,205+(pos/4)*116,250,102),scene.title+"\n"+scene.sourceLabel)){SelectScene(index);break;}
            }
            Text(new Rect(30,555,1040,36),"선택지의 응답과 제작 메모도 원문 순서로 수록했습니다. 조건이 충족됐다는 뜻은 아닙니다.",small);
            bool enabled=GUI.enabled;
            GUI.enabled=listPage>0;if(Button(new Rect(30,606,180,38),"이전 목록"))listPage--;
            GUI.enabled=(listPage+1)*PerListPage<filtered.Count;if(Button(new Rect(890,606,180,38),"다음 목록",true))listPage++;
            GUI.enabled=enabled;
        }
        private void DrawSource()
        {
            Text(new Rect(30,102,1040,68),Selected.npc+" · "+Selected.title,title);
            Text(new Rect(30,172,1040,26),Selected.sourceLabel+" · "+(pageIndex+1)+" / "+pages.Count+" 쪽",small);
            Color old=GUI.backgroundColor;GUI.backgroundColor=new Color(1,1,1,.85f);GUI.Box(new Rect(30,207,1040,BodyHeight+20),GUIContent.none,button);GUI.backgroundColor=old;
            Text(new Rect(54,217,BodyWidth,BodyHeight),CurrentText,story);
            if(Button(new Rect(30,617,160,32),"원고 목록")){Back();return;}
            bool enabled=GUI.enabled;
            GUI.enabled=pageIndex>0;if(Button(new Rect(635,617,190,32),"이전 쪽"))pageIndex--;
            GUI.enabled=pageIndex+1<pages.Count;if(Button(new Rect(840,617,230,32),"다음 쪽",true))pageIndex++;
            GUI.enabled=enabled;
        }
        private void OnDestroy(){if(rounded!=null)Destroy(rounded);}
    }
}
