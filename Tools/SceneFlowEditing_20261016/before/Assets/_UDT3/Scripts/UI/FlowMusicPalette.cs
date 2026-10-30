using UnityEngine;
namespace UDT3.UI
{
    [CreateAssetMenu(menuName="UDT3/UI/Game Flow BGM")]
    public sealed class FlowMusicPalette : ScriptableObject
    {
        [Header("타이틀부터 캐릭터 생성까지 같은 곡")]
        public AudioClip titleAndCharacter;
        [Header("프롤로그 / 인게임")]
        public AudioClip prologue, inGame;
        [Header("부팅 로고는 선택 사항")]
        public AudioClip boot;
        [Header("생활의 계절별 음악 · 비우면 인게임 곡 사용")]
        public AudioClip spring,summer,autumn,winter;
        public AudioClip ForMonth(int month){AudioClip clip;switch(SeasonalBackgrounds.SeasonIndex(month)){case 0:clip=spring;break;case 1:clip=summer;break;case 2:clip=autumn;break;default:clip=winter;break;}return clip!=null ? clip : inGame;}
        [Range(0,1)] public float volume=.6f;
        public AudioClip ForScreen(GameFlowScreen screen)
        {
            switch(screen)
            {
                case GameFlowScreen.Title: case GameFlowScreen.CharacterCreation: return titleAndCharacter;
                case GameFlowScreen.Prologue: return prologue;
                case GameFlowScreen.Life: return inGame;
                default: return boot;
            }
        }
    }
}

