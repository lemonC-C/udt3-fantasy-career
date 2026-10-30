using System;
using UnityEngine;

namespace UDT3.UI
{
    public enum GameTextRole { Title, OutlineTitle, Interface, Story, Choice }

    /// <summary>Project-owned font assets, shared by life screens and Core presentation.</summary>
    [CreateAssetMenu(fileName = "GameTypography", menuName = "UDT3/UI/Game Typography")]
    public sealed class GameTypography : ScriptableObject
    {
        [SerializeField] private Font titleFont;
        [SerializeField] private Font outlineTitleFont;
        [SerializeField] private Font interfaceFont;
        [SerializeField] private Font storyFont;
        [SerializeField] private Font choiceFont;

        public Font TitleFont => titleFont;
        public Font OutlineTitleFont => outlineTitleFont;
        public Font InterfaceFont => interfaceFont;
        public Font StoryFont => storyFont;
        public Font ChoiceFont => choiceFont;

        public void Validate()
        {
            if (titleFont == null || outlineTitleFont == null || interfaceFont == null || storyFont == null || choiceFont == null)
                throw new InvalidOperationException("Game typography requires all project font assets.");
        }

        public Font GetFont(GameTextRole role)
        {
            switch (role)
            {
                case GameTextRole.Title: return titleFont;
                case GameTextRole.OutlineTitle: return outlineTitleFont;
                case GameTextRole.Interface: return interfaceFont;
                case GameTextRole.Story: return storyFont;
                case GameTextRole.Choice: return choiceFont;
                default: throw new ArgumentOutOfRangeException(nameof(role));
            }
        }

        public GUIStyle CreateStyle(GUIStyle basis, GameTextRole role)
        {
            if (basis == null) throw new ArgumentNullException(nameof(basis));
            // The chosen font file already provides its intended weight; do not synthesize bold.
            return new GUIStyle(basis) { font = GetFont(role), fontStyle = FontStyle.Normal, fontSize = role == GameTextRole.Story ? 16 : role == GameTextRole.Title || role == GameTextRole.OutlineTitle ? 21 : 14};
        }
    }
}
