#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class MenuQuitSetup
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.CharacterCreation));
            var creation=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<CharacterCreationView>(true)).First();
            var image=creation.nameInput.transform.parent.GetComponent<Image>();if(image!=null)image.enabled=false;
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));
            var menu=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LifeMenuView>(true)).First();
            if(menu.quitButton==null){menu.quitButton=Object.Instantiate(menu.settingsButton,menu.menuPanel.transform);menu.quitButton.name="Quit · 타이틀로 돌아가기";menu.quitButton.onClick=new Button.ButtonClickedEvent();}
            menu.quitButton.GetComponentInChildren<Text>().text="그만하기";
            ((RectTransform)menu.menuPanel.transform).sizeDelta=new Vector2(540,460);
            var buttons=new[]{menu.resumeButton,menu.saveButton,menu.settingsButton,menu.quitButton};
            for(int i=0;i<buttons.Length;i++){buttons[i].transform.SetSiblingIndex(i);buttons[i].GetComponent<RectTransform>().anchoredPosition=new Vector2(0,159-i*106);}
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            PrefabUtility.SaveAsPrefabAsset(menu.gameObject,"Assets/_UDT3/Prefabs/SceneUI/Life/Life Menu · 저장과 설정.prefab");
            Debug.Log("[UDT3] MENU QUIT SETUP PASS | CreationBackdropDisabled | FourOrderedButtons | Confirmation");
        }
    }
}
#endif
