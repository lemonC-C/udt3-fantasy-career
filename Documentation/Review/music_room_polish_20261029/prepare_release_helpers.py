from pathlib import Path
R=Path(__file__).resolve().parent
base=R.parent/'music_room_20261029'
code=(base/'package_release.py').read_text(encoding='utf-8-sig')
for old,new in [('WebBuildMusicRoom_20261029','WebBuildMusicRoomPolish_20261029'),('PackageMusicRoom_20261029','PackageMusicRoomPolish_20261029'),('UploadMusicRoom_20261029','UploadMusicRoomPolish_20261029'),('music-room-web-build-proof.json','music-room-polish-web-build-proof.json'),('d7c0e0e33fe116e30b968bbb','37e138f87ccdd1b811f75be4')]:code=code.replace(old,new)
(R/'package_release.py').write_text(code,encoding='utf-8')
print('Release helper prepared')
