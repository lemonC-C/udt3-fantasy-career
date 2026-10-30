from pathlib import Path
import json,hashlib,subprocess,uuid
from datetime import datetime,timezone
r=Path(__file__).parent; s=Path('D:/unity/project/UDT3/UDT3'); c=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def sha(b):return hashlib.sha256(b).hexdigest()
def put(path,j):
 p=r/path;p.parent.mkdir(parents=True,exist_ok=True)
 if path=='baseline/manifest.json' and p.exists():
  assert json.loads(p.read_text(encoding='utf-8'))['sourceFiles']==j['sourceFiles'];return
 assert not p.exists(),str(p);p.write_text(json.dumps(j,ensure_ascii=False,indent=2),encoding='utf-8')
def backup(p,relative):
 b=p.read_bytes();q=r/'baseline'/relative;q.parent.mkdir(parents=True,exist_ok=True)
 if q.exists():assert q.read_bytes()==b
 else:q.write_bytes(b)
 return {'path':str(p),'copy':str(q),'sha256':sha(b)}
query='''@(Get-CimInstance Win32_Process -Filter "Name='Unity.exe'" | Where-Object {$_.CommandLine -like '*D:/Temp/UDT3TrustQuestAudit_20261020*' -or $_.CommandLine -like '*D:\\Temp\\UDT3TrustQuestAudit_20261020*'}).Count'''
assert int(subprocess.check_output(['powershell','-NoProfile','-Command',query],text=True).strip())==0
prior=json.loads((r.parent/'baruch_revisit_v23_20261021/validation/source_sync_manifest_final.json').read_text(encoding='utf-8'));rows=[]
for old in prior['sourceRows']:
 p=s/old['path'];b=p.read_bytes();assert sha(b)==old['productionSha256'],str(p);rows.append({'path':old['path'],'sha256':sha(b)})
base=json.loads((r.parent/'baruch_revisit_v23_20261021/baseline/preservation_manifest.json').read_text(encoding='utf-8'))
settings=[backup(c/x['path'],'clone/'+x['path']) for x in base['settings']]
docs=[backup(Path('N:/개인/0게임개발/UDT3')/n,'handoff/'+n) for n in ['HANDOFF_20261021.md','PROJECT_CONTEXT.md','NEW_CHAT_START_20261021.txt']]
paths=['Assets/_UDT3/Scripts/Runtime/RoutineDialogueAutoSelector.cs','Assets/_UDT3/Scripts/State/RoutineDialogueState.cs','Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.RoutineDialogue.cs']
scripts=[backup(s/p,'production/'+p) for p in paths]
instructions=[]
for parent in {s,*s.parents,Path.cwd(),*Path.cwd().parents}:
 p=parent/'AGENTS.md'
 if p.is_file():instructions.append({'path':str(p),'text':p.read_text(encoding='utf-8-sig')})
put('baseline/manifest.json',{'utc':datetime.now(timezone.utc).isoformat(),'sourceFiles':rows,'settings':settings,'docs':docs,'scripts':scripts,'instructions':instructions,'userSaveAccess':False,'originalEditorControlled':False,'ownedUnityCount':0,'operator':'root; previous delegated operator completed'})
scope=json.loads((r/'scope_catalog.json').read_text(encoding='utf-8'));entries=scope['entries']
sourceMap=json.loads((s/'Tools/NpcDialogueSourceRelease_20261003/장면별_연결표.json').read_text(encoding='utf-8-sig'))
adopted={e['id']:e for e in json.loads((s/'Tools/NPC13-STAGE0-STABLE-ID-ADDENDUM.json').read_text(encoding='utf-8-sig'))['entries']}
for e in entries:
 e['sourceLabel']=adopted[e['sceneId']]['sourceLabel']
 matches=[x for x in sourceMap['scenes'] if x['sourceLabel']==e['sourceLabel']]
 assert matches and any(x['contentStatus']=='RESTORED_APPROVED_SOURCE' for x in matches),e['sourceLabel']
 e['approvedSourceStatus']='RESTORED_APPROVED_SOURCE'
 e['adoptedIdCount']=len(e['ids'])
put('source_approval_review.json',{'entries':entries,'idsAllPreviouslyAdopted':True,'externalWeatherSceneExcluded':'HUNTER_STAGE0_ROUTINE_A','originalManuscriptChanged':False})
entrylines=[]
for e in entries:
 entrylines.append('            new Entry("'+e['sceneId']+'", "'+e['resource']+'", "'+e['npcId']+'", "'+e['activityId']+'", "'+e['requiredCompletedSceneId']+'", '+str(e['ordinal'])+'),')
