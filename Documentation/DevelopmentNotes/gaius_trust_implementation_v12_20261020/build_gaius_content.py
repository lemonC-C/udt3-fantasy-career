import json
import hashlib
import uuid
from pathlib import Path

PROJECT = Path('D:/unity/project/UDT3/UDT3')
OUTPUT = Path(__file__).resolve().parent
BEFORE = OUTPUT / 'before_content'
DRAFT = OUTPUT.parent / 'gaius_trust_quest_v11_20261020' / 'gaius_dialogue_draft.json'
BASE = Path('Assets/_UDT3')


def revert_once(text, current, original):
    assert text.count(current) == 1, current[:100]
    return text.replace(current, original, 1)


def capture_reconstructed_baselines():
    # These five files were edited before the requested baseline folder was named.
    # Reconstruct only this agent's exact additive edits; retain all prior source.
    edits = {}
    edits['Scripts/Core/ActivityPlanCatalog.cs'] = [
        ('PriorSuccessfulVisit, TrustQuestStars }', 'PriorSuccessfulVisit }'),
        ('        [SerializeField] private int requiredTrustStars;\n', ''),
        ('        public int RequiredTrustStars => requiredTrustStars;\n', ''),
        ('''                    if (card.RequirementKind == ActivityRequirementKind.TrustQuestStars)
                    {
                        RequireId(card.OwnerNpcId.Value, "Trust quest owner");
                        Require(card.RequiredTrustStars >= 1 && card.RequiredTrustStars <= 3,
                            "Trust quest stars must be 1..3");
                        Require(string.IsNullOrEmpty(card.RequiredEvidenceId.Value), "Unexpected trust quest evidence ID");
                    }
                    else if (card.RequirementKind == ActivityRequirementKind.RelationStage)''',
         '''                    if (card.RequirementKind == ActivityRequirementKind.RelationStage)'''),
        ('''                if (card.RequirementKind != ActivityRequirementKind.TrustQuestStars)
                    Require(card.RequiredTrustStars == 0, "Undeclared trust quest gate");
''', ''),
    ]
    edits['Scripts/Runtime/ActivityAccessEvaluator.cs'] = [
        ('''            RelationStateStore relations = null, RoutineDialogueState dialogue = null, int halfMonthOffset = -1,
            TrustQuestState trustQuests = null)''',
         '''            RelationStateStore relations = null, RoutineDialogueState dialogue = null, int halfMonthOffset = -1)'''),
        ('''            if (card.RequirementKind == ActivityRequirementKind.TrustQuestStars)
                return trustQuests != null && trustQuests.GetTrustStars(card.OwnerNpcId.Value) >= card.RequiredTrustStars;
''', ''),
    ]
    edits['Scripts/Core/RoutineDialogueDefinition.cs'] = [
        ('''        [SerializeField] private bool ordinaryRevisit;
        public bool OrdinaryRevisit => ordinaryRevisit;
''', ''),
        ('''            if (ordinaryRevisit && (!repeatable || !choiceFree || requiresKnownFirstGeneralConversation ||
                string.IsNullOrWhiteSpace(requiredCompletedSceneId) || requiredCompletedSceneId == sceneId ||
                RequiresExplicitSituation || requiredVisitOrdinal != 0 || !string.IsNullOrEmpty(completionGlobalTagId) ||
                !string.IsNullOrEmpty(requiredPriorChoiceId) || !string.IsNullOrEmpty(requiredPriorOpeningMode) || requiresActualPlayerName))
                throw new ArgumentException("Ordinary revisit requires a prior conversation and no situation, visit ordinal or new effects.");
''', ''),
        ('if (!ordinaryRevisit && (repeatable || RequiresExplicitSituation)', 'if ((repeatable || RequiresExplicitSituation)'),
        ('if (!ordinaryRevisit && !repeatable && !RequiresExplicitSituation', 'if (!repeatable && !RequiresExplicitSituation'),
    ]
    edits['Scripts/Runtime/RoutineDialogueSession.cs'] = [
        ('CheckSituation(definition,state,slotIndex,progress.Situation,out reason,progress.CompletionCommitted)',
         'CheckSituation(definition,state,slotIndex,progress.Situation,out reason)'),
        ('RoutineDialogueSituation situation,out string reason,bool completedOccurrence = false)',
         'RoutineDialogueSituation situation,out string reason)'),
        ('''            if (definition.OrdinaryRevisit)
            {
                if (situation != null && situation.HasPayload) return Fail("UNEXPECTED_DIALOGUE_SITUATION", out reason);
                var firstConversation = state.RoutineDialogue.FindCompleted(definition.RequiredCompletedSceneId);
                if (!state.RoutineDialogue.HistoryKnown || firstConversation == null || firstConversation.Repeatable ||
                    firstConversation.NpcId != definition.NpcId) return Fail("PRIOR_DIALOGUE_REQUIRED", out reason);
                if (!completedOccurrence && (state.TrustQuests == null || state.TrustQuests.GetTrustStars(definition.NpcId) != 0))
                    return Fail("ORDINARY_REVISIT_TRUST_CHANGED", out reason);
                if (IsImmediateRepeatBlocked(definition, state, state.HalfMonthIndex, slot))
                    return Fail("IMMEDIATE_REPEAT_BLOCKED", out reason);
                reason = "";
                return true;
            }
''', ''),
    ]
    edits['Scripts/Runtime/RoutineDialogueAutoSelector.cs'] = [
        ('''        /// <summary>Normal authored visits use actual prior conversation evidence, without confirming test situations.</summary>
        public static bool TrySelectOrdinaryRevisit(IEnumerable<RoutineDialogueDefinition> definitions, RunState state,
            int offset, int slot, string npcId, string activityId, bool npcPresent, bool npcNotUrgent,
            bool eligibleGeneralContext, out RoutineDialogueDefinition selected, out string reason)
        {
            selected = null;
            if (state?.RoutineDialogue == null || definitions == null)
            { reason = "AUTOMATIC_INPUT_MISSING"; return false; }
            if (state.RoutineDialogue.HasActive && !state.RoutineDialogue.Active.CompletionCommitted)
            { reason = "RESTORE_ACTIVE_DIALOGUE_FIRST"; return false; }
            var ids = new HashSet<string>(StringComparer.Ordinal);
            int bestLast = int.MaxValue;
            foreach (var candidate in definitions)
            {
                if (candidate == null || !ids.Add(candidate.SceneId))
                { selected = null; reason = "AUTOMATIC_CATALOG_INVALID"; return false; }
                if (!candidate.OrdinaryRevisit || candidate.NpcId != npcId || candidate.ActivityId != activityId) continue;
                if (!RoutineDialogueSession.CanBeginWithSituation(candidate, state, offset, slot, activityId,
                    npcPresent, npcNotUrgent, eligibleGeneralContext, null, out _)) continue;
                int last = -1;
                for (int i = 0; i < state.RoutineDialogue.Completed.Count; i++)
                    if (state.RoutineDialogue.Completed[i].SceneId == candidate.SceneId) last = i;
                if (selected == null || last < bestLast || (last == bestLast && string.CompareOrdinal(candidate.SceneId, selected.SceneId) < 0))
                { selected = candidate; bestLast = last; }
            }
            reason = selected == null ? "NO_ELIGIBLE_ORDINARY_REVISIT" : "";
            return selected != null;
        }

''', ''),
        ('if(candidate.OrdinaryRevisit || !candidate.Repeatable', 'if(!candidate.Repeatable'),
    ]
    captures = []
    for relative, replacements in edits.items():
        dst = BEFORE / BASE / relative
        if not dst.exists():
            raw = (PROJECT / BASE / relative).read_bytes()
            newline = '\r\n' if b'\r\n' in raw else '\n'
            text = raw.decode('utf-8').replace('\r\n', '\n')
            for current, original in replacements:
                text = revert_once(text, current, original)
            dst.parent.mkdir(parents=True, exist_ok=True)
            dst.write_bytes(text.replace('\n', newline).encode('utf-8'))
        captures.append({'path': str(BASE / relative), 'baseline_kind': 'exact_reverse_of_agent_patch',
                         'baseline_sha256': hashlib.sha256(dst.read_bytes()).hexdigest()})
    rel = BASE / 'Data/System/ActivityPlanCatalog.asset'
    dst = BEFORE / rel
    if not dst.exists():
        dst.parent.mkdir(parents=True, exist_ok=True)
        dst.write_bytes((PROJECT / rel).read_bytes())
    captures.append({'path': str(rel), 'baseline_kind': 'copied_before_asset_edit',
                     'baseline_sha256': hashlib.sha256(dst.read_bytes()).hexdigest()})
    return captures


