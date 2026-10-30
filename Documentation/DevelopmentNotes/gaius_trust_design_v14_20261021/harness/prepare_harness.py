"""Create a staged visual QA runner. Does not edit or launch either Unity project."""
from pathlib import Path

base = Path('D:/Temp/UDT3TrustQuestAudit_20261020/Assets/_UDT3/Scripts/Editor/TrustQuestVisualControl.cs')
out = Path(__file__).parent
text = base.read_text(encoding='utf-8-sig')
text = text.replace('TrustQuestVisualControl', 'TrustQuestDesignVisualControl')
text = text.replace('UDT3-TrustQuestVisual-20261021B', 'UDT3-TrustQuestDesign-20261021')
text = text.replace('TrustQuestVisual20261021B', 'TrustQuestDesign20261021')
text = text.replace('TrustQuestVisualMouse', 'TrustQuestDesignMouse')

text = text.replace('public float alpha;\n            public Area screenRect, worldRect;', '''public float alpha;
            public Area screenRect, worldRect, parentScreenRect, textGeometryRect;
            public string parentPath, fontName, fontStyle, alignment, horizontalOverflow, verticalOverflow, color, sprite;
            public int fontSize, geometryVertices;
            public float preferredWidth, preferredHeight, lineSpacing;
            public bool hasRectMask, preferredHeightFits, textGeometryFits;''')
text = text.replace('public int saveVersion, halfMonth, gold, fatigue, familiarity, stars, grass, inventoryRevision;',
                    'public int saveVersion, runSeed, halfMonth, gold, fatigue, familiarity, stars, grass, inventoryRevision;')
text = text.replace('        [Serializable] sealed class Status', '''        [Serializable] sealed class CombatView
        {
            public bool available, isExplorationPresentation, inputBlocked, showingOutcome, autoEndDemoAfterSeven, guideActive;
            public bool showingIntro, historyOpen, animating, resultPending, textFits, cardTextFits;
            public int drawCount, renderedCardCount, selectedCardIndex, hoveredCardIndex, guideStep;
            public float entryElapsed, reactionElapsed, displayedComposure, displayedEnemyVigor;
            public string presentedBackground, error;
            public List<string> labels = new List<string>();
            public List<Area> essentialRects = new List<Area>(), cardRects = new List<Area>();
            public Area confirmRect, advanceRect;
            public CombatStateView session;
        }
        [Serializable] sealed class CombatStateView
        {
            public bool available, awaitingAdvance, finished, usesAxisSelection;
            public int turn, completedTurns, composure, enemyVigor, initialComposure, initialVigor, threat;
            public int baseExecution, baseInsight, baseConnection;
            public string outcome, actionAxis, actionTitle, actionDescription;
            public List<bool> cardUsed = new List<bool>();
            public int lastPlayerAxis, lastEnemyAxis, lastDifference, lastComposureLost, lastEnemyVigorLost;
            public bool lastMatchingAxis;
        }
        [Serializable] sealed class Status''')
text = text.replace('public List<UiItem> buttons = new List<UiItem>(), texts = new List<UiItem>();', '''public List<UiItem> buttons = new List<UiItem>(), texts = new List<UiItem>(), images = new List<UiItem>();
            public bool dialogueTextComplete, dialogueInteractionReady, shouldPresentTrustNotice, chiefOnboardingPending, chiefFirstGuidePending;
            public string fullDialogueText;
            public CombatView explorationCombat;''')
text = text.replace('public int gold, familiarity, grass, halfMonth, nextSlot, saveVersion;', '''public int gold, familiarity, grass, halfMonth, nextSlot, saveVersion, runSeed;
            public string initialSaveSnapshot;
            public string rngScope = "RunSeed is an explicit initial test input set before the seeded calendar is generated. RNG is never changed during Play.";''')

