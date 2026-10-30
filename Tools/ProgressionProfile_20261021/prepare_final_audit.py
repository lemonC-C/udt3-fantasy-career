"""Synchronize production sources into an idle owned clone, then add clone-only audit support."""
from pathlib import Path
import hashlib, json, re, uuid
SOURCE = Path('D:/unity/project/UDT3/UDT3')
CLONE = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
OUT = Path('N:/개인/0게임개발/UDT3/output/growth_profile_implementation_v17_20261021')
assert SOURCE.resolve() != CLONE.resolve()
assert not (CLONE/'Temp/UnityLockfile').exists(), 'Owned clone is still open.'
manifest=[]; copied=[]
for folder in ['Assets','Packages','ProjectSettings','Tools/ProgressionProfile_20261021']:
    for source in sorted((SOURCE/folder).rglob('*')):
        if not source.is_file(): continue
        rel=source.relative_to(SOURCE); data=source.read_bytes(); target=CLONE/rel
        manifest.append(dict(path=rel.as_posix(),bytes=len(data),sha256=hashlib.sha256(data).hexdigest()))
        if not target.exists() or target.read_bytes()!=data:
            target.parent.mkdir(parents=True,exist_ok=True); target.write_bytes(data); copied.append(rel.as_posix())
settings=CLONE/'ProjectSettings/ProjectSettings.asset'
data=settings.read_text(encoding='utf-8-sig')
data=re.sub(r'(?m)^  companyName:.*$','  companyName: UDT3_AutomatedAudit',data)
data=re.sub(r'(?m)^  productName:.*$','  productName: ProgressionProfile20261021',data)
settings.write_text(data,encoding='utf-8')
old_manifest=json.loads((OUT/'source_sync_manifest.json').read_text(encoding='utf-8-sig'))
audit=CLONE/'Assets/_UDT3/Scripts/Editor/TrustQuestAudit.cs'
before=audit.read_bytes(); content=before.decode('utf-8-sig')
for item in old_manifest['clone_only_audit_adaptations']:
    assert content.count(item['old'])==item['count'],item
    content=content.replace(item['old'],item['new'])
audit.write_text(content,encoding='utf-8')
record=dict(status='SYNCED_FINAL_PRE_UNITY_COMPILE',source=str(SOURCE),clone=str(CLONE),source_files=manifest,copied=copied,
    clone_only_audit_adaptations=old_manifest['clone_only_audit_adaptations'],
    audit_before_sha256=hashlib.sha256(before).hexdigest(),audit_after_sha256=hashlib.sha256(audit.read_bytes()).hexdigest(),
    userSaveAccess=False,productionEditorUsed=False)
(OUT/'source_sync_manifest_final.json').write_text(json.dumps(record,ensure_ascii=False,indent=2),encoding='utf-8')

# Reuse the verified owned-clone IPC inspector. Only initial fixtures differ; all menu changes are pointer input.
src=(CLONE/'Assets/_UDT3/Scripts/Editor/TrustQuestDesignVisualControl.cs').read_text(encoding='utf-8-sig')
src=src.replace('TrustQuestDesignVisualControl','ProgressionProfileVisualControl')
src=src.replace('const string Folder = "D:/CodexData/temp/UDT3-TrustQuestDesign-20261021";',
    'static string Folder => "D:/CodexData/temp/UDT3-ProgressionProfileVisual-20261021-" + Argument("-profileVisualProfile", "current");')
src=src.replace('const string Company = "UDT3_AutomatedAudit", Product = "TrustQuestDesign20261021";',
    'const string Company = "UDT3_AutomatedAudit"; static string Product => "ProgressionProfileVisual20261021_" + Argument("-profileVisualProfile", "current");')
src=src.replace('const string Prefix = "UDT3.TrustQuestDesign20261021.";', 'static string Prefix => "UDT3." + Product + ".";')
src=src.replace('string variant = Argument("-trustVisualFixture", "threshold26");\n            Need(variant == "threshold26" || variant == "prestock3", "Supported initial fixtures: threshold26, prestock3.");',
    'string variant = Argument("-profileVisualProfile", "current");\n            Need(variant == "current" || variant == "legacy", "Supported fixtures: current or legacy.");')
src=src.replace('view.valid = run.SaveVersion == 21;', 'view.valid = run.SaveVersion == RunState.CurrentSaveVersion && run.ValidateProgressionProfile();')
src=src.replace('public string source, path, sha256, error, runId,', 'public string profileId, profileHash;\n            public string source, path, sha256, error, runId,')
src=src.replace('view.runId = run.RunId;', 'view.profileId=run.ProgressionProfileId;view.profileHash=run.ProgressionDefinitionHash;view.runId = run.RunId;')
src=src.replace('public bool playing, compiling,', 'public bool activityCardTextFits;\n            public bool playing, compiling,')
src=src.replace('status.hostPageLabels.AddRange(ui.LastPageLabels);', 'status.activityCardTextFits=ui.ActivityCardTextFits;status.hostPageLabels.AddRange(ui.LastPageLabels);')
src=src.replace('Initial slot0 receipt and approved first dialogue completed only during fixture creation; real UI starts at slot1.',
    'No activity has been executed. Guide-complete tags and Gold200 are explicit initial UI inspection fixtures.')
