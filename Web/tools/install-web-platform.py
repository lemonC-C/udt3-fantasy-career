"""Install the bounded v121 Web-only platform overlay into the owned Web build clone.

Run after synchronizing production source, before the telemetry installer and Unity build.
Never installs the historical whole DemoCombatFlow or WebDemoCompletionBridge override.
"""
from pathlib import Path
import hashlib,shutil,uuid

site=Path(__file__).resolve().parents[1]
production=Path('D:/unity/project/UDT3/UDT3').resolve()
clone=Path('D:/CodexData/temp/UDT3-Sites-Web-20261019/Project').resolve()
assert clone!=production and clone.is_dir()
def sha(path):
    with path.open('rb') as stream:return hashlib.file_digest(stream,'sha256').hexdigest()

audio='Assets/_UDT3/Scripts/UI/NarrativeSoundPlayer.cs'
audio_override=site/'tools/unity-adapters/Scripts/UI/NarrativeSoundPlayer.cs'
# This is an explicit v121 overlay, not permission to overwrite later narrative changes.
source_audio=(production/audio).read_text(encoding='utf-8-sig')
assert sha(production/audio)=='90cd2a7ea4aa2a2cefe84e12532ec64e29887cc529c0349970667ae4b7587be4', \
    'Narrative audio source changed; merge asynchronous Web clip readiness before applying this v121 overlay.'
assert 'private sealed class Voice { public AudioSource source;' in source_audio
assert 'WebLoadTimeoutSeconds' not in source_audio
for source,relative in [
    (audio_override,audio),
    (site/'tools/unity-adapters/Scripts/UI/TitleScreenView.WebQuit.cs','Assets/_UDT3/Scripts/UI/TitleScreenView.WebQuit.cs'),
    (site/'tools/unity-adapters/Plugins/WebGL/UDT3WebQuit.jslib','Assets/_UDT3/Plugins/WebGL/UDT3WebQuit.jslib')]:
    target=clone/relative;target.parent.mkdir(parents=True,exist_ok=True)
    if not target.exists() or target.read_bytes()!=source.read_bytes():shutil.copy2(source,target)
    meta=Path(str(target)+'.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n',encoding='utf-8')

relative='Assets/_UDT3/Scripts/UI/TitleScreenView.Quit.cs'
original=(production/relative).read_text(encoding='utf-8-sig')
needle='#else\n   Application.Quit();'
assert original.count(needle)==1,'Current quit implementation changed; merge the Web branch manually.'
patched=original.replace(needle,'#elif UNITY_WEBGL\n   RequestBrowserQuit();\n#else\n   Application.Quit();')
target=clone/relative
assert target.read_text(encoding='utf-8-sig') in (original,patched),'Unexpected clone quit changes; do not overwrite.'
if target.read_text(encoding='utf-8-sig')!=patched:target.write_text(patched,encoding='utf-8')
print('Installed v121 asynchronous Web audio and browser quit/persistence overlay; production unchanged.')