text = text.replace('var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);', '''var run = RunState.CreateDebugInitialState("EV_CORE_C01", "N_C01_OPEN_00", player);
            int initialSeed = ParseInt(Argument("-trustVisualSeed", "77"));
            var seedField = typeof(RunState).GetField("runSeed", Instance);
            Need(seedField != null, "Initial fixture seed field is unavailable.");
            seedField.SetValue(run, initialSeed); // EDIT-MODE FIXTURE ONLY, before calendar placement.
            Need(run.RunSeed == initialSeed, "Initial fixture seed was not applied.");''')
text = text.replace('Need(RunStateFileStore.TrySave(run, save, out _), "Owned fixture save failed.");', '''Need(RunStateFileStore.TrySave(run, save, out _), "Owned fixture save failed.");
            string initialCopy = Path.Combine(Folder, "initial_fixture_save.json");
            Need(!File.Exists(initialCopy), "Existing initial fixture snapshot is preserved.");
            File.Copy(save, initialCopy, false);''')
text = text.replace('nextSlot = life.Settlement.NextSlotIndex, saveVersion = run.SaveVersion,',
                    'nextSlot = life.Settlement.NextSlotIndex, saveVersion = run.SaveVersion, runSeed = run.RunSeed, initialSaveSnapshot = initialCopy,')
text = text.replace('view.runId = run.RunId; view.halfMonth = run.HalfMonthIndex;',
                    'view.runId = run.RunId; view.runSeed = run.RunSeed; view.halfMonth = run.HalfMonthIndex;')
text = text.replace('            status.disk = ReadOwnDisk();', '''            foreach (var graphic in UnityEngine.Object.FindObjectsByType<Image>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) {
                if (!graphic.isActiveAndEnabled) continue;
                var item = Item(graphic.transform, "Image", "", false, graphic.raycastTarget);
                item.color = ColorUtility.ToHtmlStringRGBA(graphic.color);
                item.sprite = graphic.sprite == null ? "" : graphic.sprite.name;
                status.images.Add(item);
            }
            if (ui != null) {
                status.dialogueTextComplete = ui.IsVisitTextComplete;
                status.dialogueInteractionReady = ReadPrivate<bool>(ui, "IsDialogueInteractionReady");
                status.shouldPresentTrustNotice = ReadPrivate<bool>(ui, "ShouldPresentTrustNotice");
                status.fullDialogueText = ReadPrivate<string>(ui, "FullVisitText") ?? "";
                status.chiefOnboardingPending = ui.IsChiefOnboardingPending;
                status.chiefFirstGuidePending = ui.IsChiefFirstGuidePending;
            }
            status.explorationCombat = SummarizeCombatView(ui);
            status.disk = ReadOwnDisk();''')
old = '''            return new UiItem { name = transform.name, path = Hierarchy(transform), kind = kind, text = text,
                interactable = interactable, raycastTarget = raycast, visible = Visible(transform), alpha = Alpha(transform),
                screenRect = new Area(rect == null ? default : ScreenRect(rect)),
                worldRect = new Area(new Rect(corners[0].x, corners[0].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y)) };'''
