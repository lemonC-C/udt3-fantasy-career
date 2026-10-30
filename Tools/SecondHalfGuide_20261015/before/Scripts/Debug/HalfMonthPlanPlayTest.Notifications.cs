using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        public const string ChiefVisitMenuSeenTag="TAG_UI_CHIEF_VISIT_MENU_SEEN";
        private readonly HashSet<string> localSeenMenuEntries=new HashSet<string>(StringComparer.Ordinal);
        private const string SeenActivityPrefix="TAG_UI_ACTIVITY_SEEN_";
        private bool MenuEntrySeen(string key)=>lifeRunState?.MemoryState!=null ? lifeRunState.MemoryState.ContainsGlobalTag(key) : localSeenMenuEntries.Contains(key);
        public int ActivityMenuEventCount(string modeId)
        {
            if(IsChiefOnboardingPending)return modeId=="VISIT" ? 1 : 0;
            int count=0;if(catalog!=null)foreach(var activity in catalog.Cards)
                if(activity.ModeId.Value==modeId && IsActivityAvailable(activity.ActivityId.Value))count++;
            return count;
        }
        public bool HasUnreadActivityMenu(string modeId)
        {
            if(IsChiefOnboardingPending)return modeId=="VISIT" && !MenuEntrySeen(ChiefVisitMenuSeenTag);
            if(catalog!=null)foreach(var activity in catalog.Cards)
                if(activity.ModeId.Value==modeId && IsActivityAvailable(activity.ActivityId.Value) && !MenuEntrySeen(SeenActivityPrefix+activity.ActivityId.Value))return true;
            return false;
        }
        private bool AcknowledgeActivityMenu(string modeId)
        {
            var added=new List<string>();
            if(IsChiefOnboardingPending)
            {
                if(modeId=="VISIT" && !MenuEntrySeen(ChiefVisitMenuSeenTag))added.Add(ChiefVisitMenuSeenTag);
            }
            else if(catalog!=null)foreach(var activity in catalog.Cards)
                if(activity.ModeId.Value==modeId && IsActivityAvailable(activity.ActivityId.Value))
                { string key=SeenActivityPrefix+activity.ActivityId.Value;if(!MenuEntrySeen(key))added.Add(key); }
            if(added.Count==0)return true;
            foreach(string key in added)
                if(lifeRunState?.MemoryState!=null)lifeRunState.MemoryState.SetGlobalTag(new StableId(key),true,out _);else localSeenMenuEntries.Add(key);
            // UI acknowledgement only. No activity, relationship, resource or calendar effect.
            if(PersistenceEnabled && !SaveLifeProgress("ACTIVITY_MENU_NOTIFICATIONS_READ"))return false;
            return true;
        }
        private void DrawActivityMenuBadge(Rect badge,string modeId)
        {
            int count=ActivityMenuEventCount(modeId);bool unread=HasUnreadActivityMenu(modeId);
            bool visible=count>0 && (modeId!="REST_HOME" || unread);
            Color previous=GUI.color;if(!visible)GUI.color=new Color(previous.r,previous.g,previous.b,0);
            SceneUiDrawing.DrawTexture(badge,countBadgeTexture);
            var style=new GUIStyle(centeredSmall){fontStyle=unread ? FontStyle.Bold : FontStyle.Normal};
            if(unread)SetTextColors(style,new Color(.84f,.16f,.19f));
            Label(badge,!visible ? "" : unread ? "!" : count.ToString(),style);
            GUI.color=previous;
        }
    }
}
