using UnityEngine;

namespace UDT3.UI
{
    [CreateAssetMenu(menuName="UDT3/UI/생일·축제 배경 연결",fileName="EventPresentationMedia")]
    public sealed class EventBackgroundCatalog : ScriptableObject
    {
        public const string ResourcePath="EventPresentationMedia";

        [Header("생일 축하 · 대화와 보상 안내")]
        public Sprite birthday;
        [Header("생일 활동 결과 전용 일러스트")]
        public Sprite birthdayResult;
        [Header("새봄 대축제 · 이벤트 실행 연결 대기")]
        public Sprite springFestival;

        public static EventBackgroundCatalog Load()=>Resources.Load<EventBackgroundCatalog>(ResourcePath);

        public static Sprite BirthdayOr(Sprite fallback)
        {
            var media=Load();
            return media!=null && media.birthday!=null ? media.birthday : fallback;
        }
        public static Sprite BirthdayResultOr(Sprite fallback)
        {
            var media=Load();
            return media!=null && media.birthdayResult!=null ? media.birthdayResult : BirthdayOr(fallback);
        }

        // Resolves artwork only; it does not schedule or start a festival.
        public static Sprite SpringFestivalOr(Sprite fallback)
        {
            var media=Load();
            return media!=null && media.springFestival!=null ? media.springFestival : fallback;
        }
    }
}
