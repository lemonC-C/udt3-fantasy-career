using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace UDT3.UI
{
    /// <summary>Web-only staged media. UI/data stay local; media groups remain leased for this demo.</summary>
    public sealed class WebProgressiveMedia : MonoBehaviour
    {
        sealed class State
        {
            public WebProgressiveMediaManifest.MediaGroup definition;
            public AssetBundle bundle;
            public bool running,ready;
            public float progress;
            public string failure;
        }
        sealed class SceneTarget
        {
            public WebProgressiveMediaManifest.SceneBinding binding;
            public Component owner;
        }
        static WebProgressiveMedia instance;
        WebProgressiveMediaManifest manifest;
        readonly Dictionary<string,State> states=new Dictionary<string,State>(StringComparer.Ordinal);
        readonly Dictionary<string,UnityEngine.Object> resolved=new Dictionary<string,UnityEngine.Object>(StringComparer.Ordinal);
        readonly Dictionary<string,WebProgressiveMediaManifest.MediaEntry> entries=new Dictionary<string,WebProgressiveMediaManifest.MediaEntry>(StringComparer.Ordinal);
        readonly Dictionary<string,string> resourceTextures=new Dictionary<string,string>(StringComparer.Ordinal);
        readonly Dictionary<string,string> resourceSprites=new Dictionary<string,string>(StringComparer.Ordinal);
        readonly Dictionary<Scene,List<SceneTarget>> sceneTargets=new Dictionary<Scene,List<SceneTarget>>();
        readonly Dictionary<Behaviour,bool> heldInput=new Dictionary<Behaviour,bool>();
        bool entered,reportedPrepared,wasAudioPaused;
#if UNITY_WEBGL && !UNITY_EDITOR
        bool wasKeyboardCaptured;
#endif
        GameObject gate;
        Text gateText;
        Text retryText;
        Button retryButton;
        string gateGroup;
        public bool Entered => entered;
        public bool StartupReady => reportedPrepared;
        public static bool ShouldDeferAudio => instance!=null && !instance.entered;
        public string Failure {get;private set;}
        [Serializable] sealed class Signal {public bool ready;public float progress;public string message;}
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void UDT3_WebPreparationSignal(string eventName,string json);
        [DllImport("__Internal")] static extern void UDT3_WebPreparationReload();
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(instance!=null)return;
            var content=Resources.Load<WebProgressiveMediaManifest>("WebProgressiveMediaManifest");
            if(content==null)return;
            var root=new GameObject("UDT3 Web Preparation");
            instance=root.AddComponent<WebProgressiveMedia>();
            instance.manifest=content;DontDestroyOnLoad(root);instance.Initialize();
#endif
        }
        void Initialize()
        {
            wasAudioPaused=AudioListener.pause;AudioListener.pause=true;
#if UNITY_WEBGL && !UNITY_EDITOR
            wasKeyboardCaptured=WebGLInput.captureAllKeyboardInput;
            WebGLInput.captureAllKeyboardInput=false;
#endif
            try
            {
                foreach(var group in manifest.groups)
                {
                    if(group==null || string.IsNullOrEmpty(group.id) || string.IsNullOrEmpty(group.url) || states.ContainsKey(group.id))
                        throw new InvalidOperationException("Invalid progressive group manifest.");
                    states.Add(group.id,new State{definition=group});
                }
                if(!states.ContainsKey("prologue") || !states.ContainsKey("life"))throw new InvalidOperationException("Missing required media groups.");
                foreach(var entry in manifest.media)
                {
                    if(entry==null || string.IsNullOrEmpty(entry.key) || !states.ContainsKey(entry.group) || entries.ContainsKey(entry.key))
                        throw new InvalidOperationException("Invalid progressive media entry.");
                    entries.Add(entry.key,entry);
                    if(!string.IsNullOrEmpty(entry.resourcePath))
                    {
                        var map=entry.type=="Texture2D"?resourceTextures:entry.type=="Sprite"?resourceSprites:null;
                        if(map!=null)map[NormalizeResource(entry.resourcePath)]=entry.key;
                    }
                }
                SceneManager.sceneLoaded+=OnSceneLoaded;
                SceneManager.sceneUnloaded+=OnSceneUnloaded;
                StartGroup("prologue");StartCoroutine(ReportPrepared());
            }
            catch(Exception error){Failure=error.Message;SignalHost("udt3:preparation-error",new Signal{message="게임을 준비하지 못했습니다. 페이지를 새로고침해 주세요."});Debug.LogException(error);}
        }
        static string NormalizeResource(string path)=>path.Replace('\\','/').TrimStart('/');
        static void SignalHost(string name,Signal signal)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            UDT3_WebPreparationSignal(name,JsonUtility.ToJson(signal));
#endif
        }
        void OnSceneLoaded(Scene scene,LoadSceneMode mode)
        {
            if(!entered)HoldInput(scene);
            try { ApplyScene(scene); }
            catch(Exception error){FailBinding(error);}
        }
        void OnSceneUnloaded(Scene scene){sceneTargets.Remove(scene);}
        void HoldInput(Scene scene)
        {
            foreach(var root in scene.GetRootGameObjects())
            {
                foreach(var system in root.GetComponentsInChildren<EventSystem>(true))Hold(system);
                foreach(var module in root.GetComponentsInChildren<BaseInputModule>(true))Hold(module);
            }
        }
        void Hold(Behaviour behaviour)
        {
            if(behaviour==null || heldInput.ContainsKey(behaviour))return;
            heldInput.Add(behaviour,behaviour.enabled);behaviour.enabled=false;
        }
        void Update()
        {
            if(entered)return;
            // Some UI roots are created by Start after the sceneLoaded notification.
            for(int i=0;i<SceneManager.sceneCount;i++)HoldInput(SceneManager.GetSceneAt(i));
        }
        IEnumerator ReportPrepared()
        {
            while(!entered)
            {
                if(!string.IsNullOrEmpty(Failure))yield break;
                var state=states["prologue"];
                if(!string.IsNullOrEmpty(state.failure))
                {
                    SignalHost("udt3:preparation-error",new Signal{message="시작에 필요한 자료를 준비하지 못했습니다. 다시 시도해 주세요."});yield break;
                }
                var flow=FindAnyObjectByType<FlowSceneController>();
                if(state.ready && flow!=null && flow.screen==GameFlowScreen.Title && flow.IsReady && !flow.IsUiTransitioning)
                {
                    var title=flow.GetComponentInChildren<TitleScreenView>(true);
                    if(title!=null && !title.IsMenuTransitioning)
                    {
                        reportedPrepared=true;
                        SignalHost("udt3:preparation-progress",new Signal{progress=1,message="시작할 준비가 되었어요."});
                        SignalHost("udt3:prepared",new Signal{ready=true,progress=1});yield break;
                    }
                }
                yield return null;
            }
        }
        public void BeginPlaying()
        {
            if(entered || !reportedPrepared || !string.IsNullOrEmpty(Failure))return;
            entered=true;
            AudioListener.pause=wasAudioPaused;
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLInput.captureAllKeyboardInput=wasKeyboardCaptured;
#endif
            foreach(var pair in heldInput)if(pair.Key!=null)pair.Key.enabled=pair.Value;
            heldInput.Clear();
            // Create playback channels inside the trusted Start click, after Unity's
            // window mousedown/touchstart handler has primed its browser audio cache.
            FlowSession.Get().ResumePreparedWebMusic();
            var flow=FindAnyObjectByType<FlowSceneController>();
            if(flow!=null && flow.screen==GameFlowScreen.Title)
                flow.GetComponentInChildren<TitleScreenView>(true)?.ReplayWebPreparedEntrance();
            StartGroup("life");
        }
        void StartGroup(string id)
        {
            if(!states.TryGetValue(id,out var state))throw new InvalidOperationException("Unknown media group: "+id);
            if(state.ready || state.running)return;
            state.failure=null;state.progress=0;StartCoroutine(LoadGroup(state));
        }
        void GroupFailed(State state,string diagnostic)
        {
            state.running=false;state.ready=false;state.failure=diagnostic;
            Debug.LogWarning("[UDT3 Web media] "+state.definition.id+": "+diagnostic,this);
        }
        IEnumerator LoadGroup(State state)
        {
            state.running=true;
            if(state.bundle==null)
            {
                UnityWebRequest request=null;
                try { request=UnityWebRequestAssetBundle.GetAssetBundle(state.definition.url,state.definition.crc); }
                catch(Exception error){GroupFailed(state,error.Message);}
                if(request==null)yield break;
                using(request)
                {
                    request.timeout=180;
                    var operation=request.SendWebRequest();
                    while(!operation.isDone)
                    {
                        state.progress=Mathf.Clamp01(request.downloadProgress)*.75f;
                        if(!entered)SignalHost("udt3:preparation-progress",new Signal{progress=state.progress,message="이야기를 준비하고 있어요."});
                        yield return null;
                    }
                    if(request.result!=UnityWebRequest.Result.Success){GroupFailed(state,request.error??"Media download failed.");yield break;}
                    try { state.bundle=DownloadHandlerAssetBundle.GetContent(request); }
                    catch(Exception error){GroupFailed(state,error.Message);}
                    if(state.bundle==null){if(state.failure==null)GroupFailed(state,"Media bundle was empty.");yield break;}
                }
            }
            var selected=new List<WebProgressiveMediaManifest.MediaEntry>();
            foreach(var entry in manifest.media)if(entry.group==state.definition.id)selected.Add(entry);
            int completed=0;
            foreach(var entry in selected)
            {
                if(resolved.ContainsKey(entry.key)){completed++;continue;}
                AssetBundleRequest operation=null;
                try
                {
                    operation=entry.type=="Sprite"?state.bundle.LoadAssetWithSubAssetsAsync<Sprite>(entry.assetName):
                        state.bundle.LoadAssetAsync(entry.assetName,entry.type=="Texture2D"?typeof(Texture2D):entry.type=="AudioClip"?typeof(AudioClip):throw new InvalidOperationException("Unsupported media type: "+entry.type));
                }
                catch(Exception error){GroupFailed(state,error.Message);}
                if(operation==null)yield break;
                yield return operation;
                UnityEngine.Object value=operation.asset;
                if(entry.type=="Sprite")
                {
                    value=null;
                    foreach(var item in operation.allAssets)if(item is Sprite sprite && sprite.name==entry.subAssetName){value=sprite;break;}
                }
                if(value==null){GroupFailed(state,"Missing media entry: "+entry.key);yield break;}
                if(value is AudioClip clip)
                {
                    if(clip.loadState==AudioDataLoadState.Unloaded)clip.LoadAudioData();
                    float deadline=Time.realtimeSinceStartup+45;
                    while((clip.loadState==AudioDataLoadState.Loading || clip.loadState==AudioDataLoadState.Unloaded || (clip.loadState==AudioDataLoadState.Loaded && clip.length<=0)) && Time.realtimeSinceStartup<deadline)yield return null;
                    if(clip.loadState!=AudioDataLoadState.Loaded || clip.length<=0){GroupFailed(state,"Audio did not become ready: "+entry.key);yield break;}
                }
                resolved.Add(entry.key,value);completed++;
                state.progress=.75f+.24f*completed/Mathf.Max(1,selected.Count);
                if(!entered)SignalHost("udt3:preparation-progress",new Signal{progress=state.progress,message="화면과 소리를 준비하고 있어요."});
                // Keep GPU upload/audio work spread across frames during the current story.
                yield return null;
            }
            try
            {
                foreach(var binding in manifest.assetBindings)
                    if(entries[binding.key].group==state.definition.id)SetBinding(binding.owner,binding.propertyPath,resolved[binding.key]);
                for(int i=0;i<SceneManager.sceneCount;i++)ApplyScene(SceneManager.GetSceneAt(i));
            }
            catch(Exception error){GroupFailed(state,error.ToString());yield break;}
            state.running=false;state.ready=true;state.progress=1;
            Debug.Log("[UDT3 Web media] Ready "+state.definition.id+" entries="+selected.Count,this);
        }
        public static IEnumerator PrepareScreen(GameFlowScreen screen)
        {
            if(instance==null)yield break;
            string group=screen==GameFlowScreen.Prologue?"prologue":screen==GameFlowScreen.Life?"life":null;
            if(group==null)yield break;
            var state=instance.states[group];instance.StartGroup(group);
            while(!state.ready)
            {
                instance.ShowGate(group,state);
                yield return null;
            }
            if(!string.IsNullOrEmpty(instance.Failure))
            {
                instance.ShowGate(group,state);
                while(true)yield return null;
            }
            instance.ApplyScene(SceneManager.GetActiveScene());instance.HideGate();
        }
        void ShowGate(string group,State state)
        {
            gateGroup=group;
            if(gate==null)
            {
                gate=new GameObject("다음 장면 준비",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
                gate.transform.SetParent(transform,false);var canvas=gate.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32760;
                var scaler=gate.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
                var shade=new GameObject("Background",typeof(RectTransform),typeof(Image));shade.transform.SetParent(gate.transform,false);Stretch((RectTransform)shade.transform);shade.GetComponent<Image>().color=new Color(0,0,0,.86f);
                var typography=Resources.FindObjectsOfTypeAll<GameTypography>();var font=typography.Length>0?typography[0].InterfaceFont:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                var label=new GameObject("Message",typeof(RectTransform),typeof(Text));label.transform.SetParent(gate.transform,false);var rect=(RectTransform)label.transform;rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(1050,140);rect.anchoredPosition=new Vector2(0,30);
                gateText=label.GetComponent<Text>();gateText.font=font;gateText.fontSize=30;gateText.color=Color.white;gateText.alignment=TextAnchor.MiddleCenter;gateText.raycastTarget=false;
                var button=new GameObject("Retry",typeof(RectTransform),typeof(Image),typeof(Button));button.transform.SetParent(gate.transform,false);var br=(RectTransform)button.transform;br.anchorMin=br.anchorMax=new Vector2(.5f,.5f);br.sizeDelta=new Vector2(280,70);br.anchoredPosition=new Vector2(0,-100);button.GetComponent<Image>().color=Color.white;retryButton=button.GetComponent<Button>();retryButton.onClick.AddListener(RetryOrReload);
                var bt=new GameObject("Label",typeof(RectTransform),typeof(Text));bt.transform.SetParent(button.transform,false);Stretch((RectTransform)bt.transform);retryText=bt.GetComponent<Text>();retryText.font=font;retryText.fontSize=28;retryText.alignment=TextAnchor.MiddleCenter;retryText.color=new Color32(0x19,0x2a,0x51,255);retryText.text="다시 시도";retryText.raycastTarget=false;
            }
            gate.SetActive(true);bool failed=!string.IsNullOrEmpty(state.failure)||!string.IsNullOrEmpty(Failure);
            bool requiresReload=!string.IsNullOrEmpty(Failure);
            gateText.text=requiresReload?"화면을 준비하지 못했습니다. 페이지를 새로고침해 주세요.":failed?"자료를 준비하지 못했습니다. 다시 시도해 주세요.":"다음 장면을 준비하고 있어요.  "+Mathf.RoundToInt(state.progress*100)+"%";
            retryText.text=requiresReload?"새로고침":"다시 시도";
            retryButton.gameObject.SetActive(failed);retryButton.interactable=true;
        }
        void RetryOrReload()
        {
            if(string.IsNullOrEmpty(Failure)){StartGroup(gateGroup);return;}
#if UNITY_WEBGL && !UNITY_EDITOR
            UDT3_WebPreparationReload();
#endif
        }
        static void Stretch(RectTransform rect){rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;}
        void HideGate(){if(gate!=null)gate.SetActive(false);}
        void FailBinding(Exception error)
        {
            Failure=error.Message;Debug.LogException(error,this);
            if(!entered)SignalHost("udt3:preparation-error",new Signal{message="화면을 준비하지 못했습니다. 페이지를 새로고침해 주세요."});
        }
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
        public static void SetBinding(UnityEngine.Object owner,string propertyPath,UnityEngine.Object value)
        {
            if(owner==null)throw new InvalidOperationException("A progressive media owner is missing.");
            if(owner is Material material && propertyPath.StartsWith("@texture:",StringComparison.Ordinal)){material.SetTexture(propertyPath.Substring(9),(Texture)value);return;}
            if(owner is AudioSource source && (propertyPath=="m_audioClip" || propertyPath=="m_AudioClip" || propertyPath=="clip")){source.clip=(AudioClip)value;return;}
            if(owner is Image image && (propertyPath=="m_Sprite" || propertyPath=="m_OverrideSprite")){if(propertyPath=="m_Sprite")image.sprite=(Sprite)value;else image.overrideSprite=(Sprite)value;return;}
            if(owner is RawImage raw && propertyPath=="m_Texture"){raw.texture=(Texture)value;return;}
            if(owner is SpriteRenderer renderer && propertyPath=="m_Sprite"){renderer.sprite=(Sprite)value;return;}
            string path=propertyPath.Replace(".Array.data[","[");
            Assign(owner,path.Split('.'),0,value);
        }
        static object Assign(object owner,string[] segments,int offset,UnityEngine.Object value)
        {
            if(owner==null)throw new InvalidOperationException("Null progressive field owner.");
            string token=segments[offset];int bracket=token.IndexOf('[');string name=bracket<0?token:token.Substring(0,bracket);
            FieldInfo field=null;for(Type type=owner.GetType();type!=null && field==null;type=type.BaseType)field=type.GetField(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.DeclaredOnly);
            if(field==null)throw new InvalidOperationException("Progressive field was not found: "+owner.GetType().FullName+"."+name);
            bool last=offset==segments.Length-1;
            if(bracket>=0)
            {
                int index=int.Parse(token.Substring(bracket+1,token.Length-bracket-2));var list=field.GetValue(owner) as IList;
                if(list==null || index<0 || index>=list.Count)throw new InvalidOperationException("Progressive array path is invalid: "+token);
                list[index]=last?value:Assign(list[index],segments,offset+1,value);field.SetValue(owner,list);
            }
            else field.SetValue(owner,last?(object)value:Assign(field.GetValue(owner),segments,offset+1,value));
            return owner;
        }
        // The music room keeps identifiers in the base build, never remote clip references.
        // Reuse the same resident group lease as gameplay instead of downloading duplicate songs.
        public static AudioClip TryAudioClip(string key)
        {
            if(instance==null || string.IsNullOrEmpty(key))return null;
            return instance.resolved.TryGetValue(key,out var value)?value as AudioClip:null;
        }
        public static IEnumerator PrepareMusicTrack(string key)
        {
            if(instance==null || string.IsNullOrEmpty(key))yield break;
            if(!instance.entries.TryGetValue(key,out var entry) || entry.type!="AudioClip")yield break;
            var owner=instance;
            var state=owner.states[entry.group];
            owner.StartGroup(entry.group);
            // A failed request must return control to the player so another click can retry.
            // The room supplies its own loading state; it must not raise the scene-change gate.
            while(instance==owner && state.running && !state.ready)yield return null;
        }
        public static Texture2D TryResourceTexture(string resourcePath)
        {
            if(instance==null || string.IsNullOrEmpty(resourcePath))return null;
            return instance.resourceTextures.TryGetValue(NormalizeResource(resourcePath),out var key)&&instance.resolved.TryGetValue(key,out var value)?value as Texture2D:null;
        }
        public static Sprite TryResourceSprite(string resourcePath)
        {
            if(instance==null || string.IsNullOrEmpty(resourcePath))return null;
            return instance.resourceSprites.TryGetValue(NormalizeResource(resourcePath),out var key)&&instance.resolved.TryGetValue(key,out var value)?value as Sprite:null;
        }
        void OnDestroy()
        {
            SceneManager.sceneLoaded-=OnSceneLoaded;
            SceneManager.sceneUnloaded-=OnSceneUnloaded;
            sceneTargets.Clear();
            if(instance!=this)return;
            if(!entered)AudioListener.pause=wasAudioPaused;
#if UNITY_WEBGL && !UNITY_EDITOR
            if(!entered)WebGLInput.captureAllKeyboardInput=wasKeyboardCaptured;
#endif
            instance=null;
            // Bundles stay leased while story logs/audio may still reference their media.
        }
    }
}
