#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UDT3.UI;
using Object=UnityEngine.Object;

namespace UDT3.EditorTools
{
    /// <summary>Owned-clone-only media extraction. The original project is never opened for writing.</summary>
    public static class ProgressiveWebBuild
    {
        const string Clone="D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive";
        const string Review="D:/unity/project/UDT3/Review/web_progressive_start_20261029";
        const string Output="D:/CodexData/temp/UDT3-Sites-Web-20261019/WebBuildProgressive_20261029";
        const string MediaOutput="D:/CodexData/temp/UDT3-Sites-Web-20261019/ProgressiveMedia_20261029";
        const string ManifestPath="Assets/_UDT3/Resources/WebProgressiveMediaManifest.asset";
        const string MovedRoot="Assets/_WebProgressiveMedia";
        [Serializable] public sealed class Candidate
        {
            public string guid,originalPath,path,group,resourcePath,sourceSha256;
            public long sourceBytes;
        }
        [Serializable] public sealed class Keep { public string path,reason; }
        [Serializable] public sealed class OwnerSnapshot { public string owner,hash; }
        [Serializable] public sealed class PropertyDelta { public string owner,property,before,after; }
        [Serializable] public sealed class DeltaReport { public List<PropertyDelta> changes=new List<PropertyDelta>(); }
        [Serializable] public sealed class OwnerDiagnostic
        {
            public string path,ownerName,type,oldId,currentId;public int bindingCount;public bool alive,allBindingOwnersMatch;
        }
        [Serializable] public sealed class OwnerDiagnosticReport { public List<OwnerDiagnostic> owners=new List<OwnerDiagnostic>(); }
        sealed class OwnerCapture
        {
            public Object owner;public string path,name,type;public int bindingStart,bindingCount;
            public Dictionary<string,string> values;
        }
        [Serializable] public sealed class WireGroup
        {
            public string id,url,file,hash,sha256; public uint crc; public long bytes,rawBytes;
        }
        [Serializable] public sealed class WireManifest
        {
            public int schemaVersion=1; public string[] startupGroups={"prologue"};
            public List<WireGroup> groups=new List<WireGroup>();
        }
        [Serializable] public sealed class Receipt
        {
            public string status="STARTED",project,output=Output,failure,startedUtc,finishedUtc;
            public string gameVersion="0.1.4-demo.rc5.v122";
            public bool built,saveIdentityPreserved,sourceMediaUnchanged,nonMediaSerializedValuesPreserved,selectedMediaAbsentFromBase;
            public int scenes,remoteMediaFiles,mediaEntries,assetBindings,sceneBindings,errors,warnings;
            public long baseBytes,remoteBytes,startupBytes; public double buildSeconds;
            public List<Candidate> candidates=new List<Candidate>(); public List<Keep> keptInBase=new List<Keep>();
            public List<OwnerSnapshot> protectedAssetValues=new List<OwnerSnapshot>();
            public List<WireGroup> groups=new List<WireGroup>(); public string[] baseDependencies,messages;
        }
        static Receipt receipt;
        static Dictionary<string,Candidate> candidates;
        static HashSet<string> critical=new HashSet<string>(StringComparer.Ordinal);
        static Dictionary<string,WebProgressiveMediaManifest.MediaEntry> mediaByIdentity;
        static readonly Dictionary<string,HashSet<string>> skippedProperties=new Dictionary<string,HashSet<string>>(StringComparer.Ordinal);
        static readonly Dictionary<string,string> protectedBefore=new Dictionary<string,string>(StringComparer.Ordinal);
        static readonly Dictionary<string,OwnerCapture> protectedOwners=new Dictionary<string,OwnerCapture>(StringComparer.Ordinal);

