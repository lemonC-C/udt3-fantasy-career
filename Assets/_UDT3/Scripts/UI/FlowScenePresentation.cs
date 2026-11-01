using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class FlowScenePresentation : MonoBehaviour
    {
        [Header("이 화면의 배경")]
        public Sprite background;
        [Header("생활 홈의 계절 배경")]
        public SeasonalBackgrounds seasons=new SeasonalBackgrounds();
        public Image backgroundImage;
        [Header("이 화면의 음악 · 비우면 공통 곡 사용")]
        public AudioClip music;
        [Range(0,1)] public float volume=.6f;
        public FlowMusicPalette sharedMusic;
        private Texture2D lastTexture;
        private Sprite converted;
        public void Apply(FlowSceneController flow) { flow.bgm=music; flow.bgmVolume=volume; flow.musicPalette=sharedMusic; }
        public void Show(Texture2D texture,Sprite preferred,bool visible)
        {
            if(backgroundImage==null)return;
            if(preferred!=null)backgroundImage.sprite=preferred;
            else
            {
                if(texture!=lastTexture) { if(converted!=null)Destroy(converted); lastTexture=texture; converted=texture!=null ? Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f)) : null; }
                backgroundImage.sprite=converted;
            }
            backgroundImage.transform.parent.gameObject.SetActive(visible && backgroundImage.sprite!=null);
            var fitter=backgroundImage.GetComponent<AspectRatioFitter>(); if(fitter!=null && backgroundImage.sprite!=null)fitter.aspectRatio=backgroundImage.sprite.rect.width/backgroundImage.sprite.rect.height;
        }
        private void OnValidate()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall+=()=>
            {
                if(this==null || backgroundImage==null || !gameObject.scene.IsValid() || !gameObject.scene.isLoaded)return;
                var flow=GetComponentInParent<FlowSceneController>();
                if(flow!=null)
                {
                    if(Application.isPlaying){if(flow.IsReady)flow.ApplyPresentation();}
                    else {Apply(flow);if(flow.screen!=GameFlowScreen.Life)Show(null,background,true);}
                }
            };
