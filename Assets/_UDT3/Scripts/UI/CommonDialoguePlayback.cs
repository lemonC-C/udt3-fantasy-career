using System;
using UnityEngine;
namespace UDT3.UI {
    public sealed class CommonDialoguePlayback : MonoBehaviour {
        private PrologueScreenView player;
        private string completedIdentity;
        private bool used;
        public bool Active => player!=null;
        public bool PresentInHost;
        public PrologueScreenView Presentation=>player;
        public void DrawContent(Vector2 viewSize,Rect panel,GUIStyle box,GUIStyle text,GUIStyle speaker,GUIStyle hint){
            if(player==null || player.IsPageTransitioning)return;
            if(player.PresentedPortrait!=null)SceneUiDrawing.DrawSprite(DialogueScenePresentation.PortraitRect(viewSize),player.PresentedPortrait,ScaleMode.ScaleToFit);
            SceneUiDrawing.Box(panel,GUIContent.none,DialogueVisuals.Surface);
            bool named=player.PresentedDialogue&&!string.IsNullOrEmpty(player.PresentedSpeaker);
            if(named)DialogueVisuals.Header(panel,player.PresentedSpeaker,speaker);
            float y=panel.y+(named?44:22);
            SceneUiDrawing.Label(new Rect(panel.x+20,y,panel.width-78,panel.yMax-y-14),player.RevealedText,DialogueVisuals.TextStyle(text));
            DialogueVisuals.Next(panel,player.TextComplete);
        }
        public string LastText {get;private set;}
        public string LastSpeaker {get;private set;}
        public bool LastDialogue {get;private set;}
        public bool Completed(string identity)=>completedIdentity==identity;
        public bool Present(string key,string sourceText,string identity,Sprite background,NpcMediaCatalog portraits,Action completed,Func<string,string> resolve=null,DialogueSceneTiming hostTiming=null) {
            if(Active)return true;
            if(completedIdentity==identity)return false;
            var asset=DialogueSequenceManuscript.Find(key,sourceText);if(asset==null)return false;
            if(asset.omitted){completedIdentity=identity;LastText=LastSpeaker="";LastDialogue=false;completed();return true;}
            var root=new GameObject("공통 대화 연출");root.transform.SetParent(transform,false);
            player=root.AddComponent<PrologueScreenView>();player.SequenceReaderOwner=this;used=true;
            var flow=GetComponentInParent<FlowSceneController>();
            bool inGameHost=PresentInHost && flow!=null && flow.screen==GameFlowScreen.Life;
            player.InitializeSequence(asset,background,portraits,()=>{
                DialogueReaderUI.Hold(this);
                completedIdentity=identity;var old=player;
                LastText=old.PresentedText;LastSpeaker=old.PresentedSpeaker;LastDialogue=old.PresentedDialogue;player=null;
                if(old!=null){old.gameObject.SetActive(false);Destroy(old.gameObject);}
                completed();
            },resolve,PresentInHost,inGameHost ? hostTiming ?? DialogueSceneTiming.Default() : null);return true;
        }
        public void ResetContext(){if(player!=null){player.gameObject.SetActive(false);Destroy(player.gameObject);player=null;}completedIdentity=null;if(used){UnityEngine.Object.FindAnyObjectByType<FlowSession>()?.ReleaseNarrativeMusic();used=false;}}
        private void OnDisable(){ResetContext();}
    }
}