new = '''            var parent = transform.parent as RectTransform;
            var item = new UiItem { name = transform.name, path = Hierarchy(transform), kind = kind, text = text,
                interactable = interactable, raycastTarget = raycast, visible = Visible(transform), alpha = Alpha(transform),
                screenRect = new Area(rect == null ? default : ScreenRect(rect)),
                parentPath = parent == null ? "" : Hierarchy(parent),
                parentScreenRect = new Area(parent == null ? default : ScreenRect(parent)),
                hasRectMask = transform.GetComponentInParent<RectMask2D>() != null,
                worldRect = new Area(new Rect(corners[0].x, corners[0].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y)) };
            var label = transform.GetComponent<Text>();
            if (label != null) {
                item.fontName = label.font == null ? "" : label.font.name;
                item.fontSize = label.fontSize; item.fontStyle = label.fontStyle.ToString();
                item.alignment = label.alignment.ToString(); item.lineSpacing = label.lineSpacing;
                item.horizontalOverflow = label.horizontalOverflow.ToString(); item.verticalOverflow = label.verticalOverflow.ToString();
                item.color = ColorUtility.ToHtmlStringRGBA(label.color);
                item.preferredWidth = label.preferredWidth; item.preferredHeight = label.preferredHeight;
                item.preferredHeightFits = rect == null || label.preferredHeight <= rect.rect.height + 1;
                // cachedTextGenerator is the already-generated Text geometry, not a text-length estimate.
                var vertices = label.cachedTextGenerator.verts;
                item.geometryVertices = Math.Max(0, vertices.Count - 4);
                bool found = false; Vector2 min = default, max = default;
                float units = label.pixelsPerUnit;
                for (int n = 0; n < vertices.Count - 4; n++) {
                    Vector2 p = vertices[n].position / units;
                    if (!found) { min = max = p; found = true; }
                    else { min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
                }
                Rect geometry = found ? new Rect(min, max - min) : default;
                item.textGeometryRect = new Area(geometry);
                Rect limits = rect == null ? default : rect.rect;
                item.textGeometryFits = !found || rect == null ||
                    geometry.xMin >= limits.xMin - 2 && geometry.xMax <= limits.xMax + 2 &&
                    geometry.yMin >= limits.yMin - 2 && geometry.yMax <= limits.yMax + 2;
            }
            return item;'''
