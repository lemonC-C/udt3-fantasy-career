from pathlib import Path
CL=Path('D:/Temp/UDT3TrustQuestAudit_20261020');OUT=Path('N:/개인/0게임개발/UDT3/output/affinity_popup_fix_v19_20261021')
s=(CL/'Assets/_UDT3/Scripts/Editor/MultiTrustQuestVisualControl.cs').read_text(encoding='utf-8-sig').replace('MultiTrustQuestVisualControl','GeometryVisualControl').replace('UDT3-MultiTrustQuestVisual-20261021-','UDT3-GeometryVisual-20261021-').replace('MultiTrustQuestVisual20261021_','AffinityGeometry20261021_')
s=s.replace('static string Product => "AffinityGeometry20261021_" + Argument("-multiQuestFixture", "shared");','static string Product => "AffinityGeometry20261021";')
start=s.index('            Need(run.RelationStates.GetOrCreate("NPC_COACHMAN")');end=s.index('            var tags=new[]',start);s=s[:start]+s[end:]
s=s.replace('scope="Explicit Current profile, Gold200, named NPC affinities, actual initial quest item pickups/completions, guide-complete tags. No activity executed and no natural upbringing claim."','scope="Explicit pre-Play Current/Gold200 home fixture with completed guide tags only. Native geometry offsets and raw RectTransform edits are the only live fixture mutations; no growth, quest, combat, RNG or save progression is injected."')
s=s.replace('if (gameView != null) gameView.Repaint();','if (gameView != null) gameView.Repaint();\n                ObserveGeometryReload();',1)
needle='                case "status": Complete(true, "Status captured."); break;'
s=s.replace(needle,needle+'''
                case "offset-fixture":
                    Need(EditorApplication.isPlaying,"Geometry fixture requires actual Play.");
                    var node=UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).FirstOrDefault(n=>n.label!=null&&n.label.text.Contains("1225")&&n.initialized&&n.gameObject.activeInHierarchy);
                    Need(node!=null,"Visible existing date control missing.");
                    SessionState.SetString(Prefix+"GeometryEntity",node.GetEntityId().ToString());
                    node.positionOffset=new Vector2(7,-3);node.sizeOffset=new Vector2(4,2);
                    var rect=node.GetComponent<RectTransform>();rect.anchoredPosition=node.generatedPosition+new Vector2(3,-2);rect.sizeDelta=node.generatedSize+new Vector2(2,1);node.initialized=false;
                    BeginPhase("geometry-ready");break;
                case "reload-geometry":
                    Need(EditorApplication.isPlaying,"Reload requires actual Play.");
                    Atomic(Path.Combine(Folder,"geometry_before.json"),JsonUtility.ToJson(CaptureGeometry(),true));
                    SessionState.SetBool(Prefix+"GeometryReloadRequested",true);SessionState.SetBool(Prefix+"GeometryReloadVerified",false);
                    SessionState.SetString(Prefix+"GeometryEditorTime",EditorApplication.timeSinceStartup.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
                    EditorUtility.RequestScriptReload();break;
''',1)
needle='            if (phase == "restarting") return;'
s=s.replace(needle,needle+'''
            if(phase=="geometry-ready"){
                if(EditorApplication.timeSinceStartup-phaseSince<.4)return;
                var geometry=CaptureGeometry();Need(geometry.initialized,"Existing control layout did not apply.");
                Atomic(Path.Combine(Folder,"offset_fixture.json"),JsonUtility.ToJson(geometry,true));Complete(true,"Explicit (7,-3)/(4,2) and raw (3,-2)/(2,1) geometry applied to an existing date control.");return;
            }
''',1)
marker='        static void Dispatch()'
observer='''        [Serializable] public sealed class GeometrySnapshot
        {
            public string utc,entityId,path,key,runJson;public Vector2 positionOffset,sizeOffset,authoredPositionOffset,authoredSizeOffset,anchoredPosition,sizeDelta,generatedPosition,generatedSize;public bool initialized,active,saveBlocked;public int activeSameNameSiblingGroups;public List<string> errors=new List<string>();
        }
        [Serializable] public sealed class GeometryComparison {public string status,scope="Actual native control, inspector-equivalent explicit offsets and raw RectTransform fixture, actual RequestScriptReload. No game-state mutation.";public bool sameEntity,sameAnchoredPosition,sameSize,sameExplicitOffsets,sameAuthoredOffsets,runStateEqual,sameGeneratedGeometry,oneActiveGroup;public GeometrySnapshot before,after;}
        static GeometrySnapshot CaptureGeometry()
        {
            string identity=SessionState.GetString(Prefix+"GeometryEntity","");var node=UnityEngine.Object.FindObjectsByType<SceneUiControl>(FindObjectsInactive.Include,FindObjectsSortMode.None).FirstOrDefault(n=>n.GetEntityId().ToString()==identity);Need(node!=null,"Geometry control was replaced or lost.");var r=node.GetComponent<RectTransform>();
            var result=new GeometrySnapshot{utc=DateTime.UtcNow.ToString("o"),entityId=identity,path=Hierarchy(node.transform),key=node.key,positionOffset=node.positionOffset,sizeOffset=node.sizeOffset,authoredPositionOffset=node.authoredPositionOffset,authoredSizeOffset=node.authoredSizeOffset,anchoredPosition=r.anchoredPosition,sizeDelta=r.sizeDelta,generatedPosition=node.generatedPosition,generatedSize=node.generatedSize,initialized=node.initialized,active=node.gameObject.activeInHierarchy,errors=new List<string>(errors)};
            Transform group=node.transform;while(group.parent!=null&&group.GetComponent<SceneUiControl>()!=null)group=group.parent;
            if(group.parent!=null)foreach(Transform child in group.parent)if(child.name==group.name&&child.gameObject.activeInHierarchy)result.activeSameNameSiblingGroups++;
            var ui=UnityEngine.Object.FindObjectsByType<HalfMonthPlanPlayTest>(FindObjectsInactive.Exclude,FindObjectsSortMode.None).FirstOrDefault(x=>x.LifeRunState!=null);result.saveBlocked=ui?.IsSaveBlocked??true;if(ui!=null&&RunStateJsonSerializer.TrySerialize(ui.LifeRunState,out var json,true))result.runJson=json;
            return result;
        }
        static bool Same(Vector2 a,Vector2 b)=>(a-b).sqrMagnitude<.000001f;
        static void ObserveGeometryReload()
        {
            if(!SessionState.GetBool(Prefix+"GeometryReloadRequested",false)||SessionState.GetBool(Prefix+"GeometryReloadVerified",false)||!EditorApplication.isPlaying)return;
            double requested=double.Parse(SessionState.GetString(Prefix+"GeometryEditorTime","0"),System.Globalization.CultureInfo.InvariantCulture);if(EditorApplication.timeSinceStartup-requested<4)return;
            var before=JsonUtility.FromJson<GeometrySnapshot>(File.ReadAllText(Path.Combine(Folder,"geometry_before.json")));var after=CaptureGeometry();
            var c=new GeometryComparison{before=before,after=after,sameEntity=before.entityId==after.entityId,sameAnchoredPosition=Same(before.anchoredPosition,after.anchoredPosition),sameSize=Same(before.sizeDelta,after.sizeDelta),sameExplicitOffsets=Same(before.positionOffset,after.positionOffset)&&Same(before.sizeOffset,after.sizeOffset),sameAuthoredOffsets=Same(before.authoredPositionOffset,after.authoredPositionOffset)&&Same(before.authoredSizeOffset,after.authoredSizeOffset),runStateEqual=before.runJson==after.runJson,sameGeneratedGeometry=Same(before.generatedPosition,after.generatedPosition)&&Same(before.generatedSize,after.generatedSize),oneActiveGroup=before.activeSameNameSiblingGroups==1&&after.activeSameNameSiblingGroups==1};
            bool pass=c.sameEntity&&c.sameAnchoredPosition&&c.sameSize&&c.sameExplicitOffsets&&c.sameAuthoredOffsets&&c.runStateEqual&&c.sameGeneratedGeometry&&c.oneActiveGroup&&after.active&&after.initialized&&!after.saveBlocked&&after.errors.Count==0;c.status=pass?"PASS":"FAIL";Atomic(Path.Combine(Folder,"geometry_comparison.json"),JsonUtility.ToJson(c,true));SessionState.SetBool(Prefix+"GeometryReloadVerified",true);pending=JsonUtility.FromJson<Command>(SessionState.GetString(Prefix+"Pending",""));if(pending!=null)Complete(pass,"Actual nonzero geometry reload comparison: "+c.status);
        }

'''
assert marker in s;s=s.replace(marker,observer+marker,1)
p=CL/'Assets/_UDT3/Scripts/Editor/GeometryVisualControl.cs';assert not p.exists();p.write_bytes(s.encode('utf-8'));(OUT/'testing/GeometryVisualControl.cs.txt').write_bytes(s.encode('utf-8'))
client=(OUT/'testing/visual_command.py').read_text(encoding='utf-8').replace('UDT3-AffinityToastVisual-20261021-','UDT3-GeometryVisual-20261021-').replace('validation/native_ui','validation/geometry_ui');(OUT/'testing/geometry_command.py').write_text(client,encoding='utf-8')
print('Prepared final isolated native geometry fixture.')
