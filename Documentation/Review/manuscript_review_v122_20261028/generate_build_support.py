from pathlib import Path
out=Path(__file__).resolve().parent
old=out.parent/'result_footer_visibility_v122_20261027'
site=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
replacements={
'result_footer_visibility_v122_20261027':out.name,
'WindowsResultFooterBuild':'WindowsManuscriptBuild',
'SitesWebDemoBuildResultFooter':'SitesWebDemoBuildManuscript',
'UDT3_Demo_RC5_v122_ResultFooter':'UDT3_Demo_RC5_v122_Manuscripts',
'WebBuildV122ResultFooter_20261027':'WebBuildV122Manuscripts_20261028',
'PackageV122ResultFooter_20261027':'PackageV122Manuscripts_20261028',
'0.1.3-demo.rc5.v122':'0.1.4-demo.rc5.v122',
'v122-before-result-footer':'v122-before-manuscript-updates',
'sites-web-result-footer-build-report.json':'sites-web-manuscript-build-report.json',
'udt3-result-footer-':'udt3-manuscript-update-'}
def update(value):
    for a,b in replacements.items():value=value.replace(a,b)
    return value
for source,target in [(old/'prepare_builds.py',out/'prepare_builds.py'),(old/'verify-published.mjs',out/'verify-published.mjs'),
    (site/'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuildResultFooter.cs',site/'tools/unity-adapters/Scripts/Editor/SitesWebDemoBuildManuscript.cs')]:
    assert not target.exists(),target
    target.write_text(update(source.read_text(encoding='utf-8-sig')),encoding='utf-8')
print('New clone-only build support prepared; owner sources unchanged.')
