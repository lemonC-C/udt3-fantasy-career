from pathlib import Path
import hashlib,json
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');C=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
paths=['Assets/_UDT3/Scripts/ExplorationPreview/ExplorationPreviewMap.cs','Assets/_UDT3/Scripts/ExplorationPreview/ExplorationTilemapPreview.cs']
for rel in paths:
 target=C/rel;old=R/'baseline/clone'/Path(rel).name;old.parent.mkdir(parents=True,exist_ok=True);old.write_bytes(target.read_bytes());target.write_bytes((P/rel).read_bytes())
hashes={str(p.relative_to(P)):hashlib.sha256(p.read_bytes()).hexdigest() for folder in ('Assets','ProjectSettings','Packages') for p in (P/folder).rglob('*') if p.is_file()}
(R/'preservation_before.json').write_text(json.dumps(hashes),encoding='utf-8')
settings=C/'ProjectSettings/ProjectSettings.asset';raw=settings.read_bytes();assert b'  companyName: DefaultCompany' in raw and b'  productName: UDT3' in raw
settings.write_bytes(raw.replace(b'  companyName: DefaultCompany',b'  companyName: UDT3_AutomatedAudit',1).replace(b'  productName: UDT3',b'  productName: ExplorationLayoutV3120261022',1))
src=(R.parent/'exploration_tilemap_v30_20261022/ExplorationTilemapV30Audit.cs.txt').read_text(encoding='utf-8')
src=src.replace('ExplorationTilemapV30Audit','ExplorationLayoutV31Audit').replace('exploration_tilemap_v30_20261022','exploration_layout_v31_20261022').replace('ExplorationTilemapV3020261022','ExplorationLayoutV3120261022')
src=src.replace('public int assertions,maps,links;','public int assertions,maps,links;')
src=src.replace('static int assertions;','static int assertions,links;')
src=src.replace('Check(visited.Contains(new Vector2Int(x,y)),"Exit unreachable "+id+direction);','Check(visited.Contains(new Vector2Int(x,y)),"Exit unreachable "+id+direction);\n+ if(ExplorationPreviewMap.IsWalkable(id,x,y))Check(visited.Contains(new Vector2Int(x,y)),"Isolated walking cell "+id);'.replace('\n+','\n'))
src=src.replace('Check(ExplorationPreviewMap.TryExit(n,','links++;Check(ExplorationPreviewMap.TryExit(n,')
src=src.replace('Movement();Joystick();','GoldenLayout();Movement();Joystick();view.ToggleWorldMap();Check(view.IsWorldMapOpen,"Overview opens");var at=view.Position;view.MoveForReview(Vector2.right,.1f);Check(view.Position==at,"Map must pause movement");view.ToggleWorldMap();Check(!view.IsWorldMapOpen,"Overview closes");')
src=src.replace('Place(PreviewMapId.EastPasture,new Vector2(20.5f,12.5f));\n+ try'.replace('\n+','\n'),'Place(PreviewMapId.EastPasture,new Vector2(20.5f,12.5f));view.ToggleWorldMap();\n+ try'.replace('\n+','\n'))
src=src.replace('eastern_pasture_preview.png','world_layout_preview.png')
src=src.replace('r.assertions=assertions;','r.assertions=assertions;r.links=links;')
extra='''
static void GoldenLayout(){
var points=new[]{new Vector2Int(0,4),new Vector2Int(0,3),new Vector2Int(0,2),new Vector2Int(0,1),
new Vector2Int(-3,0),new Vector2Int(-2,0),new Vector2Int(-1,0),new Vector2Int(0,0),new Vector2Int(1,0),new Vector2Int(2,0),new Vector2Int(3,0),
new Vector2Int(-2,-1),new Vector2Int(-1,-1),new Vector2Int(0,-1),new Vector2Int(1,-1),new Vector2Int(2,-1),
new Vector2Int(-2,-2),new Vector2Int(-1,-2),new Vector2Int(0,-2),new Vector2Int(1,-2),new Vector2Int(2,-2),
new Vector2Int(-1,-3),new Vector2Int(0,-3),new Vector2Int(1,-3),new Vector2Int(-1,-4),new Vector2Int(0,-4),new Vector2Int(1,-4)};
var labels=new[]{"빛의 하늘길","죽음길","골고다","저녁 별길","갈라진 바다","광야","초장","마을","초장","숲길","호수","숲길","초장","초장","초장","숲길","숲길","숲길","숲길","숲길","숲길","숲길","성벽","숲길","숲길","성 광장","숲길"};
Check(ExplorationPreviewMap.Definitions.Count==27&&links==76,"27 nodes and38 reciprocal edges");
for(int i=0;i<points.Length;i++){Check(ExplorationPreviewMap.TryMapAt(points[i].x,points[i].y,out var id),"Missing screenshot cell");var d=ExplorationPreviewMap.Definition(id);Check(d.Name==labels[i],"Image label mismatch "+points[i]);}
Check(ExplorationPreviewMap.Definition(PreviewMapId.SouthwestPassage).Difficulty=="중간","Southwest replaces connector with medium pasture");
Check(ExplorationPreviewMap.TryMapAt(0,-2,out var unknown)&&string.IsNullOrEmpty(ExplorationPreviewMap.Definition(unknown).Difficulty),"Unspecified forest difficulty must stay blank");
for(int y=-4;y<=4;y++)for(int x=-3;x<=3;x++)if(Array.IndexOf(points,new Vector2Int(x,y))<0)Check(!ExplorationPreviewMap.TryMapAt(x,y,out _),"Blank cell became a map");
Check((int)PreviewMapId.Village==0&&(int)PreviewMapId.EastPasture==1&&(int)PreviewMapId.WestPasture==2&&(int)PreviewMapId.SouthPasture==3&&(int)PreviewMapId.SouthwestPassage==4,"Existing enum values changed");
}
'''
src=src.replace('public static void Execute(){',extra+'\npublic static void Execute(){')
(R/'ExplorationLayoutV31Audit.cs.txt').write_text(src,encoding='utf-8')
(C/'Assets/_UDT3/Scripts/Editor/ExplorationLayoutV31Audit.cs').write_text(src,encoding='utf-8')
print('Prepared v31 isolated clone and screenshot-derived golden layout')
