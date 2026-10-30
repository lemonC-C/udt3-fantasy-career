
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
  sealed class SceneTarget
        {
            public WebProgressiveMediaManifest.SceneBinding binding;
            public Component owner;
        }
void OnSceneUnloaded(Scene scene){sceneTargets.Remove(scene);}
void ApplyScene(Scene scene)
        {
            if(!scene.IsValid() || !scene.isLoaded)return;
            foreach(var target in CaptureSceneTargets(scene))
            {
                if(!resolved.TryGetValue(target.binding.key,out var value))continue;
                if(target.owner==null)throw new InvalidOperationException("A captured progressive scene owner was destroyed: "+target.binding.propertyPath);
                SetBinding(target.owner,target.binding.propertyPath,value);
            }
        }
List<SceneTarget> CaptureSceneTargets(Scene scene)
        {
            if(sceneTargets.TryGetValue(scene,out var targets))return targets;
            targets=new List<SceneTarget>();
            // Capture authored owners at sceneLoaded, even while their media is pending.
            // GameAspectRatio reparents Canvas children in LateUpdate; a slow download
            // or Retry must still hydrate these exact components after that layout pass.
            foreach(var binding in manifest.sceneBindings)
            {
                if(binding.scenePath!=scene.path)continue;
                var transform=FindTransform(scene,binding);var type=Type.GetType(binding.componentType,true);
                Component selected=null;int ordinal=0;
                foreach(var component in transform.GetComponents<Component>())if(component!=null && component.GetType()==type)
                {if(ordinal++==binding.componentIndex){selected=component;break;}}
                if(selected==null)throw new InvalidOperationException("Media scene component was not found: "+binding.componentType);
                targets.Add(new SceneTarget{binding=binding,owner=selected});
            }
            sceneTargets.Add(scene,targets);return targets;
        }
static Transform FindTransform(Scene scene,WebProgressiveMediaManifest.SceneBinding binding)
        {
            Transform result=null;int ordinal=0;
            foreach(var root in scene.GetRootGameObjects())if(root.name==binding.rootName && ordinal++==binding.rootOrdinal){result=root.transform;break;}
            if(result==null)throw new InvalidOperationException("Media scene root was not found: "+binding.rootName);
            for(int i=0;i<binding.childIndices.Length;i++)
            {
                int index=binding.childIndices[i];string name=binding.childNames[i];Transform next=index>=0&&index<result.childCount?result.GetChild(index):null;
                if(next==null || next.name!=name)
                {
                    next=null;foreach(Transform child in result)if(child.name==name){if(next!=null)throw new InvalidOperationException("Ambiguous media scene child: "+name);next=child;}
                }
                if(next==null)throw new InvalidOperationException("Media scene child was not found: "+name);result=next;
            }
            return result;
        }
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
