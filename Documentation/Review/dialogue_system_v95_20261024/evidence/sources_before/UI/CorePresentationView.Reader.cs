using UnityEngine;
namespace UDT3.UI {
 public sealed partial class CorePresentationView {
  private void RevealCoreNow(){shownElements=textElements.Length;}
  private void BindCoreReader(){
   if(choicePopupOpen){DialogueReaderUI.PauseAtChoice();return;}
   if(CurrentLine==null)return;
   LifeLandscapeViewport.Resolve(Screen.width,Screen.height,Screen.safeArea,out _,out var size);
   bool spoken=IsDialogue(CurrentLine);
   DialogueReaderUI.Bind(this,"core:"+GetEntityId()+":"+textIdentity,spoken?CurrentSpeaker:"",resolvedText,IsTextComplete,IsSceneInteractionReady&&!callbackQueued&&!completionCallbackInvoked,
    RevealCoreNow,()=>{TryAdvancePresentation();},DialogueVisuals.Panel(size,!spoken,resolvedText),size);
  }
 }
}
