from pathlib import Path
p=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts/Debug/WindowsV94Probe.cs');assert str(p).startswith('D:\\Temp\\UDT3TrustQuestAudit_20261020\\');p.unlink()
if p.with_suffix('.cs.meta').exists():p.with_suffix('.cs.meta').unlink()
p=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts/Editor/WindowsV94ReleaseBuild.cs');s=p.read_text(encoding='utf-8-sig').replace('UDT3_Demo_RC3_v94/','UDT3_Demo_RC3_v94_palette/').replace('release_build_report.json','release_palette_build_report.json');p.write_text(s,encoding='utf-8')
