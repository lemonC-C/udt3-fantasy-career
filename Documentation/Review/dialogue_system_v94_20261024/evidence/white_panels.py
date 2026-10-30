from pathlib import Path
r=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts')
changes={
 'UI/GameGuiTheme.cs':[('GameUiPalette.Alpha(GameUiPalette.Cream,.94f)','GameUiPalette.White'),('GlassPanel.normal.background = Texture(GameUiPalette.Alpha(GameUiPalette.Cream,.52f));','GlassPanel.normal.background = Texture(GameUiPalette.White);')],
 'UI/GameUiPalette.cs':[('image.color=Alpha(Cream,image.color.a)','image.color=White')],
 'Debug/HalfMonthPlanPlayTest.cs':[('GameUiPalette.Alpha(GameUiPalette.Cream,.94f)','GameUiPalette.White')],
 'UI/DialogueReaderUI.cs':[('i.color=GameUiPalette.Cream;return i;','i.color=GameUiPalette.White;return i;')],
 'UI/PrologueScreenView.cs':[('GameUiPalette.Alpha(GameUiPalette.Cream,.94f)','GameUiPalette.White'),('private void BindReader(){','private void BindReader(){\n            if(!sequenceMode)return; // The standalone prologue deliberately has no auto/log/skip toolbar.')],
 'UI/MemoryDeckView.cs':[('GameUiPalette.Alpha(GameUiPalette.Cream,.94f)','GameUiPalette.White'),('GameUiPalette.Alpha(GameUiPalette.Cream,.98f)','GameUiPalette.White')],
 'Debug/MemoryCombatPlayTest.Presentation.cs':[('GameUiPalette.Alpha(GameUiPalette.Cream,247f/255)','GameUiPalette.White')],
 'Debug/MemoryCombatPlayTest.cs':[('GameUiPalette.Alpha(GameUiPalette.Cream,.94f)','GameUiPalette.White')]
}
for rel,pairs in changes.items():
 p=r/rel;s=p.read_text(encoding='utf-8')
 for a,b in pairs:
  assert a in s,(rel,a);s=s.replace(a,b)
 p.write_text(s,encoding='utf-8')
print('Large panels are opaque white. Standalone prologue toolbar disabled; authored in-game dialogue retains tools.')
