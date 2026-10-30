using UnityEngine;

namespace UDT3.ExplorationPreview
{
    // Review-only geography. This preview does not define canonical world data.
    public enum PreviewMapId
    {
        Village,
        EastPasture,
        WestPasture,
        SouthPasture,
        SouthwestPassage
    }

    public enum PreviewExit
    {
        North,
        East,
        South,
        West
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

        public static string DisplayName(PreviewMapId id)
        {
            switch (id)
            {
                case PreviewMapId.Village: return "마을";
                case PreviewMapId.EastPasture: return "동쪽 초장";
                case PreviewMapId.WestPasture: return "서쪽 초장";
                case PreviewMapId.SouthPasture: return "남쪽 초장";
                case PreviewMapId.SouthwestPassage: return "남서쪽 연결로";
                default: return "알 수 없는 지역";
            }
        }

        public static bool TryExit(PreviewMapId id, PreviewExit exit, out PreviewMapId next)
        {
            next = id;
            switch (id)
            {
                case PreviewMapId.Village:
                    switch (exit)
                    {
                        case PreviewExit.East: next = PreviewMapId.EastPasture; return true;
                        case PreviewExit.West: next = PreviewMapId.WestPasture; return true;
                        case PreviewExit.South: next = PreviewMapId.SouthPasture; return true;
                    }
                    break;
                case PreviewMapId.EastPasture:
                    if (exit == PreviewExit.West) { next = PreviewMapId.Village; return true; }
                    break;
                case PreviewMapId.WestPasture:
                    if (exit == PreviewExit.East) { next = PreviewMapId.Village; return true; }
                    if (exit == PreviewExit.South) { next = PreviewMapId.SouthwestPassage; return true; }
                    break;
                case PreviewMapId.SouthPasture:
                    if (exit == PreviewExit.North) { next = PreviewMapId.Village; return true; }
                    if (exit == PreviewExit.West) { next = PreviewMapId.SouthwestPassage; return true; }
                    break;
                case PreviewMapId.SouthwestPassage:
                    if (exit == PreviewExit.North) { next = PreviewMapId.WestPasture; return true; }
                    if (exit == PreviewExit.East) { next = PreviewMapId.SouthPasture; return true; }
                    break;
            }
            return false;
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

        public static bool IsWalkable(PreviewMapId id, int x, int y)
        {
            if (!InBounds(x, y) || !IsKnownMap(id)) return false;
            if (IsPath(id, x, y)) return true;

            // Only the three-cell exit openings reach a map's outer rim.
            if (x < 2 || y < 2 || x >= Width - 2 || y >= Height - 2) return false;
            return IsGround(id, x, y) && !IsObstacle(id, x, y);
        }

        public static bool IsPath(PreviewMapId id, int x, int y)
        {
            if (!InBounds(x, y) || !IsKnownMap(id)) return false;
            if (InRectangle(x, y, 19, 11, 21, 13)) return true;

            PreviewMapId ignored;
            return (TryExit(id, PreviewExit.North, out ignored) && InBranch(PreviewExit.North, x, y, 1))
                || (TryExit(id, PreviewExit.East, out ignored) && InBranch(PreviewExit.East, x, y, 1))
                || (TryExit(id, PreviewExit.South, out ignored) && InBranch(PreviewExit.South, x, y, 1))
                || (TryExit(id, PreviewExit.West, out ignored) && InBranch(PreviewExit.West, x, y, 1));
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
            switch (id)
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
            switch (id)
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
                        || InEllipse(x, y, 10, 17, 2, 1);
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
            return id >= PreviewMapId.Village && id <= PreviewMapId.SouthwestPassage;
        }
    }
}
