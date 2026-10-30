using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI {
 /// <summary>Approved five-color base UI. Semantic alerts, relationship gauges and card axes retain their own colors.</summary>
 public static class GameUiPalette {
  public static readonly Color Black=new Color32(0,0,0,255);
  public static readonly Color White=new Color32(255,255,255,255);
  public static readonly Color Blue=new Color32(16,152,247,255);
  public static readonly Color Cream=new Color32(255,245,213,255);
  public static readonly Color Navy=new Color32(25,42,81,255);
  public static Color Alpha(Color color,float alpha){color.a=alpha;return color;}
  // Only explicit UI roots are passed here. Backgrounds, portraits, badges and semantic gauges are not recolored.
  public static void Controls(Transform root){
   if(root==null)return;
   foreach(var button in root.GetComponentsInChildren<Button>(true)){
    if(button.targetGraphic!=null)button.targetGraphic.color=Cream;
    var c=button.colors;c.normalColor=White;c.highlightedColor=Alpha(Blue,.85f);c.pressedColor=Blue;c.selectedColor=White;c.disabledColor=Alpha(White,.45f);button.colors=c;
    foreach(var label in button.GetComponentsInChildren<Text>(true))label.color=Navy;
   }
  }
  public static void Surface(GameObject panel){if(panel==null)return;var image=panel.GetComponent<Image>();if(image!=null&&image.color.a>0)image.color=White;Controls(panel.transform);}
 }
}
