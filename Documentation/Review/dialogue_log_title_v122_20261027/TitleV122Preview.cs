#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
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
    /// Static offscreen preview of the actual title scene in the owned Windows clone.
    /// Does not enter Play mode or call game initialization, FlowSession, save or PlayerPrefs APIs.
    /// </summary>
    public static class TitleV122Preview
    {
        const string Clone="D:/Temp/UDT3TrustQuestAudit_20261020";
        const string TitleScene="Assets/_UDT3/Scenes/GameFlow/01_Title.unity";
        const string Artwork="Assets/_UDT3/Art/Title/title-logo-v122.png";
        const string Output="D:/unity/project/UDT3/Review/dialogue_log_title_v122_20261027";
        [Serializable] sealed class Receipt
        {
            public string status, failure, screenshot, graphicsDevice;
            public string scope="Static authored scene preview after entrance; not actual gameplay or animation verification.";
            public bool actualSceneAndSprites=true, gameLifecycleInvoked=false, playerOrSaveStateRead=false;
            public bool sourceSceneSaved=false, sourceAssetsSaved=false, sourceSceneUnchanged, artworkUnchanged;
            public int width=1280,height=720,canvases,groupsShown,disabledGameBehaviours,visibleButtons,distinctColorSamples;
            public float logoWidth,logoHeight;
        }

        public static void Execute()
        {
            string project=Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/');
            if(!Application.isBatchMode || !Application.isEditor || Application.isPlaying ||
                EditorApplication.isPlayingOrWillChangePlaymode || !project.Equals(Clone,StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Title static preview is restricted to the owned Windows batch clone.");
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
                // Keep ordinary uGUI rendering/layout; prevent the authored game scripts from running.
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
                if(view.titlePanel==null || effect.titleArtwork==null)throw new InvalidOperationException("Actual title panel/artwork reference is missing.");
                view.titlePanel.SetActive(true);
                if(view.continuePanel!=null)view.continuePanel.SetActive(false);
                var canvases=roots.SelectMany(node=>node.GetComponentsInChildren<Canvas>(true)).ToArray();
                result.canvases=canvases.Length;
                if(canvases.Length!=1)throw new InvalidOperationException("Static preview expects the single authored title UI canvas.");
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
                // TitleScreenView normally enables this one authored button during initialization.
                // Set the final visual state explicitly without invoking that initialization or its listeners.
                foreach(var button in view.titlePanel.GetComponentsInChildren<Button>(true))
                    if(button.name=="Quit")
                    {button.interactable=true;var label=button.GetComponentInChildren<Text>();if(label!=null)label.color=GameGuiTheme.Ink;}
                effect.ShowImmediately();
                var logo=effect.GetComponentsInChildren<Image>(true).Single(image=>image.sprite==effect.titleArtwork);
                result.logoWidth=logo.rectTransform.rect.width;result.logoHeight=logo.rectTransform.rect.height;
                result.visibleButtons=view.titlePanel.GetComponentsInChildren<Button>(false).Length;
                foreach(var root in roots)foreach(var child in root.GetComponentsInChildren<Transform>(true))child.gameObject.layer=30;
                cameraRoot=new GameObject("Owned static title capture",typeof(Camera));
                cameraRoot.hideFlags=HideFlags.HideAndDontSave;SceneManager.MoveGameObjectToScene(cameraRoot,scene);
                var camera=cameraRoot.GetComponent<Camera>();camera.enabled=false;
                camera.orthographic=true;camera.orthographicSize=540;camera.aspect=16f/9;
                camera.transform.position=new Vector3(0,0,-10);camera.transform.rotation=Quaternion.identity;
                camera.nearClipPlane=.1f;camera.farClipPlane=100;camera.cullingMask=1<<30;
                camera.overrideSceneCullingMask=EditorSceneManager.GetSceneCullingMask(scene);
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.06f,.08f,.12f,1);
                target=new RenderTexture(1280,720,24);target.Create();camera.targetTexture=target;
                foreach(var canvas in canvases)
                {
                    canvas.worldCamera=camera;
                    LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvas.transform);
                }
                Canvas.ForceUpdateCanvases();
                foreach(var canvas in canvases)LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvas.transform);
                Canvas.ForceUpdateCanvases();camera.Render();
                RenderTexture.active=target;pixels=new Texture2D(1280,720,TextureFormat.RGBA32,false);
                pixels.ReadPixels(new Rect(0,0,1280,720),0,0);pixels.Apply();
                // Some render pipelines return a clear frame without throwing. Do not label that a successful capture.
                var colors=pixels.GetPixels32();var sampled=new System.Collections.Generic.HashSet<int>();
                for(int y=8;y<720;y+=16)for(int x=8;x<1280;x+=16)
                {var c=colors[y*1280+x];sampled.Add((c.r/8)<<10 | (c.g/8)<<5 | c.b/8);}
                result.distinctColorSamples=sampled.Count;
                if(sampled.Count<32){result.status="SKIPPED_RENDER_UNAVAILABLE_BLANK_FRAME";return;}
                result.screenshot=Path.Combine(Output,"title-menu-preview.png");
                File.WriteAllBytes(result.screenshot,pixels.EncodeToPNG());
                result.status="CAPTURED_STATIC_TITLE_PREVIEW";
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
                {result.status="FAIL_SOURCE_CHANGED";result.failure="Static preview changed a protected source file.";}
                File.WriteAllText(Path.Combine(Output,"title-menu-preview-receipt.json"),JsonUtility.ToJson(result,true));
                Debug.Log("[UDT3] STATIC TITLE PREVIEW | "+result.status);
            }
        }
        static string Digest(string filename)
        {using(var sha=SHA256.Create())using(var stream=File.OpenRead(filename))return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
    }
}
#endif
