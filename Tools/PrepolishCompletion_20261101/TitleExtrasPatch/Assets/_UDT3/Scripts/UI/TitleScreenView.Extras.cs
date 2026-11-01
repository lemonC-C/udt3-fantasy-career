using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UDT3.Runtime;

namespace UDT3.UI
{
    public sealed partial class TitleScreenView
    {
        TitleExtrasView extras;
        float extrasPreviousTitleAlpha;
        bool extrasPreviousTitleInteractable,extrasPreviousTitleRaycasts;
        bool extrasPreviousMenuInteractable,extrasPreviousMenuRaycasts;
        public bool IsExtraMenuOpen=>extras!=null&&extras.IsOpen;
        public TitleExtrasView ExtraMenu=>extras;

        void InitializeExtraButtons()
        {
            if(titlePanel==null)return;
            foreach(var button in titlePanel.GetComponentsInChildren<Button>(true))
            {
                bool gallery=button.name=="Gallery",options=button.name=="Options";
                if(!gallery&&!options)continue;
                button.onClick.RemoveListener(ShowGallery);button.onClick.RemoveListener(ShowOptions);
                button.interactable=GameReleaseProfile.IsFullAlpha;
                var label=button.GetComponentInChildren<Text>(true);
                if(label!=null)label.color=GameReleaseProfile.IsFullAlpha?GameGuiTheme.Ink:new Color(GameGuiTheme.Ink.r,GameGuiTheme.Ink.g,GameGuiTheme.Ink.b,.45f);
                if(!GameReleaseProfile.IsFullAlpha)continue;
                if(gallery)button.onClick.AddListener(ShowGallery);else button.onClick.AddListener(ShowOptions);
                var press=button.GetComponent<FlowButtonPressFeedback>()??button.gameObject.AddComponent<FlowButtonPressFeedback>();
                press.BindClickAudio();
            }
        }
        public void ShowOptions()=>OpenExtraMenu(false);
        public void ShowGallery()=>OpenExtraMenu(true);
        void OpenExtraMenu(bool gallery)
        {
            if(!GameReleaseProfile.IsFullAlpha||IsMenuTransitioning||IsQuitConfirmationOpen||IsMusicRoomOpen)return;
            if(extras==null)
            {
                extras=new GameObject("타이틀 · 옵션과 기억 갤러리",typeof(RectTransform)).AddComponent<TitleExtrasView>();
                extras.Build(feedback!=null?feedback.font:null,RestoreAfterExtraMenu);
            }
            extrasPreviousTitleAlpha=titleGroup.alpha;
            extrasPreviousTitleInteractable=titleGroup.interactable;extrasPreviousTitleRaycasts=titleGroup.blocksRaycasts;
            extrasPreviousMenuInteractable=menuGroup.interactable;extrasPreviousMenuRaycasts=menuGroup.blocksRaycasts;
            titleGroup.alpha=0;titleGroup.interactable=titleGroup.blocksRaycasts=false;
            menuGroup.interactable=menuGroup.blocksRaycasts=false;
            EventSystem.current?.SetSelectedGameObject(null);
            if(gallery)extras.ShowGallery();else extras.ShowOptions();
        }
        void RestoreAfterExtraMenu()
        {
            if(titleGroup==null||menuGroup==null)return;
            titleGroup.alpha=extrasPreviousTitleAlpha;
            titleGroup.interactable=extrasPreviousTitleInteractable;titleGroup.blocksRaycasts=extrasPreviousTitleRaycasts;
            menuGroup.interactable=extrasPreviousMenuInteractable;menuGroup.blocksRaycasts=extrasPreviousMenuRaycasts;
            EventSystem.current?.SetSelectedGameObject(null);
        }
        void DisposeExtraMenus()
        {
            if(extras==null)return;
            Destroy(extras.gameObject);extras=null;
        }
    }
}
