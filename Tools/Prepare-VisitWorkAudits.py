from pathlib import Path
import re,uuid
root=Path(__file__).resolve().parent.parent
editor=root/'Assets/_UDT3/Scripts/Editor'
for p in editor.glob('*.cs'):
    s=p.read_text(encoding='utf-8-sig');old=s
    s=re.sub(r'CurrentSaveVersion(\s*)==(\s*)11',r'CurrentSaveVersion\1==\g<2>12',s)
    s=re.sub(r'SaveVersion:11(?![0-9])','SaveVersion:12',s).replace('SaveVersion 11','SaveVersion 12')
    if p.name=='RoutineDialogueAudit.cs':s=s.replace('\\\\s*11','\\\\s*12')
    if p.name=='VisitAbsenceAudit.cs':
        s=s.replace('old.SaveVersion==11','old.SaveVersion==RunState.CurrentSaveVersion')
        s=s.replace('Replace("\\"saveVersion\\":11",','Replace("\\"saveVersion\\":"+RunState.CurrentSaveVersion,')
    if p.name=='PlanXpSettlementAudit.cs':
        s=s.replace('Fields(typeof(RunState), "visitAbsences",','Fields(typeof(RunState), "visitPrelude", "visitAbsences",')
    if s!=old:p.write_text(s,encoding='utf-8')
p=root/'Tools/Run-GaiusFirstVisitAudit.ps1';s=p.read_text(encoding='utf-8-sig')
s=s.replace("'absence-play')][string]","'absence-play','work-foundation','work-play')][string]")
if "'work-foundation' =" not in s:
    s=s.replace('$methods = @{',"$methods = @{\n    'work-foundation' = 'UDT3.EditorTools.VisitPreludeAudit.Execute'\n    'work-play' = 'UDT3.EditorTools.VisitWorkPlayAudit.Execute'")
    s=s.replace('$markers = @{',"$markers = @{\n    'work-foundation' = 'VISIT PRELUDE AUDIT PASS'\n    'work-play' = 'VISIT WORK PLAY AUDIT PASS'")
s=s.replace("'npc-auto-foundation')) { $argsList", "'npc-auto-foundation','work-foundation')) { $argsList")
s=s.replace("'npc-auto-play','absence-play'))", "'npc-auto-play','absence-play','work-play'))")
p.write_text(s,encoding='utf-8')
for p in editor.glob('*.cs'):
    meta=Path(str(p)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
