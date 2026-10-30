#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class LifeMenuSceneUpdater
    {
        static Font font;static Sprite rounded,gear;
        const string Media="Assets/_UDT3/UI/Menu";
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();Build();
        }
        public static void Build()
        {
            Directory.CreateDirectory(Media);font=AssetDatabase.LoadAssetAtPath<Font>("Assets/_UDT3/UI/Fonts/한글고딕형-Paperlogy-1.000/Paperlogy-3Light.ttf");
            rounded=MakeSprite("White Rounded",false);gear=MakeSprite("Gear",true);
            foreach(GameFlowScreen kind in Enum.GetValues(typeof(GameFlowScreen)))
            {
                var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(kind));
                foreach(var button in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Button>(true)))
                {
                    var image=button.targetGraphic as Image;if(image==null)continue;
                    var text=button.GetComponentInChildren<Text>(true);
                    // Preserve pastel activity cards and colored input widgets.
                    bool dark=image.color.r<.18f && image.color.g<.18f && image.color.b<.18f;
                    bool white=image.color.r>.9f && image.color.g>.9f && image.color.b>.9f;
                    bool lightText=text!=null && text.color.r>.8f && text.color.g>.8f && text.color.b>.8f;
                    if(dark && lightText || kind==GameFlowScreen.Title && white && text!=null && text.color.r<.2f){Style(button);Debug.Log("[UDT3] WHITE BUTTON | "+kind+" | "+button.name);}
                }
                if(kind==GameFlowScreen.Title)BuildContinue(scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<TitleScreenView>(true)).First());
                if(kind==GameFlowScreen.Life)BuildLife(scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LifeSceneView>(true)).First());
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Debug.Log("[UDT3] LIFE MENU / FIVE MANUAL SLOTS / WHITE BUTTON SCENES BUILT");
        }
        static void BuildContinue(TitleScreenView title)
        {
            var panel=title.continuePanel.transform;
            foreach(var child in panel.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
            var slots=Slots(panel);Rect(slots.GetComponent<RectTransform>(),new Vector2(0,-215),new Vector2(880,590));Rect(slots.heading.rectTransform,new Vector2(0,245),new Vector2(850,55));
            for(int i=0;i<slots.slots.Length;i++){Rect(slots.slots[i].GetComponent<RectTransform>(),new Vector2(0,175-i*66),new Vector2(780,60));Rect(slots.captions[i].rectTransform,Vector2.zero,new Vector2(780,60));}
            Rect(slots.feedback.rectTransform,new Vector2(0,-205),new Vector2(820,36));Rect(slots.back.GetComponent<RectTransform>(),new Vector2(0,-257),new Vector2(330,60));Rect(slots.back.GetComponentInChildren<Text>().rectTransform,Vector2.zero,new Vector2(330,60));title.slotPanel=slots;title.continueSummary=slots.feedback;title.resumeButton=slots.slots[0];
            UnityEventTools.AddPersistentListener(slots.back.onClick,title.BackFromContinue);
            var flow=title.GetComponentInParent<FlowSceneController>();title.Bind(flow);
        }
        static void BuildLife(LifeSceneView life)
        {
            foreach(var renderer in life.transform.root.GetComponentsInChildren<SceneUiRenderer>(true).Where(x=>x.channel=="Life"))
            {
                var controls=renderer.GetComponentsInChildren<SceneUiControl>(true);
                foreach(var first in controls.Where(x=>x.key.EndsWith("/DrawResourceHeader/Panel/0")))
                {
                    float delta=(1120-82-372)*1920f/1120-first.generatedPosition.x;
                    foreach(var control in controls.Where(x=>x.group==first.group && x.key.Contains("/DrawResourceHeader/"))){control.generatedPosition+=Vector2.right*delta;control.GetComponent<RectTransform>().anchoredPosition+=Vector2.right*delta;}
                }
            }
            var previous=life.GetComponentInChildren<LifeMenuView>(true);if(previous!=null)UnityEngine.Object.DestroyImmediate(previous.gameObject);
            foreach(var button in life.transform.root.GetComponentsInChildren<Button>(true).Where(x=>x.name=="Save And Title").ToArray())UnityEngine.Object.DestroyImmediate(button.gameObject);
            var root=Node(life.transform,"Life Menu · 저장과 설정");var canvas=root.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=25000;
            var scaler=root.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;root.AddComponent<GraphicRaycaster>();
            var menu=root.AddComponent<LifeMenuView>();menu.life=life;
            menu.menuButton=Button(root.transform,"Menu · 메뉴","메뉴",new Vector2(0,0),new Vector2(92,92));var r=menu.menuButton.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(1,1);r.pivot=new Vector2(1,1);r.anchoredPosition=new Vector2(-34,-26);
            var label=menu.menuButton.GetComponentInChildren<Text>();label.fontSize=24;Rect(label.rectTransform,new Vector2(0,24),new Vector2(92,32));var icon=Node(menu.menuButton.transform,"Gear · 톱니바퀴").AddComponent<Image>();icon.sprite=gear;icon.color=new Color(.15f,.18f,.2f);icon.raycastTarget=false;Rect(icon.rectTransform,new Vector2(0,-17),new Vector2(42,42));
            menu.overlay=Node(root.transform,"Overlay · 전체 화면 Dim");Stretch(menu.overlay.GetComponent<RectTransform>());menu.overlayGroup=menu.overlay.AddComponent<CanvasGroup>();
            var dim=Node(menu.overlay.transform,"Outside · 바깥 터치로 닫기");Stretch(dim.GetComponent<RectTransform>());var dimImage=dim.AddComponent<Image>();dimImage.color=new Color(0,0,0,.55f);menu.outsideButton=dim.AddComponent<Button>();menu.outsideButton.targetGraphic=dimImage;menu.outsideButton.transition=Selectable.Transition.None;
            menu.menuPanel=Panel(menu.overlay.transform,"Menu · 메뉴 선택",new Vector2(540,460),false);
            menu.saveButton=Button(menu.menuPanel.transform,"Save","저장하기",new Vector2(0,53),new Vector2(420,80));
            menu.resumeButton=Button(menu.menuPanel.transform,"Resume","계속하기",new Vector2(0,159),new Vector2(420,80));
            menu.settingsButton=Button(menu.menuPanel.transform,"Settings","설정하기",new Vector2(0,-53),new Vector2(420,80));
            menu.quitButton=Button(menu.menuPanel.transform,"Quit · 타이틀로 돌아가기","그만하기",new Vector2(0,-159),new Vector2(420,80));
            menu.savePanel=Panel(menu.overlay.transform,"Save · 슬롯 선택",new Vector2(900,650));menu.slotPanel=Slots(menu.savePanel.transform);
            menu.settingsPanel=Panel(menu.overlay.transform,"Settings · 음악과 효과음",new Vector2(760,450));Label(menu.settingsPanel.transform,"Heading","설정",new Vector2(0,155),new Vector2(600,60),32);
            menu.musicSlider=Slider(menu.settingsPanel.transform,"Music · 음악","음악",40);menu.effectsSlider=Slider(menu.settingsPanel.transform,"Effects · 효과음","효과음",-60);
            menu.settingsBack=Button(menu.settingsPanel.transform,"Back","뒤로가기",new Vector2(0,-160),new Vector2(300,64));
            menu.confirmationPanel=Panel(menu.overlay.transform,"Confirm · 덮어쓰기",new Vector2(700,300));menu.confirmationText=Label(menu.confirmationPanel.transform,"Question","저장을 덮어쓸까요?",new Vector2(0,60),new Vector2(640,80),28);
            menu.overwriteButton=Button(menu.confirmationPanel.transform,"Overwrite","덮어쓰기",new Vector2(-155,-65),new Vector2(280,64));menu.cancelOverwrite=Button(menu.confirmationPanel.transform,"Cancel","취소",new Vector2(155,-65),new Vector2(280,64));
            menu.overlay.SetActive(false);string folder="Assets/_UDT3/Prefabs/SceneUI/Life";Directory.CreateDirectory(folder);AssetDatabase.Refresh();PrefabUtility.SaveAsPrefabAsset(root,folder+"/Life Menu · 저장과 설정.prefab");
        }
        static FlowSaveSlotPanel Slots(Transform parent)
        {
            var root=Panel(parent,"Slots · 자동 저장과 수동 저장",new Vector2(880,630),false);var panel=root.AddComponent<FlowSaveSlotPanel>();
            panel.heading=Label(root.transform,"Heading","이어갈 저장을 선택하세요",new Vector2(0,275),new Vector2(850,54),32);
            panel.slots=new Button[6];panel.captions=new Text[6];
            for(int i=0;i<6;i++){panel.slots[i]=Button(root.transform,"Slot "+i,"슬롯 "+i,new Vector2(0,200-i*80),new Vector2(780,76));panel.captions[i]=panel.slots[i].GetComponentInChildren<Text>();panel.captions[i].fontSize=24;}
            panel.feedback=Label(root.transform,"Feedback","",new Vector2(0,-235),new Vector2(820,32),24);
            panel.back=Button(root.transform,"Back","뒤로가기",new Vector2(0,-345),new Vector2(330,64));return panel;
        }
        static Slider Slider(Transform parent,string name,string label,float y)
        {
            Label(parent,name+" Label",label,new Vector2(-250,y),new Vector2(160,60),28);
            var obj=DefaultControls.CreateSlider(new DefaultControls.Resources());obj.name=name;obj.transform.SetParent(parent,false);Rect(obj.GetComponent<RectTransform>(),new Vector2(75,y),new Vector2(400,38));var slider=obj.GetComponent<Slider>();slider.minValue=0;slider.maxValue=1;slider.value=1;slider.navigation=new Navigation{mode=Navigation.Mode.None};obj.transform.Find("Background").GetComponent<Image>().color=new Color(.12f,.18f,.2f,.2f);slider.fillRect.GetComponent<Image>().color=new Color(.24f,.49f,.51f);slider.handleRect.GetComponent<Image>().color=new Color(.13f,.28f,.3f);return slider;
        }
        static GameObject Node(Transform parent,string name){var obj=new GameObject(name,typeof(RectTransform));obj.transform.SetParent(parent,false);return obj;}
        static GameObject Panel(Transform parent,string name,Vector2 size,bool visible=true){var obj=Node(parent,name);Rect(obj.GetComponent<RectTransform>(),Vector2.zero,size);var image=obj.AddComponent<Image>();image.sprite=rounded;image.type=Image.Type.Sliced;image.color=visible ? new Color(1,1,1,.9f) : Color.clear;image.raycastTarget=true;return obj;}
        static Text Label(Transform parent,string name,string text,Vector2 pos,Vector2 size,int fontSize){var obj=Node(parent,name);var t=obj.AddComponent<Text>();t.font=font;t.fontSize=fontSize;t.text=text;t.color=Color.black;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;Rect(t.rectTransform,pos,size);return t;}
        static Button Button(Transform parent,string name,string caption,Vector2 pos,Vector2 size){var obj=Node(parent,name);Rect(obj.GetComponent<RectTransform>(),pos,size);var image=obj.AddComponent<Image>();var button=obj.AddComponent<Button>();button.targetGraphic=image;Label(obj.transform,"Label",caption,Vector2.zero,size,28);obj.AddComponent<FlowButtonPressFeedback>();Style(button);return button;}
        static void Style(Button button){var image=button.targetGraphic as Image;image.sprite=rounded;image.type=Image.Type.Sliced;image.color=new Color(1,1,1,.9f);var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.92f,.92f,.92f,1);colors.pressedColor=new Color(.78f,.78f,.78f,1);colors.disabledColor=new Color(1,1,1,.45f);button.colors=colors;foreach(var text in button.GetComponentsInChildren<Text>(true))text.color=Color.black;}
        static void Stretch(RectTransform rect){rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;}
        static void Rect(RectTransform rect,Vector2 position,Vector2 size){rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=position;rect.sizeDelta=size;}
        static Sprite MakeSprite(string name,bool cog)
        {
            var texture=new Texture2D(64,64,TextureFormat.RGBA32,false);
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            {
                var p=new Vector2(x-31.5f,y-31.5f);bool fill;
                if(cog){float angle=Mathf.Atan2(p.y,p.x);float radius=p.magnitude;float outer=24+5*Mathf.Cos(angle*10);fill=radius<outer && radius>11;}
                else {float dx=Mathf.Max(Mathf.Abs(p.x)-19.5f,0);float dy=Mathf.Max(Mathf.Abs(p.y)-19.5f,0);fill=dx*dx+dy*dy<=144;}
                texture.SetPixel(x,y,fill ? Color.white : Color.clear);
            }
            texture.Apply();string path=Media+"/"+name+".png";File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);AssetDatabase.ImportAsset(path);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteBorder=cog ? Vector4.zero : new Vector4(14,14,14,14);importer.alphaIsTransparency=true;importer.filterMode=FilterMode.Bilinear;var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.spriteImportMode=SpriteImportMode.Single;importer.spriteBorder=cog ? Vector4.zero : new Vector4(14,14,14,14);importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
#endif








