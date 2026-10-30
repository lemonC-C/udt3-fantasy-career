using UnityEngine;
namespace UDT3.UI
{
    public sealed partial class TitleScreenView
    {
        public void ReplayWebPreparedEntrance()
        {
            if(flow==null || menuGroup==null)return;
            StopAllCoroutines();switchingMenu=false;waitingForEntrance=true;
            if(continuePanel!=null)continuePanel.SetActive(false);
            if(titlePanel!=null)titlePanel.SetActive(true);
            if(titleGroup!=null){titleGroup.alpha=1;titleGroup.interactable=titleGroup.blocksRaycasts=true;}
            menuGroup.alpha=0;menuGroup.interactable=menuGroup.blocksRaycasts=false;
            var entrance=flow.GetComponentInChildren<TitleTextEntrance>(true);
            if(entrance!=null)StartCoroutine(entrance.PlayText());
            StartCoroutine(RevealInitialMenu(TitleTextEntrance.MenuRevealDelay,entrance!=null?entrance.menuFadeSeconds:1));
        }
    }
}
