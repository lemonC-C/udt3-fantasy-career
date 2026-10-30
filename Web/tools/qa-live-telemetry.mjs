import { randomUUID } from "node:crypto";
import { writeFile } from "node:fs/promises";
process.stdin.setRawMode?.(true); process.stdin.setEncoding("utf8");
async function line() {
  return new Promise((resolve) => {
    let value = "";
    const handler = chunk => { value += chunk; if (!/[\r\n]/.test(value)) return; process.stdin.off("data",handler); process.stdin.pause(); resolve(value.trim()); };
    process.stdin.on("data",handler); process.stdin.resume();
  });
}
console.log("Ready for live telemetry QA JSON on stdin (input is hidden).");
const config=JSON.parse(await line());
const base=new URL(config.origin);
const record={scope:"Temporary opted-in QA data, deleted before completion",status:"RUNNING"};
let session;
try {
  const raw=await fetch(new URL("/api/telemetry/session",base),{method:"POST",headers:{Origin:base.origin,"Content-Type":"application/json"},body:JSON.stringify({consent:true,consentVersion:"2026-10-27",visitorId:randomUUID()})});
  if(!raw.ok)throw new Error("Session HTTP"+raw.status);session=await raw.json();record.sessionCreated=true;
  const analyticsRunId=randomUUID();
  const observations=[0,1].map(slot=>({occurrenceId:"ACTIVITY:2:"+slot,ruleVersion:"GAME_ACTIVITY_FREQUENCY_V1_20261027",choiceId:"ACT_REST_HOME",questionId:"ACTIVITY_COMPLETION",activityId:"ACT_REST_HOME",side:"I",origin:"captured",counted:true,halfMonthOffset:2,slotIndex:slot,availabilityKnown:false,availableChoiceIds:[]}));
  const payload={schemaVersion:1,build:"v121",analyticsRunId,sequence:2,reason:"QA_CHECKPOINT",halfMonthOffset:2,type:"I???",counts:[0,2,0,0,0,0,0,0],job:"",completed:false,observations};
  for(let i=0;i<2;i++){
    const r=await fetch(new URL("/api/telemetry/events",base),{method:"POST",headers:{Origin:base.origin,"Content-Type":"application/json",Authorization:"Bearer "+session.token},body:JSON.stringify(payload)});
    if(!r.ok)throw new Error("Ingest HTTP"+r.status);
  }
  record.replayedPostsAccepted=true;record.runId=analyticsRunId;
  const anonymous=await fetch(new URL("/api/admin/stats",base));record.anonymousStatsStatus=anonymous.status;
  const spoof=await fetch(new URL("/api/admin/stats",base),{headers:{"oai-authenticated-user-id":"qa-untrusted-owner","oai-authenticated-user-email":config.ownerEmail}});
  record.spoofedIdentityStatus=spoof.status;
  console.log(JSON.stringify({readyForDatabaseRead:true,runId:analyticsRunId,anonymousStatsStatus:record.anonymousStatsStatus,spoofedIdentityStatus:record.spoofedIdentityStatus}));
  if(anonymous.status!==401||spoof.status===200)throw new Error("Owner identity boundary failed");
  console.log("Waiting for cleanup line.");await line();record.status="PASS";
} catch(error){record.status="FAIL";record.failure=error.message;process.exitCode=1;}
finally{
  if(session?.token){
    const r=await fetch(new URL("/api/telemetry/session",base),{method:"DELETE",headers:{Origin:base.origin,Authorization:"Bearer "+session.token}});
    record.cleanupDeleted=r.ok;if(!r.ok){record.status="FAIL";process.exitCode=1;}
  }
  await writeFile(config.reportPath,JSON.stringify(record,null,2));console.log(JSON.stringify(record));
}
