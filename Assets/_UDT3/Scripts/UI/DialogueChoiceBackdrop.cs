using System.Collections;
using UnityEngine;
namespace UDT3.UI {
 public sealed class DialogueChoiceBackdrop:MonoBehaviour {
  const int BlurRadius=2,BlurSamples=BlurRadius*2+1;
  static DialogueChoiceBackdrop instance;Texture2D blurred;double key=-1;bool capturing;int seen=-10;
  static DialogueChoiceBackdrop Get(){if(instance!=null)return instance;var go=new GameObject("선택지 배경 · 흐림");DontDestroyOnLoad(go);return instance=go.AddComponent<DialogueChoiceBackdrop>();}
  public static bool Draw(Vector2 size,double identity){var state=Get();state.seen=Time.frameCount;if(state.key!=identity){state.Clear();state.key=identity;state.capturing=true;state.StartCoroutine(state.Capture(identity));}if(state.capturing)return false;
   var color=GUI.color;GUI.color=Color.white;if(state.blurred!=null)SceneUiDrawing.DrawTexture(new Rect(0,0,size.x,size.y),state.blurred,ScaleMode.StretchToFill,"ChoiceBlurredScene");GUI.color=new Color(0,0,0,.57f);SceneUiDrawing.DrawTexture(new Rect(0,0,size.x,size.y),Texture2D.whiteTexture,ScaleMode.StretchToFill,"ChoiceSceneDim");GUI.color=color;return true;}
  IEnumerator Capture(double expected){yield return new WaitForEndOfFrame();if(key!=expected)yield break;var source=ScreenCapture.CaptureScreenshotAsTexture();if(source!=null){const int w=320,h=180;var fit=GameAspectRatio.Fit(source.width,source.height);var pixels=source.GetPixels32();var data=new Color32[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++){int sx=Mathf.Clamp((int)(fit.x+(x+.5f)*fit.width/w),0,source.width-1),sy=Mathf.Clamp((int)(fit.y+(y+.5f)*fit.height/h),0,source.height-1);data[y*w+x]=pixels[sy*source.width+sx];}Destroy(source);for(int pass=0;pass<2;pass++){var next=new Color32[data.Length];for(int y=0;y<h;y++)for(int x=0;x<w;x++){int r=0,g=0,b=0;for(int d=-BlurRadius;d<=BlurRadius;d++){var c=data[y*w+Mathf.Clamp(x+d,0,w-1)];r+=c.r;g+=c.g;b+=c.b;}next[y*w+x]=new Color32((byte)(r/BlurSamples),(byte)(g/BlurSamples),(byte)(b/BlurSamples),255);}data=new Color32[next.Length];for(int y=0;y<h;y++)for(int x=0;x<w;x++){int r=0,g=0,b=0;for(int d=-BlurRadius;d<=BlurRadius;d++){var c=next[Mathf.Clamp(y+d,0,h-1)*w+x];r+=c.r;g+=c.g;b+=c.b;}data[y*w+x]=new Color32((byte)(r/BlurSamples),(byte)(g/BlurSamples),(byte)(b/BlurSamples),255);}}
    blurred=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,name="선택지 배경 흐림"};blurred.SetPixels32(data);blurred.Apply();}capturing=false;}
  void LateUpdate(){if(Time.frameCount-seen>2&&key>=0)Clear();}
  void Clear(){StopAllCoroutines();if(blurred!=null)Destroy(blurred);blurred=null;capturing=false;key=-1;}
  void OnDestroy(){Clear();if(instance==this)instance=null;}
 }
}
