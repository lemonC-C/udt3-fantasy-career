#if UNITY_EDITOR
using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.State;
using UDT3.UI;
namespace UDT3.EditorTools
{
    [InitializeOnLoad]
    public static class C04CandidateRehearsalMenu
    {
        const string Key="UDT3.C04.CheckedRehearsal";
        static C04CandidateRehearsalMenu(){EditorApplication.playModeStateChanged+=Changed;}
        [MenuItem("UDT3/Play Tests/C04 정본/4책임 새 검수")]
        static void Default()=>Start(false,false);
        static void Bonus()=>Start(true,false);
        [MenuItem("UDT3/Play Tests/C04 정본/직전 검수 이어하기")]
        static void Resume()=>Start(SessionState.GetBool(Key+".bonus",false),true);
        static void Start(bool bonus,bool resume)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)throw new InvalidOperationException("Play를 종료하고 컴파일 완료 후 실행해주세요.");
            SessionState.SetBool(Key+".bonus",bonus);SessionState.SetBool(Key+".resume",resume);SessionState.SetBool(Key+".pending",true);
            EditorApplication.EnterPlaymode();
        }
        static void Changed(PlayModeStateChange change)
        {
            if(change==PlayModeStateChange.ExitingPlayMode||change==PlayModeStateChange.EnteredEditMode)
            {ReleaseOwnedHosts();return;}
            if(change!=PlayModeStateChange.EnteredPlayMode||!SessionState.GetBool(Key+".pending",false))return;
            SessionState.SetBool(Key+".pending",false);
            ReleaseOwnedHosts();
            try
            {
                bool bonus=SessionState.GetBool(Key+".bonus",false),resume=SessionState.GetBool(Key+".resume",false);
                string root="Tools/C04BindingReview_20261007/";
                string file="c04-default-candidate.json";
                // Source integrity is checked against the sealed packet. This is not a live Catalog import.
                string manifest=File.ReadAllText(root+"full-pack-manifest.json");
                using(var hash=SHA256.Create())
                {string digest=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(root+file))).Replace("-","").ToLowerInvariant();if(!manifest.Contains(digest))throw new InvalidOperationException("검수 데이터 해시가 일치하지 않습니다.");}
                var definition=ScriptableObject.CreateInstance<CoreEventDefinition>();definition.hideFlags=HideFlags.DontSave;
                JsonUtility.FromJsonOverwrite(File.ReadAllText(root+file),definition);
                string directory=Path.Combine(Application.persistentDataPath,"Technical","CheckedCoreRehearsal");Directory.CreateDirectory(directory);
                string path=Path.Combine(directory,"c04_default.json");
                RunState state;
                if(resume)
                {if(!File.Exists(path)||!RunStateFileStore.TryLoad(path,out state,out _))throw new InvalidOperationException("이어갈 별도 검수 기록이 없습니다.");}
                else
                {
                    state=RunState.CreateDebugInitialState(definition.EventId.Value,definition.OpeningNodeId.Value);
                    foreach(var gate in definition.StatGates)state.PlayerState.SetStatValueForDebug(gate.StatId.Value,42);
                    // A new test preserves an older technical checkpoint rather than deleting it.
                    if(File.Exists(path))File.Copy(path,path+"."+DateTime.UtcNow.Ticks+".previous");
                }
                var host=new GameObject("Checked C04 Rehearsal");host.SetActive(false);host.hideFlags=HideFlags.DontSave;
                // IMGUI needs an active Game-view camera on every fresh Play entry.
                // Never depend on a camera belonging to the scene roots we disable below.
                var cameraObject=new GameObject("Checked C04 Rehearsal Camera");
                cameraObject.transform.SetParent(host.transform,false);
                var rehearsalCamera=cameraObject.AddComponent<Camera>();
                rehearsalCamera.clearFlags=CameraClearFlags.SolidColor;
                rehearsalCamera.backgroundColor=GameGuiTheme.SceneColor;
                rehearsalCamera.cullingMask=0;
                rehearsalCamera.orthographic=true;
                rehearsalCamera.targetDisplay=0;
                var controller=host.AddComponent<C04CandidateRehearsalStatus>();controller.Definition=definition;
                var runner=host.AddComponent<CoreEventRunner>();var view=host.AddComponent<CorePresentationView>();controller.View=view;
                bool Writer(RunState value,string checkpointReason)
                {
                    bool saved=RunStateFileStore.TrySave(value,path,out _);
                    if(saved)Debug.Log("[UDT3] C04 Checked Save | Reason: "+checkpointReason+" | Node: "+value.CurrentNodeId.Value+" | Path: "+path);
                    else Debug.LogError("[UDT3] C04 Checked Save Failed | Reason: "+checkpointReason+" | Path: "+path);
                    return saved;
                }
                if(!runner.TryInitializeOwnedSession(definition,state,resume,Writer,out string reason))throw new InvalidOperationException(reason);
                if(resume)Debug.Log("[UDT3] C04 Checked Resume | Node: "+runner.RunState.CurrentNodeId.Value+" | Path: "+path);
                view.BindRunner(runner,AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset"),()=>{view.enabled=false;controller.Completed=true;});
                if(!resume&&!Writer(state,"CHECKED_REHEARSAL_START"))throw new IOException("검수 저장 실패");
                // Only the running Play session is isolated. Edit-mode scene objects return on Stop.
                foreach(var sceneRoot in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())if(sceneRoot!=host)sceneRoot.SetActive(false);
                host.SetActive(true);
            }
            catch(Exception exception){Debug.LogError("[UDT3] Checked Core rehearsal failed: "+exception.Message);EditorApplication.ExitPlaymode();}
        }
        private static void ReleaseOwnedHosts()
        {
            // DontSave objects can outlive scene restoration when domain reload is disabled.
            // Dispose only this tool's transient hosts, never original scene objects.
            foreach(var owner in Resources.FindObjectsOfTypeAll<C04CandidateRehearsalStatus>())
                if(owner!=null && owner.gameObject.name=="Checked C04 Rehearsal" &&
                   (owner.gameObject.hideFlags&HideFlags.DontSave)==HideFlags.DontSave)
                    UnityEngine.Object.DestroyImmediate(owner.gameObject);
        }
    }
    public sealed class C04CandidateRehearsalStatus:MonoBehaviour
    {
        public CoreEventDefinition Definition;public CorePresentationView View;public bool Completed;
        void OnGUI()
        {
            if(!Completed)return;
            GUI.Box(new Rect(Screen.width*.32f,Screen.height*.35f,Screen.width*.36f,140),"C04 검수를 마쳤습니다.");
            if(GUI.Button(new Rect(Screen.width*.4f,Screen.height*.35f+70,Screen.width*.2f,45),"검수 종료"))EditorApplication.ExitPlaymode();
        }
        void OnDestroy(){if(Definition!=null)UnityEngine.Object.DestroyImmediate(Definition);}
    }
}
#endif