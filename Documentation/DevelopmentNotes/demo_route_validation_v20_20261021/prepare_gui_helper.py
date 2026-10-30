from pathlib import Path
import re,json,hashlib,shutil
CL=Path('D:/Temp/UDT3TrustQuestAudit_20261020');SRC=Path('D:/unity/project/UDT3/UDT3');OUT=Path('N:/개인/0게임개발/UDT3/output/demo_route_validation_v20_20261021')
assert not (CL/'Temp/UnityLockfile').exists()
rel=Path('Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.cs');before=(CL/rel).read_bytes();(OUT/'baseline/HalfMonthPlanPlayTest.before_v20.cs.txt').write_bytes(before);shutil.copy2(SRC/rel,CL/rel)
(OUT/'baseline/v20_guard_sync.json').write_text(json.dumps({'path':rel.as_posix(),'sourceHash':hashlib.sha256((SRC/rel).read_bytes()).hexdigest(),'oldCloneHash':hashlib.sha256(before).hexdigest(),'cloneHash':hashlib.sha256((CL/rel).read_bytes()).hexdigest(),'scope':'Root-authorized guide-locked CopyPreviousSchedule API guard only'},indent=2),encoding='utf-8')
s=(CL/'Assets/_UDT3/Scripts/Editor/MultiTrustQuestVisualControl.cs').read_text(encoding='utf-8-sig').replace('MultiTrustQuestVisualControl','DemoRouteGuiControl').replace('UDT3-MultiTrustQuestVisual-20261021-','UDT3-DemoRouteGui-20261021-').replace('MultiTrustQuestVisual20261021_','DemoRouteV20_')
s=s.replace('Argument("-multiQuestFixture", "shared")','Argument("-routeGuide", "visit")').replace('variant == "shared" || variant == "completed"','variant == "visit" || variant == "train"').replace('Supported fixtures: shared or completed.','Supported normal UI routes: visit or train.')
s=s.replace('Need(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && !Active, "A fresh, non-playing batch Editor is required.");','Need(!Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && !Active, "A fresh owned GUI Editor is required.");')
s=s.replace('Need(Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "Graphics batch edit mode is required.");','Need(!Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null, "Owned GUI edit mode is required.");')
start=s.index('        static void PrepareInitialFixture(');end=s.index('        static void Attach()',start)
s=s[:start]+'''        static void PrepareInitialFixture(string route,string variant)
        {
            Need(!EditorApplication.isPlayingOrWillChangePlaymode,"Fresh namespace check is edit-mode only.");
            string save=FlowSceneController.SavePath;RequireOwnSave(save);SessionState.SetString(Prefix+"OwnSave",save);
            foreach(string path in new[]{save,FlowSaveSlots.PathFor(1),FlowSaveSlots.PathFor(2),FlowSaveSlots.PathFor(3),FlowSaveSlots.PathFor(4),FlowSaveSlots.PathFor(5)})
                foreach(string suffix in new[]{"",".bak",".tmp"})Need(!File.Exists(path+suffix)&&!Directory.Exists(path+suffix),"Existing owned game must be preserved: "+Path.GetFileName(path+suffix));
            var receipt=new FixtureReceipt{scope="Empty isolated QA namespace. No RunState, guide tag, stat, gold, inventory, memory, RNG, time or progression fixture is created. Actual Boot/Title/NewGame/Character UI must create the run.",company=Company,product=Product,savePath=save,route=route,variant=variant,createdUtc=DateTime.UtcNow.ToString("o"),gold=0,saveVersion=0,runSeed=0,nextSlot=-1};
            Atomic(Path.Combine(Folder,"fixture_receipt.json"),JsonUtility.ToJson(receipt,true));
        }

''' +s[end:]
s=s.replace('public float x, y;','public float x, y, holdSeconds; public string text;',1)
s=s.replace('public bool playing, compiling, applicationFocused, gameViewFocused, viewportMatches, saveBlocked;','public bool playing, compiling, applicationFocused, gameViewFocused, viewportMatches, saveBlocked;\n            public int ownedPid,foregroundPid;public bool ownsForeground,dialogueComplete;public string flowScreen,chiefNode,dialogueSnapshot,guideMode;public int chiefLine,guideSlot,prologuePage,prologueReading;public bool prologueComplete,prologueTransitioning,slot0Locked,slot1Locked;')
needle='                case "status": Complete(true, "Status captured."); break;'
s=s.replace(needle,needle+'''
                case "focus-owned": FocusOwned();BeginPhase("wait-frames");break;
                case "type-name":
                    FocusOwned();var field=UnityEngine.Object.FindAnyObjectByType<CharacterCreationView>()?.nameInput;Need(field!=null&&field.IsActive()&&field.IsInteractable(),"Actual character name field is unavailable.");
                    field.Select();field.ActivateInputField();field.text=pending.text??"";field.onValueChanged.Invoke(field.text);BeginPhase("wait-frames");pointerMode="Actual native InputField text entry; no player state mutation";break;
                case "click-contains":
                    var matches=UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).Where(b=>b.IsActive()&&b.IsInteractable()&&Visible(b.transform)&&ButtonText(b).Contains(pending.target??"\\0")).ToArray();Need(matches.Length==1,"Substring must match one actual active Button: "+matches.Length);pending.target=Hierarchy(matches[0].transform);BeginPointer();break;
''',1)
s=s.replace('            ShowGameView();\n            pointerPosition = new Vector2(pending.x, pending.y);','            FocusOwned();\n            pointerPosition = new Vector2(pending.x, pending.y);',1)
# Raw mouse enters the real production InputSystem path. It never calls dialogue progress APIs.
s=s.replace('pointerPosition = new Vector2(pending.x, pending.y); RequirePoint(pointerPosition); ShowGameView();\n            if (virtualMouse == null)','pointerPosition = new Vector2(pending.x, pending.y); RequirePoint(pointerPosition); FocusOwned();\n            Need(Application.isFocused,"Production foreground guard is not yet ready; retry after focus.");\n            if (virtualMouse == null)',1)
s=s.replace('            if (phase == "mouse-up") {','            if (phase == "mouse-up") {\n                if(elapsed<Mathf.Clamp(pending.holdSeconds,.12f,5))return;',1)
s=s.replace('static void ShowGameView()','static void ShowGameView()',1)
marker='        static void Dispatch()'
focus='''        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool ShowWindow(IntPtr h,int command);
        delegate bool WindowVisitor(IntPtr h,IntPtr data);
        [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool EnumWindows(WindowVisitor callback,IntPtr data);
        [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern int GetWindowText(IntPtr h,StringBuilder text,int length);
        static int ForegroundPid(){GetWindowThreadProcessId(GetForegroundWindow(),out uint pid);return (int)pid;}
        static void FocusOwned()
        {
            RequireClone();ShowGameView();int own=System.Diagnostics.Process.GetCurrentProcess().Id;IntPtr window=System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
            if(window==IntPtr.Zero)EnumWindows((h,_)=>{GetWindowThreadProcessId(h,out uint pid);if(pid!=(uint)own)return true;var title=new StringBuilder(256);GetWindowText(h,title,256);if(title.Length==0)return true;window=h;return false;},IntPtr.Zero);
            Need(window!=IntPtr.Zero,"Owned GUI window handle missing.");GetWindowThreadProcessId(window,out uint owner);Need(owner==(uint)own,"Refusing to focus a window from another process.");
            ShowWindow(window,5);SetForegroundWindow(window);gameView.Focus();gameView.Repaint();Need(ForegroundPid()==own,"Owned GUI could not acquire foreground; no input was sent.");
        }

'''
assert marker in s;s=s.replace(marker,focus+marker,1)
needle='            if (ui != null) {\n                status.questDetailOpen'
replacement='''            status.ownedPid=System.Diagnostics.Process.GetCurrentProcess().Id;status.foregroundPid=ForegroundPid();status.ownsForeground=status.ownedPid==status.foregroundPid;
            status.flowScreen=UnityEngine.Object.FindAnyObjectByType<FlowSceneController>()?.screen.ToString()??"";
            var prologue=UnityEngine.Object.FindObjectsByType<PrologueScreenView>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).FirstOrDefault(p=>p.PageCount>0);status.prologuePage=prologue?.PageIndex??-1;status.prologueReading=prologue?.ReadingIndex??-1;status.prologueComplete=prologue?.TextComplete??false;status.prologueTransitioning=prologue?.IsPageTransitioning??false;
            if (ui != null) {
                status.chiefNode=ReadPrivate<string>(ui,"chiefNodeId");status.chiefLine=ReadPrivate<int>(ui,"chiefLine");status.dialogueSnapshot=ReadPrivate<string>(ui,"CurrentDialoguePointerSnapshot");status.dialogueComplete=ReadPrivate<bool>(ui,"IsVisitTextComplete");status.guideMode=ui.ChiefActiveGuideModeId;status.guideSlot=ui.ChiefGuideSlotIndex;status.slot0Locked=ui.IsChiefGuidedSlotLocked(0);status.slot1Locked=ui.IsChiefGuidedSlotLocked(1);
                status.questDetailOpen'''
assert needle in s;s=s.replace(needle,replacement,1)
path=CL/'Assets/_UDT3/Scripts/Editor/DemoRouteGuiControl.cs';assert not path.exists();path.write_bytes(s.encode('utf-8'));(OUT/'testing').mkdir(exist_ok=True);(OUT/'testing/DemoRouteGuiControl.cs.txt').write_bytes(s.encode('utf-8'))
settings=CL/'ProjectSettings/ProjectSettings.asset';t=settings.read_text(encoding='utf-8-sig');t=re.sub(r'(?m)^  companyName:.*$','  companyName: UDT3_AutomatedAudit',t);t=re.sub(r'(?m)^  productName:.*$','  productName: DemoRouteV20_visit',t);settings.write_bytes(t.encode('utf-8'))
print('Prepared empty-namespace GUI harness; no run or game-state fixture was generated.')
