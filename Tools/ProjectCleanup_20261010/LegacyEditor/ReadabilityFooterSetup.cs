#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class ReadabilityFooterSetup
    {
        public static void Verify()
        {
            RoutineDialogueAudit.RequireIsolated();
            foreach(GameFlowScreen screen in new[]{GameFlowScreen.Title,GameFlowScreen.CharacterCreation,GameFlowScreen.Prologue,GameFlowScreen.Life})
            {
                var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));
                var rows=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowFooterRow>(true)).ToArray();
                if(rows.Length==0)throw new System.InvalidOperationException("Missing footer row: "+screen);
                foreach(var row in rows)
                {
                    if(row.viewport==null)throw new System.InvalidOperationException("Footer viewport missing");
                    var r=(RectTransform)row.transform;r.sizeDelta=row.viewport.rect.size;r.position=row.viewport.TransformPoint(row.viewport.rect.center);
                    foreach(var button in row.GetComponentsInChildren<Button>(true))
                    {
                        var rect=button.GetComponent<RectTransform>();var corner=row.viewport.InverseTransformPoint(rect.TransformPoint(rect.rect.min));
                        if(Mathf.Abs(rect.rect.width-360)>.1f || Mathf.Abs(rect.rect.height-64)>.1f || Mathf.Abs(corner.y-row.viewport.rect.yMin-100)>.1f)throw new System.InvalidOperationException("Footer mismatch: "+screen+" "+button.name);
                    }
                }
            }
            Debug.Log("[UDT3] READABILITY SCENE VERIFY PASS | FourScenes | NativeFooterSizeAndViewportBottom");
        }
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            foreach(GameFlowScreen screen in new[]{GameFlowScreen.Title,GameFlowScreen.CharacterCreation,GameFlowScreen.Prologue,GameFlowScreen.Life})
            {
                var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));
                var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();
                var texts=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Text>(true)).ToArray();
                foreach(var text in texts)
                {
                    if(text.GetComponentInParent<TitleTextEntrance>()!=null)continue;
                    var control=text.GetComponentInParent<SceneUiControl>();
                    if(control!=null){if(new[]{"이번 달 일정","무엇을 해 볼까요?","이번 달의 기록","능력치","아이템","관계도","기억카드"}.Contains(text.text) && control.key.Contains("PageBody/Label")){text.fontSize=36;control.generatedFontSize=36;control.fontSizeOverride=0;}if(control.fontSizeOverride>0 && control.fontSizeOverride<20)control.fontSizeOverride=0; if(text.fontSize<20){text.fontSize=24;control.generatedFontSize=24;} var shadow=text.GetComponent<Shadow>()??text.gameObject.AddComponent<Shadow>();shadow.effectColor=new Color(1,1,1,.55f);shadow.effectDistance=new Vector2(1,-1);continue;}
                    string name=text.name.ToLowerInvariant();
                    text.fontSize=name.Contains("heading")?36:name.Contains("question")||name.Contains("prologue content")?28:name.Contains("validation")||name.Contains("feedback")?20:24;
                    text.resizeTextForBestFit=false;
                }
                if(screen==GameFlowScreen.Title || screen==GameFlowScreen.CharacterCreation)
                {
                    var presentation=flow.GetComponentInChildren<FlowScenePresentation>(true);
                    var old=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Image>(true)).First(x=>x.name.Contains("Readability"));
                    var canvas=presentation.backgroundImage.transform.parent.parent;
                    old.transform.SetParent(canvas,false);
                    // The shade sits above both background representations and below every interactive screen.
                    int backgroundIndex=presentation.backgroundImage.transform.parent.GetSiblingIndex();
                    old.transform.SetSiblingIndex(backgroundIndex+1);
                    var rect=old.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
                    old.color=new Color(.025f,.035f,.06f,.72f);old.raycastTarget=false;
                    if(screen==GameFlowScreen.Title){var entrance=flow.GetComponentInChildren<TitleTextEntrance>(true);entrance.backgroundDim=old;entrance.backgroundWait=1;entrance.dimFadeSeconds=1;}
                }
                if(screen==GameFlowScreen.Title){var slots=flow.GetComponentInChildren<TitleScreenView>(true).slotPanel;slots.heading.color=Color.white;slots.feedback.color=Color.white;for(int i=0;i<slots.slots.Length;i++){var r=slots.slots[i].GetComponent<RectTransform>();r.anchoredPosition=new Vector2(0,175-i*58);r.sizeDelta=new Vector2(780,54);var label=slots.captions[i].rectTransform;label.anchorMin=Vector2.zero;label.anchorMax=Vector2.one;label.offsetMin=label.offsetMax=Vector2.zero;}}
                var footerButtons=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Button>(true)).Where(x=>x.GetComponent<SceneUiControl>()==null && x.GetComponentInChildren<Text>(true)!=null && new[]{"뒤로가기","결정","생활 시작","계속하기"}.Contains(x.GetComponentInChildren<Text>(true).text)).ToArray();
                foreach(var group in footerButtons.GroupBy(x=>x.transform.parent).ToArray())
                {
                    // Continue/resume in the central pause menu is a menu choice, not a footer.
                    var buttons=group.Where(x=>x.GetComponentInParent<LifeMenuView>()==null || x.GetComponentInChildren<Text>(true).text!="계속하기").OrderBy(x=>x.GetComponent<RectTransform>().anchoredPosition.x).ToArray();
                    if(buttons.Length==0)continue;
                    var canvas=buttons[0].GetComponentInParent<Canvas>().transform;
                    // Keep popup visibility controlled by its own panel, using a full-screen footer anchor inside it.
                    var row=new GameObject("Footer · 하단 공통 위치",typeof(RectTransform));row.transform.SetParent(group.Key,false);
                    var rr=row.GetComponent<RectTransform>();rr.anchorMin=rr.anchorMax=rr.pivot=new Vector2(.5f,.5f);rr.sizeDelta=new Vector2(1920,1080);
                    rr.position=canvas.TransformPoint(new Vector3(0,0,0));row.AddComponent<FlowFooterRow>().viewport=(RectTransform)canvas;
                    for(int i=0;i<buttons.Length;i++){GameFooterLayout.Place(buttons[i].GetComponent<RectTransform>(),row.transform,i,buttons.Length);var label=buttons[i].GetComponentInChildren<Text>(true);label.rectTransform.anchorMin=Vector2.zero;label.rectTransform.anchorMax=Vector2.one;label.rectTransform.offsetMin=label.rectTransform.offsetMax=Vector2.zero;label.fontSize=24;}
                }
                foreach(var group in scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SceneUiControl>(true)).Where(x=>x.button!=null && x.key.Contains("BottomButton")).GroupBy(x=>x.group))
                {
                    var controls=group.OrderBy(x=>x.generatedPosition.x).ToArray();
                    for(int i=0;i<controls.Length;i++){var c=controls[i];var r=GameFooterLayout.LogicalRect(1120,630,i,controls.Length);c.generatedPosition=new Vector2(r.x,-r.y)*(1920f/1120f);c.generatedSize=r.size*(1920f/1120f);var rect=c.GetComponent<RectTransform>();rect.anchoredPosition=c.generatedPosition;rect.sizeDelta=c.generatedSize;if(c.label!=null){c.label.fontSize=24;c.generatedFontSize=24;c.fontSizeOverride=0;}}
                }
                foreach(var canvas in flow.GetComponentsInChildren<Canvas>(true)) Debug.Log("CANVAS "+screen+" "+canvas.name+" CHILDREN "+string.Join(" | ",canvas.transform.Cast<Transform>().Select(x=>x.name)));
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            Debug.Log("[UDT3] READABILITY FOOTER SETUP PASS");
        }
    }
}
#endif
