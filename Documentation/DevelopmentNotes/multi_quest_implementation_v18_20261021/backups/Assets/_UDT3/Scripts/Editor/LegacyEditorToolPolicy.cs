#if UNITY_EDITOR
using System;
using UnityEngine;

namespace UDT3.EditorTools
{
    /// <summary>Historical rebuild tools may mutate only the guarded disposable QA project.</summary>
    internal static class LegacyEditorToolPolicy
    {
        internal static bool TryAllowMutation(string operation)
        {
            try
            {
                RoutineDialogueAudit.RequireIsolated();
                return true;
            }
            catch (InvalidOperationException)
            {
                Debug.LogWarning("[UDT3] 이전 생성 도구 실행을 중단했습니다: " + operation +
                    ". 이 도구는 현재 씬·UI 또는 기존 테스트 데이터를 다시 생성하므로 격리된 검증 프로젝트에서만 실행할 수 있습니다. " +
                    "게임 화면은 현재 씬의 오브젝트와 Settings에서 편집하고, 개별 테스트는 UDT3/테스트 작업실에서 실행하세요.");
                return false;
            }
        }
    }
}
#endif
