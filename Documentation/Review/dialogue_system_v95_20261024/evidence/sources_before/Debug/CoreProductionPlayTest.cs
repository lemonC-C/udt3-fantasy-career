using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;

namespace UDT3.DebugTools
{
    /// <summary>Explicit current-content rehearsal in a separate technical slot. It never uses the life or default Core slot.</summary>
    public sealed class CoreProductionPlayTest : MonoBehaviour
    {
        [SerializeField] private CoreEventCatalog catalog;
        [SerializeField] private GameTypography typography;
        [SerializeField] private string saveFileName = "core_phase7_owner.json";
        // Unity hot reload can otherwise turn a null serializable private field
        // into an empty inline RunState before Start. Only the dedicated disk slot
        // is authoritative across Play entries.
        [NonSerialized] private RunState state;
        private GameObject sessionObject;
        private CoreEventRunner runner;
        private CorePresentationView view;
        private bool saveBlocked, loadingFailed, allCompleted;
        private string feedback = "";
        private GameGuiTheme theme;

        public CoreEventRunner Runner => runner;
        public CorePresentationView View => view;
        public RunState State => state;
        public bool IsBlocked => saveBlocked || loadingFailed;
        public bool IsAllCompleted => allCompleted;
        public string SavePath
        {
            get
            {
                if (Path.GetFileName(saveFileName) != saveFileName || saveFileName != "core_phase7_owner.json")
                    throw new InvalidOperationException("The Core rehearsal requires its separate technical slot.");
                return Path.Combine(Application.persistentDataPath, RunStateFileStore.DebugFolderName, saveFileName);
            }
        }

        private void Start()
        {
            try
            {
                if (catalog == null || typography == null) throw new InvalidOperationException("Core rehearsal data is missing.");
                typography.Validate();
                if (!File.Exists(SavePath)) return;
                if (!RunStateFileStore.TryLoad(SavePath, out state, out _))
                    throw new InvalidOperationException("검수 기록을 읽지 못했습니다. 기존 파일은 유지합니다.");
                var retired = new List<string>();
                foreach (var id in catalog.RetiredJobIds) retired.Add(id.Value);
                if (!CoreHistoryMigration.TryReconcile(state, catalog.CoreEvents, retired, out string migrationReason))
                    throw new InvalidOperationException(migrationReason);
                var definition = catalog.FindEvent(state.CurrentEventId.Value);
                if (definition == null) throw new InvalidOperationException("검수 기록의 사건이 Catalog에 없습니다.");
                CreateSession(definition, true);
            }
            catch (Exception exception) { loadingFailed = true; feedback = exception.Message; Debug.LogError("[UDT3] Core rehearsal: " + feedback, this); }
        }

        public bool TryStartFresh(bool enableStatGates)
        {
            if (state != null || IsBlocked || catalog == null) return false;
            var definition = catalog.FindDefaultEvent();
            if (definition == null) return false;
            state = RunState.CreateDebugInitialState(definition.EventId.Value, definition.OpeningNodeId.Value);
            if (enableStatGates)
            {
                foreach (StatStateEntry stat in state.PlayerState.Stats)
                    if (!state.PlayerState.SetStatValueForDebug(stat.StatId.Value, 28))
                        throw new InvalidOperationException("Could not prepare the explicit gate rehearsal context.");
            }
            if (!CreateSession(definition, false)) return false;
            return WriteCheckpoint(state, "REHEARSAL_STARTED");
        }

        private bool CreateSession(CoreEventDefinition definition, bool resume)
        {
            if (sessionObject != null) { sessionObject.SetActive(false); Destroy(sessionObject); }
            sessionObject = new GameObject("Core Production Rehearsal Session");
            sessionObject.SetActive(false);
            sessionObject.hideFlags = HideFlags.DontSave;
            sessionObject.transform.SetParent(transform, false);
            runner = sessionObject.AddComponent<CoreEventRunner>();
            view = sessionObject.AddComponent<CorePresentationView>();
            if (!runner.TryInitializeOwnedSession(definition, state, resume, WriteCheckpoint, out string reason))
            {
                loadingFailed = true;
                feedback = reason;
                Destroy(sessionObject);
                sessionObject = null;
                return false;
            }
            view.BindRunner(runner, typography, CompleteAndContinue);
            sessionObject.SetActive(true);
            view.enabled = !saveBlocked;
            return true;
        }

