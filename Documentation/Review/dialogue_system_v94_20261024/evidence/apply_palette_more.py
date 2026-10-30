exec(open('D:/Temp/UDT3DialogueV94Evidence/apply_palette.py',encoding='utf-8-sig').read().split("(root/'UI/GameUiPalette.cs')")[0])
edit('Debug/HalfMonthPlanPlayTest.Home.cs', [('Color[] colors={new Color(.67f,.87f,.83f),new Color(.73f,.83f,.95f),new Color(.97f,.84f,.71f),new Color(.95f,.76f,.82f),new Color(.84f,.80f,.94f)};','Color[] colors={GameUiPalette.Cream,GameUiPalette.Cream,GameUiPalette.Cream,GameUiPalette.Cream,GameUiPalette.Cream};'),('new Color(.16f,.25f,.24f)','GameUiPalette.Navy')])
edit('Debug/HalfMonthPlanPlayTest.HomeIcons.cs',[('new Color(.24f,.43f,.39f)','GameUiPalette.Navy'),('new Color(.24f,.43f,.39f,coverage*.25f)','GameUiPalette.Alpha(GameUiPalette.Navy,coverage*.25f)')])
edit('Debug/MemoryCombatPlayTest.Presentation.cs',[
 ('new Color(.22f,.28f,.21f,.075f)','GameUiPalette.Alpha(GameUiPalette.Black,.075f)'),('new Color32(255,253,247,247)','GameUiPalette.Alpha(GameUiPalette.Cream,247f/255)'),('new Color32(218,220,204,235)','GameUiPalette.Alpha(GameUiPalette.Navy,.25f)'),('new Color32(224,229,216,255)','GameUiPalette.Alpha(GameUiPalette.Navy,.16f)'),('new Color32(214,225,204,80)','GameUiPalette.Alpha(GameUiPalette.Cream,80f/255)'),
 ('primaryCombatButton=PresentationButton(new Color32(121,158,120,255),new Color32(137,173,133,255),new Color32(102,140,103,255),new Color32(105,141,103,255));','primaryCombatButton=PresentationButton(GameUiPalette.Navy,GameUiPalette.Blue,GameUiPalette.Blue,GameUiPalette.Navy);'),
 ('axisSurfaces[i]=PresentationButton(Color.Lerp(Color.white,accent,.055f),Color.Lerp(Color.white,accent,.23f),Color.Lerp(Color.white,accent,.32f),Color.Lerp(Color.white,accent,.55f));','axisSurfaces[i]=PresentationButton(GameUiPalette.Cream,GameUiPalette.White,GameUiPalette.White,GameUiPalette.Alpha(GameUiPalette.Navy,.25f));'),
 ('chosenAxisSurfaces[i]=PresentationButton(Color.Lerp(Color.white,accent,.21f),Color.Lerp(Color.white,accent,.3f),Color.Lerp(Color.white,accent,.38f),accent,1.8f);','chosenAxisSurfaces[i]=PresentationButton(GameUiPalette.White,GameUiPalette.Cream,GameUiPalette.White,GameUiPalette.Blue,1.8f);')])
p=root/'Debug/MemoryCombatPlayTest.cs';s=p.read_text(encoding='utf-8-sig')
replacements=[('new Color32(51,65,55,255)','GameUiPalette.Navy'),('new Color32(104,116,100,255)','GameUiPalette.Alpha(GameUiPalette.Navy,.72f)'),('new Color32(255,253,248,238)','GameUiPalette.Alpha(GameUiPalette.Cream,.94f)'),('new Color32(246,243,235,255)','GameUiPalette.Cream'),('new Color32(245,243,234,255)','GameUiPalette.Cream')]
import re
# Base button surfaces only. Existing meter fill colors stay unchanged.
for line in s.splitlines():
 if 'ButtonStyle(' in line or '=PresentationButton(' in line:
  new=re.sub(r'new Color32\([^)]*\)', 'GameUiPalette.Cream', line)
  if 'selectedButton=' in new:new=new.replace('GameUiPalette.Cream,1.8f','GameUiPalette.Blue,1.8f')
  if new!=line:replacements.append((line,new))
edit('Debug/MemoryCombatPlayTest.cs',replacements)
print('Home, icons and battle base surfaces updated; semantic fills preserved.')
