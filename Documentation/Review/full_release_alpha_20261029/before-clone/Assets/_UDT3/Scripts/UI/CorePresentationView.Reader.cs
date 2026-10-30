using UnityEngine;
namespace UDT3.UI {
 public sealed partial class CorePresentationView {
  private void RevealCoreNow(){shownElements=textElements.Length;}
  private void BindCoreReader(){
   if(choicePopupOpen){DialogueReaderUI.PauseAtChoice();return;}
   if(CurrentLine==null)return;
   LifeLandscapeViewport.Resolve(Screen.width,Screen.height,Screen.safeArea,out _,out var size);
   bool spoken=IsDialogue(CurrentLine);
   var activeLine=UsesSequentialGroup?SequentialActiveLine:CurrentLine;
   bool player=spoken&&activeLine!=null&&activeLine.SpeakerId.Value=="PLAYER";
   string npcId=spoken&&!player?activeLine?.SpeakerId.Value??"":"";
   var media=DialogueReaderUI.FindPortraitMedia(npcId,GetComponentInParent<FlowSceneController>()?.npcMedia);
   var portrait=string.IsNullOrEmpty(npcId)?null:(UsesSequentialGroup?SequentialPortrait:FlowNpcActor.Find(npcId)?.portrait)??media?.portraitSprite;
   DialogueReaderUI.Bind(this,"core:"+GetEntityId()+":"+textIdentity,spoken?CurrentSpeaker:"",resolvedText,IsTextComplete,IsSceneInteractionReady&&!callbackQueued&&!completionCallbackInvoked,
    RevealCoreNow,()=>{TryAdvancePresentation();},DialogueVisuals.Panel(size,!spoken,resolvedText),size,player,npcId,portrait,media?.relationshipFaceCrop);
  }
 }
}
