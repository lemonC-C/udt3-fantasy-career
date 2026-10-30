from pathlib import Path
import hashlib,json,shutil,uuid
R=Path(__file__).resolve().parent
M=Path('D:/unity/project/UDT3/UDT3')
W=Path('D:/Temp/UDT3TrustQuestAudit_20261020')
B=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
    assert not (R/'sync.json').exists(),'Fresh preparation evidence required'
    rows=[]
    paths=['Assets/_UDT3/Scripts/UI/'+n+'.cs' for n in ['FlowSession','MusicRoomPlayback','MusicRoomView','MusicRoomIcon','TitleScreenView.MusicRoom']]
    paths+=['Assets/_UDT3/Scripts/Editor/MusicRoomPolishPlayAudit.cs','Assets/_UDT3/Scripts/Editor/MusicRoomPolishPlayAudit.cs.meta']
    for rel in paths:
        src=M/rel;dst=W/rel
        assert src.is_file(),rel
        old=sha(dst) if dst.exists() else None
        shutil.copy2(src,dst)
        rows.append(dict(path=rel,target='windows',before=old,after=sha(dst)))
        if '/UI/' in rel and not rel.endswith('/FlowSession.cs'):
            dst=B/rel;backup=R/'before-web-sync'/rel
            assert dst.exists()
            backup.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(dst,backup)
            old=sha(dst);shutil.copy2(src,dst)
            rows.append(dict(path=rel,target='web',before=old,after=sha(dst)))
    previous=R.parent/'music_room_20261029/MusicRoomWindowsBuild.cs'
    code=previous.read_text(encoding='utf-8-sig').replace('MusicRoomWindowsBuild','MusicRoomPolishWindowsBuild').replace('Review/music_room_20261029','Review/music_room_polish_20261029').replace('music-room-play-audit.json','music-room-polish-play-audit.json').replace('UDT3_Demo_RC5_v122_MusicRoom/','UDT3_Demo_RC5_v122_MusicRoomPolish/')
    out=R/'MusicRoomPolishWindowsBuild.cs';out.write_text(code,encoding='utf-8')
    dst=W/'Assets/_UDT3/Scripts/Editor'/out.name;shutil.copy2(out,dst)
    Path(str(dst)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-'+out.name).hex+'\n',encoding='utf-8')
    (R/'sync.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(dict(copied=len(rows))))
if __name__=='__main__':main()
