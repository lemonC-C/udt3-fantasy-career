"""Compile current source with the isolated Unity project's real compiler inputs; never edits Unity's build files."""
from pathlib import Path
import json, re, subprocess, hashlib

SOURCE = Path('D:/unity/project/UDT3/UDT3')
ISOLATED = Path('D:/Temp/UDT3TrustQuestAudit_20261020')
EVIDENCE = SOURCE / 'Tools/TrustQuestFirst_20261020/validation'
ARTIFACTS = ISOLATED / 'Library/Bee/artifacts/1900b0aE.dag'
EDITOR = Path('D:/unity/6000.6.0f1/Editor/Data')
DOTNET = EDITOR / 'DotNetSdk/dotnet.exe'
CSC = EDITOR / 'DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll'

def build(name, editor=False):
    original = (ARTIFACTS / (name+'.rsp')).read_text(encoding='utf-8-sig')
    lines = []
    included = set()
    for line in original.splitlines():
        if line.startswith('-out:'):
            line = '-out:"'+str(EVIDENCE/(name+'.dll')).replace('\\','/')+'"'
        elif line.startswith('-refout:'):
            line = '-refout:"'+str(EVIDENCE/(name+'.ref.dll')).replace('\\','/')+'"'
        elif line.startswith('"Assets/') and line.endswith('.cs"'):
            relative = line[1:-1]
            if not (SOURCE/relative).exists():
                continue
            included.add(relative)
            line = '"'+str(SOURCE/relative).replace('\\','/')+'"'
        elif editor and '-r:' in line and ('/Assembly-CSharp.ref.dll' in line or '/Assembly-CSharp.dll' in line):
            line = '-r:"'+str(EVIDENCE/'Assembly-CSharp.ref.dll').replace('\\','/')+'"'
        lines.append(line)
    folders = ['Editor'] if editor else ['Core','Debug','Runtime','State','Rework','UI']
    for folder in folders:
        for path in sorted((SOURCE/'Assets/_UDT3/Scripts'/folder).rglob('*.cs')):
            relative = path.relative_to(SOURCE).as_posix()
            if relative not in included:
                lines.append('"'+path.as_posix()+'"')
                included.add(relative)
    response = EVIDENCE / (name+'.audit.rsp')
    response.write_text('\n'.join(lines)+'\n', encoding='utf-8')
    result = subprocess.run([str(DOTNET),str(CSC),'/noconfig','/nostdlib','@'+str(response)],cwd=ISOLATED,
        stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,encoding='utf-8',errors='replace',timeout=120)
    (EVIDENCE/(name+'.compile.log')).write_text(result.stdout,encoding='utf-8')
    return {'assembly':name,'exit_code':result.returncode,'source_count':len(included),
            'errors':[line for line in result.stdout.splitlines() if re.search(r'error (CS|BC)\d+',line)],
            'response_sha256':hashlib.sha256(response.read_bytes()).hexdigest()}

if __name__=='__main__':
    results=[build('Assembly-CSharp')]
    if results[0]['exit_code']==0:
        results.append(build('Assembly-CSharp-Editor',True))
    report={'kind':'REAL_UNITY_CSC_INPUTS_COMPILE_ONLY_NOT_UNITY_EXECUTION','results':results,
        'user_save_access':False,'source_modified':False}
    (EVIDENCE/'source_compile_report.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps(report,ensure_ascii=False,indent=2))
