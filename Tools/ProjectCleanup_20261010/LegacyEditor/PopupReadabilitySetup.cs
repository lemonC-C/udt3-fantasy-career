#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class PopupReadabilitySetup
    {
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));
            var menu=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<LifeMenuView>(true)).First();
            menu.popupOpacity=.9f;
            ((RectTransform)menu.savePanel.transform).sizeDelta=new Vector2(900,650);
            var slots=menu.slotPanel;((RectTransform)slots.transform).sizeDelta=new Vector2(880,630);
            slots.heading.rectTransform.anchoredPosition=new Vector2(0,275);slots.heading.rectTransform.sizeDelta=new Vector2(850,54);
            for(int i=0;i<slots.slots.Length;i++)slots.slots[i].GetComponent<RectTransform>().anchoredPosition=new Vector2(0,200-i*80);
            slots.feedback.rectTransform.anchoredPosition=new Vector2(0,-235);slots.feedback.rectTransform.sizeDelta=new Vector2(820,32);slots.feedback.fontSize=20;
            foreach(var panel in new[]{menu.menuPanel,menu.savePanel,menu.settingsPanel,menu.confirmationPanel})
                foreach(var image in panel.GetComponentsInChildren<Image>(true))
                    if(image.color.r>.98f && image.color.g>.98f && image.color.b>.98f && image.color.a>0){var color=image.color;color.a=.9f;image.color=color;}
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            PrefabUtility.SaveAsPrefabAsset(menu.gameObject,"Assets/_UDT3/Prefabs/SceneUI/Life/Life Menu · 저장과 설정.prefab");
            Debug.Log("[UDT3] COMPACT SAVE POPUP SETUP PASS | Height650 | StatusHeight32 | WhiteAlpha50");
        }
    }
}
#endif
