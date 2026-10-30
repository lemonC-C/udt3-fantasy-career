from pathlib import Path
import shutil
root=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts')
backup=Path('D:/Temp/UDT3DialogueV94Evidence/palette_before')
def edit(rel, pairs):
 p=root/rel; b=backup/rel;b.parent.mkdir(parents=True,exist_ok=True)
 if not b.exists():shutil.copyfile(p,b)
 s=p.read_text(encoding='utf-8-sig')
 for a,z in pairs:
  if a not in s: raise Exception(f'missing {rel}: {a}')
  s=s.replace(a,z)
 p.write_text(s,encoding='utf-8')
(root/'UI/GameUiPalette.cs').write_text('''using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI {
 /// <summary>Approved five-color base UI. Semantic alerts, relationship gauges and card axes retain their own colors.</summary>
 public static class GameUiPalette {
  public static readonly Color Black=new Color32(0,0,0,255);
  public static readonly Color White=new Color32(255,255,255,255);
  public static readonly Color Blue=new Color32(16,152,247,255);
  public static readonly Color Cream=new Color32(255,245,213,255);
  public static readonly Color Navy=new Color32(25,42,81,255);
  public static Color Alpha(Color color,float alpha){color.a=alpha;return color;}
  // Only explicit UI roots are passed here. Backgrounds, portraits, badges and semantic gauges are not recolored.
  public static void Controls(Transform root){
   if(root==null)return;
   foreach(var button in root.GetComponentsInChildren<Button>(true)){
    if(button.targetGraphic!=null)button.targetGraphic.color=Cream;
    var c=button.colors;c.normalColor=White;c.highlightedColor=Alpha(Blue,.85f);c.pressedColor=Blue;c.selectedColor=White;c.disabledColor=Alpha(White,.45f);button.colors=c;
    foreach(var label in button.GetComponentsInChildren<Text>(true))label.color=Navy;
   }
  }
  public static void Surface(GameObject panel){if(panel==null)return;var image=panel.GetComponent<Image>();if(image!=null&&image.color.a>0)image.color=Alpha(Cream,image.color.a);Controls(panel.transform);}
 }
}
''',encoding='utf-8')
edit('UI/GameGuiTheme.cs',[
 ('new Color32(55, 72, 60, 255)','GameUiPalette.Navy'),('new Color32(103, 116, 102, 255)','GameUiPalette.Alpha(GameUiPalette.Navy,.72f)'),
 ('new Color32(246, 243, 235, 255)','GameUiPalette.Cream'),('new Color32(255, 253, 249, 230)','GameUiPalette.Alpha(GameUiPalette.Cream,.94f)'),
 ('new Color32(222, 233, 218, 255)','GameUiPalette.White'),('new Color32(79, 116, 93, 255)','GameUiPalette.Navy'),
 ('new Color(.78f, .83f, .79f)','GameUiPalette.Cream'),('new Color32(255, 253, 249, 132)','GameUiPalette.Alpha(GameUiPalette.Cream,.52f)'),
 ('Texture(PanelColor, true, 12), Ink','Texture(GameUiPalette.Cream, true, 12), Ink'),('new Color32(69, 105, 83, 255)','GameUiPalette.Blue')])
edit('UI/DialogueVisuals.cs',[('new Color(.42f,.49f,.32f)','GameUiPalette.Blue'),('new Color(.26f,.40f,.34f,a)','GameUiPalette.Alpha(GameUiPalette.Navy,a)')])
edit('UI/DialogueReaderUI.cs',[
 ('public static void ClearHistory()', 'public static void PlaceChoiceToolbar(Rect popup,Vector2 size){if(instance==null)return;instance.toolbar.anchorMin=instance.toolbar.anchorMax=new Vector2(popup.xMax/size.x,1-popup.y/size.y);instance.toolbar.anchoredPosition=new Vector2(0,12);}\n  public static void ClearHistory()'),
 ('new Color(.69f,.84f,.67f,1)','GameUiPalette.Blue'),('new Color(.98f,.98f,.94f,.94f)','GameUiPalette.Alpha(GameUiPalette.Cream,.96f)'),
 ('new Color(.98f,.97f,.94f,1)','GameUiPalette.Cream'),('new Color(.22f,.30f,.25f)','GameUiPalette.Navy'),('new Color(.86f,.91f,.83f,1)','GameUiPalette.White')])
