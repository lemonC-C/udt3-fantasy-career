from pathlib import Path
import shutil,uuid,hashlib,json
root=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020');out=Path(__file__).resolve().parent
sources=sorted(p.relative_to(out/'before').as_posix() for p in (out/'before').rglob('*') if p.is_file())
for relative in sources:shutil.copy2(root/relative,clone/relative)
for rel in ('Assets/_UDT3/Scripts/Debug/C01SequentialPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/C01ReworkPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/DirectAbility/C01DirectPlayerSmoke.cs'):
    (clone/rel).write_text('#if UNITY_EDITOR\n'+(root/rel).read_text(encoding='utf-8-sig')+'\n#endif\n',encoding='utf-8')
target=clone/'Assets/_UDT3/Scripts/Editor/WindowsV111Build.cs'
shutil.copy2(out/target.name,target)
Path(str(target)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'source_hash.json').write_text(json.dumps([dict(file=rel,sha256=hashlib.sha256((root/rel).read_bytes()).hexdigest()) for rel in sources],indent=2),encoding='utf-8')
print('Owned clone prepared with4 corrected source/data files.')
