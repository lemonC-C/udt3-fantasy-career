using UnityEngine;
namespace UDT3.UI {
    [CreateAssetMenu(menuName="UDT3/오디오/대화 다음 효과음",fileName="DialogueAdvanceAudio")]
    public sealed class DialogueAdvanceAudio : ScriptableObject {
        [Header("대화·나레이션을 읽고 다음으로 넘어갈 때")]
        [Tooltip("비워두면 무음입니다. 모든 대화·나레이션의 다음 넘기기에 공통 적용합니다.")]
        public AudioClip clip;
        [Range(0,1)] public float volume=.5f;
        public static void Play() {
            var settings=Resources.Load<DialogueAdvanceAudio>("DialogueAdvanceAudio");
            if(settings!=null && settings.clip!=null && settings.volume>0)
                FlowSession.Get().PlayEffect(settings.clip,settings.volume);
        }
    }
}
