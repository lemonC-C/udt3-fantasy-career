using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.UI
{
    /// <summary>A detached, read-only view of the current release profile's automatic save.
    /// Never marks memories seen, equips, captures, repairs or writes a save.</summary>
    public sealed class TitleMemoryGallerySnapshot
    {
        [Serializable] sealed class Header { public string id; }
        public sealed class Entry
        {
            public string Id {get;}
            public string Title {get;}
            public string Description {get;}
            public bool IsOwned {get;}
            public CombatVector FirstImprint {get;}
            internal Entry(MemoryCardContent content,CapturedMemory owned)
            {
                Id=content.Id;IsOwned=owned!=null;
                Title=IsOwned?content.Title:"잠긴 기억카드";
                Description=IsOwned?content.Description:"여정에서 획득한 기억만 다시 볼 수 있습니다.";
                FirstImprint=IsOwned?new CombatVector(owned.Imprint.Execution,owned.Imprint.Insight,owned.Imprint.Connection):new CombatVector(0,0,0);
            }
        }
        public IReadOnlyList<Entry> Entries {get;}
        public int OwnedCount {get;}
        public string Status {get;}
        public string Notice {get;}
        TitleMemoryGallerySnapshot(List<Entry> rows,string status,string notice)
        {Entries=rows.AsReadOnly();OwnedCount=rows.Count(x=>x.IsOwned);Status=status;Notice=notice;}

        public static TitleMemoryGallerySnapshot LoadCurrentProfile()
        {
            var rows=new List<Entry>();UDT3.State.RunState run=null;
            string status="EMPTY",notice="아직 저장된 여정이 없습니다. 게임에서 기억카드를 획득해 보세요.";
            string path=FlowSceneController.SavePath;
            if(File.Exists(path))
            {
                if(RunStateFileStore.TryLoad(path,out run,out _)&&run?.MemoryCards!=null)
                {status="READY";notice="현재 자동 저장에서 획득한 기억입니다.";}
                else {run=null;status="UNREADABLE";notice="저장된 여정을 읽을 수 없습니다. 기존 저장은 그대로 유지됩니다.";}
            }
            var ids=new HashSet<string>(StringComparer.Ordinal);
            foreach(var resource in Resources.LoadAll<TextAsset>("MemoryCards"))
            {
                var header=JsonUtility.FromJson<Header>(resource.text);
                if(header==null||string.IsNullOrEmpty(header.id)||!ids.Add(header.id))continue;
                var content=MemoryCardLibrary.Find(header.id);if(content==null)continue;
                rows.Add(new Entry(content,run?.MemoryCards?.Find(content.Id)));
            }
            rows=rows.OrderByDescending(x=>x.IsOwned).ThenBy(x=>x.IsOwned?x.Title:x.Id,StringComparer.Ordinal).ToList();
            if(status=="READY"&&rows.All(x=>!x.IsOwned))notice="아직 획득한 기억카드가 없습니다. 여정을 이어가 보세요.";
            return new TitleMemoryGallerySnapshot(rows,status,notice);
        }
    }
}
