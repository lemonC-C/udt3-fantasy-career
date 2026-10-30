using UnityEngine;
using UDT3.State;
using UDT3.ExplorationPreview;

namespace UDT3.UI
{
    [CreateAssetMenu(menuName="UDT3/Audio/탐방과 지역별 전투 BGM")]
    public sealed class ExplorationMusicPalette : ScriptableObject
    {
        [Header("탐방 진행 · 조우 선택 화면 포함")]
        public AudioClip exploration;
        [Header("지역별 전투 · 비우면 해당 전투는 무음")]
        public AudioClip pastureBattle,forestBattle,lakeBattle,wildernessBattle,seaBattle;
        public AudioClip wallBattle,castleBattle,eveningStarBattle,golgothaBattle,deathBattle,lightSkyBattle;
        [Range(0,1)] public float volume=.6f;
        public AudioClip ForMap(PreviewMapId map)
        {
            switch(map)
            {
                case PreviewMapId.EveningStarPath:return eveningStarBattle;
                case PreviewMapId.Golgotha:return golgothaBattle;
                case PreviewMapId.DeathPath:return deathBattle;
                case PreviewMapId.LightSkyPath:return lightSkyBattle;
            }
            switch(ExplorationPreviewMap.Definition(map).Biome)
            {
                case PreviewBiome.Pasture:return pastureBattle;
                case PreviewBiome.Forest:return forestBattle;
                case PreviewBiome.Lake:return lakeBattle;
                case PreviewBiome.Wilderness:return wildernessBattle;
                case PreviewBiome.Sea:return seaBattle;
                case PreviewBiome.Wall:return wallBattle;
                case PreviewBiome.CastleSquare:return castleBattle;
                default:return null;
            }
        }
        public bool TryForExploration(ExplorationProgressState state,out AudioClip clip,out float level)
        {
            clip=null;level=volume;
            if(state==null || !state.IsActive)return false;
            if(!state.InCombat && !state.EncounterPending){clip=exploration;return true;}
            var field=state.MapState!=null?state.MapState.Field:LegacyField(state);
            clip=ForMap(field);return true; // A deliberately empty battle slot silences the previous track.
        }
        private static PreviewMapId LegacyField(ExplorationProgressState state)
        {
            bool travelling=state.MovedTiles<state.TargetEntryDistance;
            switch(state.RegionId)
            {
                case "E1":return PreviewMapId.EastPasture;
                case "E3":return travelling?PreviewMapId.EastPasture:PreviewMapId.Lake;
                case "W2":return travelling?PreviewMapId.WestPasture:PreviewMapId.SouthwestForestMedium;
                case "E2":return travelling?PreviewMapId.EastPasture:PreviewMapId.EastForestEasy;
                case "S2":return travelling?PreviewMapId.WestPasture:PreviewMapId.Wilderness;
                case "S3":return travelling?PreviewMapId.WestPasture:PreviewMapId.DividedSea;
                case "W3":return travelling?PreviewMapId.SouthPasture:PreviewMapId.Wall;
                case "W4":return travelling?PreviewMapId.SouthPasture:PreviewMapId.CastleSquare;
                case "N1":return PreviewMapId.EveningStarPath;
                case "N2":return travelling?PreviewMapId.EveningStarPath:PreviewMapId.Golgotha;
                case "N3":return travelling?PreviewMapId.EveningStarPath:PreviewMapId.DeathPath;
                case "N4":return travelling?PreviewMapId.EveningStarPath:PreviewMapId.LightSkyPath;
                case "S1":return PreviewMapId.SouthPasture;
                default:return PreviewMapId.WestPasture;
            }
        }
    }
}
