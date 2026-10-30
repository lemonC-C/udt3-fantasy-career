using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    /// <summary>Isolated in-memory calendar preview. No RunState or save access.</summary>
    public sealed class LifeCalendarPlayTest : MonoBehaviour
    {
        [SerializeField] private LifeCalendarDefinition definition;
        [SerializeField] private GameTypography typography;
        private LifeCalendar calendar;
        private int offset;
        private string error;
        private Vector2 scroll;
        private GUIStyle heading;
        private GUIStyle body;
        private GUIStyle button;
        private Font koreanFont;

        public LifeCalendar Calendar => calendar;
        public int Offset => offset;
        public int DrawCount { get; private set; }

        private void Awake()
        {
            offset = 0;
        }

        private void OnEnable()
        {
            // Script reload restores the component without calling Awake again.
            // Rebuild the nonserialized calculator from its authored definition.
            try
            {
                if (definition == null)
                    throw new InvalidOperationException("달력 데이터가 연결되지 않았습니다.");
                calendar = definition.CreateCalendar();
            }
            catch (Exception exception)
            {
                error = exception.Message;
                Debug.LogError("[UDT3] Calendar Play Test: " + error, this);
                enabled = false;
            }
        }

        public bool NextHalfMonth()
        {
            if (calendar == null || !calendar.TryGetNextOffset(offset, out int next))
                return false;
            offset = next;
            return true;
        }

        public bool PreviousHalfMonth()
        {
            if (calendar == null || offset == 0)
                return false;
            offset--;
            return true;
        }

        public void ShowDate(int year, int month, int half)
        {
            offset = calendar.GetOffset(year, month, half);
        }

        public void ResetPreview()
        {
            offset = 0;
        }

        private void OnGUI()
        {
            if (calendar == null)
                return;
            EnsureStyles();
            DrawCount++;
            float width = Mathf.Max(240, Mathf.Min(840, Screen.width - 32));
            float height = Mathf.Max(160, Screen.height - 32);
            GUILayout.BeginArea(new Rect((Screen.width - width) / 2, 16, width, height), GUI.skin.box);
            scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("시간 흐름 플레이 테스트", heading);
            GUILayout.Label("다음 반달을 눌러 날짜 흐름을 확인해 보세요.", body);
            GUILayout.Space(12);

            LifeCalendarDate date = calendar.GetDate(offset);
            GUILayout.Label($"{date.CalendarYear}년 {date.Month}월", heading);
            string[] days = { "일", "월", "화", "수", "목", "금", "토" };
            GUILayout.Label($"이달 1일은 {days[(int)calendar.GetDayOfWeek(date.CalendarYear, date.Month, 1)]}요일 · {calendar.DaysInMonth(date.Month)}일", body);
            GUILayout.Label($"{offset + 1} / {calendar.TotalHalfMonths}번째 반달", body);
            GUILayout.Label($"이번 반달의 활동 자리: {date.FirstActivitySlotNumber}~{date.LastActivitySlotNumber} / {calendar.TotalActivitySlots}", body);
            GUILayout.Label("활동 자리는 날짜에 따른 순번입니다. 아직 활동을 실행하지는 않습니다.", body);
            GUILayout.Space(12);

            GUILayout.BeginHorizontal();
            GUI.enabled = offset > 0;
            if (GUILayout.Button("이전 반달", button)) PreviousHalfMonth();
            GUI.enabled = offset < calendar.TotalHalfMonths - 1;
            if (GUILayout.Button("다음 반달", button)) NextHalfMonth();
            GUI.enabled = true;
            GUILayout.EndHorizontal();

            GUILayout.Space(12);
            GUILayout.Label("경계 날짜 바로 확인", body);
            if (GUILayout.Button("1년차 마지막 반달", button))
            {
                LifeCalendarDate last = calendar.GetDate(calendar.HalfMonthsPerYear - 1);
                ShowDate(last.Year, last.Month, last.Half);
            }
            if (GUILayout.Button("5년 흐름의 마지막 반달", button))
            {
                LifeCalendarDate last = calendar.GetDate(calendar.TotalHalfMonths - 1);
                ShowDate(last.Year, last.Month, last.Half);
            }
            if (GUILayout.Button("처음부터 확인", button)) ResetPreview();

            GUILayout.Space(12);
            GUILayout.Label(offset == calendar.TotalHalfMonths - 1
                ? "마지막 반달입니다. 다음 날짜로 넘어가지 않습니다." : " ", body);
            GUILayout.Label("이번 범위: 날짜 이동과 종료 경계. 활동 계획·정산·사건 연결은 다음 단계입니다.", body);
            GUILayout.Label("테스트 진행은 저장하지 않으며 Play를 다시 시작하면 처음으로 돌아갑니다.", body);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void EnsureStyles()
        {
            if (heading != null) return;
            if (typography == null) throw new InvalidOperationException("달력 화면 폰트 데이터가 없습니다.");
            typography.Validate();
            koreanFont = typography.InterfaceFont;
            body = new GUIStyle(GUI.skin.label) { font = koreanFont, fontSize = 14, wordWrap = true };
            heading = new GUIStyle(body) { font = typography.TitleFont, fontSize = 14, fontStyle = FontStyle.Normal };
            button = new GUIStyle(GUI.skin.button)
            {
                font = koreanFont, fontSize = 14, wordWrap = true,
                padding = new RectOffset(12, 12, 10, 10)
            };
        }

        // Imported fonts are shared project assets and are never destroyed by a view.
    }
}
