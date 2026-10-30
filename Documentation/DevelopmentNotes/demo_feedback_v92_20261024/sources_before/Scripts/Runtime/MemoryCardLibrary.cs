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
        public static Sprite Artwork(string id){Find(id);return id!=null&&artwork.TryGetValue(id,out var path)&&!string.IsNullOrWhiteSpace(path)?Resources.Load<Sprite>(path):null;}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]public static void Reload(){cache=null;artwork.Clear();}
        public static MemoryCardContent Find(string id){
            if(cache==null){artwork.Clear();cache=new Dictionary<string,MemoryCardContent>(StringComparer.Ordinal);foreach(var asset in Resources.LoadAll<TextAsset>("MemoryCards")){
                var entry=JsonUtility.FromJson<Entry>(asset.text);var routes=new List<MemoryCaptureRoute>();
                foreach(var route in entry.routes)routes.Add(new MemoryCaptureRoute(route.id,new CombatVector(route.execution,route.insight,route.connection),route.policy));
                artwork[entry.id]=entry.artworkResource;var content=new MemoryCardContent(entry.id,entry.title,entry.description,entry.family,routes);if(!cache.TryAdd(content.Id,content))throw new InvalidOperationException("Duplicate memory card: "+content.Id);
            }}return id!=null&&cache.TryGetValue(id,out var found)?found:null;
        }
    }
}
