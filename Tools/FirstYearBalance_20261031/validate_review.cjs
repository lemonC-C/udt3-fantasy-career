const fs=require('node:fs');
const {chromium}=require('C:/Users/미디어사역자/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/playwright');
const output='D:/unity/project/UDT3/Review/first_year_balance_20261031';
(async()=>{
 const browser=await chromium.launch({headless:true,executablePath:'C:/Users/미디어사역자/AppData/Local/Google/Chrome/Application/chrome.exe'});
 const result={status:'RUNNING',checks:0,errors:[],screenshots:[]};
 function check(value,reason){result.checks++;if(!value)throw Error(reason)}
 try{
  const page=await browser.newPage({viewport:{width:1280,height:960},deviceScaleFactor:1});
  page.on('pageerror',error=>result.errors.push(String(error)));
  await page.goto('file:///'+output+'/review.html');
  check(await page.locator('#routes tbody tr').count()===12,'Expected twelve declared policies');
  check((await page.locator('#routes').innerText()).includes('1,346')||(await page.locator('#routes').innerText()).includes('1346'),'Matched friend control not rendered');
  check(await page.locator('#activityTable tbody tr').count()===45,'Legacy activity must be hidden by default');
  await page.locator('section').nth(2).screenshot({path:output+'/route-comparison.png'});result.screenshots.push('route-comparison.png');
  await page.locator('#route').selectOption('p9-xp0-b1');
  check(await page.locator('#stats .barrow').count()===9,'Nine stats required');
  await page.locator('#route').scrollIntoViewIfNeeded();await page.screenshot({path:output+'/review-desktop.png'});result.screenshots.push('review-desktop.png');
  await page.locator('#birthday').uncheck();
  check((await page.locator('#routes').innerText()).includes('228'),'Counterfactual gold not rendered');
  await page.locator('#explore').selectOption('24');
  check((await page.locator('#routes').innerText()).includes('1482'),'Exploration upper bound not rendered');
  await page.locator('#mode').selectOption('WORK');check(await page.locator('#activityTable tbody tr').count()===8,'Actual eight owner wages required');
  await page.locator('#search').fill('BLACKSMITH');check(await page.locator('#activityTable tbody tr').count()===1,'Activity search');
  await page.locator('#search').fill('');await page.locator('#mode').selectOption('');await page.locator('#legacy').check();
  check(await page.locator('#activityTable tbody tr').count()===46,'All registered rows when legacy enabled');
  await page.setViewportSize({width:390,height:844});await page.evaluate(()=>window.scrollTo(0,0));
  check(await page.evaluate(()=>document.documentElement.scrollWidth<=window.innerWidth+1),'Mobile page overflows');
  await page.screenshot({path:output+'/review-mobile.png'});result.screenshots.push('review-mobile.png');
  check(result.errors.length===0,'Browser script errors');result.status='PASS';
 }catch(error){result.status='FAIL';result.failure=String(error);process.exitCode=1}
 finally{await browser.close();fs.writeFileSync(output+'/browser_verification.json',JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify(result))}
})();
