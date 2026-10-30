"""Import approved Ethan v0.6 as source data; no Runtime ID registration."""
from pathlib import Path
import argparse, hashlib, json, re, shutil, sys
sys.stdout.reconfigure(encoding='utf-8')
ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT/'Tools/NpcApprovedSources'
EXPECTED = {
 'UDT3_Ethan_Full_Dialogue_SingleWord_v0_6_REVIEW.txt': 'ca3f56dadcb062d3e2f56249fd95bec5ffb24b939211c6295f1cb5531365af6e',
 'UDT3_Ethan_All_53_SingleWord_v0_6_REVIEW.pdf': '0b65fc10d49c735c982e31b8e4631ed7d64e1a91138d4eee1d1e3ab1038ea614',
 'UDT3_Remaining_10_NPC_Dialogue_v0_5_REVIEW_FULL.pdf': 'd35c4a042dc4afb2d4edb8aad3f11bceb433b8d9446c71e69caca6bc6bf2657e'}

def digest(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name, value): (OUT/name).write_text(json.dumps(value,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

def main():
 p=argparse.ArgumentParser(); p.add_argument('--folder',type=Path,required=True); args=p.parse_args()
 for name, expected in EXPECTED.items():
  assert digest(args.folder/name)==expected, name
 name='UDT3_Ethan_Full_Dialogue_SingleWord_v0_6_REVIEW.txt'
 lines=(args.folder/name).read_text(encoding='utf-8-sig').splitlines()
 starts=[(i,re.fullmatch(r'(ETHAN-[A-Z0-9_]+)\s+《(.+)》',line)) for i,line in enumerate(lines)]
 starts=[(i,m) for i,m in starts if m]
 scenes=[]
 for k,(start,m) in enumerate(starts):
  end=starts[k+1][0] if k+1<len(starts) else len(lines)
  rows=[dict(sourceLine=i+1,text=lines[i]) for i in range(start,end)]
  groups=[]
  for i in range(start,end):
   g=re.fullmatch(r'\[(.+) / (ETHAN-[A-Z0-9_]+-Q\d+)\]',lines[i])
   if not g: continue
   assert g[2].startswith(m[1]+'-Q')
   stop=next((j for j in range(i+1,end) if lines[j].startswith('[')),end)
   choices=[]
   for j in range(i+1,stop):
    c=re.fullmatch(r'(\d+)\. (.+)',lines[j])
    if c: choices.append(dict(number=int(c[1]),text=c[2],sourceLine=j+1))
   assert [c['number'] for c in choices]==list(range(1,len(choices)+1)) and 2<=len(choices)<=3
   groups.append(dict(sourceGroupLabel=g[2],heading=g[1],sourceLine=i+1,choices=choices,runtimeChoiceIds=None))
  scenes.append(dict(sourceSceneLabel=m[1],title=m[2],npc='에단',npcId='NPC_HUNTER',
                     sourceFile=name,sourceRows=rows,choiceGroups=groups,runtimeSceneId=None))
 assert len(scenes)==len({s['sourceSceneLabel'] for s in scenes})==53
 groups=[g for s in scenes for g in s['choiceGroups']]
 assert len(groups)==len({g['sourceGroupLabel'] for g in groups})==27
 assert sum(len(g['choices']) for g in groups)==74
 s1b=next(g for g in groups if g['sourceGroupLabel']=='ETHAN-S1B-Q01')
 assert s1b['choices'][2]['text']=='오늘 다녀오신 곳은 어땠어요?'
 nine=json.loads((OUT/'v05-nine-npc-source-index.json').read_text(encoding='utf-8'))
 assert {s['sourceSceneLabel'] for s in scenes}==set(nine['excludedSupersededEthanV05'])
 manifest=[]
 for source in sorted(args.folder.iterdir()):
  if not source.is_file() or source.suffix.lower() not in ('.txt','.pdf','.csv'): continue
  target=OUT/source.name
  if target.exists(): assert digest(target)==digest(source), source.name
  else: shutil.copyfile(source,target)
  manifest.append(dict(file=source.name,sha256=digest(source),bytes=source.stat().st_size,
                       canonicalHashVerified=source.name in EXPECTED))
 save('ethan-v06-source-index.json',dict(status='CONTENT_APPROVED_SOURCE_INDEX_ONLY',runtimeReady=False,
        authoringLabelsAreStableSaveIds=False,sourceSha256=EXPECTED[name],scenes=scenes))
 combined=nine['scenes']+scenes
 assert len(combined)==len({s['sourceSceneLabel'] for s in combined})==534
 save('ten-npc-current-source-index.json',dict(status='CONTENT_APPROVED_SOURCE_INDEX_ONLY',runtimeReady=False,
       sources=['v05-nine-npc-source-index.json','ethan-v06-source-index.json'],scenes=combined))
 save('attachment-20261002-manifest.json',manifest)
 result=dict(status='PASS_SOURCE_IMPORT_ONLY',ethanScenes=53,ethanChoiceGroups=27,ethanChoices=74,
             currentTenNpcScenes=534,currentTenNpcChoiceGroups=274,oldEthanReplacedNotAdded=True,
             requiredS1BChoiceVerified=True,verifiedCanonicalFiles=3,archivedFiles=len(manifest),
             runtimeChanged=False,saveVersionChanged=False,unityPlayTested=False)
 save('ethan-v06-import-validation.json',result)
 print(json.dumps(result,ensure_ascii=False))

if __name__=='__main__': main()
