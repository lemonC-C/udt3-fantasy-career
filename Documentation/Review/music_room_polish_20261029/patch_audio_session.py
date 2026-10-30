from pathlib import Path
main=Path('D:/unity/project/UDT3/UDT3')
web=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
old='''        private bool musicRoomOpen;
        public void BeginMusicRoom()
        {
            if(musicRoomOpen)return;
            musicRoomOpen=true;
            first.Pause();second.Pause();
        }
        public void EndMusicRoom()
        {
            if(!musicRoomOpen)return;
            musicRoomOpen=false;
            first.volume=second.volume=0;
            if(!coreMusicSuppressed)StartMusic(targetClip,targetVolume,.3f);
        }
'''
new='''        public const float MusicRoomFadeSeconds = .6f;
        private bool musicRoomOpen, musicRoomEntryFading;
        private float musicRoomEntryStarted, musicRoomEntryFirst, musicRoomEntrySecond;
        public bool IsMusicRoomEntryFading => musicRoomOpen && musicRoomEntryFading;
        public void BeginMusicRoom()
        {
            if(musicRoomOpen)return;
            musicRoomOpen=true; musicRoomEntryFading=true;
            musicRoomEntryStarted=Time.unscaledTime;
            // Keep a normalized gain so the ordinary music-volume setting also affects the tail.
            musicRoomEntryFirst=masterVolume>.001f ? first.volume/masterVolume : 0;
            musicRoomEntrySecond=masterVolume>.001f ? second.volume/masterVolume : 0;
            if(masterVolume<=.001f)first.volume=second.volume=0;
        }
        private void UpdateMusicRoomEntryFade()
        {
            if(!musicRoomEntryFading)return;
            float t=Mathf.Clamp01((Time.unscaledTime-musicRoomEntryStarted)/MusicRoomFadeSeconds);
            first.volume=musicRoomEntryFirst*masterVolume*(1-t);
            second.volume=musicRoomEntrySecond*masterVolume*(1-t);
            if(t<1)return;
            first.Pause();second.Pause();first.volume=second.volume=0;
            musicRoomEntryFading=false;
        }
        public void EndMusicRoom()
        {
            if(!musicRoomOpen)return;
            musicRoomOpen=musicRoomEntryFading=false;
            // A quick close can reverse the still-audible entry tail without a zero-volume jump.
            float cap=Mathf.Clamp01(targetVolume)*masterVolume;
            first.volume=Mathf.Min(first.volume,cap);second.volume=Mathf.Min(second.volume,cap);
            if(!coreMusicSuppressed)StartMusic(targetClip,targetVolume,MusicRoomFadeSeconds);
        }
'''
for root in (main,web):
    p=root/'Assets/_UDT3/Scripts/UI/FlowSession.cs'
    text=p.read_text(encoding='utf-8-sig')
    assert text.count(old)==1,str(p)
    text=text.replace(old,new)
    old_update='''            if(musicRoomOpen || coreMusicSuppressed)return;
            if (sceneHandoff)'''
    new_update='''            if(coreMusicSuppressed)return;
            if(musicRoomOpen){UpdateMusicRoomEntryFade();return;}
            if (sceneHandoff)'''
    assert text.count(old_update)==1
    text=text.replace(old_update,new_update)
    text=text.replace('''            if(!value)return;
            sceneHandoff''','''            if(!value)return;
            musicRoomEntryFading=false;
            sceneHandoff''')
    text=text.replace('''            if(coreMusicSuppressed || FindAnyObjectByType<FlowSceneController>()''','''            if(musicRoomOpen || coreMusicSuppressed || FindAnyObjectByType<FlowSceneController>()''')
    if root==web:
        text=text.replace('''            if(coreMusicSuppressed || narrativeMusicOverride)return;''','''            if(musicRoomOpen || coreMusicSuppressed || narrativeMusicOverride)return;''')
    p.write_text(text,encoding='utf-8')
shared=main/'Assets/_UDT3/Scripts/UI/MusicRoomPlayback.cs'
(web/'Assets/_UDT3/Scripts/UI/MusicRoomPlayback.cs').write_bytes(shared.read_bytes())
print('Audio session fades patched in main and Web; Web defer and prepared resume preserved.')
