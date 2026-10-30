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
data=old.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: DenseFieldsV4120261022',1);atomic(settings,data)
audit=(R.parent/'village_finish_v40_20261022/VillageFinishV40Audit.cs.txt').read_text('utf-8').replace('VillageFinishV40','DenseFieldsV41').replace('VillageFinishV4020261022','DenseFieldsV4120261022').replace('village_finish_v40_20261022','dense_fields_v41_20261022')
audit=audit.replace('                DetachedPreviewRegression();','                DenseRegression();\n                DetachedPreviewRegression();',1)
addition='''        [Serializable] sealed class DensityRow { public string field;public int oldFloor,newFloor,dirtTiles,oldTrees,newTrees; }
        [Serializable] sealed class DensityEvidence { public bool legacyAllCellsMatch=true,allNewFloorsConnected=true,saveRoundtrips=true;public List<DensityRow> fields=new List<DensityRow>(); }
        static void DenseRegression()
        {
            var evidence=new DensityEvidence();var owner=new GameObject("@owned/v41-density");owner.SetActive(false);
            try
            {
                var view=owner.AddComponent<ExplorationTilemapPreview>();view.InitializePreview();
                foreach(var def in ExplorationPreviewMap.Definitions)
                {
                    bool legacy=true;int oldCount=0,newCount=0,dirt=0;
                    for(int y=0;y<24;y++)for(int x=0;x<40;x++)
                    {
                        legacy &= LegacyMapV40.IsWalkable(def.Id,x,y)==ExplorationPreviewMap.IsWalkable(def.Id,x,y,1)
                            && LegacyMapV40.IsPath(def.Id,x,y)==ExplorationPreviewMap.IsPath(def.Id,x,y,1);
                        if(ExplorationPreviewMap.IsWalkable(def.Id,x,y,1))oldCount++;
                        if(ExplorationPreviewMap.IsWalkable(def.Id,x,y,2))newCount++;
                        if(ExplorationPreviewMap.IsPath(def.Id,x,y,2))dirt++;
                    }
                    Check(legacy,"Every legacy tile/path preserved: "+def.Id);
                    var reached=new HashSet<Vector2Int>();var queue=new Queue<Vector2Int>();var center=new Vector2Int(20,12);reached.Add(center);queue.Enqueue(center);
                    while(queue.Count>0){var p=queue.Dequeue();foreach(var d in Cardinal){var n=p+d;if(ExplorationPreviewMap.IsWalkable(def.Id,n.x,n.y,2)&&reached.Add(n))queue.Enqueue(n);}}
                    Check(reached.Count==newCount,"All new floor and gates connect: "+def.Id);
                    if(!ExplorationPreviewMap.IsDenseField(def.Id)){Check(newCount==oldCount,"Non vegetation field terrain retained.");continue;}
                    Check(newCount<oldCount*.75f && dirt<newCount,"Dense vegetation reduces open area and keeps grass interruptions: "+def.Id);
                    typeof(ExplorationTilemapPreview).GetProperty("CurrentLayoutVersion").SetValue(view,1);Load(view,def.Id,new Vector2(20.5f,12.5f));
                    int oldTrees=0;foreach(var a in view.GetComponentsInChildren<SpriteRenderer>())if(a.name=="나무 · 통과 불가"&&a.gameObject.activeInHierarchy==owner.activeInHierarchy)oldTrees++;
                    typeof(ExplorationTilemapPreview).GetProperty("CurrentLayoutVersion").SetValue(view,2);Load(view,def.Id,new Vector2(20.5f,12.5f));
                    int trees=0;foreach(var a in view.GetComponentsInChildren<SpriteRenderer>())if(a.name=="군락 나무 · 통과 불가"&&CurrentChild(view,a.transform))trees++;
                    Check(trees>oldTrees,"More visible canopy anchors: "+def.Id);
                    evidence.fields.Add(new DensityRow{field=def.Id.ToString(),oldFloor=oldCount,newFloor=newCount,dirtTiles=dirt,oldTrees=oldTrees,newTrees=trees});
                }
                foreach(var id in new[]{PreviewMapId.EastPasture,PreviewMapId.EastForestEasy})
                {
                    typeof(ExplorationTilemapPreview).GetProperty("CurrentLayoutVersion").SetValue(view,1);
                    CaptureDetached(view,id,5.5f,"legacy_"+id+".png","DECLARED legacy terrain comparison, fixed tile20,12, same zoom5.5");
                    typeof(ExplorationTilemapPreview).GetProperty("CurrentLayoutVersion").SetValue(view,2);
                    CaptureDetached(view,id,5.5f,"dense_"+id+".png","DECLARED new dense terrain comparison, fixed tile20,12, same zoom5.5");
                }
                Check(fixtureRun.ExplorationProgress.ManualMap.LayoutVersion==2,"Fresh outing uses layout2.");
                var newRun=Copy(fixtureRun);Check(newRun.ExplorationProgress.ManualMap.LayoutVersion==2,"Layout2 JSON roundtrip.");
                var oldRun=Copy(fixtureRun);var oldMap=oldRun.ExplorationProgress.ManualMap;Field(oldMap,"layoutVersion",1);
                Vector2Int oldOnly=Vector2Int.zero;bool found=false;
                for(int y=2;y<22&&!found;y++)for(int x=2;x<38&&!found;x++)if(ExplorationPreviewMap.IsWalkable(PreviewMapId.EastPasture,x,y,1)&&!ExplorationPreviewMap.IsWalkable(PreviewMapId.EastPasture,x,y,2)){oldOnly=new Vector2Int(x,y);found=true;}
                Check(found,"Legacy-only position exists for resume test.");Field(oldMap,"tileX",oldOnly.x);Field(oldMap,"tileY",oldOnly.y);
                Field(oldMap,"surveyedCells",new List<string>{ExplorationMapState.CellKey((int)PreviewMapId.EastPasture,oldOnly.x,oldOnly.y)});
                var resumed=Copy(oldRun);Check(resumed.ExplorationProgress.ManualMap.LayoutVersion==1&&resumed.ExplorationProgress.ManualMap.TileX==oldOnly.x,"Legacy surveyed position remains valid without relocation.");
                var embeddedOwner=new GameObject("@owned/v41-version-render");embeddedOwner.SetActive(false);
                try
                {
                    var embedded=embeddedOwner.AddComponent<ExplorationTilemapPreview>();embedded.InitializeEmbedded(null);
                    embedded.SetEmbeddedPose(PreviewMapId.EastPasture,oldOnly.x,oldOnly.y,1);Check(embedded.CurrentLayoutVersion==1&&embedded.CanOccupy((Vector2)oldOnly+Vector2.one*.5f),"Legacy renderer honors saved version.");
                    embedded.SetEmbeddedPose(PreviewMapId.EastPasture,20,12,2);Check(embedded.CurrentLayoutVersion==2&&!embedded.CanOccupy((Vector2)oldOnly+Vector2.one*.5f),"Switching same field rebuilds versioned collision.");
                }
                finally{UnityEngine.Object.DestroyImmediate(embeddedOwner);}
                Field(oldMap,"layoutVersion",3);Check(!RunStateJsonSerializer.TrySerialize(oldRun,out _),"Unsupported layout rejected.");
                File.WriteAllText(Path.Combine(Folder,"density_contract.json"),JsonUtility.ToJson(evidence,true));
            }
            finally{UnityEngine.Object.DestroyImmediate(owner);}
        }

'''
# Public state property is named ManualMap in the shared source; keep this fixture read-only between declarations.
audit=audit.replace('        static void DetachedPreviewRegression()',addition+'        static void DetachedPreviewRegression()',1)
audit=audit.replace('.ManualMap','.MapState').replace('a.gameObject.activeInHierarchy==owner.activeInHierarchy','CurrentChild(view,a.transform)')
atomic(R/'DenseFieldsV41Audit.cs.txt',audit.encode('utf-8'))
legacy=(R/'baseline/source/Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewMap.cs').read_text('utf-8');start=legacy.index('    public static class ExplorationPreviewMap');legacy='using System;\nusing System.Collections.Generic;\nusing UnityEngine;\nnamespace UDT3.ExplorationPreview\n{\n'+legacy[start:];legacy=legacy.replace('public static class ExplorationPreviewMap','internal static class LegacyMapV40');atomic(R/'LegacyMapV40.cs.txt',legacy.encode('utf-8'))
for name in ('DenseFieldsV41Audit','LegacyMapV40'):
 dst=C/('Assets/_UDT3/Scripts/Editor/'+name+'.cs');assert not dst.exists();shutil.copy2(R/(name+'.cs.txt'),dst)
assert settings.read_bytes()==data
print('Owned clone synced; QA product verified; source-only audit staged. Ready to launch.')
