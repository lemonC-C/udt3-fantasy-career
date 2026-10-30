using System;
using System.IO;
using UDT3.Runtime;
using UDT3.State;
using UnityEngine;
namespace UDT3.UI
{
    public static class FlowSaveSlots
    {
        public const int Count=5;
        public static string PathFor(int slot) { if(slot<1 || slot>Count)throw new ArgumentOutOfRangeException(nameof(slot));return Path.Combine(Path.GetDirectoryName(FlowSceneController.SavePath),"manual_slot_"+slot+".json"); }
        public static string PathForChoice(int choice)=>choice==0 ? FlowSceneController.SavePath : PathFor(choice);
        public static bool Read(int choice,out RunState state) { state=null;return File.Exists(PathForChoice(choice)) && RunStateFileStore.TryLoad(PathForChoice(choice),out state,out _) && state?.PlayerState!=null && state.LifeProgress!=null; }
        public static string Caption(int choice)
        {
            string heading=choice==0 ? "자동 저장" : "슬롯 "+choice;
            if(!File.Exists(PathForChoice(choice)))return heading+"  ·  비어 있음";
            if(!Read(choice,out var state))return heading+"  ·  읽을 수 없는 저장";
            return heading+"  ·  "+state.PlayerState.PlayerName+"  ·  "+(state.HalfMonthIndex+1)+"번째 반달\n"+File.GetLastWriteTime(PathForChoice(choice)).ToString("yyyy.MM.dd HH:mm");
        }
        public static bool Restore(int choice)
        {
            if(!Read(choice,out var state))return false;
            return choice==0 || RunStateFileStore.TrySaveSelectedSnapshot(state,FlowSceneController.SavePath,out _);
        }
    }
}
