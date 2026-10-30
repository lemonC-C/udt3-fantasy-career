using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.State;
using UDT3.ExplorationPreview;
namespace UDT3.Runtime
{
    public sealed class PreparedQuestStation
    {
        public readonly string QuestId,Label;
        public readonly PreviewMapId Field;
        public readonly Vector2Int Anchor;
        internal PreparedQuestStation(string quest,string label,PreviewMapId field,int x,int y)
        {QuestId=quest;Label=label;Field=field;Anchor=new Vector2Int(x,y);}
    }
    /// <summary>Explicit, quest-scoped handover; never a random drop or an automatic arrival grant.</summary>
    public static class PreparedQuestCollection
    {
        public static readonly IReadOnlyList<PreparedQuestStation> All=Array.AsReadOnly(new[]{
            new PreparedQuestStation(TrustQuestDefinitions.GaiusThirdQuestId,"예비 결속띠 인수",PreviewMapId.Wilderness,12,12),
            new PreparedQuestStation(TrustQuestDefinitions.BenaiahThirdQuestId,"길등 받침쇠 인수",PreviewMapId.Wall,10,12),
            new PreparedQuestStation(TrustQuestDefinitions.RhodaThirdQuestId,"금속 종 인수",PreviewMapId.EveningStarPath,28,12),
            new PreparedQuestStation(TrustQuestDefinitions.IdroThirdQuestId,"연결쇠 인수",PreviewMapId.CastleSquare,5,6),
            new PreparedQuestStation(TrustQuestDefinitions.PhoebeThirdQuestId,"건조망 인수",PreviewMapId.CastleSquare,14,6),
            new PreparedQuestStation(TrustQuestDefinitions.JoannaThirdQuestId,"습기차단천 인수",PreviewMapId.CastleSquare,24,6),
            new PreparedQuestStation(TrustQuestDefinitions.LydiaThirdQuestId,"그릇 견본 인수",PreviewMapId.CastleSquare,34,6),
            new PreparedQuestStation(TrustQuestDefinitions.MarthaThirdQuestId,"작은 식기 인수",PreviewMapId.CastleSquare,5,18),
            new PreparedQuestStation(TrustQuestDefinitions.TabithaThirdQuestId,"수선용 천 인수",PreviewMapId.CastleSquare,14,18),
            new PreparedQuestStation(TrustQuestDefinitions.TitusThirdQuestId,"완충 가죽 인수",PreviewMapId.CastleSquare,24,18),
            new PreparedQuestStation(TrustQuestDefinitions.EthanThirdQuestId,"예비 활줄 인수",PreviewMapId.CastleSquare,34,18),
            new PreparedQuestStation(TrustQuestDefinitions.BenaiahSecondQuestId,"차광판 인수",PreviewMapId.Wall,17,12),
            new PreparedQuestStation(TrustQuestDefinitions.MarthaSecondQuestId,"봉인 짐 인수",PreviewMapId.Wall,24,12),
            new PreparedQuestStation(TrustQuestDefinitions.BaruchSecondQuestId,"제본용 종이 인수",PreviewMapId.CastleSquare,20,12)});
        private static readonly Dictionary<string,Vector2Int> Positions=new Dictionary<string,Vector2Int>();
        public static PreparedQuestStation Find(string id){foreach(var s in All)if(s.QuestId==id)return s;return null;}
        public static bool IsPrepared(string id)=>Find(id)!=null;
        public static int Collected(RunState run,string id)
        {
            var q=TrustQuestDefinitions.Find(id);if(run?.TrustQuests==null||!IsPrepared(id)||q==null)return 0;
            int count=0;
            for(int i=1;i<=q.Quantity;i++){
                var receipt=run.TrustQuests.FindPickup(Occurrence(run,id,i));
                if(receipt!=null&&receipt.ResourceId==q.ResourceId&&TrustQuestRegionHistory.AcceptsPickupRegion(q,receipt.SourceRegionId)&&receipt.Quantity==1)count++;
            }
            return count;
        }
        public static bool HasRequiredReceipts(RunState run,string id)=>Collected(run,id)==TrustQuestDefinitions.Find(id)?.Quantity;
        private static string Occurrence(RunState run,string id,int unit)=>"prepared:"+run.RunId+":"+id+":"+unit;
        public static Vector2Int Tile(PreparedQuestStation station,int layout)
        {
            string key=station.QuestId+":"+layout;if(Positions.TryGetValue(key,out var cached))return cached;
            // Select a reachable interaction cell near the proposed display anchor; old layouts stay playable.
            var entry=ExplorationPreviewMap.SpawnForEntry(station.Field,PreviewExit.North);
            var start=new Vector2Int(Mathf.FloorToInt(entry.x),Mathf.FloorToInt(entry.y));
            var seen=new HashSet<Vector2Int>();var queue=new Queue<Vector2Int>();queue.Enqueue(start);seen.Add(start);
            Vector2Int best=start;int score=int.MaxValue;
            var dirs=new[]{Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
            while(queue.Count>0){var cell=queue.Dequeue();int d=Math.Abs(cell.x-station.Anchor.x)+Math.Abs(cell.y-station.Anchor.y);
                if(d<score){score=d;best=cell;}
                foreach(var dir in dirs){var next=cell+dir;if(next.x<0||next.y<0||next.x>=ExplorationPreviewMap.Width||next.y>=ExplorationPreviewMap.Height||seen.Contains(next)||!ExplorationPreviewMap.IsWalkable(station.Field,next.x,next.y,layout))continue;seen.Add(next);queue.Enqueue(next);}}
            Positions[key]=best;return best;
        }
        public static bool CanCollect(RunState run,string id,out string reason)
        {
            reason="지정 인수처에서 확인할 수 있는 의뢰가 없습니다.";
            var q=TrustQuestDefinitions.Find(id);var station=Find(id);var s=run?.ExplorationProgress;
            if(q==null||station==null||run?.TrustQuests==null||!run.TrustQuests.IsAvailable(id)||run.TrustQuests.FindArrival(id)?.Read!=true)return false;
            if(s?.UsesManualMap!=true||s.Phase!=ExplorationPhase.Moving||s.IsFinished||s.CurrentMargin<=0){reason="탐방 중에만 물품을 인수할 수 있습니다.";return false;}
            if(s.MapState.Field!=station.Field){reason="의뢰에 지정된 지역으로 이동해 주세요.";return false;}
            var p=Tile(station,s.MapState.LayoutVersion);
            if(Math.Abs(s.MapState.TileX-p.x)+Math.Abs(s.MapState.TileY-p.y)>1){reason="물품 인수처 가까이 이동해 주세요.";return false;}
            if(Collected(run,id)>=q.Quantity){reason="이 의뢰의 지정 물품을 모두 인수했습니다.";return false;}
            reason="";return true;
        }
        public static bool TryCollect(RunState run,string id,out string text,out string reason)
        {
            text="";if(!CanCollect(run,id,out reason))return false;
            var q=TrustQuestDefinitions.Find(id);int next=Collected(run,id)+1;
            if(!TrustQuestService.TryAcquireMaterial(run,q.ResourceId,1,Occurrence(run,id,next),q.RegionId,out _,out reason))return false;
            text=Find(id).Label+" 완료 ("+next+"/"+q.Quantity+")";return true;
        }
    }
}