edit('UI/ChoicePopupPresentation.cs',[('new Color32(161, 182, 161, 230)','GameUiPalette.Blue'),('Color beforeColor = GUI.color;','DialogueReaderUI.PlaceChoiceToolbar(popupRect,viewSize);\n            Color beforeColor = GUI.color;')])
edit('UI/PrologueScreenView.cs',[( 'new Color(.98f,.98f,.95f,.94f)','GameUiPalette.Alpha(GameUiPalette.Cream,.94f)'),('new Color(.20f,.26f,.23f)','GameUiPalette.Navy'),('new Color(.42f,.49f,.32f)','GameUiPalette.Blue'),('new Color(.16f,.21f,.18f)','GameUiPalette.Navy')])
edit('Debug/HalfMonthPlanPlayTest.cs',[
 ('new Color32(42, 54, 44, 112)','GameUiPalette.Alpha(GameUiPalette.Black,112f/255)'),('new Color32(220, 214, 235, 180)','GameUiPalette.Alpha(GameUiPalette.Cream,180f/255)'),
 ('new Color32(255, 253, 249, 215)','GameUiPalette.Alpha(GameUiPalette.Cream,215f/255)'),('new Color32(255, 253, 249, 230)','GameUiPalette.Alpha(GameUiPalette.Cream,.94f)'),
 ('new Color32(255, 253, 249, 255)','GameUiPalette.Cream'),('new Color32(238, 237, 231, 255)','GameUiPalette.Cream'),('new Color32(219, 221, 220, 138)','GameUiPalette.Alpha(GameUiPalette.White,.54f)'),('new Color32(228, 230, 226, 200)','GameUiPalette.Alpha(GameUiPalette.Cream,.78f)'),
 ('new Color32(69, 105, 83, 255)','GameUiPalette.Blue'),('new Color32(230, 232, 223, 255)','GameUiPalette.Alpha(GameUiPalette.Navy,.16f)'),('new Color32(121, 160, 124, 255)','GameUiPalette.Blue'),
 ('new Color(.78f, .83f, .79f)','GameUiPalette.Cream')])
# Calendar colors encode activity categories, so keep these semantic colors intact.
edit('UI/TitleScreenView.cs',[('flow=owner; session=FlowSession.Get();PrepareMenuTransitionUi();','GameUiPalette.Controls(titlePanel.transform);GameUiPalette.Controls(continuePanel.transform);\n            flow=owner; session=FlowSession.Get();PrepareMenuTransitionUi();')])
edit('UI/CharacterCreationView.cs',[('flow=owner; session=FlowSession.Get();','GameUiPalette.Controls(nameInput.transform.parent);nameInput.textComponent.color=GameUiPalette.Navy;\n            flow=owner; session=FlowSession.Get();')])
edit('UI/FlowSaveSlotPanel.cs',[('chosen=onChosen;','GameUiPalette.Controls(transform);chosen=onChosen;')])
edit('UI/LifeMenuView.cs',[('overlay.SetActive(false);changing=false;','foreach(var panel in new[]{menuPanel,savePanel,settingsPanel,confirmationPanel})GameUiPalette.Surface(panel);GameUiPalette.Controls(menuButton.transform);\n            overlay.SetActive(false);changing=false;')])
edit('UI/MemoryDeckView.cs',[
 ('new Color(.2f,.28f,.26f)','GameUiPalette.Navy'),('new Color(.99f,.98f,.95f,.9f)','GameUiPalette.Alpha(GameUiPalette.Cream,.94f)'),
 ('new Color(.95f,1,.95f)','GameUiPalette.White'),('new Color(.82f,.9f,.82f)','GameUiPalette.Cream'),('new Color(1,.97f,.91f)','GameUiPalette.Cream'),('new Color(.99f,.98f,.94f,.98f)','GameUiPalette.Alpha(GameUiPalette.Cream,.98f)')])
print('Palette and choice-toolbar placement updated; additional originals backed up locally.')
