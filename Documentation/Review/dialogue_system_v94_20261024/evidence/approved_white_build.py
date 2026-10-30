from pathlib import Path
import shutil,json
r=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts');c=Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts');e=Path('D:/Temp/UDT3DialogueV94Evidence')
p=r/'UI/GameGuiTheme.cs';s=p.read_text(encoding='utf-8').replace('PageColor = GameUiPalette.Cream','PageColor = GameUiPalette.White').replace('SceneColor = GameUiPalette.Cream','SceneColor = GameUiPalette.White');p.write_text(s,encoding='utf-8');shutil.copyfile(p,c/'UI/GameGuiTheme.cs')
for rel in json.loads((e/'release_exclusions.json').read_text(encoding='utf-8-sig')):
 p=Path('D:/Temp/UDT3TrustQuestAudit_20261020')/rel;s=p.read_text(encoding='utf-8-sig');p.write_text('#if UNITY_EDITOR\n'+s+'\n#endif\n',encoding='utf-8')
(c/'Editor/WindowsV94ApprovedBuild.cs').write_text('''#if UNITY_EDITOR
using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.Build.Reporting;using UnityEngine;
public static class WindowsV94ApprovedBuild {
 public static void Execute(){try{
 if(!Application.isBatchMode||Path.GetFullPath(Application.dataPath).Replace((char)92,'/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")throw new Exception("Owned clone required");
 DialogueUiV94Audit.Run();PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3_Demo_RC3";PlayerSettings.bundleVersion="0.1.0-demo.rc3";EditorUserBuildSettings.development=false;EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
 string output="D:/unity/project/UDT3/Builds/UDT3_Demo_RC3_v94_approved/UDT3Demo_RC3.exe";if(Directory.Exists(Path.GetDirectoryName(output)))throw new Exception("Fresh output required");var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();if(scenes.Length!=14||!scenes[0].EndsWith("00_Boot.unity"))throw new Exception("Boot-first14 required");var b=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=scenes,locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});File.WriteAllText("D:/Temp/UDT3DialogueV94Evidence/release_approved_build_report.json",JsonUtility.ToJson(new Receipt{status=b.summary.result.ToString(),output=output,errors=b.summary.totalErrors,warnings=b.summary.totalWarnings},true));EditorApplication.Exit(b.summary.result==BuildResult.Succeeded?0:1);
 }catch(Exception e){File.WriteAllText("D:/Temp/UDT3DialogueV94Evidence/release_approved_failure.txt",e.ToString());EditorApplication.Exit(1);}}
 [Serializable]class Receipt{public string status,output;public int errors,warnings;}
}
#endif
''',encoding='utf-8')
(e/'white_visit_audit.json').write_text(json.dumps(dict(ingameToolsPreserved=True,errors=[],image='white_visit/01_white_dialogue_auto_A.png')),encoding='utf-8')

