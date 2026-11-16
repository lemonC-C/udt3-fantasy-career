from pathlib import Path
import re, shutil
root=Path('D:/unity/project/UDT3/UDT3')
out=Path('D:/unity/project/UDT3/Review/festival_input_fix_20261116')
clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
src=(root/'Tools/PrepolishCompletion_20261101/WorldPatch/Tests/PrepolishFullGameUiAudit.cs').read_text(encoding='utf-8-sig')
src=src.replace('PrepolishFullGameUiAudit','FestivalInputRegressionAudit').replace('UDT3.PrepolishFullUi.','UDT3.FestivalInputRegression.')
src=re.sub(r'static readonly string\[\] Cases=\{[^\n]+', 'static readonly string[] Cases={"festival-selection"};', src)
src=src.replace('string folder=Root+"/native-ui-"', 'string folder="'+out.as_posix()+'/native-ui-"')
src=src.replace('QueueOwned(()=>Need(ui.ChooseWorldActivity("FESTIVAL_CONTEST:0"),"Queued native festival choice"));','ClickNative("후람의 장작패기");')
src=src.replace('Need(ui.DrawCount>drawBaseline&&SessionState.GetBool(Key+"QueuedRan",false),"Festival queued action not consumed by OnGUI");','if(ui.DrawCount<=drawBaseline+3)return; Dump("after-click");')
src=src.replace('if(ok&&(Case!=Cases.Length||SessionState.GetInt(Key+"Captures",0)!=Cases.Length+5||!finalBirthdayHandoffPassed||!finalResultVisualPass||endingEvidenceEvents!=18||endingEvidenceChoices!=72))','if(ok&&Case!=Cases.Length)')
extra='''
        static void Dump(string stage)
        {
            var b=new System.Text.StringBuilder(stage+"\\n");
            foreach(string n in new[]{"IsOwnedLifeStory","IsChiefGuideInputLocked","IsMemoryGuidePending","ShouldPresentTrustNotice","IsDemoModalOpen","WorldInputReady","IsDialogueSceneTransitioning","IsScreenTransitioning"})
            {var p=typeof(HalfMonthPlanPlayTest).GetProperty(n,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public);b.Append(n).Append('=').Append(p?.GetValue(ui)).Append('\\n');}
            foreach(var c in UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(c=>c.key.Contains("DrawWorldPresentation")))
                b.Append(c.key).Append(" active=").Append(c.gameObject.activeInHierarchy).Append(" interactable=").Append(c.button?.IsInteractable()).Append(" text=").Append(c.label?.text).Append('\\n');
            var f=typeof(SceneUiRenderer).GetField("clicked",Flags);b.Append("clicked=").Append(f.GetValue(ui.sceneUi)).Append(" phase=").Append(WorldEventService.GetView(ui.LifeRunState)?.Phase);
            File.WriteAllText(SessionState.GetString(Key+"Output")+"/"+stage+".txt",b.ToString());
        }
        static void ClickNative(string text)
        {
            Dump("before-click");
            var c=UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Include,FindObjectsSortMode.None)
                .Single(c=>c.gameObject.activeInHierarchy&&c.button!=null&&c.label?.text==text&&c.key.Contains("DrawWorldPresentation"));
            Need(c.button.IsInteractable(),"Festival native button disabled; see before-click.txt");
            Canvas.ForceUpdateCanvases();var rt=c.image.rectTransform;
            Vector2 p=RectTransformUtility.WorldToScreenPoint(null,rt.TransformPoint(rt.rect.center));
            var system=UnityEngine.EventSystems.EventSystem.current;Need(system!=null,"EventSystem required");
            var e=new UnityEngine.EventSystems.PointerEventData(system){position=p,button=UnityEngine.EventSystems.PointerEventData.InputButton.Left};
            var hits=new List<UnityEngine.EventSystems.RaycastResult>();system.RaycastAll(e,hits);
            File.WriteAllText(SessionState.GetString(Key+"Output")+"/raycasts.txt",string.Join("\\n",hits.Select(x=>x.gameObject.name+" parent="+x.gameObject.transform.parent?.name+" sort="+x.sortingOrder)));
            Need(hits.Count>0,"Native pointer hit required");
            var target=UnityEngine.EventSystems.ExecuteEvents.GetEventHandler<UnityEngine.EventSystems.IPointerClickHandler>(hits[0].gameObject);
            Need(target==c.gameObject,"Another graphic blocks festival button: "+hits[0].gameObject.name);
            UnityEngine.EventSystems.ExecuteEvents.Execute(target,e,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
            Dump("queued-click");
        }
'''
extra=extra.replace('SessionState.GetString(Key+"Output")','SessionState.GetString(Key+"Output",Root)')
src=src.replace('        static void Finish(bool ok,string error)',extra+'\n        static void Finish(bool ok,string error)')
(root/'Tools/FestivalInputFix_20261116/FestivalInputRegressionAudit.cs').write_text(src,encoding='utf-8',newline='\n')
shutil.copy2(root/'Tools/FestivalInputFix_20261116/FestivalInputRegressionAudit.cs',clone/'Assets/_UDT3/Scripts/Editor/FestivalInputRegressionAudit.cs')
print('Prepared native pointer probe without production edits')
