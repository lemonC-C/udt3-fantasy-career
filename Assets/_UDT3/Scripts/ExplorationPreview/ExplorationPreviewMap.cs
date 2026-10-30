using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.ExplorationPreview
{
    // Review-only geography. This preview does not define canonical world data.
    public enum PreviewMapId
    {
        Village = 0,
        EastPasture = 1,
        WestPasture = 2,
        SouthPasture = 3,
        SouthwestPassage = 4,
        LightSkyPath,
        DeathPath,
        Golgotha,
        EveningStarPath,
        DividedSea,
        Wilderness,
        EastForestEasy,
        Lake,
        SouthwestForestMedium,
        SoutheastPastureEasy,
        SoutheastForestEasy,
        SouthwestOuterForestMedium,
        SouthwestInnerForestMedium,
        SouthForest,
        SoutheastInnerForestEasy,
        SoutheastOuterForestMedium,
        WestWallForestMedium,
        Wall,
        EastWallForestMedium,
        WestCastleForestMedium,
        CastleSquare,
        EastCastleForestMedium
    }

    public enum PreviewExit
    {
        North,
        East,
        South,
        West
    }

    public enum PreviewBiome
    {
        Village,
        Pasture,
        Forest,
        Wilderness,
        Sea,
        Lake,
        Cliff,
        Wall,
        CastleSquare,
        NorthernPath
    }

    public readonly struct PreviewMapDefinition
    {
        public readonly PreviewMapId Id;
        public readonly Vector2Int Coordinate;
        public readonly string Name;
        public readonly string Difficulty;
        public readonly PreviewBiome Biome;
        public readonly string Note;

        public PreviewMapDefinition(PreviewMapId id, int x, int y, string name,
            string difficulty, PreviewBiome biome, string note = "")
        {
            Id = id;
            Coordinate = new Vector2Int(x, y);
            Name = name;
            Difficulty = difficulty;
            Biome = biome;
            Note = note;
        }
    }

    /// <summary>
    /// Fixed, landscape-oriented review maps with reciprocal cardinal exits.
    /// Coordinates are tile indices; tile centers are (x + .5, y + .5).
    /// No save, inventory, encounter, or canonical exploration state is involved.
    /// </summary>
    public static class ExplorationPreviewMap
    {
        public const int Width = 40;
        public const int Height = 24;

        // Occupied cells from the supplied world layout, north to south and west to east.
        // Blank cells are deliberately absent, so no exit can cross a blank or diagonal.
        private static readonly PreviewMapDefinition[] MapDefinitions =
        {
            new PreviewMapDefinition(PreviewMapId.LightSkyPath, 0, 4, "빛의 하늘길", "", PreviewBiome.NorthernPath, "최종전?"),
            new PreviewMapDefinition(PreviewMapId.DeathPath, 0, 3, "죽음길", "", PreviewBiome.NorthernPath),
            new PreviewMapDefinition(PreviewMapId.Golgotha, 0, 2, "골고다", "", PreviewBiome.Cliff),
            new PreviewMapDefinition(PreviewMapId.EveningStarPath, 0, 1, "저녁 별길", "", PreviewBiome.NorthernPath),
            new PreviewMapDefinition(PreviewMapId.DividedSea, -3, 0, "갈라진 바다", "", PreviewBiome.Sea),
            new PreviewMapDefinition(PreviewMapId.Wilderness, -2, 0, "광야", "", PreviewBiome.Wilderness),
            new PreviewMapDefinition(PreviewMapId.WestPasture, -1, 0, "초장", "중간", PreviewBiome.Pasture),
            new PreviewMapDefinition(PreviewMapId.Village, 0, 0, "마을", "", PreviewBiome.Village),
            new PreviewMapDefinition(PreviewMapId.EastPasture, 1, 0, "초장", "쉬움", PreviewBiome.Pasture),
            new PreviewMapDefinition(PreviewMapId.EastForestEasy, 2, 0, "숲길", "쉬움", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.Lake, 3, 0, "호수", "", PreviewBiome.Lake),
            new PreviewMapDefinition(PreviewMapId.SouthwestForestMedium, -2, -1, "숲길", "중간", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.SouthwestPassage, -1, -1, "초장", "중간", PreviewBiome.Pasture),
            new PreviewMapDefinition(PreviewMapId.SouthPasture, 0, -1, "초장", "중간", PreviewBiome.Pasture),
            new PreviewMapDefinition(PreviewMapId.SoutheastPastureEasy, 1, -1, "초장", "쉬움", PreviewBiome.Pasture),
            new PreviewMapDefinition(PreviewMapId.SoutheastForestEasy, 2, -1, "숲길", "쉬움", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.SouthwestOuterForestMedium, -2, -2, "숲길", "중간", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.SouthwestInnerForestMedium, -1, -2, "숲길", "중간", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.SouthForest, 0, -2, "숲길", "", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.SoutheastInnerForestEasy, 1, -2, "숲길", "쉬움", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.SoutheastOuterForestMedium, 2, -2, "숲길", "중간", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.WestWallForestMedium, -1, -3, "숲길", "중간", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.Wall, 0, -3, "성벽", "", PreviewBiome.Wall),
            new PreviewMapDefinition(PreviewMapId.EastWallForestMedium, 1, -3, "숲길", "중간", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.WestCastleForestMedium, -1, -4, "숲길", "중간", PreviewBiome.Forest),
            new PreviewMapDefinition(PreviewMapId.CastleSquare, 0, -4, "성 광장", "", PreviewBiome.CastleSquare),
            new PreviewMapDefinition(PreviewMapId.EastCastleForestMedium, 1, -4, "숲길", "중간", PreviewBiome.Forest)
        };

        private static readonly Dictionary<PreviewMapId, PreviewMapDefinition> MapsById =
            CreateIdLookup();
        private static readonly Dictionary<Vector2Int, PreviewMapId> MapsByCoordinate =
            CreateCoordinateLookup();

        public static IReadOnlyList<PreviewMapDefinition> Definitions { get; } =
            Array.AsReadOnly(MapDefinitions);

        public static PreviewMapDefinition Definition(PreviewMapId id)
        {
            PreviewMapDefinition definition;
            if (MapsById.TryGetValue(id, out definition)) return definition;
            throw new ArgumentOutOfRangeException(nameof(id), id, "알 수 없는 지역입니다.");
        }

        public static bool TryMapAt(int x, int y, out PreviewMapId id)
        {
            return MapsByCoordinate.TryGetValue(new Vector2Int(x, y), out id);
        }

        public static string DisplayName(PreviewMapId id)
        {
            PreviewMapDefinition definition;
            if (!MapsById.TryGetValue(id, out definition)) return "알 수 없는 지역";

            string label = definition.Name;
            if (!string.IsNullOrEmpty(definition.Difficulty)) label += " · " + definition.Difficulty;

            // Repeated pasture and forest names need coordinates to identify their field.
            if (definition.Biome == PreviewBiome.Pasture || definition.Biome == PreviewBiome.Forest)
            {
                label += " (" + definition.Coordinate.x + ", " + definition.Coordinate.y + ")";
            }
            return label;
        }

        public static bool TryExit(PreviewMapId id, PreviewExit exit, out PreviewMapId next)
        {
            next = id;
            PreviewMapDefinition definition;
            if (!MapsById.TryGetValue(id, out definition)) return false;

            Vector2Int offset;
            switch (exit)
            {
                case PreviewExit.North: offset = Vector2Int.up; break;
                case PreviewExit.East: offset = Vector2Int.right; break;
                case PreviewExit.South: offset = Vector2Int.down; break;
                case PreviewExit.West: offset = Vector2Int.left; break;
                default: return false;
            }

            PreviewMapId neighbor;
            if (!MapsByCoordinate.TryGetValue(definition.Coordinate + offset, out neighbor)) return false;
            next = neighbor;
            return true;
        }

        public static Vector2 SpawnForEntry(PreviewMapId id, PreviewExit enteringFrom)
        {
            PreviewMapId ignored;
            if (!TryExit(id, enteringFrom, out ignored)) return new Vector2(20.5f, 12.5f);

            // Two tiles inside the destination avoid immediately crossing back.
            switch (enteringFrom)
            {
                case PreviewExit.North: return new Vector2(20.5f, Height - 2.5f);
                case PreviewExit.East: return new Vector2(Width - 2.5f, 12.5f);
                case PreviewExit.South: return new Vector2(20.5f, 2.5f);
                case PreviewExit.West: return new Vector2(2.5f, 12.5f);
                default: return new Vector2(20.5f, 12.5f);
            }
        }

        public static bool IsExitCell(PreviewMapId id, int x, int y, out PreviewExit exit)
        {
            exit = PreviewExit.North;
            if (!InBounds(x, y)) return false;

            if (y == Height - 1 && x >= 19 && x <= 21) exit = PreviewExit.North;
            else if (x == Width - 1 && y >= 11 && y <= 13) exit = PreviewExit.East;
            else if (y == 0 && x >= 19 && x <= 21) exit = PreviewExit.South;
            else if (x == 0 && y >= 11 && y <= 13) exit = PreviewExit.West;
            else return false;

            PreviewMapId ignored;
            return TryExit(id, exit, out ignored);
        }

        public static bool IsWalkable(PreviewMapId id, int x, int y, int layoutVersion = 3)
        {
            if (UsesDetailedLayout(id,layoutVersion)) return InBounds(x,y) && DenseLayout(id,layoutVersion)[x,y];
            if (!InBounds(x, y) || !IsKnownMap(id)) return false;
            if (IsPath(id, x, y, 1)) return true;

            // Only the three-cell exit openings reach a map's outer rim.
            if (x < 2 || y < 2 || x >= Width - 2 || y >= Height - 2) return false;
            return IsGround(id, x, y) && !IsObstacle(id, x, y);
        }

        public static bool IsPath(PreviewMapId id, int x, int y, int layoutVersion = 3)
        {
            if (UsesDetailedLayout(id,layoutVersion)) return DensePath(id,x,y,layoutVersion);
            if (!InBounds(x, y) || !IsKnownMap(id)) return false;
            if (InRectangle(x, y, 19, 11, 21, 13)) return true;

            PreviewMapId ignored;
            return (TryExit(id, PreviewExit.North, out ignored) && InBranch(PreviewExit.North, x, y, 1))
                || (TryExit(id, PreviewExit.East, out ignored) && InBranch(PreviewExit.East, x, y, 1))
                || (TryExit(id, PreviewExit.South, out ignored) && InBranch(PreviewExit.South, x, y, 1))
                || (TryExit(id, PreviewExit.West, out ignored) && InBranch(PreviewExit.West, x, y, 1));
        }

        // Persisted layout 1 remains byte-for-byte equivalent in its tile decisions.
        // Layout 2 is used only for new outings; rendering and validation use the same version.
        private static readonly Dictionary<PreviewMapId,bool[,]> DenseLayouts = new Dictionary<PreviewMapId,bool[,]>();
        public static bool IsDenseField(PreviewMapId id)
        {
            if (!IsKnownMap(id)) return false;
            var biome=Definition(id).Biome;
            return biome==PreviewBiome.Pasture || biome==PreviewBiome.Forest;
        }
        private static bool Spine(PreviewMapId id,int x,int y)
        {
            if (!InBounds(x,y)) return false;
            if (x==20 && y==12) return true;
            foreach(PreviewExit exit in Enum.GetValues(typeof(PreviewExit)))
                if(TryExit(id,exit,out _) && InBranch(exit,x,y,0))return true;
            return false;
        }
        public static bool UsesDetailedLayout(PreviewMapId id,int layoutVersion) => IsKnownMap(id) && (layoutVersion == 3 || layoutVersion == 2 && IsDenseField(id));
        private static readonly Dictionary<PreviewMapId,bool[,]> ExtendedLayouts = new Dictionary<PreviewMapId,bool[,]>();
        private static bool[,] DenseLayout(PreviewMapId id,int layoutVersion)
        {
            // Version3 reuses the approved vegetation layout2 without changing a tile.
            var layouts=IsDenseField(id)?DenseLayouts:ExtendedLayouts;
            if(layouts.TryGetValue(id,out var cached))return cached;
            var candidates=new bool[Width,Height];
            bool forest=Definition(id).Biome==PreviewBiome.Forest;
            int phase=(int)id;
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++)
            {
                bool core=Spine(id,x,y)||IsExitCell(id,x,y,out _);
                bool shoulder=(Spine(id,x-1,y)||Spine(id,x,y-1)) && ((x/3+y/3+phase)%3!=0);
                bool room=InEllipse(x,y,20,12,forest?3:4,forest?2:3)
                    || InEllipse(x,y,7+(phase%3),16,2,2)
                    || InEllipse(x,y,30,9+(phase%2),3,2)
                    || InEllipse(x,y,16,5,2,2)
                    || InEllipse(x,y,24,18,2,2);
                candidates[x,y]=core || ((shoulder||room) && x>=2&&y>=2&&x<Width-2&&y<Height-2 && IsWalkable(id,x,y,1));
            }
            // Never publish isolated pockets: every accepted floor cell connects to the entry hub.
            var result=new bool[Width,Height];var pending=new Queue<Vector2Int>();pending.Enqueue(new Vector2Int(20,12));result[20,12]=true;
            var directions=new[]{Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
            while(pending.Count>0)
            {
                var p=pending.Dequeue();
                foreach(var d in directions){var n=p+d;if(InBounds(n.x,n.y)&&candidates[n.x,n.y]&&!result[n.x,n.y]){result[n.x,n.y]=true;pending.Enqueue(n);}}
            }
            layouts.Add(id,result);return result;
        }
        private static bool DensePath(PreviewMapId id,int x,int y,int layoutVersion)
        {
            if(!InBounds(x,y)||!DenseLayout(id,layoutVersion)[x,y])return false;
            if(IsExitCell(id,x,y,out _))return true;
            bool trail=Spine(id,x,y) || (Spine(id,x-1,y)&&((x/4+y/4+(int)id)%3==0));
            // Worn dirt ends briefly and continues as walkable grass; it is not a blocked gap.
            bool grassBreak=((x/3+y/3+(int)id)%7==3) && Math.Abs(x-20)+Math.Abs(y-12)>2 && x>3&&y>3&&x<Width-4&&y<Height-4;
            return trail&&!grassBreak;
        }

        private static bool IsGround(PreviewMapId id, int x, int y)
        {
            if (InEllipse(x, y, 20, 12, 8, 6)) return true;

            PreviewMapId ignored;
            if ((TryExit(id, PreviewExit.North, out ignored) && InBranch(PreviewExit.North, x, y, 3))
                || (TryExit(id, PreviewExit.East, out ignored) && InBranch(PreviewExit.East, x, y, 3))
                || (TryExit(id, PreviewExit.South, out ignored) && InBranch(PreviewExit.South, x, y, 3))
                || (TryExit(id, PreviewExit.West, out ignored) && InBranch(PreviewExit.West, x, y, 3))) return true;

            // Overlapping clearings make each fixed map's silhouette distinct.
            switch ((PreviewMapId)((int)id % 5))
            {
                case PreviewMapId.Village:
                    return InEllipse(x, y, 10, 14, 6, 4)
                        || InEllipse(x, y, 30, 10, 6, 4)
                        || InEllipse(x, y, 20, 5, 5, 3);
                case PreviewMapId.EastPasture:
                    return InEllipse(x, y, 29, 13, 7, 6);
                case PreviewMapId.WestPasture:
                    return InEllipse(x, y, 20, 18, 6, 4)
                        || InEllipse(x, y, 17, 5, 6, 3);
                case PreviewMapId.SouthPasture:
                    return InEllipse(x, y, 29, 10, 6, 4)
                        || InEllipse(x, y, 10, 15, 6, 4);
                case PreviewMapId.SouthwestPassage:
                    return InEllipse(x, y, 10, 10, 6, 5)
                        || InEllipse(x, y, 30, 8, 5, 4);
                default:
                    return false;
            }
        }

        private static bool IsObstacle(PreviewMapId id, int x, int y)
        {
            // Paths take precedence, keeping internal groves and rocks traversable around.
            switch ((PreviewMapId)((int)id % 5))
            {
                case PreviewMapId.Village:
                    return InRectangle(x, y, 17, 15, 18, 16)
                        || InEllipse(x, y, 24, 8, 2, 1)
                        || InEllipse(x, y, 9, 13, 1, 2);
                case PreviewMapId.EastPasture:
                    return InEllipse(x, y, 24, 15, 2, 2)
                        || InEllipse(x, y, 30, 11, 2, 2)
                        || InRectangle(x, y, 18, 7, 19, 8);
                case PreviewMapId.WestPasture:
                    return InEllipse(x, y, 20, 19, 2, 1)
                        || InEllipse(x, y, 25, 15, 2, 1)
                        || InEllipse(x, y, 22, 9, 1, 1);
                case PreviewMapId.SouthPasture:
                    return InEllipse(x, y, 25, 9, 2, 2)
                        || InRectangle(x, y, 15, 14, 16, 15)
                        || InEllipse(x, y, 10, 16, 2, 1);
                case PreviewMapId.SouthwestPassage:
                    return InEllipse(x, y, 16, 10, 2, 1)
                        || InEllipse(x, y, 10, 11, 2, 2)
                        || InRectangle(x, y, 29, 6, 30, 7);
                default:
                    return false;
            }
        }

        private static bool InBranch(PreviewExit exit, int x, int y, int radius)
        {
            switch (exit)
            {
                case PreviewExit.North:
                    return InHorizontal(x, y, 20, 24, 12, radius)
                        || InVertical(x, y, 24, 12, 17, radius)
                        || InHorizontal(x, y, 20, 24, 17, radius)
                        || InVertical(x, y, 20, 17, Height - 1, radius);
                case PreviewExit.East:
                    return InHorizontal(x, y, 20, 27, 12, radius)
                        || InVertical(x, y, 27, 9, 12, radius)
                        || InHorizontal(x, y, 27, 34, 9, radius)
                        || InVertical(x, y, 34, 9, 12, radius)
                        || InHorizontal(x, y, 34, Width - 1, 12, radius);
                case PreviewExit.South:
                    return InVertical(x, y, 20, 8, 12, radius)
                        || InHorizontal(x, y, 16, 20, 8, radius)
                        || InVertical(x, y, 16, 4, 8, radius)
                        || InHorizontal(x, y, 16, 20, 4, radius)
                        || InVertical(x, y, 20, 0, 4, radius);
                case PreviewExit.West:
                    return InHorizontal(x, y, 13, 20, 12, radius)
                        || InVertical(x, y, 13, 12, 16, radius)
                        || InHorizontal(x, y, 6, 13, 16, radius)
                        || InVertical(x, y, 6, 12, 16, radius)
                        || InHorizontal(x, y, 0, 6, 12, radius);
                default:
                    return false;
            }
        }

        private static bool InHorizontal(int x, int y, int startX, int endX, int centerY, int radius)
        {
            return InRectangle(x, y, startX - radius, centerY - radius, endX + radius, centerY + radius);
        }

        private static bool InVertical(int x, int y, int centerX, int startY, int endY, int radius)
        {
            return InRectangle(x, y, centerX - radius, startY - radius, centerX + radius, endY + radius);
        }

        private static bool InRectangle(int x, int y, int minX, int minY, int maxX, int maxY)
        {
            return x >= minX && x <= maxX && y >= minY && y <= maxY;
        }

        private static bool InEllipse(int x, int y, int centerX, int centerY, int radiusX, int radiusY)
        {
            float dx = (x - centerX) / (float)radiusX;
            float dy = (y - centerY) / (float)radiusY;
            return dx * dx + dy * dy <= 1f;
        }

        private static bool InBounds(int x, int y)
        {
            return x >= 0 && y >= 0 && x < Width && y < Height;
        }

        private static bool IsKnownMap(PreviewMapId id)
        {
            return MapsById.ContainsKey(id);
        }

        private static Dictionary<PreviewMapId, PreviewMapDefinition> CreateIdLookup()
        {
            var lookup = new Dictionary<PreviewMapId, PreviewMapDefinition>();
            foreach (PreviewMapDefinition definition in MapDefinitions) lookup.Add(definition.Id, definition);
            return lookup;
        }

        private static Dictionary<Vector2Int, PreviewMapId> CreateCoordinateLookup()
        {
            var lookup = new Dictionary<Vector2Int, PreviewMapId>();
            foreach (PreviewMapDefinition definition in MapDefinitions) lookup.Add(definition.Coordinate, definition.Id);
            return lookup;
        }
    }
}
