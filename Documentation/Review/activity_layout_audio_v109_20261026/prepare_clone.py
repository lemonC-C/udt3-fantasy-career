from pathlib import Path
import shutil,uuid,hashlib,json
root=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020');out=Path(__file__).resolve().parent
sources=set()
for p in (out/'audio_before').rglob('*.cs'):
    sources.add('Assets/_UDT3/Scripts/'+p.relative_to(out/'audio_before').as_posix())
for p in (out/'before').rglob('*.cs'):
    sources.add(p.relative_to(out/'before').as_posix())
for relative in sorted(sources):
    shutil.copy2(root/relative,clone/relative)
for rel in ('Assets/_UDT3/Scripts/Debug/C01SequentialPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/C01ReworkPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/DirectAbility/C01DirectPlayerSmoke.cs'):
    (clone/rel).write_text('#if UNITY_EDITOR\n'+(root/rel).read_text(encoding='utf-8-sig')+'\n#endif\n',encoding='utf-8')
target=clone/'Assets/_UDT3/Scripts/Editor/WindowsV109Build.cs'
shutil.copy2(out/'WindowsV109Build.cs',target)
Path(str(target)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'source_hash.json').write_text(json.dumps([dict(file=rel,sha256=hashlib.sha256((root/rel).read_bytes()).hexdigest()) for rel in sorted(sources)],indent=2),encoding='utf-8')
print('Owned clone prepared with '+str(len(sources))+' production source files; production settings and saves untouched.')