        public static void Execute()
        {
            string project=Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/');
            if(!Application.isBatchMode || project!=Clone || EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)
                throw new InvalidOperationException("Progressive build is restricted to the owned batch WebGL clone.");
            Directory.CreateDirectory(Review);
            receipt=new Receipt{project=project,startedUtc=DateTime.UtcNow.ToString("o")}; int exit=1;
            try
            {
                string[] scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
                Require(scenes.Length==14,"Preserve the fourteen registered scenes.");receipt.scenes=scenes.Length;
                Require(!File.Exists(Path.Combine(Output,"index.html")),"Do not overwrite a successful build.");
                PlayerSettings.companyName="DefaultCompany";PlayerSettings.productName="UDT3";PlayerSettings.bundleVersion=receipt.gameVersion;
                PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;PlayerSettings.WebGL.decompressionFallback=true;
                PlayerSettings.WebGL.template="APPLICATION:Default";PlayerSettings.WebGL.dataCaching=true;
                PlayerSettings.WebGL.showDiagnostics=false;PlayerSettings.WebGL.debugSymbolMode=WebGLDebugSymbolMode.Off;
                PlayerSettings.stripEngineCode=true;PlayerSettings.defaultWebScreenWidth=1920;PlayerSettings.defaultWebScreenHeight=1080;
                var existing=AssetDatabase.LoadAssetAtPath<WebProgressiveMediaManifest>(ManifestPath);
                if(existing==null)existing=Extract(scenes);
                else
                {
                    string transform=Path.Combine(Review,"progressive-transform-report.json");
                    Require(File.Exists(transform),"An unowned progressive manifest already exists.");
                    receipt=JsonUtility.FromJson<Receipt>(File.ReadAllText(transform));
                    Require(receipt.status=="TRANSFORM_PASS" && receipt.project==project,"Only this completed transform may be rebuilt.");
                    receipt.startedUtc=DateTime.UtcNow.ToString("o");receipt.status="BUILD_RETRY";
                }
                Directory.CreateDirectory(Output);
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=scenes,locationPathName=Output,target=BuildTarget.WebGL,
                    subtarget=(int)WebGLTextureSubtarget.DXT,options=BuildOptions.None});
                Require(report!=null,"BuildPipeline returned no report.");
                receipt.built=report.summary.result==BuildResult.Succeeded;receipt.errors=(int)report.summary.totalErrors;
                receipt.warnings=(int)report.summary.totalWarnings;receipt.buildSeconds=report.summary.totalTime.TotalSeconds;
                receipt.messages=report.steps.SelectMany(s=>s.messages).Where(m=>m.type==LogType.Warning || m.type==LogType.Error || m.type==LogType.Exception).Select(m=>m.type+": "+m.content).ToArray();
                Require(receipt.built && receipt.errors==0,"Player build failed.");
                receipt.baseBytes=Directory.GetFiles(Path.Combine(Output,"Build")).Sum(p=>new FileInfo(p).Length);
                foreach(var group in receipt.groups)
                {
                    string source=Path.Combine(MediaOutput,group.file),target=Path.Combine(Output,group.file);
                    Require(File.Exists(source) && Sha(source)==group.sha256,"Wire bundle changed after transform.");
                    Directory.CreateDirectory(Path.GetDirectoryName(target));File.Copy(source,target,true);
                }
                var wire=new WireManifest{groups=receipt.groups};
                File.WriteAllText(Path.Combine(Output,"progressive-media.json"),JsonUtility.ToJson(wire,true));
                receipt.remoteBytes=receipt.groups.Sum(g=>g.bytes);
                receipt.startupBytes=receipt.baseBytes+receipt.groups.Where(g=>g.id=="prologue").Sum(g=>g.bytes);
                receipt.saveIdentityPreserved=PlayerSettings.companyName=="DefaultCompany" && PlayerSettings.productName=="UDT3";
                Require(receipt.saveIdentityPreserved,"Stable save identity changed.");
                receipt.status="BUILD_PASS_BROWSER_QA_PENDING";exit=0;
            }
            catch(Exception error){receipt.status="FAILED";receipt.failure=error.ToString();Debug.LogException(error);}
            finally
            {
                receipt.finishedUtc=DateTime.UtcNow.ToString("o");
                File.WriteAllText(Path.Combine(Review,"progressive-build-report.json"),JsonUtility.ToJson(receipt,true));
                Debug.Log("[Progressive] "+receipt.status+" base="+receipt.baseBytes+" startup="+receipt.startupBytes+" remote="+receipt.remoteBytes);
                EditorApplication.Exit(exit);
            }
        }

        static WebProgressiveMediaManifest Extract(string[] scenes)
        {
            Require(!AssetDatabase.IsValidFolder(MovedRoot),"Use a fresh clone; moved-media folder already exists.");
            string[] initialRoots=Roots(scenes);var reachable=new HashSet<string>(AssetDatabase.GetDependencies(initialRoots,true),StringComparer.Ordinal);
            candidates=new Dictionary<string,Candidate>(StringComparer.Ordinal);critical.Clear();skippedProperties.Clear();protectedBefore.Clear();protectedOwners.Clear();
            foreach(string path in reachable.OrderBy(p=>p,StringComparer.Ordinal))
            {
                string reason; if(!CandidatePath(path,out reason))continue;
                string guid=AssetDatabase.AssetPathToGUID(path);
                candidates.Add(guid,new Candidate{guid=guid,originalPath=path,path=path,resourcePath=ResourcePath(path),sourceSha256=Sha(Absolute(path)),sourceBytes=new FileInfo(Absolute(path)).Length});
            }
            Require(candidates.Count>50,"Expected existing reachable game media.");
            // Direct visual/audio fields of the entry screens remain immediate. Do not recurse through shared NPC/BGM catalogs.
            foreach(string scenePath in scenes.Take(3))
            {
                var scene=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Single);
                foreach(var root in scene.GetRootGameObjects())foreach(var component in root.GetComponentsInChildren<Component>(true))
                {
                    if(component==null)continue;
                    bool entryComponent=component is FlowSceneController || component is FlowScenePresentation || component is BootLogoView ||
                        component is Image || component is RawImage || component is AudioSource || component.GetType().Name=="TitleScreenView";
                    if(!entryComponent)continue;
                    VisitReferences(component,(path,value)=>{
                        // Seasonal home backgrounds are irrelevant on the entry screen.
                        if(path.StartsWith("seasons.",StringComparison.Ordinal))return;
                        KeepCritical(value,"Entry screen "+scenePath+" "+component.GetType().Name+"."+path);
                    });
                }
            }
            foreach(string guid in AssetDatabase.FindAssets("t:FlowMusicPalette",new[]{"Assets/_UDT3"}))
            {
                var palette=AssetDatabase.LoadAssetAtPath<FlowMusicPalette>(AssetDatabase.GUIDToAssetPath(guid));
                KeepCritical(palette.titleAndCharacter,"Shared title/character music");KeepCritical(palette.boot,"Boot music");
            }
            foreach(string guid in critical)candidates.Remove(guid);
            // Unsupported native animation/imported objects keep their media in base rather than creating unusable reflection bindings.
            foreach(string path in reachable.Where(IsOwnerAssetPath))foreach(var owner in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if(!SerializableOwner(owner))continue;
                if(owner is ScriptableObject || owner is Material || owner is Component)continue;
                VisitReferences(owner,(property,value)=>KeepUnsupported(value,owner.GetType().FullName+" "+path+" "+property));
            }
            foreach(string guid in critical)candidates.Remove(guid);
            Require(candidates.Count>40,"Too many media assets were kept in the bootstrap.");
            var prologue=new HashSet<string>(StringComparer.Ordinal);
            string content="Assets/_UDT3/Resources/Prologue/ReturnDayContent.asset";
            var originalContent=AssetDatabase.LoadAssetAtPath<PrologueManuscript>(content);
            Require(originalContent!=null,"Original prologue manuscript is missing.");
            string portraits="Assets/_UDT3/Resources/Prologue/ReturnDayPortraits.asset";
            AddPrologueMedia(originalContent,AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>(portraits),prologue);
            foreach(string guid in AssetDatabase.FindAssets("t:FlowMusicPalette",new[]{"Assets/_UDT3"}))
            {
                var palette=AssetDatabase.LoadAssetAtPath<FlowMusicPalette>(AssetDatabase.GUIDToAssetPath(guid));
                AddSelected(palette.prologue,prologue);
            }
            var pscene=EditorSceneManager.OpenScene(scenes[3],OpenSceneMode.Single);
            foreach(var root in pscene.GetRootGameObjects())foreach(var component in root.GetComponentsInChildren<Component>(true))
            {
                if(component is PrologueScreenView view)
                {
                    AddPrologueMedia(view.content,view.portraits,prologue);
                    VisitReferences(component,(_,value)=>AddSelected(value,prologue));
                }
                else if(component is FlowScenePresentation)VisitReferences(component,(_,value)=>AddSelected(value,prologue));
            }
            foreach(var item in candidates.Values)item.group=prologue.Contains(item.guid)?"prologue":"life";
            Require(candidates.Values.Any(c=>c.group=="prologue") && candidates.Values.Any(c=>c.group=="life"),"Both staged media groups must be nonempty.");
            receipt.candidates=candidates.Values.OrderBy(c=>c.originalPath,StringComparer.Ordinal).ToList();receipt.remoteMediaFiles=candidates.Count;
            foreach(var item in candidates.Values.OrderBy(c=>c.originalPath,StringComparer.Ordinal))
            {
                if(string.IsNullOrEmpty(item.resourcePath))continue;
                string target=MovedRoot+"/"+item.group+"/"+item.guid+"/"+Path.GetFileName(item.path);
                EnsureFolder(Path.GetDirectoryName(target).Replace('\\','/'));
                string error=AssetDatabase.MoveAsset(item.path,target);Require(string.IsNullOrEmpty(error),"Cannot externalize Resources asset: "+error);
                item.path=target;
            }
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();
            var manifest=ScriptableObject.CreateInstance<WebProgressiveMediaManifest>();
            // The following scene opens intentionally unload unused assets. Make this
            // registry a persistent, pinned root before it starts retaining base owners.
            manifest.hideFlags=HideFlags.DontUnloadUnusedAsset;
            EnsureFolder(Path.GetDirectoryName(ManifestPath).Replace('\\','/'));AssetDatabase.CreateAsset(manifest,ManifestPath);
            mediaByIdentity=new Dictionary<string,WebProgressiveMediaManifest.MediaEntry>(StringComparer.Ordinal);
            foreach(var item in candidates.Values.OrderBy(c=>c.path,StringComparer.Ordinal))
            {
                var objects=AssetDatabase.LoadAllAssetsAtPath(item.path).Where(o=>o is Texture2D || o is Sprite || o is AudioClip).ToArray();
                Require(objects.Length>0,"Selected media has no supported assets: "+item.path);
                Require(objects.OfType<Sprite>().GroupBy(s=>s.name).All(g=>g.Count()==1),"Ambiguous sprite subasset names: "+item.path);
                foreach(var value in objects)
                {
                    string identity=Identity(value);
                    var entry=new WebProgressiveMediaManifest.MediaEntry{key=identity,group=item.group,assetName=item.path.ToLowerInvariant(),
                        type=value is Sprite?"Sprite":value is Texture2D?"Texture2D":"AudioClip",subAssetName=value.name,resourcePath=item.resourcePath};
                    mediaByIdentity.Add(identity,entry);manifest.media.Add(entry);
                }
            }
            BuildBundles(manifest);
            // Capture scene instances BEFORE clearing prefab assets. Otherwise inherited values
            // could already be null when a later scene is opened, losing its runtime binding.
            foreach(string scenePath in scenes)
            {
                BackupAsset(scenePath);
                var scene=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Single);
                foreach(var root in scene.GetRootGameObjects())foreach(var component in root.GetComponentsInChildren<Component>(true))
                {
                    if(component==null)continue;
                    foreach(string path in RemoteProperties(component))
                    {
                        var so=new SerializedObject(component);Object value=so.FindProperty(path).objectReferenceValue;
                        ValidateRuntimeBinding(component,path,value);
                        var binding=Locator(component,scenePath);binding.propertyPath=RuntimeProperty(component,path);binding.key=Identity(value);
                        manifest.sceneBindings.Add(binding);
                    }
                }
            }
            // Capture and clear only remote object references. Text, numbers, conditions, rewards and all other references are fingerprinted.
            string[] ownerPaths=reachable.Where(IsOwnerAssetPath).Where(p=>File.Exists(Absolute(p))).ToArray();
            foreach(string path in ownerPaths)
            {
                foreach(var owner in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if(!SerializableOwner(owner))continue;
                    if(owner is GameObject go)
                    {
                        foreach(var c in go.GetComponentsInChildren<Component>(true))if(c!=null)StripAssetOwner(c,manifest);
                    }
                    else if(!(owner is Component))StripAssetOwner(owner,manifest);
                }
            }
            EditorUtility.SetDirty(manifest);AssetDatabase.SaveAssets();
            foreach(string scenePath in scenes)
            {
                var scene=EditorSceneManager.OpenScene(scenePath,OpenSceneMode.Single);
                var before=new Dictionary<string,string>(StringComparer.Ordinal);
                var detailedBefore=new Dictionary<string,Dictionary<string,string>>(StringComparer.Ordinal);
                foreach(var root in scene.GetRootGameObjects())foreach(var component in root.GetComponentsInChildren<Component>(true))
                {
                    if(component==null)continue;
                    var locator=Locator(component,scenePath);string id=SceneOwnerKey(locator);
                    var bindings=manifest.sceneBindings.Where(b=>SceneOwnerKey(b)==id).ToArray();
                    var skip=new HashSet<string>(bindings.Select(b=>SerializedProperty(component,b.propertyPath)),StringComparer.Ordinal);
                    detailedBefore[id]=FingerprintValues(component,skip);before[id]=Fingerprint(component,skip);
                    foreach(var binding in bindings)
                    {
                        var so=new SerializedObject(component);var property=so.FindProperty(SerializedProperty(component,binding.propertyPath));
                        Require(property!=null,"Scene field disappeared before stripping: "+id+" "+binding.propertyPath);
                        Require(property.objectReferenceValue==null || Identity(property.objectReferenceValue)==binding.key,"Scene media changed during extraction: "+id);
                        property.objectReferenceValue=null;so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(component);
                    }
                }
                EditorSceneManager.SaveScene(scene);
                foreach(var root in scene.GetRootGameObjects())foreach(var component in root.GetComponentsInChildren<Component>(true))
                {
                    if(component==null)continue;var locator=Locator(component,scenePath);string id=SceneOwnerKey(locator);
                    var skip=new HashSet<string>(manifest.sceneBindings.Where(b=>SceneOwnerKey(b)==id).Select(b=>SerializedProperty(component,b.propertyPath)),StringComparer.Ordinal);
                    string afterFingerprint=Fingerprint(component,skip);
                    if(before[id]!=afterFingerprint)
                    {
                        var values=FingerprintValues(component,skip);var delta=new DeltaReport();
                        foreach(string path in detailedBefore[id].Keys.Concat(values.Keys).Distinct())
                        {
                            detailedBefore[id].TryGetValue(path,out string oldValue);values.TryGetValue(path,out string newValue);
                            if(oldValue!=newValue)delta.changes.Add(new PropertyDelta{owner=id,property=path,before=oldValue,after=newValue});
                        }
                        File.WriteAllText(Path.Combine(Review,"scene-fingerprint-differences.json"),JsonUtility.ToJson(delta,true));
                        throw new InvalidOperationException("Non-media scene values changed: "+id+"; fields="+string.Join(", ",delta.changes.Select(d=>d.property)));
                    }
                }
            }
            receipt.mediaEntries=manifest.media.Count;receipt.assetBindings=manifest.assetBindings.Count;receipt.sceneBindings=manifest.sceneBindings.Count;
            var ownerDiagnostics=new OwnerDiagnosticReport();
            foreach(var pair in protectedBefore)
            {
                var capture=protectedOwners[pair.Key];Object owner=capture.owner;
                var bindings=manifest.assetBindings.Skip(capture.bindingStart).Take(capture.bindingCount).ToArray();
                var diagnostic=new OwnerDiagnostic{path=capture.path,ownerName=capture.name,type=capture.type,oldId=pair.Key,
                    currentId=owner!=null?Identity(owner):"null",bindingCount=bindings.Length,alive=owner!=null,
                    allBindingOwnersMatch=owner!=null && bindings.Length==capture.bindingCount && bindings.All(b=>b.owner==owner)};
                ownerDiagnostics.owners.Add(diagnostic);
                File.WriteAllText(Path.Combine(Review,"asset-owner-diagnostics.json"),JsonUtility.ToJson(ownerDiagnostics,true));
                Require(diagnostic.alive && diagnostic.bindingCount>0 && diagnostic.allBindingOwnersMatch,
                    "A protected asset owner or its bindings were unloaded/replaced: "+capture.path+" "+capture.type+" "+capture.name+"; old="+pair.Key+" current="+diagnostic.currentId+" count="+diagnostic.bindingCount);
                Require(AssetDatabase.GetAssetPath(owner)==capture.path && owner.GetType().FullName==capture.type && owner.name==capture.name,
                    "A protected asset owner's target changed: "+capture.path);
                if(Fingerprint(owner,skippedProperties[pair.Key])!=pair.Value)
                {
                    var current=FingerprintValues(owner,skippedProperties[pair.Key]);var delta=new DeltaReport();
                    foreach(string path in capture.values.Keys.Concat(current.Keys).Distinct())
                    {
                        capture.values.TryGetValue(path,out string beforeValue);current.TryGetValue(path,out string afterValue);
                        if(beforeValue!=afterValue)delta.changes.Add(new PropertyDelta{owner=pair.Key,property=path,before=beforeValue,after=afterValue});
                    }
                    File.WriteAllText(Path.Combine(Review,"asset-fingerprint-differences.json"),JsonUtility.ToJson(delta,true));
                    throw new InvalidOperationException("Non-media asset values changed: "+capture.path+"; fields="+string.Join(", ",delta.changes.Select(d=>d.property)));
                }
                receipt.protectedAssetValues.Add(new OwnerSnapshot{owner=pair.Key,hash=pair.Value});
            }
            receipt.nonMediaSerializedValuesPreserved=true;
            EditorUtility.SetDirty(manifest);
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();
            var after=new HashSet<string>(AssetDatabase.GetDependencies(Roots(scenes),true),StringComparer.Ordinal);
            var leftovers=candidates.Values.Where(c=>after.Contains(c.path)).ToArray();
            Require(leftovers.Length==0,"Remote media is still included in base dependencies: "+string.Join(", ",leftovers.Select(c=>c.path)));
            receipt.selectedMediaAbsentFromBase=true;receipt.baseDependencies=after.OrderBy(x=>x,StringComparer.Ordinal).ToArray();
            receipt.sourceMediaUnchanged=candidates.Values.All(c=>Sha(Absolute(c.path))==c.sourceSha256 && AssetDatabase.AssetPathToGUID(c.path)==c.guid);
            Require(receipt.sourceMediaUnchanged,"Source pixels/audio or media GUIDs changed.");
            receipt.candidates=candidates.Values.OrderBy(c=>c.originalPath,StringComparer.Ordinal).ToList();receipt.remoteMediaFiles=candidates.Count;
            receipt.mediaEntries=manifest.media.Count;receipt.assetBindings=manifest.assetBindings.Count;receipt.sceneBindings=manifest.sceneBindings.Count;
            receipt.status="TRANSFORM_PASS";
            File.WriteAllText(Path.Combine(Review,"progressive-transform-report.json"),JsonUtility.ToJson(receipt,true));
            Debug.Log("[Progressive] Transform pass files="+receipt.remoteMediaFiles+" assetbindings="+receipt.assetBindings+" scenebindings="+receipt.sceneBindings);
            return manifest;
        }

        static void BuildBundles(WebProgressiveMediaManifest manifest)
        {
            string rawRoot=Path.Combine(MediaOutput,"Raw");Directory.CreateDirectory(rawRoot);
            var builds=new[]{"prologue","life"}.Select(id=>new AssetBundleBuild{assetBundleName=id,assetNames=candidates.Values.Where(c=>c.group==id).Select(c=>c.path).OrderBy(x=>x,StringComparer.Ordinal).ToArray()}).ToArray();
            var built=BuildPipeline.BuildAssetBundles(rawRoot,builds,BuildAssetBundleOptions.ChunkBasedCompression|BuildAssetBundleOptions.StrictMode|BuildAssetBundleOptions.ForceRebuildAssetBundle,BuildTarget.WebGL);
            Require(built!=null,"AssetBundle build failed.");
            foreach(string id in new[]{"prologue","life"})
            {
                Require(built.GetAllDependencies(id).Length==0,"Unexpected cross-group bundle dependency: "+id);
                string raw=Path.Combine(rawRoot,id);Require(BuildPipeline.GetCRCForAssetBundle(raw,out uint crc),"Cannot calculate bundle CRC.");
                string temporary=Path.Combine(MediaOutput,id+".wire.tmp");
                using(var input=File.OpenRead(raw))using(var output=File.Create(temporary))using(var gzip=new GZipStream(output,System.IO.Compression.CompressionLevel.Optimal))input.CopyTo(gzip);
                string sha=Sha(temporary),file="Remote/"+sha.Substring(0,24)+"/"+id+".bundle.gz",wire=Path.Combine(MediaOutput,file);
                Directory.CreateDirectory(Path.GetDirectoryName(wire));File.Copy(temporary,wire,true);File.Delete(temporary);
                var group=new WebProgressiveMediaManifest.MediaGroup{id=id,url="/unity/media/"+sha.Substring(0,24)+"/"+id+".bundle.gz",hash=built.GetAssetBundleHash(id).ToString(),crc=crc,bytes=new FileInfo(wire).Length,rawBytes=new FileInfo(raw).Length,sha256=sha};
                manifest.groups.Add(group);receipt.groups.Add(new WireGroup{id=id,url=group.url,file=file,hash=group.hash,crc=crc,bytes=group.bytes,rawBytes=group.rawBytes,sha256=sha});
            }
        }
        static void StripAssetOwner(Object owner,WebProgressiveMediaManifest manifest)
        {
            if(!SerializableOwner(owner))return;
            var skip=RemoteProperties(owner);if(skip.Count==0)return;
            Require(owner is ScriptableObject || owner is Material || owner is Component,"Unsupported asset binding owner: "+owner.GetType().FullName);
            string id=Identity(owner);if(protectedBefore.ContainsKey(id))return;
            protectedBefore[id]=Fingerprint(owner,skip);skippedProperties[id]=skip;
            var capture=new OwnerCapture{owner=owner,path=AssetDatabase.GetAssetPath(owner),name=owner.name,type=owner.GetType().FullName,
                bindingStart=manifest.assetBindings.Count,bindingCount=skip.Count,values=FingerprintValues(owner,skip)};
            protectedOwners.Add(id,capture);
            BackupAsset(AssetDatabase.GetAssetPath(owner));
            foreach(string path in skip)
            {
                var so=new SerializedObject(owner);var property=so.FindProperty(path);Object value=property.objectReferenceValue;
                ValidateRuntimeBinding(owner,path,value);
                manifest.assetBindings.Add(new WebProgressiveMediaManifest.AssetBinding{owner=owner,propertyPath=RuntimeProperty(owner,path),key=Identity(value)});
                property.objectReferenceValue=null;so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(owner);
            }
        }
        static HashSet<string> RemoteProperties(Object owner)
        {
            var result=new HashSet<string>(StringComparer.Ordinal);
            VisitReferences(owner,(path,value)=>{if(value!=null && mediaByIdentity.ContainsKey(Identity(value)))result.Add(path);});return result;
        }
        static string RuntimeProperty(Object owner,string path)
        {
            if(owner is Material)
            {
                var so=new SerializedObject(owner);var texture=so.FindProperty(path);
                // m_SavedProperties.m_TexEnvs.Array.data[i].second.m_Texture -> shader property name in first.
                const string ending=".second.m_Texture";
                Require(path.StartsWith("m_SavedProperties.m_TexEnvs.Array.data[",StringComparison.Ordinal) && path.EndsWith(ending,StringComparison.Ordinal),"Unsupported material texture binding: "+path);
                var name=so.FindProperty(path.Substring(0,path.Length-ending.Length)+".first");Require(name!=null,"Missing material property name.");
                return "@texture:"+name.stringValue;
            }
            if(owner is AudioSource && (path=="m_audioClip" || path=="m_AudioClip"))return "clip";
            return path;
        }
        static string SerializedProperty(Object owner,string path)
        {
            if(owner is AudioSource && path=="clip")
            {
                var so=new SerializedObject(owner);return so.FindProperty("m_audioClip")!=null?"m_audioClip":"m_AudioClip";
            }
            return path;
        }
        static void ValidateRuntimeBinding(Object owner,string serializedPath,Object value)
        {
            var type=Type.GetType("UDT3.UI.WebProgressiveMedia, Assembly-CSharp");
            Require(type!=null,"Runtime media binder is missing from the owned clone.");
            var method=type.GetMethod("SetBinding",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static);
            Require(method!=null,"Runtime media binder entry point is missing.");
            string path=RuntimeProperty(owner,serializedPath);
            try{method.Invoke(null,new object[]{owner,path,value});}
            catch(System.Reflection.TargetInvocationException error){throw new InvalidOperationException("Runtime binding preflight failed: "+owner.GetType().Name+" "+path,error.InnerException??error);}
            var after=new SerializedObject(owner).FindProperty(serializedPath);
            Require(after!=null && Identity(after.objectReferenceValue)==Identity(value),"Runtime media setter does not restore its serialized field: "+path);
        }
        static void VisitReferences(Object owner,Action<string,Object> visit)
        {
            if(owner==null)return;
            var so=new SerializedObject(owner);var p=so.GetIterator();
            while(p.Next(true))if(p.propertyType==SerializedPropertyType.ObjectReference && p.objectReferenceValue!=null)visit(p.propertyPath,p.objectReferenceValue);
        }
        static bool CandidatePath(string path,out string reason)
        {
            reason=null;string p=path.ToLowerInvariant();
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(texture!=null && AssetImporter.GetAtPath(path) is TextureImporter)
            {
                if(!(p.StartsWith("assets/_udt3/art/") || p.StartsWith("assets/_udt3/resources/activityillustrations/") || p.StartsWith("assets/_udt3/resources/visitmap/")))return false;
                if(p.Contains("/ui/") || p.Contains("/font") || p.Contains("/icon") || p.Contains("/logo") || p.Contains("/title/") || p.Contains("memorycard"))return false;
                return Math.Max(texture.width,texture.height)>=256;
            }
            var audio=AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            return audio!=null && (p.StartsWith("assets/_udt3/audio/bgm/") || p.StartsWith("assets/_udt3/audio/prologue/"));
        }
        static bool SerializableOwner(Object owner)=>owner!=null && !(owner is MonoScript) && !(owner is Texture) && !(owner is Sprite) && !(owner is AudioClip) && !(owner is Shader) && !(owner is ComputeShader) && !(owner is Font);
        static bool IsOwnerAssetPath(string path)=>path.StartsWith("Assets/",StringComparison.Ordinal) && !path.EndsWith(".unity",StringComparison.OrdinalIgnoreCase) && !path.EndsWith(".cs",StringComparison.OrdinalIgnoreCase) && !path.EndsWith(".meta",StringComparison.OrdinalIgnoreCase) && File.Exists(Absolute(path));
        static string[] Roots(string[] scenes)=>scenes.Concat(AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/",StringComparison.Ordinal) && p.Contains("/Resources/") && File.Exists(Absolute(p)) && !p.EndsWith(".cs",StringComparison.OrdinalIgnoreCase))).Distinct().ToArray();
        static void KeepCritical(Object value,string reason)
        {
            if(value==null)return;string path=AssetDatabase.GetAssetPath(value),guid=AssetDatabase.AssetPathToGUID(path);
            if(!candidates.ContainsKey(guid) || !critical.Add(guid))return;receipt.keptInBase.Add(new Keep{path=path,reason=reason});
        }
        static void KeepUnsupported(Object value,string reason)=>KeepCritical(value,"Unsupported native binding owner: "+reason);
        static void AddSelected(Object value,HashSet<string> set)
        {
            if(value==null)return;string guid=AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(value));if(candidates.ContainsKey(guid))set.Add(guid);
        }
        static void AddCandidateDependencies(string path,HashSet<string> set)
        {
            if(string.IsNullOrEmpty(path))return;
            foreach(string dependency in AssetDatabase.GetDependencies(path,true)){string guid=AssetDatabase.AssetPathToGUID(dependency);if(candidates.ContainsKey(guid))set.Add(guid);}
        }
        static void AddPrologueMedia(PrologueManuscript authored,NpcMediaCatalog fallback,HashSet<string> set)
        {
            if(authored==null)return;
            // Recursing through authored.portraits would eagerly include every villager's
            // spring/summer backdrop and personal music. Prologue uses portraits only.
            VisitReferences(authored,(_,value)=>AddSelected(value,set));
            var catalog=authored.portraits!=null?authored.portraits:fallback;
            if(catalog==null || authored.pages==null)return;
            foreach(var page in authored.pages)
                if(page!=null && page.dialogue && !string.IsNullOrEmpty(page.npcId))
                {
                    var entry=catalog.Find(page.npcId);if(entry==null)continue;
                    // Selecting a sprite's file includes both Texture2D and Sprite media
                    // entries. Preserve all portrait expressions for these speakers too.
                    AddSelected(entry.portraitSprite,set);
                    foreach(var expression in entry.expressions??Array.Empty<NpcPortraitExpression>())AddSelected(expression?.sprite,set);
                }
        }
        static WebProgressiveMediaManifest.SceneBinding Locator(Component value,string scenePath)
        {
            var indices=new List<int>();var names=new List<string>();Transform current=value.transform;
            while(current.parent!=null){indices.Add(current.GetSiblingIndex());names.Add(current.name);current=current.parent;}
            indices.Reverse();names.Reverse();int rootOrdinal=0;
            foreach(var root in value.gameObject.scene.GetRootGameObjects()){if(root==current.gameObject)break;if(root.name==current.name)rootOrdinal++;}
            var same=value.gameObject.GetComponents(value.GetType());int index=Array.IndexOf(same,value);
            return new WebProgressiveMediaManifest.SceneBinding{scenePath=scenePath,rootName=current.name,rootOrdinal=rootOrdinal,childIndices=indices.ToArray(),childNames=names.ToArray(),componentType=value.GetType().AssemblyQualifiedName,componentIndex=index};
        }
        static string SceneOwnerKey(WebProgressiveMediaManifest.SceneBinding b)=>b.scenePath+"|"+b.rootName+"#"+b.rootOrdinal+"/"+string.Join("/",b.childIndices)+"|"+b.componentType+"#"+b.componentIndex;
        static string Fingerprint(Object owner,HashSet<string> skip)
        {
            var text=new StringBuilder();
            foreach(var pair in FingerprintValues(owner,skip))text.Append(pair.Key).Append('|').Append(pair.Value.Length).Append(':').Append(pair.Value).Append('\n');
            using(var hash=SHA256.Create())return Hex(hash.ComputeHash(Encoding.UTF8.GetBytes(text.ToString())));
        }
        static Dictionary<string,string> FingerprintValues(Object owner,HashSet<string> skip)
        {
            var result=new Dictionary<string,string>(StringComparer.Ordinal);var so=new SerializedObject(owner);var p=so.GetIterator();bool enterChildren=true;
            while(p.Next(enterChildren))
            {
                // PPtr's m_FileID/m_PathID children are editor reference-table bookkeeping.
                // Its actual target is already represented by the parent semantic identity.
                enterChildren=p.propertyType!=SerializedPropertyType.ObjectReference;
                if(skip.Contains(p.propertyPath) || p.propertyType==SerializedPropertyType.Generic)continue;
                string value;
                switch(p.propertyType)
                {
                    case SerializedPropertyType.ObjectReference:value=SemanticReference(p.objectReferenceValue);break;
                    case SerializedPropertyType.String:value=p.stringValue;break;
                    case SerializedPropertyType.Boolean:value=p.boolValue?"true":"false";break;
                    case SerializedPropertyType.Integer:value=p.longValue.ToString(CultureInfo.InvariantCulture);break;
                    case SerializedPropertyType.ArraySize:case SerializedPropertyType.Character:case SerializedPropertyType.Enum:value=p.intValue.ToString(CultureInfo.InvariantCulture);break;
                    case SerializedPropertyType.Float:value=p.doubleValue.ToString("R",CultureInfo.InvariantCulture);break;
                    case SerializedPropertyType.ManagedReference:value=p.managedReferenceFullTypename;break;
                    default:try{var boxed=p.boxedValue;value=boxed==null?"null":boxed.GetType().IsValueType?JsonUtility.ToJson(boxed):boxed.ToString();}catch{value=p.propertyType.ToString();}break;
                }
                result.Add(p.propertyPath,((int)p.propertyType).ToString(CultureInfo.InvariantCulture)+"|"+(value??""));
            }
            return result;
        }
        static string SemanticReference(Object value)
        {
            // Scene instance GUID/local IDs can be transient until SaveScene. Compare
            // their actual scene/hierarchy/component targets, not that editor bookkeeping.
            if(value is Component component && component.gameObject.scene.IsValid())return "scene-component:"+SceneOwnerKey(Locator(component,component.gameObject.scene.path));
            if(value is GameObject go && go.scene.IsValid())return "scene-object:"+SceneOwnerKey(Locator(go.transform,go.scene.path));
            return Identity(value);
        }
        static string Identity(Object value)
        {
            if(value==null)return "null";
            if(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(value,out string guid,out long id) && !string.IsNullOrEmpty(guid))return guid+":"+value.GetType().Name+":"+id.ToString(CultureInfo.InvariantCulture);
            return GlobalObjectId.GetGlobalObjectIdSlow(value).ToString();
        }
        static string ResourcePath(string path)
        {
            int index=path.IndexOf("/Resources/",StringComparison.Ordinal);if(index<0)return "";
            string value=path.Substring(index+11);return value.Substring(0,value.Length-Path.GetExtension(value).Length);
        }
        static void BackupAsset(string path)
        {
            if(string.IsNullOrEmpty(path))return;string target=Path.Combine(Review,"reference-backup",path);if(File.Exists(target))return;
            Directory.CreateDirectory(Path.GetDirectoryName(target));File.Copy(Absolute(path),target);
        }
        static void EnsureFolder(string path)
        {
            if(AssetDatabase.IsValidFolder(path))return;
            string parent=Path.GetDirectoryName(path).Replace('\\','/');EnsureFolder(parent);string guid=AssetDatabase.CreateFolder(parent,Path.GetFileName(path));Require(!string.IsNullOrEmpty(guid),"Cannot create owned asset folder: "+path);
        }
        static string Absolute(string path)=>Path.Combine(Clone,path);
        static string Sha(string path){using(var stream=File.OpenRead(path))using(var hash=SHA256.Create())return Hex(hash.ComputeHash(stream));}
        static string Hex(byte[] bytes)=>BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant();
        static void Require(bool value,string message){if(!value)throw new InvalidOperationException(message);}
    }
}
#endif
