import json
import time
import uuid
from pathlib import Path

OUT=Path(__file__).resolve().parent
FOLDER=Path('D:/Temp/UDT3WindowsV106/activity_days4')
assert str(FOLDER).replace('\\','/').startswith('D:/Temp/UDT3WindowsV106/')


def state():
    try:return json.loads((FOLDER/'status.json').read_text(encoding='utf-8-sig'))
    except (OSError,json.JSONDecodeError):return {}


def until(test,seconds=15):
    deadline=time.monotonic()+seconds
    while time.monotonic()<deadline:
        s=state()
        if test(s):return s
        time.sleep(.06)
    raise AssertionError('Timed out: '+json.dumps(state(),ensure_ascii=False)[:1400])


def command(action,**args):
    identifier=uuid.uuid4().hex
    tmp=FOLDER/'command.new'
    tmp.write_text(json.dumps(dict(id=identifier,action=action,**args),ensure_ascii=False),encoding='utf-8')
    tmp.replace(FOLDER/'command.json')
    deadline=time.monotonic()+15
    while time.monotonic()<deadline:
        try:r=json.loads((FOLDER/'result.json').read_text(encoding='utf-8-sig'))
        except (OSError,json.JSONDecodeError):r={}
        if r.get('id')==identifier:
            assert r.get('success'),r
            return r
        time.sleep(.05)
    raise AssertionError('Command timed out: '+action)


def load(name,paid):
    old=state().get('frame',0)
    command('loadFixture',target=name)
    return until(lambda s:s.get('frame',0)>old+10 and s.get('host')=='Results' and
                 s.get('isActivityDayPresentation') and s.get('receiptCount')==paid and not s.get('transitioning'))


def button(caption):
    choices=[b for b in state().get('buttons',[]) if b.get('text','').strip()==caption and b.get('interactable')]
    assert len(choices)==1,(caption,choices)
    # The observer invokes the actual interactable native Button listener. This is
    # not a physical mouse/whole-playthrough claim.
    return command('invokeButton',target=choices[0]['name'])


def run():
    until(lambda s:bool(s.get('scene')),60)
    results=[]
    for name,paid,days,xp in [('train',1,4,16),('work',2,4,14),('learn',3,4,40),
                              ('train_final',4,3,16),('legacy_train',1,4,8)]:
        initial=load(name,paid)
        final_loaded=until(lambda s:not s.get('isGrowthPlaying') and s.get('activityCumulativeXp')==xp)
        assert final_loaded['activityDayNumber']==days
        before=(final_loaded['actualPlayerHash'],final_loaded['savedSnapshotHash'],final_loaded['receiptCount'])
        command('replayPresentation')
        first=until(lambda s:s.get('activityDayNumber')==1 and s.get('activityCumulativeXp',xp)<xp and s.get('isGrowthPlaying'))
        samples=[]; screenshot=False
        deadline=time.monotonic()+8
        while time.monotonic()<deadline:
            s=state()
            assert not s.get('errors'),s.get('errors')
            assert s['actualPlayerHash']==before[0] and s['savedSnapshotHash']==before[1] and s['receiptCount']==before[2]
            samples.append({k:s[k] for k in ('frame','activityDayNumber','activityDayCount','activityCumulativeXp','activityDate','isGrowthPlaying')})
            if not screenshot and s['activityDayNumber']==2:
                command('screenshot',file=name+'_day2.png')
                screenshot=True
            if not s['isGrowthPlaying']:
                until(lambda x:x.get('activityCumulativeXp')==xp)
                break
            time.sleep(.08)
        assert samples and not samples[-1]['isGrowthPlaying']
        assert {s['activityDayNumber'] for s in samples}==set(range(1,days+1)),samples
        assert all(a['activityCumulativeXp']<=b['activityCumulativeXp'] for a,b in zip(samples,samples[1:]))
        assert state()['activityCumulativeXp']==xp
        command('screenshot',file=name+'_complete.png')
        item=dict(fixture=name,days=days,finalXp=xp,loadedReceiptStayedComplete=True,
                  playerSaveAndReceiptUnchangedDuringReplay=True,samples=samples)
        results.append(item)
        (OUT/'native_ui_progress.json').write_text(json.dumps(results,ensure_ascii=False,indent=2),encoding='utf-8')
        print('PASS '+name+' '+str(days)+' days / '+str(xp)+' XP',flush=True)

    load('train',1)
    command('replayPresentation')
    until(lambda s:s.get('activityDayNumber')==1 and s.get('isGrowthPlaying'))
    snapshot=state()
    button('빠르게 보기')
    completed=until(lambda s:not s.get('isGrowthPlaying') and s.get('activityCumulativeXp')==16)
    assert (completed['actualPlayerHash'],completed['savedSnapshotHash'],completed['receiptCount'])==(
        snapshot['actualPlayerHash'],snapshot['savedSnapshotHash'],snapshot['receiptCount'])
    button('다음')
    next_slot=until(lambda s:s.get('receiptCount')==2 and s.get('resultActivitySlot')==1 and s.get('isGrowthPlaying'))
    assert next_slot['actualPlayerHash']!=completed['actualPlayerHash']
    assert next_slot['savedPlayerHash']==next_slot['actualPlayerHash']
    report=dict(status='PASS',fixtures=results,fastForwardChangesNoGameplayState=True,
                advancePaysExactlyOneNextReceipt=True,nextReceiptCount=next_slot['receiptCount'],
                source='Native QA player, isolated paid fixtures and native Button listeners; not full onboarding/unlock QA.',
                errors=state().get('errors',[]))
    (OUT/'native_ui_results.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    print('PASS native fast-forward and single next-slot settlement',flush=True)


if __name__=='__main__':
    try:run()
    except Exception as ex:
        (OUT/'native_ui_failure.txt').write_text(str(ex),encoding='utf-8')
        raise
