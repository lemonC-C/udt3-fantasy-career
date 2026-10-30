using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
using UDT3.UI;

namespace UDT3.DebugTools
{
    public sealed partial class HalfMonthPlanPlayTest
    {
        private string selectedExplorationDirection="W1", rejectedExplorationDirection;
        private void DrawExplorationDirectionCards()
        {
            PageBody("탐방");
            string[] ids={"E1","W1","S1","N1"};
            string[] names={"동쪽","서쪽","남쪽","북쪽"};
            string[] threats={"3~4","4","4","7"};
            var activity=catalog.FindCard(ExplorationSlotSession.ActivityId);
            for(int i=0;i<4;i++)
            {
                Rect r=GrowthActivityCardRect(viewWidth,viewHeight,4,i);
                if(rejectedExplorationDirection==ids[i])r.x+=GetActivityRejectionOffset(activity.ActivityId.Value);
                bool available=IsActivityAvailable(activity.ActivityId.Value);
                bool enabled=GUI.enabled;GUI.enabled=enabled&&available;
                if(Button(r,"",available?ModeStyle("EXPLORE"):quietButton))
                {
                    if(!IsActivityEnergyAffordable(activity,out _) || !IsActivityGoldAffordable(activity,out _))
                    {rejectedExplorationDirection=ids[i];ChooseActivity(activity.ActivityId.Value);}
                    else
                    {string chosen=ids[i];QueueView(()=>{selectedExplorationDirection=chosen;PickActivityAndReturn(activity.ActivityId.Value);});}
                }
                GUI.enabled=enabled;
                var title=GrowthActivityTextStyle(centeredBody,16);
                var detail=GrowthActivityTextStyle(centeredSmall,14);
                DrawExplorationDirectionIcon(new Rect(r.center.x-36,r.y+20,72,72),i);
                Label(new Rect(r.x+10,r.y+102,r.width-20,48),names[i],title);
                Label(new Rect(r.x+10,r.y+158,r.width-20,32),"위협수치 "+threats[i],detail);
                float y=r.yMax-56;
                DrawGrowthCardDivider(new Rect(r.x+10,y-8,r.width-20,1));
                DrawGrowthCardCost(new Rect(r.x+10,y,r.width-20,24),"소모 기력 "+ResolveResources(activity.ActivityId.Value).EnergyCost,ActivityCardGlyph.Energy,detail,false);
                if(Event.current.type==EventType.Repaint)RenderedPopupActivityCount++;
            }
            if(BottomButton(GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,1),"뒤로가기",quietButton))QueueView(()=>CloseActivityPopup());
        }
        private Texture2D[] explorationDirectionIcons;
        private void DrawExplorationDirectionIcon(Rect circle,int index)
        {
            if(homeIconCircle==null)homeIconCircle=MakePresentationTexture(Color.white,true,48,96,96);
            if(explorationDirectionIcons==null)explorationDirectionIcons=new Texture2D[4];
            if(explorationDirectionIcons[index]==null)
            {
                explorationDirectionIcons[index]=CreateExplorationDirectionIcon(index);
                presentationTextures.Add(explorationDirectionIcons[index]);
            }
            SceneUiDrawing.DrawTexture(circle,homeIconCircle);
            float inset=circle.width*.175f;
            SceneUiDrawing.DrawTexture(new Rect(circle.x+inset,circle.y+inset,circle.width-inset*2,circle.height-inset*2),explorationDirectionIcons[index]);
        }
        private static Texture2D CreateExplorationDirectionIcon(int index)
        {
            const int size=128;
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name="Exploration Compass "+index,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color[size*size];
            Vector2 direction=index==0?Vector2.right:index==1?Vector2.left:index==2?Vector2.down:Vector2.up;
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                int coverage=0;
                for(int sy=0;sy<2;sy++)for(int sx=0;sx<2;sx++)
                {
                    Vector2 p=new Vector2((x+(sx+.5f)/2)*96/size-48,(y+(sy+.5f)/2)*96/size-48);
                    float along=Vector2.Dot(p,direction), across=Mathf.Abs(p.x*direction.y-p.y*direction.x);
                    float radius=p.magnitude;
                    bool rim=Mathf.Abs(radius-31)<2;
                    bool ticks=radius>=25&&radius<=30&&(Mathf.Abs(p.x)<1.5f||Mathf.Abs(p.y)<1.5f);
                    bool needle=along>=0&&along<=24&&across<=(24-along)*.34f;
                    bool tail=along<0&&along>=-16&&Mathf.Abs(across-(16+along)*.34f)<1.8f;
                    if(rim||ticks||needle||tail||radius<3)coverage++;
                }
                pixels[y*size+x]=new Color(.24f,.43f,.39f,coverage*.25f);
            }
            texture.SetPixels(pixels);texture.Apply();return texture;
        }
        private enum ActivityCardGlyph { Energy, Coin, Xp, Fatigue, Book }
        private readonly Dictionary<ActivityCardGlyph, Texture2D> activityResourceIcons =
            new Dictionary<ActivityCardGlyph, Texture2D>();

        // Personal training keeps the approved seven-column hand of cards. More unlocked
        // lessons fit two rows; the common footer remains outside the card area.
        public static Rect GrowthActivityCardRect(float width, float height, int count, int index)
        {
            const float gap = 12;
            int columns = count <= 7 ? 7 : count <= 12 ? 6 : 8;
            int rows = Mathf.Max(1, (count + columns - 1) / columns);
            float gridWidth = Mathf.Min(1060, width - 64);
            float cardWidth = (gridWidth - gap * (columns - 1)) / columns;
            float top = 78;
            float bottom = GameFooterLayout.LogicalRect(width, height, 0, 1).y - 12;
            float cardHeight = Mathf.Min(380, (bottom - top - gap * (rows - 1)) / rows);
            int row = index / columns;
            int rowCount = Mathf.Min(columns, count - row * columns);
            float rowWidth = rowCount * cardWidth + (rowCount - 1) * gap;
            float totalHeight = rows * cardHeight + (rows - 1) * gap;
            return new Rect((width - rowWidth) * .5f + index % columns * (cardWidth + gap),
                top + (bottom - top - totalHeight) * .5f + row * (cardHeight + gap), cardWidth, cardHeight);
        }

        private void DrawGrowthActivityCards()
        {
            PageBody(catalog.FindMode(selectedModeId)?.DisplayName ?? "활동");
            var activities = new List<PlanActivityCard>();
            foreach (PlanActivityCard activity in catalog.Cards)
                if (IsListedActivity(activity)) activities.Add(activity);
            if (Event.current.type == EventType.Repaint) ActivityCardTextFits = true;
            const int perPage=7;int pages=Mathf.Max(1,(activities.Count+perPage-1)/perPage);popupPage=Mathf.Clamp(popupPage,0,pages-1);int shown=Mathf.Min(perPage,activities.Count-popupPage*perPage);
            for (int i = 0; i < shown; i++)
            {
                PlanActivityCard activity = activities[popupPage*perPage+i];
                bool available = IsActivityAvailable(activity.ActivityId.Value);
                bool affordable = IsActivityGoldAffordable(activity, out int availableGold);
                bool energyAffordable = IsActivityEnergyAffordable(activity,out _);
                Rect rect = GrowthActivityCardRect(viewWidth, viewHeight, shown, i);
                rect.x += GetActivityRejectionOffset(activity.ActivityId.Value);
                if (IsChiefGuidedSelectionPending && !IsChiefFirstGuidePopupOpen && available && affordable &&
                    selectedModeId == ChiefActiveGuideModeId) RegisterChiefGuideTarget(rect);
                bool previousEnabled = GUI.enabled;
                Color previousColor = GUI.color;
                Color previousContentColor = GUI.contentColor;
                GUI.enabled = previousEnabled && available;
                if (!available) GUI.color = previousColor * new Color(1, 1, 1, .44f);
                // Resource shortages stay clickable so rejection identifies the cause.
                if (Button(rect, "", available ? ModeStyle(selectedModeId) : quietButton))
                {
                    string id = activity.ActivityId.Value;
                    if (affordable && energyAffordable) QueueView(() => PickActivityAndReturn(id));
                    else ChooseActivity(id);
                }
                GUI.enabled = previousEnabled;
                DrawGrowthCardContent(rect, activity, available, affordable);
                DrawBirthdayActivityBonusFrame(rect, activity.ActivityId.Value);
                DrawActivityNewDot(rect, activity.ActivityId.Value);
                GUI.color = previousColor;
                GUI.contentColor = previousContentColor;
                if (Event.current.type == EventType.Repaint) RenderedPopupActivityCount++;
            }
            if(pages>1){bool prev=GUI.enabled;GUI.enabled=prev&&popupPage>0;if(Button(GameFooterLayout.LogicalRect(viewWidth,viewHeight,0,3),"이전",quietButton))Queue(()=>popupPage--);GUI.enabled=prev&&popupPage<pages-1;if(Button(GameFooterLayout.LogicalRect(viewWidth,viewHeight,2,3),"다음",quietButton))Queue(()=>popupPage++);GUI.enabled=prev;}
            Rect back = GameFooterLayout.LogicalRect(viewWidth, viewHeight, 0, 1);
            if (BottomButton(back, "뒤로가기", quietButton)) QueueView(() => CloseActivityPopup());
        }

        private void DrawGrowthCardContent(Rect rect, PlanActivityCard activity, bool available, bool affordable)
        {
            bool compact = rect.height < 300;
            bool narrowCompact = compact && rect.width < 132;
            const float lineHeight = 20;
            const float edge = 10;
            float iconSize = narrowCompact ? 30 : compact ? 42 : 72;
            float iconY = rect.y + (compact ? 10 : 20);
            DrawActivityAbilityIcon(new Rect(rect.center.x - iconSize * .5f, iconY, iconSize, iconSize), activity);
            var titleStyle = GrowthActivityTextStyle(centeredBody, narrowCompact ? 14 : compact ? 15 : 16);
            var detailStyle = GrowthActivityTextStyle(centeredSmall, 14);
            Rect titleRect = new Rect(rect.x + edge, iconY + iconSize + (compact ? 5 : 10),
                rect.width - edge * 2, narrowCompact ? 52 : compact ? 40 : 48);
            string subtitle=DemoCardSubtitle(activity);
            if(!string.IsNullOrEmpty(subtitle)){Label(new Rect(titleRect.x,titleRect.y,titleRect.width,20),"<"+subtitle+">",GrowthActivityTextStyle(centeredSmall,13),"ActivityProviderSubtitle");titleRect.y+=22;}
            Label(titleRect, activity.DisplayName, titleStyle);
            CheckGrowthActivityText(titleRect, activity.DisplayName, titleStyle);

            ActivityResourceInput resources = ResolveResources(activity.ActivityId.Value);
            int goldDelta = BirthdayActivityCardGoldDelta(activity);
            ActivityGrowthInput growth = BirthdayActivityCardGrowth(activity);
            var birthdayBonus=PreviewBirthdayActivityBonus(activity.ActivityId.Value);
            bool showBirthdayXpBonus=birthdayBonus?.ModeId=="LEARN";
            int xpRows = 0;
            foreach (var grant in growth.XpGrants) if (grant.Xp > 0) xpRows++;
            int resultRows = xpRows + (goldDelta > 0 ? 1 : 0) + 1 + (showBirthdayXpBonus ? 1 : 0);
            float resultHeight = resultRows * lineHeight;
            float resultTop = rect.yMax - edge - resultHeight;
            int costRows = 1 + (goldDelta < 0 ? 1 : 0);
            float costHeight = costRows * lineHeight;
            float costTop = resultTop - 14 - costHeight;
            DrawGrowthCardDivider(new Rect(rect.x + edge, costTop - 7, rect.width - edge * 2, 1));
            DrawGrowthCardDivider(new Rect(rect.x + edge, resultTop - 7, rect.width - edge * 2, 1));
            DrawGrowthCardCost(new Rect(rect.x + edge, costTop, rect.width - edge * 2, lineHeight),
                "기력 -" + resources.EnergyCost, ActivityCardGlyph.Energy, detailStyle, false);
            if (goldDelta < 0)
                DrawGrowthCardCost(new Rect(rect.x + edge, costTop + lineHeight, rect.width - edge * 2, lineHeight),
                    "돈 " + goldDelta + "G", ActivityCardGlyph.Coin, detailStyle, !affordable);

            if (!available)
            {
                string condition = activity.LockReason.Replace("책 필요 · ", "책 필요\n");
                if (string.IsNullOrWhiteSpace(condition)) condition = activity.UnlockHint;
                float hintTop = titleRect.yMax + 7;
                float hintHeight = costTop - 12 - hintTop;
                // Keep the condition legible even while the rest of the locked card is faded.
                Color lockedColor = GUI.color;
                Color lockedContentColor = GUI.contentColor;
                GUI.color = Color.white;
                GUI.contentColor = Color.white;
                var conditionStyle = new GUIStyle(detailStyle) { alignment = TextAnchor.UpperCenter };
                conditionStyle.normal.textColor = new Color(.24f, .36f, .30f, 1);
                DrawGrowthCardLockCondition(new Rect(rect.x + 8, hintTop, rect.width - 16,
                    Mathf.Max(0, hintHeight)), condition, conditionStyle);
                GUI.color = lockedColor;
                GUI.contentColor = lockedContentColor;
            }

            float y = resultTop;
            foreach (var grant in growth.XpGrants)
            {
                if (grant.Xp <= 0) continue;
                DrawGrowthCardExpected(new Rect(rect.x + edge, y, rect.width - edge * 2, lineHeight),
                    StatLabel(grant.StatId) + " +" + grant.Xp + " XP", ActivityCardGlyph.Xp, detailStyle);
                y += lineHeight;
            }
            if (goldDelta > 0)
            {
                string[] money=BirthdayActivityCardMoneyRuns(activity);
                var moneyStyle=new GUIStyle(detailStyle) {fontStyle=FontStyle.Normal};
                DrawGrowthCardExpected(new Rect(rect.x + edge, y, rect.width - edge * 2, lineHeight),
                    money[0], ActivityCardGlyph.Coin, moneyStyle,money[1]);
                y += lineHeight;
            }
            if(showBirthdayXpBonus)
            {
                var bonusRect=new Rect(rect.x+edge,y,rect.width-edge*2,lineHeight);
                string bonusText=BirthdayBonusPreviewText(birthdayBonus);
                Label(bonusRect,bonusText,detailStyle,"BirthdayActivityBonusPreview");
                CheckGrowthActivityText(bonusRect,bonusText,detailStyle);
                y+=lineHeight;
            }
            DrawGrowthCardExpected(new Rect(rect.x + edge, y, rect.width - edge * 2, lineHeight),
                "피로 " + Signed(resources.FatigueDelta), ActivityCardGlyph.Fatigue, detailStyle);
            if (Event.current.type == EventType.Repaint &&
                (titleRect.yMax + 3 > costTop - 7 || y + lineHeight > rect.yMax - edge + .01f))
                ActivityCardTextFits = false;
        }

        private int BirthdayActivityCardGoldDelta(PlanActivityCard activity)
        {
            int gold=ResolveActivityCardGoldDelta(activity);
            return PreviewBirthdayActivityBonus(activity.ActivityId.Value)?.ModeId=="WORK"&&gold>0
                ? checked(gold+BirthdayService.ExtraAmount(gold)) : gold;
        }
        private string[] BirthdayActivityCardMoneyRuns(PlanActivityCard activity)
        {
            // Resolve the same rounded year/efficiency wage used by settlement before
            // adding the floored birthday quarter. Only the final amount is emphasized.
            int gold=ResolveActivityCardGoldDelta(activity);
            string normal="돈 +"+gold+"G";
            return PreviewBirthdayActivityBonus(activity.ActivityId.Value)?.ModeId=="WORK"&&gold>0
                ? new[]{normal+" → ",checked(gold+BirthdayService.ExtraAmount(gold))+"G"} : new[]{normal,""};
        }
        private ActivityGrowthInput BirthdayActivityCardGrowth(PlanActivityCard activity)
        {
            var input=ResolveInput(activity.ActivityId.Value);
            return AddBirthdayXp(input,PreviewBirthdayActivityBonus(activity.ActivityId.Value));
        }

        private void DrawGrowthCardLockCondition(Rect area, string condition, GUIStyle style)
        {
            const float iconWidth = 12, iconHeight = 14.4f, gap = 2;
            string heading = condition, details = "";
            int split = condition.IndexOf('\n');
            if (split > 0) { heading = condition.Substring(0, split); details = condition.Substring(split + 1); }
            float rowHeight = Mathf.Max(20, style.CalcHeight(new GUIContent(heading), area.width));
            Rect headingRect = new Rect(area.x, area.y + iconHeight + gap, area.width, rowHeight);
            DrawActivityLock(new Rect(area.center.x - iconWidth * .5f, area.y, iconWidth, iconHeight), 1);
            Label(headingRect, heading, style, "DrawGrowthCardLockHeader");
            CheckGrowthActivityText(headingRect, heading, style);
            if (details.Length == 0) return;
            Rect detailsRect = new Rect(area.x, headingRect.yMax + gap, area.width,
                Mathf.Max(0, area.yMax - headingRect.yMax - gap));
            Label(detailsRect, details, style, "DrawGrowthCardLockDetails");
            CheckGrowthActivityText(detailsRect, details, style);
        }

        private static GUIStyle GrowthActivityTextStyle(GUIStyle source, int fontSize)
        {
            return new GUIStyle(source) { fontSize = fontSize, wordWrap = true,
                alignment = TextAnchor.MiddleCenter, padding = new RectOffset(0, 0, 0, 0) };
        }

        private void CheckGrowthActivityText(Rect rect, string text, GUIStyle style)
        {
            if (Event.current.type == EventType.Repaint &&
                style.CalcHeight(new GUIContent(text), rect.width) > rect.height + .25f)
                ActivityCardTextFits = false;
        }

        private void DrawGrowthCardCost(Rect row, string text, ActivityCardGlyph glyph, GUIStyle style, bool shortage)
        {
            Color previous = GUI.color;
            if (shortage) GUI.color = previous * new Color(.79f, .24f, .20f, 1);
            DrawGrowthCardToken(row, text, glyph, style, "DrawGrowthCardCost");
            GUI.color = previous;
        }

        private void DrawGrowthCardExpected(Rect row, string text, ActivityCardGlyph glyph, GUIStyle style,string boldSuffix="")
        {
            DrawGrowthCardToken(row, text, glyph, style, "DrawGrowthCardExpected",boldSuffix);
        }

        private void DrawGrowthCardToken(Rect row, string text, ActivityCardGlyph glyph, GUIStyle style, string caller,string boldSuffix="")
        {
            const float iconSize = 13;
            // These are one-line resource tokens. IMGUI and Canvas text round glyph
            // widths differently, so an exact CalcSize width can wrap the last glyph.
            var tokenStyle = new GUIStyle(style) { wordWrap = false };
            if(!string.IsNullOrEmpty(boldSuffix))
            {
                var finalStyle=new GUIStyle(tokenStyle) {fontStyle=FontStyle.Bold};
                float normalWidth=Mathf.Ceil(tokenStyle.CalcSize(new GUIContent(text)).x)+2;
                float finalWidth=Mathf.Ceil(finalStyle.CalcSize(new GUIContent(boldSuffix)).x)+2;
                float tokenLeft=row.center.x-(iconSize+5+normalWidth+finalWidth)*.5f;
                SceneUiDrawing.DrawTexture(new Rect(tokenLeft,row.center.y-iconSize*.5f,iconSize,iconSize),
                    GetActivityResourceIcon(glyph),ScaleMode.ScaleToFit,caller+"Icon");
                Rect normalRect=new Rect(tokenLeft+iconSize+5,row.y,normalWidth,row.height);
                Rect finalRect=new Rect(normalRect.xMax,row.y,finalWidth,row.height);
                Label(normalRect,text,tokenStyle,"BirthdayActivityWageBase");
                Label(finalRect,boldSuffix,finalStyle,"BirthdayActivityWageFinal");
                CheckGrowthActivityText(normalRect,text,tokenStyle);
                CheckGrowthActivityText(finalRect,boldSuffix,finalStyle);
                if(Event.current.type==EventType.Repaint&&finalRect.xMax>row.xMax+.25f)ActivityCardTextFits=false;
                return;
            }
            float textWidth = Mathf.Min(row.width - iconSize - 5,
                Mathf.Ceil(tokenStyle.CalcSize(new GUIContent(text)).x) + 2);
            float left = row.center.x - (iconSize + 5 + textWidth) * .5f;
            SceneUiDrawing.DrawTexture(new Rect(left, row.center.y - iconSize * .5f, iconSize, iconSize),
                GetActivityResourceIcon(glyph), ScaleMode.ScaleToFit, caller + "Icon");
            Rect textRect = new Rect(left + iconSize + 5, row.y, textWidth, row.height);
            Label(textRect, text, tokenStyle, caller);
            CheckGrowthActivityText(textRect, text, tokenStyle);
        }

        private static void DrawGrowthCardDivider(Rect rect)
        {
            Color previous = GUI.color;
            GUI.color = previous * new Color(.36f, .48f, .42f, .22f);
            SceneUiDrawing.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private Texture2D GetActivityResourceIcon(ActivityCardGlyph glyph)
        {
            if (activityResourceIcons.TryGetValue(glyph, out Texture2D cached) && cached != null) return cached;
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
                name = "Activity " + glyph + " Icon", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                int coverage = 0;
                for (int sy = 0; sy < 2; sy++) for (int sx = 0; sx < 2; sx++)
                    if (ActivityResourceIconPixel(glyph, (x + (sx + .5f) / 2) * 96 / size,
                        (y + (sy + .5f) / 2) * 96 / size)) coverage++;
                pixels[y * size + x] = new Color(.24f, .43f, .39f, coverage * .25f);
            }
            texture.SetPixels(pixels); texture.Apply(); presentationTextures.Add(texture);
            activityResourceIcons[glyph] = texture; return texture;
        }

        private static bool ActivityResourceIconPixel(ActivityCardGlyph glyph, float x, float y)
        {
            switch (glyph)
            {
                case ActivityCardGlyph.Energy:
                    return x >= 30 && x <= 67 && y >= 48 && y <= 79 && x <= 67 - (79-y) * .55f ||
                        x >= 28 && x <= 65 && y >= 17 && y <= 49 && x >= 28 + (49-y) * .55f;
                case ActivityCardGlyph.Coin:
                    return Mathf.Abs(Mathf.Sqrt((x-48)*(x-48)+(y-48)*(y-48))-29)<4 ||
                        IconRect(x,y,43,31,53,65) || IconRect(x,y,33,44,63,52);
                case ActivityCardGlyph.Xp:
                    return Mathf.Abs(x-48)/25 + Mathf.Abs(y-48)/33 < 1 ||
                        IconRect(x,y,71,68,75,80) || IconRect(x,y,67,72,79,76);
                case ActivityCardGlyph.Fatigue:
                    return IconCircle(x,y,44,46,29) && !IconCircle(x,y,58,59,27) ||
                        IconCircle(x,y,74,26,3);
                default: return TrainingIconPixel(1,x,y);
            }
        }
    }
}