        private bool WriteCheckpoint(RunState value, string reason)
        {
            if (!ReferenceEquals(value, state)) return false;
            bool written = RunStateFileStore.TrySave(value, SavePath, out _);
            saveBlocked = !written;
            if (view != null) view.enabled = written;
            feedback = written ? "" : "저장하지 못했습니다. 다시 저장하면 이어갑니다.";
            Debug.Log("[UDT3] Core Production Rehearsal Checkpoint | Reason:" + reason + " | Saved:" + written +
                " | Event:" + value.CurrentEventId.Value + " | Node:" + value.CurrentNodeId.Value, this);
            return written;
        }

        public bool TryContinueCompletedEvent()
        {
            if (IsBlocked || state == null || runner == null || !state.EventStates.IsCompleted(state.CurrentEventId.Value) ||
                state.MemoryState.FindEventMemoryRecord(state.CurrentEventId.Value) == null) return false;
            CoreEventDefinition next = null;
            foreach (var entry in catalog.CoreEvents)
                if (entry != null && entry.CoreOrder > runner.CoreEvent.CoreOrder && !state.EventStates.IsCompleted(entry.EventId.Value) &&
                    (next == null || entry.CoreOrder < next.CoreOrder)) next = entry;
            if (next == null)
            {
                allCompleted = true;
                if (view != null) view.enabled = false;
                return true;
            }
            // Direct rehearsal handoff only. It does not assert a world-calendar date or fabricate life prerequisites.
            state.BeginCoreEvent(next.EventId.Value, next.OpeningNodeId.Value);
            if (!CreateSession(next, false)) return false;
            return WriteCheckpoint(state, RunStateCheckpointSaveCoordinator.ReasonEventHandoff);
        }
        private void CompleteAndContinue() => TryContinueCompletedEvent();

        private void OnGUI()
        {
            if (state != null && !IsBlocked && !allCompleted) return;
            if (typography == null) { GUI.Label(new Rect(20, 20, 600, 60), feedback); return; }
            if (theme == null) theme = new GameGuiTheme(typography);
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            try
            {
                GUI.matrix = Matrix4x4.identity;
                GUI.color = GameGuiTheme.PageColor;
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
                Rect viewport = LifeLandscapeViewport.Resolve(Screen.width, Screen.height, Screen.safeArea,
                    out float scale, out Vector2 size);
                GUI.matrix = Matrix4x4.TRS(viewport.position, Quaternion.identity, new Vector3(scale, scale, 1));
                float width = Mathf.Min(650, size.x - 64);
                Rect panel = new Rect((size.x - width) * .5f, (size.y - 320) * .5f, width, 320);
                GUI.Box(panel, GUIContent.none, theme.Panel);
                GUI.Label(new Rect(panel.x + 24, panel.y + 20, width - 48, 42),
                    "최신 C01 · C02 플레이 검수", theme.Label(24, GameTextRole.Title, TextAnchor.MiddleCenter));
                Rect prose = new Rect(panel.x + 24, panel.y + 80, width - 48, 66);
                GUIStyle body = theme.Label(17, GameTextRole.Interface);
                if (IsBlocked)
                {
                    GUI.Label(prose, feedback, body);
                    if (saveBlocked && theme.Button(new Rect(panel.x + 24, panel.yMax - 78, width - 48, 52),
                        "저장 다시 시도", theme.PrimaryButtonStyle)) WriteCheckpoint(state, "REHEARSAL_SAVE_RETRY");
                }
                else if (allCompleted)
                {
                    GUI.Label(prose, "C01과 C02를 모두 확인했습니다. 플레이를 종료해도 검수 기록은 유지됩니다.", body);
                    GUI.Label(new Rect(panel.x + 24, panel.y + 164, width - 48, 60),
                        "새 검수는 별도 검수 기록 초기화 메뉴에서 시작합니다.", body);
                }
                else
                {
                    GUI.Label(prose, "생활 달력과 별개로 최신 C01 → C02를 확인합니다. 기존 생활 저장은 사용하지 않습니다.", body);
                    if (theme.Button(new Rect(panel.x + 24, panel.y + 164, width - 48, 54),
                        "기본 능력치로 시작", theme.ButtonStyle)) TryStartFresh(false);
                    else if (theme.Button(new Rect(panel.x + 24, panel.y + 228, width - 48, 54),
                        "추가 행동 검수용 능력치 28로 시작", theme.PrimaryButtonStyle)) TryStartFresh(true);
                }
            }
            finally { GUI.matrix = previousMatrix; GUI.color = previousColor; }
        }

        private void OnDisable() { theme?.Dispose(); theme = null; }
        private void OnDestroy()
        {
            theme?.Dispose(); theme = null;
            if (sessionObject != null) { sessionObject.SetActive(false); Destroy(sessionObject); }
        }
    }
}
