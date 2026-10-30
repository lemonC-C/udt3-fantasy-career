using System;
using System.Collections.Generic;
using UnityEngine;
namespace UDT3.UI {
    // One current sound plus fading tails, so a third quick cue does not cut the second tail.
    public sealed class NarrativeSoundPlayer : MonoBehaviour {
        private sealed class Voice { public AudioSource source; public PrologueScreenView.SoundCue cue; public double start,stop=-1; public float stopVolume,release,attack;
            [NonSerialized] public bool pending;
            [NonSerialized] public double loadRequested;
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        private const double WebLoadTimeoutSeconds=15;
#endif
        private readonly List<Voice> voices=new List<Voice>();
        public float MasterVolume { get; set; }=1;
        public static float Envelope(float elapsed,float length,float fadeIn,float fadeOut) {
            float attack=fadeIn<=0?1:Mathf.Clamp01(elapsed/fadeIn);
            float release=fadeOut<=0?1:Mathf.Clamp01((length-elapsed)/fadeOut);
            return Mathf.Min(attack,release);
        }
        public void Play(PrologueScreenView.SoundCue cue,float master) {
            if(cue==null || cue.clip==null)return;
            // Bound pathological authoring without cutting normal rapid sequences.
            if(voices.Count>=16)Remove(0);
            Stop(true,cue.crossfadeSeconds);MasterVolume=master;
            var source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.loop=false;source.spatialBlend=0;
            var voice=new Voice {source=source,cue=cue,start=Time.realtimeSinceStartupAsDouble,attack=cue.crossfadeSeconds>0?cue.crossfadeSeconds:cue.fadeInSeconds};voices.Add(voice);
#if UNITY_WEBGL && !UNITY_EDITOR
            source.clip=cue.clip;source.volume=0;voice.pending=true;voice.loadRequested=Time.realtimeSinceStartupAsDouble;
            if(cue.clip.loadState==AudioDataLoadState.Unloaded)cue.clip.LoadAudioData();
            TryStartWebVoice(voices.Count-1,Time.realtimeSinceStartupAsDouble);
#else
            source.clip=cue.clip;source.volume=cue.volume*Mathf.Clamp01(master)*Envelope(0,cue.clip.length,voice.attack,cue.fadeOutSeconds);source.Play();
#endif
        }
        public void Stop(bool fade, float crossfadeSeconds=0) {
            for(int i=voices.Count-1;i>=0;i--){var v=voices[i];
#if UNITY_WEBGL && !UNITY_EDITOR
                if(v.pending){Remove(i);continue;}
#endif
                if(!fade){Remove(i);continue;}
                if(v.stop>=0)continue;
                v.release=crossfadeSeconds>0?crossfadeSeconds:v.cue.fadeOutSeconds;
                if(!fade || v.release<=0){Remove(i);continue;}
                float elapsed=(float)(Time.realtimeSinceStartupAsDouble-v.start);
                v.stopVolume=Envelope(elapsed,v.cue.clip.length,v.attack,v.cue.fadeOutSeconds);
                v.stop=Time.realtimeSinceStartupAsDouble;
            }
        }
        // An explicit Stop cue owns its duration, including already fading tails.
        public void StopWithFade(float seconds) {
            if(seconds<=0){Stop(false);return;}
            double now=Time.realtimeSinceStartupAsDouble;
#if UNITY_WEBGL && !UNITY_EDITOR
            for(int i=voices.Count-1;i>=0;i--){var v=voices[i];
                if(v.pending){Remove(i);continue;}
#else
            foreach(var v in voices){
#endif
                float gain=v.stop>=0?v.stopVolume*Mathf.Clamp01(1-(float)(now-v.stop)/v.release):Envelope((float)(now-v.start),v.cue.clip.length,v.attack,v.cue.fadeOutSeconds);
                v.stopVolume=gain;v.release=seconds;v.stop=now;
            }
        }
        public float RemainingFadeSeconds { get { float result=0;foreach(var v in voices){
#if UNITY_WEBGL && !UNITY_EDITOR
            if(v.pending)continue;
#endif
            if(v.stop>=0)result=Mathf.Max(result,Mathf.Min((float)(v.release-(Time.realtimeSinceStartupAsDouble-v.stop)),(float)(v.cue.clip.length-(Time.realtimeSinceStartupAsDouble-v.start))));}return Mathf.Max(0,result); } }
        private void Update(){for(int i=voices.Count-1;i>=0;i--){var v=voices[i];double now=Time.realtimeSinceStartupAsDouble;
#if UNITY_WEBGL && !UNITY_EDITOR
            if(v.pending && !TryStartWebVoice(i,now))continue;
#endif
            float elapsed=(float)(now-v.start);
            float gain=v.stop>=0?v.stopVolume*Mathf.Clamp01(1-(float)(now-v.stop)/v.release):Envelope(elapsed,v.cue.clip.length,v.attack,v.cue.fadeOutSeconds);
            if(elapsed>=v.cue.clip.length || (v.stop>=0 && now-v.stop>=v.release)){Remove(i);continue;}
            v.source.volume=Mathf.Clamp01(MasterVolume)*Mathf.Clamp01(v.cue.volume)*gain;
        }}
#if UNITY_WEBGL && !UNITY_EDITOR
        private bool TryStartWebVoice(int i,double now){var v=voices[i];var clip=v.cue.clip;
            if(clip.loadState==AudioDataLoadState.Failed){Debug.LogWarning("[UDT3] Web narrative sound loading failed: "+clip.name,this);Remove(i);return false;}
            if(clip.loadState==AudioDataLoadState.Loaded){float length=clip.length;
                if(length>0){v.pending=false;v.start=now;v.source.volume=v.cue.volume*Mathf.Clamp01(MasterVolume)*Envelope(0,length,v.attack,v.cue.fadeOutSeconds);v.source.Play();return true;}
            }
            if(now-v.loadRequested>=WebLoadTimeoutSeconds){Debug.LogWarning("[UDT3] Web narrative sound loading timed out: "+clip.name,this);Remove(i);}
            return false;
        }
#endif
        private void Remove(int i){var v=voices[i];v.source.Stop();Destroy(v.source);voices.RemoveAt(i);}
        private void OnDisable()=>Stop(false);
    }
}
