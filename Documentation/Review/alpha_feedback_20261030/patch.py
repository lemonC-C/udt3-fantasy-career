from pathlib import Path
import shutil
P=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');R=Path(__file__).parent
def edit(rel,old,new):
 p=P/rel;s=p.read_text(encoding='utf-8-sig');assert old in s,rel
 b=R/'before'/rel;b.parent.mkdir(parents=True,exist_ok=True)
 if not b.exists():shutil.copy2(p,b)
 p.write_text(s.replace(old,new),encoding='utf-8')
edit('UI/TitleScreenView.MusicRoom.cs','label.color = GameGuiTheme.Ink','label.color = Color.black')
edit('UI/TitleScreenView.Quit.cs','image.color=color;','image.color=new Color(1,1,1,.9f);')
edit('UI/TitleScreenView.Quit.cs','button.onClick.AddListener(action);','var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.92f,.92f,.92f);colors.pressedColor=new Color(.78f,.78f,.78f);colors.selectedColor=Color.white;button.colors=colors;button.navigation=new Navigation{mode=Navigation.Mode.None};button.onClick.AddListener(action);')
edit('UI/TitleScreenView.Quit.cs','26,Color.white);','26,new Color(.32f,.35f,.33f));')
edit('ExplorationPreview/ExplorationDirectionKey.cs','pressed ? new Color(.72f,.82f,.72f,1) : UDT3.UI.GameGuiTheme.ButtonColor','pressed ? new Color(.78f,.78f,.78f,1) : Color.white')
edit('Debug/HalfMonthPlanPlayTest.ExplorationHud.cs','if(Button(rect,"",button))','EnsureVisitConfirmationStyle();\n                if(Button(rect,"",visitConfirmationButton))')
edit('Debug/MemoryCombatPlayTest.cs','using(Visual(ExplorationEncounterChoiceOpen?0:ActionAlpha,true)) {','if(!ExplorationEncounterChoiceOpen && ActionAlpha>0) using(Visual(ActionAlpha,true)) {')
# Availability is a runtime run-state gate, separate from the unchanged Demo/Full policy.
edit('Debug/HalfMonthPlanPlayTest.cs','public bool ChooseActivity(string activityId)','public bool IsExplorationUnlocked => DemoExperiencePolicy.ExplorationAvailable &&\n            lifeRunState?.CombatProgress?.Phase==CombatFlowPhase.Completed;\n\n        public bool ChooseActivity(string activityId)')
for rel in ['Debug/HalfMonthPlanPlayTest.cs','Debug/HalfMonthPlanPlayTest.ChiefOnboarding.cs']:
 p=P/rel;s=p.read_text(encoding='utf-8-sig')
 snew=s.replace('!DemoExperiencePolicy.ExplorationAvailable','!IsExplorationUnlocked').replace('!UDT3.Runtime.DemoExperiencePolicy.ExplorationAvailable','!IsExplorationUnlocked')
 if snew!=s:
  b=R/'before'/rel;b.parent.mkdir(parents=True,exist_ok=True)
  if not b.exists():shutil.copy2(p,b)
  p.write_text(snew,encoding='utf-8')
edit('Debug/HalfMonthPlanPlayTest.cs','var card = catalog.FindCard(id);\n            // Old confirmed','var card = catalog.FindCard(id);\n            if(card?.ModeId.Value=="EXPLORE" && !IsExplorationUnlocked && plan?.IsConfirmed!=true)return false;\n            // Old confirmed')
edit('Debug/HalfMonthPlanPlayTest.MultiQuests.cs','DemoExperiencePolicy.Enabled&&!DemoExperiencePolicy.ExplorationAvailable','!IsExplorationUnlocked')
edit('Debug/HalfMonthPlanPlayTest.RecoveryResults.cs','bool visitNotice = IsVisitResultPresentation;','bool visitNotice = IsVisitResultPresentation;\n            bool exploration = activity.ModeId.Value == "EXPLORE";')
edit('Debug/HalfMonthPlanPlayTest.RecoveryResults.cs','if (!rest && !visitNotice) return false;','if (!rest && !visitNotice && !exploration) return false;')
edit('Debug/HalfMonthPlanPlayTest.RecoveryResults.cs','rest ? activity.DisplayName : "방문 일정 마무리"','rest || exploration ? activity.DisplayName : "방문 일정 마무리"')
edit('Debug/HalfMonthPlanPlayTest.RecoveryResults.cs','else\n            {\n                DrawVisitNoticeResult','else if(exploration)\n            {\n                var reward = Inset(result,14);\n                var range = CurrentActivityDayRange;\n                var frame = ActivityDayPresentation.FrameAt(CurrentResultAnimationProgress*range.DayCount,1,range.DayCount);\n                DrawActivityDayGrowth(new Rect(reward.x,reward.y,reward.width,reward.height-62),receipt,range,frame);\n                DrawActivityDayRewards(new Rect(reward.x,reward.yMax-52,reward.width,52),activity,receipt);\n                DrawActivityDayActions(!IsGrowthAnimationPlaying);\n            }\n            else\n            {\n                DrawVisitNoticeResult')
print('UI, result and exploration gate changes applied; combat continuation pending reproduction.')
