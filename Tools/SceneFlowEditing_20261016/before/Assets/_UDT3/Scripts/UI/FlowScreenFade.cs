using System;
using UnityEngine;
namespace UDT3.UI
{
    // Keeps existing navigation callers compatible with immediate screen changes.
    public sealed class FlowScreenFade : MonoBehaviour
    {
        [HideInInspector] public float fadeOutSeconds, fadeInSeconds;
        public bool IsBusy => false;
        public float Opacity => 0;
        public static FlowScreenFade Get()
        {
            var session=FlowSession.Get();var fade=session.GetComponent<FlowScreenFade>();
            return fade!=null ? fade : session.gameObject.AddComponent<FlowScreenFade>();
        }
        public void HoldBlack() { }
        public void Reveal() { }
        public bool Transition(Action switchScreen) { switchScreen();return true; }
    }
}
