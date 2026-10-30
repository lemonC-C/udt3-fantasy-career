from pathlib import Path
import json,shutil,hashlib,os,re
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');B=R/'baseline';B.mkdir(exist_ok=True)
def atomic(p,data):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(data);os.replace(t,p);assert p.read_bytes()==data
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert not (B/'production_before.json').exists()
snap={str(p.relative_to(P)).replace('\\','/'):sha(p) for d in ('Assets','ProjectSettings','Packages') for p in (P/d).rglob('*') if p.is_file()}
atomic(B/'production_before.json',json.dumps(snap).encode())
files=['ExplorationPreview/ExplorationPreviewMap.cs','ExplorationPreview/ExplorationTilemapPreview.cs','State/ExplorationMapState.cs','State/ExplorationProgressState.cs','Runtime/ManualExplorationSession.cs','UI/ManualExplorationMapView.cs']
def read(rel):
 p=P/'Assets/_UDT3/Scripts'/rel;b=B/'source/Assets/_UDT3/Scripts'/rel;b.parent.mkdir(parents=True,exist_ok=True);assert not b.exists();shutil.copy2(p,b);return p.read_text('utf-8')
def write(rel,s):atomic(P/'Assets/_UDT3/Scripts'/rel,s.encode('utf-8'))
rel=files[0];s=read(rel)
s=s.replace('public static bool IsWalkable(PreviewMapId id, int x, int y)\n        {','public static bool IsWalkable(PreviewMapId id, int x, int y, int layoutVersion = 2)\n        {\n            if (layoutVersion == 2 && IsDenseField(id)) return InBounds(x,y) && DenseLayout(id)[x,y];')
s=s.replace('if (IsPath(id, x, y)) return true;','if (IsPath(id, x, y, 1)) return true;',1)
s=s.replace('public static bool IsPath(PreviewMapId id, int x, int y)\n        {','public static bool IsPath(PreviewMapId id, int x, int y, int layoutVersion = 2)\n        {\n            if (layoutVersion == 2 && IsDenseField(id)) return DensePath(id,x,y);')
anchor='        private static bool IsGround(PreviewMapId id, int x, int y)'
addition='''        // Persisted layout 1 remains byte-for-byte equivalent in its tile decisions.
        // Layout 2 is used only for new outings; rendering and validation use the same version.
        private static readonly Dictionary<PreviewMapId,bool[,]> DenseLayouts = new Dictionary<PreviewMapId,bool[,]>();
        public static bool IsDenseField(PreviewMapId id)
        {
            if (!IsKnownMap(id)) return false;
            var biome=Definition(id).Biome;
            return biome==PreviewBiome.Pasture || biome==PreviewBiome.Forest;
        }
        private static bool Spine(PreviewMapId id,int x,int y)
        {
            if (!InBounds(x,y)) return false;
            if (x==20 && y==12) return true;
            foreach(PreviewExit exit in Enum.GetValues(typeof(PreviewExit)))
                if(TryExit(id,exit,out _) && InBranch(exit,x,y,0))return true;
            return false;
        }
        private static bool[,] DenseLayout(PreviewMapId id)
        {
            if(DenseLayouts.TryGetValue(id,out var cached))return cached;
            var candidates=new bool[Width,Height];
            bool forest=Definition(id).Biome==PreviewBiome.Forest;
            int phase=(int)id;
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++)
            {
                bool core=Spine(id,x,y)||IsExitCell(id,x,y,out _);
                bool shoulder=(Spine(id,x-1,y)||Spine(id,x,y-1)) && ((x/3+y/3+phase)%3!=0);
                bool room=InEllipse(x,y,20,12,forest?3:4,forest?2:3)
                    || InEllipse(x,y,7+(phase%3),16,2,2)
                    || InEllipse(x,y,30,9+(phase%2),3,2)
                    || InEllipse(x,y,16,5,2,2)
                    || InEllipse(x,y,24,18,2,2);
                candidates[x,y]=core || ((shoulder||room) && x>=2&&y>=2&&x<Width-2&&y<Height-2 && IsWalkable(id,x,y,1));
            }
            // Never publish isolated pockets: every accepted floor cell connects to the entry hub.
            var result=new bool[Width,Height];var pending=new Queue<Vector2Int>();pending.Enqueue(new Vector2Int(20,12));result[20,12]=true;
            var directions=new[]{Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
            while(pending.Count>0)
            {
                var p=pending.Dequeue();
                foreach(var d in directions){var n=p+d;if(InBounds(n.x,n.y)&&candidates[n.x,n.y]&&!result[n.x,n.y]){result[n.x,n.y]=true;pending.Enqueue(n);}}
            }
            DenseLayouts.Add(id,result);return result;
        }
        private static bool DensePath(PreviewMapId id,int x,int y)
        {
            if(!InBounds(x,y)||!DenseLayout(id)[x,y])return false;
            if(IsExitCell(id,x,y,out _))return true;
            bool trail=Spine(id,x,y) || (Spine(id,x-1,y)&&((x/4+y/4+(int)id)%3==0));
            // Worn dirt ends briefly and continues as walkable grass; it is not a blocked gap.
            bool grassBreak=((x/3+y/3+(int)id)%7==3) && Math.Abs(x-20)+Math.Abs(y-12)>2 && x>3&&y>3&&x<Width-4&&y<Height-4;
            return trail&&!grassBreak;
        }

'''
assert anchor in s;s=s.replace(anchor,addition+anchor);write(rel,s)
rel=files[2];s=read(rel).replace('layoutVersion != 1 ||','(layoutVersion != 1 && layoutVersion != 2) ||').replace('private static bool Walkable(', 'private bool Walkable(').replace('private static bool TryCell(', 'private bool TryCell(').replace('IsWalkable((PreviewMapId)field, x, y);','IsWalkable((PreviewMapId)field, x, y, layoutVersion);');write(rel,s)
rel=files[3];s=read(rel).replace('layoutVersion = 1, fieldId','layoutVersion = 2, fieldId').replace('only InitializeManual creates a version-one map','only InitializeManual creates a versioned map');write(rel,s)
rel=files[4];s=read(rel).replace('IsWalkable(field, x, y))','IsWalkable(field, x, y, map.LayoutVersion))');write(rel,s)
rel=files[5];s=read(rel).replace('SetEmbeddedPose(state.Field, state.TileX, state.TileY);','SetEmbeddedPose(state.Field, state.TileX, state.TileY, state.LayoutVersion);');write(rel,s)
rel=files[1];s=read(rel)
s=s.replace('public PreviewMapId CurrentMap { get; private set; }','public PreviewMapId CurrentMap { get; private set; }\n        public int CurrentLayoutVersion { get; private set; } = 2;')
s=s.replace('SetEmbeddedPose(PreviewMapId id, int tileX, int tileY)','SetEmbeddedPose(PreviewMapId id, int tileX, int tileY, int layoutVersion = 2)')
s=s.replace('var position = new Vector2(tileX + .5f, tileY + .5f);','var position = new Vector2(tileX + .5f, tileY + .5f);\n            if (layoutVersion != 1 && layoutVersion != 2) throw new System.ArgumentOutOfRangeException(nameof(layoutVersion));\n            if (CurrentLayoutVersion != layoutVersion) { CurrentLayoutVersion=layoutVersion;LoadMap(id,position);hasEmbeddedPose=true;return; }')
# All renderer collision and path queries must use the outing version, including neighbor masks.
s=re.sub(r'ExplorationPreviewMap\.(IsWalkable|IsPath)\(([^;\n]*?)\)',lambda m:'ExplorationPreviewMap.'+m[1]+'('+m[2]+',CurrentLayoutVersion)',s)
s=s.replace('private static int PathNeighborMask(', 'private int PathNeighborMask(').replace('private static int WalkableNeighborMask(', 'private int WalkableNeighborMask(')
s=s.replace('            int hash=x*31+y*17;\n            bool nearWalkable', '            if(CurrentLayoutVersion==2 && ExplorationPreviewMap.IsDenseField(id)){PlaceDenseArtwork(id,x,y,parent);return;}\n            int hash=x*31+y*17;\n            bool nearWalkable')
anchor='        private void Update()'
addition='''        private void PlaceDenseArtwork(PreviewMapId id,int x,int y,Transform parent)
        {
            int hash=x*31+y*17+(int)id*7;
            var feet=new Vector2(x+.5f,y+.5f);
            // A staggered canopy every two cells, with low rocks/brush between trunks.
            bool treeAnchor=(x+(int)id)%2==0 && (y+(int)id/2)%2==0;
            if(treeAnchor && x>0&&y>0&&x<ExplorationPreviewMap.Width-1&&y<ExplorationPreviewMap.Height-1 && activeTheme.tree!=null)
                Artwork("군락 나무 · 통과 불가",parent,feet,activeTheme.tree,activeTheme.treeScale,FeetOrder(feet.y));
            else if(hash%9==0 && activeTheme.rock!=null)
                Artwork("군락 바위 · 통과 불가",parent,feet,activeTheme.rock,activeTheme.rockScale,FeetOrder(feet.y));
            else if(hash%3!=0 && activeTheme.shrub!=null)
                Artwork("군락 덤불 · 통과 불가",parent,feet,activeTheme.shrub,activeTheme.shrubScale,FeetOrder(feet.y));
        }
'''
assert anchor in s;s=s.replace(anchor,addition+anchor);write(rel,s)
atomic(R/'changed_sources.json',json.dumps(['Assets/_UDT3/Scripts/'+x for x in files],indent=2).encode())
print('Six sources backed up and updated; layout1 preserved, new outings layout2, shared renderer/runtime/validation version.')
