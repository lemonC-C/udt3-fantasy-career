using System;
using UnityEngine;
using UDT3.UI;
namespace UDT3.DebugTools {
    public sealed partial class MemoryCombatPlayTest {
        private bool autoEndDemoAfterSeven;
        private float demoExitElapsed=-1,demoExitDuration=2;
        private Action demoExitCompleted;
        public bool AutoEndDemoAfterSeven { get=>autoEndDemoAfterSeven; set=>autoEndDemoAfterSeven=value; }
        public float DemoExitAlpha=>demoExitElapsed<0?0:Mathf.Clamp01(demoExitElapsed/Mathf.Max(.01f,demoExitDuration));
        public bool BeginDemoExit(float seconds,Action completed){
            if(demoExitElapsed>=0 || session==null || !session.IsFinished || session.CompletedTurnCount!=7)return false;
            showingOutcome=false;
            demoExitDuration=Mathf.Max(.01f,seconds);demoExitElapsed=0;demoExitCompleted=completed;ResetPointer();return true;
        }
        private void StepDemoExit(float seconds){
            demoExitElapsed+=seconds;
            if(demoExitElapsed<demoExitDuration)return;
            var done=demoExitCompleted;demoExitCompleted=null;
            // Leave the fully black curtain in place until the owner switches presentation.
            done?.Invoke();
        }
        private void DrawDemoExitCurtain(){
            if(demoExitElapsed<0)return;
            var color=GUI.color;GUI.color=new Color(0,0,0,DemoExitAlpha);
            SceneUiDrawing.DrawTexture(GameAspectRatio.Fit(Screen.width,Screen.height),Texture2D.whiteTexture,ScaleMode.StretchToFill,"DemoBattleExitBlack");
            GUI.color=color;
        }
    }
}
