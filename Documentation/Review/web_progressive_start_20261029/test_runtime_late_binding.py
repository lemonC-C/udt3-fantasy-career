"""Regression harness for the exact late-binding target-cache methods.
No Unity project or game state is launched or changed; native scene objects are
represented by a small hierarchy fixture. Full-runtime API compilation is separate.
"""
from pathlib import Path
import hashlib,json,subprocess
ROOT=Path(__file__).resolve().parent
RUNTIME=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive/Assets/_UDT3/Scripts/UI/WebProgressiveMedia.cs')
UNITY=Path('D:/Unity/6000.6.0f1/Editor/Data/MonoBleedingEdge')
source=RUNTIME.read_text(encoding='utf-8-sig')
def block(signature):
    start=source.index(signature)
    opening=source.index('{',start)
    depth=0
    for i in range(opening,len(source)):
        if source[i]=='{':depth+=1
        elif source[i]=='}':
            depth-=1
            if depth==0:return source[start:i+1]
    raise AssertionError(signature)
methods='\n'.join(block(s) for s in ['sealed class SceneTarget','void OnSceneUnloaded(Scene scene)','void ApplyScene(Scene scene)','List<SceneTarget> CaptureSceneTargets(Scene scene)','static Transform FindTransform(Scene scene,WebProgressiveMediaManifest.SceneBinding binding)'])
assert 'SceneManager.sceneUnloaded+=OnSceneUnloaded;' in source
assert 'SceneManager.sceneUnloaded-=OnSceneUnloaded;' in source
assert 'sceneTargets.Clear();' in block('void OnDestroy()')
fixture=r"""
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace UnityEngine {
 public class Object {}
 public class Component:Object {}
 public sealed class Payload:Object {}
 public sealed class GameObject {
  public string name; public Transform transform;
  public GameObject(string n){name=n;transform=new Transform(this);}
 }
 public sealed class Transform:IEnumerable<Transform> {
  public GameObject gameObject;
  public string name=>gameObject.name;
  public readonly List<Transform> children=new List<Transform>();
  public readonly List<Component> components=new List<Component>();
  public int childCount=>children.Count;
  public Transform(GameObject g){gameObject=g;}
  public Transform GetChild(int index)=>children[index];
  public T[] GetComponents<T>() where T:class {
   var result=new List<T>();foreach(var c in components)if(c is T)result.Add(c as T);return result.ToArray();
  }
  public IEnumerator<Transform> GetEnumerator()=>children.GetEnumerator();
  IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
 }
}
namespace UnityEngine.SceneManagement {
 public struct Scene {
  public int identity;public string path;public bool isLoaded;public List<GameObject> roots;
  public bool IsValid()=>roots!=null;
  public GameObject[] GetRootGameObjects()=>roots.ToArray();
  public override bool Equals(object other)=>other is Scene&&((Scene)other).identity==identity;
  public override int GetHashCode()=>identity;
 }
}
namespace UDT3.UI {
 public sealed class MediaOwner:Component {public UnityEngine.Object payload;}
 public sealed class WebProgressiveMediaManifest {
  public sealed class SceneBinding {
   public string scenePath,rootName,componentType,propertyPath,key;
   public int rootOrdinal,componentIndex;public int[] childIndices;public string[] childNames;
  }
  public readonly List<SceneBinding> sceneBindings=new List<SceneBinding>();
 }
 public sealed class WebProgressiveMedia {
  WebProgressiveMediaManifest manifest=new WebProgressiveMediaManifest();
  readonly Dictionary<string,UnityEngine.Object> resolved=new Dictionary<string,UnityEngine.Object>();
  readonly Dictionary<Scene,List<SceneTarget>> sceneTargets=new Dictionary<Scene,List<SceneTarget>>();
  static void SetBinding(UnityEngine.Object owner,string propertyPath,UnityEngine.Object value){
   if(propertyPath!="payload")throw new Exception("Fixture property mismatch");
   ((MediaOwner)owner).payload=value;
  }
  __METHODS__
  sealed class Fixture {
   public Scene scene;public Transform canvas,parent;public MediaOwner first,second;
   public Fixture(int id){
    var root=new GameObject("04 InGame");
    canvas=new GameObject("UI").transform;
    parent=new GameObject("05_Life").transform;
    root.transform.children.Add(canvas);canvas.children.Add(parent);
    first=new MediaOwner();second=new MediaOwner();
    parent.components.Add(first);parent.components.Add(second);
    scene=new Scene{identity=id,path="04_InGame.unity",isLoaded=true,roots=new List<GameObject>{root}};
   }
   public void WrapCanvas(){
    var frame=new GameObject("16:9 wrapper").transform;
    frame.children.AddRange(canvas.children);canvas.children.Clear();canvas.children.Add(frame);
   }
  }
  void AddBinding(int ordinal=0){
   manifest.sceneBindings.Add(new WebProgressiveMediaManifest.SceneBinding {
    scenePath="04_InGame.unity",rootName="04 InGame",rootOrdinal=0,
    childIndices=new[]{0,0},childNames=new[]{"UI","05_Life"},
    componentType=typeof(MediaOwner).AssemblyQualifiedName,componentIndex=ordinal,
    propertyPath="payload",key="life-media"
   });
  }
  static void Check(bool value,string message){if(!value)throw new Exception(message);}
  static bool Throws(Action action){try{action();return false;}catch(InvalidOperationException){return true;}}
  static int Main(){
   int passed=0;
   var late=new WebProgressiveMedia();late.AddBinding();
   var f=new Fixture(1);late.ApplyScene(f.scene);
   Check(late.sceneTargets.Count==1&&f.first.payload==null,"Pending media must capture owner before it resolves");
   f.WrapCanvas();
   Check(Throws(()=>FindTransform(f.scene,late.manifest.sceneBindings[0])),"Fixture must reproduce the original path failure after canvas wrapping");
   var media=new Payload();late.resolved["life-media"]=media;late.ApplyScene(f.scene);
   Check(f.first.payload==media,"Delayed media must hydrate the pre-wrap owner");passed++;
   var ready=new WebProgressiveMedia();ready.AddBinding();var r=new Fixture(2);
   ready.resolved["life-media"]=media;ready.ApplyScene(r.scene);
   Check(r.first.payload==media,"Ready-before-load startup must still hydrate normally");passed++;
   var ordinal=new WebProgressiveMedia();ordinal.AddBinding(1);var o=new Fixture(3);
   ordinal.ApplyScene(o.scene);o.WrapCanvas();ordinal.resolved["life-media"]=media;ordinal.ApplyScene(o.scene);
   Check(o.first.payload==null&&o.second.payload==media,"Exact component ordinal must be retained");passed++;
   late.OnSceneUnloaded(f.scene);Check(late.sceneTargets.Count==0,"Unloading must release every owner in that scene");
   var replacement=new Fixture(1);var replacementMedia=new Payload();late.resolved["life-media"]=replacementMedia;
   late.ApplyScene(replacement.scene);
   Check(replacement.first.payload==replacementMedia&&f.first.payload==media,"Reused scene identity must recapture new owners and leave stale owners alone");passed++;
   var invalid=new WebProgressiveMedia();invalid.AddBinding();var bad=new Fixture(4);bad.canvas.children.Clear();
   Check(Throws(()=>invalid.ApplyScene(bad.scene))&&invalid.sceneTargets.Count==0,"Missing authored child must still fail without caching partial targets");passed++;
   var destroyed=new WebProgressiveMedia();destroyed.AddBinding();var d=new Fixture(5);destroyed.ApplyScene(d.scene);
   destroyed.sceneTargets[d.scene][0].owner=null;destroyed.resolved["life-media"]=media;
   Check(Throws(()=>destroyed.ApplyScene(d.scene)),"Destroyed captured owner must fail explicitly");passed++;
   Console.WriteLine("PASS "+passed+" exact-method hierarchy regression scenarios; scene unload registration/disposal guards also PASS");
   return 0;
  }
 }
}
"""
harness=ROOT/'RuntimeLateBindingRegression.cs'
harness.write_text(fixture.replace('__METHODS__',methods),encoding='utf-8')
exe=ROOT/'RuntimeLateBindingRegression.exe'
compile_run=subprocess.run([str(UNITY/'bin/mono.exe'),str(UNITY/'lib/mono/4.5/mcs.exe'),'-sdk:4.8','-langversion:latest','-out:'+str(exe),str(harness)],capture_output=True,text=True,encoding="utf-8",errors="replace")
assert compile_run.returncode==0,compile_run.stdout+compile_run.stderr
run=subprocess.run([str(UNITY/'bin/mono.exe'),str(exe)],capture_output=True,text=True,encoding="utf-8",errors="replace")
assert run.returncode==0,run.stdout+run.stderr
receipt={'status':'PASS','runtimeSha256':hashlib.sha256(RUNTIME.read_bytes()).hexdigest(),'scenariosPassed':6,'sceneUnloadWiring':'PASS','output':run.stdout.strip().lstrip(chr(0xfeff)),'scope':'Exact production capture/apply/find/unload methods compiled against synthetic scene/hierarchy objects; not a browser or Unity playthrough.'}
(ROOT/'runtime-late-binding-regression.json').write_text(json.dumps(receipt,indent=2)+'\n',encoding='utf-8')
print(json.dumps(receipt))
