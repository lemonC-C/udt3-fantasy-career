from pathlib import Path
import shutil,uuid,hashlib,json
root=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020');out=Path(__file__).resolve().parent
rel='Assets/_UDT3/Scripts/UI/ActivitySilhouetteVisuals.cs';shutil.copy2(root/rel,clone/rel)
for path in ('Assets/_UDT3/Scripts/Debug/C01SequentialPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/C01ReworkPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/DirectAbility/C01DirectPlayerSmoke.cs'):
    (clone/path).write_text('#if UNITY_EDITOR\n'+(root/path).read_text(encoding='utf-8-sig')+'\n#endif\n',encoding='utf-8')
for name in ('WindowsV113Build.cs','ActivitySilhouetteExport.cs'):
    target=clone/'Assets/_UDT3/Scripts/Editor'/name;shutil.copy2(out/name,target)
    Path(str(target)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'source_hash.json').write_text(json.dumps([dict(file=rel,sha256=hashlib.sha256((root/rel).read_bytes()).hexdigest())],indent=2),encoding='utf-8')
print('Owned clone prepared for pixel silhouette preview.')
