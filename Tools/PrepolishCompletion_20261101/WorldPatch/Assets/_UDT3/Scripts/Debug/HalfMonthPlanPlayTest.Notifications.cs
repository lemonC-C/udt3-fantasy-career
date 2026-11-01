using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.UI;
using UDT3.Runtime;
namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        public const string ChiefVisitMenuSeenTag="TAG_UI_CHIEF_VISIT_MENU_SEEN";
        private readonly HashSet<string> localSeenMenuEntries=new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> openedMenuNewEntries = new HashSet<string>(StringComparer.Ordinal);
        private Texture2D activityNoticeCircle, activityNoticeExclamation;
        private const string SeenActivityPrefix="TAG_UI_ACTIVITY_SEEN_";
        private bool MenuEntrySeen(string key)=>lifeRunState?.MemoryState!=null ? lifeRunState.MemoryState.ContainsGlobalTag(key) : localSeenMenuEntries.Contains(key);
        public int ActivityMenuEventCount(string modeId)
        {
            if(IsChiefOnboardingPending)return modeId=="VISIT" ? 1 : 0;
            int count=0;if(catalog!=null)foreach(var activity in catalog.Cards)
                if(activity.ModeId.Value==modeId && activity.ActivityId.Value!=FriendRestPresentation.ActivityId && IsActivityAvailable(activity.ActivityId.Value))count++;
            return count;
        }
        public bool HasUnreadActivityMenu(string modeId)
        {
            if(catalog!=null)foreach(var entry in catalog.Cards)
                if(entry.ModeId.Value==modeId && HasBirthdayActivityBonus(entry.ActivityId.Value))return true;
            if(modeId=="REST_HOME") return false;
            if(IsChiefOnboardingPending)return modeId=="VISIT" && !MenuEntrySeen(ChiefVisitMenuSeenTag);
            if(catalog!=null)foreach(var activity in catalog.Cards)
                if(activity.ModeId.Value==modeId && activity.ActivityId.Value!=FriendRestPresentation.ActivityId && IsActivityAvailable(activity.ActivityId.Value) && !MenuEntrySeen(SeenActivityPrefix+activity.ActivityId.Value))return true;
            return false;
        }
        private bool AcknowledgeActivityMenu(string modeId)
        {
            openedMenuNewEntries.Clear();
            var added=new List<string>();
            if(IsChiefOnboardingPending)
            {
                if(modeId=="VISIT" && !MenuEntrySeen(ChiefVisitMenuSeenTag))added.Add(ChiefVisitMenuSeenTag);
            }
            else if(catalog!=null)foreach(var activity in catalog.Cards)
                if(activity.ModeId.Value==modeId && activity.ActivityId.Value!=FriendRestPresentation.ActivityId && IsActivityAvailable(activity.ActivityId.Value) &&
                    (modeId!="VISIT" || IsAllowedFirstGuideVisit(activity.ActivityId.Value)))
                { string key=SeenActivityPrefix+activity.ActivityId.Value;if(!MenuEntrySeen(key)){ added.Add(key); openedMenuNewEntries.Add(activity.ActivityId.Value); } }
            if(added.Count==0)return true;
            foreach(string key in added)
                if(lifeRunState?.MemoryState!=null)lifeRunState.MemoryState.SetGlobalTag(new StableId(key),true,out _);else localSeenMenuEntries.Add(key);
            // UI acknowledgement only. No activity, relationship, resource or calendar effect.
            if(PersistenceEnabled && !SaveLifeProgress("ACTIVITY_MENU_NOTIFICATIONS_READ"))return false;
            return true;
        }
        private void EnsureActivityNoticeTextures()
        {
            if (activityNoticeCircle != null) return;
            const int size = 64;
            var circle = new Color32[size*size];
            var mark = new Color32[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float dx=x+.5f-size*.5f, dy=y+.5f-size*.5f;
                float a=Mathf.Clamp01(31-Mathf.Sqrt(dx*dx+dy*dy));
                circle[y*size+x]=new Color32(221,45,53,(byte)(255*a));
                // Texture coordinates run bottom to top: separate a long stem and a round lower dot.
                bool stem=x>=28 && x<=35 && y>=25 && y<=48;
                bool dot=(dx*dx+(y-15.5f)*(y-15.5f))<=20;
                mark[y*size+x]=new Color32(255,255,255,(byte)(stem||dot ? 255 : 0));
            }
            activityNoticeCircle=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Activity New Red Circle",filterMode=FilterMode.Bilinear};
            activityNoticeCircle.SetPixels32(circle); activityNoticeCircle.Apply(); presentationTextures.Add(activityNoticeCircle);
            activityNoticeExclamation=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Activity Exclamation Stem And Dot",filterMode=FilterMode.Bilinear};
            activityNoticeExclamation.SetPixels32(mark); activityNoticeExclamation.Apply(); presentationTextures.Add(activityNoticeExclamation);
        }
        private void DrawActivityMenuBadge(Rect badge,string modeId)
        {
            if(modeId=="REST_HOME" || !IsActivityModeOpen(modeId)) return;
            if(modeId=="REQUEST_WORK")
            {
                if (HasUnreadTrustQuest || HasUnreadActivityMenu(modeId))
                {
                    EnsureActivityNoticeTextures();
                    SceneUiDrawing.DrawTexture(badge,activityNoticeCircle,ScaleMode.StretchToFill,"QuestUnreadCircle");
                    SceneUiDrawing.DrawTexture(badge,activityNoticeExclamation,ScaleMode.StretchToFill,"QuestUnreadExclamation");
                }
                return;
            }
            int count=ActivityMenuEventCount(modeId); bool unread=HasUnreadActivityMenu(modeId);
            if(count==0 || ((modeId=="VISIT" || modeId=="EXPLORE") && !unread)) return;
            if(unread)
            {
                EnsureActivityNoticeTextures();
                SceneUiDrawing.DrawTexture(badge,activityNoticeCircle,ScaleMode.StretchToFill,"ActivityUnreadCircle_"+modeId);
                SceneUiDrawing.DrawTexture(badge,activityNoticeExclamation,ScaleMode.StretchToFill,"ActivityUnreadExclamation_"+modeId);
            }
            else if (modeId != "REST_FRIEND")
            {
                SceneUiDrawing.DrawTexture(badge,countBadgeTexture);
                Label(badge,count.ToString(),new GUIStyle(centeredSmall){fontStyle=FontStyle.Normal});
            }
        }
        private bool HasActivityCardNewDot(string activityId) =>
            openedMenuNewEntries.Contains(activityId) || HasBirthdayActivityBonus(activityId);
        private void DrawActivityNewDot(Rect cardRect, string activityId)
        {
            if(!HasActivityCardNewDot(activityId)) return;
            EnsureActivityNoticeTextures();
            Color previous=GUI.color;GUI.color=Color.white;
            SceneUiDrawing.DrawTexture(new Rect(cardRect.xMax-16,cardRect.y+6,10,10),activityNoticeCircle,
                ScaleMode.StretchToFill,"ActivityNewDot_"+activityId);
            GUI.color=previous;
        }
    }
}