code='''using System;
using System.Collections.Generic;

namespace UDT3.Core
{
    /// <summary>Explicit approved Stage0 visit vignettes; no weather, quest or attendance facts are inferred.</summary>
    public static class RoutineDialogueProductionCatalog
    {
        public const string LegacyScene = "DLG_SCRIBE_STAGE0_ROUTINE_A";
        public sealed class Entry
        {
            public string SceneId { get; }
            public string Resource { get; }
            public string NpcId { get; }
            public string ActivityId { get; }
            public string FirstSceneId { get; }
            public int VisitOrdinal { get; }
            internal Entry(string scene, string resource, string npc, string activity, string first, int ordinal)
            { SceneId=scene; Resource=resource; NpcId=npc; ActivityId=activity; FirstSceneId=first; VisitOrdinal=ordinal; }
        }
        private static readonly Entry[] entries = {
ENTRIES
        };
        public static IReadOnlyList<Entry> Entries { get; } = Array.AsReadOnly(entries);
        public static bool ContainsScene(string scene, int version)
        {
            if (version != 1) return false;
            foreach (var entry in entries) if (entry.SceneId == scene) return true;
            return false;
        }
        public static bool IsApproved(RoutineDialogueDefinition definition)
        {
            if (definition == null || definition.SchemaVersion != 1 || definition.ContentVersion != 1 ||
                definition.RequiredStage != 0 || definition.SupportsStage(1) || !definition.Repeatable ||
                definition.OrdinaryRevisit || !definition.RequiresExplicitSituation ||
                definition.RequiresKnownFirstGeneralConversation || definition.RequiresActualPlayerName ||
                !string.IsNullOrEmpty(definition.CompletionGlobalTagId) ||
                !string.IsNullOrEmpty(definition.RequiredPriorChoiceId) || !string.IsNullOrEmpty(definition.RequiredPriorOpeningMode)) return false;
            foreach (var entry in entries)
            {
                if (entry.SceneId != definition.SceneId) continue;
                if (entry.NpcId != definition.NpcId || entry.ActivityId != definition.ActivityId ||
                    entry.FirstSceneId != definition.RequiredCompletedSceneId || entry.VisitOrdinal != definition.RequiredVisitOrdinal ||
                    definition.ChoiceFree != (entry.VisitOrdinal == 2) || definition.AvoidImmediateRepeat != (entry.VisitOrdinal == 2)) return false;
                definition.Validate();
                return true;
            }
            return false;
        }
    }
}
'''.replace('ENTRIES','\n'.join(entrylines))
p=s/'Assets/_UDT3/Scripts/Core/RoutineDialogueProductionCatalog.cs';assert not p.exists();p.write_text(code,encoding='utf-8');p.with_suffix('.cs.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
p=s/paths[0];text=p.read_text(encoding='utf-8-sig');a=text.index('        // Deliberate one-scene promotion.');b=text.index('        /// <summary>\n        /// Selects',a)
text=text[:a]+'''        // Explicit production catalog only; never promotes a test directory wholesale.
        internal static bool IsApprovedProductionRevisit(RoutineDialogueDefinition definition) =>
            RoutineDialogueProductionCatalog.IsApproved(definition);

'''+text[b:]
text=text.replace('                facts.NpcId != "NPC_SCRIBE" || facts.ActivityId != "ACT_VISIT_SCRIBE" ||\n','')
text=text.replace('''                selected = candidate; situation = context;
''','''                if (selected == null || string.CompareOrdinal(candidate.SceneId, selected.SceneId) < 0)
                { selected = candidate; situation = context; }
''',1)
p.write_text(text,encoding='utf-8')
p=s/paths[1];text=p.read_text(encoding='utf-8-sig');text=text.replace('using UnityEngine;','using UnityEngine;\nusing UDT3.Core;',1)
text=text.replace('// 1 is reserved for the single approved production revisit; unknown values fail closed.','// 1 retains the v23 Baruch-only contract; 2 is the explicit v24 catalog. Unknown values fail closed.')
text=text.replace('selectionSource == 1 && !explicitlySelectedForTest','(selectionSource == 1 || selectionSource == 2) && !explicitlySelectedForTest')
text=text.replace('scene != "DLG_SCRIBE_STAGE0_ROUTINE_A" || version != 1 || string.IsNullOrWhiteSpace(text)','!RoutineDialogueProductionCatalog.ContainsScene(scene, version) || string.IsNullOrWhiteSpace(text)')
text=text.replace('explicitlySelectedForTest = false, selectionSource = 1','explicitlySelectedForTest = false, selectionSource = scene == RoutineDialogueProductionCatalog.LegacyScene ? 1 : 2')
text=text.replace('(IsProductionRevisit && sceneId == "DLG_SCRIBE_STAGE0_ROUTINE_A" && contentVersion == 1));','''(IsProductionRevisit && selectionSource == 1 && sceneId == RoutineDialogueProductionCatalog.LegacyScene && contentVersion == 1) ||
             (IsProductionRevisit && selectionSource == 2 && sceneId != RoutineDialogueProductionCatalog.LegacyScene &&
              RoutineDialogueProductionCatalog.ContainsScene(sceneId, contentVersion)));''')
p.write_text(text,encoding='utf-8')
p=s/paths[2];text=p.read_text(encoding='utf-8-sig');a=text.index('            TextAsset productionRevisit =');b=text.index('            if(enableRoutineSituationTest)',a)
text=text[:a]+'''            foreach (var entry in RoutineDialogueProductionCatalog.Entries)
            {
                TextAsset productionRevisit = Resources.Load<TextAsset>(entry.Resource);
                if (productionRevisit == null || !RoutineDialogueAutoSelector.IsApprovedProductionRevisit(
                    RoutineDialogueDefinition.FromJson(productionRevisit.text)))
                    throw new InvalidOperationException("승인된 재방문 대화 정의를 확인하지 못했습니다: " + entry.SceneId);
                sources.Add(productionRevisit);
            }
'''+text[b:];p.write_text(text,encoding='utf-8')
put('production_change.json',{'changedExisting':paths,'added':['Assets/_UDT3/Scripts/Core/RoutineDialogueProductionCatalog.cs','Assets/_UDT3/Scripts/Core/RoutineDialogueProductionCatalog.cs.meta'],'sourceCountBefore':len(rows),'registeredScenes':len(entries),'newlyRegistered':len(entries)-1,'newStableGameIds':0,'serializedFieldsAdded':0,'saveVersion':23})
print(json.dumps({'baseline':len(rows),'settings':len(settings),'catalog':len(entries),'newConnections':len(entries)-1,'originalStoryChanged':False}))
