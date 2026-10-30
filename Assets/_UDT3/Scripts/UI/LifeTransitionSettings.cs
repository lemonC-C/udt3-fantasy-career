using System;
using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Life presentation times only. These settings never change saved game rules.</summary>
    [Serializable]
    public sealed class LifeTransitionSettings
    {
        [Header("홈 화면 등장 · 초")]
        [Min(0), Tooltip("검정 화면에서 홈 배경이 나타나는 시간")]
        [InspectorName("홈 배경 페이드 인 · 초")]
        public float homeBackgroundFadeIn = 2;
        [Min(0), Tooltip("홈 배경만 보여주는 대기 시간")]
        [InspectorName("홈 배경만 대기 · 초")]
        public float homeBackgroundHold = 1;
        [Min(0), Tooltip("상단 정보와 메뉴가 나타나는 시간")]
        [InspectorName("상단 정보와 메뉴 페이드 인 · 초")]
        public float homeHudFadeIn = .5f;
        [Min(0), Tooltip("가이드 한 줄 팝업이 나타나는 시간. 완전히 나타난 뒤 5초 대기를 시작합니다.")]
        [InspectorName("안내 팝업 페이드 인 · 초")]
        public float guidePopupFadeIn = .5f;

        [Header("메뉴 이동 · 초")]
        [Min(0), Tooltip("메뉴 이동의 페이드 한 단계 시간입니다. 퇴장과 등장은 각각 이 시간을 사용합니다.")]
        [InspectorName("메뉴 페이드 한 단계 · 초")]
        public float menuFade = .5f;

        [Header("계획 실행 · 초")]
        [Min(0), Tooltip("계획 화면에서 검정 화면으로 퇴장하는 시간")]
        [InspectorName("계획 실행 검정 퇴장 · 초")]
        public float planFadeOut = 1;

        [Header("일반 활동 · 방문 · 배경 전환")]
        [InspectorName("일반 배경 전환 · 방문 · Core")]
        public DialogueSceneTiming dialogue = DialogueSceneTiming.Default();

        [Header("첫 촌장 온보딩 · 방문 대화")]
        [InspectorName("첫 촌장 대화 · 별도 시간")]
        public DialogueSceneTiming chiefDialogue = DialogueSceneTiming.Chief();
    }

    [Serializable]
    public sealed class DialogueSceneTiming
    {
        [Min(0), Tooltip("이전 배경이 사라진 뒤 검정 화면만 유지하는 시간")]
        [InspectorName("검정 빈 화면 대기 · 초")]
        public float blackHold = 1;
        [Min(0), Tooltip("검정 화면에서 새 배경이 나타나는 시간")]
        [InspectorName("검정에서 배경 페이드 인 · 초")]
        public float backgroundFadeIn = 1;
        [Min(0), Tooltip("대사나 dim 없이 새 배경만 보여주는 시간")]
        [InspectorName("배경만 대기 · 초")]
        public float backgroundHold = 1;
        [Min(0), Tooltip("문구 전에 배경이 어두워지고 대화가 나타나는 시간")]
        [InspectorName("문구 전 dim 페이드 인 · 초")]
        public float dimFadeIn = .5f;
        [Min(0), Tooltip("배경 퇴장 전에 문구와 dim을 지우는 시간. 0이면 즉시 지웁니다.")]
        [InspectorName("퇴장 전 dim 페이드 아웃 · 초")]
        public float dimFadeOut;
        [Min(0), Tooltip("문구와 dim이 사라진 뒤 배경만 보여주는 시간")]
        [InspectorName("dim 제거 후 대기 · 초")]
        public float exitBackgroundHold;
        [Min(0), Tooltip("이전 배경에서 검정 화면으로 퇴장하는 시간")]
        [InspectorName("배경에서 검정 페이드 아웃 · 초")]
        public float backgroundFadeOut = 1;

        public float EntryDuration => Seconds(blackHold) + Seconds(backgroundFadeIn) +
            Seconds(backgroundHold) + Seconds(dimFadeIn);
        public float ExitDuration => Seconds(dimFadeOut) + Seconds(exitBackgroundHold) + Seconds(backgroundFadeOut);

        internal static float Seconds(float value) => float.IsNaN(value) || float.IsInfinity(value) ? 0 : Mathf.Max(0, value);
        public static DialogueSceneTiming Default() => new DialogueSceneTiming();
        public static DialogueSceneTiming Chief() => new DialogueSceneTiming
        { backgroundHold = 1.5f, dimFadeIn = 1, backgroundFadeOut = 1.5f };
    }
}