start=src.index('        static void PrepareInitialFixture(')
end=src.index('        static void Attach()',start)
method='''        static void PrepareInitialFixture(string route, string variant)
        {
            Need(!EditorApplication.isPlayingOrWillChangePlaymode,"Fixture is edit-mode-only.");
            string save=FlowSceneController.SavePath;SessionState.SetString(Prefix+"OwnSave",save);RequireOwnSave(save);
            foreach(string suffix in new[]{"",".bak",".tmp"}) Need(!File.Exists(save+suffix)&&!Directory.Exists(save+suffix),"Existing owned QA save is preserved.");
            var cards=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>("Assets/_UDT3/Data/System/ActivityPlanCatalog.asset");
            var dates=AssetDatabase.LoadAssetAtPath<LifeCalendarDefinition>("Assets/_UDT3/Data/System/LifeCalendar.asset");
            var costs=AssetDatabase.LoadAssetAtPath<LifeResourceDefinition>("Assets/_UDT3/Data/System/LifeResources_Prototype.asset");
            Need(cards!=null&&dates!=null&&costs!=null,"Fixture assets missing.");
            EditorSceneManager.OpenScene(InGame);var host=UnityEngine.Object.FindAnyObjectByType<LifeCorePlayTest>(FindObjectsInactive.Include);
            Need(host!=null,"Actual in-game Core host missing.");
            var run=RunState.CreateDebugInitialState("EV_CORE_C01","N_C01_OPEN_00");
            if(variant=="current") Need(run.TryInitializeProgressionProfile(ProgressionProfiles.Current),"Fresh Current initialization failed.");
            var player=run.PlayerState;typeof(PlayerState).GetField("gold",Instance).SetValue(player,200);
            Need(player.SetPlayerName("성장 화면검수"),"Fixture name failed.");
            var profile=player.GrowthProfile;
            var life=new HalfMonthXpProgression(dates.CreateCalendar(),player,cards.IsKnownActivity,
                id=>ProgressionActivityRules.ResolveGrowth(cards.FindCard(id),profile),StatXpOverflowPolicy.Discard,
                costs.CreatePolicy(),id=>costs.Resolve(cards,id));
            typeof(RunState).GetField("runSeed",Instance).SetValue(run,77);
            host.PrepareCalendar(run,dates.CreateCalendar(),true);run.SetLifeProgress(life.CaptureState(),0,false);
            var tags=new[]{
                "FLAG_PROLOGUE_COMPLETE",HalfMonthPlanPlayTest.ChiefOnboardingRequiredTag,
                HalfMonthPlanPlayTest.ChiefOnboardingCompleteTag,HalfMonthPlanPlayTest.ChiefOnboardingFamiliarityTag,
                HalfMonthPlanPlayTest.ChiefOnboardingV2CompleteTag,HalfMonthPlanPlayTest.ChiefVisitGuideAcknowledgedTag,
                HalfMonthPlanPlayTest.ChiefFirstGuideAcknowledgedTag,HalfMonthPlanPlayTest.ChiefFirstGuideCompleteTag,
                HalfMonthPlanPlayTest.ChiefSecondGuideAcknowledgedTag,HalfMonthPlanPlayTest.ChiefSecondGuideCompleteTag,
                HalfMonthPlanPlayTest.ChiefFreeGuideAcknowledgedTag,HalfMonthPlanPlayTest.MemoryGuideCompleteTag,
                HalfMonthPlanPlayTest.WorkGuideAcknowledgedTag,HalfMonthPlanPlayTest.WorkGuideCompletedTag,
                HalfMonthPlanPlayTest.LearnGuideAcknowledgedTag,HalfMonthPlanPlayTest.LearnGuideCompletedTag,
                HalfMonthPlanPlayTest.EconomyFreeAcknowledgedTag,HalfMonthPlanPlayTest.LessonGrantAcknowledgedTag};
            foreach(string tag in tags)run.MemoryState.SetGlobalTag(new StableId(tag),true,out _);
            Need(host.TryPrepareSavedState(run,out string reason),"Actual core validation: "+reason);
            host.PrepareCalendar(run,dates.CreateCalendar(),false);
            Need(RunStateFileStore.TrySave(run,save,out _),"Owned fixture save failed.");
            string initialCopy=Path.Combine(Folder,"initial_fixture_save.json");File.Copy(save,initialCopy,false);
            var receipt=new FixtureReceipt{company=Company,product=Product,savePath=save,route=route,variant=variant,
                createdUtc=DateTime.UtcNow.ToString("o"),sha256=Hash(File.ReadAllBytes(save)),gold=player.Gold,
                saveVersion=run.SaveVersion,runSeed=run.RunSeed,nextSlot=-1,initialSaveSnapshot=initialCopy,completedGuideTags=new List<string>(tags)};
            Atomic(Path.Combine(Folder,"fixture_receipt.json"),JsonUtility.ToJson(receipt,true));
        }

'''
src=src[:start]+method+src[end:]
helper=CLONE/'Assets/_UDT3/Scripts/Editor/ProgressionProfileVisualControl.cs'
helper.write_text(src,encoding='utf-8')
meta=helper.with_suffix('.cs.meta')
if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(SOURCE/'Tools/ProgressionProfile_20261021/ProgressionProfileVisualControl.cs.txt').write_text(src,encoding='utf-8')
print(json.dumps(dict(synced=len(manifest),copied=len(copied),cloneOnlyVisualHelper=str(helper),sourceFilesOnlyTestHarnessChanged=True),ensure_ascii=False))
