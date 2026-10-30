from pathlib import Path
p=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/UI/DialogueVisuals.cs');s=p.read_text(encoding='utf-8');s=s.replace('SceneUiDrawing.Label(new Rect(panel.x+20','GameGuiTheme.SetTextColors(title,GameUiPalette.Black);\n   SceneUiDrawing.Label(new Rect(panel.x+20',1).replace('GameGuiTheme.SetTextColors(job,GameUiPalette.Blue)','GameGuiTheme.SetTextColors(job,GameUiPalette.Navy)');p.write_text(s,encoding='utf-8')
p=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/UI/PrologueScreenView.cs');s=p.read_text(encoding='utf-8').replace('30, GameUiPalette.Navy','30, GameUiPalette.Black').replace('20,GameUiPalette.Blue','20,GameUiPalette.Navy');p.write_text(s,encoding='utf-8')
import shutil
for name in ['DialogueVisuals.cs','PrologueScreenView.cs']:shutil.copyfile(p.parent/name,Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts/UI')/name)
p=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts/Editor/WindowsV94Build.cs');s=p.read_text(encoding='utf-8').replace('UDT3WindowsV94Build4','UDT3WindowsV94Build5');p.write_text(s,encoding='utf-8')
