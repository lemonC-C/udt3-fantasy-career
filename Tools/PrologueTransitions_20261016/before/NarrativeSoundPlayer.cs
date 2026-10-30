using System;
using System.Collections.Generic;
using UnityEngine;
namespace UDT3.UI {
    // Presentation-only voices. At most one live voice and one fading tail.
    public sealed class NarrativeSoundPlayer : MonoBehaviour {
        private sealed class Voice { public AudioSource source; public PrologueScreenView.SoundCue cue; public double start,stop=-1; public float stopVolume; }
        private readonly List<Voice> voices=new List<Voice>();
        public float MasterVolume { get; set; }=1;
        public static float Envelope(float elapsed,float length,float fadeIn,float fadeOut) {
            float attack=fadeIn<=0?1:Mathf.Clamp01(elapsed/fadeIn);
            float release=fadeOut<=0?1:Mathf.Clamp01((length-elapsed)/fadeOut);
            return Mathf.Min(attack,release);
        }
        public void Play(PrologueScreenView.SoundCue cue,float master) {
            if(cue==null || cue.clip==null)return;
            if(voices.Count>1)Remove(0);
            Stop(true);MasterVolume=master;
            var source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.loop=false;source.spatialBlend=0;
            var voice=new Voice {source=source,cue=cue,start=Time.realtimeSinceStartupAsDouble};voices.Add(voice);
            source.clip=cue.clip;source.volume=cue.volume*Mathf.Clamp01(master)*Envelope(0,cue.clip.length,cue.fadeInSeconds,cue.fadeOutSeconds);source.Play();
        }
        public void Stop(bool fade) {
            for(int i=voices.Count-1;i>=0;i--){var v=voices[i];
                if(!fade || v.cue.fadeOutSeconds<=0){Remove(i);continue;}
                if(v.stop>=0)continue;
                float elapsed=(float)(Time.realtimeSinceStartupAsDouble-v.start);
                v.stopVolume=Envelope(elapsed,v.cue.clip.length,v.cue.fadeInSeconds,v.cue.fadeOutSeconds);
                v.stop=Time.realtimeSinceStartupAsDouble;
            }
        }
        public float RemainingFadeSeconds { get { float result=0;foreach(var v in voices)if(v.stop>=0)result=Mathf.Max(result,Mathf.Min((float)(v.cue.fadeOutSeconds-(Time.realtimeSinceStartupAsDouble-v.stop)),(float)(v.cue.clip.length-(Time.realtimeSinceStartupAsDouble-v.start))));return Mathf.Max(0,result); } }
        private void Update(){for(int i=voices.Count-1;i>=0;i--){var v=voices[i];double now=Time.realtimeSinceStartupAsDouble;float elapsed=(float)(now-v.start);
            float gain=v.stop>=0?v.stopVolume*Mathf.Clamp01(1-(float)(now-v.stop)/v.cue.fadeOutSeconds):Envelope(elapsed,v.cue.clip.length,v.cue.fadeInSeconds,v.cue.fadeOutSeconds);
            if(elapsed>=v.cue.clip.length || (v.stop>=0 && now-v.stop>=v.cue.fadeOutSeconds)){Remove(i);continue;}
            v.source.volume=Mathf.Clamp01(MasterVolume)*Mathf.Clamp01(v.cue.volume)*gain;
        }}
        private void Remove(int i){var v=voices[i];v.source.Stop();Destroy(v.source);voices.RemoveAt(i);}
        private void OnDisable()=>Stop(false);
    }
}
