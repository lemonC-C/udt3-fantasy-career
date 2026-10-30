using UnityEngine;
namespace UDT3.UI
{
    public sealed class CharacterCreationView : MonoBehaviour
    {
        public UnityEngine.UI.InputField nameInput;
        public FlowBirthdayWheel month,day;
        public UnityEngine.UI.Text feedback;
        [SerializeField,HideInInspector] public UnityEngine.UI.Dropdown monthData,dayData;
        private FlowSceneController flow; private FlowSession session; private UDT3.Core.LifeCalendarDefinition calendarDefinition;
        private UnityEngine.UI.Dropdown monthInput => monthData;
        private UnityEngine.UI.Dropdown dayInput => dayData;
        private FlowBirthdayWheel monthWheel => month;
        private FlowBirthdayWheel dayWheel => day;
        public void Initialize(FlowSceneController owner)
        {
            var panelImage=nameInput.transform.parent.GetComponent<UnityEngine.UI.Image>();if(panelImage!=null)panelImage.enabled=false;
            GameUiPalette.Controls(nameInput.transform.parent);if(nameInput.placeholder!=null)nameInput.placeholder.color=GameUiPalette.Alpha(GameUiPalette.Navy,.72f);if(monthWheel!=null)monthWheel.ink=GameUiPalette.Navy;if(dayWheel!=null)dayWheel.ink=GameUiPalette.Navy;nameInput.textComponent.color=GameUiPalette.Navy;
            flow=owner; session=FlowSession.Get(); calendarDefinition=owner.calendarDefinition;
            if(nameInput.GetComponent<InputPlaceholderOnFocus>()==null)nameInput.gameObject.AddComponent<InputPlaceholderOnFocus>();
            nameInput.text=session.playerName; monthInput.value=session.month-1; RefreshDays(); dayInput.value=Mathf.Clamp(session.day-1,0,dayInput.options.Count-1);
            monthInput.onValueChanged.AddListener(OnMonthChanged); dayInput.onValueChanged.AddListener(OnDayChanged);
            if(monthWheel!=null) { monthWheel.SetRange(12,session.month); monthWheel.onValueChanged.AddListener(OnMonthWheelChanged); }
            if(dayWheel!=null) { dayWheel.SetRange(dayInput.options.Count,dayInput.value+1); dayWheel.onValueChanged.AddListener(OnDayWheelChanged); }
        }
        public void Bind(FlowSceneController f) { f.nameInput=nameInput; f.monthWheel=month; f.dayWheel=day; f.feedback=feedback; f.monthInput=monthData; f.dayInput=dayData; }
        private void OnMonthChanged(int value) { if(monthWheel!=null) monthWheel.SetValue(value+1,false); RefreshDays(); }
        private void OnDayChanged(int value) { if(dayWheel!=null) dayWheel.SetValue(value+1,false); }
        private void OnMonthWheelChanged(int value) { monthInput.value=value-1; }
        private void OnDayWheelChanged(int value) { dayInput.SetValueWithoutNotify(value-1); }
        private void OnDestroy()
        {
            if(monthInput!=null) monthInput.onValueChanged.RemoveListener(OnMonthChanged);
            if(dayInput!=null) dayInput.onValueChanged.RemoveListener(OnDayChanged);
            if(monthWheel!=null) monthWheel.onValueChanged.RemoveListener(OnMonthWheelChanged);
            if(dayWheel!=null) dayWheel.onValueChanged.RemoveListener(OnDayWheelChanged);
        }
        public void RefreshDays()
        {
            int old=dayInput.value; var days=new System.Collections.Generic.List<string>();
            for(int i=1;i<=calendarDefinition.CreateCalendar().DaysInMonth(monthInput.value+1);i++) days.Add(i+"일");
            dayInput.ClearOptions(); dayInput.AddOptions(days); dayInput.value=Mathf.Min(old,days.Count-1);
            if(dayWheel!=null) dayWheel.SetRange(days.Count,dayInput.value+1);
        }
        public void ConfirmCharacter()
        {
            if(monthWheel!=null) monthWheel.CommitSelection(); if(dayWheel!=null) dayWheel.CommitSelection();
            string name=nameInput.text.Trim(); int month=monthInput.value+1,day=dayInput.value+1;
            if(name.Length==0||name.Length>20||!calendarDefinition.CreateCalendar().IsValidBirthday(month,day)) { feedback.text="이름은 1~20자, 생일은 유효한 날짜로 입력해 주세요."; return; }
            session.playerName=name; session.month=month; session.day=day; session.profileConfirmed=true; flow.Navigate(GameFlowScreen.Prologue);
        }
    }
}
