using UnityEngine;
namespace UDT3.UI {
    [CreateAssetMenu(menuName="UDT3/오디오/대화 다음 효과음",fileName="DialogueAdvanceAudio")]
    public sealed class DialogueAdvanceAudio : ScriptableObject {
        [Header("공통 버튼 클릭 · 대화·나레이션 다음 효과음")]
        [Tooltip("비워두면 무음입니다. 버튼 클릭과 대화·나레이션의 다음 넘기기에 공통 적용합니다.")]
        public AudioClip clip;
        [Range(0,1)] public float volume=.5f;
        private static int lastPlayedFrame=-1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetPlayback() { lastPlayedFrame=-1; }
        public static bool Click(bool activated) { if(activated)Play();return activated; }
        public static void Play() {
            // One accepted input can pass through a native button and a dialogue action.
            // Both use this sound, but the user should hear that input only once.
            if(!Application.isPlaying || lastPlayedFrame==Time.frameCount)return;
            var settings=Resources.Load<DialogueAdvanceAudio>("DialogueAdvanceAudio");
            if(settings!=null && settings.clip!=null && settings.volume>0) {
                lastPlayedFrame=Time.frameCount;
                FlowSession.Get().PlayEffect(settings.clip,settings.volume);
            }
        }
    }
}
