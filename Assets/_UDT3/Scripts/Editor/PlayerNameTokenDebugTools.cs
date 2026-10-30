#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    public static class PlayerNameTokenDebugTools
    {
        [MenuItem("UDT3/Debug/UI/Auto Test U3-07 Player Name Token")]
        public static void AutoTestPlayerNameToken()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning(
                    "[UDT3] Bootstrap Scene에서 Play를 시작한 뒤 실행하세요.");

                return;
            }

            CoreEventRunner runner =
                UnityEngine.Object.FindAnyObjectByType<CoreEventRunner>();

            if (runner == null ||
                runner.RunState == null ||
                runner.CoreEvent == null)
            {
                Debug.LogError(
                    "[UDT3] U3-07 Runner/RunState/CoreEvent를 찾지 못했습니다.");

                return;
            }

            RunState state =
                runner.RunState;

            bool versionOk =
                state.SaveVersion ==
                    RunState.CurrentSaveVersion;

            bool nameOk =
                state.PlayerState != null &&
                state.PlayerState.PlayerName ==
                    "테스트";

            DialoguePresentationBlock nameBlock =
                runner.CoreEvent.FindDialoguePresentationBlock(
                    "DLG_C01_NAME_BEAT");

            bool authoringOk =
                nameBlock != null &&
                nameBlock.Variants.Count == 2 &&
                nameBlock.Variants[1].Lines.Count == 5;

            string rawPlayerLine =
                authoringOk
                    ? nameBlock.Variants[1].Lines[2].Text
                    : "";

            string rawGaiusLine =
                authoringOk
                    ? nameBlock.Variants[1].Lines[3].Text
                    : "";

            string rawResidentLine =
                authoringOk
                    ? nameBlock.Variants[1].Lines[4].Text
                    : "";

            bool tokenOk =
                DialogueTextTokenResolver.Resolve(
                    rawPlayerLine,
                    state) ==
                    "테스트" &&
                DialogueTextTokenResolver.Resolve(
                    rawGaiusLine,
                    state) ==
                    "테스트. 그래, 이제 기억하겠네." &&
                DialogueTextTokenResolver.Resolve(
                    rawResidentLine,
                    state) ==
                    "테스트… 알겠어.";

            bool serialized =
                RunStateJsonSerializer.TrySerialize(
                    state,
                    out string json,
                    false);

            RunState restored =
                null;

            bool deserialized =
                serialized &&
                RunStateJsonSerializer.TryDeserialize(
                    json,
                    out restored);

            bool roundTripOk =
                deserialized &&
                restored != null &&
                restored.SaveVersion ==
                    RunState.CurrentSaveVersion &&
                restored.PlayerState != null &&
                restored.PlayerState.PlayerName ==
                    "테스트";

            if (!versionOk ||
                !nameOk ||
                !authoringOk ||
                !tokenOk ||
                !roundTripOk)
            {
                Debug.LogError(
                    $"[UDT3] U3-07 Player Name Token 검증 실패 | SaveVersion: {versionOk} | PlayerName: {nameOk} | Authoring: {authoringOk} | Token: {tokenOk} | JSON RoundTrip: {roundTripOk}");

                return;
            }

            Debug.Log(
                $"[UDT3] AUTO TEST PASS | U3-07 Player Name Token | PlayerName: 테스트 | [PLAYER_NAME] → 테스트 | Name Beat: PASS | JSON RoundTrip: PASS | SaveVersion: {RunState.CurrentSaveVersion}");
        }
    }
}
#endif
