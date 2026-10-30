#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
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
        const string ReceiptPath="D:/unity/project/UDT3/Review/title_reveal_v122_20261027/title_artwork_audit.json";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static int checks;
        [Serializable] sealed class Receipt { public string status,failure;public int assertions;public bool previewSceneOnly=true,defaultSavesTouched=false;public float duration=2,initialOpacity=.3f; }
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
                    var plan=authored.GetRootGameObjects().SelectMany(node=>node.GetComponentsInChildren<SceneFlowDirector>(true)).Single();
                    var titleStep=plan.entrance.Single(step=>step.effect==SceneFlowDirector.Effect.TitleText);
                    Check(titleStep.textEffect==bound && titleStep.seconds==2 && titleStep.continueWhileTextPlays,"Actual scene must still begin its menu fade two seconds after reveal starts.");
                }
                finally {EditorSceneManager.ClosePreviewScene(authored);}
                Check(TitleTextEntrance.EffectDuration==2 && TitleTextEntrance.MenuRevealDelay==2,"Reveal duration and existing menu delay must both be two seconds.");

                preview=EditorSceneManager.NewPreviewScene();
                var root=new GameObject("Title artwork audit",typeof(RectTransform));SceneManager.MoveGameObjectToScene(root,preview);
                var title=root.AddComponent<TitleTextEntrance>();
                title.expeditionTitle=Label("Subtitle",root.transform,Vector3.one*1.2f);
                title.gameTitle=Label("Main title",root.transform,Vector3.one*.8f);
                title.titleArtwork=sprite;title.ShowImmediately();
                var image=root.GetComponentsInChildren<Image>(true).Single(candidate=>candidate.sprite==sprite);
                Check(image.enabled && image.sprite==sprite && image.preserveAspect && !image.raycastTarget,"Logo did not become the sole visible, noninteractive title graphic.");
                Check(!title.expeditionTitle.enabled && !title.gameTitle.enabled,"Old title text overlaps artwork.");
                Check(image.rectTransform.sizeDelta==new Vector2(960,343) && image.rectTransform.anchoredPosition==new Vector2(0,-300),"Logo geometry changed.");
                Check(image.rectTransform.anchorMin==new Vector2(.5f,1) && image.rectTransform.anchorMax==new Vector2(.5f,1),"Logo is not anchored to upper center.");
                Check(title.IsFinished && image.rectTransform.localScale==Vector3.one,"Seamless title entry did not show full-scale artwork.");
                title.ShowImmediately();
                Check(root.GetComponentsInChildren<Image>(true).Count(candidate=>candidate.sprite==sprite)==1,"Repeated title preparation duplicates artwork.");
                title.PrepareForPlan(false);
                Check(!image.enabled && !title.IsFinished,"Title is visible before entrance begins.");
                title.PrepareForPlan(true);
                Check(image.enabled && title.IsFinished,"Seamless title preparation did not restore artwork.");
                var effect=title.PlayText();
                Check(effect.MoveNext() && image.enabled && image.rectTransform.localScale==Vector3.one && !title.IsFinished,"Artwork reveal must start at authored scale without a heartbeat.");
                Check(image.type==Image.Type.Filled && image.fillMethod==Image.FillMethod.Horizontal && image.fillOrigin==(int)Image.OriginHorizontal.Left,"Artwork is not a left-to-right horizontal reveal.");
                Check(Mathf.Approximately(image.fillAmount,0) && Mathf.Approximately(image.color.a,.3f),"Reveal must start with no visible width and 30 percent opacity.");
                var spark=Read<Graphic>(title,"sparkleGraphic");
                Check(spark!=null && !spark.enabled && !spark.raycastTarget,"Reveal stars must be hidden at the initial edge and must not intercept input.");
                int graphicCount=root.GetComponentsInChildren<Graphic>(true).Length;
                float previousHead=float.NegativeInfinity;
                foreach(float progress in new[]{0f,.25f,.5f,.75f,1f})
                {
                    Apply(title,progress);
                    Check(Mathf.Approximately(image.fillAmount,progress),"Actual image width does not follow reveal progress "+progress);
                    Check(Mathf.Approximately(image.color.a,.3f+.7f*progress),"Actual image opacity does not follow reveal progress "+progress);
                    Check(image.rectTransform.localScale==Vector3.one && image.rectTransform.sizeDelta==new Vector2(960,343) && image.rectTransform.anchoredPosition==new Vector2(0,-300),"Reveal must not move or resize the title at progress "+progress);
                    Check(spark.enabled==(progress>0 && progress<1),"Star visibility does not match the moving reveal interval "+progress);
                    Check(root.GetComponentsInChildren<Graphic>(true).Length==graphicCount,"Sampling reveal progress allocated duplicate UI graphics.");
                    if(progress>0 && progress<1)
                    {
                        float head=(float)spark.GetType().GetProperty("DrawHeadX",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).GetValue(spark);
                        float expected=spark.rectTransform.rect.xMin+spark.rectTransform.rect.width*progress;
                        Check(Mathf.Abs(head-expected)<.01f && head>previousHead,"Star front does not follow the real reveal boundary "+progress);
                        CheckStarMesh(spark,head);
                        previousHead=head;
                    }
                }
                var oldEffect=effect;
                title.ShowImmediately();
                Check(title.IsFinished && Mathf.Approximately(image.fillAmount,1) && Mathf.Approximately(image.color.a,1) && !spark.enabled,"Seamless display did not restore full opacity/full width and clear stars.");
                Check(!oldEffect.MoveNext() && Mathf.Approximately(image.fillAmount,1),"An obsolete reveal coroutine overwrote ShowImmediately.");
                (oldEffect as IDisposable)?.Dispose();
                var first=title.PlayText();Check(first.MoveNext(),"First reveal did not begin.");Apply(title,.5f);
                var second=title.PlayText();Check(second.MoveNext(),"Replacement reveal did not begin.");
                Check(!first.MoveNext() && Mathf.Approximately(image.fillAmount,0),"Restarted reveal was overwritten by a stale coroutine.");
                (first as IDisposable)?.Dispose();
                Apply(title,.5f);title.PrepareForPlan(false);
                Check(!image.enabled && !spark.enabled && !second.MoveNext(),"Hiding a title must cancel reveal and clear its stars.");
                (second as IDisposable)?.Dispose();
                title.ShowImmediately();
                Check(image.rectTransform.localScale==Vector3.one,"Title cannot restore authored scale after its effect.");
                var disabling=title.PlayText();Check(disabling.MoveNext(),"Reveal before disable did not start.");Apply(title,.5f);
                typeof(TitleTextEntrance).GetMethod("OnDisable",Private).Invoke(title,null);
                Check(!spark.enabled && !image.enabled && !disabling.MoveNext(),"Disabling the title did not cancel its effect and clear graphics.");
                (disabling as IDisposable)?.Dispose();title.ShowImmediately();
                var disposing=title.PlayText();Check(disposing.MoveNext(),"Reveal before coroutine disposal did not start.");Apply(title,.5f);
                (disposing as IDisposable)?.Dispose();
                Check(!spark.enabled && !image.enabled,"A disposed current reveal left stars or a partial logo visible.");
                title.ShowImmediately();
                title.titleArtwork=null;title.ShowImmediately();
                Check(!image.enabled && title.expeditionTitle.enabled && title.gameTitle.enabled,"Missing artwork did not restore the existing text fallback.");
                Check(title.expeditionTitle.text==title.expeditionText && title.gameTitle.text==title.gameText,"Fallback title text was changed.");
                Check(title.expeditionTitle.rectTransform.localScale==Vector3.one*1.2f && title.gameTitle.rectTransform.localScale==Vector3.one*.8f,"Fallback title lost its authored scales.");
                var fallbackEffect=title.PlayText();Check(fallbackEffect.MoveNext(),"Fallback reveal did not begin.");Apply(title,.5f);
                var masks=root.GetComponentsInChildren<RectMask2D>(true);
                Check(masks.Length>=2 && title.expeditionTitle.enabled && title.gameTitle.enabled,"Missing artwork must reveal the real fallback Text through masks.");
                var groups=root.GetComponentsInChildren<CanvasGroup>(true);
                Check(groups.Count(group=>Mathf.Abs(group.alpha-.65f)<.001f)>=2,"Fallback Text opacity must follow the same reveal progress.");
                foreach(string field in new[]{"expeditionClip","gameClip"})
                {
                    var clip=Read<object>(title,field);
                    var mask=(RectMask2D)clip.GetType().GetField("mask").GetValue(clip);
                    Check(Mathf.Abs(mask.padding.z-mask.rectTransform.rect.width*.5f)<.01f,"Fallback text mask does not reveal the same half-width: "+field);
                }
                Check(title.expeditionTitle.rectTransform.localScale==Vector3.one*1.2f && title.gameTitle.rectTransform.localScale==Vector3.one*.8f,"Fallback reveal altered authored Text scale.");
                title.ShowImmediately();Check(!fallbackEffect.MoveNext(),"Fallback effect did not cancel for immediate display.");
                (fallbackEffect as IDisposable)?.Dispose();
                title.titleArtwork=sprite;title.ShowImmediately();
                Check(image.enabled && root.GetComponentsInChildren<Image>(true).Count(candidate=>candidate.sprite==sprite)==1 && !spark.enabled,"Returning to artwork duplicates or hides the logo.");
                var optional=new GameObject("Optional text references",typeof(RectTransform));SceneManager.MoveGameObjectToScene(optional,preview);
                var optionalTitle=optional.AddComponent<TitleTextEntrance>();optionalTitle.PrepareForPlan(false);optionalTitle.ShowImmediately();
                optionalTitle.titleArtwork=sprite;optionalTitle.ShowImmediately();
                Check(optional.GetComponentsInChildren<Image>(true).Single(candidate=>candidate.sprite==sprite).enabled,"Artwork requires obsolete Text references.");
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
        static T Read<T>(TitleTextEntrance title,string name)=>(T)typeof(TitleTextEntrance).GetField(name,Private).GetValue(title);
        static void Apply(TitleTextEntrance title,float progress)=>typeof(TitleTextEntrance).GetMethod("ApplyRevealProgress",Private).Invoke(title,new object[]{progress});
        static void CheckStarMesh(Graphic spark,float head)
        {
            using(var mesh=new VertexHelper())
            {
                spark.GetType().GetMethod("OnPopulateMesh",Private,null,new[]{typeof(VertexHelper)},null).Invoke(spark,new object[]{mesh});
                Check(mesh.currentVertCount>0,"Active title sparkle graphic produced no star mesh.");
                Rect bounds=spark.rectTransform.rect;bool visible=false;float min=float.PositiveInfinity,max=float.NegativeInfinity;
                for(int i=0;i<mesh.currentVertCount;i++)
                {
                    var vertex=new UIVertex();mesh.PopulateUIVertex(ref vertex,i);
                    Check(vertex.position.x>=bounds.xMin-.01f && vertex.position.x<=bounds.xMax+.01f && vertex.position.y>=bounds.yMin-.01f && vertex.position.y<=bounds.yMax+.01f,"Star mesh vertex escaped the fixed logo rectangle.");
                    visible|=vertex.color.a>0;min=Mathf.Min(min,vertex.position.x);max=Mathf.Max(max,vertex.position.x);
                }
                Check(visible,"Active title star mesh contains no visible color.");
                Check(max<=head+16 && min>=head-64 && max-min<bounds.width*.25f,"Stars do not remain a small trail around the reveal front.");
            }
        }
    }
}
#endif
