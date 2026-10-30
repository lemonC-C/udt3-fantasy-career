using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.ExplorationPreview
{
    /// <summary>Map renderer and detached movement review. Never owns an outing or opens a save.</summary>
    public sealed class ExplorationTilemapPreview : MonoBehaviour
    {
        public GameTypography typography;
        public ExplorationPreviewTheme theme;
        [Range(1, 8)] public float walkingSpeed = 4;
        public PreviewMapId initialMap = PreviewMapId.EastPasture;
        public PreviewMapId CurrentMap { get; private set; }
        public Vector2 Position { get; private set; }
        public float DistanceWalked { get; private set; }
        public int MapTransitions { get; private set; }
        public bool Initialized => mapRoot != null;
        public bool EmbeddedMode { get; private set; }
        public RenderTexture EmbeddedTexture { get; private set; }
        private const int EmbeddedLayer = 31;
        private GameObject mapRoot, uiRoot, player;
        private Camera viewCamera;
        private Text heading, routeText, instruction;
        private ExplorationPreviewJoystick joystick;
        private RectTransform worldMapPanel;
        private bool worldMapOpen;
        public bool IsWorldMapOpen => worldMapOpen;
        private readonly List<Object> generated = new List<Object>();
        private Sprite square, disc, panelSprite;
        private Tile grass, path, edge;
        private bool focused = true;

        private void Start() { if (!Initialized) InitializePreview(); }
        public void InitializeEmbedded(GameTypography font)
        {
            if (Initialized && !EmbeddedMode)
                throw new System.InvalidOperationException("독립 검토 화면은 본편 지도 렌더러로 전환할 수 없습니다.");
            EmbeddedMode = true;
            typography = font;
            InitializePreview();
        }
        public void InitializePreview()
        {
            if (Initialized) return;
            square = MakeSprite(false); disc = MakeSprite(true); panelSprite=MakePanelSprite();
            grass = MakeTile(theme!=null&&theme.ground!=null?theme.ground:square, theme!=null?theme.groundTint:new Color(.57f,.70f,.43f));
            path = MakeTile(theme!=null&&theme.path!=null?theme.path:square, theme!=null?theme.pathTint:new Color(.85f,.73f,.50f));
            edge = MakeTile(theme!=null&&theme.blockedGround!=null?theme.blockedGround:square, theme!=null?theme.blockedTint:new Color(.24f,.35f,.27f));
            mapRoot = new GameObject("01 지형 · 바닥 / 길 / 장애물"); mapRoot.transform.SetParent(transform);
            if (EmbeddedMode) mapRoot.layer = EmbeddedLayer;
            var cameraObject = new GameObject("02 탐방 카메라"); cameraObject.transform.SetParent(transform);
            viewCamera = cameraObject.AddComponent<Camera>(); viewCamera.orthographic = true; viewCamera.orthographicSize = 8.5f;
            viewCamera.clearFlags = CameraClearFlags.SolidColor; viewCamera.backgroundColor = new Color(.16f,.23f,.19f);
            if (EmbeddedMode)
            {
                cameraObject.layer = EmbeddedLayer;
                viewCamera.cullingMask = 1 << EmbeddedLayer;
                EmbeddedTexture = new RenderTexture(1600, 900, 16)
                { name = "탐방 지도 · 본편 표시", filterMode = FilterMode.Bilinear };
                EmbeddedTexture.Create();
                viewCamera.targetTexture = EmbeddedTexture;
                viewCamera.aspect = 16f / 9f;
            }
            else viewCamera.tag = "MainCamera";
            player = new GameObject("03 플레이어 · 임시 표식"); player.transform.SetParent(transform);
            if (EmbeddedMode) player.layer = EmbeddedLayer;
            var shadow = Marker("그림자", player.transform, new Vector3(0,-.18f,.01f), new Vector2(.8f,.35f), new Color(0,0,0,.22f)); shadow.sortingOrder=99;
            var body = Marker("몸",player.transform,Vector3.zero,new Vector2(.62f,.85f),new Color(.96f,.89f,.65f));body.sortingOrder=100;
            var head = Marker("머리",player.transform,new Vector3(0,.35f,-.01f),new Vector2(.55f,.55f),new Color(.40f,.28f,.20f));head.sortingOrder=101;
            if (!EmbeddedMode) BuildUi();
            LoadMap(initialMap,new Vector2(20.5f,12.5f));
        }
        public void SetEmbeddedPose(PreviewMapId id, int tileX, int tileY)
        {
            if (!EmbeddedMode || !Initialized) return;
            var position = new Vector2(tileX + .5f, tileY + .5f);
            if (CurrentMap != id) LoadMap(id, position);
            Position = position;
            SyncVisuals(true);
        }
        private Sprite MakeSprite(bool circle)
        {
            var texture = new Texture2D(32,32,TextureFormat.RGBA32,false) { filterMode=FilterMode.Bilinear, wrapMode=TextureWrapMode.Clamp };
            var pixels = new Color[32*32];
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                float a=circle?Mathf.Clamp01((15.5f-Vector2.Distance(new Vector2(x,y),new Vector2(15.5f,15.5f)))*1.5f):1;
                pixels[y*32+x]=new Color(1,1,1,a);
            }
            texture.SetPixels(pixels);texture.Apply();generated.Add(texture);
            var sprite=Sprite.Create(texture,new Rect(0,0,32,32),new Vector2(.5f,.5f),32);generated.Add(sprite);return sprite;
        }
        private Tile MakeTile(Sprite sprite,Color color)
        { var tile=ScriptableObject.CreateInstance<Tile>();tile.sprite=sprite;tile.color=color;generated.Add(tile);return tile; }
        private Sprite MakePanelSprite()
        {
            var texture=new Texture2D(32,32,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear};var pixels=new Color[1024];
            for(int y=0;y<32;y++)for(int x=0;x<32;x++)
            {
                var q=new Vector2(Mathf.Max(Mathf.Abs(x-15.5f)-6,0),Mathf.Max(Mathf.Abs(y-15.5f)-6,0));
                pixels[y*32+x]=new Color(1,1,1,Mathf.Clamp01(9.5f-q.magnitude));
            }
            texture.SetPixels(pixels);texture.Apply();generated.Add(texture);
            var sprite=Sprite.Create(texture,new Rect(0,0,32,32),new Vector2(.5f,.5f),32,0,SpriteMeshType.FullRect,new Vector4(10,10,10,10));generated.Add(sprite);return sprite;
        }
        private SpriteRenderer Marker(string title,Transform parent,Vector3 position,Vector2 scale,Color color)
        {
            var go=new GameObject(title);go.transform.SetParent(parent);go.transform.localPosition=position;go.transform.localScale=scale;
            if (EmbeddedMode) go.layer = EmbeddedLayer;
            var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=disc;renderer.color=color;return renderer;
        }
        private void LoadMap(PreviewMapId id,Vector2 spawn)
        {
            for(int i=mapRoot.transform.childCount-1;i>=0;i--) { var child=mapRoot.transform.GetChild(i).gameObject;child.SetActive(false);DestroyOwned(child); }
            CurrentMap=id;Position=spawn;
            var grid=new GameObject("Grid · "+ExplorationPreviewMap.DisplayName(id));grid.transform.SetParent(mapRoot.transform);grid.AddComponent<Grid>();
            if (EmbeddedMode) grid.layer = EmbeddedLayer;
            var floorObject=new GameObject("Ground · 바닥과 길");floorObject.transform.SetParent(grid.transform);
            if (EmbeddedMode) floorObject.layer = EmbeddedLayer;
            var floor=floorObject.AddComponent<Tilemap>();floorObject.AddComponent<TilemapRenderer>().sortingOrder=0;
            var borderObject=new GameObject("Boundary · 통과 불가");borderObject.transform.SetParent(grid.transform);
            if (EmbeddedMode) borderObject.layer = EmbeddedLayer;
            var boundary=borderObject.AddComponent<Tilemap>();borderObject.AddComponent<TilemapRenderer>().sortingOrder=1;
            for(int y=0;y<ExplorationPreviewMap.Height;y++)for(int x=0;x<ExplorationPreviewMap.Width;x++)
            {
                var cell=new Vector3Int(x,y,0);bool walkable=ExplorationPreviewMap.IsWalkable(id,x,y);
                if(walkable)
                {
                    floor.SetTile(cell,ExplorationPreviewMap.IsPath(id,x,y)?path:grass);
                    if(!ExplorationPreviewMap.IsPath(id,x,y) && (x*13+y*29)%23==0)
                        Marker("풀",grid.transform,new Vector3(x+.5f,y+.5f,0),new Vector2(.18f,.12f),new Color(.79f,.83f,.52f)).sortingOrder=2;
                }
                else
                {
                    boundary.SetTile(cell,edge);
                    if((x+y)%3==0)
                    {
                        var shrub=Marker("수풀 · 통과 불가",grid.transform,new Vector3(x+.5f,y+.5f,0),new Vector2(1.25f,1.15f),theme!=null?theme.shrubTint:new Color(.32f,.48f,.32f));
                        if(theme!=null&&theme.shrub!=null)shrub.sprite=theme.shrub;
                        shrub.sortingOrder=3;
                    }
                }
            }
            foreach(PreviewExit exit in System.Enum.GetValues(typeof(PreviewExit)))
                if(ExplorationPreviewMap.TryExit(id,exit,out var next))
                {
                    Vector2 p=ExplorationPreviewMap.SpawnForEntry(id,exit);
                    var sign=Marker("출구 · "+ExplorationPreviewMap.DisplayName(next),grid.transform,p,new Vector2(.65f,.65f),new Color(1,.89f,.46f));sign.sortingOrder=5;
                }
            if (heading != null) heading.text=ExplorationPreviewMap.DisplayName(CurrentMap);
            UpdateRoute();SyncVisuals(true);
            if(worldMapOpen)RefreshWorldMap();
        }
        private void Update()
        {
            if(EmbeddedMode||!Initialized||!focused)return;
            if(Keyboard.current!=null&&Keyboard.current.mKey.wasPressedThisFrame)ToggleWorldMap();
            if(worldMapOpen)return;
            Vector2 input=joystick==null?Vector2.zero:joystick.Direction;
            var key=Keyboard.current;
            if(key!=null)
            {
                input.x+=(key.dKey.isPressed||key.rightArrowKey.isPressed?1:0)-(key.aKey.isPressed||key.leftArrowKey.isPressed?1:0);
                input.y+=(key.wKey.isPressed||key.upArrowKey.isPressed?1:0)-(key.sKey.isPressed||key.downArrowKey.isPressed?1:0);
            }
            MoveForReview(Vector2.ClampMagnitude(input,1),Mathf.Min(Time.unscaledDeltaTime,.1f));SyncVisuals(false);
        }
        public void MoveForReview(Vector2 input,float seconds)
        {
            if(EmbeddedMode||!Initialized||worldMapOpen||seconds<=0||!float.IsFinite(seconds)||!float.IsFinite(input.x)||!float.IsFinite(input.y))return;
            Vector2 delta=Vector2.ClampMagnitude(input,1)*walkingSpeed*Mathf.Min(seconds,.1f);
            int steps=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.1f));delta/=steps;
            for(int i=0;i<steps;i++)
            {
                var before=Position;
                if(CanOccupy(Position+new Vector2(delta.x,0)))Position+=new Vector2(delta.x,0);
                if(CanOccupy(Position+new Vector2(0,delta.y)))Position+=new Vector2(0,delta.y);
                DistanceWalked+=Vector2.Distance(before,Position);
                if(TryCrossExit())break;
            }
        }
        public bool CanOccupy(Vector2 position)
        {
            const float radius=.22f;
            int left=Mathf.FloorToInt(position.x-radius),right=Mathf.FloorToInt(position.x+radius);
            int bottom=Mathf.FloorToInt(position.y-radius),top=Mathf.FloorToInt(position.y+radius);
            return ExplorationPreviewMap.IsWalkable(CurrentMap,left,bottom)&&ExplorationPreviewMap.IsWalkable(CurrentMap,right,bottom)&&
                ExplorationPreviewMap.IsWalkable(CurrentMap,left,top)&&ExplorationPreviewMap.IsWalkable(CurrentMap,right,top);
        }
        private bool TryCrossExit()
        {
            var p=Position;bool atEdge=p.x<.4f||p.y<.4f||p.x>ExplorationPreviewMap.Width-.4f||p.y>ExplorationPreviewMap.Height-.4f;
            if(!atEdge||!ExplorationPreviewMap.IsExitCell(CurrentMap,Mathf.FloorToInt(p.x),Mathf.FloorToInt(p.y),out var exit)||!ExplorationPreviewMap.TryExit(CurrentMap,exit,out var next))return false;
            MapTransitions++;LoadMap(next,ExplorationPreviewMap.SpawnForEntry(next,Opposite(exit)));return true;
        }
        public static PreviewExit Opposite(PreviewExit exit)=>exit==PreviewExit.North?PreviewExit.South:exit==PreviewExit.South?PreviewExit.North:exit==PreviewExit.East?PreviewExit.West:PreviewExit.East;
        public void RestartPreview(){DistanceWalked=0;MapTransitions=0;joystick?.ResetInput();LoadMap(initialMap,new Vector2(20.5f,12.5f));}
        private void SyncVisuals(bool immediate)
        {
            player.transform.position=new Vector3(Position.x,Position.y,-1);
            float halfY=viewCamera.orthographicSize,halfX=Mathf.Min(ExplorationPreviewMap.Width*.5f,halfY*viewCamera.aspect);
            var target=new Vector3(Mathf.Clamp(Position.x,halfX,ExplorationPreviewMap.Width-halfX),Mathf.Clamp(Position.y,halfY,ExplorationPreviewMap.Height-halfY),-10);
            viewCamera.transform.position=immediate?target:Vector3.Lerp(viewCamera.transform.position,target,1-Mathf.Exp(-9*Time.unscaledDeltaTime));
        }
        private void UpdateRoute()
        {
            if (routeText == null) return;
            var labels=new List<string>();foreach(PreviewExit e in System.Enum.GetValues(typeof(PreviewExit)))
                if(ExplorationPreviewMap.TryExit(CurrentMap,e,out var n))labels.Add((e==PreviewExit.North?"북":e==PreviewExit.East?"동":e==PreviewExit.South?"남":"서")+"  "+ExplorationPreviewMap.DisplayName(n));
            routeText.text=string.Join("     ·     ",labels);
        }
        private void BuildUi()
        {
            uiRoot=new GameObject("04 안내 · 이동 조이스틱",typeof(RectTransform));uiRoot.transform.SetParent(transform);
            var canvas=uiRoot.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=1000;
            var scaler=uiRoot.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            uiRoot.AddComponent<GraphicRaycaster>();
            var eventObject=new GameObject("05 입력 이벤트");eventObject.transform.SetParent(transform);eventObject.AddComponent<EventSystem>();eventObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            var top=Panel("현재 필드",new Vector2(.5f,1),new Vector2(0,-62),new Vector2(1100,90),new Color(.99f,.97f,.90f,.95f));
            heading=Label(top,"동쪽 초장",24,new Vector2(0,18),new Vector2(1050,34));
            routeText=Label(top,"",17,new Vector2(0,-20),new Vector2(1050,30));
            var footer=Panel("조작 안내",new Vector2(.5f,0),new Vector2(0,53),new Vector2(940,65),new Color(.99f,.97f,.90f,.94f));
            instruction=Label(footer,"방향키 · WASD · 조이스틱으로 이동  /  노란 출구로 다음 필드",18,Vector2.zero,new Vector2(900,52));
            var pad=Panel("이동 조이스틱",Vector2.zero,new Vector2(140,150),new Vector2(190,190),new Color(.99f,.97f,.90f,.45f));
            var image=pad.GetComponent<Image>();image.sprite=disc;
            var knob=new GameObject("손잡이",typeof(RectTransform));knob.transform.SetParent(pad,false);var knobRect=knob.GetComponent<RectTransform>();knobRect.sizeDelta=new Vector2(68,68);
            var knobImage=knob.AddComponent<Image>();knobImage.sprite=disc;knobImage.color=new Color(.97f,.91f,.71f,.95f);knobImage.raycastTarget=false;
            joystick=pad.gameObject.AddComponent<ExplorationPreviewJoystick>();joystick.handle=knobRect;
            var mapButton=Panel("전체 지도 열기",new Vector2(1,1),new Vector2(-150,-60),new Vector2(210,64),new Color(.99f,.97f,.90f,.95f));
            mapButton.GetComponent<Image>().raycastTarget=true;
            mapButton.gameObject.AddComponent<Button>().onClick.AddListener(ToggleWorldMap);
            Label(mapButton,"전체 지도 · M",20,Vector2.zero,new Vector2(190,55));
            worldMapPanel=Panel("전체 필드 지도",new Vector2(.5f,.5f),Vector2.zero,new Vector2(1460,940),new Color(.99f,.97f,.90f,.99f));
            worldMapPanel.GetComponent<Image>().raycastTarget=true;
            worldMapPanel.gameObject.SetActive(false);
        }
        public void ToggleWorldMap()
        {
            if(worldMapPanel==null)return;
            worldMapOpen=!worldMapOpen;joystick?.ResetInput();
            worldMapPanel.gameObject.SetActive(worldMapOpen);
            if(worldMapOpen){worldMapPanel.SetAsLastSibling();RefreshWorldMap();}
        }
        private void RefreshWorldMap()
        {
            for(int i=worldMapPanel.childCount-1;i>=0;i--){var child=worldMapPanel.GetChild(i).gameObject;child.SetActive(false);DestroyOwned(child);}
            Label(worldMapPanel,"탐방 지역 연결도",26,new Vector2(0,425),new Vector2(1200,44));
            Label(worldMapPanel,"현재 위치는 노란색 · 맞닿은 지역의 출입구로 이동",18,new Vector2(0,385),new Vector2(1200,35));
            const float sx=188,sy=79;const float offsetY=-12;
            foreach(var map in ExplorationPreviewMap.Definitions)
                foreach(var direction in new[]{PreviewExit.East,PreviewExit.North})
                    if(ExplorationPreviewMap.TryExit(map.Id,direction,out var next))
                    {
                        var other=ExplorationPreviewMap.Definition(next);
                        var at=((Vector2)map.Coordinate+(Vector2)other.Coordinate)*.5f;
                        Panel("연결",new Vector2(.5f,.5f),new Vector2(at.x*sx,at.y*sy+offsetY),direction==PreviewExit.East?new Vector2(sx,4):new Vector2(4,sy),new Color(.50f,.57f,.45f),worldMapPanel);
                    }
            foreach(var map in ExplorationPreviewMap.Definitions)
            {
                Color color=map.Id==CurrentMap?new Color(1,.88f,.46f):map.Biome==PreviewBiome.Pasture?new Color(.82f,.88f,.71f):map.Biome==PreviewBiome.Forest?new Color(.68f,.79f,.65f):new Color(.86f,.84f,.76f);
                var cell=Panel("지역 · "+map.Id,new Vector2(.5f,.5f),new Vector2(map.Coordinate.x*sx,map.Coordinate.y*sy+offsetY),new Vector2(174,65),color,worldMapPanel);
                string caption=map.Name+(string.IsNullOrEmpty(map.Difficulty)?"":"\n"+map.Difficulty);
                if(!string.IsNullOrEmpty(map.Note))caption+="\n"+map.Note;
                Label(cell,caption,17,Vector2.zero,new Vector2(164,61));
            }
            var close=Panel("전체 지도 닫기",new Vector2(.5f,.5f),new Vector2(0,-425),new Vector2(210,48),new Color(.88f,.90f,.82f),worldMapPanel);
            close.GetComponent<Image>().raycastTarget=true;close.gameObject.AddComponent<Button>().onClick.AddListener(ToggleWorldMap);
            Label(close,"닫기 · M",19,Vector2.zero,new Vector2(195,44));
        }
        private RectTransform Panel(string title,Vector2 anchor,Vector2 position,Vector2 size,Color color,Transform parent=null)
        {
            var go=new GameObject(title,typeof(RectTransform));go.transform.SetParent(parent!=null?parent:uiRoot.transform,false);var rect=go.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=anchor;rect.anchoredPosition=position;rect.sizeDelta=size;
            var image=go.AddComponent<Image>();image.sprite=panelSprite;image.type=Image.Type.Sliced;image.color=color;image.raycastTarget=title=="이동 조이스틱";return rect;
        }
        private Text Label(RectTransform parent,string text,int size,Vector2 position,Vector2 dimensions)
        {
            var go=new GameObject(text,typeof(RectTransform));go.transform.SetParent(parent,false);var rect=go.GetComponent<RectTransform>();rect.anchoredPosition=position;rect.sizeDelta=dimensions;
            var label=go.AddComponent<Text>();label.font=typography!=null?typography.InterfaceFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.text=text;label.fontSize=size;label.alignment=TextAnchor.MiddleCenter;label.color=new Color(.20f,.28f,.22f);label.raycastTarget=false;return label;
        }
        private void OnApplicationFocus(bool value){focused=value;if(!value)joystick?.ResetInput();}
        private void OnApplicationPause(bool value){if(value)joystick?.ResetInput();}
        private static void DestroyOwned(Object value){if(Application.isPlaying)Destroy(value);else DestroyImmediate(value);}
        private void OnDestroy()
        {
            if (EmbeddedTexture != null)
            {
                if (viewCamera != null) viewCamera.targetTexture = null;
                EmbeddedTexture.Release();
                DestroyOwned(EmbeddedTexture);
                EmbeddedTexture = null;
            }
            foreach(var item in generated)if(item!=null)DestroyOwned(item);
            generated.Clear();
        }
    }
}
