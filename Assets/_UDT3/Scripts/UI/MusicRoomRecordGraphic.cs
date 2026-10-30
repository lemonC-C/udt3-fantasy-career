using UnityEngine;
using UnityEngine.UI;

namespace UDT3.UI
{
    /// <summary>A lightweight record illustration; rotation follows actual playback.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MusicRoomRecordGraphic : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Circle(mesh, .49f, GameUiPalette.Navy);
            Circle(mesh, .43f, new Color32(42, 59, 97, 255));
            Circle(mesh, .41f, GameUiPalette.Navy);
            Circle(mesh, .35f, new Color32(42, 59, 97, 255));
            Circle(mesh, .33f, GameUiPalette.Navy);
            Circle(mesh, .23f, GameUiPalette.Blue);
            Circle(mesh, .055f, Color.white);
            var rect = rectTransform.rect;
            var markColor = new Color(1, 1, 1, .4f);
            Triangle(mesh, rect.center + new Vector2(-.32f, .20f) * rect.width,
                rect.center + new Vector2(-.23f, .32f) * rect.width,
                rect.center + new Vector2(-.10f, .15f) * rect.width, markColor);
        }

        void Circle(VertexHelper mesh, float radius, Color tint)
        {
            var rect = rectTransform.rect;
            for (int i = 0; i < 80; i++)
            {
                float a = i * Mathf.PI * 2 / 80, b = (i + 1) * Mathf.PI * 2 / 80;
                Triangle(mesh, rect.center,
                    rect.center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rect.width * radius,
                    rect.center + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * rect.width * radius, tint);
            }
        }

        static void Triangle(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Color color)
        {
            int index = mesh.currentVertCount;
            mesh.AddVert(a, color, Vector2.zero); mesh.AddVert(b, color, Vector2.zero); mesh.AddVert(c, color, Vector2.zero);
            mesh.AddTriangle(index, index + 1, index + 2);
        }
    }
}
