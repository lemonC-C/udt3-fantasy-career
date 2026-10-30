"""Read-only network audit plus bounded cleanup of this fresh QA context's sessions.

Tokens remain private in memory. This module never creates a session or submits
gameplay data. Only real page responses establish cleanup ownership.
"""
import json,re,time
from urllib.parse import urlsplit

UUID=re.compile(r'^[a-f0-9]{8}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{12}$',re.I)
TOKEN=re.compile(r'^[A-Za-z0-9_-]{43}$')
SIDES=re.compile(r'^[EI?][SN?][TF?][JP?]$')

class LiveStatisticsAudit:
    def __init__(self,url):
        target=urlsplit(url);self.origin=f'{target.scheme}://{target.netloc}'
        self.requests=[];self.responses=[];self.snapshots=[];self.failures=[]
        self._sessions={};self._deleted=set();self._secrets=set();self.cleanup_records=[]
    def target(self,url):
        target=urlsplit(url)
        return target.path if f'{target.scheme}://{target.netloc}'==self.origin and target.path.startswith('/api/telemetry/') else None
    def observe_request(self,request,navigation,before_start):
        path=self.target(request.url)
        if path:self.requests.append({'path':path,'method':request.method,'navigation':navigation,'beforeActualStart':bool(before_start),'epochMs':time.time()*1000})
    def _session_for_bearer(self,request):
        value=request.header_value('authorization') or ''
        for session_id,row in self._sessions.items():
            if value=='Bearer '+row['token']:return session_id
        return None
    def observe_response(self,response,navigation):
        path=self.target(response.url)
        if not path:return
        request=response.request;status=response.status
        row={'path':path,'method':request.method,'status':status,'navigation':navigation,'epochMs':time.time()*1000}
        self.responses.append(row)
        try:
            if path=='/api/telemetry/session' and request.method=='POST' and status==201:
                value=response.json();token=value.get('token');session_id=value.get('sessionId')
                if isinstance(token,str):self._secrets.add(token)
                if not isinstance(session_id,str) or not UUID.fullmatch(session_id) or not isinstance(token,str) or not TOKEN.fullmatch(token):
                    self.failures.append('Session201 returned an invalid private session shape');return
                self._sessions[session_id]={'token':token,'collectionMode':value.get('collectionMode'),'noticeVersion':value.get('noticeVersion')}
                row.update(sessionId=session_id,collectionMode='notice' if value.get('collectionMode')=='notice' else '[unexpected]',noticeVersion='2026-10-29' if value.get('noticeVersion')=='2026-10-29' else '[unexpected]')
                if value.get('collectionMode')!='notice' or value.get('noticeVersion')!='2026-10-29' or 'consentVersion' in value or 'consent' in value:
                    self.failures.append('Fresh session201 was not the expected notice-only provenance')
            elif path=='/api/telemetry/events' and request.method=='POST' and status==200:
                session_id=self._session_for_bearer(request)
                if not session_id:self.failures.append('Event200 did not belong to a captured QA session');return
                payload=request.post_data_json;answer=response.json()
                required={'schemaVersion','build','analyticsRunId','sequence','reason','halfMonthOffset','type','counts','job','completed','observations'}
                if not isinstance(payload,dict) or set(payload)!=required or not answer.get('accepted'):
                    self.failures.append('Event200 did not contain the expected whitelisted accepted native snapshot');return
                if not UUID.fullmatch(str(payload.get('analyticsRunId',''))) or not SIDES.fullmatch(str(payload.get('type',''))) or not isinstance(payload.get('observations'),list):
                    self.failures.append('Event200 snapshot identifiers were invalid');return
                counts=payload.get('counts');reason=payload.get('reason')
                if not isinstance(counts,list) or len(counts)!=8 or any(type(v)!=int or not 0<=v<=1000000 for v in counts) or not isinstance(reason,str) or not re.fullmatch(r'[A-Z0-9_:. -]{1,96}',reason):
                    self.failures.append('Event200 snapshot counters were invalid');return
                if payload.get('schemaVersion')!=1 or payload.get('build') not in ('v121','v122') or type(payload.get('sequence'))!=int or payload['sequence']<1 or type(payload.get('halfMonthOffset'))!=int or not 0<=payload['halfMonthOffset']<=120:
                    self.failures.append('Event200 snapshot metadata were invalid');return
                self.snapshots.append({'sessionId':session_id,'analyticsRunId':payload['analyticsRunId'],'status':status,
                    'schemaVersion':payload['schemaVersion'],'build':payload['build'],'sequence':payload['sequence'],
                    'reason':reason,'halfMonthOffset':payload['halfMonthOffset'],'type':payload['type'],'counts':list(counts),
                    'job':payload['job'] if payload['job'] in ('','제작자','수호자','교역가','전달자') else '[unexpected]',
                    'completed':payload['completed'] is True,'observations':len(payload['observations']),
                    'activityObservations':sum(str(x.get('ruleVersion','')).startswith('GAME_ACTIVITY_') for x in payload['observations'] if isinstance(x,dict)),
                    'choiceObservations':sum(not str(x.get('ruleVersion','')).startswith('GAME_ACTIVITY_') for x in payload['observations'] if isinstance(x,dict)),
                    'ignoredStale':answer.get('ignoredStale') is True,'navigation':navigation,'epochMs':time.time()*1000})
            elif path=='/api/telemetry/session' and request.method=='DELETE' and status in (200,401,404):
                session_id=self._session_for_bearer(request)
                if session_id:self._deleted.add(session_id);row.update(sessionId=session_id,source='actual-page-ui')
        except Exception:
            # A Playwright exception can include request headers. Keep only a
            # fixed diagnostic and rely on the response status recorded above.
            self.failures.append('A telemetry response could not be safely inspected')
    def cleanup(self,delete_session,current_storage=None):
        if isinstance(current_storage,dict):
            candidate=current_storage.get('session')
            if isinstance(candidate,dict) and candidate.get('sessionId'):
                known=self._sessions.get(candidate['sessionId'])
                if not known or candidate.get('token')!=known['token']:
                    self.cleanup_records.append({'status':'REFUSED_UNKNOWN_CURRENT_SESSION'})
        for session_id,row in self._sessions.items():
            if session_id in self._deleted:
                self.cleanup_records.append({'sessionId':session_id,'status':'ALREADY_DELETED_BY_UI_OR_PRIOR_CLEANUP'});continue
            try:
                status=delete_session(session_id,row['token'])
                accepted=status in (200,401,404)
                self.cleanup_records.append({'sessionId':session_id,'status':'DELETED' if accepted else 'DELETE_FAILED','httpStatus':status})
                if accepted:self._deleted.add(session_id)
            except Exception:self.cleanup_records.append({'sessionId':session_id,'status':'DELETE_FAILED'})
        return self.summary()
    def summary(self):
        return {'sessionIds':list(self._sessions),'sessionsCreated':len(self._sessions),'sessionsDeleted':len(self._deleted),
            'prestartRequests':sum(x['beforeActualStart'] for x in self.requests),'requests':list(self.requests),
            'responses':list(self.responses),'acceptedNativeSnapshots':len(self.snapshots),'nativeSnapshotSummaries':list(self.snapshots),
            'cleanupComplete':set(self._sessions)==self._deleted and not any(x['status']=='REFUSED_UNKNOWN_CURRENT_SESSION' for x in self.cleanup_records),
            'cleanup':list(self.cleanup_records),'failures':list(self.failures),'tokensExported':False}
    def redact(self,value,extra_secrets=()):
        secrets=self._secrets|set(extra_secrets)
        if isinstance(value,str):
            for secret in secrets:
                if secret:
                    for form in (secret,json.dumps(secret,ensure_ascii=True)[1:-1]):value=value.replace(form,'[redacted]')
            return re.sub(r'(?i)Bearer\s+[A-Za-z0-9_-]{20,}','Bearer [redacted]',value)
        if isinstance(value,list):return [self.redact(item,extra_secrets) for item in value]
        if isinstance(value,dict):return {self.redact(k,extra_secrets):self.redact(v,extra_secrets) for k,v in value.items()}
        return value