#endif
        }
        private void OnDestroy() { if(converted!=null)Destroy(converted); }
        public void Present(FlowSceneController flow,FlowSession session)
        {
            var activeLife=flow.ActiveLife; var screen=flow.screen;
            var npcMedia=flow.npcMedia; var bgm=flow.bgm;var bgmVolume=flow.bgmVolume;var musicPalette=flow.musicPalette;var backgroundView=flow.backgroundView;
            bool coreActive=activeLife!=null && activeLife.CoreHost!=null && activeLife.CoreHost.IsCoreActive;
            session.SetCoreMusicSuppressed(coreActive);
            string npcId=coreActive ? "" : flow.GetComponentInChildren<LifeNpcPresentation>(true)?.CurrentNpc(activeLife) ?? flow.previewNpcId;
            var npc=npcMedia==null ? null : npcMedia.Find(npcId);
            var presentation=this;
            var actor=FlowNpcActor.Find(npcId);
            int month=activeLife!=null ? activeLife.CurrentDate.Month : 3;
            Sprite actorSeason=actor?.seasons?.ForMonth(month),npcSeason=npc?.seasons?.ForMonth(month);
            Sprite sceneSeason=screen==GameFlowScreen.Life ? seasons?.ForMonth(month) : null;
            Sprite backgroundSprite=actor?.background!=null ? actor.background : actorSeason!=null ? actorSeason : npcSeason!=null ? npcSeason : npc?.backgroundSprite!=null ? npc.backgroundSprite : sceneSeason!=null ? sceneSeason : presentation?.background;
            var activitySeason=Resources.Load<ActivityMediaCatalog>("ActivityPresentationMedia")?.ForMode(activeLife?.CurrentPresentationActivityModeId,month);
            if(!coreActive && activitySeason!=null)backgroundSprite=activitySeason;
            bool explorationActive=screen==GameFlowScreen.Life && activeLife!=null && activeLife.IsExplorationUnsettled && !activeLife.IsExplorationRecoveryPending &&
                activeLife.CurrentScreen==UDT3.DebugTools.PlanScreen.Exploration;
            var encounterMedia=coreActive || explorationActive ? EncounterBackgroundCatalog.Load() : null;
            // W1 temporarily shares the existing meadow artwork until its own background is assigned.
            if(!coreActive && explorationActive && encounterMedia?.battle!=null)backgroundSprite=encounterMedia.battle;
            var coreBackground=coreActive ? encounterMedia?.ForCore(activeLife.CoreHost.CoreRunner?.CoreEvent?.EventId.Value) : null;
            if(coreBackground!=null)backgroundSprite=coreBackground;
            // Resolve from current state each frame so dismissing the birthday restores the normal scene.
            if(screen==GameFlowScreen.Life && activeLife?.IsBirthdayPresentation==true)
                backgroundSprite=activeLife.ResolveBirthdayPresentationBackground(backgroundSprite);
            if(screen==GameFlowScreen.Life && activeLife?.IsFinalePresentation==true)
                backgroundSprite=activeLife.ResolveFullGamePresentationBackground(backgroundSprite);
            if(screen==GameFlowScreen.Life && activeLife?.IsWorldPresentation==true)
                backgroundSprite=activeLife.ResolveWorldPresentationBackground(backgroundSprite);
            if(screen==GameFlowScreen.Life && activeLife?.IsMemorySupplyPresentation==true)
                backgroundSprite=activeLife.ResolveMemorySupplyPresentationBackground(backgroundSprite);
            if(screen==GameFlowScreen.Life && activeLife?.IsCallbackPresentation==true)
                backgroundSprite=activeLife.ResolveCallbackPresentationBackground(backgroundSprite);
            bool keepEntrance=flow.SeamlessEntry && (screen==GameFlowScreen.Title || screen==GameFlowScreen.CharacterCreation);
            if(keepEntrance && session.entranceBackground!=null)backgroundSprite=session.entranceBackground;
            if(keepEntrance)foreach(var shade in flow.GetComponentsInChildren<Image>(true))if(shade.name.Contains("Readability"))shade.color=session.entranceShade;
            Texture2D image=backgroundSprite!=null ? backgroundSprite.texture : npc?.background!=null ? npc.background : flow.background;
            AudioClip baseClip=bgm!=null ? bgm : screen==GameFlowScreen.Life ? musicPalette?.ForMonth(month) : musicPalette?.ForScreen(screen);
            AudioClip clip=actor?.music!=null ? actor.music : npc?.bgm!=null ? npc.bgm : baseClip;
            float volume=actor?.music!=null ? actor.musicVolume : npc?.bgm!=null ? npc.volume : bgm!=null ? bgmVolume : musicPalette!=null ? musicPalette.volume : bgmVolume;
            if(keepEntrance){clip=session.entranceMusic;volume=session.entranceMusicVolume;}
            var explorationMusic=Resources.Load<ExplorationMusicPalette>("ExplorationMusic");
            if(!coreActive && explorationActive && explorationMusic!=null && explorationMusic.TryForExploration(activeLife.LifeRunState?.ExplorationProgress,out var outingClip,out float outingVolume)){clip=outingClip;volume=outingVolume;}
            var combat=flow.GetComponentInChildren<DemoCombatFlow>(true);
            if(combat!=null && combat.TryGetMusicOverride(out var combatClip,out float combatVolume)){clip=combatClip;volume=combatVolume;}
            session.PlayMusic(clip,volume);
            if(presentation!=null) presentation.Show(image,backgroundSprite,screen!=GameFlowScreen.Life);
            if(backgroundView!=null) { backgroundView.texture=image; backgroundView.gameObject.SetActive(image!=null && screen!=GameFlowScreen.Life); }
            if(activeLife!=null)
            {
                activeLife.SetPresentationBackground(image); activeLife.SetPresentationBackgroundSprite(backgroundSprite);
                if(activeLife.CoreHost?.ProductionCoreUi!=null) { activeLife.CoreHost.ProductionCoreUi.SetPresentationBackground(image); activeLife.CoreHost.ProductionCoreUi.SetPresentationBackgroundSprite(backgroundSprite); }
            }
        }
    }
}

