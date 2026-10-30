using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UDT3.UI
{
    /// <summary>One life owner, many additive presentation scenes. Loading has no game effects.</summary>
    public sealed class InGameSceneHost : MonoBehaviour
    {
        private readonly Dictionary<InGameScreenKind, InGameScreenScene> screens = new Dictionary<InGameScreenKind, InGameScreenScene>();
        public bool IsReady { get; private set; }
        public string Failure { get; private set; }
        public int RegisteredSceneCount => screens.Count;

        private void OnEnable()
        {
            if(!Application.isPlaying || !IsReady)return;
            var view=GetComponent<LifeSceneView>();
            if(view==null)return;
            RebindLoadedPresentation(view.lifeUi);RebindLoadedPresentation(view.coreUi);
        }

        private bool RestoreLoadedScreens()
        {
            if(screens.Count==Enum.GetValues(typeof(InGameScreenKind)).Length)return true;
            var restored=new Dictionary<InGameScreenKind,InGameScreenScene>();
            foreach(InGameScreenKind kind in Enum.GetValues(typeof(InGameScreenKind))){
                string path=InGameScreenScene.ScenePath(kind);
                var scene=SceneManager.GetSceneByPath(path);
                if(!scene.isLoaded){Failure="화면 씬이 연결되지 않았습니다: "+path;return false;}
                InGameScreenScene found=null;
                foreach(var root in scene.GetRootGameObjects())
                    foreach(var candidate in root.GetComponentsInChildren<InGameScreenScene>(true)){
                        if(found!=null){Failure="화면 씬 소유자가 중복되었습니다: "+path;return false;}
                        found=candidate;
                    }
                if(found==null || found.kind!=kind){Failure="화면 씬 종류가 올바르지 않습니다: "+path;return false;}
                restored.Add(kind,found);
            }
            screens.Clear();foreach(var pair in restored)screens.Add(pair.Key,pair.Value);
            Failure=null;return true;
        }

        /// <summary>Re-index already loaded additive UI after reload, without loading scenes or a second session.</summary>
        public bool RebindLoadedPresentation(SceneUiRenderer master)
        {
            if(!IsReady || master==null || master.externalPresentation)return false;
            var view=GetComponent<LifeSceneView>();
            if(view==null || (master!=view.lifeUi && master!=view.coreUi))return false;
            if(!RestoreLoadedScreens()){Debug.LogError("[UDT3] 화면 연결 복원 실패: "+Failure,this);return false;}
            master.SetPresentationHost(this);
            try{
                foreach(var screen in screens.Values)
                    foreach(var source in screen.GetComponentsInChildren<SceneUiRenderer>(true))
                        if(source.externalPresentation && source.channel==master.channel)master.RegisterPresentation(source);
                return true;
            }catch(Exception error){Failure="화면 연결 복원 실패: "+error.Message;Debug.LogError("[UDT3] "+Failure,this);return false;}
        }

        public IEnumerator Prepare(LifeSceneView view)
        {
            if (IsReady) yield break;
            var ownerScene = gameObject.scene;
            // Keep the session scene active: Core and existing host lookups intentionally use it.
            SceneManager.SetActiveScene(ownerScene);
            foreach (InGameScreenKind kind in Enum.GetValues(typeof(InGameScreenKind)))
            {
                string path = InGameScreenScene.ScenePath(kind);
                var scene = SceneManager.GetSceneByPath(path);
                if (!scene.isLoaded)
                {
                    AsyncOperation operation = null;
                    try { operation = InGameScreenScene.Load(path); }
                    catch (Exception e) { Failure = path + ": " + e.Message; }
                    if (Failure != null) yield break;
                    if (operation == null) { Failure = "화면 씬을 불러오지 못했습니다: " + path; yield break; }
                    yield return operation;
                    scene = SceneManager.GetSceneByPath(path);
                }
                InGameScreenScene screen = null;
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var candidate in root.GetComponentsInChildren<InGameScreenScene>(true))
                    {
                        if (screen != null) { Failure = "화면 씬 소유자가 중복되었습니다: " + path; yield break; }
                        screen = candidate;
                    }
                if (screen == null || screen.kind != kind) { Failure = "화면 씬 종류가 올바르지 않습니다: " + path; yield break; }
                screens.Add(kind, screen);
                foreach (var source in screen.GetComponentsInChildren<SceneUiRenderer>(true))
                {
                    var master = source.channel == "Core" ? view.coreUi : view.lifeUi;
                    if (master == null) { Failure = "공통 화면 연결이 없습니다: " + source.channel; yield break; }
                    try { master.RegisterPresentation(source); }
                    catch (Exception e) { Failure = "화면 연결 오류: " + e.Message; }
                    if (Failure != null) yield break;
                }
            }
            view.lifeUi.SetPresentationHost(this);
            view.coreUi.SetPresentationHost(this);
            IsReady = true;
        }

        public Transform ParentFor(string channel, string group)
        {
            if(IsReady && screens.Count==0 && !RestoreLoadedScreens())throw new InvalidOperationException(Failure);
            var kind = InGameScreenScene.Resolve(channel, group);
            if (!screens.TryGetValue(kind, out var screen) || screen == null)
                throw new InvalidOperationException("아직 연결되지 않은 화면입니다: " + kind);
            foreach (var renderer in screen.GetComponentsInChildren<SceneUiRenderer>(true))
                if (renderer.channel == channel) return renderer.transform;
            throw new InvalidOperationException("화면 채널이 없습니다: " + kind + "/" + channel);
        }
    }
}
