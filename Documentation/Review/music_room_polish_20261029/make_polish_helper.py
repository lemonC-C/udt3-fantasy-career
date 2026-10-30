from pathlib import Path
import hashlib, uuid

root=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/ProjectProgressive')
src=root/'Assets/_UDT3/Scripts/Editor/MusicRoomWebBuild.cs'
dst=src.with_name('MusicRoomPolishWebBuild.cs')
assert hashlib.sha256(src.read_bytes()).hexdigest()=='12f5748083596a7e7930e7c22f5033a15db565af26c9f74f0139dfe52059e8a0'
assert not dst.exists(),'Preserve the previous helper and any earlier polish helper'
text=src.read_text(encoding='utf-8-sig')
text=text.replace('MusicRoomWebBuild','MusicRoomPolishWebBuild')
text=text.replace('const string Review="D:/unity/project/UDT3/Review/music_room_20261029";', 'const string Review="D:/unity/project/UDT3/Review/music_room_polish_20261029";')
text=text.replace('WebBuildMusicRoom_20261029";', 'WebBuildMusicRoomPolish_20261029";')
text=text.replace('WebBuildProgressiveRetry_20261029";', 'WebBuildMusicRoom_20261029";')
text=text.replace('music-room-build-inputs.json','music-room-polish-build-inputs.json')
text=text.replace('music-room-web-build-proof.json','music-room-polish-web-build-proof.json')
text=text.replace('music-room-web-build-report.json','music-room-polish-web-build-report.json')
text=text.replace('receipt.status="MUSIC_ROOM_BUILD"','receipt.status="MUSIC_ROOM_POLISH_BUILD"')
anchor='        const string LocalTitleGuid='
at=text.index(anchor)
text=text[:at]+'''        const string PreviousMusicHelperSha="12f5748083596a7e7930e7c22f5033a15db565af26c9f74f0139dfe52059e8a0";
        const string UnchangedCatalogSha="7e092b8f0fdb771adfd644b0069f9b8a1a729ad4b423698b521502eee6722c5f";
'''+text[at:]
text=text.replace('proof.originalHelperSha=Sha(Full(', 'Require(Sha(Full("Assets/_UDT3/Scripts/Editor/MusicRoomWebBuild.cs"))==PreviousMusicHelperSha,"Previous music-room helper changed.");\n                Require(Sha(Full(CatalogPath))==UnchangedCatalogSha,"Music catalogue changed outside the polish scope.");\n                proof.originalHelperSha=Sha(Full(',1)
dst.write_text(text,encoding='utf-8',newline='\n')
Path(str(dst)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid5(uuid.NAMESPACE_URL,'udt3-music-room-polish-web-build-20261029').hex+'\n',encoding='utf-8')
print(dst.as_posix(),hashlib.sha256(dst.read_bytes()).hexdigest())
