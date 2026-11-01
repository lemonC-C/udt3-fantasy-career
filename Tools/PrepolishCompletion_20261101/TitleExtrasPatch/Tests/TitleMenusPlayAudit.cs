#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
using UDT3.Runtime;
using UDT3.State;

namespace UDT3.EditorTools
{
    /// <summary>Root-executed GUI audit. All save and preference access is restricted to the disposable audit identity.</summary>
    [InitializeOnLoad] public static class TitleMenusPlayAudit
    {
        const string Key="UDT3.TitleMenusAudit.",Review="D:/unity/project/UDT3/Review/prepolish_completion_20261101";
        static TitleScreenView title;static int stage,checks;static double due;static bool prepared;
        static string output,auditPath,ownedHash,error;static RunState source;static readonly HashSet<string> captures=new HashSet<string>();
        static bool capturePending;static List<string> images=new List<string>();
        static bool Active=>SessionState.GetBool(Key+"Active",false);
        [Serializable] sealed class Report
        {
            public string status,error,scope,imagesFolder;public int assertions,screenshots;
            public bool actualNativeTitleButtons=true,actualRendering=true,emptyAndOwnedAndLockedVerified,saveBytesUnchanged;
            public bool isolatedAuditIdentity=true,ownerDefaultSaveRead=false,auditedPreferencesRestored;
            public bool allOwnedPreviewAndThumbnailArtworkVerified,threeWorldArtworkFallbacksVerified;
            public bool physicalMouseOrEscapeKeyTested=false,ownerPlayAcceptance=false;
            public string[] images;
        }
        static TitleMenusPlayAudit(){if(Active)Attach();}
        public static void Execute()
        {
            string assets=Path.GetFullPath(Application.dataPath).Replace('\\','/');
            if(Application.companyName!="UDT3_AutomatedAudit"||Application.productName!="C02ResponsibilityConfirm"||!assets.StartsWith("D:/Temp/",StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Only the isolated audit identity and checkout may run TitleMenusPlayAudit.");
            if(EditorApplication.isPlayingOrWillChangePlaymode||Active)throw new InvalidOperationException("Edit mode required.");
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)throw new InvalidOperationException("Actual graphics are required.");
            SessionState.SetString(Key+"OldSlot",SessionState.GetString("UDT3.Audit.SaveFileOverride",""));
            SessionState.SetBool(Key+"OldAlpha",GameReleaseProfile.IsFullAlpha);SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,true);
            SessionState.SetBool(Key+"OldPlayOptions",EditorSettings.enterPlayModeOptionsEnabled);EditorSettings.enterPlayModeOptionsEnabled=false;
            SessionState.SetBool(Key+"MusicHadKey",PlayerPrefs.HasKey("UDT3.MusicVolume"));SessionState.SetFloat(Key+"Music",PlayerPrefs.GetFloat("UDT3.MusicVolume",1));
            SessionState.SetBool(Key+"EffectsHadKey",PlayerPrefs.HasKey("UDT3.EffectsVolume"));SessionState.SetFloat(Key+"Effects",PlayerPrefs.GetFloat("UDT3.EffectsVolume",1));
            SessionState.SetString("UDT3.Audit.SaveFileOverride","birthday_integration_audit_title_menus_"+Guid.NewGuid().ToString("N")+".json");
            // Resolve only after the unique audit override is installed; never inspect a default or Owner slot.
            SessionState.SetString(Key+"AuditPath",FlowSceneController.SavePath);
            SessionState.SetString(Key+"Output",Review+"/TitleMenus/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(SessionState.GetString(Key+"Output",""));SessionState.SetFloat(Key+"Deadline",(float)EditorApplication.timeSinceStartup+240);
            SessionState.SetBool(Key+"Active",true);SessionState.SetString(Key+"RuntimeError","");
            EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Title),OpenSceneMode.Single);
            var game=EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));game.position=new Rect(30,30,1280,800);game.Show();game.Focus();
            stage=checks=0;due=0;prepared=false;captures.Clear();capturePending=false;images.Clear();error=null;source=null;ownedHash=null;
            Attach();EditorApplication.EnterPlaymode();
        }
        static void Attach(){EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
        static void Log(string message,string stack,LogType type){if(Active&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))SessionState.SetString(Key+"RuntimeError",message+"\n"+stack);}
        static void Need(bool yes,string message){checks++;if(!yes)throw new InvalidOperationException(message);}
        static void Next(){stage++;prepared=false;due=EditorApplication.timeSinceStartup+.35;}
        static void Tick()
        {
            if(!Active)return;
            try
            {
                Need(EditorApplication.timeSinceStartup<SessionState.GetFloat(Key+"Deadline",0),"Title menu audit timeout at stage "+stage);
                Need(string.IsNullOrEmpty(SessionState.GetString(Key+"RuntimeError","")),SessionState.GetString(Key+"RuntimeError",""));
                EditorApplication.QueuePlayerLoopUpdate();if(!EditorApplication.isPlaying||EditorApplication.timeSinceStartup<due)return;
                var flow=UnityEngine.Object.FindObjectsByType<FlowSceneController>(FindObjectsSortMode.None).FirstOrDefault(x=>x.screen==GameFlowScreen.Title&&x.IsReady);
                if(flow==null||flow.IsUiTransitioning)return;
                title=flow.GetComponentInChildren<TitleScreenView>(true);if(title==null)return;
                output=SessionState.GetString(Key+"Output","");auditPath=SessionState.GetString(Key+"AuditPath","");
                Need(Path.GetFileName(auditPath).StartsWith("birthday_integration_audit_title_menus_",StringComparison.Ordinal),"Wrong save access boundary");
                if(stage==0)
                {
                    if(title.IsMenuTransitioning)return;Need(!File.Exists(auditPath),"The new empty fixture already exists");
                    Need(MenuButton("Gallery").interactable&&MenuButton("Options").interactable,"Full-alpha menus not enabled");
                    MenuButton("Options").onClick.Invoke();Next();return;
                }
                var panel=title.ExtraMenu;
                if(stage==1)
                {
                    if(panel==null||!panel.IsOpen||panel.IsTransitioning)return;
                    if(!prepared)
                    {
                        Need(!panel.IsGallery,"Options opened wrong panel");panel.MusicSlider.value=.37f;panel.EffectsSlider.value=.62f;
                        Need(Mathf.Abs(FlowSession.Get().masterVolume-.37f)<.001f&&Mathf.Abs(FlowSession.Get().effectsVolume-.62f)<.001f,"Existing audio setters not applied");
                        Need(Mathf.Abs(PlayerPrefs.GetFloat("UDT3.MusicVolume")-.37f)<.001f&&Mathf.Abs(PlayerPrefs.GetFloat("UDT3.EffectsVolume")-.62f)<.001f,"Audio preferences not persisted");
                        title.ShowGallery();title.ShowMusicRoom();title.ShowQuitConfirmation();
                        Need(!panel.IsGallery&&!title.IsMusicRoomOpen&&!title.IsQuitConfirmationOpen,"Other title menu bypassed modal guard");
                        VerifySlider(panel.MusicSlider);VerifySlider(panel.EffectsSlider);prepared=true;
                    }
                    if(!Capture("options"))return;
                    CloseButton().onClick.Invoke();Need(!panel.RequestCloseFromEscape(),"Double close accepted during fade");Next();return;
                }
                if(stage==2)
                {if(title.IsExtraMenuOpen)return;Need(!title.IsMenuTransitioning,"Title input not restored after Options");MenuButton("Gallery").onClick.Invoke();Next();return;}
                if(stage==3)
                {
                    if(panel==null||!panel.IsOpen||panel.IsTransitioning)return;
                    Need(panel.IsGallery&&panel.DataStatus=="EMPTY"&&panel.OwnedCount==0&&panel.TotalCount>0&&panel.LockedCount==panel.TotalCount,"Empty profile invented ownership");
                    Need(panel.GetComponentsInChildren<Text>(true).Any(x=>x.name=="저장 안내"&&x.text.Contains("아직 저장된 여정")),"Empty state guide missing");
                    Need(!File.Exists(auditPath),"Read-only empty gallery created a save");
                    if(!Capture("gallery-empty"))return;Need(panel.RequestCloseFromEscape(),"Escape close adapter rejected");Next();return;
                }
                if(stage==4)
                {
                    if(title.IsExtraMenuOpen)return;Need(!title.IsMenuTransitioning,"Title input not restored after Gallery");
                    foreach(string path in Directory.GetFiles(Review,"five-year-final-*.json").OrderBy(x=>x,StringComparer.Ordinal))
                    {if(RunStateJsonSerializer.TryDeserialize(File.ReadAllText(path),out var candidate)&&candidate.MemoryCards.Entries.Count>0){source=candidate;break;}}
                    Need(source!=null,"An actual controlled-run owned-card fixture is required");
                    Need(RunStateFileStore.TrySaveSelectedSnapshot(source,auditPath,out _),"Failed to create isolated owned fixture");ownedHash=Hash(auditPath);
                    MenuButton("Gallery").onClick.Invoke();Next();return;
                }
                if(stage==5)
                {
                    if(panel==null||!panel.IsOpen||panel.IsTransitioning)return;
                    if(!prepared)
                    {
                        Need(panel.DataStatus=="READY"&&panel.OwnedCount==source.MemoryCards.Entries.Count,"Gallery ownership differs from stored receipts");
                        foreach(var memory in source.MemoryCards.Entries)
                        {
                            Need(panel.SelectCard(memory.CardId),"Owned card cannot be selected");
                            Need(panel.DisplayedImprint.Contains("실행 "+memory.Imprint.Execution)&&panel.DisplayedImprint.Contains("통찰 "+memory.Imprint.Insight)&&panel.DisplayedImprint.Contains("연결 "+memory.Imprint.Connection),"First imprint was recomputed");
                            var face=panel.GetComponentsInChildren<Image>(false).SingleOrDefault(x=>x.name=="기억카드 그림");
                            Need(face!=null&&face.sprite!=null&&face.enabled&&face.gameObject.activeInHierarchy,"Owned card preview artwork is absent: "+memory.CardId);
                            var cardButton=panel.GetComponentsInChildren<Button>(true).Single(x=>x.name=="갤러리 카드 "+memory.CardId);
                            var thumb=cardButton.GetComponentsInChildren<Image>(false).SingleOrDefault(x=>x.name=="획득한 카드 그림");
                            Need(thumb!=null&&thumb.sprite!=null&&thumb.enabled&&thumb.gameObject.activeInHierarchy,"Owned thumbnail artwork is absent: "+memory.CardId);
                        }
                        foreach(string world in new[]{"MEM_WORLD_FESTIVAL_FIRST","MEM_WORLD_RETURN_FIRST","MEM_WORLD_TEAM_FIRST"})
                        {
                            Need(MemoryCardLibrary.Artwork(world)!=null,"Missing existing world artwork fallback: "+world);
                            if(panel.OwnedCardIds.Contains(world))
                            {Need(panel.SelectCard(world),"Owned world card not selectable");var first=source.MemoryCards.Find(world).Imprint;
                             Need(panel.DisplayedImprint.Contains("실행 "+first.Execution)&&panel.DisplayedImprint.Contains("통찰 "+first.Insight)&&panel.DisplayedImprint.Contains("연결 "+first.Connection),"World artwork changed first Imprint");}
                        }
                        string selected=panel.SelectedCardId;
                        Need(panel.LockedCount>0&&!panel.SelectCard(panel.LockedCardIds[0])&&panel.SelectedCardId==selected,"Uncollected memory revealed or selected");
                        var lockedButton=panel.GetComponentsInChildren<Button>(true).Single(x=>x.name=="갤러리 카드 "+panel.LockedCardIds[0]);Need(!lockedButton.interactable,"Locked gallery button enabled");
                        string owned=panel.OwnedCardIds[0];panel.GetComponentsInChildren<Button>(true).Single(x=>x.name=="갤러리 카드 "+owned).onClick.Invoke();
                        Need(panel.SelectedCardId==owned,"Native owned-card action did not select the memory");
                        Need(Hash(auditPath)==ownedHash,"Gallery changed saved bytes");prepared=true;
                    }
                    if(!Capture("gallery-owned-and-locked"))return;CloseButton().onClick.Invoke();Next();return;
                }
                if(stage==6)
                {if(title.IsExtraMenuOpen)return;Need(Hash(auditPath)==ownedHash,"Closing Gallery changed saved bytes");MenuButton("Options").onClick.Invoke();Next();return;}
                if(stage==7)
                {
                    if(panel==null||!panel.IsOpen||panel.IsTransitioning)return;
                    Need(Mathf.Abs(panel.MusicSlider.value-.37f)<.001f&&Mathf.Abs(panel.EffectsSlider.value-.62f)<.001f,"Reopened options forgot values");
                    Need(panel.RequestCloseFromEscape(),"Options Escape close adapter");Next();return;
                }
                if(stage==8)
                {
                    if(title.IsExtraMenuOpen||title.IsMenuTransitioning)return;
                    Need(MenuButton("Music").interactable&&MenuButton("Quit").interactable,"Music/Quit behaviour regressed");
                    Need(Hash(auditPath)==ownedHash,"Title return changed saved bytes");if(!Capture("title-menus-enabled"))return;Finish(true,"");
                }
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static Button MenuButton(string name)=>title.titlePanel.GetComponentsInChildren<Button>(true).Single(x=>x.name==name);
        static Button CloseButton()=>title.ExtraMenu.GetComponentsInChildren<Button>(true).Single(x=>x.name=="닫기");
        static void VerifySlider(Slider slider)
        {
            Canvas.ForceUpdateCanvases();var bar=new Vector3[4];var thumb=new Vector3[4];slider.GetComponent<RectTransform>().GetWorldCorners(bar);slider.handleRect.GetWorldCorners(thumb);
            Need(Mathf.Abs((bar[0].y+bar[1].y-thumb[0].y-thumb[1].y)*.5f)<2,"Slider thumb is not centered on its track");
        }
        static bool Capture(string name)
        {if(captures.Contains(name))return true;if(!capturePending){capturePending=true;title.StartCoroutine(CaptureFrame(name));}return false;}
        static IEnumerator CaptureFrame(string name)
        {
            yield return new WaitForEndOfFrame();Canvas.ForceUpdateCanvases();yield return new WaitForEndOfFrame();
            Texture2D texture=null;
            try
            {
                texture=ScreenCapture.CaptureScreenshotAsTexture();var pixels=texture.GetPixels32();var colors=new HashSet<int>();
                for(int i=0;i<pixels.Length;i+=Mathf.Max(1,pixels.Length/3000)){var c=pixels[i];colors.Add((c.r<<16)|(c.g<<8)|c.b);}
                Need(colors.Count>16,"Blank/black screenshot cannot prove rendering: "+name);
                string file=output+"/"+name+".png";File.WriteAllBytes(file,texture.EncodeToPNG());images.Add(file);captures.Add(name);
            }
            catch(Exception e){error=e.ToString();SessionState.SetString(Key+"RuntimeError",error);}
            finally{if(texture!=null)UnityEngine.Object.Destroy(texture);capturePending=false;}
        }
        static string Hash(string path){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","").ToLowerInvariant();}
        static void RestorePreferences()
        {
            var session=FlowSession.Get();session.SetMusicVolume(SessionState.GetFloat(Key+"Music",1));session.SetEffectsVolume(SessionState.GetFloat(Key+"Effects",1));
            if(!SessionState.GetBool(Key+"MusicHadKey",false))PlayerPrefs.DeleteKey("UDT3.MusicVolume");
            if(!SessionState.GetBool(Key+"EffectsHadKey",false))PlayerPrefs.DeleteKey("UDT3.EffectsVolume");PlayerPrefs.Save();
        }
        static void Finish(bool success,string failure)
        {
            Application.logMessageReceived-=Log;EditorApplication.update-=Tick;SessionState.SetBool(Key+"Active",false);
            RestorePreferences();
            bool restored=PlayerPrefs.HasKey("UDT3.MusicVolume")==SessionState.GetBool(Key+"MusicHadKey",false)&&
                PlayerPrefs.HasKey("UDT3.EffectsVolume")==SessionState.GetBool(Key+"EffectsHadKey",false)&&
                Mathf.Abs(PlayerPrefs.GetFloat("UDT3.MusicVolume",1)-SessionState.GetFloat(Key+"Music",1))<.001f&&
                Mathf.Abs(PlayerPrefs.GetFloat("UDT3.EffectsVolume",1)-SessionState.GetFloat(Key+"Effects",1))<.001f;
            success=success&&restored&&captures.Count==4;
            var report=new Report{status=success?"PASS":"FAIL",error=failure,assertions=checks,screenshots=captures.Count,imagesFolder=output,images=images.ToArray(),
                emptyAndOwnedAndLockedVerified=stage>=8,saveBytesUnchanged=ownedHash!=null&&Hash(auditPath)==ownedHash,auditedPreferencesRestored=restored,
                allOwnedPreviewAndThumbnailArtworkVerified=stage>=8,threeWorldArtworkFallbacksVerified=stage>=8,
                scope="Production Title native onClick controls and EndOfFrame GUI captures. An absent unique audit slot supplies EMPTY; an actual controlled480-run checkpoint is copied to that same isolated audit slot for owned/locked/first-Imprint checks. Escape uses the production public adapter; no physical pointer/keyboard or Owner acceptance claim."};
            Directory.CreateDirectory(Review);File.WriteAllText(Review+"/title-menus-ui-audit.json",JsonUtility.ToJson(report,true));
            SessionState.SetString("UDT3.Audit.SaveFileOverride",SessionState.GetString(Key+"OldSlot",""));SessionState.SetBool(GameReleaseProfile.EditorSelectionKey,SessionState.GetBool(Key+"OldAlpha",false));
            EditorSettings.enterPlayModeOptionsEnabled=SessionState.GetBool(Key+"OldPlayOptions",false);
            Debug.Log("TITLE_MENUS_AUDIT "+report.status+" PNG="+report.screenshots+" "+failure);EditorApplication.Exit(success?0:1);
        }
    }
}
#endif
