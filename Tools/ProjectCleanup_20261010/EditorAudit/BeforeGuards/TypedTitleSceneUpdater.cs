#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class TypedTitleSceneUpdater
    {
        const string Folder="Tools/SceneUiObjects_20261008";
        static TypedTitleSceneUpdater(){EditorApplication.update+=Pending;}
        static void Pending()
        {
            string marker=Folder+"/apply-typed-title-v1.request";
            if(Application.isBatchMode || !File.Exists(marker) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)return;
            Apply();File.Delete(marker);
        }
        public static void ApplyIsolated(){RoutineDialogueAudit.RequireIsolated();Apply();}
        public static void Apply()
        {
            string path=FlowSceneController.ScenePath(GameFlowScreen.Title);var scene=SceneManager.GetSceneByPath(path);bool close=!scene.isLoaded;
            if(close)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();var parent=flow.titlePanel.transform;
            var oldLogo=parent.GetComponentInChildren<TitleLogoEntrance>(true);Vector2 position=new Vector2(0,-350);
            if(oldLogo!=null){position=oldLogo.gameNameLogo.rectTransform.anchoredPosition;oldLogo.gameObject.SetActive(false);}
            foreach(var text in parent.GetComponentsInChildren<Text>(true).Where(x=>x.name=="Game Title" || x.name=="Subtitle"))text.gameObject.SetActive(false);
            var old=parent.Find("Title Text · 타이핑");if(old!=null)Object.DestroyImmediate(old.gameObject);
            var tint=parent.Find("Title Readability · 배경 명도");
            if(tint==null)
            {
                var obj=new GameObject("Title Readability · 배경 명도",typeof(RectTransform),typeof(Image));obj.transform.SetParent(parent,false);obj.transform.SetAsFirstSibling();Stretch((RectTransform)obj.transform);var image=obj.GetComponent<Image>();image.color=new Color(.025f,.035f,.06f,.72f);image.raycastTarget=false;
            }
            var root=new GameObject("Title Text · 타이핑",typeof(RectTransform));root.transform.SetParent(parent,false);Stretch((RectTransform)root.transform);
            var view=root.AddComponent<TitleTextEntrance>();var font=AssetDatabase.LoadAssetAtPath<Font>("Assets/_UDT3/UI/Fonts/한글고딕형-Paperlogy-1.000/Paperlogy-3Light.ttf");
            view.expeditionTitle=Label(root.transform,"01 · 우당탕원정대",view.expeditionText,font,40,position+Vector2.up*110,new Vector2(1200,80));
            view.gameTitle=Label(root.transform,"02 · 내 판타지 직업은?",view.gameText,font,80,position,new Vector2(1400,130));
            string dir="Assets/_UDT3/Prefabs/SceneUI/Title";Directory.CreateDirectory(dir);AssetDatabase.Refresh();PrefabUtility.SaveAsPrefabAsset(root,dir+"/Title Text · 타이핑.prefab");
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();if(close)EditorSceneManager.CloseScene(scene,true);Debug.Log("[UDT3] TYPED WHITE NEON TITLE OBJECTS APPLIED");
        }
        static void Stretch(RectTransform rect){rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;}
        static Text Label(Transform parent,string name,string content,Font font,int size,Vector2 position,Vector2 dimensions)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Text),typeof(SoftWhiteTextGlow));obj.transform.SetParent(parent,false);var text=obj.GetComponent<Text>();text.font=font;text.fontSize=size;text.text=content;text.color=Color.white;text.alignment=TextAnchor.MiddleLeft;text.raycastTarget=false;text.supportRichText=false;text.horizontalOverflow=HorizontalWrapMode.Overflow;
            var rect=text.rectTransform;rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=position;dimensions.x=new GUIStyle{font=font,fontSize=size}.CalcSize(new GUIContent(content)).x+16;rect.sizeDelta=dimensions;return text;
        }
    }
}
#endif