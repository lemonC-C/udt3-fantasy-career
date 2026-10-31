from pathlib import Path
import gzip,hashlib,json
ROOT=Path('D:/unity/project/UDT3/UDT3')
OUT=Path('D:/unity/project/UDT3/Review/energy_balance_apply_20261031')
HERE=Path(__file__).resolve().parent
def read(name):return json.loads((OUT/name).read_text(encoding='utf-8-sig'))
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def write(name,data):(OUT/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8',newline='\n')
def main():
    results={name:read(name) for name in ['applied-data-audit.json','models.json','applied-route-parity.json','exploration_rest_xp_audit.json','play-audit.json','independent_applied_verification.json','windows-build.json']}
    for name,result in results.items():assert result['status'] in ['PASS','Succeeded'],(name,result.get('failure'))
    assert results['windows-build.json']['errors']==0
    baseline=json.loads(Path('D:/unity/project/UDT3/Review/energy_balance_tuning_20261031/source_manifest.json').read_text(encoding='utf-8-sig'))
    changes=[]
    for item in baseline['files']:
        actual=sha(ROOT/item['path'])
        if actual!=item['sha256']:changes.append({'path':item['path'],'before':item['sha256'],'after':actual})
    assert {x['path'] for x in changes}=={'Assets/_UDT3/Data/System/LifeResources_Prototype.asset','Assets/_UDT3/Scripts/Editor/LifeResourceAudit.cs'}
    for name in ['models.json']:
        with (OUT/(name+'.gz')).open('wb') as target:
            with gzip.GzipFile(fileobj=target,mode='wb',mtime=0) as dest:dest.write((OUT/name).read_bytes())
        assert hashlib.sha256(gzip.decompress((OUT/(name+'.gz')).read_bytes())).hexdigest()==sha(OUT/name)
    player=read('actual-tutorial-player.json')
    previousPlayer=json.loads(Path('D:/unity/project/UDT3/Review/first_year_balance_20261031/actual-tutorial-player.json').read_text(encoding='utf-8-sig'))
    for key in ['gold','fatigue','energyBudgetCurrent','stats']:
        assert player.get(key)==previousPlayer.get(key),('Fresh onboarding protected outcome',key)
    build=Path(results['windows-build.json']['output']);assert build.is_file()
    receipt={'status':'APPLIED_VERIFIED_OWNER_PLAY_PENDING','approvedVariant':'A_refined','approval':'Owner: 좋아 적용하자.',
             'baselineCommit':'ea968966a6d37966ecd592c756bcef7a67f003c1','productionChanged':changes,
             'protectedSourceFiles':len(baseline['files'])-len(changes),'budget':[100,80,50,20],
             'energy':[22,28,30,12,0,12,38,30],'fatigue':[5,'NPC original +2',8,2,-40,-15,12,8],
             'saveSchema':24,'oldConfirmedPlan':'Frozen saved resource inputs retained',
             'newDraftNextPlan':'Current approved costs at confirmation; no retroactive migration',
             'ownerSaveAccess':False,'publicDemoUpdated':False,'seasonalHold':True,
             'models':{'scenarios':28,'activities':2464,'plans':616,'inputOverlay':False,'sha256':sha(OUT/'models.json')},
             'checks':{'authoringAndSave':results['applied-data-audit.json']['assertions'],
                       'engineRoutes':results['models.json']['assertions'],
                       'exactCandidateParity':results['applied-route-parity.json']['assertions'],
                       'explorationResources':results['exploration_rest_xp_audit.json']['checks'],
                       'independent':results['independent_applied_verification.json']['assertions']},
             'onboarding':{'status':results['play-audit.json']['status'],'gold':player.get('gold'),'fatigue':player.get('fatigue'),
                           'actualEditorPlay':True,'saveNamespace':'UDT3_AutomatedAudit with fresh GUID file','scope':'First8 activities only; not full-year UI play'},
             'build':{'path':str(build),'sha256':sha(build),'errors':0,'warnings':results['windows-build.json']['warnings']},
             'evidence':{name:sha(OUT/name) for name in results},
             'limits':['No complete5-year simulation','No Owner natural play approval','No public website deployment']}
    write('integration_receipt.json',receipt)
    (OUT/'검수_안내.txt').write_bytes((HERE/'검수_안내.txt').read_bytes())
    print(json.dumps({'status':receipt['status'],'sourceChanges':len(changes),'build':str(build),'onboarding':receipt['onboarding']},ensure_ascii=True))
if __name__=='__main__':main()
