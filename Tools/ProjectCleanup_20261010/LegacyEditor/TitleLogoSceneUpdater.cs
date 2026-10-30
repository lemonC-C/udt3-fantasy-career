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
    [InitializeOnLoad] public static class TitleLogoSceneUpdater
    {
        const string Folder="Tools/SceneUiObjects_20261008";
        static TitleLogoSceneUpdater() { EditorApplication.update+=Pending; }
        static void Pending()
        {
            string marker=Folder+"/apply-title-logo-v1.request";
            if(Application.isBatchMode || !File.Exists(marker) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)return;
            Apply();ApplyStats();File.Delete(marker);
        }
        public static void ApplyIsolated() { RoutineDialogueAudit.RequireIsolated();Apply(); }
        public static void Apply()
        {
            string art="Assets/_UDT3/Art/Title/";
            foreach(string filename in new[]{"우당탕 원정대 어드벤처 로고.png","내 판타지 직업은 RPG 타이틀.png","반짝이는 은하수 황금 물음표 아이콘.png"})
            {
                string file=art+filename;AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
                var importer=(TextureImporter)AssetImporter.GetAtPath(file);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.maxTextureSize=4096;importer.SaveAndReimport();
            }
            string path=FlowSceneController.ScenePath(GameFlowScreen.Title);var scene=SceneManager.GetSceneByPath(path);bool close=!scene.isLoaded;
            if(close)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();
            var parent=flow.titlePanel.transform;
            foreach(var text in parent.GetComponentsInChildren<Text>(true).Where(x=>x.name=="Game Title" || x.name=="Subtitle"))text.gameObject.SetActive(false);
            Transform old=parent.Find("Title Logo · 순차 등장");if(old!=null)Object.DestroyImmediate(old.gameObject);
            var root=new GameObject("Title Logo · 순차 등장",typeof(RectTransform));root.transform.SetParent(parent,false);
            var rect=(RectTransform)root.transform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            var anim=root.AddComponent<TitleLogoEntrance>();
            anim.expeditionLogo=Image(root.transform,"01 · 우당탕 원정대",art+"우당탕 원정대 어드벤처 로고.png",new Vector2(-90,-35),new Vector2(260,173));
            anim.gameNameLogo=Image(root.transform,"02 · 내 판타지 직업은",art+"내 판타지 직업은 RPG 타이틀.png",new Vector2(-90,-185),new Vector2(1240,413.33f));
            anim.questionMark=Image(root.transform,"03 · 물음표 · 시계방향 띠용",art+"반짝이는 은하수 황금 물음표 아이콘.png",new Vector2(520,-305),new Vector2(260,240));
            foreach(var i in new[]{anim.expeditionLogo,anim.gameNameLogo,anim.questionMark}) { var group=i.gameObject.AddComponent<CanvasGroup>();group.interactable=group.blocksRaycasts=false; }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();if(close)EditorSceneManager.CloseScene(scene,true);Debug.Log("[UDT3] TITLE LOGO OBJECTS APPLIED");
        }
        public static void ApplyAllIsolated() { RoutineDialogueAudit.RequireIsolated();Apply();ApplyStats(); }
        static void ApplyStats()
        {
            SceneUiSceneBuilder.ImportGeneratedSprites();string path=FlowSceneController.ScenePath(GameFlowScreen.Life);var scene=SceneManager.GetSceneByPath(path);bool close=!scene.isLoaded;if(close)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var renderer=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiRenderer>(true)).First(x=>x.channel=="Life");
            const string name="Life · Stats";foreach(Transform group in renderer.transform.Cast<Transform>().Where(x=>x.name==name).ToArray())Object.DestroyImmediate(group.gameObject);
            renderer.BindAuthoredControls();var archive=JsonUtility.FromJson<SceneUiArchive>(File.ReadAllText(Folder+"/Life.json"));
            foreach(var d in archive.controls.Where(x=>x.group==name)) { d.color.a=d.textColor.a=1;renderer.Author(d); }
            var authored=renderer.transform.Cast<Transform>().First(x=>x.name==name);PrefabUtility.SaveAsPrefabAsset(authored.gameObject,"Assets/_UDT3/Prefabs/SceneUI/Life/"+name+".prefab");authored.gameObject.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();if(close)EditorSceneManager.CloseScene(scene,true);Debug.Log("[UDT3] COMPACT STATS OBJECTS APPLIED");
        }
        static Image Image(Transform parent,string name,string path,Vector2 position,Vector2 size)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));obj.transform.SetParent(parent,false);var image=obj.GetComponent<Image>();image.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);image.preserveAspect=true;image.raycastTarget=false;
            var rect=image.rectTransform;rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.pivot=new Vector2(.5f,.5f);rect.anchoredPosition=position+Vector2.down*size.y*.5f;rect.sizeDelta=size;return image;
        }
    }
}
#endif