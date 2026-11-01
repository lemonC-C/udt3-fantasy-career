using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
namespace UDT3.Runtime {
    [Serializable] public sealed class MemoryCaptureRequest {
        public string cardId,routeId,sceneOccurrenceId,completionEvidenceId;
        public bool HasAny=>!string.IsNullOrEmpty(cardId)||!string.IsNullOrEmpty(routeId)||!string.IsNullOrEmpty(sceneOccurrenceId)||!string.IsNullOrEmpty(completionEvidenceId);
        public bool Complete=>!string.IsNullOrWhiteSpace(cardId)&&!string.IsNullOrWhiteSpace(routeId)&&!string.IsNullOrWhiteSpace(sceneOccurrenceId)&&!string.IsNullOrWhiteSpace(completionEvidenceId);
    }
    public static class MemoryCardLibrary {
        [Serializable] private sealed class Route {public string id;public int execution,insight,connection;public MemoryImprintPolicy policy;}
        [Serializable] private sealed class Entry {public string id,title,description,family,artworkResource;public Route[] routes;}
        private static Dictionary<string,MemoryCardContent> cache;
        private static readonly Dictionary<string,string> artwork=new Dictionary<string,string>(StringComparer.Ordinal);
        private static readonly Dictionary<string,Sprite> generatedArtwork=new Dictionary<string,Sprite>(StringComparer.Ordinal);
        public static Sprite Artwork(string id)
        {
            Find(id);
            if(id==null||!artwork.TryGetValue(id,out var path))return null;
            // The delegated world memories have authored text/Imprint but no dedicated art yet.
            // Reuse existing anonymous illustrations only for these exact missing-art IDs.
            // A future authored path always takes precedence; acquisition/save data is unchanged.
            if(string.IsNullOrWhiteSpace(path))path=WorldArtworkFallback(id);
            if(string.IsNullOrWhiteSpace(path))return null;
            var authoredSprite=Resources.Load<Sprite>(path);if(authoredSprite!=null)return authoredSprite;
            if(generatedArtwork.TryGetValue(path,out var cached)&&cached!=null)return cached;
            // Existing anonymous activity art is imported as Texture2D. Reuse it without copying or changing its importer.
            var texture=Resources.Load<Texture2D>(path);if(texture==null)return null;
            var sprite=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),new Vector2(.5f,.5f),100);
            sprite.name="Memory preview: "+path;generatedArtwork[path]=sprite;return sprite;
        }
        private static string WorldArtworkFallback(string id)
        {
            const string folder="ActivityIllustrations/Anonymous/";
            switch(id)
            {
                case "MEM_WORLD_FESTIVAL_FIRST":return folder+"ART_REST_FRIEND_PICNIC";
                case "MEM_WORLD_RETURN_FIRST":return folder+"ART_VISIT_CONVERSATION";
                case "MEM_WORLD_TEAM_FIRST":return folder+"ART_COOPERATION_GENERIC";
                default:return null;
            }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]public static void Reload()
        {
            foreach(var sprite in generatedArtwork.Values)if(sprite!=null)
            {if(Application.isPlaying)UnityEngine.Object.Destroy(sprite);else UnityEngine.Object.DestroyImmediate(sprite);}
            generatedArtwork.Clear();cache=null;artwork.Clear();
        }
        public static MemoryCardContent Find(string id){
            if(cache==null){artwork.Clear();cache=new Dictionary<string,MemoryCardContent>(StringComparer.Ordinal);foreach(var asset in Resources.LoadAll<TextAsset>("MemoryCards")){
                var entry=JsonUtility.FromJson<Entry>(asset.text);var routes=new List<MemoryCaptureRoute>();
                foreach(var route in entry.routes)routes.Add(new MemoryCaptureRoute(route.id,new CombatVector(route.execution,route.insight,route.connection),route.policy));
                artwork[entry.id]=entry.artworkResource;var content=new MemoryCardContent(entry.id,entry.title,entry.description,entry.family,routes);if(!cache.TryAdd(content.Id,content))throw new InvalidOperationException("Duplicate memory card: "+content.Id);
            }}return id!=null&&cache.TryGetValue(id,out var found)?found:null;
        }
    }
}
