using System;
using UnityEngine;

namespace UDT3.UI
{
    [CreateAssetMenu(menuName="UDT3/프롤로그 원고")]
    public class PrologueManuscript : ScriptableObject
    {
        public Font font;
        [Header("완료 시 첫 기억 · 일반 대화에서는 비움")]
        public UDT3.Runtime.MemoryCaptureRequest completionMemory;
        public NpcMediaCatalog portraits;
        [Range(0,.18f)] public float letterboxHeight = .10f;
        public Sprite[] backgrounds = new Sprite[6];
        public PrologueScreenView.Page[] pages = Array.Empty<PrologueScreenView.Page>();

        private static bool ValidFade(float value) => !float.IsNaN(value) && !float.IsInfinity(value) && value>=0;
        public virtual string ValidationError()
        {
            if(completionMemory!=null && completionMemory.HasAny && !completionMemory.Complete)return "프롤로그 기억 지급 연결을 모두 입력하세요.";
            if (pages == null || pages.Length == 0) return "원고에 페이지가 없습니다.";
            for (int i=0;i<pages.Length;i++)
            {
                var page=pages[i];
                if (page == null || string.IsNullOrWhiteSpace(page.text)) return $"{i+1}페이지의 내용을 입력해 주세요.";
                if (page.section < 1) return $"{i+1}페이지의 구간은 1 이상이어야 합니다.";
                foreach(var cue in page.music ?? Array.Empty<PrologueScreenView.MusicCue>()) {
                    if(cue == null || cue.action == PrologueScreenView.MusicAction.Keep) continue;
                    if(!Enum.IsDefined(typeof(PrologueScreenView.MusicAction),cue.action) || float.IsNaN(cue.volume) || float.IsInfinity(cue.volume) || cue.volume<0 || cue.volume>1 || float.IsNaN(cue.fadeSeconds) || float.IsInfinity(cue.fadeSeconds) || cue.fadeSeconds<0)
                        return $"{i+1}페이지: BGM 음량과 페이드 시간을 확인하세요.";
                    if(cue.action == PrologueScreenView.MusicAction.Play && cue.clip == null) return $"{i+1}페이지: 시작할 BGM 파일을 지정하세요.";
                }
                foreach (var cue in page.sounds ?? Array.Empty<PrologueScreenView.SoundCue>())
                    if (cue != null && (float.IsNaN(cue.volume) || float.IsInfinity(cue.volume) || cue.volume < 0 || cue.volume > 1 || float.IsNaN(cue.delay) || float.IsInfinity(cue.delay) || cue.delay < 0 || !ValidFade(cue.fadeInSeconds) || !ValidFade(cue.fadeOutSeconds)))
                        return $"{i+1}페이지: 효과음 음량(0~1), 지연·페이드(0 이상)를 확인하세요.";
                if (backgrounds == null || page.background < 0 || page.background >= backgrounds.Length)
                    return $"{i+1}페이지의 배경 번호를 확인해 주세요.";
                if (page.text.Contains("<") || page.text.Contains(">"))
                    return $"{i+1}페이지: 서식 태그 대신 일반 텍스트를 입력해 주세요.";
                for (int part = 1; part < page.ReadingCount; part++) {
                    string text = page.ReadingText(part);
                    if (string.IsNullOrWhiteSpace(text)) return $"{i+1}페이지 · 읽기 구간 {part+1}의 내용을 입력해 주세요.";
                    if (text.Contains("<") || text.Contains(">")) return $"{i+1}페이지 · 읽기 구간 {part+1}: 서식 태그 대신 일반 텍스트를 입력해 주세요.";
                }
            }
            return null;
        }
    }
}
