"""Actual player API/save checks. Does not claim hidden-window visual QA."""
import importlib.util
import json
import time
from pathlib import Path

OUT=Path(__file__).resolve().parent
spec=importlib.util.spec_from_file_location('owned_ipc',OUT/'native_qa.py')
ipc=importlib.util.module_from_spec(spec);spec.loader.exec_module(ipc)
ipc.FOLDER=Path('D:/Temp/UDT3WindowsV106/api_checks2')
results=[]
ipc.until(lambda s:bool(s.get('scene')),60)
for name,paid in [('train',1),('work',2),('learn',3),('train_final',4),('legacy_train',1)]:
    s=ipc.load(name,paid)
    assert not s['isGrowthPlaying'], 'A loaded paid activity replayed its animation.'
    before=(s['actualPlayerHash'],s['actualSettlementHash'],s['savedSnapshotHash'],s['receiptCount'])
    ipc.command('replayPresentation')
    ipc.until(lambda x:x.get('isGrowthPlaying'))
    time.sleep(.35)
    ipc.command('completePresentation')
    after=ipc.until(lambda x:x.get('host')=='Results' and x.get('actualPlayerHash') and not x.get('isGrowthPlaying'))
    assert before==(after['actualPlayerHash'],after['actualSettlementHash'],after['savedSnapshotHash'],after['receiptCount'])
    assert not after.get('errors'),after.get('errors')
    results.append(dict(fixture=name,loadedReceiptAlreadyComplete=True,replayAndFastForwardPreservePlayerSettlementAndSave=True,receiptCount=paid))
    print('PASS actual player API/save '+name,flush=True)
report=dict(status='PASS_API_NOT_VISUAL',fixtures=results,errors=[],
            limitation='OnGUI/native result controls did not repaint in the hidden QA window; no screenshot/layout/input acceptance claimed.')
(OUT/'native_api_results.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
ipc.command('quit')
