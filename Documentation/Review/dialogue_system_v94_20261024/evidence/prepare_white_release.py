from pathlib import Path
c=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts')
p=c/'Debug/WindowsV94Probe.cs';p.unlink()
if p.with_suffix('.cs.meta').exists():p.with_suffix('.cs.meta').unlink()
p=c/'Editor/WindowsV94ReleaseBuild.cs';s=p.read_text(encoding='utf-8').replace('UDT3_Demo_RC3_v94_final/','UDT3_Demo_RC3_v94_white/').replace('release_final_build_report.json','release_white_build_report.json');p.write_text(s,encoding='utf-8')
