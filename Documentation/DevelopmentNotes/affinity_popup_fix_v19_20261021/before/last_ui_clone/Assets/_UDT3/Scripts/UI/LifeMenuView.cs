using System.Collections;
using System.IO;
using UDT3.Runtime;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace UDT3.UI
{
    public sealed class LifeMenuView : MonoBehaviour
    {
        public LifeSceneView life;
        public Button menuButton,outsideButton,saveButton,resumeButton,settingsButton,settingsBack,overwriteButton,cancelOverwrite;
        public Button quitButton;
        private bool returningToTitle;
        private CanvasGroup guideMenuGroup;
        public GameObject overlay,menuPanel,settingsPanel,savePanel,confirmationPanel;
        public CanvasGroup overlayGroup;
        public FlowSaveSlotPanel slotPanel;
        public Slider musicSlider,effectsSlider;
        public Text confirmationText,status;
        [Header("흰색 팝업 배경 투명도")]
        [Range(0,1)] public float popupOpacity=.9f;
        [Header("상태 박스와 같은 크기 · 생활 화면 논리 단위")]
public float headerBoxSize=54;
public Vector2 headerPadding=new Vector2(20,15);
private bool changing;
        private int pendingSlot;
        public bool IsOpen=>overlay!=null && overlay.activeSelf;
        void Start()
        {
            guideMenuGroup = menuButton.GetComponent<CanvasGroup>();
            if (guideMenuGroup == null) guideMenuGroup = menuButton.gameObject.AddComponent<CanvasGroup>();
            foreach(var panel in new[]{menuPanel,savePanel,settingsPanel,confirmationPanel})
                foreach(var image in panel.GetComponentsInChildren<Image>(true))
                    if(image.color.r>.98f && image.color.g>.98f && image.color.b>.98f && image.color.a>0){var color=image.color;color.a=popupOpacity;image.color=color;}
            var headerLabel=menuButton.GetComponentInChildren<Text>(true);if(headerLabel!=null){headerLabel.text="메뉴";headerLabel.fontSize=24;headerLabel.resizeTextForBestFit=false;headerLabel.horizontalOverflow=HorizontalWrapMode.Overflow;headerLabel.verticalOverflow=VerticalWrapMode.Overflow;headerLabel.color=Color.black;}
            var headerColors=menuButton.colors;headerColors.disabledColor=headerColors.normalColor;menuButton.colors=headerColors;
            overlay.SetActive(false);menuButton.onClick.AddListener(Open);outsideButton.onClick.AddListener(Close);
            resumeButton.onClick.AddListener(Close);saveButton.onClick.AddListener(ShowSave);settingsButton.onClick.AddListener(ShowSettings);
            settingsBack.onClick.AddListener(ShowMenu);slotPanel.back.onClick.AddListener(ShowMenu);
            overwriteButton.onClick.AddListener(ConfirmAction);cancelOverwrite.onClick.AddListener(()=>{if(returningToTitle)ShowMenu();else ShowSave();});
            if(quitButton!=null)quitButton.onClick.AddListener(ShowQuitConfirmation);
            musicSlider.onValueChanged.AddListener(v=>FlowSession.Get().SetMusicVolume(v));
            effectsSlider.onValueChanged.AddListener(v=>FlowSession.Get().SetEffectsVolume(v));
        }
        void Update()
        {
            var active=life.ActiveLife;
            var combat=life.GetComponent<DemoCombatFlow>();
            bool inDemoBattle=combat?.Battle!=null && combat.Battle.enabled && combat.Presenting;
            var battle=inDemoBattle ? combat.Battle : active?.ExplorationCombatView;
            bool inBattle=battle!=null && battle.isActiveAndEnabled && (inDemoBattle || battle.IsExplorationPresentation);
            bool combatReady=inDemoBattle ? combat.IsBattleMenuReady : inBattle &&
                !battle.IsCombatInputBlocked && active!=null && !active.IsSaveBlocked;
            menuButton.interactable=active!=null && (inBattle ? combatReady : !active.IsChiefGuideInputLocked && !active.IsScreenTransitioning) && !FlowScreenFade.Get().IsBusy;
            if (guideMenuGroup != null) {
                var core=active!=null ? active.CoreHost?.ProductionCoreUi : null;
                guideMenuGroup.alpha = active == null ? 0 : inBattle ? (battle.CombatEntryElapsed>=0 ? 0 : 1) : (active.CoreHost?.IsCoreActive==true && core!=null)
                    ? core.PresentedSceneContentAlpha*(1-core.PresentedSceneBlackAlpha)
                    : active.PresentedUpperUiAlpha * (1-active.PresentedLocalBlackAlpha) * (active.IsGuideDimActive ? .3f : 1);
            }
        }
        void LateUpdate()
        {
            var canvas=GetComponent<Canvas>();var root=(RectTransform)transform;var viewport=LifeLandscapeViewport.Resolve(Screen.width,Screen.height,Screen.safeArea,out float scale,out _);
            Vector2 point=new Vector2(viewport.xMax-headerPadding.x*scale,Screen.height-viewport.yMin-headerPadding.y*scale);
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(root,point,null,out var local)){var rect=menuButton.GetComponent<RectTransform>();rect.anchoredPosition=local-root.rect.max;rect.sizeDelta=Vector2.one*headerBoxSize*scale/canvas.scaleFactor;}
        }
        public void Open()
        {
            if(changing || !menuButton.interactable || IsOpen)return;
            EventSystem.current?.SetSelectedGameObject(null);changing=true;overlay.SetActive(true);ShowMenu();StartCoroutine(Fade(true));
        }
        public void Close() { if(!IsOpen || changing)return;StartCoroutine(Fade(false)); }
        float MenuFadeSeconds => life.ActiveLife != null ? Mathf.Max(0,life.ActiveLife.TransitionSettings.menuFade) : .5f;
        IEnumerator Fade(bool opening){
            changing=true;overlayGroup.interactable=false;overlayGroup.blocksRaycasts=true;
            float from=opening?0:overlayGroup.alpha,to=opening?1:0;double start=Time.realtimeSinceStartupAsDouble;float seconds=MenuFadeSeconds;
            while(Time.realtimeSinceStartupAsDouble-start<seconds){overlayGroup.alpha=Mathf.Lerp(from,to,Mathf.SmoothStep(0,1,(float)(Time.realtimeSinceStartupAsDouble-start)/seconds));yield return null;}
            overlayGroup.alpha=to;overlayGroup.interactable=overlayGroup.blocksRaycasts=opening;
            if(!opening)overlay.SetActive(false);changing=false;
        }
        void ApplyPanel(GameObject panel){menuPanel.SetActive(panel==menuPanel);settingsPanel.SetActive(panel==settingsPanel);savePanel.SetActive(panel==savePanel);confirmationPanel.SetActive(panel==confirmationPanel);}
        void Select(GameObject panel){if(!changing && IsOpen && overlayGroup.alpha>.99f && !panel.activeSelf)StartCoroutine(ChangePanel(panel));else ApplyPanel(panel);}
        IEnumerator ChangePanel(GameObject panel){
            changing=true;overlayGroup.interactable=false;float seconds=MenuFadeSeconds;double start=Time.realtimeSinceStartupAsDouble;
            while(Time.realtimeSinceStartupAsDouble-start<seconds){overlayGroup.alpha=1-Mathf.SmoothStep(0,1,(float)(Time.realtimeSinceStartupAsDouble-start)/seconds);yield return null;}
            overlayGroup.alpha=0;ApplyPanel(panel);start=Time.realtimeSinceStartupAsDouble;
            while(Time.realtimeSinceStartupAsDouble-start<seconds){overlayGroup.alpha=Mathf.SmoothStep(0,1,(float)(Time.realtimeSinceStartupAsDouble-start)/seconds);yield return null;}
            overlayGroup.alpha=1;overlayGroup.interactable=true;changing=false;
        }
        public void ShowMenu(){Select(menuPanel);}
        public void ShowSettings(){Select(settingsPanel);musicSlider.SetValueWithoutNotify(FlowSession.Get().masterVolume);effectsSlider.SetValueWithoutNotify(FlowSession.Get().effectsVolume);}
        public void ShowQuitConfirmation(){returningToTitle=true;confirmationText.text="타이틀로 이동할까요?";overwriteButton.GetComponentInChildren<Text>().text="이동하기";Select(confirmationPanel);}
        private void ConfirmAction(){if(returningToTitle)life.ReturnToTitle();else Save(pendingSlot);}
        public void ShowSave(){returningToTitle=false;overwriteButton.GetComponentInChildren<Text>().text="덮어쓰기";Select(savePanel);slotPanel.Present(true,choice=>{pendingSlot=choice;if(File.Exists(FlowSaveSlots.PathFor(choice))){confirmationText.text="슬롯 "+choice+"의 저장을 덮어쓸까요?";Select(confirmationPanel);}else Save(choice);});}
        public bool Save(int choice)
        {
            var active=life.ActiveLife;
            bool ok=active!=null && !active.IsSaveBlocked && active.SaveLifeProgress("MANUAL_SLOT") && RunStateFileStore.TrySaveSelectedSnapshot(active.LifeRunState,FlowSaveSlots.PathFor(choice),out _);
            ShowSave();slotPanel.feedback.text=ok ? "슬롯 "+choice+"에 저장했습니다." : "저장하지 못했습니다. 기존 저장은 유지됩니다.";return ok;
        }
    }
}

