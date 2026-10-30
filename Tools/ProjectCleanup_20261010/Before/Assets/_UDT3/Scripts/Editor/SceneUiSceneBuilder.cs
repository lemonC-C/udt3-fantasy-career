#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class SceneUiSceneBuilder
    {
        public const string Version="20261008-native-ui-v4";
        public const string CaptureFolder="Tools/SceneUiObjects_20261008";
        static SceneUiSceneBuilder() { EditorApplication.playModeStateChanged+=OnPlayState; EditorApplication.update+=ApplyPending; if(!Application.isBatchMode && Directory.Exists(CaptureFolder))File.WriteAllText(CaptureFolder+"/main-editor-ready.txt",Version); }
        static void ApplyPending()
        {
            string request=CaptureFolder+"/apply-scenes.request";
            if(Application.isBatchMode || !File.Exists(request) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(File.ReadAllText(request).Trim()!=Version)return;
            File.Move(request,request+".running");
            try { Apply(); File.WriteAllText(CaptureFolder+"/main-editor-applied.json","{\"status\":\"PASS\",\"scenes\":6,\"version\":\""+Version+"\",\"utc\":\""+DateTime.UtcNow.ToString("O")+"\"}"); }
            catch(Exception error) { File.WriteAllText(CaptureFolder+"/main-editor-applied.json",JsonUtility.ToJson(new ApplyError { error=error.ToString() },true));Debug.LogException(error); }
            finally { File.Delete(request+".running"); }
        }
        [Serializable] class ApplyError { public string error; }

        static void OnPlayState(PlayModeStateChange state)
        {
            if(!Application.isBatchMode || !File.Exists(CaptureFolder+"/capture.request"))return;
            if(state==PlayModeStateChange.EnteredPlayMode)
            {
                bool smallPurchase=SessionState.GetBool("UDT3.PurchasePlay.Active",false) && SessionState.GetInt("UDT3.PurchasePlay.Case",0)==1;
                SceneUiRenderer.CaptureHierarchy=!smallPurchase;
                if(smallPurchase)
                {
                    var view=EditorWindow.GetWindow(typeof(Editor).Assembly.GetType("UnityEditor.GameView"));
                    view.GetType().GetProperty("selectedSizeIndex",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic).SetValue(view,0);
                }
                else FixedGameView();
                var root=SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault();
                if(root!=null && SceneUiRenderer.Find("Core")==null)Renderer(root.transform,"Core",30);
                foreach(var life in UnityEngine.Object.FindObjectsByType<UDT3.DebugTools.HalfMonthPlanPlayTest>(FindObjectsInactive.Include))
                    if(life.sceneUi==null)life.sceneUi=Renderer(root.transform,"Life",10);
            }
            if(state==PlayModeStateChange.ExitingPlayMode)FlushCapture();
        }
        public static void FlushCapture()
        {
                foreach(string channel in new[]{"Life","Core","Combat"})
                {
                    string path=CaptureFolder+"/"+channel+".json";
                    var archive=File.Exists(path) ? JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(path)) : new SceneUiArchive();
                    var groups=SceneUiRenderer.Captured.Where(x=>x.Key.StartsWith(channel+"/")).Select(x=>x.Value.group).Distinct().ToArray();
                    archive.controls.RemoveAll(x=>groups.Contains(x.group));
                    foreach(var pair in SceneUiRenderer.Captured.Where(x=>x.Key.StartsWith(channel+"/")))
                    { archive.controls.RemoveAll(x=>x.key==pair.Value.key); archive.controls.Add(pair.Value); }
                    File.WriteAllText(path,JsonUtility.ToJson(archive,true));
                }
            }
        static void FixedGameView()
        {
            var assembly=typeof(Editor).Assembly;
            var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
            var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            object instance=singleton.GetProperty("instance").GetValue(null);
            object group=sizesType.GetMethod("GetGroup").Invoke(instance,new object[]{0});
            var groupType=group.GetType(); int total=(int)groupType.GetMethod("GetTotalCount").Invoke(group,null); int index=-1;
            for(int i=0;i<total;i++) { var size=groupType.GetMethod("GetGameViewSize").Invoke(group,new object[]{i}); if((int)size.GetType().GetProperty("width").GetValue(size)==1920 && (int)size.GetType().GetProperty("height").GetValue(size)==1080) { index=i; break; } }
            if(index<0)
            {
                var type=assembly.GetType("UnityEditor.GameViewSize"); var enumType=assembly.GetType("UnityEditor.GameViewSizeType");
                var size=Activator.CreateInstance(type,new object[]{Enum.ToObject(enumType,1),1920,1080,"UDT3 Full HD"}); groupType.GetMethod("AddCustomSize").Invoke(group,new[]{size}); index=total;
            }
            var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
            view.GetType().GetProperty("selectedSizeIndex",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic).SetValue(view,index);
        }
        [MenuItem("UDT3/게임 흐름/씬 UI 오브젝트 구성 적용")]
        public static void Apply()
        {
            ImportGeneratedSprites();
            foreach(GameFlowScreen screen in Enum.GetValues(typeof(GameFlowScreen)))
            {
                string path=FlowSceneController.ScenePath(screen); var scene=SceneManager.GetSceneByPath(path); bool close=!scene.isLoaded;
                if(close)scene=EditorSceneManager.OpenScene(path,Application.isBatchMode?OpenSceneMode.Single:OpenSceneMode.Additive);
                var flow=scene.GetRootGameObjects().Select(x=>x.GetComponent<FlowSceneController>()).First(x=>x!=null);
                if(flow.GetComponent<FlowButtonFeedbackInstaller>()==null)flow.gameObject.AddComponent<FlowButtonFeedbackInstaller>();
                foreach(var button in flow.GetComponentsInChildren<Button>(true)) if(button.GetComponent<FlowButtonPressFeedback>()==null)button.gameObject.AddComponent<FlowButtonPressFeedback>();
                SetupComponents(flow);
                var sceneEvents=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<UnityEngine.EventSystems.EventSystem>(true)).ToArray();
                var keepEvent=flow.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>(true) ?? sceneEvents.FirstOrDefault();
                foreach(var redundant in sceneEvents.Where(x=>x!=keepEvent)) UnityEngine.Object.DestroyImmediate(redundant.gameObject);
                if(screen==GameFlowScreen.Life)
                {
                    var life=Renderer(flow,"Life",10); var core=Renderer(flow,"Core",30); flow.lifeTemplate.sceneUi=life; var view=flow.GetComponentInChildren<LifeSceneView>(true); view.lifeUi=life; view.coreUi=core;
                    var back=flow.GetComponentsInChildren<Button>(true).FirstOrDefault(x=>x.name=="Save And Title");
                    if(back!=null)
                    {
                        var rect=back.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(1,1);rect.anchoredPosition=new Vector2(-34,-124);rect.sizeDelta=new Vector2(250,32);
                        var label=back.GetComponentInChildren<Text>();label.fontSize=20;label.alignment=TextAnchor.MiddleCenter;SceneUiRenderer.Stretch(label.rectTransform);
                        var image=back.GetComponent<Image>();image.sprite=life.roundedSprite;image.type=Image.Type.Sliced;image.color=new Color(0,0,0,.7f);
                    }
                    flow.GetComponentInChildren<Canvas>(true).sortingOrder=20;
                }
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                if(close&&!Application.isBatchMode)EditorSceneManager.CloseScene(scene,true);
            }
            const string combatPath="Assets/_UDT3/Scenes/MemoryCombatPlayTest.unity";
            if(File.Exists(combatPath))
            {
                var scene=SceneManager.GetSceneByPath(combatPath); bool close=!scene.isLoaded; if(close)scene=EditorSceneManager.OpenScene(combatPath,Application.isBatchMode?OpenSceneMode.Single:OpenSceneMode.Additive);
                var combat=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<UDT3.DebugTools.MemoryCombatPlayTest>(true)).First();
                combat.sceneUi=Renderer(combat.transform,"Combat",10);
                if(scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<UnityEngine.EventSystems.EventSystem>(true)).Count()==0)
                { var events=new GameObject("EventSystem",typeof(UnityEngine.EventSystems.EventSystem)); SceneManager.MoveGameObjectToScene(events,scene); events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>().AssignDefaultActions(); }
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                if(close&&!Application.isBatchMode)EditorSceneManager.CloseScene(scene,true);
            }
            AssetDatabase.SaveAssets();
            if(!Application.isBatchMode)
            {
                var bootScene=SceneManager.GetSceneByPath(FlowSceneController.ScenePath(GameFlowScreen.Boot));
                if(bootScene.isLoaded) { var logo=bootScene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<BootLogoView>(true)).FirstOrDefault(); if(logo!=null) { Selection.activeGameObject=logo.gameObject;EditorGUIUtility.PingObject(logo.gameObject); } }
            }
            Debug.Log("[UDT3] SCENE UI OBJECTS GENERATED");
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated(); Apply(); EditorApplication.Exit(0); }
        static Transform Settings(FlowSceneController flow)
        {
            var found=flow.transform.Find("Settings · 화면 설정"); if(found!=null)return found;
            var root=new GameObject("Settings · 화면 설정"); root.transform.SetParent(flow.transform,false); root.transform.SetAsFirstSibling(); return root.transform;
        }
        static T Setting<T>(Transform parent,string name) where T:Component
        {
            var existing=parent.GetComponentInChildren<T>(true); if(existing!=null)return existing;
            var root=new GameObject(name); root.transform.SetParent(parent,false); return root.AddComponent<T>();
        }
        static void SetupComponents(FlowSceneController flow)
        {
            var settings=Settings(flow);
            if(settings.GetComponentInChildren<FlowScenePresentation>(true)!=null) { EnsureNpcActors(flow,settings);return; }
            var transition=Setting<FlowTransitionSettings>(settings,"Transition · 화면과 BGM 전환");
            transition.fadeOut=flow.screenFadeOut; transition.fadeIn=flow.screenFadeIn; transition.musicDelay=flow.bgmStartDelay; transition.musicFadeIn=flow.bgmFadeIn;
            var media=Setting<FlowScenePresentation>(settings,"Presentation · 배경과 음악"); media.music=flow.bgm; media.volume=flow.bgmVolume; media.sharedMusic=flow.musicPalette;
            if(flow.backgroundView!=null)
            {
                var original=flow.backgroundView; var parent=original.transform; original.enabled=false; original.gameObject.name="Background · 스프라이트 배경";
                var view=new GameObject("Background Sprite",typeof(RectTransform),typeof(Image),typeof(AspectRatioFitter)); view.transform.SetParent(parent,false);
                var fitter=view.GetComponent<AspectRatioFitter>(); fitter.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent; fitter.aspectRatio=16f/9f;
                media.backgroundImage=view.GetComponent<Image>(); media.backgroundImage.raycastTarget=false;
                if(original.GetComponent<RectMask2D>()==null)original.gameObject.AddComponent<RectMask2D>();
                flow.backgroundView=null; UnityEngine.Object.DestroyImmediate(original);
            }
            if(flow.screen==GameFlowScreen.Boot)
            {
                var view=Setting<BootLogoView>(settings,"Logo · 부트 로고와 시간"); view.logo=flow.bootLogo; view.image=flow.bootLogoImage; view.sprite=flow.bootLogoSprite; view.size=flow.bootLogoSize; view.scale=flow.bootLogoScale; view.appear=flow.screenFadeIn; view.hold=flow.logoSeconds; view.disappear=flow.screenFadeOut; view.Apply();
            }
            else if(flow.screen==GameFlowScreen.Title)
            {
                var view=Setting<TitleScreenView>(settings,"Title · 메뉴와 이어하기 UI"); view.titlePanel=flow.titlePanel; view.continuePanel=flow.continuePanel; view.continueButton=flow.continueButton; view.resumeButton=flow.resumeButton; view.feedback=flow.feedback; view.continueSummary=flow.continueSummary;
            }
            else if(flow.screen==GameFlowScreen.CharacterCreation)
            {
                var view=Setting<CharacterCreationView>(settings,"Character · 이름과 생일 UI"); view.nameInput=flow.nameInput; view.month=flow.monthWheel; view.day=flow.dayWheel; view.feedback=flow.feedback; view.monthData=flow.monthInput; view.dayData=flow.dayInput;
            }
            else if(flow.screen==GameFlowScreen.Prologue)
            { var view=Setting<PrologueScreenView>(settings,"Prologue · 프로필 UI"); view.profile=flow.prologueSummary; }
            else
            {
                var view=Setting<LifeSceneView>(settings,"Life · 생활 상태와 UI 연결"); view.stateTemplate=flow.lifeTemplate;
                var npc=Setting<LifeNpcPresentation>(settings,"NPC · 인물별 배경과 음악"); npc.media=flow.npcMedia; npc.previewNpcId=flow.previewNpcId;
                EnsureNpcActors(flow,settings);
                if(npc.media!=null) foreach(var entry in npc.media.entries)
                {
                    if(npc.GetComponentsInChildren<FlowNpcActor>(true).Any(x=>x.npcId==entry.npcId))continue;
                    var root=new GameObject(entry.displayName+" · "+entry.npcId);root.transform.SetParent(npc.transform,false);
                    var actor=root.AddComponent<FlowNpcActor>();actor.npcId=entry.npcId;actor.portrait=entry.portraitSprite;actor.background=entry.backgroundSprite;actor.music=entry.bgm;actor.musicVolume=entry.volume;
                }
            }
            var originalCanvas=flow.GetComponentsInChildren<Canvas>(true).FirstOrDefault(x=>x.GetComponent<SceneUiRenderer>()==null); if(originalCanvas!=null)originalCanvas.name="UI · 1920×1080";
        }
        static void EnsureNpcActors(FlowSceneController flow,Transform settings)
        {
            if(flow.screen!=GameFlowScreen.Life)return;
            var npc=Setting<LifeNpcPresentation>(settings,"NPC · 인물별 배경과 음악");
            if(npc.media==null)npc.media=flow.npcMedia!=null ? flow.npcMedia : AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>("Assets/_UDT3/Data/System/NpcPresentationMedia.asset");
            npc.Apply(flow);
            if(npc.media==null)return;
            foreach(var entry in npc.media.entries)
            {
                if(npc.GetComponentsInChildren<FlowNpcActor>(true).Any(x=>x.npcId==entry.npcId))continue;
                var root=new GameObject(entry.displayName+" · "+entry.npcId);root.transform.SetParent(npc.transform,false);
                var actor=root.AddComponent<FlowNpcActor>();actor.npcId=entry.npcId;actor.portrait=entry.portraitSprite;actor.background=entry.backgroundSprite;actor.music=entry.bgm;actor.musicVolume=entry.volume;
            }
        }
        static SceneUiRenderer Renderer(FlowSceneController flow,string channel,int order) => Renderer(flow.transform,channel,order);
        static SceneUiRenderer Renderer(Transform parent,string channel,int order)
        {
            var renderer=parent.GetComponentsInChildren<SceneUiRenderer>(true).FirstOrDefault(x=>x.channel==channel);
            if(renderer==null)
            {
                var root=new GameObject(channel+" UI · 씬에서 편집",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(SceneUiRenderer)); root.transform.SetParent(parent,false);
                renderer=root.GetComponent<SceneUiRenderer>(); renderer.channel=channel;
                var canvas=root.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.overrideSorting=true; canvas.sortingOrder=order; renderer.canvas=canvas;
                var scaler=root.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080); scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            }
            renderer.roundedSprite=AssetDatabase.LoadAssetAtPath<Sprite>(FlowMenuCreationLayout.ButtonSpritePath);
            renderer.fallbackFont=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset").InterfaceFont;
            renderer.BindAuthoredControls();
            string file=CaptureFolder+"/"+channel+".json";
            if(File.Exists(file))
            {
                foreach(var d in JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(file)).controls) renderer.Author(d);
                string prefabFolder="Assets/_UDT3/Prefabs/SceneUI/"+channel;
                Directory.CreateDirectory(prefabFolder); AssetDatabase.Refresh();
                foreach(Transform group in renderer.transform)
                {
                    string name=group.name; foreach(char c in Path.GetInvalidFileNameChars())name=name.Replace(c,'_');
                    PrefabUtility.SaveAsPrefabAsset(group.gameObject,prefabFolder+"/"+name+".prefab");
                }
                foreach(Transform group in renderer.transform) group.gameObject.SetActive(channel=="Life" && group.name=="Life · Home");
            }
            return renderer;
        }
        public static void ImportGeneratedSprites()
        {
            const string folder="Assets/_UDT3/UI/SceneObjects/Generated";
            if(!Directory.Exists(folder))return;
            AssetDatabase.Refresh();
            foreach(var path in Directory.GetFiles(folder,"*.png"))
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(path.Replace('\\','/')); if(importer==null)continue;
                if(importer.textureType==TextureImporterType.Sprite)continue;
                importer.textureType=TextureImporterType.Sprite; importer.spriteImportMode=SpriteImportMode.Single; importer.mipmapEnabled=false; importer.alphaIsTransparency=true;
                importer.GetSourceTextureWidthAndHeight(out int width,out int height); importer.spriteBorder=new Vector4(Mathf.Min(20,width/3),Mathf.Min(20,height/3),Mathf.Min(20,width/3),Mathf.Min(20,height/3)); importer.SaveAndReimport();
            }
        }
    }
}
#endif
