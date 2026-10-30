"""Native-browser compatibility check of QA instrumentation, not a game play test."""
import argparse,json
from validate_progressive_web import sync_playwright,EDGE,OBSERVER,BASE

ap=argparse.ArgumentParser();ap.add_argument('--strict-autoplay',action='store_true');args=ap.parse_args()
with sync_playwright() as p:
    browser=p.chromium.launch(executable_path=EDGE,headless=True,args=['--autoplay-policy=document-user-activation-required'] if args.strict_autoplay else [])
    context=browser.new_context();page=context.new_page()
    page.add_init_script('window.__fixtureNativeAudioContext=window.AudioContext;'+OBSERVER)
    page.goto('data:text/html,<title>Audio observer fixture only</title><button style="width:200px;height:60px" onclick="for(const context of window.__fixtureContexts)context.resume()">Fixture audio start</button>')
    cdp=context.new_cdp_session(page)
    answer=cdp.send('Runtime.evaluate',{'expression':'''(()=>{
      const Native=window.__fixtureNativeAudioContext,Observed=window.AudioContext;
      const context=new Observed({latencyHint:'interactive'});
      class Derived extends Observed{};const derived=new Derived();
      const checks={observerDidNotCreateItsOwnContext:window.__qaAudioRecords.length===2,
        nativePrototypePreserved:Object.getPrototypeOf(context)===Native.prototype,
        nativeInstanceof:context instanceof Native,observedInstanceof:context instanceof Observed,
        observedNamePreserved:Observed.name===Native.name,staticLookupPreserved:Object.getPrototypeOf(Observed)===Native,
        subclassInstanceof:derived instanceof Derived,subclassNativeInstanceof:derived instanceof Native,
        subclassObservedInstanceof:derived instanceof Observed,
        trackedActualNativeInstances:window.__qaAudio[0]===context&&window.__qaAudio[1]===derived,
        noFakeActualStart:window.__qaActualStartMs===null,
        nativeStatesMatch:window.__qaAudioRecords[0].states[0].state===context.state};
      window.__fixtureContexts=[context,derived];
      return {checks,initialStates:[context.state,derived.state],initialUserActivation:navigator.userActivation.isActive};
    })()''','returnByValue':True,'userGesture':False})
    assert not answer.get('exceptionDetails'),answer
    result=answer['result']['value']
    assert result['initialUserActivation'] is False,result
    cdp.send('Page.bringToFront');cdp.send('Page.captureScreenshot',{'format':'png','fromSurface':True})
    probe=cdp.send('Runtime.evaluate',{'expression':'({active:navigator.userActivation.hasBeenActive,states:window.__fixtureContexts.map(c=>c.state)})','returnByValue':True,'userGesture':False})['result']['value']
    result['checks']['cdpScreenshotAndFocusDoNotGrantActivation']=probe['active'] is False and probe['states']==result['initialStates']
    page.mouse.move(80,35);page.mouse.down();page.wait_for_timeout(200);page.mouse.up();page.wait_for_timeout(300)
    after=cdp.send('Runtime.evaluate',{'expression':'''(async()=>{
      const states=window.__fixtureContexts.map(c=>c.state);
      for(const context of window.__fixtureContexts)await context.close();
      return {postTrustedClickStates:states,closingStillWorks:window.__fixtureContexts.every(c=>c.state==='closed'),records:window.__qaAudioRecords};
    })()''','returnByValue':True,'userGesture':False,'awaitPromise':True})
    assert not after.get('exceptionDetails'),after
    result.update(after['result']['value']);result['checks']['closingStillWorks']=result.pop('closingStillWorks')
    result['checks']['trustedClickResumesFixtureContexts']=all(s=='running' for s in result['postTrustedClickStates'])
    assert all(result['checks'].values()),result
    context.close();browser.close()
result.update(status='PASS_INSTRUMENTATION_FIXTURE_NOT_GAME_QA',autoplayPolicyOverrideUsed=args.strict_autoplay,
    autoplayPolicy='document-user-activation-required' if args.strict_autoplay else 'browser-default',
    observerCalledResume=False,diagnosticEvaluationUsesUserGesture=False,realGameExecuted=False)
(BASE/('audio-observer-strict-self-test.json' if args.strict_autoplay else 'audio-observer-self-test.json')).write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'status':result['status'],'checksPassed':len(result['checks']),'initialStates':result['initialStates'],'postTrustedClickStates':result['postTrustedClickStates']}))
