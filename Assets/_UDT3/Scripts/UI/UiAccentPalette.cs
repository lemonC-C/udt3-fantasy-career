using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI {
 public static class UiAccentPalette {
  public static Color Replace(Color c){var rgb=new Vector3(c.r,c.g,c.b);
   foreach(var old in new[]{new Vector3(79/255f,117/255f,92/255f),new Vector3(79/255f,116/255f,93/255f),new Vector3(69/255f,105/255f,83/255f),new Vector3(.24f,.43f,.39f)})
    if(Vector3.Distance(rgb,old)<.025f)return GameUiPalette.Alpha(GameUiPalette.Navy,c.a);
   foreach(var old in new[]{new Vector3(223/255f,235/255f,219/255f),new Vector3(222/255f,233/255f,218/255f)})
    if(Vector3.Distance(rgb,old)<.025f)return GameUiPalette.Alpha(GameUiPalette.Blue,c.a);
   return c;
  }
  public static bool IsDarkAccent(Color c)=>c.r<.24f&&c.b>c.r*1.5f&&c.b>c.g*1.35f&&c.b>.2f;
  public static Color TextOn(Texture2D texture,Color fallback){if(texture!=null&&texture.isReadable&&IsDarkAccent(texture.GetPixel(texture.width/2,texture.height/2)))return Color.white;return fallback;}
  public static void Apply(Transform root){foreach(var g in root.GetComponentsInChildren<Graphic>(true))g.color=Replace(g.color);}
  public static Rect HeaderMenuRect(Vector2 size){var menu=Object.FindAnyObjectByType<LifeMenuView>();float side=menu!=null?menu.headerBoxSize:54;Vector2 pad=menu!=null?menu.headerPadding:new Vector2(20,15);return new Rect(size.x-pad.x-side,pad.y,side,side);}
 }
}
