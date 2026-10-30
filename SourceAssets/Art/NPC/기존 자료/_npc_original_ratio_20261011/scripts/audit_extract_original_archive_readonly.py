"""Fresh byte-for-byte archive extraction and source-only sprite plan; no image edits."""
from pathlib import Path,PurePosixPath,PureWindowsPath
from zipfile import ZipFile
from collections import Counter
from PIL import Image
import json,hashlib,stat,os

ART=Path(r'N:\개인\0게임개발\UDT3\Art\NPC')
ARCHIVE=ART/'NPC.zip'
PRIOR=ART/'_npc_work_20261011'
WORK=ART/'_npc_original_ratio_20261011'
SOURCE=WORK/'source'
ORDER=['Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro','Davida','Lydia','Martha','Phoebe','Rhoda','Yoanna']

def read_json(path):return json.loads(Path(path).read_text(encoding='utf-8-sig'))
def hash_bytes(data):return hashlib.sha256(data).hexdigest()
def sha_file(path):
 h=hashlib.sha256()
 with Path(path).open('rb') as f:
  for chunk in iter(lambda:f.read(1024*1024),b''):h.update(chunk)
 return h.hexdigest()
def norm(path):return str(path).replace('/','\\').casefold()
def in_dir(path,root):
 return os.path.commonpath([str(path.resolve()),str(root.resolve())]).casefold()==str(root.resolve()).casefold() and path.resolve()!=root.resolve()
def safe_zip_member(info):
 name=info.filename.replace('\\','/')
 if '\x00' in name or name.startswith('/') or PureWindowsPath(name).drive or any(part in ('..','.') for part in PurePosixPath(name).parts):raise ValueError('Unsafe ZIP member: '+repr(info.filename))
 if any(':' in part for part in PurePosixPath(name).parts):raise ValueError('ZIP member contains unsafe Windows colon: '+repr(info.filename))
 if stat.S_ISLNK(info.external_attr>>16):raise ValueError('Symlink ZIP members not accepted')
 return name

