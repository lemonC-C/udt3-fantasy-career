using System;
using System.Collections.Generic;
using UDT3.Core;
using UDT3.State;
namespace UDT3.Runtime
{
    /// <summary>Frozen year profiles adopted as delegated development policy from growth/festival v10 tables.
    /// No rubber-banding, future PlayerState reads or permanent NPC stat writes.</summary>
    public static class WorldActorProfiles
    {
        public static readonly string[] StatIds={"STAT_STAMINA","STAT_AGILITY","STAT_CRAFT","STAT_KNOWLEDGE","STAT_OBSERVATION","STAT_INTUITION","STAT_EMPATHY","STAT_LEADERSHIP","STAT_CREATIVITY"};
        public static readonly string[] Adults={"NPC_CHIEF","NPC_COACHMAN","NPC_HERBALIST","NPC_GUARD","NPC_SCRIBE","NPC_STOREKEEPER","NPC_MERCHANT","NPC_INNKEEPER","NPC_BLACKSMITH","NPC_TAILOR","NPC_INSTRUCTOR","NPC_HUNTER","NPC_MUSICIAN"};
        static readonly int[][] Base={new[]{28,24,26,44,38,52,62,72,28},new[]{46,64,48,28,62,44,36,30,28},
            new[]{30,28,42,64,60,40,50,28,32},new[]{64,66,37,34,52,46,42,52,32},new[]{26,26,38,68,56,40,36,28,48},
            new[]{40,38,48,48,50,64,38,62,30},new[]{30,36,30,36,44,64,62,44,48},new[]{40,30,46,36,48,36,64,58,40},
            new[]{66,46,74,44,54,34,40,38,40},new[]{30,46,68,34,48,42,48,30,64},new[]{60,62,45,46,46,38,36,50,30},
            new[]{50,68,44,38,72,54,34,30,34},new[]{30,38,50,48,46,50,68,62,76}};
        static readonly int[][] Growth={new[]{7,6,5},new[]{1,4,2},new[]{3,4,6},new[]{0,1,4},new[]{3,4,8},new[]{5,7,4},
            new[]{5,6,8},new[]{6,7,2},new[]{2,0,4},new[]{2,8,6},new[]{0,1,4},new[]{4,1,5},new[]{8,6,7}};
        static readonly int[][] Uriya={new[]{21,16,13,10,12,11,14,14,11},new[]{51,36,25,17,23,19,28,34,19},new[]{72,50,34,23,32,26,39,48,26},new[]{89,62,42,28,39,32,48,59,32},new[]{100,72,49,33,45,37,56,69,37}};
        static readonly int[][] Deborah={new[]{12,12,12,16,17,12,19,13,12},new[]{18,20,22,40,40,22,45,27,23},new[]{24,27,29,57,56,29,62,38,32},new[]{29,32,36,70,69,36,77,47,39},new[]{33,38,42,82,80,42,89,55,45}};
        static readonly int[][] Timothy={new[]{13,18,14,13,16,18,12,10,15},new[]{25,43,26,26,39,42,18,16,24},new[]{34,60,35,36,55,59,24,20,31},new[]{42,75,43,45,68,73,29,24,37},new[]{49,87,49,52,80,85,33,28,43}};
        public static int[] Values(string id,int year)
        {
            if(year<1||year>5)throw new ArgumentOutOfRangeException(nameof(year));
            if(id=="FRIEND_URIYA")return(int[])Uriya[year-1].Clone();
            if(id=="FRIEND_DEBORAH")return(int[])Deborah[year-1].Clone();
            if(id=="FRIEND_TIMOTHY")return(int[])Timothy[year-1].Clone();
            if(id=="WORLD_APPRENTICE")return new[]{12+year*5,12+year*5,10+year*5,10+year*3,10+year*3,10+year*3,10+year*3,10+year*3,10+year*3};
            int index=Array.IndexOf(Adults,id);if(index<0)throw new ArgumentException("Unknown world actor: "+id);
            var result=(int[])Base[index].Clone();for(int n=0;n<3;n++)result[Growth[index][n]]=Math.Min(100,result[Growth[index][n]]+(year-1)*(3-n));return result;
        }
        public static bool TryPlayer(RunState run,out int[] values)
        {
            values=new int[9];for(int i=0;i<9;i++)if(!run.PlayerState.TryGetStatValue(StatIds[i],out values[i])||values[i]<10||values[i]>100)return false;return true;
        }
        public static CombatVector CombatValues(int[] stats)=>new CombatVector((stats[0]+stats[1]+stats[2]+15)/30,(stats[3]+stats[4]+stats[5]+15)/30,(stats[6]+stats[7]+stats[8]+15)/30);
        public static int Composure(int[] stats){int sum=0;foreach(int v in stats)sum+=v;return sum/9;}
        public static string Label(string id)
        {
            if(id=="PLAYER")return "나";
            string[] ids={"FRIEND_URIYA","FRIEND_DEBORAH","FRIEND_TIMOTHY","NPC_CHIEF","NPC_COACHMAN","NPC_HERBALIST","NPC_GUARD","NPC_SCRIBE","NPC_STOREKEEPER","NPC_MERCHANT","NPC_INNKEEPER","NPC_BLACKSMITH","NPC_TAILOR","NPC_INSTRUCTOR","NPC_HUNTER","NPC_MUSICIAN","WORLD_APPRENTICE"};
            string[] names={"우리야","드보라","디모데","이드로","가이오","뵈뵈","브나야","바룩","요안나","루디아","마르다","후람","다비다","디도","에단","로다","마을 수련생"};
            int i=Array.IndexOf(ids,id);return i<0?id:names[i];
        }
    }
}
