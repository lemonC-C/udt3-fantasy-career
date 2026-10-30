using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.UI
{
    /// <summary>Small activity illustrations built from the same filled shapes as the menu icons.</summary>
    public sealed class ActivitySilhouetteVisuals : IDisposable
    {
        public const int Width = 384;
        public const int Height = 216;
        public const int PixelSize = 2;
        private const string VisitKey = "ACT_VISIT_";
        private static readonly HashSet<string> Activities = new HashSet<string>(StringComparer.Ordinal)
        {
            "ACT_TRAIN_SELF_STAMINA_BASIC", "ACT_TRAIN_SELF_KNOWLEDGE_BASIC",
            "ACT_TRAIN_SELF_AGILITY_BASIC", "ACT_TRAIN_SELF_CRAFT_BASIC",
            "ACT_TRAIN_SELF_OBSERVATION_BASIC", "ACT_TRAIN_SELF_EMPATHY_BASIC",
            "ACT_TRAIN_SELF_CREATIVITY_BASIC", "ACT_WORK_HERBALIST_DRY_HERBS",
            "ACT_WORK_TAILOR_MENDING_ASSIST", "ACT_WORK_STOREKEEPER_DELIVERY_SORT",
            "ACT_WORK_MERCHANT_STALL_ASSIST", "ACT_WORK_INNKEEPER_ROOM_TABLE_PREP",
            "ACT_WORK_MUSICIAN_PERFORMANCE_PREP", "ACT_WORK_SCRIBE_DOCUMENT_COPY",
            "ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT", "ACT_LEARN_HERBALIST_IDENTIFY_HERBS",
            "ACT_LEARN_BLACKSMITH_FORGE_RING", "ACT_LEARN_TAILOR_MAKE_TRAVEL_BAG",
            "ACT_LEARN_GUARD_PATROL_ROUTE", "ACT_LEARN_STOREKEEPER_LOGISTICS",
            "ACT_LEARN_COACHMAN_CART_ROUTE", "ACT_LEARN_MERCHANT_TRADE_JUDGMENT",
            "ACT_LEARN_INSTRUCTOR_STAMINA_BASIC", "ACT_LEARN_HUNTER_READ_TRACKS",
            "ACT_LEARN_INNKEEPER_GUEST_OPERATIONS", "ACT_LEARN_MUSICIAN_COMPOSE_PERFORMANCE",
            "ACT_LEARN_SCRIBE_COMPARE_RECORDS", "ACT_REST_HOME"
        };
        private readonly Dictionary<string, Texture2D[]> cache = new Dictionary<string, Texture2D[]>(StringComparer.Ordinal);
        private bool disposed;

        public static bool Supports(string activityId) => !string.IsNullOrEmpty(activityId) &&
            (activityId.StartsWith(VisitKey, StringComparison.Ordinal) || Activities.Contains(activityId));

        public Texture2D ForActivity(string activityId, bool alternateFrame = false)
        {
            if (disposed) throw new ObjectDisposedException(nameof(ActivitySilhouetteVisuals));
            if (!Supports(activityId)) return null;
            string key = activityId.StartsWith(VisitKey, StringComparison.Ordinal) ? VisitKey : activityId;
            if (!cache.TryGetValue(key, out var frames)) cache.Add(key, frames = new Texture2D[2]);
            int index = alternateFrame ? 1 : 0;
            if (frames[index] != null) return frames[index];
            var canvas = new SilhouetteCanvas();
            Draw(canvas, key, alternateFrame);
            var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
            {
                name = "Activity silhouette · " + key + " · " + index,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(PixelArtPixels(canvas));
            texture.Apply(false, false);
            return frames[index] = texture;
        }

        public void Dispose()
        {
            if (disposed) return;
            foreach (var frames in cache.Values)
                foreach (var texture in frames)
                    if (texture != null)
                    {
                        if (Application.isPlaying) UnityEngine.Object.Destroy(texture);
                        else UnityEngine.Object.DestroyImmediate(texture);
                    }
            cache.Clear(); disposed = true;
        }

        private static readonly Color32 Ink = GameUiPalette.Navy;
        private static readonly Color32 Accent = GameUiPalette.Blue;
        private static Vector2 V(float x, float y) => new Vector2(x, y);

        private static Color32[] PixelArtPixels(SilhouetteCanvas canvas)
        {
            var pixels = new Color32[Width * Height];
            for (int y = 0; y < Height; y += PixelSize)
            for (int x = 0; x < Width; x += PixelSize)
            {
                int ink = -1, accent = -1;
                for (int dy = 0; dy < PixelSize; dy++)
                for (int dx = 0; dx < PixelSize; dx++)
                {
                    int index = (y + dy) * Width + x + dx;
                    Color32 sample = canvas.Pixels[index];
                    byte opacity = canvas.NativeOpacity[index];
                    if (opacity == 0 || sample.a * 2 < opacity) continue;
                    bool blue = ColorDistance(sample, Accent) < ColorDistance(sample, Ink);
                    // Keep small blue marks readable when a coarse cell also contains dark tools.
                    if (blue) { if (accent < 0 || sample.a > canvas.Pixels[accent].a) accent = index; }
                    else if (ink < 0 || sample.a > canvas.Pixels[ink].a) ink = index;
                }
                int chosen = accent >= 0 ? accent : ink;
                Color32 color = chosen < 0 ? new Color32() : accent >= 0 ? Accent : Ink;
                if (chosen >= 0) color.a = canvas.NativeOpacity[chosen];
                for (int dy = 0; dy < PixelSize; dy++)
                for (int dx = 0; dx < PixelSize; dx++)
                    pixels[(y + dy) * Width + x + dx] = color;
            }
            return pixels;
        }

        private static int ColorDistance(Color32 a, Color32 b)
        {
            int r = a.r - b.r, g = a.g - b.g, blue = a.b - b.b;
            return r * r + g * g + blue * blue;
        }

        private static void Draw(SilhouetteCanvas c, string id, bool alternate)
        {
            c.Line(V(46, 23), V(338, 23), 1, new Color32(Ink.r, Ink.g, Ink.b, 38));
            switch (id)
            {
                case "ACT_TRAIN_SELF_STAMINA_BASIC": BodyTraining(c, alternate); break;
                case "ACT_TRAIN_SELF_KNOWLEDGE_BASIC": Reading(c, alternate); break;
                case "ACT_TRAIN_SELF_AGILITY_BASIC": Footwork(c, alternate); break;
                case "ACT_TRAIN_SELF_CRAFT_BASIC": Knotwork(c, alternate); break;
                case "ACT_TRAIN_SELF_OBSERVATION_BASIC": Observation(c, alternate); break;
                case "ACT_TRAIN_SELF_EMPATHY_BASIC": Reflection(c, alternate); break;
                case "ACT_TRAIN_SELF_CREATIVITY_BASIC": Designing(c, alternate); break;
                case "ACT_WORK_HERBALIST_DRY_HERBS": DryingHerbs(c, alternate); break;
                case "ACT_WORK_TAILOR_MENDING_ASSIST": Mending(c, alternate); break;
                case "ACT_WORK_STOREKEEPER_DELIVERY_SORT": SortingCrates(c, alternate); break;
                case "ACT_WORK_MERCHANT_STALL_ASSIST": StallWork(c, alternate); break;
                case "ACT_WORK_INNKEEPER_ROOM_TABLE_PREP": PreparingTable(c, alternate); break;
                case "ACT_WORK_MUSICIAN_PERFORMANCE_PREP": PreparingPerformance(c, alternate); break;
                case "ACT_WORK_SCRIBE_DOCUMENT_COPY": Copying(c, alternate); break;
                case "ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT": SortingHorseshoes(c, alternate); break;
                case "ACT_LEARN_HERBALIST_IDENTIFY_HERBS": ComparingHerbs(c, alternate); break;
                case "ACT_LEARN_BLACKSMITH_FORGE_RING": ForgingRing(c, alternate); break;
                case "ACT_LEARN_TAILOR_MAKE_TRAVEL_BAG": MakingBag(c, alternate); break;
                case "ACT_LEARN_GUARD_PATROL_ROUTE": PlanningPatrol(c, alternate); break;
                case "ACT_LEARN_STOREKEEPER_LOGISTICS": Logistics(c, alternate); break;
                case "ACT_LEARN_COACHMAN_CART_ROUTE": CartInspection(c, alternate); break;
                case "ACT_LEARN_MERCHANT_TRADE_JUDGMENT": Trading(c, alternate); break;
                case "ACT_LEARN_INSTRUCTOR_STAMINA_BASIC": CoachedExercise(c, alternate); break;
                case "ACT_LEARN_HUNTER_READ_TRACKS": Tracking(c, alternate); break;
                case "ACT_LEARN_INNKEEPER_GUEST_OPERATIONS": GuestService(c, alternate); break;
                case "ACT_LEARN_MUSICIAN_COMPOSE_PERFORMANCE": PlayingMusic(c, alternate); break;
                case "ACT_LEARN_SCRIBE_COMPARE_RECORDS": ComparingRecords(c, alternate); break;
                case "ACT_REST_HOME": Resting(c, alternate); break;
                default: Greeting(c, alternate); break;
            }
        }

        private struct Pose
        {
            public Vector2 Head, Shoulder, Hip, LeftElbow, LeftHand, RightElbow, RightHand;
            public Vector2 LeftKnee, LeftFoot, RightKnee, RightFoot;
        }

        private static Pose Standing(float x) => new Pose
        {
            Head = V(x, 157), Shoulder = V(x, 135), Hip = V(x, 88),
            LeftElbow = V(x - 20, 113), LeftHand = V(x - 16, 91),
            RightElbow = V(x + 22, 116), RightHand = V(x + 36, 96),
            LeftKnee = V(x - 13, 60), LeftFoot = V(x - 20, 30),
            RightKnee = V(x + 14, 58), RightFoot = V(x + 23, 30)
        };

        private static Pose Seated(float x) => new Pose
        {
            Head = V(x, 151), Shoulder = V(x + 2, 129), Hip = V(x - 7, 82),
            LeftElbow = V(x + 20, 111), LeftHand = V(x + 48, 108),
            RightElbow = V(x + 32, 122), RightHand = V(x + 69, 113),
            LeftKnee = V(x + 23, 58), LeftFoot = V(x + 28, 30),
            RightKnee = V(x + 43, 61), RightFoot = V(x + 50, 30)
        };

        private static Pose Crouched(float x) => new Pose
        {
            Head = V(x, 116), Shoulder = V(x + 7, 95), Hip = V(x + 28, 61),
            LeftElbow = V(x + 43, 88), LeftHand = V(x + 90, 64),
            RightElbow = V(x + 43, 106), RightHand = V(x + 88, 92),
            LeftKnee = V(x + 69, 51), LeftFoot = V(x + 91, 30),
            RightKnee = V(x + 7, 42), RightFoot = V(x - 18, 30)
        };

        private static void Figure(SilhouetteCanvas c, Pose p, Color32 color)
        {
            c.Line(p.Hip, p.LeftKnee, 7.8f, color); c.Line(p.LeftKnee, p.LeftFoot, 7, color);
            c.Line(p.Hip, p.RightKnee, 7.8f, color); c.Line(p.RightKnee, p.RightFoot, 7, color);
            c.Line(p.LeftFoot + V(-5, 0), p.LeftFoot + V(7, 0), 7.5f, color);
            c.Line(p.RightFoot + V(-5, 0), p.RightFoot + V(7, 0), 7.5f, color);
            c.Line(p.Shoulder, p.LeftElbow, 7, color); c.Line(p.LeftElbow, p.LeftHand, 6.5f, color);
            c.Line(p.Shoulder, p.RightElbow, 7, color); c.Line(p.RightElbow, p.RightHand, 6.5f, color);
            c.Circle(p.LeftHand, 7.8f, color); c.Circle(p.RightHand, 7.8f, color);
            c.Line(p.Hip, p.Shoulder, 14, color);
            c.Ellipse(Vector2.Lerp(p.Hip, p.Shoulder, .35f), 15, 18, color);
            c.Line(p.Shoulder, p.Head, 6, color); c.Circle(p.Head, 24, color);
        }

        private static void Chair(SilhouetteCanvas c, float x)
        {
            c.Line(V(x - 24, 76), V(x + 18, 76), 4, Ink);
            c.Line(V(x - 24, 76), V(x - 24, 118), 4, Ink);
            c.Line(V(x - 20, 76), V(x - 26, 27), 3, Ink);
            c.Line(V(x + 14, 76), V(x + 19, 27), 3, Ink);
        }

        private static void Table(SilhouetteCanvas c, float x = 175, float top = 98, float width = 130)
        {
            c.RoundRect(x, top - 8, width, 8, 3, Ink);
            c.Line(V(x + 12, top - 8), V(x + 9, 27), 3.5f, Ink);
            c.Line(V(x + width - 12, top - 8), V(x + width - 9, 27), 3.5f, Ink);
        }

        private static void Book(SilhouetteCanvas c, float x, float y, float width = 66, float height = 39)
        {
            c.Polygon(Ink, V(x, y + 3), V(x + width * .5f, y), V(x + width * .5f, y + height - 4), V(x, y + height));
            c.Polygon(Ink, V(x + width * .5f, y), V(x + width, y + 3), V(x + width, y + height), V(x + width * .5f, y + height - 4));
            c.Line(V(x + width * .5f, y + 4), V(x + width * .5f, y + height - 6), 1.5f, Accent);
            c.Line(V(x + 7, y + height - 12), V(x + width * .5f - 7, y + height - 15), 1, Accent);
            c.Line(V(x + width * .5f + 7, y + height - 15), V(x + width - 7, y + height - 12), 1, Accent);
        }

        private static void Paper(SilhouetteCanvas c, float x, float y, float width = 42, float height = 34)
        {
            c.Frame(x, y, width, height, 2.5f, Ink);
            c.Line(V(x + 8, y + height - 10), V(x + width - 8, y + height - 10), 1.2f, Accent);
            c.Line(V(x + 8, y + height - 19), V(x + width - 12, y + height - 19), 1.2f, Accent);
        }

        private static void Crate(SilhouetteCanvas c, float x, float y, float width = 46, float height = 40)
        {
            c.RoundRect(x, y, width, height, 3, Ink);
            c.Line(V(x + width * .5f, y + 4), V(x + width * .5f, y + height - 4), 2, Accent);
            c.Line(V(x + 6, y + height - 11), V(x + width - 6, y + height - 11), 1, Accent);
        }

        private static void Leaf(SilhouetteCanvas c, Vector2 stem, Vector2 tip, float width, Color32 color)
        {
            Vector2 delta = tip - stem, side = new Vector2(-delta.y, delta.x).normalized * width;
            Vector2 middle = stem + delta * .54f;
            c.Polygon(color, stem, middle + side, tip, middle - side);
        }

        private static void Herb(SilhouetteCanvas c, float x, float y, float scale, Color32 color)
        {
            c.Line(V(x, y), V(x + 3 * scale, y + 47 * scale), 2 * scale, color);
            Leaf(c, V(x + scale, y + 17 * scale), V(x - 17 * scale, y + 30 * scale), 5 * scale, color);
            Leaf(c, V(x + scale, y + 25 * scale), V(x + 21 * scale, y + 37 * scale), 5 * scale, color);
            Leaf(c, V(x + 2 * scale, y + 35 * scale), V(x - 10 * scale, y + 48 * scale), 4 * scale, color);
        }

        private static void Cup(SilhouetteCanvas c, float x, float y)
        {
            c.RoundRect(x, y, 19, 22, 3, Ink);
            c.Arc(V(x + 19, y + 12), 8, -90, 90, 2.5f, Ink);
            c.Line(V(x + 5, y + 16), V(x + 14, y + 16), 1, Accent);
        }

        private static void MusicNote(SilhouetteCanvas c, float x, float y, float scale = 1)
        {
            c.Ellipse(V(x, y), 6 * scale, 4 * scale, Accent);
            c.Line(V(x + 5 * scale, y), V(x + 5 * scale, y + 24 * scale), 2 * scale, Accent);
            c.Line(V(x + 5 * scale, y + 24 * scale), V(x + 16 * scale, y + 19 * scale), 2 * scale, Accent);
        }

        private static void BodyTraining(SilhouetteCanvas c, bool alternate)
        {
            float rise = alternate ? 7 : 0;
            var p = Standing(176); p.Head += V(-3, -9 + rise); p.Shoulder += V(-2, -9 + rise); p.Hip += V(0, -4 + rise);
            p.LeftElbow = V(141, 122 + rise); p.LeftHand = V(119, 126 + rise);
            p.RightElbow = V(211, 122 + rise); p.RightHand = V(236, 126 + rise);
            p.LeftKnee = V(141, 64); p.LeftFoot = V(122, 31);
            p.RightKnee = V(211, 64); p.RightFoot = V(228, 31);
            Figure(c, p, Ink);
            c.Line(V(111, 25), V(243, 25), 2, Accent);
        }

        private static void Reading(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 115); Table(c);
            var p = Seated(119); p.LeftHand = V(188, 116); p.RightHand = V(211 + (alternate ? 5 : 0), 117);
            Figure(c, p, Ink); Book(c, 189, 103, 75, 40);
            c.Line(p.RightHand, p.RightHand + V(10, 20), 1.8f, Accent);
        }

        private static void Footwork(SilhouetteCanvas c, bool alternate)
        {
            var p = Standing(138); p.Head = V(133, 157); p.Shoulder = V(140, 135); p.Hip = V(158, 96);
            p.LeftElbow = V(111, 119); p.LeftHand = V(94, 139);
            p.RightElbow = V(175, 126); p.RightHand = V(199, 141);
            p.LeftKnee = V(191, 91 + (alternate ? 5 : 0)); p.LeftFoot = V(219, 73 + (alternate ? 5 : 0));
            p.RightKnee = V(128, 61); p.RightFoot = V(106, 33); Figure(c, p, Ink);
            c.Line(V(222, 28), V(222, 62), 4, Accent); c.Line(V(278, 28), V(278, 62), 4, Accent);
            c.Line(V(218, 62), V(282, 62), 4, Accent);
        }

        private static void Knotwork(SilhouetteCanvas c, bool alternate)
        {
            Table(c, 182, 88, 123); var p = Standing(122);
            p.LeftElbow = V(151, 114); p.LeftHand = V(199, 119 + (alternate ? 4 : 0));
            p.RightElbow = V(158, 132); p.RightHand = V(229, 125); Figure(c, p, Ink);
            c.Arc(V(217, 116), 15, 0, 360, 3, Accent);
            c.Arc(V(235, 116), 15, 0, 360, 3, Accent);
            c.Line(V(203, 116), V(184, 104), 3, Accent); c.Line(V(249, 116), V(271, 102), 3, Accent);
        }

        private static void Observation(SilhouetteCanvas c, bool alternate)
        {
            var p = Crouched(121); p.RightHand = V(209, 105 + (alternate ? 4 : 0));
            Figure(c, p, Ink); Paper(c, 189, 87, 35, 34);
            Herb(c, 274, 32, 1.4f, Accent);
            c.Line(V(244, 29), V(307, 29), 2.2f, Ink);
        }

        private static void Reflection(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 148); var p = Seated(153);
            p.LeftElbow = V(184, 112); p.LeftHand = V(159, 138 + (alternate ? 3 : 0));
            p.RightElbow = V(184, 101); p.RightHand = V(204, 87); Figure(c, p, Ink);
            c.RoundRect(221, 129, 73, 45, 12, Accent);
            c.Polygon(Accent, V(232, 133), V(224, 117), V(253, 133));
            c.Circle(V(242, 152), 2.5f, Ink); c.Circle(V(257, 152), 2.5f, Ink); c.Circle(V(272, 152), 2.5f, Ink);
        }

        private static void Designing(SilhouetteCanvas c, bool alternate)
        {
            c.Line(V(218, 28), V(254, 165), 4, Ink); c.Line(V(287, 28), V(254, 165), 4, Ink);
            c.Frame(202, 85, 109, 79, 4, Ink); var p = Standing(121);
            p.LeftElbow = V(158, 108); p.LeftHand = V(209, 105);
            p.RightElbow = V(165, 138); p.RightHand = V(229 + (alternate ? 5 : 0), 135); Figure(c, p, Ink);
            c.Line(p.RightHand, p.RightHand + V(11, 12), 1.8f, Accent);
            c.Polygon(Accent, V(252, 111), V(270, 142), V(292, 111));
            c.Line(V(244, 99), V(295, 99), 1.5f, Accent);
        }

        private static void DryingHerbs(SilhouetteCanvas c, bool alternate)
        {
            c.Line(V(187, 31), V(187, 151), 3.5f, Ink); c.Line(V(311, 31), V(311, 151), 3.5f, Ink);
            c.Line(V(184, 95), V(314, 95), 4, Ink); c.Line(V(184, 55), V(314, 55), 4, Ink);
            Herb(c, 223, 99, .8f, Accent); Herb(c, 270, 99, .8f, Ink); Herb(c, 248, 58, .65f, Ink);
            var p = Standing(117); p.LeftElbow = V(151, 111); p.LeftHand = V(202, 111);
            p.RightElbow = V(165, 133); p.RightHand = V(210 + (alternate ? 5 : 0), 134); Figure(c, p, Ink);
        }

        private static void Mending(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 111); Table(c); var p = Seated(116);
            p.LeftHand = V(194, 111); p.RightHand = V(212, 122 + (alternate ? 4 : 0));
            Figure(c, p, Ink);
            c.Polygon(Ink, V(196, 101), V(249, 101), V(275, 116), V(264, 132), V(213, 132));
            c.Frame(231, 107, 23, 19, 2, Accent); c.Line(p.RightHand, V(244, 135), 1.5f, Accent);
        }

        private static void SortingCrates(SilhouetteCanvas c, bool alternate)
        {
            Crate(c, 254, 28); Crate(c, 254, 72, 46, 34); Crate(c, 305, 28, 31, 31);
            var p = Standing(115); p.LeftElbow = V(145, 105); p.LeftHand = V(175, 105 + (alternate ? 4 : 0));
            p.RightElbow = V(160, 129); p.RightHand = V(207, 130 + (alternate ? 4 : 0)); Figure(c, p, Ink);
            Crate(c, 169, 106 + (alternate ? 4 : 0), 48, 41);
        }

        private static void StallWork(SilhouetteCanvas c, bool alternate)
        {
            c.RoundRect(178, 49, 140, 45, 3, Ink); c.Line(V(173, 97), V(323, 97), 4, Ink);
            c.Line(V(188, 48), V(188, 29), 3, Ink); c.Line(V(308, 48), V(308, 29), 3, Ink);
            Crate(c, 268, 100, 33, 33); c.Circle(V(237, 108), 9, Accent); c.Circle(V(218, 108), 9, Ink);
            var p = Standing(114); p.LeftElbow = V(155, 106); p.LeftHand = V(191, 107);
            p.RightElbow = V(164, 137); p.RightHand = V(207 + (alternate ? 5 : 0), 126);
            Figure(c, p, Ink); c.RoundRect(200 + (alternate ? 5 : 0), 123, 16, 22, 5, Accent);
        }

        private static void PreparingTable(SilhouetteCanvas c, bool alternate)
        {
            Table(c, 220, 83, 94); Cup(c, 276, 84);
            var p = Standing(117); p.LeftElbow = V(150, 106); p.LeftHand = V(195, 109);
            p.RightElbow = V(163, 127); p.RightHand = V(222, 103 + (alternate ? 4 : 0)); Figure(c, p, Ink);
            c.Ellipse(V(192, 111), 38, 4, Ink); c.Ellipse(V(232, 105 + (alternate ? 4 : 0)), 20, 4, Accent);
        }

        private static void PreparingPerformance(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 303); c.Line(V(231, 28), V(231, 128), 4, Ink);
            c.Line(V(231, 45), V(211, 28), 3, Ink); c.Line(V(231, 45), V(251, 28), 3, Ink);
            var p = Standing(119); p.LeftElbow = V(160, 110); p.LeftHand = V(205, 125);
            p.RightElbow = V(159, 138); p.RightHand = V(213, 145 + (alternate ? 3 : 0)); Figure(c, p, Ink);
            Paper(c, 204, 127, 61, 42); MusicNote(c, 230, 137, .72f);
        }

        private static void Copying(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 111); Table(c); var p = Seated(116);
            p.LeftHand = V(184, 113); p.RightHand = V(207 + (alternate ? 4 : 0), 113); Figure(c, p, Ink);
            Paper(c, 186, 102, 41, 34); Paper(c, 242, 100, 43, 31);
            c.Line(p.RightHand, p.RightHand + V(12, 20), 1.8f, Accent);
            c.Line(V(184, 98), V(229, 98), 2, Ink); c.Line(V(184, 94), V(229, 94), 2, Ink);
        }

        private static void Horseshoe(SilhouetteCanvas c, float x, float y, Color32 color)
        {
            c.Arc(V(x, y), 15, 180, 360, 4, color);
            c.Line(V(x - 15, y), V(x - 15, y + 19), 4, color);
            c.Line(V(x + 15, y), V(x + 15, y + 19), 4, color);
        }

        private static void SortingHorseshoes(SilhouetteCanvas c, bool alternate)
        {
            Table(c, 184, 87, 132); var p = Standing(116);
            p.LeftElbow = V(153, 111); p.LeftHand = V(201, 109);
            p.RightElbow = V(161, 137); p.RightHand = V(218, 132 + (alternate ? 4 : 0)); Figure(c, p, Ink);
            Horseshoe(c, 223, 109, Accent); Horseshoe(c, 282, 109, Ink);
        }

        private static void ComparingHerbs(SilhouetteCanvas c, bool alternate)
        {
            Table(c, 181, 85, 133); Herb(c, 277, 88, 1.15f, Ink);
            var p = Standing(115); p.LeftElbow = V(149, 113); p.LeftHand = V(196, 116);
            p.RightElbow = V(155, 146); p.RightHand = V(202, 151 + (alternate ? 4 : 0)); Figure(c, p, Ink);
            Herb(c, 207, 111, .95f, Accent);
        }

        private static void ForgingRing(SilhouetteCanvas c, bool alternate)
        {
            c.Polygon(Ink, V(215, 86), V(301, 86), V(320, 105), V(215, 105));
            c.RoundRect(246, 40, 31, 47, 3, Ink); c.RoundRect(230, 29, 63, 12, 3, Ink);
            var p = Standing(115); p.LeftElbow = V(154, 112); p.LeftHand = V(207, 117);
            p.RightElbow = V(159, alternate ? 142 : 159); p.RightHand = V(193, alternate ? 155 : 177); Figure(c, p, Ink);
            c.Line(p.RightHand, p.RightHand + V(18, 4), 3, Ink);
            c.RoundRect(p.RightHand.x + 11, p.RightHand.y - 4, 29, 14, 3, Ink);
            c.Line(p.LeftHand, V(253, 117), 2, Ink);
            c.Line(V(251, 117), V(259, 123), 1.8f, Ink); c.Line(V(251, 117), V(259, 111), 1.8f, Ink);
            c.Arc(V(269, 120), 13, 0, 360, 4, Accent);
        }

        private static void MakingBag(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 111); Table(c); var p = Seated(116);
            p.LeftHand = V(192, 111); p.RightHand = V(225, 127 + (alternate ? 4 : 0)); Figure(c, p, Ink);
            c.Polygon(Accent, V(187, 101), V(222, 101), V(231, 127), V(192, 127));
            c.RoundRect(244, 100, 52, 42, 6, Ink);
            c.Arc(V(270, 143), 13, 0, 180, 3.5f, Ink);
            c.Line(V(250, 129), V(290, 129), 1.5f, Accent); c.RoundRect(262, 112, 16, 10, 2, Accent);
        }

        private static void PlanningPatrol(SilhouetteCanvas c, bool alternate)
        {
            c.Frame(207, 77, 112, 96, 4, Ink); c.Line(V(221, 77), V(215, 28), 3, Ink); c.Line(V(305, 77), V(311, 28), 3, Ink);
            c.Line(V(228, 95), V(249, 121), 2.8f, Accent); c.Line(V(249, 121), V(282, 109), 2.8f, Accent);
            c.Line(V(282, 109), V(299, 151), 2.8f, Accent);
            foreach (var point in new[] { V(228, 95), V(249, 121), V(282, 109), V(299, 151) }) c.Circle(point, 5, Accent);
            var p = Standing(118); p.LeftElbow = V(151, 112); p.LeftHand = V(184, 98);
            p.RightElbow = V(161, 145); p.RightHand = V(198, alternate ? 141 : 145); Figure(c, p, Ink);
            c.Line(p.RightHand, alternate ? V(282, 109) : V(249, 121), 1.6f, Accent);
        }

        private static void Logistics(SilhouetteCanvas c, bool alternate)
        {
            Table(c, 181, 98, 104); Crate(c, 286, 28, 44, 40); Crate(c, 286, 72, 44, 34);
            var p = Standing(114); p.LeftElbow = V(150, 113); p.LeftHand = V(190, 118);
            p.RightElbow = V(162, 137); p.RightHand = V(213 + (alternate ? 5 : 0), 127); Figure(c, p, Ink);
            Book(c, 190, 103, 79, 39); c.Line(p.RightHand, V(247, 145), 1.8f, Accent);
        }

        private static void CartInspection(SilhouetteCanvas c, bool alternate)
        {
            c.RoundRect(225, 100, 108, 10, 3, Ink); c.Frame(234, 110, 96, 30, 3, Ink);
            c.Arc(V(271, 65), 35, 0, 360, 5, Ink); c.Arc(V(271, 65), 25, 0, 360, 2, Accent);
            c.Line(V(238, 65), V(304, 65), 2.5f, Ink); c.Line(V(271, 32), V(271, 98), 2.5f, Ink);
            c.Line(V(247, 41), V(295, 89), 2.5f, Ink); c.Line(V(247, 89), V(295, 41), 2.5f, Ink);
            var p = Crouched(123); p.LeftHand = V(238, alternate ? 65 : 83); p.RightHand = V(241, 105); Figure(c, p, Ink);
        }

        private static void Trading(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 109); Table(c); c.Line(V(250, 100), V(250, 156), 3.5f, Ink);
            c.Line(V(215, 150), V(285, 150), 3, Ink); c.Line(V(236, 100), V(264, 100), 3, Ink);
            c.Line(V(218, 150), V(207, 120), 1.8f, Ink); c.Line(V(218, 150), V(229, 120), 1.8f, Ink);
            c.Line(V(282, 150), V(271, 120), 1.8f, Ink); c.Line(V(282, 150), V(293, 120), 1.8f, Ink);
            c.Ellipse(V(218, 119), 14, 4, Ink); c.Ellipse(V(282, 119), 14, 4, Ink);
            c.Circle(V(218, 127), 7, Accent); c.RoundRect(275, 123, 14, 12, 2, Accent);
            var p = Seated(113); p.LeftHand = V(191, 112); p.RightHand = V(211, 136 + (alternate ? 4 : 0)); Figure(c, p, Ink);
        }

        private static void CoachedExercise(SilhouetteCanvas c, bool alternate)
        {
            var teacher = Standing(285); teacher.LeftElbow = V(250, 126); teacher.LeftHand = V(221, 142);
            teacher.RightHand = V(301, 94); Figure(c, teacher, new Color32(Ink.r, Ink.g, Ink.b, 180));
            var p = Standing(137); p.LeftElbow = V(102, 150); p.LeftHand = V(107, 184 + (alternate ? 4 : 0));
            p.RightElbow = V(174, 150); p.RightHand = V(174, 179); p.LeftFoot = V(109, 30); p.RightFoot = V(169, 30); Figure(c, p, Ink);
            c.Line(V(100, 24), V(177, 24), 2, Accent);
        }

        private static void Footprint(SilhouetteCanvas c, float x, float y, bool mirrored)
        {
            float direction = mirrored ? -1 : 1;
            c.Ellipse(V(x, y), 8, 16, Accent); c.Circle(V(x + direction * 3, y + 23), 5, Accent);
        }

        private static void Tracking(SilhouetteCanvas c, bool alternate)
        {
            Footprint(c, 258, 45, false); Footprint(c, 298, 75, true);
            var p = Crouched(123); p.LeftHand = V(220, 55 + (alternate ? 4 : 0)); p.RightHand = V(208, 91); Figure(c, p, Ink);
        }

        private static void GuestService(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 289); var guest = Seated(282); guest.LeftHand = V(258, 109); guest.RightHand = V(269, 101);
            Figure(c, guest, new Color32(Ink.r, Ink.g, Ink.b, 180)); Table(c, 229, 85, 46); Cup(c, 241, 87);
            var p = Standing(112); p.LeftElbow = V(151, 116); p.LeftHand = V(185, 120);
            p.RightElbow = V(163, 143); p.RightHand = V(211, 132 + (alternate ? 4 : 0)); Figure(c, p, Ink); Paper(c, 166, 106, 37, 38);
        }

        private static void PlayingMusic(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 129); c.Line(V(290, 29), V(290, 131), 3.5f, Ink); Paper(c, 266, 132, 55, 40);
            var p = Seated(135); p.LeftHand = V(231, 130); p.RightHand = V(191 + (alternate ? 4 : 0), 99); Figure(c, p, Ink);
            c.Ellipse(V(193, 96), 26, 34, Ink); c.Line(V(202, 110), V(241, 143), 7, Ink);
            c.Circle(V(194, 100), 9, Accent); c.Line(V(183, 78), V(231, 133), 1, Accent); MusicNote(c, 286, 144, .75f);
        }

        private static void ComparingRecords(SilhouetteCanvas c, bool alternate)
        {
            Chair(c, 109); Table(c, 178, 98, 143); var p = Seated(113);
            p.LeftHand = V(195, 118); p.RightHand = V(225 + (alternate ? 6 : 0), 122); Figure(c, p, Ink);
            Paper(c, 190, 103, 52, 48); Paper(c, 259, 103, 52, 48);
            c.Line(V(239, 129), V(263, 129), 1.8f, Accent);
            c.Line(V(258, 134), V(264, 129), 1.8f, Accent); c.Line(V(258, 124), V(264, 129), 1.8f, Accent);
        }

        private static void Resting(SilhouetteCanvas c, bool alternate)
        {
            c.RoundRect(82, 54, 236, 13, 4, Ink); c.Line(V(90, 57), V(90, 29), 4, Ink); c.Line(V(310, 57), V(310, 29), 4, Ink);
            c.Line(V(82, 61), V(82, 116), 4, Ink); c.RoundRect(96, 68, 52, 22, 10, Accent);
            c.Circle(V(128, 94), 24, Ink); c.Line(V(145, 82), V(215, 80), 15, Ink); c.Line(V(210, 80), V(270, 75), 9, Ink);
            c.RoundRect(160, 65, 138, 33, 12, Accent);
            c.Ellipse(V(228, 92 + (alternate ? 2 : 0)), 62, 18, Accent);
            c.Line(V(148, 83), V(178, 82), 7.5f, Ink);
        }

        private static void Greeting(SilhouetteCanvas c, bool alternate)
        {
            c.Frame(304, 29, 32, 142, 3, Ink); c.Circle(V(310, 100), 2, Accent);
            var first = Standing(118); first.RightElbow = V(159, 126); first.RightHand = V(194, 134 + (alternate ? 4 : 0));
            var second = Standing(265); second.LeftElbow = V(229, 128); second.LeftHand = V(211, 139);
            Figure(c, second, new Color32(Ink.r, Ink.g, Ink.b, 180)); Figure(c, first, Ink);
            c.RoundRect(177, 161, 51, 26, 8, Accent); c.Polygon(Accent, V(187, 165), V(184, 153), V(204, 165));
        }

        private sealed class SilhouetteCanvas
        {
            public readonly Color32[] Pixels = new Color32[Width * Height];
            public readonly byte[] NativeOpacity = new byte[Width * Height];
            private const float SceneScale = .84f;
            // Compress figures and props together so every hand still meets its tool.
            private static Vector2 ScenePoint(Vector2 point) => V(Width * .5f + (point.x - Width * .5f) * SceneScale,
                22 + (point.y - 22) * SceneScale);

            private void Paint(int x, int y, Color32 color, float coverage = 1)
            {
                float source = color.a / 255f * Mathf.Clamp01(coverage);
                if (source <= 0) return;
                int index = y * Width + x; Color32 destination = Pixels[index];
                float previous = destination.a / 255f, alpha = source + previous * (1 - source);
                // A silhouette is one filled shape; overlapping joints keep the same opacity.
                if (destination.r == color.r && destination.g == color.g && destination.b == color.b)
                {
                    if (source >= previous) NativeOpacity[index] = color.a;
                    Pixels[index] = new Color32(color.r, color.g, color.b,
                        (byte)Mathf.RoundToInt(Mathf.Max(previous, source) * 255));
                    return;
                }
                float carry = previous * (1 - source);
                NativeOpacity[index] = (byte)Mathf.Max(NativeOpacity[index], color.a);
                Pixels[index] = new Color32((byte)Mathf.RoundToInt((color.r * source + destination.r * carry) / alpha),
                    (byte)Mathf.RoundToInt((color.g * source + destination.g * carry) / alpha),
                    (byte)Mathf.RoundToInt((color.b * source + destination.b * carry) / alpha), (byte)Mathf.RoundToInt(alpha * 255));
            }

            public void Line(Vector2 a, Vector2 b, float radius, Color32 color)
            {
                a = ScenePoint(a); b = ScenePoint(b); radius *= SceneScale;
                int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - radius - 1));
                int x1 = Mathf.Min(Width - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + radius + 1));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - radius - 1));
                int y1 = Mathf.Min(Height - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + radius + 1));
                Vector2 delta = b - a; float length = delta.sqrMagnitude;
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                {
                    Vector2 point = V(x + .5f, y + .5f);
                    float t = length > 0 ? Mathf.Clamp01(Vector2.Dot(point - a, delta) / length) : 0;
                    Paint(x, y, color, radius + .5f - Vector2.Distance(point, a + delta * t));
                }
            }

            public void Circle(Vector2 center, float radius, Color32 color) => Line(center, center, radius, color);

            public void Ellipse(Vector2 center, float radiusX, float radiusY, Color32 color)
            {
                center = ScenePoint(center); radiusX *= SceneScale; radiusY *= SceneScale;
                int x0 = Mathf.Max(0, Mathf.FloorToInt(center.x - radiusX - 1)), x1 = Mathf.Min(Width - 1, Mathf.CeilToInt(center.x + radiusX + 1));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(center.y - radiusY - 1)), y1 = Mathf.Min(Height - 1, Mathf.CeilToInt(center.y + radiusY + 1));
                float edge = Mathf.Min(radiusX, radiusY);
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                {
                    float dx = (x + .5f - center.x) / radiusX, dy = (y + .5f - center.y) / radiusY;
                    Paint(x, y, color, .5f + edge * (1 - Mathf.Sqrt(dx * dx + dy * dy)));
                }
            }

            public void RoundRect(float x, float y, float width, float height, float radius, Color32 color)
            {
                Vector2 origin = ScenePoint(V(x, y)); x = origin.x; y = origin.y;
                width *= SceneScale; height *= SceneScale; radius *= SceneScale;
                radius = Mathf.Min(radius, Mathf.Min(width, height) * .5f);
                int x0 = Mathf.Max(0, Mathf.FloorToInt(x - 1)), x1 = Mathf.Min(Width - 1, Mathf.CeilToInt(x + width + 1));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(y - 1)), y1 = Mathf.Min(Height - 1, Mathf.CeilToInt(y + height + 1));
                Vector2 middle = V(x + width * .5f, y + height * .5f), half = V(width * .5f - radius, height * .5f - radius);
                for (int py = y0; py <= y1; py++) for (int px = x0; px <= x1; px++)
                {
                    Vector2 d = V(Mathf.Abs(px + .5f - middle.x) - half.x, Mathf.Abs(py + .5f - middle.y) - half.y);
                    float distance = V(Mathf.Max(d.x, 0), Mathf.Max(d.y, 0)).magnitude + Mathf.Min(Mathf.Max(d.x, d.y), 0) - radius;
                    Paint(px, py, color, .5f - distance);
                }
            }

            public void Frame(float x, float y, float width, float height, float radius, Color32 color)
            {
                Line(V(x, y), V(x + width, y), radius, color); Line(V(x, y + height), V(x + width, y + height), radius, color);
                Line(V(x, y), V(x, y + height), radius, color); Line(V(x + width, y), V(x + width, y + height), radius, color);
            }

            public void Arc(Vector2 center, float radius, float fromDegrees, float toDegrees, float stroke, Color32 color)
            {
                int segments = Mathf.Max(8, Mathf.CeilToInt(Mathf.Abs(toDegrees - fromDegrees) / 12));
                Vector2 previous = center + V(Mathf.Cos(fromDegrees * Mathf.Deg2Rad), Mathf.Sin(fromDegrees * Mathf.Deg2Rad)) * radius;
                for (int i = 1; i <= segments; i++)
                {
                    float angle = Mathf.Lerp(fromDegrees, toDegrees, (float)i / segments) * Mathf.Deg2Rad;
                    Vector2 next = center + V(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    Line(previous, next, stroke, color); previous = next;
                }
            }

            public void Polygon(Color32 color, params Vector2[] points)
            {
                for (int i = 0; i < points.Length; i++) points[i] = ScenePoint(points[i]);
                float minimumX = points[0].x, maximumX = minimumX, minimumY = points[0].y, maximumY = minimumY;
                foreach (var point in points)
                { minimumX = Mathf.Min(minimumX, point.x); maximumX = Mathf.Max(maximumX, point.x); minimumY = Mathf.Min(minimumY, point.y); maximumY = Mathf.Max(maximumY, point.y); }
                int x0 = Mathf.Max(0, Mathf.FloorToInt(minimumX)), x1 = Mathf.Min(Width - 1, Mathf.CeilToInt(maximumX));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(minimumY)), y1 = Mathf.Min(Height - 1, Mathf.CeilToInt(maximumY));
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                {
                    float px = x + .5f, py = y + .5f; bool inside = false;
                    for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
                    {
                        Vector2 a = points[i], b = points[j];
                        if ((a.y > py) != (b.y > py) && px < (b.x - a.x) * (py - a.y) / (b.y - a.y) + a.x) inside = !inside;
                    }
                    if (inside) Paint(x, y, color);
                }
            }
        }
    }
}
