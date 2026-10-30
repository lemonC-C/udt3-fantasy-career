using UnityEngine;
using UDT3.Core;
using UDT3.UI;
namespace UDT3.DebugTools {
    public sealed partial class MemoryCombatPlayTest {
        private float boostElapsed=-1;
        private int boostCardIndex=-1;
        private const float BoostCardFadeIn=.12f,BoostCardHold=1,BoostCardFadeOut=.18f,BoostNumberFlashSeconds=.45f;
        private float BoostCardFadeStart=>BoostCardFadeIn+BoostCardHold;
        private float BoostNumbersStart=>BoostCardFadeStart+BoostCardFadeOut;
        private Texture2D cardNeonTexture,boostSparkle;
        public float CombatBoostElapsed=>boostElapsed;
        private void StartBoostPresentation(int index){boostCardIndex=index;boostElapsed=0;ResetPointer();}
        private void DrawCardNeon(Rect rect){
            if(cardNeonTexture==null){
                cardNeonTexture=new Texture2D(160,240,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};
                var pixels=new Color[160*240];
                for(int y=0;y<240;y++)for(int x=0;x<160;x++){
                    Vector2 q=new Vector2(Mathf.Abs(x+.5f-80)-61,Mathf.Abs(y+.5f-120)-93);
                    float d=new Vector2(Mathf.Max(0,q.x),Mathf.Max(0,q.y)).magnitude+Mathf.Min(Mathf.Max(q.x,q.y),0)-3;
                    float alpha=d<0?Mathf.Clamp01(d+2):Mathf.Exp(-d*d/55)*.95f;
                    pixels[y*160+x]=new Color(1,1,1,alpha);
                }
                cardNeonTexture.SetPixels(pixels);cardNeonTexture.Apply();textures.Add(cardNeonTexture);
            }
            SceneUiDrawing.DrawTexture(new Rect(rect.x-rect.width*.125f,rect.y-rect.height*.125f,rect.width*1.25f,rect.height*1.25f),cardNeonTexture);
        }
        private int DisplayedBoostValue(CombatAxis axis)=>boostElapsed>=0 && boostElapsed<BoostNumbersStart?session.BaseValues.Get(axis):ReviewResponseValue(axis);
        private void DrawBoostPresentation(){
            if(boostElapsed<0 || boostCardIndex<0 || boostElapsed>=BoostNumbersStart)return;
            float alpha=Ease(Progress(boostElapsed,BoostCardFadeIn))*(1-Ease(Progress(boostElapsed-BoostCardFadeStart,BoostCardFadeOut)));
            float width=210*Mathf.Lerp(.94f,1,Ease(Progress(boostElapsed,BoostCardFadeIn)));
            var rect=new Rect((size.x-width)/2,(size.y-width*1.5f)/2,width,width*1.5f);
            using(Visual(alpha)){
                DrawCardNeon(rect);
                var card=presentationCards[boostCardIndex];
                if(SceneUiRenderer.Current!=null){using(SceneUiRenderer.Current.PanelScope(rect,MemorySurface(card,false,true),"BoostCenterCard"))DrawMemoryCardFace(rect,card,false);}
                else {SceneUiDrawing.Box(rect,GUIContent.none,MemorySurface(card,false,true));DrawMemoryCardFace(rect,card,false);}
            }
        }
        private void DrawBoostAxisCaption(Rect rect,CombatAxis axis){
            var nameStyle=new GUIStyle(section){fontSize=18};
            string name=AxisName(axis);float nameWidth=nameStyle.CalcSize(new GUIContent(name)).x+7;
            FitLabel(new Rect(rect.x+14,rect.y+7,nameWidth,23),name,nameStyle);
            float pulse=0;
            if(boostElapsed>=BoostNumbersStart && pendingBoost>=0 && presentationCards[pendingBoost].Values.Get(axis)>0){
                float t=Progress(boostElapsed-BoostNumbersStart,BoostNumberFlashSeconds);
                pulse=Mathf.Sin(t*Mathf.PI)*(.4f+.6f*Mathf.Abs(Mathf.Sin(t*Mathf.PI*4)));
            }
            var number=new Rect(rect.x+14+nameWidth,rect.y+5,Mathf.Max(30,rect.width-nameWidth-28),27);
            var style=new GUIStyle(section){fontSize=Mathf.RoundToInt(18+4*pulse),normal={textColor=Color.Lerp(section.normal.textColor,new Color(1,.74f,.05f),pulse)}};
            FitLabel(number,DisplayedBoostValue(axis).ToString(),style);
            if(pulse>.05f){
                if(boostSparkle==null){boostSparkle=new Texture2D(24,24,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};var pixels=new Color[576];for(int y=0;y<24;y++)for(int x=0;x<24;x++){float d=Mathf.Abs(x-11.5f)+Mathf.Abs(y-11.5f);pixels[y*24+x]=new Color(1,1,1,Mathf.Clamp01((12-d)/2));}boostSparkle.SetPixels(pixels);boostSparkle.Apply();textures.Add(boostSparkle);}
                var before=GUI.color;GUI.color*=new Color(1,.81f,.18f,pulse);
                SceneUiDrawing.DrawTexture(new Rect(number.x-5,number.y-1,7,7),boostSparkle);
                SceneUiDrawing.DrawTexture(new Rect(number.x+20,number.y+18,6,6),boostSparkle);GUI.color=before;
            }
        }
    }
}
