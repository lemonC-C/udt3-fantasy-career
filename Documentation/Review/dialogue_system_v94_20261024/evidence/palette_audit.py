from pathlib import Path
import json,re,hashlib
r=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');e=Path('D:/Temp/UDT3DialogueV94Evidence');b=e/'palette_before'
checks={}
s=(r/'UI/GameUiPalette.cs').read_text(encoding='utf-8')
checks['five_exact_base_colors']=all(x in s for x in ['0,0,0,255','255,255,255,255','16,152,247,255','255,245,213,255','25,42,81,255'])
checks['large_panels_opaque_white']='PanelColor = GameUiPalette.White' in (r/'UI/GameGuiTheme.cs').read_text(encoding='utf-8')
checks['standalone_prologue_has_no_toolbar']='if(!sequenceMode)return;' in (r/'UI/PrologueScreenView.cs').read_text(encoding='utf-8')
checks['page_background_white']='PageColor = GameUiPalette.White' in (r/'UI/GameGuiTheme.cs').read_text(encoding='utf-8')
checks['reduced_blur_radius']='BlurRadius=2' in (r/'UI/DialogueChoiceBackdrop.cs').read_text(encoding='utf-8')
checks['auto_A_circular_arrow']='central A enclosed by a circular arrow' in (r/'UI/DialogueVisuals.cs').read_text(encoding='utf-8')
for rel,patterns in {
 'UI/MemoryDeckView.cs':[r'private static Color BorderColor.*?(?=private|public)',r'image.color=new Color\(.91f,.23f,.25f\)'],
 'Debug/HalfMonthPlanPlayTest.Home.cs':[r'if\(homeFamiliarityFill==null\).*?;'],
 'Debug/HalfMonthPlanPlayTest.cs':[r'private static readonly Color\[\] fatigueColors.*?};',r'Color32\[\] colors =.*?};'],
 'Debug/MemoryCombatPlayTest.Presentation.cs':[r'private static readonly Color\[\] ActionAccents.*?};']
}.items():
 old=(b/rel).read_text(encoding='utf-8-sig');new=(r/rel).read_text(encoding='utf-8')
 for i,p in enumerate(patterns):
  a=re.search(p,old,re.S);z=re.search(p,new,re.S)
  if a:checks[rel+':semantic:'+str(i)]=bool(z and a.group()==z.group())
assert all(checks.values()),checks
(e/'palette_source_audit.json').write_text(json.dumps({'pass':True,'checks':checks},ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(checks,ensure_ascii=False,indent=2))
