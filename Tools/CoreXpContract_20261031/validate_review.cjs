const fs=require('node:fs');
const {chromium}=require('C:/Users/미디어사역자/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const output='D:/unity/project/UDT3/Review/core_xp_contract_20261031';
(async()=>{
 const browser=await chromium.launch({headless:true,executablePath:'C:/Users/미디어사역자/AppData/Local/Google/Chrome/Application/chrome.exe'});
 const result={status:'RUNNING',checks:0,errors:[],screenshots:[]};
 const check=(value,message)=>{result.checks++;if(!value)throw Error(message)};
 try{
  const page=await browser.newPage({viewport:{width:1280,height:1000},deviceScaleFactor:1});
  page.on('pageerror',error=>result.errors.push(String(error)));
  await page.goto('file:///'+output+'/review.html');
  check(await page.locator('#mapping tbody tr').count()===16,'Sixteen role proposals required');
  check(await page.locator('#depth option').count()===3,'C01 artisan supports actual NONE/BASIC/DEEP');
  check((await page.locator('#total').innerText()).includes('총18XP'),'Base-only total18');
  await page.locator('#depth').selectOption('DEEP');
  check((await page.locator('#total').innerText()).includes('총30XP'),'Deep replaces basic rather than accumulating twice');
  check(await page.locator('#bars .bar').count()===9,'Nine real stats required');
  check((await page.locator('#bars .bar').nth(2).innerText()).includes('18'),'Craft6+deep12');
  await page.locator('#allocation').selectOption('nine');
  check((await page.locator('#bars .bar').nth(2).innerText()).includes('14'),'Equal split2+deep12');
  await page.locator('#branch').selectOption('D');
  check(await page.locator('#depth option').count()===1,'Do not invent messenger ability stages');
  await page.locator('#event').selectOption('EV_CORE_C03');
  await page.locator('#branch').selectOption('BARD');
  check(await page.locator('#depth option').count()===2,'C03 bard has BASIC but no DEEP');
  check(await page.locator('#years tbody tr').count()===5,'Five authored years');
  await page.locator('#event').selectOption('EV_CORE_C01');await page.locator('#allocation').selectOption('three');
  await page.locator('section').nth(2).screenshot({path:output+'/role-comparison.png'});result.screenshots.push('role-comparison.png');
  const downloadPromise=page.waitForEvent('download');await page.locator('#export').click();const download=await downloadPromise;
  const exported=JSON.parse(fs.readFileSync(await download.path(),'utf-8'));
  check(exported.status==='REVIEW_NOT_APPROVED'&&exported.baseVectors.length===16,'Export stays review-only');
  await page.evaluate(()=>window.scrollTo(0,0));await page.screenshot({path:output+'/review-desktop.png'});result.screenshots.push('review-desktop.png');
  await page.setViewportSize({width:390,height:844});await page.evaluate(()=>window.scrollTo(0,0));
  check(await page.evaluate(()=>document.documentElement.scrollWidth<=window.innerWidth+1),'Mobile page overflow');
  await page.screenshot({path:output+'/review-mobile.png'});result.screenshots.push('review-mobile.png');
  check(result.errors.length===0,'Browser script errors');result.status='PASS';
 }catch(error){result.status='FAIL';result.failure=String(error);process.exitCode=1}
 finally{await browser.close();fs.writeFileSync(output+'/browser_verification.json',JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify(result))}
})();
