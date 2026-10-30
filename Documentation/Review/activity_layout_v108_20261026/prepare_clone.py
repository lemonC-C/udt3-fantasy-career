from pathlib import Path
import shutil,uuid,hashlib,json
root=Path('D:/unity/project/UDT3/UDT3');clone=Path('D:/Temp/UDT3TrustQuestAudit_20261020');out=Path(__file__).resolve().parent
relative='Assets/_UDT3/Scripts/Debug/HalfMonthPlanPlayTest.ActivityDays.cs'
shutil.copy2(root/relative,clone/relative)
for rel in ('Assets/_UDT3/Scripts/Debug/C01SequentialPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/C01ReworkPlayerSmoke.cs','Assets/_UDT3/Scripts/Rework/DirectAbility/C01DirectPlayerSmoke.cs'):
    (clone/rel).write_text('#if UNITY_EDITOR\n'+(root/rel).read_text(encoding='utf-8-sig')+'\n#endif\n',encoding='utf-8')
target=clone/'Assets/_UDT3/Scripts/Editor/WindowsV108Build.cs'
shutil.copy2(out/'WindowsV108Build.cs',target)
Path(str(target)+'.meta').write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')
(out/'source_hash.json').write_text(json.dumps(dict(file=relative,sha256=hashlib.sha256((root/relative).read_bytes()).hexdigest()),indent=2),encoding='utf-8')
print('Owned clone prepared; production settings and saves untouched.')