assert old in text
text = text.replace(old, new)
needle = '        static Rect ScreenRect(RectTransform rect)'
helper = '''        static T ReadPrivate<T>(object owner, string name)
        {
            if (owner == null) return default;
            var type = owner.GetType();
            var property = type.GetProperty(name, Instance);
            if (property != null) return (T)property.GetValue(owner);
            var field = type.GetField(name, Instance);
            if (field != null) return (T)field.GetValue(owner);
            var method = type.GetMethod(name, Instance, null, Type.EmptyTypes, null);
            return method == null ? default : (T)method.Invoke(owner, null);
        }
        static CombatView SummarizeCombatView(HalfMonthPlanPlayTest host)
        {
            var result = new CombatView();
            try {
                // Read-only presentation snapshots. No decision/advance/restore/checkpoint callback is invoked.
                object view = ReadPrivate<object>(host, "ExplorationCombatView");
                if (view == null) return result;
                result.available = true;
                result.isExplorationPresentation = ReadPrivate<bool>(view, "IsExplorationPresentation");
                result.inputBlocked = ReadPrivate<bool>(view, "IsCombatInputBlocked");
                result.showingOutcome = ReadPrivate<bool>(view, "ShowingOutcome");
                result.autoEndDemoAfterSeven = ReadPrivate<bool>(view, "AutoEndDemoAfterSeven");
                result.guideActive = ReadPrivate<bool>(view, "IsCombatGuideActive");
                result.showingIntro = ReadPrivate<bool>(view, "ShowingIntro");
                result.historyOpen = ReadPrivate<bool>(view, "HistoryOpen");
                result.animating = ReadPrivate<bool>(view, "IsCombatAnimating");
                result.resultPending = ReadPrivate<bool>(view, "ResultPending");
                result.textFits = ReadPrivate<bool>(view, "PresentationTextFits");
                result.cardTextFits = ReadPrivate<bool>(view, "CardTextFits");
                result.drawCount = ReadPrivate<int>(view, "DrawCount");
                result.renderedCardCount = ReadPrivate<int>(view, "RenderedCardCount");
                result.selectedCardIndex = ReadPrivate<int>(view, "SelectedCardIndex");
                result.hoveredCardIndex = ReadPrivate<int>(view, "HoveredCardIndex");
                result.guideStep = ReadPrivate<int>(view, "CombatGuideStep");
                result.entryElapsed = ReadPrivate<float>(view, "CombatEntryElapsed");
                result.reactionElapsed = ReadPrivate<float>(view, "CombatReactionElapsed");
                result.displayedComposure = ReadPrivate<float>(view, "DisplayedComposure");
                result.displayedEnemyVigor = ReadPrivate<float>(view, "DisplayedEnemyVigor");
                result.confirmRect = new Area(ReadPrivate<Rect>(view, "ConfirmButtonRect"));
                result.advanceRect = new Area(ReadPrivate<Rect>(view, "AdvanceButtonRect"));
                var sprite = ReadPrivate<UnityEngine.Object>(view, "PresentedBattleBackground");
                result.presentedBackground = sprite == null ? "" : sprite.name;
                var labels = ReadPrivate<IEnumerable<string>>(view, "LastPageLabels");
                if (labels != null) result.labels.AddRange(labels);
                var essential = ReadPrivate<IEnumerable<Rect>>(view, "LastEssentialUiRects");
                if (essential != null) foreach (Rect rect in essential) result.essentialRects.Add(new Area(rect));
                var cards = ReadPrivate<IEnumerable<Rect>>(view, "LastCardRects");
                if (cards != null) foreach (Rect rect in cards) result.cardRects.Add(new Area(rect));
                var session = ReadPrivate<MemoryCombatSession>(view, "Session");
                if (session != null) {
                    var state = new CombatStateView {
                        available = true, awaitingAdvance = session.AwaitingAdvance, finished = session.IsFinished,
                        usesAxisSelection = session.UsesAxisSelection, turn = session.TurnIndex,
                        completedTurns = session.CompletedTurnCount, composure = session.Composure, enemyVigor = session.EnemyVigor,
                        initialComposure = session.InitialComposure, initialVigor = session.InitialVigor, threat = session.EnemyThreatTotal,
                        baseExecution = session.BaseValues.Execution, baseInsight = session.BaseValues.Insight, baseConnection = session.BaseValues.Connection,
                        outcome = session.Outcome.ToString(), actionAxis = session.CurrentAction.Axis.ToString(),
                        actionTitle = session.CurrentAction.Title, actionDescription = session.CurrentAction.Description
                    };
                    for (int n = 0; n < session.Cards.Count; n++) state.cardUsed.Add(session.IsCardUsed(n));
                    var receipt = session.LastReceipt;
                    if (receipt != null) {
                        state.lastPlayerAxis = (int)receipt.PlayerAxis; state.lastEnemyAxis = (int)receipt.Axis;
                        state.lastMatchingAxis = receipt.IsMatchingAxis; state.lastDifference = receipt.Difference;
                        state.lastComposureLost = receipt.ComposureLost; state.lastEnemyVigorLost = receipt.EnemyVigorLost;
                    }
                    result.session = state;
                }
            } catch (Exception exception) { result.error = exception.GetType().Name + ": " + exception.Message; }
            return result;
        }
'''
text = text.replace(needle, helper + needle)
(out / 'TrustQuestDesignVisualControl.cs').write_text(text, encoding='utf-8')

client = Path('N:/개인/0게임개발/UDT3/output/gaius_trust_visual_v13_20261021/qa_control.py').read_text(encoding='utf-8')
client = client.replace('UDT3-TrustQuestVisual-20261021B', 'UDT3-TrustQuestDesign-20261021')
client = client.replace("evidence = Path(__file__).parent / 'input_log'", "evidence = Path(__file__).parent.parent / 'input_log'")
client = client.replace("    'state': status.get('memory'),", "    'state': status.get('memory'),\n    'combat': status.get('explorationCombat'),")
client = client.replace("'buttons': display['buttons'], 'texts': display['texts'], 'errors': display['errors']}", "'buttons': display['buttons'], 'texts': display['texts'], 'errors': display['errors'], 'combat': display['combat']}")
(out / 'qa_control.py').write_text(client, encoding='utf-8')
print(f'Staged {out / "TrustQuestDesignVisualControl.cs"}')
