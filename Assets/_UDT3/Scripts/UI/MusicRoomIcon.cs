using UnityEngine;
using UnityEngine.UI;

namespace UDT3.UI
{
    /// <summary>Small, crisp UI symbols drawn in the game's own accent colors.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MusicRoomIcon : MaskableGraphic
    {
        public enum Kind { Play, Pause, Previous, Next, Checkbox, Checked, Lock, Volume, Stop }
        Kind shape;
        public Kind Shape { get => shape; set { if (shape == value) return; shape = value; SetVerticesDirty(); } }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            switch (shape)
            {
                case Kind.Play: Triangle(mesh, new Vector2(-.30f, -.40f), new Vector2(-.30f, .40f), new Vector2(.42f, 0)); break;
                case Kind.Pause: Box(mesh, -.32f, -.40f, -.10f, .40f); Box(mesh, .10f, -.40f, .32f, .40f); break;
                case Kind.Stop: Box(mesh, -.34f, -.34f, .34f, .34f); break;
                case Kind.Previous:
                    Triangle(mesh, new Vector2(.35f, -.36f), new Vector2(.35f, .36f), new Vector2(-.20f, 0));
                    Box(mesh, -.40f, -.37f, -.27f, .37f); break;
                case Kind.Next:
                    Triangle(mesh, new Vector2(-.35f, -.36f), new Vector2(-.35f, .36f), new Vector2(.20f, 0));
                    Box(mesh, .27f, -.37f, .40f, .37f); break;
                case Kind.Checkbox: SquareOutline(mesh); break;
                case Kind.Checked:
                    SquareOutline(mesh); Stroke(mesh, new Vector2(-.25f, 0), new Vector2(-.06f, -.20f), .12f);
                    Stroke(mesh, new Vector2(-.06f, -.20f), new Vector2(.29f, .23f), .12f); break;
                case Kind.Lock:
                    Box(mesh, -.32f, -.40f, .32f, .09f);
                    Arc(mesh, Vector2.zero, .25f, 0, 180, .10f); break;
                case Kind.Volume:
                    Box(mesh, -.44f, -.16f, -.24f, .16f);
                    Triangle(mesh, new Vector2(-.28f, -.17f), new Vector2(.03f, -.36f), new Vector2(.03f, .36f));
                    Triangle(mesh, new Vector2(-.28f, -.17f), new Vector2(.03f, .36f), new Vector2(-.28f, .17f));
                    Arc(mesh, new Vector2(.01f, 0), .27f, -65, 65, .07f);
                    Arc(mesh, new Vector2(.01f, 0), .44f, -65, 65, .06f); break;
            }
        }

        Vector2 Map(Vector2 point)
        {
            var rect = rectTransform.rect;
            return rect.center + new Vector2(point.x * rect.width, point.y * rect.height);
        }
        void Triangle(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c)
        {
            int index = mesh.currentVertCount;
            mesh.AddVert(Map(a), color, Vector2.zero); mesh.AddVert(Map(b), color, Vector2.zero); mesh.AddVert(Map(c), color, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
        }
        void Box(VertexHelper mesh, float left, float bottom, float right, float top)
        {
            Triangle(mesh, new Vector2(left, bottom), new Vector2(left, top), new Vector2(right, top));
            Triangle(mesh, new Vector2(left, bottom), new Vector2(right, top), new Vector2(right, bottom));
        }
        void Stroke(VertexHelper mesh, Vector2 a, Vector2 b, float width)
        {
            var normal = new Vector2(-(b - a).y, (b - a).x).normalized * width * .5f;
            Triangle(mesh, a - normal, a + normal, b + normal); Triangle(mesh, a - normal, b + normal, b - normal);
        }
        void SquareOutline(VertexHelper mesh)
        {
            Stroke(mesh, new Vector2(-.40f, -.40f), new Vector2(.40f, -.40f), .08f);
            Stroke(mesh, new Vector2(.40f, -.40f), new Vector2(.40f, .40f), .08f);
            Stroke(mesh, new Vector2(.40f, .40f), new Vector2(-.40f, .40f), .08f);
            Stroke(mesh, new Vector2(-.40f, .40f), new Vector2(-.40f, -.40f), .08f);
        }
        void Arc(VertexHelper mesh, Vector2 center, float radius, float from, float to, float width)
        {
            int count = Mathf.CeilToInt(Mathf.Abs(to - from) / 10);
            for (int i = 0; i < count; i++)
            {
                float a = Mathf.Lerp(from, to, (float)i / count) * Mathf.Deg2Rad;
                float b = Mathf.Lerp(from, to, (float)(i + 1) / count) * Mathf.Deg2Rad;
                Stroke(mesh, center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius,
                    center + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius, width);
            }
        }
    }

}
