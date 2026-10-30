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
        [Header("한 칸 이동 · 초당 타일 수")]
        [Range(1, 8)] public float walkingSpeed = 3.6f;
        [Header("카메라 · 작을수록 가깝게 표시")]
        [Range(3, 10)] public float cameraOrthographicSize = 5.5f;
        [Header("바닥 한 칸 경계 · 길과 장식 사이")]
        public bool showTileBoundaries = true;
        public Color tileBoundaryColor = new Color(.24f, .31f, .18f, .18f);
        [Range(.005f, .04f)] public float tileBoundaryWidth = .014f;
        public PreviewMapId initialMap = PreviewMapId.EastPasture;
        public PreviewMapId CurrentMap { get; private set; }
        public int CurrentLayoutVersion { get; private set; } = 3;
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
        private ExplorationDirectionalPad directionalPad;
        private readonly ExplorationCardinalKeyboard keyboardInput = new ExplorationCardinalKeyboard();
        private float reviewStepCooldown;
        public float TileStepSeconds => 1f / Mathf.Clamp(walkingSpeed, 1, 8);
        public bool IsVisualStepInFlight => visualStepActive && Time.unscaledTime-visualStepStarted < TileStepSeconds-.0001f;
        [Header("플레이어 · 흰색 둥근 입체 인형")]
        public bool useWhiteMannequin=true;
        public Color mannequinColor=new Color(.96f,.955f,.93f,1);
        [Range(.5f,1.5f)] public float mannequinScale=1;
        private RectTransform worldMapPanel;
        private RectTransform returnConfirmationPanel;
        private PreviewExit pendingReturnExit;
        private bool worldMapOpen;
        public bool IsWorldMapOpen => worldMapOpen;
        public bool IsReturnConfirmationOpen { get; private set; }
        private readonly List<Object> generated = new List<Object>();
        private Sprite square, disc, panelSprite;
        private Transform mannequinRoot,leftArm,rightArm,leftLeg,rightLeg;
        private Material mannequinMaterial;
        private readonly List<MeshRenderer> mannequinParts=new List<MeshRenderer>();
        private float gaitWeight,gaitPhase;
        private int mannequinAnimationFrame=-1;
        private ExplorationPreviewTheme activeTheme;
        private readonly Dictionary<PreviewMapId, ExplorationPreviewTheme> resourceThemes = new Dictionary<PreviewMapId, ExplorationPreviewTheme>();
        private TilePalette defaultPalette;
        private readonly Dictionary<ExplorationPreviewTheme, TilePalette> palettes = new Dictionary<ExplorationPreviewTheme, TilePalette>();
        private SpriteRenderer playerShadow, playerBody, playerHead, playerArtwork;
        private Vector2 visualPosition, visualStepFrom;
        private float visualStepStarted;
        private bool visualStepActive, hasEmbeddedPose;
        private Material tileBoundaryMaterial;
        private Mesh tileBoundaryMesh;
        private int playerDirection;
        private bool ArtworkActive => activeTheme != null && activeTheme.useArtwork && activeTheme.artworkMap == CurrentMap;
        private bool WaterArtworkActive => ArtworkActive && IsWaterArtworkMap(CurrentMap) && activeTheme.shorelineBlendMaterial != null;
        private static bool IsWaterArtworkMap(PreviewMapId id) => id == PreviewMapId.Lake || id == PreviewMapId.DividedSea;
        private bool focused = true;

        private sealed class TilePalette
        {
            public Tile[] Ground;
            public Tile Path, Blocked;
            public Tile[] BlendedPaths, ShorelineGround;
        }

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
            mapRoot = new GameObject("01 지형 · 바닥 / 길 / 장애물"); mapRoot.transform.SetParent(transform);
            if (EmbeddedMode) mapRoot.layer = EmbeddedLayer;
            var cameraObject = new GameObject("02 탐방 카메라"); cameraObject.transform.SetParent(transform);
            viewCamera = cameraObject.AddComponent<Camera>(); viewCamera.orthographic = true; viewCamera.orthographicSize = cameraOrthographicSize;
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
            playerShadow = Marker("그림자", player.transform, new Vector3(0,-.18f,.01f), new Vector2(.8f,.35f), new Color(0,0,0,.22f)); playerShadow.sortingOrder=99;
            playerBody = Marker("몸",player.transform,Vector3.zero,new Vector2(.62f,.85f),new Color(.96f,.89f,.65f));playerBody.sortingOrder=100;
            playerHead = Marker("머리",player.transform,new Vector3(0,.35f,-.01f),new Vector2(.55f,.55f),new Color(.40f,.28f,.20f));playerHead.sortingOrder=101;
            playerArtwork = Marker("플레이어 · 방향별 그림",player.transform,Vector3.zero,Vector2.one,Color.white);
            playerArtwork.enabled = false;
            BuildWhiteMannequin();
            if (!EmbeddedMode) BuildUi();
            LoadMap(initialMap,new Vector2(20.5f,12.5f));
        }
        public Vector3 EmbeddedViewportPoint(Vector3 world)=>viewCamera.WorldToViewportPoint(world);
        public void SetEmbeddedPose(PreviewMapId id, int tileX, int tileY, int layoutVersion = 3)
        {
            if (!EmbeddedMode || !Initialized) return;
            var position = new Vector2(tileX + .5f, tileY + .5f);
            if (layoutVersion < 1 || layoutVersion > 3) throw new System.ArgumentOutOfRangeException(nameof(layoutVersion));
            if (CurrentLayoutVersion != layoutVersion) { CurrentLayoutVersion=layoutVersion;LoadMap(id,position);hasEmbeddedPose=true;return; }
            if (!hasEmbeddedPose)
            {
                hasEmbeddedPose=true;
                if(CurrentMap!=id)LoadMap(id,position);
                Position=position;visualStepActive=false;SyncVisuals(true);return;
            }
            if (CurrentMap != id) { LoadMap(id, position); return; }
            var delta = position - Position;
            if (delta.sqrMagnitude > .0001f)
            {
                FaceCommittedMovement(delta);
                // Interpolate only an adjacent, already committed step. Restores and field changes snap.
                visualStepActive = Mathf.Abs(delta.x) + Mathf.Abs(delta.y) <= 1.01f;
                visualStepFrom = Position;
                visualPosition = Position;
                // Carry only normal sub-frame completion error. A slow frame or pause
                // must not make the next, newly committed tile already finished.
                float overshoot=Time.unscaledTime-(visualStepStarted+TileStepSeconds);
                float carryLimit=Mathf.Min(Time.unscaledDeltaTime,TileStepSeconds*.1f);
                bool continuous=visualStepStarted>0 && overshoot>=0 && overshoot<=carryLimit+.0001f;
                visualStepStarted=continuous?Time.unscaledTime-overshoot:Time.unscaledTime;
            }
            Position = position;
            SyncVisuals(delta.sqrMagnitude > .0001f && !visualStepActive);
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
        private ExplorationPreviewTheme ThemeFor(PreviewMapId id)
        {
            // Explicit non-art themes retain their legacy all-field override.
            if(theme!=null)return theme.useArtwork&&theme.artworkMap!=id?null:theme;
            if(!resourceThemes.TryGetValue(id,out var selected))
            {
                var resource=ThemeResourceFor(id);
                selected=resource==null?null:Resources.Load<ExplorationPreviewTheme>(resource);
                resourceThemes.Add(id,selected);
            }
            // Auto-loaded art is opt-in for exactly its configured field.
            return selected!=null&&selected.useArtwork&&selected.artworkMap==id?selected:null;
        }
        private static string ThemeResourceFor(PreviewMapId id)
        {
            switch(id)
            {
                case PreviewMapId.EastPasture:
                case PreviewMapId.WestPasture:
                case PreviewMapId.SouthPasture:
                case PreviewMapId.SouthwestPassage:
                case PreviewMapId.SoutheastPastureEasy:
                case PreviewMapId.EastForestEasy:
                case PreviewMapId.SouthwestForestMedium:
                case PreviewMapId.SoutheastForestEasy:
                case PreviewMapId.SouthwestOuterForestMedium:
                case PreviewMapId.SouthwestInnerForestMedium:
                case PreviewMapId.SouthForest:
                case PreviewMapId.SoutheastInnerForestEasy:
                case PreviewMapId.SoutheastOuterForestMedium:
                case PreviewMapId.WestWallForestMedium:
                case PreviewMapId.EastWallForestMedium:
                case PreviewMapId.WestCastleForestMedium:
                case PreviewMapId.EastCastleForestMedium:
                case PreviewMapId.Wilderness:
                case PreviewMapId.DividedSea:
                case PreviewMapId.Wall:
                case PreviewMapId.CastleSquare:
                case PreviewMapId.EveningStarPath:
                case PreviewMapId.Golgotha:
                case PreviewMapId.DeathPath:
                case PreviewMapId.LightSkyPath:
                case PreviewMapId.Village:
                case PreviewMapId.Lake:return "Exploration/"+id+"Theme";
                default:return null;
            }
        }
        private TilePalette PaletteFor(ExplorationPreviewTheme selected)
        {
            if (selected == null && defaultPalette != null) return defaultPalette;
            if (selected != null && palettes.TryGetValue(selected, out var cached)) return cached;
            var palette = new TilePalette();
            var groundSprite = selected != null && selected.ground != null ? selected.ground : square;
            var variants = selected != null ? selected.groundVariants : null;
            palette.Ground = new Tile[variants != null && variants.Length > 0 ? variants.Length : 1];
            for (int i = 0; i < palette.Ground.Length; i++)
                palette.Ground[i] = MakeTile(variants != null && variants.Length > i && variants[i] != null ? variants[i] : groundSprite,
                    selected != null ? selected.groundTint : new Color(.57f,.70f,.43f));
            palette.Path = MakeTile(selected != null && selected.path != null ? selected.path : square,
                selected != null ? selected.pathTint : new Color(.85f,.73f,.50f));
            palette.Blocked = MakeTile(selected != null && selected.blockedGround != null ? selected.blockedGround : square,
                selected != null ? selected.blockedTint : new Color(.24f,.35f,.27f));
            if (selected != null && selected.useArtwork && selected.path != null && selected.pathBlendMaterial != null)
            {
                palette.BlendedPaths = new Tile[16];
                for (int mask = 0; mask < palette.BlendedPaths.Length; mask++)
                    palette.BlendedPaths[mask] = MakeTile(selected.path, new Color(1, 1, 1, (mask + 1) / 17f));
            }
            if(selected!=null && selected.useArtwork && IsWaterArtworkMap(selected.artworkMap) && selected.shorelineBlendMaterial!=null)
            {
                palette.ShorelineGround=new Tile[16];
                for(int mask=0;mask<palette.ShorelineGround.Length;mask++)
                    palette.ShorelineGround[mask]=MakeTile(groundSprite,new Color(1,1,1,(mask+1)/17f));
            }
            if (selected == null) defaultPalette = palette;
            else palettes.Add(selected, palette);
            return palette;
        }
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
            CloseReturnConfirmation();
            for(int i=mapRoot.transform.childCount-1;i>=0;i--) { var child=mapRoot.transform.GetChild(i).gameObject;child.SetActive(false);DestroyOwned(child); }
            if(tileBoundaryMesh!=null){DestroyOwned(tileBoundaryMesh);tileBoundaryMesh=null;}
            spawn = new Vector2(Mathf.Floor(spawn.x) + .5f, Mathf.Floor(spawn.y) + .5f);
            CurrentMap=id;Position=spawn;reviewStepCooldown=0;
            visualPosition=spawn;visualStepActive=false;
            activeTheme=ThemeFor(id);
            var palette=PaletteFor(activeTheme);
            var grid=new GameObject("Grid · "+ExplorationPreviewMap.DisplayName(id));grid.transform.SetParent(mapRoot.transform);grid.AddComponent<Grid>();
            if (EmbeddedMode) grid.layer = EmbeddedLayer;
            var floorObject=new GameObject("Ground · 바닥과 길");floorObject.transform.SetParent(grid.transform);
            if (EmbeddedMode) floorObject.layer = EmbeddedLayer;
            var floor=floorObject.AddComponent<Tilemap>();floorObject.AddComponent<TilemapRenderer>().sortingOrder=0;
            var borderObject=new GameObject("Boundary · 통과 불가");borderObject.transform.SetParent(grid.transform);
            if (EmbeddedMode) borderObject.layer = EmbeddedLayer;
            var boundary=borderObject.AddComponent<Tilemap>();borderObject.AddComponent<TilemapRenderer>().sortingOrder=1;
            bool waterMode=WaterArtworkActive;
            Tilemap shoreline=null;
            if(waterMode)
            {
                var shoreObject=new GameObject("Shoreline · 육지와 물 경계");shoreObject.transform.SetParent(grid.transform);
                if(EmbeddedMode)shoreObject.layer=EmbeddedLayer;
                shoreline=shoreObject.AddComponent<Tilemap>();
                var shoreRenderer=shoreObject.AddComponent<TilemapRenderer>();shoreRenderer.sortingOrder=1;
                shoreRenderer.sharedMaterial=activeTheme.shorelineBlendMaterial;
            }
            Tilemap dirt=null;
            if (ArtworkActive && (palette.BlendedPaths != null || waterMode))
            {
                var dirtObject=new GameObject("Path · 흙길과 풀 경계");dirtObject.transform.SetParent(grid.transform);
                if (EmbeddedMode) dirtObject.layer=EmbeddedLayer;
                dirt=dirtObject.AddComponent<Tilemap>();
                var dirtRenderer=dirtObject.AddComponent<TilemapRenderer>();dirtRenderer.sortingOrder=2;
                if(palette.BlendedPaths!=null)dirtRenderer.sharedMaterial=activeTheme.pathBlendMaterial;
            }
            for(int y=0;y<ExplorationPreviewMap.Height;y++)for(int x=0;x<ExplorationPreviewMap.Width;x++)
            {
                var cell=new Vector3Int(x,y,0);bool walkable=ExplorationPreviewMap.IsWalkable(id,x,y,CurrentLayoutVersion);
                if(waterMode)floor.SetTile(cell,palette.Blocked);
                if(walkable)
                {
                    bool onPath=ExplorationPreviewMap.IsPath(id,x,y,CurrentLayoutVersion);
                    if(waterMode)shoreline.SetTile(cell,palette.ShorelineGround[WalkableNeighborMask(id,x,y)]);
                    else floor.SetTile(cell,onPath && dirt==null ? palette.Path : palette.Ground[(x*13+y*29)%palette.Ground.Length]);
                    if(onPath && dirt!=null)dirt.SetTile(cell,palette.BlendedPaths!=null?palette.BlendedPaths[PathNeighborMask(id,x,y)]:palette.Path);
                    if(!waterMode && !onPath && (x*13+y*29)%23==0)
                    {
                        if (ArtworkActive && activeTheme.flowers != null)
                            Artwork("들꽃 · 장식",grid.transform,new Vector2(x+.5f,y+.5f),activeTheme.flowers,activeTheme.flowerScale,4);
                        else Marker("풀",grid.transform,new Vector3(x+.5f,y+.5f,0),new Vector2(.18f,.12f),new Color(.79f,.83f,.52f)).sortingOrder=4;
                    }
                }
                else
                {
                    if(!waterMode)boundary.SetTile(cell,palette.Blocked);
                    if(ArtworkActive) PlaceBlockedArtwork(id,x,y,grid.transform);
                    else if((x+y)%3==0)
                    {
                        var shrub=Marker("수풀 · 통과 불가",grid.transform,new Vector3(x+.5f,y+.5f,0),new Vector2(1.25f,1.15f),activeTheme!=null?activeTheme.shrubTint:new Color(.32f,.48f,.32f));
                        if(activeTheme!=null&&activeTheme.shrub!=null)shrub.sprite=activeTheme.shrub;
                        shrub.sortingOrder=5;
                    }
                }
            }
            BuildTileBoundaries(id, grid.transform);
            foreach(PreviewExit exit in System.Enum.GetValues(typeof(PreviewExit)))
                if(ExplorationPreviewMap.TryExit(id,exit,out var next))
                {
                    Vector2 p=ExplorationPreviewMap.SpawnForEntry(id,exit);
                    var sign=Marker("출구 · "+ExplorationPreviewMap.DisplayName(next),grid.transform,p,new Vector2(.65f,.65f),new Color(1,.89f,.46f));sign.sortingOrder=5;
                    if(next==PreviewMapId.Village)PlaceVillageReturnSign(exit,p,grid.transform);
                }
            if (heading != null) heading.text=ExplorationPreviewMap.DisplayName(CurrentMap);
            UpdateRoute();SyncVisuals(true);
            if(worldMapOpen)RefreshWorldMap();
        }
        private void PlaceVillageReturnSign(PreviewExit exit,Vector2 marker,Transform parent)
        {
            var villageTheme=ThemeFor(PreviewMapId.Village);
            if(villageTheme==null||!villageTheme.useArtwork||villageTheme.artworkMap!=PreviewMapId.Village||villageTheme.villageReturnSign==null)return;
            var sprite=villageTheme.villageReturnSign;
            var bounds=sprite.bounds;
            const float margin=.08f;
            float scale=Mathf.Max(.01f,villageTheme.villageReturnSignScale);
            scale=Mathf.Min(scale,(ExplorationPreviewMap.Width-2*margin)/Mathf.Max(.01f,bounds.size.x),
                (ExplorationPreviewMap.Height-2*margin)/Mathf.Max(.01f,bounds.size.y));
            bool vertical=exit==PreviewExit.North||exit==PreviewExit.South;
            var feet=marker+(vertical?Vector2.left*1.35f:Vector2.down*1.25f);
            // Keep the sign's visible rectangle to one side of the exit's walking line.
            if(vertical)feet.x=Mathf.Min(feet.x,marker.x-.5f-bounds.max.x*scale);
            else feet.y=Mathf.Min(feet.y,marker.y-.4f-bounds.max.y*scale);
            feet.x=Mathf.Clamp(feet.x,margin-bounds.min.x*scale,ExplorationPreviewMap.Width-margin-bounds.max.x*scale);
            feet.y=Mathf.Clamp(feet.y,margin-bounds.min.y*scale,ExplorationPreviewMap.Height-margin-bounds.max.y*scale);
            Artwork("마을 귀환 표지 · "+exit,parent,feet,sprite,scale,FeetOrder(feet.y)+2);
        }
        private void BuildTileBoundaries(PreviewMapId id, Transform parent)
        {
            if(!showTileBoundaries)return;
            var vertices=new List<Vector3>();
            var triangles=new List<int>();
            float half=Mathf.Clamp(tileBoundaryWidth,.005f,.04f)*.5f;
            // Share each edge once, and draw only where a walkable floor touches it.
            for(int y=0;y<=ExplorationPreviewMap.Height;y++)for(int x=0;x<ExplorationPreviewMap.Width;x++)
                if(ExplorationPreviewMap.IsWalkable(id,x,y,CurrentLayoutVersion)||ExplorationPreviewMap.IsWalkable(id,x,y-1,CurrentLayoutVersion))
                    AddBoundaryQuad(vertices,triangles,x,y-half,x+1,y+half);
            for(int x=0;x<=ExplorationPreviewMap.Width;x++)for(int y=0;y<ExplorationPreviewMap.Height;y++)
                if(ExplorationPreviewMap.IsWalkable(id,x,y,CurrentLayoutVersion)||ExplorationPreviewMap.IsWalkable(id,x-1,y,CurrentLayoutVersion))
                    AddBoundaryQuad(vertices,triangles,x-half,y,x+half,y+1);
            tileBoundaryMesh=new Mesh{name="한 칸 바닥 경계"};
            tileBoundaryMesh.SetVertices(vertices);tileBoundaryMesh.SetTriangles(triangles,0);
            var colors=new Color[vertices.Count];
            for(int i=0;i<colors.Length;i++)colors[i]=tileBoundaryColor;
            tileBoundaryMesh.colors=colors;tileBoundaryMesh.RecalculateBounds();
            if(tileBoundaryMaterial==null)
            {
                tileBoundaryMaterial=new Material(Shader.Find("Sprites/Default")){name="한 칸 바닥 경계 · 반투명"};
                generated.Add(tileBoundaryMaterial);
            }
            var go=new GameObject("Tile boundaries · 한 칸 경계");go.transform.SetParent(parent,false);
            if(EmbeddedMode)go.layer=EmbeddedLayer;
            go.AddComponent<MeshFilter>().sharedMesh=tileBoundaryMesh;
            var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=tileBoundaryMaterial;renderer.sortingOrder=3;
        }
        private static void AddBoundaryQuad(List<Vector3> vertices,List<int> triangles,float left,float bottom,float right,float top)
        {
            int start=vertices.Count;
            vertices.Add(new Vector3(left,bottom,0));vertices.Add(new Vector3(left,top,0));
            vertices.Add(new Vector3(right,top,0));vertices.Add(new Vector3(right,bottom,0));
            triangles.Add(start);triangles.Add(start+1);triangles.Add(start+2);
            triangles.Add(start);triangles.Add(start+2);triangles.Add(start+3);
        }
        private int PathNeighborMask(PreviewMapId id,int x,int y)
        {
            return (ExplorationPreviewMap.IsPath(id,x,y+1,CurrentLayoutVersion)?1:0) |
                (ExplorationPreviewMap.IsPath(id,x+1,y,CurrentLayoutVersion)?2:0) |
                (ExplorationPreviewMap.IsPath(id,x,y-1,CurrentLayoutVersion)?4:0) |
                (ExplorationPreviewMap.IsPath(id,x-1,y,CurrentLayoutVersion)?8:0);
        }
        private int WalkableNeighborMask(PreviewMapId id,int x,int y)
        {
            return (ExplorationPreviewMap.IsWalkable(id,x,y+1,CurrentLayoutVersion)?1:0) |
                (ExplorationPreviewMap.IsWalkable(id,x+1,y,CurrentLayoutVersion)?2:0) |
                (ExplorationPreviewMap.IsWalkable(id,x,y-1,CurrentLayoutVersion)?4:0) |
                (ExplorationPreviewMap.IsWalkable(id,x-1,y,CurrentLayoutVersion)?8:0);
        }
        private static int FeetOrder(float y) => 2000-Mathf.RoundToInt(y*40);
        private SpriteRenderer Artwork(string title,Transform parent,Vector2 feet,Sprite sprite,float scale,int order)
        {
            var renderer=Marker(title,parent,new Vector3(feet.x,feet.y,0),Vector2.one*Mathf.Max(.01f,scale),Color.white);
            renderer.sprite=sprite;renderer.sortingOrder=order;return renderer;
        }
        private void PlaceBlockedArtwork(PreviewMapId id,int x,int y,Transform parent)
        {
            if(ExplorationPreviewMap.UsesDetailedLayout(id,CurrentLayoutVersion) && !WaterArtworkActive){PlaceDenseArtwork(id,x,y,parent);return;}
            int hash=x*31+y*17;
            bool nearWalkable=false,deepBlocked=true;
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                if(ExplorationPreviewMap.IsWalkable(id,x+dx,y+dy,CurrentLayoutVersion)){deepBlocked=false;nearWalkable=true;}
            var feet=new Vector2(x+.5f,y+.5f);
            if(WaterArtworkActive)
            {
                if(!nearWalkable)return;
                if(hash%(CurrentLayoutVersion==3?4:11)==0 && activeTheme.tree!=null)
                    Artwork(id==PreviewMapId.DividedSea?"물가 바위 · 통과 불가":"호숫가 바위 · 통과 불가",parent,feet,activeTheme.tree,activeTheme.treeScale,FeetOrder(feet.y));
                else if(hash%(CurrentLayoutVersion==3?5:7)==0 && activeTheme.rock!=null)
                    Artwork("물가 유목 · 통과 불가",parent,feet,activeTheme.rock,activeTheme.rockScale,FeetOrder(feet.y));
                else if(hash%3==0 && activeTheme.flowers!=null)
                    Artwork(id==PreviewMapId.DividedSea?"물가 장식 · 물":"수련 · 물",parent,feet,activeTheme.flowers,activeTheme.flowerScale,FeetOrder(feet.y));
                else if(hash%2==0 && activeTheme.shrub!=null)
                    Artwork(id==PreviewMapId.DividedSea?"물가 풀 · 통과 불가":"갈대 · 통과 불가",parent,feet,activeTheme.shrub,activeTheme.shrubScale,FeetOrder(feet.y));
                return;
            }
            if(deepBlocked && x>0 && y>0 && x<ExplorationPreviewMap.Width-1 && y<ExplorationPreviewMap.Height-1 && hash%11==0 && activeTheme.tree!=null)
                Artwork("나무 · 통과 불가",parent,feet,activeTheme.tree,activeTheme.treeScale,FeetOrder(feet.y));
            else if(nearWalkable && hash%7==0 && activeTheme.rock!=null)
                Artwork("바위 · 통과 불가",parent,feet,activeTheme.rock,activeTheme.rockScale,FeetOrder(feet.y));
            else if((nearWalkable || hash%2==0) && activeTheme.shrub!=null)
                Artwork("수풀 · 통과 불가",parent,feet,activeTheme.shrub,activeTheme.shrubScale,FeetOrder(feet.y));
        }
        private void PlaceDenseArtwork(PreviewMapId id,int x,int y,Transform parent)
        {
            int hash=x*31+y*17+(int)id*7;
            var feet=new Vector2(x+.5f,y+.5f);
            // A staggered canopy every two cells, with low rocks/brush between trunks.
            var biome=ExplorationPreviewMap.Definition(id).Biome;
            int spacing=biome==PreviewBiome.Village||biome==PreviewBiome.CastleSquare?4:
                biome==PreviewBiome.Pasture||biome==PreviewBiome.Forest||biome==PreviewBiome.Cliff?2:3;
            bool treeAnchor=(x+(int)id)%spacing==0 && (y+(int)id/2)%spacing==0;
            if(treeAnchor && x>0&&y>0&&x<ExplorationPreviewMap.Width-1&&y<ExplorationPreviewMap.Height-1 && activeTheme.tree!=null)
                Artwork("군락 나무 · 통과 불가",parent,feet,activeTheme.tree,activeTheme.treeScale,FeetOrder(feet.y));
            else if(hash%9==0 && activeTheme.rock!=null)
                Artwork("군락 바위 · 통과 불가",parent,feet,activeTheme.rock,activeTheme.rockScale,FeetOrder(feet.y));
            else if(hash%3!=0 && activeTheme.shrub!=null)
                Artwork("군락 덤불 · 통과 불가",parent,feet,activeTheme.shrub,activeTheme.shrubScale,FeetOrder(feet.y));
        }
        private void Update()
        {
            if(EmbeddedMode||!Initialized||!focused)return;
            if(IsReturnConfirmationOpen)return;
            if(Keyboard.current!=null&&Keyboard.current.mKey.wasPressedThisFrame)ToggleWorldMap();
            if(worldMapOpen)return;
            var direction=keyboardInput.ReadDirection(directionalPad);
            MoveForReview(direction,Mathf.Min(Time.unscaledDeltaTime,.1f));
        }
        private void LateUpdate()
        {
            if(Initialized)SyncVisuals(false,true);
        }
        public void MoveForReview(Vector2 input,float seconds)
        {
            if(EmbeddedMode||!Initialized||worldMapOpen||IsReturnConfirmationOpen||seconds<=0||!float.IsFinite(seconds)||!float.IsFinite(input.x)||!float.IsFinite(input.y))return;
            reviewStepCooldown=Mathf.Max(0,reviewStepCooldown-Mathf.Min(seconds,.1f));
            if(input.sqrMagnitude<.0001f||reviewStepCooldown>.0001f||IsVisualStepInFlight)return;
            keyboardInput.ConsumePress(directionalPad);
            // A single dominant axis also keeps programmatic review input cardinal.
            var direction=Mathf.Abs(input.x)>=Mathf.Abs(input.y)
                ?new Vector2Int(input.x>0?1:-1,0):new Vector2Int(0,input.y>0?1:-1);
            var target=Position+(Vector2)direction;
            if(CanOccupy(target))
            {
                visualStepFrom=Position;visualPosition=Position;
                Position=target;DistanceWalked+=1;
                FaceCommittedMovement(direction);
                visualStepStarted=Time.unscaledTime;visualStepActive=true;
            }
            else if(TryCrossExit(direction))DistanceWalked+=1;
            // Never batch missed frames or interrupt an in-flight cell with a new turn.
            reviewStepCooldown=TileStepSeconds;
        }
        public bool CanOccupy(Vector2 position)
        {
            const float radius=.22f;
            int left=Mathf.FloorToInt(position.x-radius),right=Mathf.FloorToInt(position.x+radius);
            int bottom=Mathf.FloorToInt(position.y-radius),top=Mathf.FloorToInt(position.y+radius);
            return ExplorationPreviewMap.IsWalkable(CurrentMap,left,bottom,CurrentLayoutVersion)&&ExplorationPreviewMap.IsWalkable(CurrentMap,right,bottom,CurrentLayoutVersion)&&
                ExplorationPreviewMap.IsWalkable(CurrentMap,left,top,CurrentLayoutVersion)&&ExplorationPreviewMap.IsWalkable(CurrentMap,right,top,CurrentLayoutVersion);
        }
        private bool TryCrossExit(Vector2Int direction)
        {
            int x=Mathf.FloorToInt(Position.x),y=Mathf.FloorToInt(Position.y);
            var target=new Vector2Int(x,y)+direction;
            if(target.x>=0&&target.x<ExplorationPreviewMap.Width&&target.y>=0&&target.y<ExplorationPreviewMap.Height)return false;
            if(!ExplorationPreviewMap.IsExitCell(CurrentMap,x,y,out var exit)||!ExplorationPreviewMap.TryExit(CurrentMap,exit,out var next))return false;
            var outward=exit==PreviewExit.North?Vector2Int.up:exit==PreviewExit.South?Vector2Int.down:exit==PreviewExit.East?Vector2Int.right:Vector2Int.left;
            if(direction!=outward)return false;
            if(next==PreviewMapId.Village){OpenReturnConfirmation(exit);return false;}
            MapTransitions++;LoadMap(next,ExplorationPreviewMap.SpawnForEntry(next,Opposite(exit)));return true;
        }
        private void OpenReturnConfirmation(PreviewExit exit)
        {
            pendingReturnExit=exit;IsReturnConfirmationOpen=true;ResetMovementInput();
            returnConfirmationPanel.gameObject.SetActive(true);returnConfirmationPanel.SetAsLastSibling();
            EventSystem.current?.SetSelectedGameObject(null);
        }
        public void ConfirmReturnForReview(bool accept)
        {
            if(EmbeddedMode||!IsReturnConfirmationOpen)return;
            var exit=pendingReturnExit;
            CloseReturnConfirmation();
            if(!accept)return;
            // Detached review only changes the shown field; it never settles an outing.
            MapTransitions++;DistanceWalked+=1;
            LoadMap(PreviewMapId.Village,ExplorationPreviewMap.SpawnForEntry(PreviewMapId.Village,Opposite(exit)));
        }
        private void CloseReturnConfirmation()
        {
            if(!IsReturnConfirmationOpen)return;
            IsReturnConfirmationOpen=false;
            if(returnConfirmationPanel!=null)returnConfirmationPanel.gameObject.SetActive(false);
            ResetMovementInput();EventSystem.current?.SetSelectedGameObject(null);
        }
        public static PreviewExit Opposite(PreviewExit exit)=>exit==PreviewExit.North?PreviewExit.South:exit==PreviewExit.South?PreviewExit.North:exit==PreviewExit.East?PreviewExit.West:PreviewExit.East;
        public void RestartPreview(){DistanceWalked=0;MapTransitions=0;ResetMovementInput();LoadMap(initialMap,new Vector2(20.5f,12.5f));}
        private void SyncVisuals(bool immediate,bool updateCamera=false)
        {
            if(immediate){visualPosition=Position;visualStepActive=false;}
            else if(visualStepActive)
            {
                float t=Mathf.Clamp01((Time.unscaledTime-visualStepStarted)/TileStepSeconds);
                visualPosition=Vector2.Lerp(visualStepFrom,Position,t);
                if(t>=1)visualStepActive=false;
            }
            else visualPosition=Position;
            player.transform.position=new Vector3(visualPosition.x,visualPosition.y,-1);
            UpdatePlayerArtwork();
            viewCamera.orthographicSize=Mathf.Clamp(cameraOrthographicSize,3,10);
            float halfY=viewCamera.orthographicSize,halfX=Mathf.Min(ExplorationPreviewMap.Width*.5f,halfY*viewCamera.aspect);
            var target=new Vector3(Mathf.Clamp(visualPosition.x,halfX,ExplorationPreviewMap.Width-halfX),Mathf.Clamp(visualPosition.y,halfY,ExplorationPreviewMap.Height-halfY),-10);
            // Ordinary pose delivery can happen multiple times per frame. Only LateUpdate
            // integrates camera follow; field changes and initial restores still snap.
            if(immediate || updateCamera)
                viewCamera.transform.position=immediate?target:Vector3.Lerp(viewCamera.transform.position,target,1-Mathf.Exp(-9*Time.unscaledDeltaTime));
        }
        private void FaceCommittedMovement(Vector2 delta)
        {
            if(delta.sqrMagnitude<=.0001f)return;
            playerDirection=Mathf.Abs(delta.x)>Mathf.Abs(delta.y)?(delta.x>0?2:1):(delta.y>0?3:0);
        }
        private void UpdatePlayerArtwork()
        {
            if(mannequinRoot!=null)mannequinRoot.gameObject.SetActive(useWhiteMannequin);
            if(useWhiteMannequin && mannequinRoot!=null)
            {
                playerBody.enabled=playerHead.enabled=playerArtwork.enabled=false;
                AnimateWhiteMannequin();return;
            }
            var frames=ArtworkActive?activeTheme.playerFrames:null;
            bool show=frames!=null && frames.Length>=4 && frames[playerDirection]!=null;
            playerBody.enabled=!show;playerHead.enabled=!show;playerArtwork.enabled=show;
            if(!show)
            {
                playerShadow.transform.localPosition=new Vector3(0,-.18f,.01f);
                playerShadow.transform.localScale=new Vector3(.8f,.35f,1);playerShadow.sortingOrder=99;
                return;
            }
            int row=0;
            if(visualStepActive)row=Time.unscaledTime-visualStepStarted<TileStepSeconds*.5f?1:2;
            int index=row*4+playerDirection;
            playerArtwork.sprite=index<frames.Length && frames[index]!=null?frames[index]:frames[playerDirection];
            playerArtwork.transform.localScale=Vector3.one*Mathf.Max(.01f,activeTheme.playerScale);
            playerArtwork.sortingOrder=FeetOrder(visualPosition.y)+1;
            playerShadow.transform.localPosition=new Vector3(0,-.02f,.01f);
            playerShadow.transform.localScale=new Vector3(.55f,.20f,1);
            playerShadow.sortingOrder=playerArtwork.sortingOrder-1;
        }
        private void BuildWhiteMannequin()
        {
            var shader=Resources.Load<Shader>("Exploration/WhiteMannequin") ?? Shader.Find("UDT3/Exploration/WhiteMannequin");
            if(shader==null)throw new System.InvalidOperationException("흰색 인형 셰이더가 없습니다.");
            mannequinMaterial=new Material(shader){name="흰색 인형 · 공용 재질"};generated.Add(mannequinMaterial);
            mannequinRoot=new GameObject("흰색 인형 · 머리와 둥근 팔다리").transform;mannequinRoot.SetParent(player.transform,false);
            if(EmbeddedMode)mannequinRoot.gameObject.layer=EmbeddedLayer;
            MannequinPart("둥근 머리",PrimitiveType.Sphere,mannequinRoot,new Vector3(0,.776f,0),new Vector3(.48f,.48f,.48f));
            MannequinPart("목",PrimitiveType.Capsule,mannequinRoot,new Vector3(0,.536f,0),new Vector3(.13f,.06f,.12f));
            MannequinPart("몸통",PrimitiveType.Capsule,mannequinRoot,new Vector3(0,.396f,0),new Vector3(.27f,.18f,.22f));
            leftArm=MannequinJoint("왼팔",new Vector3(-.12f,.481f,0));rightArm=MannequinJoint("오른팔",new Vector3(.12f,.481f,0));
            MannequinPart("왼팔 둥근 막대",PrimitiveType.Capsule,leftArm,new Vector3(0,-.105f,0),new Vector3(.11f,.14f,.11f));
            MannequinPart("오른팔 둥근 막대",PrimitiveType.Capsule,rightArm,new Vector3(0,-.105f,0),new Vector3(.11f,.14f,.11f));
            leftLeg=MannequinJoint("왼다리",new Vector3(-.075f,.236f,0));rightLeg=MannequinJoint("오른다리",new Vector3(.075f,.236f,0));
            MannequinPart("왼다리 둥근 막대",PrimitiveType.Capsule,leftLeg,new Vector3(0,-.084f,0),new Vector3(.135f,.112f,.14f));
            MannequinPart("오른다리 둥근 막대",PrimitiveType.Capsule,rightLeg,new Vector3(0,-.084f,0),new Vector3(.135f,.112f,.14f));
        }
        private Transform MannequinJoint(string title,Vector3 position)
        {
            var joint=new GameObject(title).transform;joint.SetParent(mannequinRoot,false);joint.localPosition=position;
            if(EmbeddedMode)joint.gameObject.layer=EmbeddedLayer;return joint;
        }
        private void MannequinPart(string title,PrimitiveType type,Transform parent,Vector3 position,Vector3 scale)
        {
            var part=GameObject.CreatePrimitive(type);part.name=title;part.transform.SetParent(parent,false);part.transform.localPosition=position;part.transform.localScale=scale;
            if(EmbeddedMode)part.layer=EmbeddedLayer;
            var collider=part.GetComponent<Collider>();collider.enabled=false;DestroyOwned(collider);
            var renderer=part.GetComponent<MeshRenderer>();renderer.sharedMaterial=mannequinMaterial;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;mannequinParts.Add(renderer);
        }
        private void AnimateWhiteMannequin()
        {
            float dt=mannequinAnimationFrame==Time.frameCount?0:Mathf.Min(Time.unscaledDeltaTime,.1f);mannequinAnimationFrame=Time.frameCount;
            gaitWeight=Mathf.MoveTowards(gaitWeight,visualStepActive?1:0,dt*10);
            gaitPhase+=dt/Mathf.Max(.05f,TileStepSeconds)*Mathf.PI;
            float swing=Mathf.Sin(gaitPhase)*22*gaitWeight;
            mannequinRoot.localScale=Vector3.one*mannequinScale;
            mannequinRoot.localPosition=new Vector3(0,Mathf.Abs(Mathf.Sin(gaitPhase))*.010f*gaitWeight,0);
            mannequinRoot.localRotation=Quaternion.Euler(0,playerDirection==1?75:playerDirection==2?-75:playerDirection==3?180:0,0);
            leftLeg.localRotation=Quaternion.Euler(swing,0,-3);rightLeg.localRotation=Quaternion.Euler(-swing,0,3);
            leftArm.localRotation=Quaternion.Euler(-swing*.65f,0,-6);rightArm.localRotation=Quaternion.Euler(swing*.65f,0,6);
            mannequinMaterial.SetColor("_Color",mannequinColor);
            int order=FeetOrder(visualPosition.y)+1;foreach(var part in mannequinParts)part.sortingOrder=order;
            playerShadow.transform.localPosition=new Vector3(0,.015f,.02f);playerShadow.transform.localScale=new Vector3(.48f,.15f,1);playerShadow.sortingOrder=order-1;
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
            uiRoot=new GameObject("04 안내 · 네 방향 이동 버튼",typeof(RectTransform));uiRoot.transform.SetParent(transform);
            var canvas=uiRoot.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=1000;
            var scaler=uiRoot.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            uiRoot.AddComponent<GraphicRaycaster>();
            var eventObject=new GameObject("05 입력 이벤트");eventObject.transform.SetParent(transform);eventObject.AddComponent<EventSystem>();eventObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            var top=Panel("현재 필드",new Vector2(.5f,1),new Vector2(0,-62),new Vector2(1100,90),new Color(.99f,.97f,.90f,.95f));
            heading=Label(top,"동쪽 초장",24,new Vector2(0,18),new Vector2(1050,34));
            routeText=Label(top,"",17,new Vector2(0,-20),new Vector2(1050,30));
            var footer=Panel("조작 안내",new Vector2(.5f,0),new Vector2(0,53),new Vector2(940,65),new Color(.99f,.97f,.90f,.94f));
            instruction=Label(footer,"방향키 · WASD · 네 방향 버튼으로 한 칸씩 이동  /  노란 출구로 다음 필드",18,Vector2.zero,new Vector2(900,52));
            directionalPad=ExplorationDirectionalPad.Build(uiRoot.transform,typography);
            var mapButton=Panel("전체 지도 열기",new Vector2(1,1),new Vector2(-150,-60),new Vector2(210,64),new Color(.99f,.97f,.90f,.95f));
            mapButton.GetComponent<Image>().raycastTarget=true;
            mapButton.gameObject.AddComponent<Button>().onClick.AddListener(ToggleWorldMap);
            mapButton.gameObject.AddComponent<FlowButtonPressFeedback>();
            Label(mapButton,"전체 지도 · M",20,Vector2.zero,new Vector2(190,55));
            worldMapPanel=Panel("전체 필드 지도",new Vector2(.5f,.5f),Vector2.zero,new Vector2(1460,940),new Color(.99f,.97f,.90f,.99f));
            worldMapPanel.GetComponent<Image>().raycastTarget=true;
            worldMapPanel.gameObject.SetActive(false);
            BuildReturnConfirmation();
        }
        private void BuildReturnConfirmation()
        {
            returnConfirmationPanel=Panel("마을 귀환 확인 · 입력 차단",new Vector2(.5f,.5f),Vector2.zero,Vector2.zero,new Color(0,0,0,.55f));
            returnConfirmationPanel.anchorMin=Vector2.zero;returnConfirmationPanel.anchorMax=Vector2.one;
            returnConfirmationPanel.offsetMin=returnConfirmationPanel.offsetMax=Vector2.zero;
            var blocker=returnConfirmationPanel.GetComponent<Image>();blocker.sprite=null;blocker.type=Image.Type.Simple;blocker.raycastTarget=true;
            var dialog=Panel("마을 귀환 확인",new Vector2(.5f,.5f),Vector2.zero,new Vector2(780,250),new Color(.99f,.97f,.90f,1),returnConfirmationPanel);
            dialog.GetComponent<Image>().raycastTarget=true;
            Label(dialog,"탐방을 끝내고 마을로 돌아가시겠습니까?",24,new Vector2(0,44),new Vector2(730,88));
            ReturnChoice(dialog,"예",new Vector2(-112,-65),true);
            ReturnChoice(dialog,"아니오",new Vector2(112,-65),false);
            returnConfirmationPanel.gameObject.SetActive(false);
        }
        private void ReturnChoice(RectTransform parent,string caption,Vector2 position,bool accept)
        {
            var choice=Panel("마을 귀환 · "+caption,new Vector2(.5f,.5f),position,new Vector2(190,58),accept?new Color(.92f,.80f,.49f):new Color(.86f,.90f,.80f),parent);
            choice.GetComponent<Image>().raycastTarget=true;
            var button=choice.gameObject.AddComponent<Button>();button.navigation=new Navigation{mode=Navigation.Mode.None};
            button.onClick.AddListener(()=>ConfirmReturnForReview(accept));
            choice.gameObject.AddComponent<FlowButtonPressFeedback>();
            Label(choice,caption,22,Vector2.zero,new Vector2(180,52));
        }
        public void ToggleWorldMap()
        {
            if(worldMapPanel==null||IsReturnConfirmationOpen)return;
            worldMapOpen=!worldMapOpen;ResetMovementInput();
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
            close.gameObject.AddComponent<FlowButtonPressFeedback>();
            Label(close,"닫기 · M",19,Vector2.zero,new Vector2(195,44));
        }
        private RectTransform Panel(string title,Vector2 anchor,Vector2 position,Vector2 size,Color color,Transform parent=null)
        {
            var go=new GameObject(title,typeof(RectTransform));go.transform.SetParent(parent!=null?parent:uiRoot.transform,false);var rect=go.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=anchor;rect.anchoredPosition=position;rect.sizeDelta=size;
            var image=go.AddComponent<Image>();image.sprite=panelSprite;image.type=Image.Type.Sliced;image.color=color;image.raycastTarget=false;return rect;
        }
        private Text Label(RectTransform parent,string text,int size,Vector2 position,Vector2 dimensions)
        {
            var go=new GameObject(text,typeof(RectTransform));go.transform.SetParent(parent,false);var rect=go.GetComponent<RectTransform>();rect.anchoredPosition=position;rect.sizeDelta=dimensions;
            var label=go.AddComponent<Text>();label.font=typography!=null?typography.InterfaceFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.text=text;label.fontSize=size;label.alignment=TextAnchor.MiddleCenter;label.color=new Color(.20f,.28f,.22f);label.raycastTarget=false;return label;
        }
        private void ResetMovementInput(){directionalPad?.ResetInput();keyboardInput.ResetInput();reviewStepCooldown=0;}
        private void OnApplicationFocus(bool value){focused=value;if(!value)ResetMovementInput();}
        private void OnApplicationPause(bool value){if(value)ResetMovementInput();}
        private void OnDisable(){CloseReturnConfirmation();ResetMovementInput();}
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
            if(tileBoundaryMesh!=null){DestroyOwned(tileBoundaryMesh);tileBoundaryMesh=null;}
            generated.Clear();
        }
    }
}
