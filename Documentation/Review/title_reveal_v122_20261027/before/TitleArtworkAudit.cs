#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.UI;

namespace UDT3.EditorTools
{
    /// <summary>Imported title asset and real UI state checks in a disposable preview scene.</summary>
    public static class TitleArtworkAudit
    {
        const string ArtworkPath="Assets/_UDT3/Art/Title/title-logo-v122.png";
        const string ScenePath="Assets/_UDT3/Scenes/GameFlow/01_Title.unity";
        const string ReceiptPath="D:/unity/project/UDT3/Review/dialogue_log_title_v122_20261027/title_artwork_audit.json";
        static int checks;
        [Serializable] sealed class Receipt { public string status,failure;public int assertions;public bool previewSceneOnly=true,defaultSavesTouched=false; }
        static void Check(bool condition,string message){checks++;if(!condition)throw new InvalidOperationException(message);}
        static Text Label(string name,Transform parent,Vector3 scale)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Text));
            obj.transform.SetParent(parent,false);obj.transform.localScale=scale;return obj.GetComponent<Text>();
        }
        public static void Execute()
        {
            string project=Path.GetFullPath(Application.dataPath).Replace('\\','/');
            if(!Application.isBatchMode || Application.isPlaying ||
                !(project.Equals("D:/Temp/UDT3TrustQuestAudit_20261020/Assets",StringComparison.OrdinalIgnoreCase)||
                  project.Equals("D:/CodexData/temp/UDT3-Sites-Web-20261019/Project/Assets",StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Title artwork checks require an owned isolated batch Editor.");
            checks=0;Scene preview=default(Scene);var receipt=new Receipt();
            try
            {
                var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ArtworkPath);
                Check(sprite!=null,"Title artwork is not imported as a Sprite.");
                var importer=AssetImporter.GetAtPath(ArtworkPath) as TextureImporter;
                Check(importer!=null && importer.textureType==TextureImporterType.Sprite && importer.spriteImportMode==SpriteImportMode.Single,"Title artwork must be a single Sprite.");
                Check(importer.maxTextureSize==4096 && !importer.mipmapEnabled && importer.alphaIsTransparency,"Title alpha/mipmap/size import policy changed.");
                Check(sprite.rect.width==2098 && sprite.rect.height==749,"Title artwork was cropped or resized unexpectedly.");
                Check(AssetDatabase.GetDependencies(ScenePath,true).Contains(ArtworkPath),"The real title scene does not depend on the new title artwork.");
                var authored=EditorSceneManager.OpenPreviewScene(ScenePath);
                try
                {
                    var bound=authored.GetRootGameObjects().SelectMany(node=>node.GetComponentsInChildren<TitleTextEntrance>(true)).Single();
                    Check(bound.titleArtwork==sprite,"The actual title scene Sprite reference does not resolve.");
                    Check(bound.artworkSize==new Vector2(960,343) && bound.artworkOffset==new Vector2(0,-300),"The actual scene lost the logo geometry defaults.");
                }
                finally {EditorSceneManager.ClosePreviewScene(authored);}
                Check(TitleTextEntrance.EffectDuration==4 && TitleTextEntrance.MenuRevealDelay==2,"Existing title/menu timing changed.");
                for(int beat=0;beat<=4;beat++)Check(Mathf.Approximately(TitleTextEntrance.HeartbeatScale(beat),beat*.25f),"Existing heartbeat milestones changed.");

                preview=EditorSceneManager.NewPreviewScene();
                var root=new GameObject("Title artwork audit",typeof(RectTransform));SceneManager.MoveGameObjectToScene(root,preview);
                var title=root.AddComponent<TitleTextEntrance>();
                title.expeditionTitle=Label("Subtitle",root.transform,Vector3.one*1.2f);
                title.gameTitle=Label("Main title",root.transform,Vector3.one*.8f);
                title.titleArtwork=sprite;title.ShowImmediately();
                var image=root.GetComponentsInChildren<Image>(true).Single();
                Check(image.enabled && image.sprite==sprite && image.preserveAspect && !image.raycastTarget,"Logo did not become the sole visible, noninteractive title graphic.");
                Check(!title.expeditionTitle.enabled && !title.gameTitle.enabled,"Old title text overlaps artwork.");
                Check(image.rectTransform.sizeDelta==new Vector2(960,343) && image.rectTransform.anchoredPosition==new Vector2(0,-300),"Logo geometry changed.");
                Check(image.rectTransform.anchorMin==new Vector2(.5f,1) && image.rectTransform.anchorMax==new Vector2(.5f,1),"Logo is not anchored to upper center.");
                Check(title.IsFinished && image.rectTransform.localScale==Vector3.one,"Seamless title entry did not show full-scale artwork.");
                title.ShowImmediately();
                Check(root.GetComponentsInChildren<Image>(true).Length==1,"Repeated title preparation duplicates artwork.");
                title.PrepareForPlan(false);
                Check(!image.enabled && !title.IsFinished,"Title is visible before entrance begins.");
                title.PrepareForPlan(true);
                Check(image.enabled && title.IsFinished,"Seamless title preparation did not restore artwork.");
                var effect=title.PlayText();
                Check(effect.MoveNext() && image.enabled && image.rectTransform.localScale==Vector3.zero && !title.IsFinished,"Artwork entrance does not begin at zero scale.");
                (effect as IDisposable)?.Dispose();title.ShowImmediately();
                Check(image.rectTransform.localScale==Vector3.one,"Title cannot restore full scale after its effect.");
                title.titleArtwork=null;title.ShowImmediately();
                Check(!image.enabled && title.expeditionTitle.enabled && title.gameTitle.enabled,"Missing artwork did not restore the existing text fallback.");
                Check(title.expeditionTitle.text==title.expeditionText && title.gameTitle.text==title.gameText,"Fallback title text was changed.");
                Check(title.expeditionTitle.rectTransform.localScale==Vector3.one*1.2f && title.gameTitle.rectTransform.localScale==Vector3.one*.8f,"Fallback title lost its authored scales.");
                title.titleArtwork=sprite;title.ShowImmediately();
                Check(image.enabled && root.GetComponentsInChildren<Image>(true).Length==1,"Returning to artwork duplicates or hides the logo.");
                var optional=new GameObject("Optional text references",typeof(RectTransform));SceneManager.MoveGameObjectToScene(optional,preview);
                var optionalTitle=optional.AddComponent<TitleTextEntrance>();optionalTitle.PrepareForPlan(false);optionalTitle.ShowImmediately();
                optionalTitle.titleArtwork=sprite;optionalTitle.ShowImmediately();
                Check(optional.GetComponentsInChildren<Image>(true).Single().enabled,"Artwork requires obsolete Text references.");
                receipt.status="PASS";receipt.assertions=checks;
                Debug.Log("[UDT3] TITLE ARTWORK AUDIT PASS | assertions="+checks);
            }
            catch(Exception error){receipt.status="FAIL";receipt.failure=error.ToString();receipt.assertions=checks;throw;}
            finally
            {
                if(preview.IsValid())EditorSceneManager.ClosePreviewScene(preview);
                Directory.CreateDirectory(Path.GetDirectoryName(ReceiptPath));File.WriteAllText(ReceiptPath,JsonUtility.ToJson(receipt,true));
            }
        }
    }
}
#endif