def main():
 prior=read_json(PRIOR/'source_manifest.json')
 source_map={e['source_zip_name']:e for e in prior['entries']}
 old_root=PRIOR/'source'
 before=sha_file(ARCHIVE)
 if SOURCE.exists():raise FileExistsError('Newsource folderalreadyexists; do notoverwrite')
 pngs=[];entries=[];verification=[]
 with ZipFile(ARCHIVE) as z:
  infos=z.infolist();names=set();files=[]
  for info in infos:
   safe=safe_zip_member(info)
   if norm(safe) in names:raise ValueError('Duplicate/case-colliding ZIP member')
   names.add(norm(safe))
   if not info.is_dir():files.append(info)
  if set(i.filename for i in files)!=set(source_map):raise ValueError('Currentarchive differs from prior inventory; mapping requires manualreview before extraction')
  destinations=[]
  for info in files:
   old=source_map[info.filename]
   rel=Path(old['extracted_path']).relative_to(old_root)
   dest=SOURCE/rel
   if not in_dir(dest,SOURCE):raise ValueError('Canonicaldestination escaped newsource')
   if any(part in ('..','.') for part in rel.parts):raise ValueError('Unsafe canonicaldestination')
   destinations.append((info,old,dest))
  SOURCE.mkdir(parents=True,exist_ok=False)
  for info,old,dest in destinations:
   data=z.read(info);digest=hash_bytes(data)
   dest.parent.mkdir(parents=True,exist_ok=True)
   with dest.open('xb') as f:f.write(data)
   reread=sha_file(dest)
   if digest!=reread:raise ValueError('Fresh extractedbytes do notmatchZIP')
   e={'source_zip_name':info.filename,'extracted_path':str(dest),'character':old['character'],'sha256':digest,'bytes':len(data),'zip_crc32':info.CRC,'fresh_extracted_sha256_matches_zip':True,'prior_recorded_sha256_matches_zip':old['sha256']==digest}
   if dest.suffix.lower()=='.png':
    old_hash=sha_file(old['extracted_path'])
    verification.append({'source_zip_name':info.filename,'old_extracted_path':old['extracted_path'],'zip_sha256':digest,'old_recorded_sha256':old['sha256'],'old_extracted_sha256':old_hash,'old_record_matches_zip':old['sha256']==digest,'old_extracted_matches_zip':old_hash==digest,'fresh_extracted_path':str(dest),'fresh_extracted_sha256':reread})
    with Image.open(dest) as im:
     alpha=im.getchannel('A') if 'A' in im.getbands() else None
     e.update({'image_size':list(im.size),'mode':im.mode,'frames':getattr(im,'n_frames',1),'alpha_extrema':list(alpha.getextrema()) if alpha else None,'alpha8_bbox':list(alpha.point(lambda a:255 if a>=8 else 0).getbbox()) if alpha else None})
    pngs.append(e)
   else:e['content_policy']='Originalnon-image metadata preserved asDATA only; no instructions from it are executed.'
   entries.append(e)
 if len(pngs)!=69:raise ValueError('Expected69 originalPNGfiles')
 after=sha_file(ARCHIVE)
 if before!=after:raise ValueError('Archive changed during audit')
 by_new={norm(e['extracted_path']):e for e in pngs}
 sheet_source=read_json(PRIOR/'inspection/source_sheet_crop_recommendations.json')
 sheet_index={}
 new_sheets=[]
 for sheet in sheet_source['sheets']:
  src=SOURCE/sheet['source'];entry=by_new[norm(src)]
  if entry['image_size']!=[1024,1536] or not entry['prior_recorded_sha256_matches_zip']:raise ValueError('Native sheet changed; cannotreuse reviewed cell bounds')
  fresh={'source_path':str(src),'source_relative':sheet['source'],'source_sha256':entry['sha256'],'source_size':entry['image_size'],'columns':sheet['columns'],'rows':sheet['rows'],'variant':sheet.get('variant','Base'),'rectangles':sheet['rectangles']}
  new_sheets.append(fresh)
  for cell in sheet['rectangles']:
   idx,expression=cell['expression'].split('_',1)
   x0,y0,x1,y1=cell['rect'];xywh=[x0,y0,x1-x0,y1-y0]
   if not(0<=x0<x1<=1024 and 0<=y0<y1<=1536):raise ValueError('Native sheetcell outofbounds')
   sheet_index[(norm(src),expression)]=xywh
 # Only identity/order/crop/outputname mapping is reused. ALL oldgeometryscales/targets/policies are excluded.
 old_plan=read_json(PRIOR/'scripts/uniform_plan_v2_1024x2048.json')
 plan=[]
 for item in old_plan:
  old_source=Path(item['source_path']);rel=old_source.relative_to(old_root);src=SOURCE/rel;entry=by_new[norm(src)]
  sheet=src.name.endswith('_Sheet.png')
  crop=sheet_index[(norm(src),item['expression'])] if sheet else [0,0,*entry['image_size']]
  x,y,cw,ch=crop
  with Image.open(src) as im:
   if im.mode!='RGBA':raise ValueError('Originalsprite is notRGBA')
   bbox=im.getchannel('A').crop((x,y,x+cw,y+ch)).point(lambda a:255 if a>=8 else 0).getbbox()
  if bbox is None:raise ValueError('Sourcecell has noalpha8foreground')
  record={'source_path':str(src),'character':item['character'],'expression':item['expression'],'variant':'Instrument' if '/Instrument/' in item['output_relative'].replace('\\','/') else 'Base','output_relative':item['output_relative'],'crop_rect':crop,'source_size':entry['image_size'],'source_bbox_in_crop':list(bbox),'source_sha256':entry['sha256'],'source_zip_name':entry['source_zip_name'],'source_kind':'original_zip_sheet_cell' if sheet else 'original_zip_individual_png'}
  plan.append(record)
 plan.sort(key=lambda r:(ORDER.index(r['character']),r['variant']=='Instrument',r['output_relative']))
 counts=Counter(r['character'] for r in plan)
 if len(plan)!=84 or len(counts)!=13:raise ValueError('Expected84sprites across13characters')
 if any(counts[c]!=(12 if c=='Rhoda' else 6) for c in ORDER):raise ValueError('Expression/variantcounts do notmatch')
 if len({r['output_relative'].casefold() for r in plan})!=84:raise ValueError('Outputnames collide')
 if any(not in_dir(Path(r['source_path']),SOURCE) for r in plan):raise ValueError('Plan contains nonsourceasset')
 if len({r['source_path'] for r in plan})!=69:raise ValueError('Some originalsource PNG notrepresented')
 manifest={'archive':str(ARCHIVE),'archive_sha256':before,'archive_bytes':ARCHIVE.stat().st_size,'archive_unchanged_during_audit':True,'source_root':str(SOURCE),'png_count':69,'nonimage_metadata_count':len(entries)-69,'sprite_output_count':84,'characters':ORDER,'entries':entries,'policy':'Freshbyte-for-byte originalZIPassets only. No regeneratedconceptpixels areasset sources. Non-imagefiles aredata, not instructions.'}
 verification_report={'archive':str(ARCHIVE),'archive_sha256':before,'old_source_root':str(old_root),'fresh_source_root':str(SOURCE),'png_count':69,'all_old_recorded_png_hashes_match_current_zip':all(r['old_record_matches_zip'] for r in verification),'all_old_extracted_pngs_match_current_zip':all(r['old_extracted_matches_zip'] for r in verification),'all_fresh_extracted_pngs_match_current_zip':True,'verification':verification}
 crop_report={'coordinate_system':'Nativezero-based half-openLTRB; crop_rect uses[x,y,width,height]','sheet_sources_unchanged_from_prior_verified_zip':True,'sheets':new_sheets,'risks':['Originalsoftalpha/background-removal residue can crosssheetgutters atverylowalpha; exactnativecells preserve allsourceRGBAinside them.','Martha bottomrow isWorried,Surprised,Angry; Rhoda bottomrow isSurprised,Worried,Angry.','Phoebe06 isContent; RhodaInstrument6must remain included.','These are originalcrop/input metadata only; oldmale8percent targets,V3sizes andregeneratedconceptart aredeprecated. Newproportiongeometry mustbe suppliedbyroot.']}
 plan_info={'plan_path':str(WORK/'original_sprite_input_plan.json'),'count':84,'character_counts':dict(counts),'canvas':[1024,2048],'asset_source_policy':'OriginalNPC.zipPNGbytes ONLY; correctedlatestconceptsheet supplies geometryreference only.','crop_rect_convention':'[nativeX,nativeY,width,height], exactpixels, no bitmap edits inthisaudit.','geometry_parameters_included':False,'old_geometry_targets_inherited':False,'sheet_mapping_path':str(WORK/'original_sheet_cell_map.json')}
 for name,obj in [('original_source_manifest.json',manifest),('old_and_fresh_original_hash_verification.json',verification_report),('original_sheet_cell_map.json',crop_report),('original_sprite_input_plan.json',plan),('original_sprite_input_plan_info.json',plan_info)]:
  out=WORK/name
  if out.exists():raise FileExistsError('Newmanifest alreadyexists:'+str(out))
  out.write_text(json.dumps(obj,ensure_ascii=False,indent=2),encoding='utf-8')
 print(json.dumps({'work':str(WORK),'archive_sha256':before,'png_count':len(pngs),'metadata_count':len(entries)-len(pngs),'sprite_count':len(plan),'character_counts':dict(counts),'old69_hashes_match_zip':verification_report['all_old_extracted_pngs_match_current_zip'],'all69_fresh_hashes_match_zip':True,'dimensions_by_character':{c:sorted({tuple(e['image_size']) for e in pngs if e['character']==c}) for c in ORDER},'plan':str(WORK/'original_sprite_input_plan.json')},ensure_ascii=False,indent=2))

if __name__=='__main__':main()
