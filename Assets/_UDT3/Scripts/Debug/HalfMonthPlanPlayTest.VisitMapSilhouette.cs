using System.Collections.Generic;
using UnityEngine;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private struct ChiefMapSilhouette { public Sprite sprite; public Rect area; public bool pulse; }
        private readonly List<ChiefMapSilhouette> chiefMapSilhouettes = new List<ChiefMapSilhouette>();
        private readonly Dictionary<Sprite, Texture2D> chiefMapOutlines = new Dictionary<Sprite, Texture2D>();
        private const int ChiefMapOutlinePadding = 8;

        // Draw allowed places once, above the dim. Transparent corners never expose rectangular windows.
        private void DrawChiefMapSilhouettes()
        {
            Color previous = GUI.color;
            float pulse = .5f + .5f * Mathf.Sin((float)Time.realtimeSinceStartupAsDouble * 3.2f);
            foreach (var item in chiefMapSilhouettes)
            {
                if (item.pulse)
                {
                    Texture2D outline = ChiefMapOutline(item.sprite);
                    Rect source = item.sprite.rect;
                    float px = ChiefMapOutlinePadding * item.area.width / source.width;
                    float py = ChiefMapOutlinePadding * item.area.height / source.height;
                    GUI.color = new Color(1, 1, 1, .55f + .45f * pulse);
                    SceneUiDrawing.DrawTexture(new Rect(item.area.x-px, item.area.y-py,
                        item.area.width+2*px, item.area.height+2*py), outline,
                        ScaleMode.StretchToFill, "ChiefGuideSilhouettePulse");
                }
                GUI.color = Color.white;
                SceneUiDrawing.DrawSprite(item.area, item.sprite, ScaleMode.StretchToFill,
                    "ChiefGuideSilhouettePlace");
            }
            GUI.color = previous;
        }

        // One readback per cached sprite; source PNGs and their import settings remain untouched.
        private Texture2D ChiefMapOutline(Sprite sprite)
        {
            if (chiefMapOutlines.TryGetValue(sprite, out var cached)) return cached;
            Rect crop = sprite.rect;
            int w = Mathf.RoundToInt(crop.width), h = Mathf.RoundToInt(crop.height);
            var readable = new Texture2D(w, h, TextureFormat.RGBA32, false);
            RenderTexture old = RenderTexture.active;
            var rt = RenderTexture.GetTemporary(sprite.texture.width, sprite.texture.height, 0,
                RenderTextureFormat.ARGB32);
            Color32[] source;
            try
            {
                Graphics.Blit(sprite.texture, rt);
                RenderTexture.active = rt;
                readable.ReadPixels(crop, 0, 0, false);
                readable.Apply();
                source = readable.GetPixels32();
            }
            finally
            {
                RenderTexture.active = old;
                RenderTexture.ReleaseTemporary(rt);
                Destroy(readable);
            }
            int p = ChiefMapOutlinePadding, width = w+2*p, height = h+2*p;
            var pixels = new Color32[width*height];
            // Circular dilation follows the actual PNG alpha, including its handwritten place name.
            for (int y=0; y<h; y++) for (int x=0; x<w; x++)
            {
                if (source[y*w+x].a < 40) continue;
                for (int dy=-p; dy<=p; dy++) for (int dx=-p; dx<=p; dx++)
                {
                    float distance = Mathf.Sqrt(dx*dx+dy*dy);
                    if (distance > p) continue;
                    byte alpha = (byte)Mathf.RoundToInt(255 * Mathf.Clamp01((p-distance)/4f));
                    int i=(y+p+dy)*width+x+p+dx;
                    if (alpha>pixels[i].a) pixels[i]=new Color32(255,224,36,alpha);
                }
            }
            // Keep the highlight outside the silhouette; the original sprite supplies the interior.
            for (int y=0; y<h; y++) for (int x=0; x<w; x++)
                if (source[y*w+x].a >= 40) pixels[(y+p)*width+x+p]=new Color32(255,224,36,0);
            cached = new Texture2D(width,height,TextureFormat.RGBA32,false)
            { name="Visit Place Alpha Outline", filterMode=FilterMode.Bilinear, wrapMode=TextureWrapMode.Clamp };
            cached.SetPixels32(pixels); cached.Apply(false,true);
            chiefMapOutlines.Add(sprite,cached);
            presentationTextures.Add(cached);
            return cached;
        }
    }
}
