#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.Core;
using UDT3.DebugTools;
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class GameFlowSceneBuilder
    {
        public const string Path = "Assets/_UDT3/Scenes/GameFlowPrototype.unity";
        static Font font;
        static readonly Color Ink = new Color(.16f,.25f,.24f), Teal = new Color(.19f,.43f,.39f), Paper = new Color(.95f,.94f,.88f);
        [MenuItem("UDT3/게임 흐름 씬 열기")]
        public static void Open()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Path) == null)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                Generate();
            }
            var scene = SceneManager.GetSceneByPath(Path);
            if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(Path, OpenSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            EditorSceneManager.playModeStartScene = null;
            Selection.activeGameObject = UnityEngine.Object.FindAnyObjectByType<GameFlowPrototype>().gameObject;
        }
        [InitializeOnLoadMethod]
        static void ConsumeRequest()
        {
            const string request = "Tools/TestWorkbench_20261007/open-game-flow.request";
            if (Application.isBatchMode || !File.Exists(request)) return;
            EditorApplication.delayCall += () => { if (!File.Exists(request)) return; File.Delete(request); Open(); Debug.Log("[UDT3] 게임 흐름 씬 생성/열기 완료"); };
        }
        public static void Generate()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Path) != null) return;
            font = AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset").InterfaceFont;
            var source = EditorSceneManager.OpenScene("Assets/_UDT3/Scenes/HalfMonthFull18PlayTest.unity", OpenSceneMode.Single);
            var destination = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(destination);
            try
            {
                var root = new GameObject("Game Flow · 시작부터 생활까지");
                var flow = root.AddComponent<GameFlowPrototype>();
                var camera = new GameObject("Main Camera").AddComponent<Camera>(); camera.transform.SetParent(root.transform);
                camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Paper; camera.cullingMask = 0;
                var canvas = new GameObject("Screens · 1280×720",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
                canvas.transform.SetParent(root.transform,false); canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                var scaler = canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280,720); scaler.matchWidthOrHeight = .5f;
                var events = new GameObject("EventSystem",typeof(EventSystem)); events.transform.SetParent(root.transform);
                events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>().AssignDefaultActions();
                flow.calendarDefinition = AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
                flow.bootScreen = Panel(canvas.transform,"01_Boot · 부팅 로고",true);
                Label(flow.bootScreen.transform,"Logo · 임시 로고","UDT3",0,240,1280,100,64,TextAnchor.MiddleCenter);
                Label(flow.bootScreen.transform,"Caption","로고를 편집해 주세요",0,360,1280,40,20,TextAnchor.MiddleCenter);
                Button(flow.bootScreen.transform,"Skip Boot","계속",540,560,200,50,flow.ShowTitle);
                flow.titleScreen = Panel(canvas.transform,"02_Title · 타이틀",true);
                Label(flow.titleScreen.transform,"Game Title","UDT3",100,145,650,100,64);
                Label(flow.titleScreen.transform,"Subtitle","당신의 이름으로 시작하는 생활",105,260,750,45,24);
                Button(flow.titleScreen.transform,"New Game","새 게임",110,355,320,58,flow.NewGame);
                flow.continueButton = Button(flow.titleScreen.transform,"Continue","이어하기",110,430,320,58,flow.ContinueLife);
                flow.titleError = Label(flow.titleScreen.transform,"Save Feedback","",110,515,1000,90,20);
                flow.characterScreen = Panel(canvas.transform,"03_CharacterCreation · 이름과 생일",true);
                Label(flow.characterScreen.transform,"Heading","캐릭터 생성",130,70,1000,65,38);
                Label(flow.characterScreen.transform,"Name Label","이름",130,195,200,45,24);
                var input = DefaultControls.CreateInputField(new DefaultControls.Resources()); input.name="Name Input"; input.transform.SetParent(flow.characterScreen.transform,false); Place(input,350,190,620,55);
                flow.nameInput = input.GetComponent<InputField>(); flow.nameInput.characterLimit = 20; flow.nameInput.text="";
                input.transform.Find("Placeholder").GetComponent<Text>().text="이름을 입력하세요"; SetFonts(input);
                Label(flow.characterScreen.transform,"Birthday Label","생일",130,300,200,45,24);
                flow.monthInput = Dropdown(flow.characterScreen.transform,"Birth Month",350,290,270,55);
                flow.monthInput.ClearOptions(); for(int i=1;i<=12;i++) flow.monthInput.options.Add(new UnityEngine.UI.Dropdown.OptionData(i+"월")); flow.monthInput.RefreshShownValue();
                flow.dayInput = Dropdown(flow.characterScreen.transform,"Birth Day",660,290,310,55);
                flow.dayInput.ClearOptions(); for(int i=1;i<=31;i++) flow.dayInput.options.Add(new UnityEngine.UI.Dropdown.OptionData(i+"일")); flow.dayInput.RefreshShownValue();
                flow.characterError=Label(flow.characterScreen.transform,"Validation","",350,380,750,90,20);
                Button(flow.characterScreen.transform,"Back","타이틀로",130,570,260,55,flow.ShowTitle);
                Button(flow.characterScreen.transform,"Confirm","프롤로그로",800,570,300,55,flow.ConfirmCharacter);
                flow.prologueScreen = Panel(canvas.transform,"04_Prologue · 편집 가능한 임시 화면",true);
                Label(flow.prologueScreen.transform,"Heading","프롤로그",130,70,1000,65,38);
                flow.prologueSummary=Label(flow.prologueScreen.transform,"Character Summary","이름 · 생일",130,180,1000,50,24);
                Label(flow.prologueScreen.transform,"Prologue Content · 여기서 편집","프롤로그 화면 자리입니다.\n\n확정된 대사와 연출을 이 화면에 배치해 주세요.\n현재는 생활 진입 동선을 확인할 수 있습니다.",130,280,1000,220,26);
                Button(flow.prologueScreen.transform,"Back","캐릭터 수정",130,570,260,55,flow.BackToCharacter);
                Button(flow.prologueScreen.transform,"Enter Life","생활 시작",800,570,300,55,flow.BeginLife);
                flow.lifeScreen = Panel(canvas.transform,"05_Life · 생활과 C01~C18",false);
                Button(flow.lifeScreen.transform,"Save And Title","저장 후 타이틀",1070,14,190,40,flow.ReturnToTitle);
                HalfMonthPlanPlayTest original = null;
                foreach(var obj in source.GetRootGameObjects()) { original=obj.GetComponentInChildren<HalfMonthPlanPlayTest>(true); if(original!=null) break; }
                if(original==null) throw new InvalidOperationException("Full18 생활 오브젝트 없음");
                var template=UnityEngine.Object.Instantiate(original.gameObject); template.name="Life Template · 기존 생활 데이터 연결"; template.SetActive(false); SceneManager.MoveGameObjectToScene(template,destination); template.transform.SetParent(flow.lifeScreen.transform,false);
                flow.lifeTemplate=template.GetComponent<HalfMonthPlanPlayTest>();
                var serialized=new SerializedObject(flow.lifeTemplate); serialized.FindProperty("lifeSaveFileName").stringValue="game_flow_prototype_slot0.json";
                serialized.FindProperty("startingGold").intValue=0; serialized.FindProperty("requireChiefOnboarding").boolValue=true;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                foreach(GameObject panel in new[]{flow.titleScreen,flow.characterScreen,flow.prologueScreen,flow.lifeScreen}) panel.SetActive(false);
                if(!EditorSceneManager.SaveScene(destination,Path)) throw new IOException("게임 흐름 씬 저장 실패");
            }
            finally { EditorSceneManager.CloseScene(source,true); }
        }
        static GameObject Panel(Transform parent,string name,bool background)
        {
            var obj=new GameObject(name,typeof(RectTransform)); obj.transform.SetParent(parent,false);
            var rect=obj.GetComponent<RectTransform>(); rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=rect.offsetMax=Vector2.zero;
            if(background) obj.AddComponent<Image>().color=Paper;
            return obj;
        }
        static void Place(GameObject obj,float x,float y,float width,float height)
        {
            var rect=obj.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=new Vector2(0,1); rect.pivot=new Vector2(0,1); rect.anchoredPosition=new Vector2(x,-y); rect.sizeDelta=new Vector2(width,height);
        }
        static Text Label(Transform parent,string name,string text,float x,float y,float width,float height,int size,TextAnchor alignment=TextAnchor.MiddleLeft)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Text)); obj.transform.SetParent(parent,false); Place(obj,x,y,width,height);
            var label=obj.GetComponent<Text>(); label.text=text; label.font=font; label.fontSize=size; label.color=Ink; label.alignment=alignment; label.raycastTarget=false; return label;
        }
        static Button Button(Transform parent,string name,string label,float x,float y,float width,float height,UnityAction action)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button)); obj.transform.SetParent(parent,false); Place(obj,x,y,width,height); obj.GetComponent<Image>().color=Teal;
            var button=obj.GetComponent<Button>(); UnityEventTools.AddPersistentListener(button.onClick,action);
            var text=Label(obj.transform,"Label",label,0,0,width,height,22,TextAnchor.MiddleCenter); text.color=Color.white;
            return button;
        }
        static Dropdown Dropdown(Transform parent,string name,float x,float y,float width,float height)
        {
            var obj=DefaultControls.CreateDropdown(new DefaultControls.Resources()); obj.name=name; obj.transform.SetParent(parent,false); Place(obj,x,y,width,height); SetFonts(obj); return obj.GetComponent<Dropdown>();
        }
        static void SetFonts(GameObject obj) { foreach(var text in obj.GetComponentsInChildren<Text>(true)) { text.font=font; text.fontSize=22; text.color=Ink; } }
    }

    [CustomEditor(typeof(GameFlowPrototype))]
    public class GameFlowPrototypeInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            if(Application.isPlaying) return;
            EditorGUILayout.HelpBox("화면 미리보기 후 Hierarchy의 Text / Image / Button / RectTransform을 편집하세요. Play는 부팅부터 시작합니다. 생활 UI는 기존 IMGUI를 사용합니다.",MessageType.Info);
            var flow=(GameFlowPrototype)target;
            var panels=new[]{flow.bootScreen,flow.titleScreen,flow.characterScreen,flow.prologueScreen,flow.lifeScreen};
            var names=new[]{"부팅","타이틀","캐릭터 생성","프롤로그","생활"};
            for(int i=0;i<panels.Length;i++) if(GUILayout.Button(names[i]+" 미리보기"))
            { Undo.RecordObjects(panels,"Preview game flow screen"); for(int j=0;j<panels.Length;j++) panels[j].SetActive(i==j); EditorSceneManager.MarkSceneDirty(flow.gameObject.scene); }
        }
    }
}
#endif
