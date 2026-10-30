using System.Runtime.CompilerServices;
using UnityEngine;
namespace UDT3.UI
{
    public static class SceneUiDrawing
    {
        public static void DrawTexture(Rect r,Texture texture,ScaleMode mode=ScaleMode.StretchToFill,[CallerMemberName]string caller="")
        { if(SceneUiRenderer.Current!=null)SceneUiRenderer.Current.Texture(r,texture,mode,caller); else GUI.DrawTexture(r,texture,mode); }
        public static void DrawTexture(Rect r,Texture texture,ScaleMode mode,bool alphaBlend,[CallerMemberName]string caller="") => DrawTexture(r,texture,mode,caller);
        public static void DrawTexture(Rect r,Texture texture,ScaleMode mode,bool alphaBlend,float aspect,Color color,float border,float radius,[CallerMemberName]string caller="")
        { Color previous=GUI.color; GUI.color=color; DrawTexture(r,texture,mode,caller); GUI.color=previous; }
        public static void DrawSprite(Rect rect,Sprite sprite,ScaleMode mode=ScaleMode.ScaleToFit,[CallerMemberName]string caller="")
        {
            if(sprite==null)return;
            if(SceneUiRenderer.Current!=null) { SceneUiRenderer.Current.DrawSprite(rect,sprite,mode,caller); return; }
            Rect region=sprite.textureRect;float aspect=region.width/region.height;
            if(mode==ScaleMode.ScaleToFit)
            {
                if(rect.width/rect.height>aspect) { float width=rect.height*aspect;rect.x+=(rect.width-width)*.5f;rect.width=width; }
                else {float height=rect.width/aspect;rect.y+=(rect.height-height)*.5f;rect.height=height;}
            }
            else if(mode==ScaleMode.ScaleAndCrop)
            {
                float target=rect.width/rect.height;
                if(target>aspect) {float height=region.width/target;region.y+=(region.height-height)*.5f;region.height=height;}
                else {float width=region.height*target;region.x+=(region.width-width)*.5f;region.width=width;}
            }
            GUI.DrawTextureWithTexCoords(rect,sprite.texture,new Rect(region.x/sprite.texture.width,region.y/sprite.texture.height,region.width/sprite.texture.width,region.height/sprite.texture.height));
        }
        public static void Label(Rect r,string text,GUIStyle style=null,[CallerMemberName]string caller="")
        { if(SceneUiRenderer.Current!=null)SceneUiRenderer.Current.Label(r,text,style ?? GUI.skin.label,caller); else GUI.Label(r,text,style ?? GUI.skin.label); }
        public static void Label(Rect r,GUIContent text,GUIStyle style,[CallerMemberName]string caller="") => Label(r,text.text,style,caller);
        public static void Box(Rect r,GUIContent text,GUIStyle style,[CallerMemberName]string caller="")
        { if(SceneUiRenderer.Current!=null) { SceneUiRenderer.Current.Box(r,style,caller); if(!string.IsNullOrEmpty(text.text))SceneUiRenderer.Current.Label(r,text.text,style,caller); } else GUI.Box(r,text,style); }
        public static void Box(Rect r,string text,[CallerMemberName]string caller="") => Box(r,new GUIContent(text),GUI.skin.box,caller);
        public static bool Button(Rect r,string text,[CallerMemberName]string caller="")
        { return SceneUiRenderer.Current!=null ? SceneUiRenderer.Current.Button(r,text,GUI.skin.button,caller) : DialogueAdvanceAudio.Click(GUI.Button(r,text)); }
    }
}
