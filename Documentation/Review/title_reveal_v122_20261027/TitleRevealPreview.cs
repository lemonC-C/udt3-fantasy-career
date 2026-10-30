#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>
    /// Static samples of the actual title reveal renderer in the owned Windows clone.
    /// No PlayMode, game initialization, save, PlayerPrefs, asset edit or image postprocessing.
    /// </summary>
    public static class TitleRevealPreview
    {
        const string Clone="D:/Temp/UDT3TrustQuestAudit_20261020";
        const string TitleScene="Assets/_UDT3/Scenes/GameFlow/01_Title.unity";
        const string Artwork="Assets/_UDT3/Art/Title/title-logo-v122.png";
        const string Output="D:/unity/project/UDT3/Review/title_reveal_v122_20261027";
        [Serializable] sealed class Frame
        {
            public float progress, nominalRevealSeconds, fill, opacity;
            public string screenshot, status;
            public int distinctColorSamples, enabledSparkleGraphics;
            public Vector3 logoScale;
            public float logoWidth,logoHeight;
        }
        [Serializable] sealed class Receipt
        {
            public string status,failure,graphicsDevice;
            public string scope="Static authored-scene samples using the same runtime ApplyRevealProgress renderer; not a realtime animation or gameplay test.";
            public string menuScope="Menu buttons are held invisible in all reveal samples; the runtime menu fade starts when the two-second reveal completes.";
            public bool actualSceneAndSprites=true,gameLifecycleInvoked=false,playerOrSaveStateRead=false;
            public bool sourceSceneSaved=false,sourceAssetsSaved=false,sourceSceneUnchanged,artworkUnchanged;
            public int width=1280,height=720,canvases,groupsShown,disabledGameBehaviours;
            public List<Frame> frames=new List<Frame>();
        }

        public static void Execute()
        {
            string project=Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/');
            if(!Application.isBatchMode || !Application.isEditor || Application.isPlaying ||
                EditorApplication.isPlayingOrWillChangePlaymode || !project.Equals(Clone,StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Title reveal preview is restricted to the owned Windows batch clone.");
            Directory.CreateDirectory(Output);
            var result=new Receipt {status="RUNNING",graphicsDevice=SystemInfo.graphicsDeviceType.ToString()};
            string sceneFile=Path.Combine(project,TitleScene),artworkFile=Path.Combine(project,Artwork);
            string sceneBefore=Digest(sceneFile),artworkBefore=Digest(artworkFile);
            Scene scene=default(Scene);GameObject cameraRoot=null;RenderTexture target=null;Texture2D pixels=null;
            var previous=RenderTexture.active;
            try
            {
                if(SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null)
                {result.status="SKIPPED_NO_GRAPHICS_DEVICE";return;}
                scene=EditorSceneManager.OpenPreviewScene(TitleScene);
                var roots=scene.GetRootGameObjects();
                foreach(var root in roots)
                {
                    foreach(var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
                        if(behaviour.GetType().Namespace!=null && behaviour.GetType().Namespace.StartsWith("UDT3",StringComparison.Ordinal))
                        {behaviour.enabled=false;result.disabledGameBehaviours++;}
                    foreach(var authoredCamera in root.GetComponentsInChildren<Camera>(true))authoredCamera.enabled=false;
                    foreach(var audio in root.GetComponentsInChildren<AudioSource>(true))audio.enabled=false;
                    foreach(var listener in root.GetComponentsInChildren<AudioListener>(true))listener.enabled=false;
                    foreach(var events in root.GetComponentsInChildren<UnityEngine.EventSystems.EventSystem>(true))events.enabled=false;
                }
                var view=roots.SelectMany(node=>node.GetComponentsInChildren<TitleScreenView>(true)).Single();
                var effect=roots.SelectMany(node=>node.GetComponentsInChildren<TitleTextEntrance>(true)).Single();
                var apply=typeof(TitleTextEntrance).GetMethod("ApplyRevealProgress",BindingFlags.Instance|BindingFlags.NonPublic,
                    null,new[]{typeof(float)},null);
                if(view.titlePanel==null || effect.titleArtwork==null || apply==null)
                    throw new InvalidOperationException("Actual title panel/artwork or reveal renderer is missing.");
                view.titlePanel.SetActive(true);if(view.continuePanel!=null)view.continuePanel.SetActive(false);
                var canvases=roots.SelectMany(node=>node.GetComponentsInChildren<Canvas>(true)).ToArray();
                result.canvases=canvases.Length;
                if(canvases.Length!=1)throw new InvalidOperationException("Reveal preview expects the single authored title UI canvas.");
                foreach(var canvas in canvases)
                {
                    canvas.enabled=true;canvas.gameObject.SetActive(true);canvas.renderMode=RenderMode.WorldSpace;
                    var scaler=canvas.GetComponent<CanvasScaler>();if(scaler!=null)scaler.enabled=false;
                    var rect=(RectTransform)canvas.transform;
                    rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.pivot=new Vector2(.5f,.5f);
                    rect.sizeDelta=new Vector2(1920,1080);rect.position=Vector3.zero;
                    rect.rotation=Quaternion.identity;rect.localScale=Vector3.one;
                    foreach(var group in canvas.GetComponentsInChildren<CanvasGroup>(true))
                    {group.alpha=1;group.interactable=false;group.blocksRaycasts=false;result.groupsShown++;}
                }
                // Use the authored runtime UI grouping, without initializing the game/session.
                // The menu starts its fade at the reveal end, so these reveal samples hold it hidden.
                view.PrepareMenuTransitionUi();
                var menuRoot=view.titlePanel.transform.Find("Title Menu · 버튼");
                if(menuRoot==null)throw new InvalidOperationException("Actual title menu group was not prepared.");
                var menuGroup=menuRoot.GetComponent<CanvasGroup>();
                if(menuGroup==null)throw new InvalidOperationException("Actual title menu CanvasGroup is missing.");
                menuGroup.alpha=0;menuGroup.interactable=menuGroup.blocksRaycasts=false;
                effect.ShowImmediately();
                var logo=effect.GetComponentsInChildren<Image>(true).Single(image=>image.sprite==effect.titleArtwork);
                foreach(var root in roots)foreach(var child in root.GetComponentsInChildren<Transform>(true))child.gameObject.layer=30;
                cameraRoot=new GameObject("Owned static title reveal capture",typeof(Camera));
                cameraRoot.hideFlags=HideFlags.HideAndDontSave;SceneManager.MoveGameObjectToScene(cameraRoot,scene);
                var camera=cameraRoot.GetComponent<Camera>();camera.enabled=false;
                camera.orthographic=true;camera.orthographicSize=540;camera.aspect=16f/9;
                camera.transform.position=new Vector3(0,0,-10);camera.transform.rotation=Quaternion.identity;
                camera.nearClipPlane=.1f;camera.farClipPlane=100;camera.cullingMask=1<<30;
                camera.overrideSceneCullingMask=EditorSceneManager.GetSceneCullingMask(scene);
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.06f,.08f,.12f,1);
                target=new RenderTexture(1280,720,24);target.Create();camera.targetTexture=target;
                pixels=new Texture2D(1280,720,TextureFormat.RGBA32,false);
                foreach(var canvas in canvases)canvas.worldCamera=camera;
                foreach(float progress in new[]{0f,.25f,.5f,.75f,1f})
                {
                    apply.Invoke(effect,new object[]{progress});
                    foreach(var child in effect.GetComponentsInChildren<Transform>(true))child.gameObject.layer=30;
                    foreach(var canvas in canvases)LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvas.transform);
                    Canvas.ForceUpdateCanvases();camera.Render();
                    RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,1280,720),0,0);pixels.Apply();
                    var colors=pixels.GetPixels32();var sampled=new HashSet<int>();
                    for(int y=8;y<720;y+=16)for(int x=8;x<1280;x+=16)
                    {var c=colors[y*1280+x];sampled.Add((c.r/8)<<10 | (c.g/8)<<5 | c.b/8);}
                    var frame=new Frame {
                        progress=progress,nominalRevealSeconds=progress*TitleTextEntrance.EffectDuration,
                        fill=logo.fillAmount,opacity=logo.color.a,logoScale=logo.rectTransform.localScale,
                        logoWidth=logo.rectTransform.rect.width,logoHeight=logo.rectTransform.rect.height,
                        distinctColorSamples=sampled.Count,
                        enabledSparkleGraphics=effect.GetComponentsInChildren<MaskableGraphic>(true).Count(graphic=>
                            !(graphic is Image) && !(graphic is Text) && graphic.enabled &&
                            graphic.GetType().Namespace=="UDT3.UI")
                    };
                    result.frames.Add(frame);
                    if(sampled.Count<32)
                    {frame.status="SKIPPED_RENDER_UNAVAILABLE_BLANK_FRAME";result.status=frame.status;return;}
                    frame.screenshot=Path.Combine(Output,"title-reveal-"+Mathf.RoundToInt(progress*100).ToString("000")+".png");
                    File.WriteAllBytes(frame.screenshot,pixels.EncodeToPNG());frame.status="CAPTURED_ACTUAL_REVEAL_SAMPLE";
                }
                result.status="CAPTURED_STATIC_REVEAL_SAMPLES";
            }
            catch(Exception exception)
            {result.status="CAPTURE_UNAVAILABLE";result.failure=exception.ToString();}
            finally
            {
                RenderTexture.active=previous;
                if(pixels!=null)UnityEngine.Object.DestroyImmediate(pixels);
                if(cameraRoot!=null)UnityEngine.Object.DestroyImmediate(cameraRoot);
                if(target!=null){target.Release();UnityEngine.Object.DestroyImmediate(target);}
                if(scene.IsValid())EditorSceneManager.ClosePreviewScene(scene);
                result.sourceSceneUnchanged=Digest(sceneFile)==sceneBefore;
                result.artworkUnchanged=Digest(artworkFile)==artworkBefore;
                if(!result.sourceSceneUnchanged || !result.artworkUnchanged)
                {result.status="FAIL_SOURCE_CHANGED";result.failure="Reveal preview changed a protected source file.";}
                File.WriteAllText(Path.Combine(Output,"title-reveal-preview-receipt.json"),JsonUtility.ToJson(result,true));
                Debug.Log("[UDT3] STATIC TITLE REVEAL PREVIEW | "+result.status);
            }
        }
        static string Digest(string filename)
        {using(var sha=SHA256.Create())using(var stream=File.OpenRead(filename))return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
    }
}
#endif
