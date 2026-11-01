from pathlib import Path
import shutil,json,hashlib
ROOT=Path('D:/unity/project/UDT3/UDT3');HERE=Path(__file__).resolve().parent
def replace(path,old,new):
    p=ROOT/path;data=p.read_bytes();text=data.decode('utf-8-sig')
    if new in text and old not in text:return
    assert text.count(old)==1,(path,old,text.count(old))
    backup=HERE/'before'/path;backup.parent.mkdir(parents=True,exist_ok=True)
    if not backup.exists():shutil.copy2(p,backup)
    p.write_bytes(text.replace(old,new).encode('utf-8'))
def main():
    replace('Assets/_UDT3/Scripts/State/RunState.cs','public const int CurrentSaveVersion = 25;','public const int CurrentSaveVersion = 26;')
    replace('Assets/_UDT3/Scripts/State/RunState.cs','if(saveVersion==24)saveVersion=CurrentSaveVersion;','if(saveVersion==24)saveVersion=CurrentSaveVersion;\r\n            if(saveVersion==25)saveVersion=CurrentSaveVersion;')
    replace('Assets/_UDT3/Scripts/Runtime/CoreXpSaveEnvelope.cs','if(run.SaveVersion!=25||!present||','if(run.SaveVersion<25||run.SaveVersion>RunState.CurrentSaveVersion||!present||')
    replace('Assets/_UDT3/Scripts/Runtime/CoreXpRewardService.cs','if(run==null||run.SaveVersion!=25||run.CoreXpRewards==null||!run.ValidateProgressionProfile()||','if(run==null||run.SaveVersion<25||run.SaveVersion>RunState.CurrentSaveVersion||run.CoreXpRewards==null||!run.ValidateProgressionProfile()||')
    replace('Assets/_UDT3/Scripts/Runtime/CoreXpRewardService.cs','Fail("Owned current-profile Save25 run required.",out reason);','Fail("Owned current-profile Core XP capable run required.",out reason);')
    replace('Assets/_UDT3/Scripts/Runtime/CoreXpRewardService.cs','if(run.SaveVersion!=25||state==null||','if(run.SaveVersion<25||run.SaveVersion>RunState.CurrentSaveVersion||state==null||')
    replace('Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.TrustQuests.cs',
      'settlement.TryResolveExplorationSlot(state.SlotIndex,state.AwardedXp,out var failure)',
      'settlement.TryResolveExplorationSlot(lifeRunState,out var failure)')
    print(json.dumps({'status':'HOST_SAVE26_PATCHED','policyImplementationPending':True,'oldCoreFeatureBoundary':25}))
if __name__=='__main__':main()
