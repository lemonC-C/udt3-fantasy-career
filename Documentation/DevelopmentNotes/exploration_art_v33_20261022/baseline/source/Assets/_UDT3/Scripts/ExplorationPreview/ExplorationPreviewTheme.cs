using UnityEngine;

namespace UDT3.ExplorationPreview
{
    [CreateAssetMenu(fileName="ExplorationTheme",menuName="UDT3/탐방/검토용 타일맵 테마")]
    public sealed class ExplorationPreviewTheme : ScriptableObject
    {
        [Header("시트에서 분리한 타일 · 비우면 임시 도형 사용")]
        public Sprite ground;
        public Sprite path;
        public Sprite blockedGround;
        public Sprite shrub;
        [Header("색 보정 · 그림이 있는 타일은 보통 흰색")]
        public Color groundTint=new Color(.57f,.70f,.43f);
        public Color pathTint=new Color(.85f,.73f,.50f);
        public Color blockedTint=new Color(.24f,.35f,.27f);
        public Color shrubTint=new Color(.32f,.48f,.32f);
    }
}
