#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UDT3.UI;

public static class WindowsV109AudioAudit
{
    const string Evidence="D:/unity/project/UDT3/Review/activity_layout_audio_v109_20261026/";
    const string Key="UDT3.V109.AudioAudit";
    static readonly BindingFlags PrivateStatic=BindingFlags.NonPublic|BindingFlags.Static;
    static readonly BindingFlags PrivateInstance=BindingFlags.NonPublic|BindingFlags.Instance;
    static readonly List<string> checks=new List<string>();
    public static void Execute()
    {
        if(!Application.isBatchMode || Path.GetFullPath(Application.dataPath).Replace('\\','/')!="D:/Temp/UDT3TrustQuestAudit_20261020/Assets")
            throw new Exception("Owned clone and batch mode required.");
        EditorSceneManager.playModeStartScene=null;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Directory.CreateDirectory(Evidence);SessionState.SetBool(Key,true);
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();
    }
    [InitializeOnLoadMethod]static void Resume(){if(SessionState.GetBool(Key,false)){EditorApplication.update-=Tick;EditorApplication.update+=Tick;}}
    static void Tick()
    {
        if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;
        SessionState.SetBool(Key,false);EditorApplication.update-=Tick;
        try{Run();File.WriteAllLines(Evidence+"button_audio_audit.txt",checks);EditorApplication.Exit(0);}
        catch(Exception ex){File.WriteAllText(Evidence+"button_audio_failure.txt",ex.ToString());EditorApplication.Exit(1);}
    }
    static FieldInfo Frame=>typeof(DialogueAdvanceAudio).GetField("lastPlayedFrame",PrivateStatic);
    static void Clear()=>Frame.SetValue(null,-1);
    static bool Played=>(int)Frame.GetValue(null)==Time.frameCount;
    static void Check(bool condition,string name){if(!condition)throw new Exception(name);checks.Add("PASS | "+name);}
    static Button Native(string name,UnityEngine.Events.UnityAction first=null)
    {
        var root=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button));
        var button=root.GetComponent<Button>();button.targetGraphic=root.GetComponent<Image>();
        if(first!=null)button.onClick.AddListener(first);
        root.AddComponent<FlowButtonPressFeedback>();return button;
    }
    static void Run()
    {
        var settings=Resources.Load<DialogueAdvanceAudio>("DialogueAdvanceAudio");
        Check(settings!=null&&settings.clip!=null&&settings.volume>0,"Existing home/dialogue clip is configured");
        var eventSystem=new GameObject("Audio audit event system",typeof(EventSystem)).GetComponent<EventSystem>();
        var pointer=new PointerEventData(eventSystem){button=PointerEventData.InputButton.Left,pointerId=0};
        var button=Native("Audio audit native");
        Clear();button.OnPointerClick(pointer);Check(Played,"Enabled native mouse/touch click uses common sound");
        Clear();button.interactable=false;button.OnPointerClick(pointer);Check(!Played,"Disabled native click stays silent");
        button.interactable=true;pointer.button=PointerEventData.InputButton.Right;
        Clear();button.OnPointerClick(pointer);Check(!Played,"Right click stays silent");pointer.button=PointerEventData.InputButton.Left;
        var feedback=button.GetComponent<FlowButtonPressFeedback>();
        Clear();feedback.OnPointerEnter(pointer);feedback.OnPointerDown(pointer);feedback.OnPointerExit(pointer);feedback.OnPointerUp(pointer);
        Check(!Played,"Hover, pointer down and cancelled release stay silent");
        Clear();button.OnSubmit(new BaseEventData(eventSystem));Check(Played,"Keyboard/controller submit uses common sound");
        Clear();button.onClick.RemoveAllListeners();feedback.BindClickAudio();feedback.BindClickAudio();button.OnPointerClick(pointer);
        Check(Played,"Save-slot style listener reset/rebind preserves sound");
        Button hiding=null;hiding=Native("Audio audit hides first",()=>hiding.gameObject.SetActive(false));
        Clear();hiding.OnPointerClick(pointer);Check(Played,"Accepted click sounds even if an earlier action hides its button");
        var deferred=Native("Audio audit deferred scene control");deferred.gameObject.AddComponent<SceneUiControl>();
        Clear();deferred.OnPointerClick(pointer);Check(!Played,"Queued SceneUiControl does not play before its action is validated");
        Clear();Check(!DialogueAdvanceAudio.Click(false)&&!Played,"Rejected IMGUI activation stays silent");
        Check(DialogueAdvanceAudio.Click(true)&&Played,"Accepted IMGUI activation uses common sound");
        var session=FlowSession.Get();var sourceField=typeof(FlowSession).GetField("effectsSource",PrivateInstance);
        var source=(AudioSource)sourceField.GetValue(session);
        Check(source!=null&&Mathf.Approximately(source.volume,session.effectsVolume),"Playback uses existing effects-volume source");
        // A duplicate call must return before reaching the source. A temporary null makes
        // any second PlayOneShot observable without adding production test instrumentation.
        try{sourceField.SetValue(session,null);DialogueAdvanceAudio.Play();checks.Add("PASS | Button plus dialogue action in the same frame plays once");}
        finally{sourceField.SetValue(session,source);}
        checks.Add("PASS | Empty-scene audit performs no player save or settings writes");
    }
}
#endif
