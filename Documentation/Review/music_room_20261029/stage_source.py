from pathlib import Path
import hashlib,json,shutil
R=Path(__file__).resolve().parent
MAIN=Path('D:/unity/project/UDT3/UDT3')
WIN=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
WEB=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
SITE=Path('D:/unity/project/UDT3/Sites/udt3-unity-demo-20261019')
OUT=SITE/'tools/music-room'
def sha(p):
    with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def main():
    OUT.mkdir(parents=True,exist_ok=True)
    inputs=json.loads((R/'music-room-build-inputs.json').read_text(encoding='utf-8'))
    names=['MusicRoomCatalog','MusicRoomPlayback','MusicRoomView','MusicRoomIcon','MusicRoomRecordGraphic','TitleScreenView.MusicRoom','TitleScreenView','TitleScreenView.Quit','FlowSession','WebProgressiveMedia']
    paths=['Assets/_UDT3/Scripts/UI/'+name+'.cs'+suffix for name in names for suffix in ['', '.meta']]
    paths+=['Assets/_UDT3/Resources/MusicRoomCatalog.asset'+suffix for suffix in ['', '.meta']]
    paths+=['Assets/_UDT3/Scripts/Editor/MusicRoomWebBuild.cs'+suffix for suffix in ['', '.meta']]
    payload=[]
    for rel in paths:
        p=WEB/rel;dst=OUT/'web'/rel
        dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dst)
        item=next((x for x in inputs['files'] if x['path']==rel),None)
        payload.append(dict(source=dst.relative_to(OUT).as_posix(),target=rel,sha256=sha(dst),beforeSha256=item['beforeSha256'] if item else sha(dst),bytes=p.stat().st_size))
    for rel in ['Assets/_UDT3/Scripts/UI/FlowSession.cs','Assets/_UDT3/Resources/MusicRoomCatalog.asset','Assets/_UDT3/Scripts/Editor/MusicRoomPlayAudit.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPlayAudit.cs.meta']:
        dst=OUT/'main'/rel;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(MAIN/rel,dst)
    evidence=['music-room-build-inputs.json','catalog-final.json','audio-reference-audit.json','prepared-inputs.json','main-source-manifest.json','MusicRoomWindowsBuild.cs','prepare_builds.py','freeze_web.py']
    for name in evidence:
        dst=OUT/'evidence'/name;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(R/name,dst)
    # Two reviewed fixes arrived while the broad baseline copy was still hashing fonts.
    # Keep the original preparation record and record the exact final clone agreement separately.
    amendment=[]
    old={x['path']:x for x in json.loads((R/'main-source-manifest.json').read_text(encoding='utf-8'))}
    for rel in ['Assets/_UDT3/Scripts/UI/MusicRoomView.cs','Assets/_UDT3/Scripts/UI/MusicRoomIcon.cs','Assets/_UDT3/Scripts/UI/MusicRoomRecordGraphic.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPlayAudit.cs']:
        assert sha(MAIN/rel)==sha(WIN/rel),('Final audit source mismatch',rel)
        amendment.append(dict(path=rel,preparedSha256=old[rel]['sha256'],finalSha256=sha(MAIN/rel),reason='Reviewed empty-playlist, renderer and input fixes with focused runtime regression before release'))
    (R/'sync-amendment.json').write_text(json.dumps(amendment,ensure_ascii=False,indent=2),encoding='utf-8')
    shutil.copy2(R/'sync-amendment.json',OUT/'evidence/sync-amendment.json')
    (OUT/'source-manifest.json').write_text(json.dumps(dict(schemaVersion=1,projectId='appgprj_6ad61df39e388191bf77382df5839c03',base='Sites26, existing progressive transformed clone',payload=payload),ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(dict(webPayload=len(payload),mainOverrides=4,evidence=len(evidence)+1)))
if __name__=='__main__':main()
