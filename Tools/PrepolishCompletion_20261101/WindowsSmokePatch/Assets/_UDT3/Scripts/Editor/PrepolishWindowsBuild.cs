#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UDT3.UI;
using UDT3.DebugTools;
namespace UDT3.EditorTools
{
    // Explicit private build from the owned audit clone. No scene saves or PlayerSettings API assignments.
    // Only this clone ProjectSettings.asset may be restored to its exact captured pre-build bytes.
    public static class PrepolishWindowsBuild
    {
        public const string Clone="D:/Temp/UDT3TrustQuestAudit_20261020";
        public const string Company="UDT3_AutomatedAudit",Product="C02ResponsibilityConfirm";
        const string Method="UDT3.EditorTools.PrepolishWindowsBuild.Execute";
        const string Typography="Assets/_UDT3/UI/GameTypography.asset";
        const string InputSystemActions="Assets/Settings/InputSystem_Actions.inputactions";
        const string InputSystemActionsGuid="2bcd2660ca9b64942af0de543d8d7100";
        const string InputSystemPreloadLine="  - {fileID: -944628639613478452, guid: "+InputSystemActionsGuid+", type: 3}";
        const string InputSystemBuildProvider="Library/PackageCache/com.unity.inputsystem@7a4e1a2a8194/InputSystem/Editor/Internal/BuildProviderHelpers.cs";
        const string InputSystemPreloadAddSnippet="                var preloadedAssets = PlayerSettings.GetPreloadedAssets();\n                if (preloadedAssets != null && preloadedAssets.IndexOf(assetToPreload) == -1)\n                {\n                    ArrayHelpers.Append(ref preloadedAssets, assetToPreload);\n                    PlayerSettings.SetPreloadedAssets(preloadedAssets);";
        const string InputSystemPreloadRemoveSnippet="            var preloadedAssets = PlayerSettings.GetPreloadedAssets();\n            while (preloadedAssets != null && preloadedAssets.Length > 0)\n            {\n                var index = Array.IndexOf(preloadedAssets, assetAddedByThisProvider);\n                if (index != -1)\n                {\n                    ArrayHelpers.EraseAt(ref preloadedAssets, index);\n                    PlayerSettings.SetPreloadedAssets(preloadedAssets);";
        static bool building;
        static int anchors;
        static readonly string[] Scenes={
            "Assets/_UDT3/Scenes/GameFlow/00_Boot.unity","Assets/_UDT3/Scenes/GameFlow/01_Title.unity",
            "Assets/_UDT3/Scenes/GameFlow/02_CharacterCreation.unity","Assets/_UDT3/Scenes/GameFlow/03_Prologue.unity",
            "Assets/_UDT3/Scenes/GameFlow/04_InGame.unity","Assets/_UDT3/Scenes/InGame/10_Home.unity",
            "Assets/_UDT3/Scenes/InGame/11_Visit.unity","Assets/_UDT3/Scenes/InGame/12_Results.unity",
            "Assets/_UDT3/Scenes/InGame/13_CoreEvents.unity","Assets/_UDT3/Scenes/InGame/14_Combat.unity",
            "Assets/_UDT3/Scenes/InGame/15_Exploration.unity","Assets/_UDT3/Scenes/InGame/16_Quests.unity",
            "Assets/_UDT3/Scenes/InGame/17_SeasonEvents.unity","Assets/_UDT3/Scenes/InGame/18_ReturnEvents.unity"};
        [Serializable] sealed class FileProof {public string path,before,after,postBuild;public bool unchanged,changedDuringBuild;}
        [Serializable] sealed class InputSystemPreloadProof
        {
            public string assetPath,metaPath,metaSha256,assetGuid,providerPath,providerSha256,addSourceSnippet,removeSourceSnippet,failure="";
            public bool assetExists,metaExists,providerExists,metaGuidMatches,addSourceMatches,removeSourceMatches,verified;
            public string scope="Read-only local asset GUID and package source verification. These snippets do not establish why an entry remained after this build.";
        }
        [Serializable] sealed class Receipt
        {
            public string version="PREPOLISH_WINDOWS_BUILD_V3",status="RUNNING",failure="",startedUtc,finishedUtc,project,output,company,product,unityVersion,result,exeSha256;
            public string settingsBeforePath,settingsAfterBuildPath,settingsDiffPath,settingsBeforeSha256,settingsPostBuildSha256,settingsFinalSha256,settingsMutationClassification;
            public bool projectSettingsChangedDuringBuild,settingsMutationAllowed,settingsRestoreAttempted,settingsRestoredExact,settingsApiAssignments=false;
            public string scope="Private Windows64 FullAlpha build only. Player execution is a separate opt-in smoke and is not asserted by a build PASS.";
            public string injection="One inactive smoke/typography anchor in the disposable Boot build copy only; no source scene save.";
            public string[] scenes,extraScriptingDefines;public int sceneCount,inactiveBootAnchors,errors,warnings;public long bytes;public double seconds;
            public bool sourceScenesUnchanged,projectSettingsUnchanged,publicDeployment=false,playerExecutionVerified=false;
            public List<FileProof> protectedFiles=new List<FileProof>();
            public InputSystemPreloadProof inputSystemPreloadProof;
        }
        static void Need(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
        public static void Execute()
        {
            RequireClone();string output=ValidateOutput(Argument("-udt3-prepolish-build-output"));
            var r=new Receipt{startedUtc=DateTime.UtcNow.ToString("o"),project=Clone,output=output,company=Application.companyName,product=Application.productName,unityVersion=Application.unityVersion,extraScriptingDefines=new[]{"UDT3_FULL_ALPHA"}};
            string folder=Path.GetDirectoryName(output);Directory.CreateDirectory(folder);string report=Path.Combine(folder,"prepolish-windows-build.json");
            string evidence=Path.Combine(folder,"source-evidence");Directory.CreateDirectory(evidence);
            string exactSettings=Path.Combine(Clone,"ProjectSettings/ProjectSettings.asset");byte[] settingsBytes=File.ReadAllBytes(exactSettings);
            r.settingsBeforePath=Path.Combine(evidence,"ProjectSettings.before.asset");r.settingsAfterBuildPath=Path.Combine(evidence,"ProjectSettings.after-build.asset");r.settingsDiffPath=Path.Combine(evidence,"ProjectSettings.diff.txt");
            r.settingsBeforeSha256=HashBytes(settingsBytes);File.WriteAllBytes(r.settingsBeforePath,settingsBytes);
            string[] settings=Directory.GetFiles(Path.Combine(Clone,"ProjectSettings"),"*",SearchOption.TopDirectoryOnly).Select(Path.GetFullPath).OrderBy(x=>x,StringComparer.Ordinal).ToArray();int exit=1;bool succeeded=false;
            try
            {
                var configured=EditorBuildSettings.scenes;
                Need(configured.Length==14&&configured.All(x=>x.enabled)&&configured.Select(x=>x.path).SequenceEqual(Scenes),"Original14 enabled Boot-first scenes required");
                r.scenes=configured.Select(x=>x.path).ToArray();r.sceneCount=r.scenes.Length;
                var files=settings.Concat(Scenes.Select(x=>Path.Combine(Clone,x))).Concat(Scenes.Select(x=>Path.Combine(Clone,x+".meta")))
                    .Concat(new[]{Path.Combine(Clone,Typography),Path.Combine(Clone,Typography+".meta"),Path.Combine(Clone,"Assets/_UDT3/Scripts/Runtime/GameReleaseProfile.cs")}).Distinct(StringComparer.OrdinalIgnoreCase);
                foreach(string f in files){Need(File.Exists(f),"Protected source missing: "+f);r.protectedFiles.Add(new FileProof{path=f,before=Hash(f)});}
                File.WriteAllText(report,JsonUtility.ToJson(r,true));
                BuildReport result;building=true;anchors=0;
                try{result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=r.scenes,locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None,extraScriptingDefines=new[]{"UDT3_FULL_ALPHA"}});}
                finally{building=false;}
                r.result=result.summary.result.ToString();r.errors=result.summary.totalErrors;r.warnings=result.summary.totalWarnings;r.bytes=(long)result.summary.totalSize;r.seconds=result.summary.totalTime.TotalSeconds;r.inactiveBootAnchors=anchors;
                Need(result.summary.result==BuildResult.Succeeded&&File.Exists(output)&&new FileInfo(output).Length>0,"Windows FullAlpha build failed");
                Need(Directory.Exists(Path.Combine(folder,Path.GetFileNameWithoutExtension(output)+"_Data")),"Player data directory missing");
                r.exeSha256=Hash(output);Need(anchors==1,"Exactly one inactive Boot copy anchor required");succeeded=true;
            }
            catch(Exception e){r.failure=e.ToString();Debug.LogException(e);}
            finally
            {
                try
                {
                    foreach(var f in r.protectedFiles){f.postBuild=File.Exists(f.path)?Hash(f.path):"MISSING";f.changedDuringBuild=f.before!=f.postBuild;}
                    CaptureAndRestoreExactSettings(r,exactSettings,settingsBytes);
                    Verify(r,settings);
                    Need(r.sourceScenesUnchanged&&r.projectSettingsUnchanged&&r.settingsRestoredExact,"Protected source/settings were not preserved exactly");
                    Need(r.settingsMutationAllowed,"Unexplained temporary PlayerSettings mutation; inspect captured before/after/diff. Guard retained.");
                    if(succeeded){r.status=r.projectSettingsChangedDuringBuild?"BUILD_PASS_SOURCE_RESTORED_PLAYER_NOT_YET_RUN":"BUILD_PASS_PLAYER_NOT_YET_RUN";exit=0;}
                    else r.status="FAIL";
                }
                catch(Exception e){r.status="FAIL";r.failure+="\n"+e;exit=1;}
                r.finishedUtc=DateTime.UtcNow.ToString("o");File.WriteAllText(report,JsonUtility.ToJson(r,true));EditorApplication.Exit(exit);
            }
        }
        internal static void Process(Scene scene)
        {
            if(!building)return;RequireClone(false);
            Need(BuildPipeline.isBuildingPlayer,"Build callback outside a player build");if(scene.path!=Scenes[0])return;
            Need(anchors==0,"Duplicate Boot smoke anchor");
            var fonts=AssetDatabase.LoadAssetAtPath<GameTypography>(Typography);Need(fonts!=null,"Typography anchor missing");fonts.Validate();
            var go=new GameObject("Private Prepolish Smoke - inactive build-copy anchor");go.SetActive(false);SceneManager.MoveGameObjectToScene(go,scene);
            go.AddComponent<PrepolishWindowsPlayerSmoke>().auditTypography=fonts;anchors++;
        }
        static void CaptureAndRestoreExactSettings(Receipt r,string target,byte[] original)
        {
            string exact=Path.GetFullPath(Path.Combine(Clone,"ProjectSettings/ProjectSettings.asset"));
            Need(Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/')==Clone&&Path.GetFullPath(target)==exact,"Exact owned clone settings restore target required");
            NoReparse(Path.GetDirectoryName(exact));Need(!File.Exists(exact)||(File.GetAttributes(exact)&FileAttributes.ReparsePoint)==0,"Settings file cannot be a reparse point");Need(HashBytes(original)==r.settingsBeforeSha256,"Captured original settings bytes changed");
            byte[] after=null;
            try
            {
                after=File.Exists(exact)?File.ReadAllBytes(exact):Array.Empty<byte>();
                r.settingsPostBuildSha256=File.Exists(exact)?HashBytes(after):"MISSING";r.projectSettingsChangedDuringBuild=r.settingsPostBuildSha256!=r.settingsBeforeSha256;
                File.WriteAllBytes(r.settingsBeforePath,original);File.WriteAllBytes(r.settingsAfterBuildPath,after);
                r.inputSystemPreloadProof=CaptureInputSystemPreloadProof();
                r.settingsMutationClassification=ClassifySettingsMutation(original,after,r.inputSystemPreloadProof.verified);
                r.settingsMutationAllowed=r.settingsMutationClassification=="NO_CHANGE"||r.settingsMutationClassification=="UTF8_BOM_OR_LINE_ENDINGS_ONLY"||r.settingsMutationClassification=="DECLARED_UDT3_FULL_ALPHA_DEFINE_ONLY"||r.settingsMutationClassification=="VERIFIED_INPUT_SYSTEM_GLOBAL_ACTION_PRELOAD_ONLY";
                File.WriteAllText(r.settingsDiffPath,SettingsDiff(original,after,r),new UTF8Encoding(false));
            }
            finally
            {
                // Never restore production or another settings file. No PlayerSettings setter/AssetDatabase save is used.
                if(!File.Exists(exact)||!File.ReadAllBytes(exact).SequenceEqual(original))
                {r.settingsRestoreAttempted=true;File.WriteAllBytes(exact,original);}
                r.settingsFinalSha256=Hash(exact);r.settingsRestoredExact=r.settingsFinalSha256==r.settingsBeforeSha256&&File.ReadAllBytes(exact).SequenceEqual(original);
                Need(r.settingsRestoredExact,"Original clone ProjectSettings.asset bytes were not restored");
            }
        }
        static string NormalizedText(byte[] data)=>Encoding.UTF8.GetString(data).TrimStart('\uFEFF').Replace("\r\n","\n").Replace('\r','\n');
        static InputSystemPreloadProof CaptureInputSystemPreloadProof()
        {
            var p=new InputSystemPreloadProof{assetPath=Path.Combine(Clone,InputSystemActions),metaPath=Path.Combine(Clone,InputSystemActions+".meta"),providerPath=Path.Combine(Clone,InputSystemBuildProvider)};
            try
            {
                p.assetExists=File.Exists(p.assetPath);p.metaExists=File.Exists(p.metaPath);p.providerExists=File.Exists(p.providerPath);
                if(p.metaExists)
                {
                    byte[] meta=File.ReadAllBytes(p.metaPath);p.metaSha256=HashBytes(meta);
                    string[] guidLines=NormalizedText(meta).Split('\n').Where(x=>x.StartsWith("guid:",StringComparison.Ordinal)).ToArray();
                    p.assetGuid=guidLines.Length==1?guidLines[0].Substring("guid:".Length).Trim():"";
                    p.metaGuidMatches=guidLines.Length==1&&guidLines[0]=="guid: "+InputSystemActionsGuid;
                }
                if(p.providerExists)
                {
                    byte[] provider=File.ReadAllBytes(p.providerPath);p.providerSha256=HashBytes(provider);string source=NormalizedText(provider);
                    p.addSourceMatches=source.Contains(InputSystemPreloadAddSnippet);p.removeSourceMatches=source.Contains(InputSystemPreloadRemoveSnippet);
                    if(p.addSourceMatches)p.addSourceSnippet=InputSystemPreloadAddSnippet;
                    if(p.removeSourceMatches)p.removeSourceSnippet=InputSystemPreloadRemoveSnippet;
                }
                // The receipt verifies both official helper operations; it does not infer a cleanup failure cause.
                p.verified=p.assetExists&&p.metaExists&&p.providerExists&&p.metaGuidMatches&&p.addSourceMatches&&p.removeSourceMatches;
                if(!p.verified)p.failure="Required local InputSystem asset GUID or package add/removal source evidence did not match.";
            }
            catch(Exception e){p.verified=false;p.failure=e.ToString();}
            return p;
        }
        static string ClassifySettingsMutation(byte[] before,byte[] after,bool inputSystemPreloadEvidenceVerified)
        {
            if(before.SequenceEqual(after))return "NO_CHANGE";
            string a=NormalizedText(before),b=NormalizedText(after);if(a==b)return "UTF8_BOM_OR_LINE_ENDINGS_ONLY";
            if(IsExactInputSystemPreloadAddition(before,after))return inputSystemPreloadEvidenceVerified?"VERIFIED_INPUT_SYSTEM_GLOBAL_ACTION_PRELOAD_ONLY":"INPUT_SYSTEM_GLOBAL_ACTION_PRELOAD_EVIDENCE_MISSING";
            if(ExtractDefines(a,out var restA,out var mapA)&&ExtractDefines(b,out var restB,out var mapB)&&restA==restB)
            {
                var keys=new HashSet<string>(mapA.Keys,StringComparer.Ordinal);keys.Add("Standalone");
                if(keys.SetEquals(mapB.Keys))
                {
                    bool valid=true;
                    foreach(string key in keys)
                    {
                        var expected=new HashSet<string>(mapA.TryGetValue(key,out var old)?old.Split(';').Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Trim()):Array.Empty<string>(),StringComparer.Ordinal);
                        if(key=="Standalone")expected.Add("UDT3_FULL_ALPHA");
                        var actual=new HashSet<string>(mapB[key].Split(';').Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Trim()),StringComparer.Ordinal);
                        valid&=expected.SetEquals(actual);
                    }
                    if(valid)return "DECLARED_UDT3_FULL_ALPHA_DEFINE_ONLY";
                }
            }
            return "UNEXPLAINED_SETTING_CHANGE";
        }
        static bool IsExactInputSystemPreloadAddition(byte[] before,byte[] after)
        {
            const string empty="  preloadedAssets: []",header="  preloadedAssets:";
            string[] a=NormalizedText(before).Split('\n'),b=NormalizedText(after).Split('\n');
            int index=Array.IndexOf(a,empty);
            if(index<0||a.Count(x=>x.StartsWith(header,StringComparison.Ordinal))!=1||b.Count(x=>x.StartsWith(header,StringComparison.Ordinal))!=1)return false;
            if(b.Length!=a.Length+1||b[index]!=header||b[index+1]!=InputSystemPreloadLine)return false;
            for(int i=0;i<a.Length;i++)if(i!=index&&a[i]!=b[i<index?i:i+1])return false;
            // Only this one raw replacement is allowed; BOM, line-ending, define, or other field combinations fail.
            try
            {
                var utf8=new UTF8Encoding(false,true);string raw=utf8.GetString(before);int start=raw.IndexOf(empty,StringComparison.Ordinal),end=start+empty.Length;
                string newline=raw.Substring(end).StartsWith("\r\n",StringComparison.Ordinal)?"\r\n":end<raw.Length&&(raw[end]=='\n'||raw[end]=='\r')?raw[end].ToString():"";
                if(start<0||newline.Length==0)return false;
                string expected=raw.Substring(0,start)+header+newline+InputSystemPreloadLine+raw.Substring(end);
                return utf8.GetBytes(expected).SequenceEqual(after);
            }
            catch(DecoderFallbackException){return false;}
        }
        static bool ExtractDefines(string text,out string rest,out Dictionary<string,string> map)
        {
            rest="";map=new Dictionary<string,string>(StringComparer.Ordinal);string[] lines=text.Split('\n');
            int start=Array.FindIndex(lines,l=>l.StartsWith("  scriptingDefineSymbols:",StringComparison.Ordinal));if(start<0)return false;
            int end=start+1;while(end<lines.Length&&lines[end].StartsWith("    ",StringComparison.Ordinal))end++;
            string inline=lines[start].Substring("  scriptingDefineSymbols:".Length).Trim();if(inline!=""&&inline!="{}")return false;
            for(int i=start+1;i<end;i++)
            {
                string line=lines[i].Trim();int colon=line.IndexOf(':');if(colon<=0)return false;
                string key=line.Substring(0,colon).Trim(),value=line.Substring(colon+1).Trim().Trim('"','\'');if(map.ContainsKey(key))return false;map.Add(key,value);
            }
            rest=string.Join("\n",lines.Take(start).Concat(lines.Skip(end)));return true;
        }
        static string SettingsDiff(byte[] before,byte[] after,Receipt r)
        {
            var text=new StringBuilder().AppendLine("Before SHA256: "+r.settingsBeforeSha256).AppendLine("After-build SHA256: "+r.settingsPostBuildSha256).AppendLine("Classification: "+r.settingsMutationClassification)
                .AppendLine("Exact raw byte snapshots are preserved alongside this normalized-line diff.")
                .AppendLine("Before bytes="+before.Length+" after bytes="+after.Length+"; before CR="+before.Count(x=>x==13)+" after CR="+after.Count(x=>x==13));
            string[] a=NormalizedText(before).Split('\n'),b=NormalizedText(after).Split('\n');int[,] lcs=new int[a.Length+1,b.Length+1];
            for(int i=a.Length-1;i>=0;i--)for(int j=b.Length-1;j>=0;j--)lcs[i,j]=a[i]==b[j]?lcs[i+1,j+1]+1:Math.Max(lcs[i+1,j],lcs[i,j+1]);
            int x=0,y=0;while(x<a.Length||y<b.Length)
            {
                if(x<a.Length&&y<b.Length&&a[x]==b[y]){x++;y++;}
                else if(y<b.Length&&(x==a.Length||lcs[x,y+1]>=lcs[x+1,y])){text.AppendLine("+ after:"+(y+1)+" "+b[y]);y++;}
                else{text.AppendLine("- before:"+(x+1)+" "+a[x]);x++;}
            }
            if(NormalizedText(before)==NormalizedText(after))text.AppendLine("No normalized text difference; inspect BOM/line-ending/raw-byte proof.");return text.ToString();
        }
        static void Verify(Receipt r,string[] settings)
        {
            foreach(var f in r.protectedFiles){f.after=File.Exists(f.path)?Hash(f.path):"MISSING";f.unchanged=f.before==f.after;}
            var current=Directory.GetFiles(Path.Combine(Clone,"ProjectSettings"),"*",SearchOption.TopDirectoryOnly).Select(Path.GetFullPath).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
            r.projectSettingsUnchanged=current.SequenceEqual(settings)&&r.protectedFiles.Where(x=>x.path.Replace('\\','/').Contains("/ProjectSettings/")).All(x=>x.unchanged);
            r.sourceScenesUnchanged=r.protectedFiles.Count>0&&r.protectedFiles.Where(x=>!x.path.Replace('\\','/').Contains("/ProjectSettings/")).All(x=>x.unchanged);
        }
        static void RequireClone(bool checkSceneDirty=true)
        {
            Need(Application.isBatchMode&&!Application.isPlaying&&Application.platform==RuntimePlatform.WindowsEditor&&Application.companyName==Company&&Application.productName==Product,"Owned Windows batch clone identity required");
            Need(Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/')==Clone,"Exact owned audit clone required");
            Need(Argument("-executeMethod")==Method,"Explicit build executeMethod required");
            NoReparse(Clone);if(checkSceneDirty)for(int i=0;i<SceneManager.sceneCount;i++)Need(!SceneManager.GetSceneAt(i).isDirty,"Dirty source scene must not be built");
        }
        static string ValidateOutput(string value)
        {
            Need(value.Replace('\\','/').StartsWith("D:/Temp/UDT3PrepolishPrivateBuild_",StringComparison.Ordinal)&&!value.Contains("..")&&value.IndexOfAny(new[]{'\r','\n','\0'})<0,"Private fresh D:/Temp build directory required");
            string path=Path.GetFullPath(value),folder=Path.GetDirectoryName(path);
            Need(Path.GetExtension(path).Equals(".exe",StringComparison.OrdinalIgnoreCase),"Explicit exe output required");NoReparse(folder);
            Need(!File.Exists(path)&&(!Directory.Exists(folder)||Directory.GetFileSystemEntries(folder).Length==0),"Preserve earlier artifacts: use a fresh empty output directory");return path;
        }
        static void NoReparse(string path){for(var d=new DirectoryInfo(Path.GetFullPath(path));d!=null;d=d.Parent)if(d.Exists)Need((d.Attributes&FileAttributes.ReparsePoint)==0,"No reparse points in build output");}
        static string Argument(string name){string[] a=Environment.GetCommandLineArgs();Need(a.Count(x=>x==name)==1,"Exactly one "+name+" required");int i=Array.IndexOf(a,name);Need(i+1<a.Length&&!a[i+1].StartsWith("-",StringComparison.Ordinal),"Missing "+name);return a[i+1];}
        static string HashBytes(byte[] bytes){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();}
        static string Hash(string p){using(var s=SHA256.Create())using(var f=File.OpenRead(p))return BitConverter.ToString(s.ComputeHash(f)).Replace("-","").ToLowerInvariant();}
    }
    public sealed class PrepolishWindowsBuildSceneProcessor:IProcessSceneWithReport
    {public int callbackOrder=>9999;public void OnProcessScene(Scene scene,BuildReport report)=>PrepolishWindowsBuild.Process(scene);}
}
#endif
