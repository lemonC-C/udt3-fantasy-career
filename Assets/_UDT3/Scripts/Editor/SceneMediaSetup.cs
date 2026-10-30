#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class SceneMediaSetup
    {
        const string BG="Assets/_UDT3/Art/BG/",Audio="Assets/_UDT3/Audio/Bgm/";
        static string[] seasons={"봄","여름","가을","겨울"};
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            foreach(var path in AssetDatabase.FindAssets("t:Texture2D",new[]{BG.TrimEnd('/')} ).Select(AssetDatabase.GUIDToAssetPath))
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.mipmapEnabled=false;importer.isReadable=false;importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.CompressedHQ;importer.SaveAndReimport();
            }
            foreach(var path in AssetDatabase.FindAssets("t:AudioClip",new[]{Audio.TrimEnd('/')}).Select(AssetDatabase.GUIDToAssetPath))
            {
                var importer=(AudioImporter)AssetImporter.GetAtPath(path);var settings=importer.defaultSampleSettings;settings.loadType=AudioClipLoadType.Streaming;importer.defaultSampleSettings=settings;importer.SaveAndReimport();
            }
            var music=AssetDatabase.LoadAssetAtPath<FlowMusicPalette>("Assets/_UDT3/Data/System/GameFlowBgm.asset");
            music.boot=null;music.titleAndCharacter=Clip("소망의 길 title");music.prologue=Clip("소망의 길 start");music.spring=Clip("npc소망의 길-봄");music.summer=Clip("npc소망의 길-여름");music.autumn=Clip("npc소망의 길-가을");music.winter=Clip("npc소망의 길-겨울");music.inGame=music.spring;EditorUtility.SetDirty(music);
            var media=AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>("Assets/_UDT3/Data/System/NpcPresentationMedia.asset");
            string[] ids={"NPC_CHIEF","NPC_GUARD","NPC_SCRIBE","NPC_STOREKEEPER","NPC_MERCHANT","NPC_HERBALIST","NPC_INNKEEPER","NPC_BLACKSMITH","NPC_TAILOR","NPC_INSTRUCTOR","NPC_HUNTER","NPC_MUSICIAN","NPC_COACHMAN"};
            string[] locations={"광장","초소","도서관","창고","시장","약초방","여관","대장간","가죽 공방","훈련장","오두막","광장분수","마구간"};
            string[] tracks={"npc촌장","npc마을 경비","npc서기관","npc창고지기","npc시장 상인","npc약초사","npc여관주인","npc대장장이","npc재봉사","npc교관","npc사냥꾼","npc악사","npc마부"};
            for(int i=0;i<ids.Length;i++){var entry=media.Find(ids[i]);if(entry==null)throw new InvalidOperationException("Missing NPC "+ids[i]);entry.seasons=Backgrounds(locations[i]);entry.backgroundSprite=entry.seasons.spring;entry.background=null;entry.bgm=Clip(tracks[i]);}
            EditorUtility.SetDirty(media);
            foreach(GameFlowScreen screen in Enum.GetValues(typeof(GameFlowScreen)))
            {
                var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();var presentation=flow.GetComponentInChildren<FlowScenePresentation>(true);
                presentation.sharedMusic=music;presentation.music=null;
                if(screen==GameFlowScreen.Boot){presentation.background=null;presentation.seasons=new SeasonalBackgrounds();}
                else {presentation.background=Backgrounds(screen==GameFlowScreen.Life ? "방" : "입구").spring;if(screen==GameFlowScreen.Life)presentation.seasons=Backgrounds("방");}
                var npcView=flow.GetComponentInChildren<LifeNpcPresentation>(true);if(npcView!=null){npcView.media=media;npcView.previewNpcId="";npcView.Apply(flow);}
                foreach(var actor in flow.GetComponentsInChildren<FlowNpcActor>(true)){var entry=media.Find(actor.npcId);if(entry!=null){actor.seasons=entry.seasons;actor.music=entry.bgm;}}
                presentation.Apply(flow);if(screen!=GameFlowScreen.Life)presentation.Show(null,presentation.background,true);
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();Validate();Debug.Log("[UDT3] SCENE MEDIA SETUP PASS | 60 SeasonalSprites | TitleCreationSharedTrack | PrologueTrack | 4 LifeTracks | 13 NPCs");
        }
        public static void FinishLifePreview()
        {
            RoutineDialogueAudit.RequireIsolated();var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(GameFlowScreen.Life));var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();var presentation=flow.GetComponentInChildren<FlowScenePresentation>(true);presentation.Show(null,presentation.background,true);
            foreach(var control in flow.GetComponentsInChildren<SceneUiControl>(true).Where(x=>x.key.EndsWith("/OnGUI/Image/0") && x.image!=null))
            {
                control.image.sprite=presentation.background;control.generatedSprite=presentation.background;
                var fitter=control.image.GetComponent<UnityEngine.UI.AspectRatioFitter>();if(fitter==null)fitter=control.image.gameObject.AddComponent<UnityEngine.UI.AspectRatioFitter>();fitter.enabled=true;fitter.aspectMode=UnityEngine.UI.AspectRatioFitter.AspectMode.EnvelopeParent;fitter.aspectRatio=presentation.background.rect.width/presentation.background.rect.height;
            }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("[UDT3] LIFE EDITOR SPRITE PREVIEW APPLIED");
        }
        public static void Validate()
        {
            var media=AssetDatabase.LoadAssetAtPath<NpcMediaCatalog>("Assets/_UDT3/Data/System/NpcPresentationMedia.asset");if(media.entries.Count!=13 || media.entries.Any(x=>x.bgm==null || x.seasons.spring==null || x.seasons.summer==null || x.seasons.autumn==null || x.seasons.winter==null))throw new InvalidOperationException("NPC seasonal/media binding incomplete");
            var palette=AssetDatabase.LoadAssetAtPath<FlowMusicPalette>("Assets/_UDT3/Data/System/GameFlowBgm.asset");if(palette.ForScreen(GameFlowScreen.Title)!=palette.ForScreen(GameFlowScreen.CharacterCreation) || palette.prologue==null || palette.boot!=null)throw new InvalidOperationException("Flow tracks incorrect");
            for(int month=1;month<=12;month++){if(palette.ForMonth(month)==null)throw new InvalidOperationException("Missing seasonal track");foreach(var npc in media.entries)if(npc.seasons.ForMonth(month)==null)throw new InvalidOperationException("Missing seasonal background");}
        }
        static AudioClip Clip(string name){var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Audio+name+".mp3");if(clip==null)throw new InvalidOperationException("Missing music "+name);return clip;}
        static SeasonalBackgrounds Backgrounds(string location){var sprites=seasons.Select(season=>{string normal=location+" "+season;string path=Directory.GetFiles(BG,"*.png").Single(x=>string.Join(" ",Path.GetFileNameWithoutExtension(x).Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries))==normal);var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path.Replace('\\','/'));if(sprite==null)throw new InvalidOperationException("Missing sprite "+path);return sprite;}).ToArray();return new SeasonalBackgrounds{spring=sprites[0],summer=sprites[1],autumn=sprites[2],winter=sprites[3]};}
    }
}
#endif



