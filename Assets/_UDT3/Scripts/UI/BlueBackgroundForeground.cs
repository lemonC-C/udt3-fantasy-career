using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI {
 [DefaultExecutionOrder(1000)]
 public sealed class BlueBackgroundForeground:MonoBehaviour {
  Graphic background;Sprite cachedSprite;Color sample=Color.white;bool wasBlue;
  readonly Dictionary<Graphic,Color> originals=new Dictionary<Graphic,Color>();
  public static void Attach(GameObject go){if(go.GetComponent<BlueBackgroundForeground>()==null)go.AddComponent<BlueBackgroundForeground>();}
  void LateUpdate(){
   var selectable=GetComponent<Selectable>();background=selectable!=null?selectable.targetGraphic:GetComponent<Graphic>();if(background==null)return;
   var image=background as Image;if(image!=null&&image.sprite!=cachedSprite){cachedSprite=image.sprite;sample=Color.white;if(cachedSprite!=null&&cachedSprite.texture.isReadable){var t=cachedSprite.texture;var rect=cachedSprite.textureRect;sample=t.GetPixel((int)rect.center.x,(int)rect.center.y);}}
   Color effective=background.color*background.canvasRenderer.GetColor()*sample;bool blue=UiAccentPalette.IsDarkAccent(effective);
   foreach(var graphic in GetComponentsInChildren<Graphic>(true)){
    if(graphic==background)continue;
    if(blue){if(!originals.ContainsKey(graphic)||graphic.color!=GameUiPalette.White)originals[graphic]=graphic.color;graphic.color=GameUiPalette.White;}
    else if(wasBlue&&originals.TryGetValue(graphic,out var prior)&&graphic.color==GameUiPalette.White)graphic.color=prior;
   }
   wasBlue=blue;
  }
 }
}
