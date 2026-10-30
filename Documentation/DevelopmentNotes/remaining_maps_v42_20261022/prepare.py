from pathlib import Path
import shutil,json,hashlib,os
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
settings=C/'ProjectSettings/ProjectSettings.asset';old=settings.read_bytes();assert b'  companyName: DefaultCompany' in old and b'  productName: UDT3' in old
assert not (R/'baseline/clone_settings.asset').exists();atomic(R/'baseline/clone_settings.asset',old)
for folder in ('Assets','ProjectSettings','Packages'):
 for src in (P/folder).rglob('*'):
  if not src.is_file():continue
  dst=C/src.relative_to(P)
  if not dst.exists() or sha(src)!=sha(dst):dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(src,dst)
data=old.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: RemainingMapsV4220261022',1);atomic(settings,data)
audit=(R.parent/'village_finish_v40_20261022/VillageFinishV40Audit.cs.txt').read_text('utf-8').replace('VillageFinishV40','RemainingMapsV42').replace('village_finish_v40_20261022','remaining_maps_v42_20261022')
audit=audit.replace('                DetachedPreviewRegression();','                ExtendedRegression();\n                DetachedPreviewRegression();',1)
extra='''        [Serializable] sealed class FieldRow {public string field;public int layout2Floor,layout3Floor,props,largeProps;}
        [Serializable] sealed class ExtraReport {public bool legacy1Exact=true,legacy2Exact=true,vegetationLayoutUnchanged=true,allFloorsConnected=true,layoutRoundtrips=true,linearGlide=true,mannequinVerified=true;public List<FieldRow> fields=new List<FieldRow>();}
        static void ExtendedRegression()
        {
            var evidence=new ExtraReport();var owner=new GameObject("@owned/v42-extended");owner.SetActive(false);
            try
            {
                var view=owner.AddComponent<ExplorationTilemapPreview>();view.InitializePreview();
                foreach(var def in ExplorationPreviewMap.Definitions)
                {
                    bool v1=true,v2=true,retained=true;int before=0,after=0;
                    for(int y=0;y<24;y++)for(int x=0;x<40;x++)
                    {
                        v1 &= LegacyMapV40.IsWalkable(def.Id,x,y)==ExplorationPreviewMap.IsWalkable(def.Id,x,y,1)&&LegacyMapV40.IsPath(def.Id,x,y)==ExplorationPreviewMap.IsPath(def.Id,x,y,1);
                        v2 &= LegacyMapV41.IsWalkable(def.Id,x,y)==ExplorationPreviewMap.IsWalkable(def.Id,x,y,2)&&LegacyMapV41.IsPath(def.Id,x,y)==ExplorationPreviewMap.IsPath(def.Id,x,y,2);
                        if(ExplorationPreviewMap.IsWalkable(def.Id,x,y,2))before++;if(ExplorationPreviewMap.IsWalkable(def.Id,x,y,3))after++;
                        if(ExplorationPreviewMap.IsDenseField(def.Id))retained &= ExplorationPreviewMap.IsWalkable(def.Id,x,y,2)==ExplorationPreviewMap.IsWalkable(def.Id,x,y,3)&&ExplorationPreviewMap.IsPath(def.Id,x,y,2)==ExplorationPreviewMap.IsPath(def.Id,x,y,3);
                    }
                    Check(v1&&v2,"Both prior layout decisions preserved in every tile: "+def.Id);Check(retained,"Approved17 layout2 vegetation tiles unchanged: "+def.Id);
                    var visited=new HashSet<Vector2Int>();var queue=new Queue<Vector2Int>();visited.Add(new Vector2Int(20,12));queue.Enqueue(new Vector2Int(20,12));
                    while(queue.Count>0){var p=queue.Dequeue();foreach(var d in Cardinal){var n=p+d;if(ExplorationPreviewMap.IsWalkable(def.Id,n.x,n.y,3)&&visited.Add(n))queue.Enqueue(n);}}
                    Check(visited.Count==after,"Every new floor cell connects to hub: "+def.Id);
                    Load(view,def.Id,new Vector2(20.5f,12.5f));int props=0,large=0;
                    foreach(var p in view.GetComponentsInChildren<SpriteRenderer>(true))if(CurrentChild(view,p.transform)&&(p.name.Contains("통과 불가")||p.name.StartsWith("수련")||p.name.StartsWith("물가 장식"))){props++;if(p.name.StartsWith("군락 나무"))large++;}
                    if(!ExplorationPreviewMap.IsDenseField(def.Id)){Check(after<before*.75f&&props>0,"Remaining field receives narrow terrain and actual props: "+def.Id);}
                    evidence.fields.Add(new FieldRow{field=def.Id.ToString(),layout2Floor=before,layout3Floor=after,props=props,largeProps=large});
                }
                foreach(var id in new[]{PreviewMapId.Village,PreviewMapId.Wilderness,PreviewMapId.DividedSea,PreviewMapId.Lake,PreviewMapId.Wall,PreviewMapId.CastleSquare,PreviewMapId.EveningStarPath,PreviewMapId.Golgotha,PreviewMapId.DeathPath,PreviewMapId.LightSkyPath,PreviewMapId.EastForestEasy})
                    CaptureDetached(view,id,5.5f,"detailed_"+id+".png","DECLARED layout3 field at20,12,zoom5.5,white primitive mannequin; not natural arrival");
                var model=Property<Transform>(view,"mannequinRoot");
                Check(view.useWhiteMannequin&&model!=null&&model.GetComponentsInChildren<MeshRenderer>().Length==7&&model.GetComponentsInChildren<Collider>().Length==0,"Seven rounded white mannequin parts without gameplay colliders.");
                foreach(var part in model.GetComponentsInChildren<MeshRenderer>())Check(part.sharedMaterial.shader.name=="UDT3/Exploration/WhiteMannequin"&&part.sharedMaterial.shader.isSupported,"Mannequin shader supported and shared.");
                Check(Mathf.Abs(view.TileStepSeconds-.20f)<.0001f&&Mathf.Abs(view.cameraOrthographicSize-5.5f)<.0001f,"Default cadence and zoom unchanged.");
                typeof(ExplorationTilemapPreview).GetProperty("Position").SetValue(view,new Vector2(21.5f,12.5f));
                foreach(float t in new[]{.1f,.25f,.5f,.75f,.95f})
                {
                    Field(view,"visualStepFrom",new Vector2(20.5f,12.5f));Field(view,"visualStepActive",true);Field(view,"visualStepStarted",Time.unscaledTime-view.TileStepSeconds*t);
                    typeof(ExplorationTilemapPreview).GetMethod("SyncVisuals",Instance).Invoke(view,new object[]{false});
                    var shown=Property<Vector2>(view,"visualPosition");Check(Mathf.Abs(shown.x-(20.5f+t))<.0002f&&Mathf.Abs(shown.y-12.5f)<.0001f&&view.IsVisualStepInFlight,"Linear constant-speed intermediate samples without per-cell ease-out.");
                }
                Field(view,"visualStepStarted",Time.unscaledTime-view.TileStepSeconds);Check(!view.IsVisualStepInFlight,"Next command can start exactly at visual arrival.");
                foreach(int version in new[]{1,2,3})
                {
                    var copy=Copy(fixtureRun);var state=copy.ExplorationProgress.MapState;Field(state,"layoutVersion",version);
                    Vector2Int position=new Vector2Int(20,12);
                    if(version<3)for(int y=2;y<22;y++)for(int x=2;x<38;x++)if(ExplorationPreviewMap.IsWalkable(PreviewMapId.EastPasture,x,y,version)&&!ExplorationPreviewMap.IsWalkable(PreviewMapId.EastPasture,x,y,3)){position=new Vector2Int(x,y);}
                    Field(state,"tileX",position.x);Field(state,"tileY",position.y);Field(state,"surveyedCells",new List<string>{ExplorationMapState.CellKey((int)state.Field,position.x,position.y)});
                    var resumed=Copy(copy);Check(resumed.ExplorationProgress.MapState.LayoutVersion==version&&resumed.ExplorationProgress.MapState.TileX==position.x,"Versioned whole-run saved-position roundtrip: "+version);
                }
                Check(fixtureRun.ExplorationProgress.MapState.LayoutVersion==3,"New outings initialize layout3.");
                var unsupported=Copy(fixtureRun);Field(unsupported.ExplorationProgress.MapState,"layoutVersion",4);Check(!RunStateJsonSerializer.TrySerialize(unsupported,out _),"Unsupported layout4 rejected.");
                var embeddedOwner=new GameObject("@owned/v42-layout-switch");embeddedOwner.SetActive(false);
                try{var e=embeddedOwner.AddComponent<ExplorationTilemapPreview>();e.InitializeEmbedded(null);foreach(int v in new[]{1,2,3}){e.SetEmbeddedPose(PreviewMapId.Lake,20,12,v);Check(e.CurrentLayoutVersion==v&&e.CanOccupy(new Vector2(20.5f,12.5f)),"Same-field versioned renderer switch: "+v);}}
                finally{UnityEngine.Object.DestroyImmediate(embeddedOwner);}
                File.WriteAllText(Path.Combine(Folder,"extended_contract.json"),JsonUtility.ToJson(evidence,true));
            }
            finally{UnityEngine.Object.DestroyImmediate(owner);}
        }

'''
audit=audit.replace('        static void DetachedPreviewRegression()',extra+'        static void DetachedPreviewRegression()',1)
# Existing helper is a typed field accessor named Property in this source.
audit=audit.replace('Property<Transform>(view,"mannequinRoot")','(Transform)Get(view,"mannequinRoot")').replace('Property<Vector2>(view,"visualPosition")','(Vector2)Get(view,"visualPosition")')
audit=audit.replace('model.GetComponentsInChildren<MeshRenderer>()','model.GetComponentsInChildren<MeshRenderer>(true)').replace('model.GetComponentsInChildren<Collider>()','model.GetComponentsInChildren<Collider>(true)')
atomic(R/'RemainingMapsV42Audit.cs.txt',audit.encode())
legacy=(R/'baseline/source/Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewMap.cs').read_text('utf-8');start=legacy.index('    public static class ExplorationPreviewMap');legacy='using System;\nusing System.Collections.Generic;\nusing UnityEngine;\nnamespace UDT3.ExplorationPreview\n{\n'+legacy[start:];legacy=legacy.replace('public static class ExplorationPreviewMap','internal static class LegacyMapV41');atomic(R/'LegacyMapV41.cs.txt',legacy.encode())
shutil.copy2(R.parent/'dense_fields_v41_20261022/LegacyMapV40.cs.txt',R/'LegacyMapV40.cs.txt')
for name in ('RemainingMapsV42Audit','LegacyMapV41','LegacyMapV40'):
 dst=C/('Assets/_UDT3/Scripts/Editor/'+name+'.cs');assert not dst.exists();shutil.copy2(R/(name+'.cs.txt'),dst)
assert settings.read_bytes()==data
print('Owned clone prepared and identity verified; audit and two previous map snapshots staged.')
