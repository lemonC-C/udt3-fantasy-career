from pathlib import Path
import hashlib, json, re, shutil

root=Path(__file__).resolve().parents[2]
task=Path(__file__).resolve().parent
def snapshot(base):
    return {str(p.relative_to(base)).replace('\\','/'):{'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'mtime':p.stat().st_mtime_ns} for p in base.rglob('*') if p.is_file()}
if not (task/'GAME-BEFORE.json').exists():
    (task/'GAME-BEFORE.json').write_text(json.dumps(snapshot(root/'Assets/_UDT3'),ensure_ascii=False,indent=2),encoding='utf-8')
    owner=Path('C:/Users/미디어사역자/AppData/LocalLow/DefaultCompany/UDT3')
    (task/'OWNER-SAVES-BEFORE.json').write_text(json.dumps(snapshot(owner),ensure_ascii=False,indent=2),encoding='utf-8')
def write(rel,text):
    p=root/rel
    backup=task/'before'/rel
    if p.exists() and not backup.exists():
        backup.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,backup)
    p.write_text(text,encoding='utf-8',newline='\n')

write('Assets/_UDT3/Scripts/Runtime/RunMemoryCollection.cs', '''using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.Runtime
{
    public enum MemoryCaptureResult { Captured, AlreadyOwned, SceneAlreadyCaptured, InvalidRequest, UnknownRoute }

    [Serializable]
    public sealed class CapturedMemory
    {
        [SerializeField] private string cardId, routeId, sceneOccurrenceId, completionEvidenceId;
        [SerializeField] private CombatVector imprint;
        public string CardId => cardId;
        public string RouteId => routeId;
        public string SceneOccurrenceId => sceneOccurrenceId;
        public string CompletionEvidenceId => completionEvidenceId;
        public CombatVector Imprint => imprint;
        internal bool IsValid => RunMemoryCollection.Valid(cardId) && RunMemoryCollection.Valid(routeId) &&
            RunMemoryCollection.Valid(sceneOccurrenceId) && RunMemoryCollection.Valid(completionEvidenceId) &&
            imprint.IsNonNegative && imprint.Total == 5;
        internal CapturedMemory(string card, string route, string occurrence, string evidence, CombatVector values)
        { cardId=card; routeId=route; sceneOccurrenceId=occurrence; completionEvidenceId=evidence; imprint=values; }
    }

    // Run-scoped acquisition ledger. Only an eligible, completed scene caller may submit a capture.
    // Saved IDs/Imprint are authoritative; current content/stats never rewrite old memories.
    [Serializable]
    public sealed class RunMemoryCollection
    {
        [SerializeField] private List<CapturedMemory> entries = new List<CapturedMemory>();
        public IReadOnlyList<CapturedMemory> Entries => entries?.AsReadOnly();
        public bool ValidateEnvelope()
        {
            if (entries == null) return false;
            var cards = new HashSet<string>(StringComparer.Ordinal);
            var scenes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in entries)
                if (entry == null || !entry.IsValid || !cards.Add(entry.CardId) || !scenes.Add(entry.SceneOccurrenceId)) return false;
            return true;
        }
        public MemoryCaptureResult TryCapture(MemoryCardContent content, string routeId, string sceneOccurrenceId,
            string completionEvidenceId, out CapturedMemory memory)
        {
            memory = null;
            if (content == null || !Valid(routeId) || !Valid(sceneOccurrenceId) || !Valid(completionEvidenceId) ||
                !ValidateEnvelope()) return MemoryCaptureResult.InvalidRequest;
            MemoryCaptureRoute route = null;
            foreach (var candidate in content.Routes) if (candidate.Id == routeId) { route=candidate; break; }
            if (route == null) return MemoryCaptureResult.UnknownRoute;
            foreach (var entry in entries)
                if (entry.CardId == content.Id) { memory=entry; return MemoryCaptureResult.AlreadyOwned; }
            foreach (var entry in entries)
                if (entry.SceneOccurrenceId == sceneOccurrenceId) return MemoryCaptureResult.SceneAlreadyCaptured;
            memory = new CapturedMemory(content.Id, route.Id, sceneOccurrenceId, completionEvidenceId, route.Imprint);
            entries.Add(memory);
            return MemoryCaptureResult.Captured;
        }
        internal static bool Valid(string id) => !string.IsNullOrWhiteSpace(id) && id == id.Trim();
    }
}
''')

rel='Assets/_UDT3/Scripts/State/RunState.cs'
s=(root/rel).read_text(encoding='utf-8-sig')
s=s.replace('public const int CurrentSaveVersion = 17;', 'public const int CurrentSaveVersion = 18;\n        [SerializeField] private UDT3.Runtime.RunMemoryCollection memoryCards;\n        public UDT3.Runtime.RunMemoryCollection MemoryCards => memoryCards;\n        internal bool ValidateMemoryCardEnvelope() => memoryCards != null && memoryCards.ValidateEnvelope();')
s=s.replace('(saveVersion == CurrentSaveVersion && entry.Receipt.AdditionalStatReceipts == null)', '(saveVersion >= 17 && entry.Receipt.AdditionalStatReceipts == null)')
s=s.replace('(saveVersion < CurrentSaveVersion ? lifeProgress.Settlement.HasXpGrantPayload :', '(saveVersion < 17 ? lifeProgress.Settlement.HasXpGrantPayload :')
s=s.replace('if (saveVersion < 3 || saveVersion > CurrentSaveVersion) return false;', '''if (saveVersion < 3 || saveVersion > CurrentSaveVersion) return false;
            // A pre-card save cannot assert historical ownership, even if it contains an injected new field.
            if (saveVersion < 18 && memoryCards != null &&
                (!memoryCards.ValidateEnvelope() || memoryCards.Entries.Count != 0)) return false;
            if (saveVersion == 18 && !ValidateMemoryCardEnvelope()) return false;''')
s=s.replace('(saveVersion == 14 || saveVersion == 15 || saveVersion == 16 || saveVersion == CurrentSaveVersion)', '(saveVersion >= 14 && saveVersion <= CurrentSaveVersion)')
s=s.replace('if (saveVersion == 15 || saveVersion == 16)', '''if (saveVersion == 17)
            {
                // Save17 already owns its full multi-stat receipts. Do not run the old scalar-XP upgrade again.
                if (!ValidateCoreHistoryEnvelope() || (VisitPrelude != null && !VisitPrelude.Validate(this)) ||
                    !ValidateVisitAbsences() || !ValidateLifePolicyEnvelope(false) || (hasLifeProgress &&
                    (!lifeProgress.IsActivityHistoryValid() || !lifeProgress.IsPreviousPlanValid())) ||
                    routineDialogue == null || !routineDialogue.ValidateEnvelope(LifeProgress, lifeCoreVisitActive, memoryState)) return false;
                memoryCards = new UDT3.Runtime.RunMemoryCollection();
                saveVersion = CurrentSaveVersion;
                return true;
            }
            if (saveVersion == 15 || saveVersion == 16)''')
s=s.replace('saveVersion = CurrentSaveVersion;\n            return true;', 'memoryCards = new UDT3.Runtime.RunMemoryCollection();\n            saveVersion = CurrentSaveVersion;\n            return true;')
s=s.replace('memoryState = MemoryState.CreateEmpty(),', 'memoryState = MemoryState.CreateEmpty(),\n                memoryCards = new UDT3.Runtime.RunMemoryCollection(),')
write(rel,s)

rel='Assets/_UDT3/Scripts/Runtime/RunStateJsonSerializer.cs'
s=(root/rel).read_text(encoding='utf-8-sig')
needle='            json =\n                JsonUtility.ToJson('
assert needle in s
s=s.replace(needle, '''            if (runState.SaveVersion >= 18 && !runState.ValidateMemoryCardEnvelope())
            {
                Debug.LogError("[UDT3] RunState JSON Serialize 실패 | 기억 카드 저장 이력이 유효하지 않습니다.");
                return false;
            }

'''+needle)
write(rel,s)

# These are schema integration expectations, not edits to historical source JSON/old-version fixtures.
for p in (root/'Assets/_UDT3/Scripts/Editor').glob('*.cs'):
    s=p.read_text(encoding='utf-8-sig')
    changed=re.sub(r'RunState\.CurrentSaveVersion\s*==\s*17', 'RunState.CurrentSaveVersion == 18', s)
    changed=changed.replace('migrated.SaveVersion == 17','migrated.SaveVersion == RunState.CurrentSaveVersion')
    if changed!=s:
        changed=changed.replace('SaveVersion:17','SaveVersion:18').replace('SaveVersion17 schema','SaveVersion18 schema')
        write(str(p.relative_to(root)).replace('\\','/'),changed)

(task/'CHANGED-FILES.json').write_text(json.dumps([str(p.relative_to(task/'before')).replace('\\','/') for p in (task/'before').rglob('*') if p.is_file()],indent=2),encoding='utf-8')
print('Prepared memory-card persistence and explicit Save18 integration.')
