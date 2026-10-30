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

        [Header("그림 적용 범위 · 다른 필드는 기존 검토 도형 유지")]
        public bool useArtwork;
        public PreviewMapId artworkMap=PreviewMapId.EastPasture;
        [Header("지면 변형 · 길 경계 혼합 재질")]
        public Sprite[] groundVariants;
        public Material pathBlendMaterial;
        [Header("물가 전용 · 물 위 육지 경계 혼합 · 비우면 기존 바닥 표시")]
        public Material shorelineBlendMaterial;
        [Header("발밑 pivot으로 분리한 장식 · 통행 판정에는 영향 없음")]
        public Sprite tree;
        public Sprite rock;
        public Sprite flowers;
        [Min(.01f)] public float treeScale=1;
        [Min(.01f)] public float shrubScale=1;
        [Min(.01f)] public float rockScale=1;
        [Min(.01f)] public float flowerScale=1;
        [Header("마을 방향 출구 · 귀환 표지")]
        public Sprite villageReturnSign;
        [Min(.01f)] public float villageReturnSignScale=.9f;
        [Header("인물 12칸 · 남/서/동/북 순서 × 대기/걸음A/걸음B")]
        public Sprite[] playerFrames;
        [Min(.01f)] public float playerScale=1;
    }
}
