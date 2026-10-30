using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UDT3.Core;
using UDT3.DebugTools;

namespace UDT3.UI
{
    public enum GameFlowScreen { Boot, Title, CharacterCreation, Prologue, Life }

    public sealed class GameFlowPrototype : MonoBehaviour
    {
        [Header("Hierarchy의 화면 오브젝트")]
        public GameObject bootScreen, titleScreen, characterScreen, prologueScreen, lifeScreen;
        public HalfMonthPlanPlayTest lifeTemplate;
        public LifeCalendarDefinition calendarDefinition;
        public InputField nameInput;
        public Dropdown monthInput, dayInput;
        public Text characterError, titleError, prologueSummary;
        public Button continueButton;
        [Header("임시 부팅 화면 설정")]
        [Min(0)] public float logoSeconds = 2;
        [SerializeField] private GameFlowScreen currentScreen;
        [SerializeField] private HalfMonthPlanPlayTest activeLife;
        [SerializeField] private string pendingName;
        [SerializeField] private int pendingMonth, pendingDay;
        private float bootStarted;
        public GameFlowScreen CurrentScreen => currentScreen;
        public HalfMonthPlanPlayTest ActiveLife => activeLife;

        private void Start()
        {
            bootStarted = Time.unscaledTime;
            monthInput.onValueChanged.AddListener(_ => RefreshDays());
            RefreshDays(); Show(GameFlowScreen.Boot);
        }
        private void Update()
        {
            if (currentScreen == GameFlowScreen.Boot && Time.unscaledTime - bootStarted >= logoSeconds) ShowTitle();
        }
        public void ShowTitle() { titleError.text = ""; Show(GameFlowScreen.Title); }
        public void NewGame() { characterError.text = ""; Show(GameFlowScreen.CharacterCreation); }
        public void RefreshDays()
        {
            int old = dayInput.value;
            var days = new System.Collections.Generic.List<string>();
            for (int i = 1; i <= calendarDefinition.CreateCalendar().DaysInMonth(monthInput.value + 1); i++) days.Add(i + "일");
            dayInput.ClearOptions(); dayInput.AddOptions(days); dayInput.value = Mathf.Min(old, days.Count - 1);
        }
        public void ConfirmCharacter()
        {
            string name = nameInput.text.Trim();
            int month = monthInput.value + 1, day = dayInput.value + 1;
            if (name.Length == 0 || name.Length > 20 || !calendarDefinition.CreateCalendar().IsValidBirthday(month, day))
            { characterError.text = "이름은 1~20자, 생일은 유효한 날짜로 입력해 주세요."; return; }
            pendingName = name; pendingMonth = month; pendingDay = day;
            prologueSummary.text = $"{name} · 생일 {month}월 {day}일";
            Show(GameFlowScreen.Prologue);
        }
        public void BackToCharacter() => Show(GameFlowScreen.CharacterCreation);
        public void BeginLife()
        {
            try
            {
                if (!lifeTemplate.ConfigureInitialIdentity(pendingName, pendingMonth, pendingDay)) throw new InvalidOperationException("캐릭터 정보를 적용하지 못했습니다.");
                string path = lifeTemplate.LifeSavePath;
                string stamp = DateTime.UtcNow.Ticks.ToString();
                foreach (string suffix in new[] { "", ".bak", ".tmp" })
                    if (File.Exists(path + suffix)) File.Move(path + suffix, path + "." + stamp + suffix + ".previous");
                OpenLife();
            }
            catch (Exception e) { ShowTitle(); titleError.text = e.Message; Debug.LogError("[UDT3 Flow] " + e.Message); }
        }
        public void ContinueLife()
        {
            if (!File.Exists(lifeTemplate.LifeSavePath)) { titleError.text = "이어갈 저장이 없습니다."; return; }
            OpenLife();
        }
        private void OpenLife()
        {
            activeLife = Instantiate(lifeTemplate, lifeScreen.transform);
            activeLife.name = "Live Session · 생활과 C01~C18";
            Show(GameFlowScreen.Life);
            activeLife.gameObject.SetActive(true);
            if (activeLife.IsSaveBlocked) { activeLife.gameObject.SetActive(false); ShowTitle(); titleError.text = "저장을 복원하지 못했습니다. Console을 확인해 주세요."; }
        }
        public void ReturnToTitle()
        {
            if (activeLife != null)
            {
                if (!activeLife.SaveLifeProgress("FLOW_RETURN_TITLE")) return;
                activeLife.gameObject.SetActive(false); Destroy(activeLife.gameObject); activeLife = null;
            }
            ShowTitle();
        }
        private void Show(GameFlowScreen screen)
        {
            currentScreen = screen;
            bootScreen.SetActive(screen == GameFlowScreen.Boot);
            titleScreen.SetActive(screen == GameFlowScreen.Title);
            characterScreen.SetActive(screen == GameFlowScreen.CharacterCreation);
            prologueScreen.SetActive(screen == GameFlowScreen.Prologue);
            lifeScreen.SetActive(screen == GameFlowScreen.Life);
            continueButton.interactable = File.Exists(lifeTemplate.LifeSavePath);
        }
    }
}
