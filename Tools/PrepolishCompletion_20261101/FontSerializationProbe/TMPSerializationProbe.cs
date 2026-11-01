#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace UDT3.EditorTools
{
    /// <summary>Root-executed forensic probe. Imports only new-GUID temporary copies in the isolated clone.
    /// Does not repair, resave or normalize production or the existing clone assets.</summary>
    public static class TMPSerializationProbe
    {
        const string Production="D:/unity/project/UDT3/UDT3",Clone="D:/Temp/UDT3TrustQuestAudit_20261020";
        const string Review="D:/unity/project/UDT3/Review/prepolish_completion_20261101";
        static string temporaryRoot;
        static readonly List<string> unsupported=new List<string>(),logs=new List<string>();
        [Serializable] sealed class InputRow {public string path,before,production,cloneAfter;public bool productionUnchanged;}
        [Serializable] sealed class Input {public InputRow[] differences;}
        [Serializable] sealed class Fingerprint {public string path,sha256;}
        [Serializable] sealed class Baseline {public Fingerprint[] sourceFingerprints;}
        [Serializable] sealed class RawArray {public string token;public bool unsignedSuffix,decoded;public string[] values;}
        [Serializable] sealed class RawState {public RawArray[] componentGlyphIDs;public string[] validKeywords,invalidKeywords;}
        [Serializable] sealed class TextureState
        {public string localId,format,graphicsFormat,serializedHash,rawPixelHash,rawReadLimitation;public int width,height,mipmaps;public bool readable;}
        [Serializable] sealed class MaterialState
        {public string localId,shader,shaderReference,serializedHash,propertiesHash;public int renderQueue,illuminationFlags;public string[] shaderKeywords,enabledLocalKeywords;public bool underlayEnabled,shaderDeclaresUnderlay,instancing,doubleSidedGI;}
        [Serializable] sealed class NativeState
        {
            public string allFontHash,featureTableHash,faceMetricsHash,glyphTableHash,characterTableHash,atlasReferenceHash;
            public int glyphCount,characterCount;public RawArray[] componentGlyphIDs;
            public TextureState[] textures;public MaterialState[] materials;public bool glyphArraysMatchRaw;
        }
        [Serializable] sealed class Pair
        {
            public string sourcePath,beforeSha256,afterSha256,beforeTemporaryPath,afterTemporaryPath;
            public RawState rawBefore,rawAfter,rawBeforeReserialized,rawAfterReserialized;
            public NativeState nativeBefore,nativeAfter,nativeBeforeReserialized,nativeAfterReserialized;
            public bool fontMeaningEqualBeforeReserialize,featureTableEqualBeforeReserialize,textureMeaningEqualBeforeReserialize;
            public bool materialEffectiveStateEqualBeforeReserialize,materialSerializedStateEqualBeforeReserialize;
            public bool fontMeaningEqualAfterReserialize,textureMeaningEqualAfterReserialize,materialEffectiveStateEqualAfterReserialize;
            public bool beforeReserializationConvergesToAfterRaw,bothTemporaryTextsConverge;
            public string beforeTemporaryReserializedSha256,afterTemporaryReserializedSha256,details;
        }
        [Serializable] sealed class Report
        {
            public string status="INCOMPLETE",error,scope,temporaryAssetFolder;
            public string processBoundary="Existing-asset fingerprints are checked before EditorApplication.Exit. Root must independently recheck them after the Editor quitting callbacks finish.";
            public bool productionBaselineUnchangedBefore,productionBaselineUnchangedAfter,existingCloneAssetsUnchanged,
                allRawArraysDecodedAndMatched,allFontMeaningEqual,allTexturesEqual,allMaterialEffectiveStatesEqual,
                allTemporaryTextsConverged,temporaryAssetsDeleted,releaseApproval=false;
            public int pairs;public Pair[] results;public string[] unsupportedProperties,importErrorsAndWarnings,changedExistingClonePaths;
        }
        public static void Execute()
        {
            string project=Path.GetFullPath(Path.Combine(Application.dataPath,"..")).Replace('\\','/').TrimEnd('/');
            if(project!=Clone||Application.companyName!="UDT3_AutomatedAudit"||Application.productName!="C02ResponsibilityConfirm")
                throw new InvalidOperationException("Only the owned isolated clone and audit identity may execute this probe.");
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSettings.serializationMode!=SerializationMode.ForceText)
                throw new InvalidOperationException("Edit mode with existing ForceText serialization is required. This tool does not alter settings.");
            var report=new Report{scope="Observed native Unity/TMP deserialization and temporary-only reserialization. No source repair, source exception, final package approval or Owner-save access is performed."};
            var results=new List<Pair>();var cloneBefore=new Dictionary<string,string>(StringComparer.Ordinal);
            Baseline baseline=null;unsupported.Clear();logs.Clear();Application.logMessageReceived+=Observe;
            try
            {
                baseline=JsonUtility.FromJson<Baseline>(File.ReadAllText(Review+"/build-input-source-fingerprints.json"));
                if(baseline?.sourceFingerprints==null||baseline.sourceFingerprints.Length!=3203)throw new InvalidOperationException("Expected the frozen 3203-file build input ledger.");
                report.productionBaselineUnchangedBefore=ProductionMatches(baseline);
                if(!report.productionBaselineUnchangedBefore)throw new InvalidOperationException("Production no longer equals the original build input.");
                foreach(var row in baseline.sourceFingerprints)cloneBefore[row.path]=HashFile(SafeExisting(Clone,row.path));
                var input=JsonUtility.FromJson<Input>(File.ReadAllText(Review+"/post-build-source-differences.json"));
                if(input?.differences==null||input.differences.Length!=17)throw new InvalidOperationException("Expected all 17 reported font-asset differences.");
                string folder="UDT3_TMPSerialization_Audit_"+Guid.NewGuid().ToString("N");temporaryRoot="Assets/"+folder;
                if(!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(temporaryRoot)))throw new InvalidOperationException("Temporary asset folder already exists.");
                AssetDatabase.CreateFolder("Assets",folder);report.temporaryAssetFolder=temporaryRoot;
                string detailsRoot=Review+"/FontSerializationProof";Directory.CreateDirectory(detailsRoot);
                for(int i=0;i<input.differences.Length;i++)
                {
                    var row=input.differences[i];string before=SafeExisting(Production,row.path),after=SafeExisting(Clone,row.path);
                    if(!row.path.StartsWith("Assets/_UDT3/UI/Fonts/",StringComparison.Ordinal)||!row.path.EndsWith(".asset",StringComparison.Ordinal))throw new InvalidOperationException("Non-font input refused.");
                    if(HashFile(before)!=row.before||HashFile(before)!=row.production||HashFile(after)!=row.cloneAfter)
                        throw new InvalidOperationException("Source changed since literal inventory: "+row.path);
                    string textBefore=File.ReadAllText(before),textAfter=File.ReadAllText(after);
                    string caseFolder=temporaryRoot+"/case_"+i;AssetDatabase.CreateFolder(temporaryRoot,"case_"+i);
                    AssetDatabase.CreateFolder(caseFolder,"before");AssetDatabase.CreateFolder(caseFolder,"after");
                    var pair=new Pair{sourcePath=row.path,beforeSha256=row.before,afterSha256=row.cloneAfter,
                        beforeTemporaryPath=caseFolder+"/before/"+Path.GetFileName(before),afterTemporaryPath=caseFolder+"/after/"+Path.GetFileName(after),
                        rawBefore=ReadRaw(textBefore),rawAfter=ReadRaw(textAfter)};
                    CopyTemporary(before,pair.beforeTemporaryPath);CopyTemporary(after,pair.afterTemporaryPath);
                    pair.nativeBefore=ReadNative(pair.beforeTemporaryPath,pair.rawBefore,detailsRoot+"/"+i+"-before");
                    pair.nativeAfter=ReadNative(pair.afterTemporaryPath,pair.rawAfter,detailsRoot+"/"+i+"-after");
                    pair.fontMeaningEqualBeforeReserialize=FontEqual(pair.nativeBefore,pair.nativeAfter);
                    pair.featureTableEqualBeforeReserialize=pair.nativeBefore.featureTableHash==pair.nativeAfter.featureTableHash;
                    pair.textureMeaningEqualBeforeReserialize=TexturesEqual(pair.nativeBefore,pair.nativeAfter);
                    pair.materialEffectiveStateEqualBeforeReserialize=MaterialsEffectiveEqual(pair.nativeBefore,pair.nativeAfter);
                    pair.materialSerializedStateEqualBeforeReserialize=MaterialsSerializedEqual(pair.nativeBefore,pair.nativeAfter);
                    // This is the only explicit serialization write, scoped to the two newly created copies.
                    AssetDatabase.ForceReserializeAssets(new[]{pair.beforeTemporaryPath,pair.afterTemporaryPath},ForceReserializeAssetsOptions.ReserializeAssets);
                    string rewrittenBefore=File.ReadAllText(TemporaryFullPath(pair.beforeTemporaryPath)),rewrittenAfter=File.ReadAllText(TemporaryFullPath(pair.afterTemporaryPath));
                    pair.beforeTemporaryReserializedSha256=HashText(rewrittenBefore);pair.afterTemporaryReserializedSha256=HashText(rewrittenAfter);
                    pair.rawBeforeReserialized=ReadRaw(rewrittenBefore);pair.rawAfterReserialized=ReadRaw(rewrittenAfter);
                    // Reimport the rewritten temporary copies so comparison is not satisfied by stale loaded objects.
                    AssetDatabase.ImportAsset(pair.beforeTemporaryPath,ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport);
                    AssetDatabase.ImportAsset(pair.afterTemporaryPath,ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport);
                    pair.nativeBeforeReserialized=ReadNative(pair.beforeTemporaryPath,pair.rawBeforeReserialized,detailsRoot+"/"+i+"-before-reserialized");
                    pair.nativeAfterReserialized=ReadNative(pair.afterTemporaryPath,pair.rawAfterReserialized,detailsRoot+"/"+i+"-after-reserialized");
                    pair.fontMeaningEqualAfterReserialize=FontEqual(pair.nativeBeforeReserialized,pair.nativeAfterReserialized);
                    pair.textureMeaningEqualAfterReserialize=TexturesEqual(pair.nativeBeforeReserialized,pair.nativeAfterReserialized);
                    pair.materialEffectiveStateEqualAfterReserialize=MaterialsEffectiveEqual(pair.nativeBeforeReserialized,pair.nativeAfterReserialized);
                    pair.bothTemporaryTextsConverge=rewrittenBefore==rewrittenAfter;
                    pair.beforeReserializationConvergesToAfterRaw=RawEqual(pair.rawBeforeReserialized,pair.rawAfter);
                    pair.details=detailsRoot+"/"+i+"-pair.json";File.WriteAllText(pair.details,JsonUtility.ToJson(pair,true));results.Add(pair);
                }
                report.pairs=results.Count;report.results=results.ToArray();
                report.allRawArraysDecodedAndMatched=results.All(p=>AllArrays(p.rawBefore)&&AllArrays(p.rawAfter)&&p.nativeBefore.glyphArraysMatchRaw&&p.nativeAfter.glyphArraysMatchRaw&&p.nativeBeforeReserialized.glyphArraysMatchRaw&&p.nativeAfterReserialized.glyphArraysMatchRaw);
                report.allFontMeaningEqual=results.All(p=>p.fontMeaningEqualBeforeReserialize&&p.featureTableEqualBeforeReserialize&&p.fontMeaningEqualAfterReserialize&&FontEqual(p.nativeBefore,p.nativeBeforeReserialized)&&FontEqual(p.nativeAfter,p.nativeAfterReserialized));
                report.allTexturesEqual=results.All(p=>p.textureMeaningEqualBeforeReserialize&&p.textureMeaningEqualAfterReserialize&&TexturesEqual(p.nativeBefore,p.nativeBeforeReserialized)&&TexturesEqual(p.nativeAfter,p.nativeAfterReserialized));
                report.allMaterialEffectiveStatesEqual=results.All(p=>p.materialEffectiveStateEqualBeforeReserialize&&p.materialEffectiveStateEqualAfterReserialize&&MaterialsEffectiveEqual(p.nativeBefore,p.nativeBeforeReserialized)&&MaterialsEffectiveEqual(p.nativeAfter,p.nativeAfterReserialized));
                report.allTemporaryTextsConverged=results.All(p=>p.bothTemporaryTextsConverge);
            }
            catch(Exception e){report.error=e.ToString();}
            finally
            {
                report.pairs=results.Count;report.results=results.ToArray();
                if(!string.IsNullOrEmpty(temporaryRoot)&&AssetDatabase.IsValidFolder(temporaryRoot))
                {TemporaryFullPath(temporaryRoot);report.temporaryAssetsDeleted=AssetDatabase.DeleteAsset(temporaryRoot);}
                if(baseline!=null)
                {
                    report.productionBaselineUnchangedAfter=ProductionMatches(baseline);
                    report.changedExistingClonePaths=cloneBefore.Where(kv=>HashFile(SafeExisting(Clone,kv.Key))!=kv.Value).Select(kv=>kv.Key).ToArray();
                    report.existingCloneAssetsUnchanged=report.changedExistingClonePaths.Length==0;
                }
                Application.logMessageReceived-=Observe;report.unsupportedProperties=unsupported.Distinct().ToArray();report.importErrorsAndWarnings=logs.ToArray();
                bool established=string.IsNullOrEmpty(report.error)&&report.pairs==17&&report.productionBaselineUnchangedBefore&&report.productionBaselineUnchangedAfter&&report.existingCloneAssetsUnchanged&&
                    report.allRawArraysDecodedAndMatched&&report.allFontMeaningEqual&&report.allTexturesEqual&&report.allMaterialEffectiveStatesEqual&&report.allTemporaryTextsConverged&&unsupported.Count==0&&logs.Count==0&&report.temporaryAssetsDeleted;
                report.status=established?"SEMANTIC_EQUIVALENCE_OBSERVED":"DIFFERENCE_OR_LIMITATION_REQUIRES_REVIEW";
                Directory.CreateDirectory(Review);File.WriteAllText(Review+"/font-serialization-semantics.json",JsonUtility.ToJson(report,true));
                Debug.Log("TMP_SERIALIZATION_PROBE "+report.status+" pairs="+report.pairs+" releaseApproval=false");EditorApplication.Exit(established?0:1);
            }
        }
        static void Observe(string message,string stack,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert||type==LogType.Warning)logs.Add(type+": "+message);}
        static bool ProductionMatches(Baseline baseline)=>baseline.sourceFingerprints.All(x=>HashFile(SafeExisting(Production,x.path))==x.sha256);
        static string SafeExisting(string root,string relative)
        {string full=Path.GetFullPath(Path.Combine(root,relative));if(!full.Replace('\\','/').StartsWith(root+"/",StringComparison.OrdinalIgnoreCase)||!File.Exists(full))throw new InvalidOperationException("Unexpected source path: "+relative);return full;}
        static string TemporaryFullPath(string path)
        {if(string.IsNullOrEmpty(temporaryRoot)||!(path==temporaryRoot||path.StartsWith(temporaryRoot+"/",StringComparison.Ordinal)))throw new InvalidOperationException("Write outside the owned temporary assets refused.");string full=Path.GetFullPath(Path.Combine(Clone,path));if(!full.Replace('\\','/').StartsWith(Clone+"/Assets/UDT3_TMPSerialization_Audit_",StringComparison.Ordinal))throw new InvalidOperationException("Temporary path escaped clone.");return full;}
        static void CopyTemporary(string source,string target)
        {
            string full=TemporaryFullPath(target);if(File.Exists(full)||File.Exists(full+".meta"))throw new InvalidOperationException("Temporary file already exists.");
            File.WriteAllBytes(full,File.ReadAllBytes(source));string meta=File.ReadAllText(source+".meta");
            meta=Regex.Replace(meta,@"(?m)^guid:\s*\S+", "guid: "+Guid.NewGuid().ToString("N"));File.WriteAllText(full+".meta",meta);
            AssetDatabase.ImportAsset(target,ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport);
        }
        static RawState ReadRaw(string text)
        {
            var arrays=new List<RawArray>();foreach(Match m in Regex.Matches(text,@"(?m)^\s*-?\s*m_ComponentGlyphIDs:\s*(\S+)\s*$"))
            {
                string token=m.Groups[1].Value;var row=new RawArray{token=token,unsignedSuffix=token.EndsWith("u",StringComparison.Ordinal)};
                string hex=row.unsignedSuffix?token.Substring(0,token.Length-1):token;
                if(hex=="[]"){row.decoded=true;row.values=Array.Empty<string>();}
                else if(hex.Length%8==0&&Regex.IsMatch(hex,@"\A[0-9a-fA-F]+\z"))
                {
                    var values=new List<string>();for(int i=0;i<hex.Length;i+=8)
                    {uint value=0;for(int b=0;b<4;b++)value|=Convert.ToUInt32(hex.Substring(i+b*2,2),16)<<(b*8);values.Add(value.ToString(CultureInfo.InvariantCulture));}
                    row.decoded=true;row.values=values.ToArray();
                }
                else {row.decoded=false;row.values=Array.Empty<string>();}arrays.Add(row);
            }
            return new RawState{componentGlyphIDs=arrays.ToArray(),validKeywords=RawKeywords(text,"m_ValidKeywords"),invalidKeywords=RawKeywords(text,"m_InvalidKeywords")};
        }
        static string[] RawKeywords(string text,string name)
        {var values=new List<string>();foreach(Match m in Regex.Matches(text,@"(?m)^  "+name+@":(?: \[\])?\r?\n((?:  - [^\r\n]+\r?\n)*)"))foreach(Match key in Regex.Matches(m.Groups[1].Value,@"(?m)^  - ([^\r\n]+)"))values.Add(key.Groups[1].Value);return values.ToArray();}
        static bool RawEqual(RawState a,RawState b)=>JsonUtility.ToJson(a)==JsonUtility.ToJson(b);
        static bool AllArrays(RawState a)=>a.componentGlyphIDs.All(x=>x.decoded);
        static NativeState ReadNative(string path,RawState raw,string proofPrefix)
        {
            var objects=AssetDatabase.LoadAllAssetsAtPath(path);var font=objects.OfType<TMP_FontAsset>().SingleOrDefault();
            if(font==null)throw new InvalidOperationException("Temporary font could not be imported: "+path);
            var so=new SerializedObject(font);so.Update();string fontCanonical=CanonicalObject(so);
            var result=new NativeState{allFontHash=HashText(fontCanonical),featureTableHash=PropertyHash(so,"m_FontFeatureTable"),faceMetricsHash=PropertyHash(so,"m_FaceInfo"),
                glyphTableHash=PropertyHash(so,"m_GlyphTable"),characterTableHash=PropertyHash(so,"m_CharacterTable"),atlasReferenceHash=PropertyHash(so,"m_AtlasTextures"),
                glyphCount=so.FindProperty("m_GlyphTable").arraySize,characterCount=so.FindProperty("m_CharacterTable").arraySize};
            File.WriteAllText(proofPrefix+"-font-canonical.txt",fontCanonical);File.WriteAllText(proofPrefix+"-features-canonical.txt",Canonical(so.FindProperty("m_FontFeatureTable")));
            var table=so.FindProperty("m_FontFeatureTable.m_LigatureSubstitutionRecords");var rows=new List<RawArray>();
            if(table==null||!table.isArray)throw new InvalidOperationException("Ligature table property not accessible.");
            for(int i=0;i<table.arraySize;i++)
            {var a=table.GetArrayElementAtIndex(i).FindPropertyRelative("m_ComponentGlyphIDs");if(a==null||!a.isArray)throw new InvalidOperationException("Glyph component array not accessible.");
             var values=new string[a.arraySize];for(int j=0;j<a.arraySize;j++)values[j]=unchecked((uint)a.GetArrayElementAtIndex(j).intValue).ToString(CultureInfo.InvariantCulture);
             rows.Add(new RawArray{decoded=true,values=values});}
            result.componentGlyphIDs=rows.ToArray();result.glyphArraysMatchRaw=rows.Count==raw.componentGlyphIDs.Length&&rows.Select((r,i)=>raw.componentGlyphIDs[i].decoded&&r.values.SequenceEqual(raw.componentGlyphIDs[i].values)).All(x=>x);
            result.textures=objects.OfType<Texture2D>().Concat(font.atlasTextures??Array.Empty<Texture2D>()).Where(t=>t!=null).Distinct().OrderBy(LocalId).Select(t=>new TextureState{localId=LocalId(t),width=t.width,height=t.height,mipmaps=t.mipmapCount,format=t.format.ToString(),graphicsFormat=t.graphicsFormat.ToString(),readable=t.isReadable,
                serializedHash=HashText(CanonicalObject(new SerializedObject(t))),rawPixelHash=t.isReadable?HashBytes(t.GetRawTextureData()):"",rawReadLimitation=t.isReadable?"":"Texture is not readable; complete serialized texture state and input literal diff remain compared."}).ToArray();
            result.materials=objects.OfType<Material>().Concat(font.material!=null?new[]{font.material}:Array.Empty<Material>()).Distinct().OrderBy(LocalId).Select(m=>new MaterialState{localId=LocalId(m),shader=m.shader!=null?m.shader.name:"<null>",shaderReference=Reference(m.shader),
                serializedHash=HashText(CanonicalObject(new SerializedObject(m))),propertiesHash=PropertyHash(new SerializedObject(m),"m_SavedProperties"),renderQueue=m.renderQueue,illuminationFlags=(int)m.globalIlluminationFlags,instancing=m.enableInstancing,doubleSidedGI=m.doubleSidedGI,
                shaderKeywords=m.shaderKeywords.OrderBy(x=>x,StringComparer.Ordinal).ToArray(),
                enabledLocalKeywords=m.enabledKeywords.Select(k=>k.name+":"+k.isValid).OrderBy(x=>x,StringComparer.Ordinal).ToArray(),underlayEnabled=m.IsKeywordEnabled("UNDERLAY_ON"),shaderDeclaresUnderlay=m.shader!=null&&m.shader.keywordSpace.FindKeyword("UNDERLAY_ON").isValid}).ToArray();
            return result;
        }
        static bool FontEqual(NativeState a,NativeState b)=>a.allFontHash==b.allFontHash&&a.featureTableHash==b.featureTableHash&&a.faceMetricsHash==b.faceMetricsHash&&a.glyphTableHash==b.glyphTableHash&&a.characterTableHash==b.characterTableHash&&a.atlasReferenceHash==b.atlasReferenceHash;
        static bool TexturesEqual(NativeState a,NativeState b)=>JsonUtility.ToJson(new TextureBox{values=a.textures})==JsonUtility.ToJson(new TextureBox{values=b.textures});
        [Serializable] sealed class TextureBox {public TextureState[] values;}
        static bool MaterialsSerializedEqual(NativeState a,NativeState b)=>a.materials.Length==b.materials.Length&&a.materials.Select((m,i)=>m.serializedHash==b.materials[i].serializedHash).All(x=>x);
        static bool MaterialsEffectiveEqual(NativeState a,NativeState b)=>a.materials.Length==b.materials.Length&&a.materials.Select((m,i)=>{var n=b.materials[i];return m.localId==n.localId&&m.shader==n.shader&&m.shaderReference==n.shaderReference&&m.propertiesHash==n.propertiesHash&&m.renderQueue==n.renderQueue&&m.illuminationFlags==n.illuminationFlags&&m.instancing==n.instancing&&m.doubleSidedGI==n.doubleSidedGI&&m.underlayEnabled==n.underlayEnabled&&m.shaderDeclaresUnderlay==n.shaderDeclaresUnderlay&&m.shaderKeywords.SequenceEqual(n.shaderKeywords)&&m.enabledLocalKeywords.SequenceEqual(n.enabledLocalKeywords);}).All(x=>x);
        static string PropertyHash(SerializedObject so,string name){var p=so.FindProperty(name);if(p==null)throw new InvalidOperationException("Expected font property missing: "+name);return HashText(Canonical(p));}
        static string CanonicalObject(SerializedObject so)
        {so.Update();var sb=new StringBuilder();var p=so.GetIterator();bool enter=true;while(p.Next(enter)){sb.Append(Canonical(p));enter=false;}return sb.ToString();}
        static string Canonical(SerializedProperty p)
        {
            if(p==null)return "<missing>";var sb=new StringBuilder();sb.Append(p.name).Append('|').Append(p.type).Append('|').Append(p.propertyType).Append('=');
            if(p.isArray&&p.propertyType!=SerializedPropertyType.String)
            {sb.Append('[').Append(p.arraySize).Append(':');for(int i=0;i<p.arraySize;i++)sb.Append(Canonical(p.GetArrayElementAtIndex(i)));return sb.Append("];\n").ToString();}
            switch(p.propertyType)
            {
                case SerializedPropertyType.Generic:
                    var c=p.Copy();var end=c.GetEndProperty();if(c.Next(true))while(!SerializedProperty.EqualContents(c,end)){sb.Append(Canonical(c));if(!c.Next(false))break;}break;
                case SerializedPropertyType.Integer:case SerializedPropertyType.ArraySize:case SerializedPropertyType.Character:case SerializedPropertyType.LayerMask:sb.Append(p.longValue.ToString(CultureInfo.InvariantCulture));break;
                case SerializedPropertyType.Enum:sb.Append(p.intValue);break;
                case SerializedPropertyType.Boolean:sb.Append(p.boolValue?'1':'0');break;
                case SerializedPropertyType.Float:sb.Append(p.doubleValue.ToString("R",CultureInfo.InvariantCulture));break;
                case SerializedPropertyType.String:sb.Append(p.stringValue?.Length??-1).Append(':').Append(p.stringValue);break;
                case SerializedPropertyType.ObjectReference:sb.Append(Reference(p.objectReferenceValue));break;
                case SerializedPropertyType.Vector2:sb.Append(p.vector2Value.ToString("R"));break;
                case SerializedPropertyType.Vector3:sb.Append(p.vector3Value.ToString("R"));break;
                case SerializedPropertyType.Vector4:sb.Append(p.vector4Value.ToString("R"));break;
                case SerializedPropertyType.Color:sb.Append(p.colorValue.ToString("R"));break;
                case SerializedPropertyType.Rect:sb.Append(p.rectValue.ToString("R"));break;
                case SerializedPropertyType.Bounds:sb.Append(p.boundsValue.ToString("R"));break;
                case SerializedPropertyType.Quaternion:sb.Append(p.quaternionValue.ToString("R"));break;
                case SerializedPropertyType.Vector2Int:sb.Append(p.vector2IntValue);break;
                case SerializedPropertyType.Vector3Int:sb.Append(p.vector3IntValue);break;
                case SerializedPropertyType.Hash128:sb.Append(p.hash128Value);break;
                default:unsupported.Add(p.propertyPath+":"+p.propertyType);sb.Append("UNSUPPORTED");break;
            }
            return sb.Append(";\n").ToString();
        }
        static string LocalId(UnityEngine.Object value){return AssetDatabase.TryGetGUIDAndLocalFileIdentifier(value,out string guid,out long id)?value.GetType().FullName+":"+id:value.GetType().FullName+":"+value.name;}
        static string Reference(UnityEngine.Object value)
        {
            if(value==null)return "null";string path=AssetDatabase.GetAssetPath(value);
            if(path.StartsWith(temporaryRoot+"/",StringComparison.Ordinal))return "LOCAL:"+LocalId(value);
            return AssetDatabase.TryGetGUIDAndLocalFileIdentifier(value,out string guid,out long id)?"EXTERNAL:"+guid+":"+id+":"+value.GetType().FullName:"UNRESOLVED:"+value.GetType().FullName+":"+value.name;
        }
        static string HashText(string value)=>HashBytes(Encoding.UTF8.GetBytes(value));
        static string HashFile(string path)=>HashBytes(File.ReadAllBytes(path));
        static string HashBytes(byte[] data){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();}
    }
}
#endif