def write_content():
    captures = capture_reconstructed_baselines()
    drafts = json.loads(DRAFT.read_text(encoding='utf-8'))['routine_revisit_drafts']
    suffixes = ['01_ROPE', '02_WHEEL', '03_HORSE_REST']
    filenames = ['GaiusRoutineRope.json', 'GaiusRoutineWheel.json', 'GaiusRoutineHorseRest.json']
    source_hash = hashlib.sha256(DRAFT.read_bytes()).hexdigest()
    additions = []
    for draft, suffix, filename in zip(drafts, suffixes, filenames):
        scene = 'DLG_COACHMAN_ORDINARY_REVISIT_' + suffix
        node = 'N_COACHMAN_ORDINARY_REVISIT_' + suffix + '_CLOSE'
        lines = []
        for line in draft['lines']:
            speaker = line['speaker']
            lines.append({'speakerKind': 'Narration' if speaker == '연출' else 'Dialogue',
                          'speakerId': '' if speaker == '연출' else 'NPC_COACHMAN' if speaker == '가이오' else 'PLAYER',
                          'speakerLabel': speaker, 'text': line['text']})
        doc = {'schemaVersion': 1, 'contentVersion': 1, 'sceneId': scene, 'npcId': 'NPC_COACHMAN',
               'activityId': 'ACT_VISIT_COACHMAN', 'openingNodeId': node, 'requiredStage': 0,
               'allowHigherStages': True, 'requiresKnownFirstGeneralConversation': False,
               'repeatable': True, 'ordinaryRevisit': True, 'choiceFree': True, 'avoidImmediateRepeat': True,
               'requiredCompletedSceneId': 'DLG_COACHMAN_FIRST_VISIT', 'requiredVisitOrdinal': 0,
               'completionGlobalTagId': '', 'nodes': [
                   {'nodeId': node, 'kind': 'End', 'lines': lines, 'choices': [], 'nextNodeId': ''}],
               'authoringMetadata': {'title': draft['title'], 'sourceFileName': str(DRAFT),
                                     'sourceSha256': source_hash, 'sourceDraftKey': draft['draft_node_key'],
                                     'contentApprovalStatus': 'USER_AUTHORIZED_IMPLEMENTATION_20261020',
                                     'stableIdApprovalStatus': 'IMPLEMENTATION_SCOPED_ADOPTION',
                                     'eligibility': 'Actual first general conversation completed, zero new trust stars. No C01, player-name, visit-count or old-stage gate.',
                                     'completionBoundary': 'One ordinary visit conversation. Common visit familiarity only; no additional item, XP, trust, quest handover or lore fact.'}}
        path = PROJECT / BASE / 'Resources/RoutineDialogues' / filename
        assert not path.exists(), path
        path.write_text(json.dumps(doc, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
        meta = path.with_suffix(path.suffix + '.meta')
        meta.write_text('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\nTextScriptImporter:\n  externalObjects: {}\n  userData:\n  assetBundleName:\n  assetBundleVariant:\n', encoding='utf-8')
        additions.extend([{'id': scene, 'kind': 'DialogueScene'}, {'id': node, 'kind': 'DialogueNode'}])
    asset = PROJECT / BASE / 'Data/System/ActivityPlanCatalog.asset'
    original = asset.read_bytes()
    text = original.decode('utf-8').replace('\r\n', '\n')
    start = text.index('  - activityId:\n      value: ACT_LEARN_COACHMAN_CART_ROUTE\n')
    end = text.index('  - activityId:\n', start + 10)
    block = text[start:end]
    block = revert_once(block, '    primaryXp: 20\n', '''    primaryXp: 28
    secondaryXpRewards:
    - statId:
        value: STAT_OBSERVATION
      statLabel: "관찰"
      xp: 6
    - statId:
        value: STAT_INTUITION
      statLabel: "예측"
      xp: 6
''')
    block = revert_once(block, '    familiarityGain: 1\n', '    familiarityGain: 4\n')
    block = revert_once(block, '    requirementKind: 3\n    requiredRelationStage: 2\n',
                        '    requirementKind: 5\n    requiredRelationStage: 0\n    requiredTrustStars: 1\n')
    block = revert_once(block, '    lockReason: "믿고 맡기는 사이 이상 필요"\n', '    lockReason: "가이오 신뢰 ★1 필요"\n')
    block = revert_once(block, '    unlockHint: "마부와 충분히 익숙해지고 실제 신뢰를 쌓아야 배울 수 있어요."\n',
                        '    unlockHint: "가이오의 첫 신뢰 의뢰 ‘말이 쉴 자리’를 마치면 배울 수 있어요."\n')
    text = text[:start] + block + text[end:]
    newline = '\r\n' if b'\r\n' in original else '\n'
    asset.write_bytes(text.replace('\n', newline).encode('utf-8'))
    ledger = {'artifactKind': 'ImplementationScopedStableIdAddendum',
              'adoptionStatus': 'USER_AUTHORIZED_IMPLEMENTATION', 'adoptedOn': '2026-10-20',
              'scope': 'Gaius ordinary revisit production resources only',
              'authorization': 'User accepted v11 and instructed continuing the concrete Unity first-quest implementation.',
              'registryLockClaimed': False, 'registrationPolicy': 'Additive local exact-ID ledger; unrelated central registry and legacy IDs untouched.',
              'source': str(DRAFT), 'sourceSha256': source_hash, 'registeredIds': additions,
              'reusedIds': ['NPC_COACHMAN', 'PLAYER', 'ACT_VISIT_COACHMAN', 'DLG_COACHMAN_FIRST_VISIT'],
              'noNewCompletionMemoryOrOperation': True}
    (OUTPUT / 'gaius_routine_stable_id_addendum.json').write_text(json.dumps(ledger, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    (OUTPUT / 'content_baselines.json').write_text(json.dumps(captures, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'normal_revisit_resources': len(drafts), 'new_ids': len(additions),
                      'gaius_lesson_xp': [28, 6, 6], 'gaius_familiarity': 4,
                      'lesson_costs': {'gold': 60, 'energy': 24, 'fatigue': 6},
                      'baseline_files': len(captures)}, ensure_ascii=True))


if __name__ == '__main__':
    write_content()
