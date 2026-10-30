#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.Core;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class SplitFlowSceneBuilder
    {
        public const string MusicPath="Assets/_UDT3/Data/System/GameFlowBgm.asset";
        public const string NpcPath="Assets/_UDT3/Data/System/NpcPresentationMedia.asset";
        [MenuItem("UDT3/게임 흐름/Boot 씬 열기")]
        public static void OpenBoot() => Open(GameFlowScreen.Boot);
        [MenuItem("UDT3/게임 흐름/Title 씬 열기")]
        public static void OpenTitle() => Open(GameFlowScreen.Title);
        [MenuItem("UDT3/게임 흐름/이름과 생일 씬 열기")]
        public static void OpenCharacter() => Open(GameFlowScreen.CharacterCreation);
        [MenuItem("UDT3/게임 흐름/Prologue 씬 열기")]
        public static void OpenPrologue() => Open(GameFlowScreen.Prologue);
        [MenuItem("UDT3/게임 흐름/InGame 씬 열기")]
        public static void OpenInGame() => Open(GameFlowScreen.Life);
        [MenuItem("UDT3/게임 흐름/공통 BGM 설정")]
        public static void OpenMusic() { Selection.activeObject=AssetDatabase.LoadAssetAtPath<FlowMusicPalette>(MusicPath); EditorGUIUtility.PingObject(Selection.activeObject); }
        [MenuItem("UDT3/게임 흐름/NPC 배경·BGM 설정")]
        public static void OpenNpc() { Selection.activeObject=AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>(NpcPath); EditorGUIUtility.PingObject(Selection.activeObject); }
        public static void Open(GameFlowScreen screen)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            var path=FlowSceneController.ScenePath(screen);
            if(!File.Exists(path)){EditorUtility.DisplayDialog("씬 열기","현재 게임 흐름 씬이 없습니다. 과거 생성기로 자동 덮어쓰지 않습니다.","확인");return;}
            var scene=SceneManager.GetSceneByPath(path);
            if(!scene.isLoaded) scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            SceneManager.SetActiveScene(scene); EditorSceneManager.playModeStartScene=null;
            Selection.activeGameObject=scene.GetRootGameObjects().Select(x=>x.GetComponent<FlowSceneController>()).First(x=>x!=null).gameObject;
        }
        [InitializeOnLoadMethod]
        static void OpenRequest()
        {
            const string request="Tools/TestWorkbench_20261007/open-split-flow.request";
            if(Application.isBatchMode||!File.Exists(request)) return;
            EditorApplication.delayCall+=()=>{ if(!File.Exists(request)) return; File.Delete(request); OpenBoot(); Debug.Log("[UDT3] 분리 게임 흐름 Boot 씬 열기 완료"); };
        }
        public static void GenerateIsolated() { RoutineDialogueAudit.RequireIsolated(); Generate(); }
        public static void Generate()
        {
            if (!LegacyEditorToolPolicy.TryAllowMutation("과거 게임 흐름 씬 전체 생성")) return;
            Directory.CreateDirectory(FlowSceneController.Folder); AssetDatabase.Refresh();
            var music=AssetDatabase.LoadAssetAtPath<FlowMusicPalette>(MusicPath);
            if(music==null) { music=ScriptableObject.CreateInstance<FlowMusicPalette>(); AssetDatabase.CreateAsset(music,MusicPath); }
            var titleClip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_UDT3/Audio/Bgm/소망의 길 title.mp3");
            if(music.titleAndCharacter==null&&titleClip!=null) { music.titleAndCharacter=titleClip; EditorUtility.SetDirty(music); }
            var npc=AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>(NpcPath);
            if(npc==null)
            {
                npc=ScriptableObject.CreateInstance<NpcMediaCatalog>();
                var cards=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset").Cards;
                foreach(var card in cards.Where(x=>x.ModeId.Value=="VISIT"&&!string.IsNullOrEmpty(x.OwnerNpcId.Value)).GroupBy(x=>x.OwnerNpcId.Value).Select(x=>x.First()))
                    npc.entries.Add(new NpcMediaEntry{npcId=card.OwnerNpcId.Value,displayName=card.DisplayName});
                AssetDatabase.CreateAsset(npc,NpcPath);
            }
            foreach(GameFlowScreen screen in Enum.GetValues(typeof(GameFlowScreen)))
            {
                string path=FlowSceneController.ScenePath(screen); if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)!=null) continue;
                var source=SceneManager.GetSceneByPath(GameFlowSceneBuilder.Path); bool closeSource=!source.isLoaded;
                if(closeSource) source=EditorSceneManager.OpenScene(GameFlowSceneBuilder.Path,Application.isBatchMode ? OpenSceneMode.Single : OpenSceneMode.Additive);
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive); SceneManager.SetActiveScene(scene);
                try
                {
                    var sourceFlow=source.GetRootGameObjects().Select(x=>x.GetComponent<GameFlowPrototype>()).First(x=>x!=null);
                    var root=UnityEngine.Object.Instantiate(sourceFlow.gameObject); SceneManager.MoveGameObjectToScene(root,scene); root.name=screen+" · 게임 동선";
                    var old=root.GetComponent<GameFlowPrototype>(); var panels=new[]{old.bootScreen,old.titleScreen,old.characterScreen,old.prologueScreen,old.lifeScreen}; var panel=panels[(int)screen];
                    var flow=root.AddComponent<FlowSceneController>(); flow.screen=screen; flow.musicPalette=music; flow.npcMedia=npc; flow.calendarDefinition=old.calendarDefinition; flow.logoSeconds=old.logoSeconds;
                    if(screen==GameFlowScreen.Title) { flow.feedback=old.titleError; flow.continueButton=old.continueButton; }
                    if(screen==GameFlowScreen.CharacterCreation) { flow.nameInput=old.nameInput; flow.monthInput=old.monthInput; flow.dayInput=old.dayInput; flow.feedback=old.characterError; }
                    if(screen==GameFlowScreen.Prologue) flow.prologueSummary=old.prologueSummary;
                    if(screen==GameFlowScreen.Life) flow.lifeTemplate=old.lifeTemplate;
                    foreach(var button in panel.GetComponentsInChildren<Button>(true))
                    {
                        for(int i=button.onClick.GetPersistentEventCount()-1;i>=0;i--)
                        {
                            if(button.onClick.GetPersistentTarget(i)!=old) continue;
                            string method=button.onClick.GetPersistentMethodName(i); UnityEventTools.RemovePersistentListener(button.onClick,i);
                            var action=(UnityAction)Delegate.CreateDelegate(typeof(UnityAction),flow,method); UnityEventTools.AddPersistentListener(button.onClick,action);
                        }
                    }
                    var bg=new GameObject("Background · 이미지 지정",typeof(RectTransform),typeof(RawImage)); bg.transform.SetParent(panel.transform,false); bg.transform.SetAsFirstSibling();
                    var rect=bg.GetComponent<RectTransform>(); rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero;
                    flow.backgroundView=bg.GetComponent<RawImage>(); flow.backgroundView.raycastTarget=false; bg.SetActive(false);
                    foreach(var other in panels) if(other!=panel) UnityEngine.Object.DestroyImmediate(other);
                    UnityEngine.Object.DestroyImmediate(old); panel.SetActive(true);
                    flow.ApplySceneTextSize();
                    var camera=root.GetComponentInChildren<Camera>(true); if(camera.GetComponent<AudioListener>()==null) camera.gameObject.AddComponent<AudioListener>();
                    if(!EditorSceneManager.SaveScene(scene,path)) throw new IOException("씬 저장 실패: "+path);
                }
                finally { if(closeSource) EditorSceneManager.CloseScene(source,true); }
            }
            RegisterBuildScenes(); AssetDatabase.SaveAssets();
            Debug.Log("[UDT3] SPLIT FLOW GENERATED | Scenes5 | SharedTitleCharacterBGM | NPC13");
        }
        public static void RegisterBuildScenes()
        {
            var paths=Enum.GetValues(typeof(GameFlowScreen)).Cast<GameFlowScreen>().Select(FlowSceneController.ScenePath).ToArray();
            var existing=EditorBuildSettings.scenes.Where(x=>!paths.Contains(x.path));
            EditorBuildSettings.scenes=paths.Select(x=>new EditorBuildSettingsScene(x,true)).Concat(existing).ToArray();
        }
    }
    [CustomEditor(typeof(FlowSceneController))]
    public class FlowSceneControllerInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector(); var flow=(FlowSceneController)target;
            EditorGUILayout.HelpBox("씬 이동과 저장 흐름을 담당합니다. 화면 연출은 ‘00 화면 전환 편집’, 배치와 묶음은 ‘화면 UI’, 내용/미디어는 ‘설정’에서 수정합니다.",MessageType.Info);
            var plan=flow.TransitionPlan;
            if(plan!=null&&GUILayout.Button("화면 전환 편집 열기"))Selection.activeGameObject=plan.gameObject;
            foreach(var setting in flow.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if(!(setting is BootLogoView || setting is FlowScenePresentation || setting is TitleScreenView || setting is CharacterCreationView || setting is PrologueScreenView || setting is LifeSceneView || setting is LifeNpcPresentation))continue;
                if(GUILayout.Button(setting.gameObject.name))Selection.activeGameObject=setting.gameObject;
            }
        }
    }
}
#endif
