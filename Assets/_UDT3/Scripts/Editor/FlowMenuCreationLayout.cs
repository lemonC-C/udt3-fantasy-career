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
using UDT3.UI;

namespace UDT3.EditorTools
{
    public static class FlowMenuCreationLayout
    {
        public const string ButtonSpritePath="Assets/_UDT3/UI/FlowRoundedPanel.png";
        static Sprite rounded;
        static Font font;
        static readonly Color Ink=new Color(.16f,.25f,.24f);
        [MenuItem("UDT3/게임 흐름/타이틀 메뉴·이름 생일 구성 적용")]
        public static void Apply()
        {
            if (!LegacyEditorToolPolicy.TryAllowMutation(nameof(FlowMenuCreationLayout) + ".Apply")) return;
            rounded=CreateRoundedSprite();
            font=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset").InterfaceFont;
            Patch(GameFlowScreen.Title,Title);
            Patch(GameFlowScreen.CharacterCreation,Character);
            AssetDatabase.SaveAssets();
            Debug.Log("[UDT3] MENU CREATION LAYOUT PASS | Title6 | Active2 | NoMenuBox | RoundedBlack70 | MonthDayWheels");
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated(); Apply(); }
        static void Patch(GameFlowScreen screen,Action<FlowSceneController> update)
        {
            string path=FlowSceneController.ScenePath(screen);
            var scene=SceneManager.GetSceneByPath(path); bool close=!scene.isLoaded;
            if(close) scene=EditorSceneManager.OpenScene(path,Application.isBatchMode?OpenSceneMode.Single:OpenSceneMode.Additive);
            var flow=scene.GetRootGameObjects().Select(x=>x.GetComponent<FlowSceneController>()).First(x=>x!=null);
            update(flow); EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene,path)) throw new IOException("Scene save failed: "+path);
            if(close&&!Application.isBatchMode) EditorSceneManager.CloseScene(scene,true);
        }
        static void Title(FlowSceneController flow)
        {
            var parent=flow.titlePanel.transform;
            foreach(var button in parent.GetComponentsInChildren<Button>(true)) UnityEngine.Object.DestroyImmediate(button.gameObject);
            foreach(Transform child in parent.Cast<Transform>().ToArray())
                if(child.name.StartsWith("Menu Box")) UnityEngine.Object.DestroyImmediate(child.gameObject);
            string[] names={"New Game","Continue","Music","Gallery","Options","Quit"};
            string[] labels={"새 게임","이어하기","뮤직","갤러리","옵션","그만하기"};
            for(int i=0;i<6;i++)
            {
                var button=Button(parent,names[i],labels[i],33,i==0 ? (UnityAction)flow.NewGame : i==1 ? flow.ShowContinueScreen : null);
                Bottom(button.GetComponent<RectTransform>(),70+(5-i)*76,360,64);
                button.interactable=i<2 || i==5;
                if(i>=2 && i!=5) button.GetComponentInChildren<Text>().color=new Color(1,1,1,.45f);
                if(i==1) flow.continueButton=button;
            }
            Bottom(flow.feedback.rectTransform,22,1000,36);
            flow.titlePanel.SetActive(true); flow.continuePanel.SetActive(false);
            foreach(var button in flow.continuePanel.GetComponentsInChildren<Button>(true)) StyleButton(button);
        }
        static void Character(FlowSceneController flow)
        {
            Transform panel=flow.nameInput.transform.parent;
            var adapters=new GameObject("Birthday Data · 기존 저장 연결",typeof(RectTransform)); adapters.transform.SetParent(panel,false);
            flow.monthInput.transform.SetParent(adapters.transform,false); flow.dayInput.transform.SetParent(adapters.transform,false); adapters.SetActive(false);
            foreach(Transform child in panel.Cast<Transform>().ToArray())
            {
                if(child==adapters.transform || flow.backgroundView!=null && child==flow.backgroundView.transform) continue;
                UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
            var question=Label(panel,"Name Question","당신의 이름은?",28); Centre(question.rectTransform,0,230,700,48);
            var input=DefaultControls.CreateInputField(new DefaultControls.Resources()); input.name="Name Input"; input.transform.SetParent(panel,false);
            Centre(input.GetComponent<RectTransform>(),0,160,560,64);
            var image=input.GetComponent<Image>(); image.sprite=rounded; image.type=Image.Type.Sliced; image.color=new Color(1,1,1,.85f);
            flow.nameInput=input.GetComponent<InputField>(); flow.nameInput.characterLimit=20; input.AddComponent<InputPlaceholderOnFocus>();
            foreach(var text in input.GetComponentsInChildren<Text>(true)) { text.font=font; text.fontSize=24; text.color=Ink; text.alignment=TextAnchor.MiddleCenter; text.resizeTextForBestFit=false; }
            input.transform.Find("Placeholder").GetComponent<Text>().text="이름을 입력하세요";
            var birthday=Label(panel,"Birthday Question","당신의 생일은?",28); Centre(birthday.rectTransform,0,65,700,48);
            flow.monthWheel=Wheel(panel,"Birth Month · 스크롤",12,"월",-132,-95);
            flow.dayWheel=Wheel(panel,"Birth Day · 스크롤",31,"일",132,-95);
            flow.feedback=Label(panel,"Validation","",20); Centre(flow.feedback.rectTransform,0,-250,900,50);
            var back=Button(panel,"Back","뒤로가기",24,flow.ShowTitle); Bottom(back.GetComponent<RectTransform>(),100,360,64); back.GetComponent<RectTransform>().anchoredPosition+=new Vector2(-190,0);
            var confirm=Button(panel,"Confirm","결정",24,flow.ConfirmCharacter); Bottom(confirm.GetComponent<RectTransform>(),100,360,64); confirm.GetComponent<RectTransform>().anchoredPosition+=new Vector2(190,0);
            flow.ApplySceneTextSize();
        }
        static FlowBirthdayWheel Wheel(Transform parent,string name,int count,string suffix,float x,float y)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(ScrollRect),typeof(FlowBirthdayWheel)); root.transform.SetParent(parent,false);
            Centre(root.GetComponent<RectTransform>(),x,y,240,240); var image=root.GetComponent<Image>(); image.sprite=rounded; image.type=Image.Type.Sliced; image.color=new Color(1,1,1,.7f);
            var selection=new GameObject("Centre Selection",typeof(RectTransform),typeof(Image)); selection.transform.SetParent(root.transform,false); Centre(selection.GetComponent<RectTransform>(),0,0,220,48); selection.GetComponent<Image>().sprite=rounded; selection.GetComponent<Image>().type=Image.Type.Sliced; selection.GetComponent<Image>().color=new Color(0,0,0,.08f); selection.GetComponent<Image>().raycastTarget=false;
            var viewport=new GameObject("Viewport",typeof(RectTransform),typeof(RectMask2D),typeof(Image)); viewport.transform.SetParent(root.transform,false); Stretch(viewport.GetComponent<RectTransform>()); viewport.GetComponent<Image>().color=Color.clear;
            var content=new GameObject("Content · 월 또는 일",typeof(RectTransform)); content.transform.SetParent(viewport.transform,false);
            var rect=content.GetComponent<RectTransform>(); rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,1); rect.anchoredPosition=Vector2.zero; rect.sizeDelta=new Vector2(240,(count+4)*48);
            var wheel=root.GetComponent<FlowBirthdayWheel>(); wheel.scroll=root.GetComponent<ScrollRect>(); wheel.scroll.content=rect; wheel.scroll.viewport=viewport.GetComponent<RectTransform>(); wheel.scroll.horizontal=false; wheel.scroll.vertical=true; wheel.scroll.movementType=ScrollRect.MovementType.Clamped; wheel.scroll.scrollSensitivity=48; wheel.scroll.inertia=true;
            wheel.rows=new Text[count]; wheel.suffix=suffix;
            for(int i=0;i<count;i++) { var text=Label(content.transform,"Value "+(i+1),(i+1)+suffix,24); var row=text.rectTransform; row.anchorMin=row.anchorMax=new Vector2(.5f,1); row.pivot=new Vector2(.5f,.5f); row.anchoredPosition=new Vector2(0,-(i+2.5f)*48); row.sizeDelta=new Vector2(220,48); wheel.rows[i]=text; }
            wheel.SetRange(count,1); return wheel;
        }
        static Button Button(Transform parent,string name,string caption,int size,UnityAction action)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button)); root.transform.SetParent(parent,false);
            var button=root.GetComponent<Button>(); StyleButton(button);
            if(action!=null) UnityEventTools.AddPersistentListener(button.onClick,action);
            var label=Label(root.transform,"Label",caption,size); label.color=Color.white; Stretch(label.rectTransform);
            return button;
        }
        static void StyleButton(Button button)
        {
            var image=button.GetComponent<Image>(); image.sprite=rounded; image.type=Image.Type.Sliced; image.color=new Color(0,0,0,.7f); image.raycastTarget=true;
            button.targetGraphic=image; var colors=button.colors; colors.normalColor=Color.white; colors.highlightedColor=Color.white; colors.pressedColor=new Color(.85f,.85f,.85f,1); colors.selectedColor=Color.white; colors.disabledColor=Color.white; button.colors=colors;
            foreach(var outline in button.GetComponents<Outline>()) UnityEngine.Object.DestroyImmediate(outline);
        }
        static Text Label(Transform parent,string name,string caption,int size)
        {
            var root=new GameObject(name,typeof(RectTransform),typeof(Text)); root.transform.SetParent(parent,false);
            var text=root.GetComponent<Text>(); text.font=font; text.text=caption; text.fontSize=size; text.color=Ink; text.alignment=TextAnchor.MiddleCenter; text.raycastTarget=false; return text;
        }
        static void Centre(RectTransform r,float x,float y,float width,float height) { r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.anchoredPosition=new Vector2(x,y); r.sizeDelta=new Vector2(width,height); }
        static void Bottom(RectTransform r,float y,float width,float height) { r.anchorMin=r.anchorMax=new Vector2(.5f,0); r.pivot=new Vector2(.5f,0); r.anchoredPosition=new Vector2(0,y); r.sizeDelta=new Vector2(width,height); }
        static void Stretch(RectTransform r) { r.anchorMin=Vector2.zero; r.anchorMax=Vector2.one; r.offsetMin=r.offsetMax=Vector2.zero; }
        static Sprite CreateRoundedSprite()
        {
            if(!File.Exists(ButtonSpritePath))
            {
                var texture=new Texture2D(64,64,TextureFormat.RGBA32,false);
                for(int y=0;y<64;y++) for(int x=0;x<64;x++)
                {
                    float dx=Mathf.Max(18-(x+.5f),(x+.5f)-46),dy=Mathf.Max(18-(y+.5f),(y+.5f)-46);
                    float d=Mathf.Sqrt(Mathf.Max(0,dx)*Mathf.Max(0,dx)+Mathf.Max(0,dy)*Mathf.Max(0,dy));
                    texture.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(18-d+.5f)));
                }
                texture.Apply(); File.WriteAllBytes(ButtonSpritePath,texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture); AssetDatabase.ImportAsset(ButtonSpritePath);
            }
            var importer=(TextureImporter)AssetImporter.GetAtPath(ButtonSpritePath); importer.textureType=TextureImporterType.Sprite; importer.spriteImportMode=SpriteImportMode.Single; importer.spriteBorder=new Vector4(18,18,18,18); importer.mipmapEnabled=false; importer.alphaIsTransparency=true; importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(ButtonSpritePath);
        }
    }
}
#endif
