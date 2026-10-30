from pathlib import Path
import shutil
r=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');c=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts');e=Path('D:/Temp/UDT3DialogueV94Evidence')
p=r/'UI/DialogueChoiceBackdrop.cs';s=p.read_text(encoding='utf-8').replace('static DialogueChoiceBackdrop instance;','const int BlurRadius=2,BlurSamples=BlurRadius*2+1;\n  static DialogueChoiceBackdrop instance;').replace('int d=-3;d<=3;d++','int d=-BlurRadius;d<=BlurRadius;d++').replace('r/7','r/BlurSamples').replace('g/7','g/BlurSamples').replace('b/7','b/BlurSamples');p.write_text(s,encoding='utf-8')
p=r/'UI/LifeMenuView.cs';s=p.read_text(encoding='utf-8').replace('[Header("흰색 팝업 배경 투명도")]\n        [Range(0,1)] public float popupOpacity=.9f;','[HideInInspector] public float popupOpacity=1; // Retained for serialized compatibility; main panels are always opaque white.').replace('var color=image.color;color.a=popupOpacity;image.color=color;','image.color=GameUiPalette.White;');p.write_text(s,encoding='utf-8')
p=r/'Editor/SceneViewInspectors.cs';s=p.read_text(encoding='utf-8').replace('Field("popupOpacity", "흰색 팝업 배경 불투명도");','EditorGUILayout.HelpBox("UI 주 배경은 #FFFFFF · 불투명도 100%로 고정됩니다.", MessageType.Info);');p.write_text(s,encoding='utf-8')
for rel in ['UI/DialogueChoiceBackdrop.cs','UI/LifeMenuView.cs','Editor/SceneViewInspectors.cs']:shutil.copyfile(r/rel,c/rel)
print('Blur radius 3 -> 2; main popup whites fixed at alpha 1; removed obsolete opacity control.')
