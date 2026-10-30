using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UDT3.ExplorationPreview;
using UDT3.State;

namespace UDT3.UI
{
    /// <summary>Input and map output only. The life owner commits every movement and save.</summary>
    public sealed class ManualExplorationMapView : MonoBehaviour
    {
        private ExplorationTilemapPreview rendererView;
        private ExplorationPreviewJoystick joystick;
        private Canvas inputCanvas;
        private Func<int,int,bool> command;
        private double nextStep;
        private bool inputAllowed,alternateAxis;
        private Texture2D padTexture;
        private Sprite padSprite;
        public Texture MapTexture=>rendererView?.EmbeddedTexture;
        public void Configure(GameTypography fonts,Func<int,int,bool> move)
        {
            command=move;rendererView=gameObject.AddComponent<ExplorationTilemapPreview>();rendererView.InitializeEmbedded(fonts);
            var canvasObject=new GameObject("수동 탐방 · 조이스틱",typeof(RectTransform));canvasObject.transform.SetParent(transform,false);
            inputCanvas=canvasObject.AddComponent<Canvas>();inputCanvas.renderMode=RenderMode.ScreenSpaceOverlay;inputCanvas.sortingOrder=11;
            var scaler=canvasObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            padTexture=new Texture2D(64,64,TextureFormat.RGBA32,false);var pixels=new Color[4096];
            for(int y=0;y<64;y++)for(int x=0;x<64;x++)pixels[y*64+x]=new Color(1,1,1,Mathf.Clamp01(31-Vector2.Distance(new Vector2(x,y),new Vector2(31.5f,31.5f))));
            padTexture.SetPixels(pixels);padTexture.Apply();padSprite=Sprite.Create(padTexture,new Rect(0,0,64,64),new Vector2(.5f,.5f),64);
            var pad=new GameObject("이동 조이스틱",typeof(RectTransform));pad.transform.SetParent(canvasObject.transform,false);
            var rect=pad.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=Vector2.zero;rect.anchoredPosition=new Vector2(145,175);rect.sizeDelta=new Vector2(190,190);
            var image=pad.AddComponent<Image>();image.sprite=padSprite;image.color=new Color(1,.98f,.9f,.55f);
            var knob=new GameObject("손잡이",typeof(RectTransform));knob.transform.SetParent(pad.transform,false);var handle=knob.GetComponent<RectTransform>();handle.sizeDelta=new Vector2(66,66);
            var knobImage=knob.AddComponent<Image>();knobImage.sprite=padSprite;knobImage.color=new Color(1,.87f,.48f,.95f);knobImage.raycastTarget=false;
            joystick=pad.AddComponent<ExplorationPreviewJoystick>();joystick.handle=handle;
            GameAspectRatio.ConstrainCanvas(inputCanvas);
        }
        public void Present(ExplorationMapState state,bool allowInput)
        {
            rendererView.SetEmbeddedPose(state.Field,state.TileX,state.TileY);
            inputAllowed=allowInput;inputCanvas.gameObject.SetActive(allowInput);
            if(!allowInput)joystick.ResetInput();
        }
        private void Update()
        {
            if(!inputAllowed||!Application.isFocused){joystick?.ResetInput();nextStep=0;return;}
            var direction=joystick.Direction;var keys=Keyboard.current;
            if(keys!=null)
            {
                direction.x+=(keys.dKey.isPressed||keys.rightArrowKey.isPressed?1:0)-(keys.aKey.isPressed||keys.leftArrowKey.isPressed?1:0);
                direction.y+=(keys.wKey.isPressed||keys.upArrowKey.isPressed?1:0)-(keys.sKey.isPressed||keys.downArrowKey.isPressed?1:0);
            }
            if(direction.sqrMagnitude<.12f){nextStep=0;return;}
            if(Time.realtimeSinceStartupAsDouble<nextStep)return;
            nextStep=Time.realtimeSinceStartupAsDouble+.20;
            int dx=0,dy=0;
            if(Mathf.Abs(direction.x)>Mathf.Abs(direction.y)||Mathf.Approximately(Mathf.Abs(direction.x),Mathf.Abs(direction.y))&&(alternateAxis=!alternateAxis))dx=direction.x>0?1:-1;
            else dy=direction.y>0?1:-1;
            command?.Invoke(dx,dy);
        }
        private void OnDisable(){inputAllowed=false;joystick?.ResetInput();nextStep=0;}
        private void OnDestroy()
        {
            if(Application.isPlaying){if(padSprite!=null)Destroy(padSprite);if(padTexture!=null)Destroy(padTexture);}
            else{if(padSprite!=null)DestroyImmediate(padSprite);if(padTexture!=null)DestroyImmediate(padTexture);}
        }
    }
}
