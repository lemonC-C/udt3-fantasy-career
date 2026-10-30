from pathlib import Path
import hashlib,json,shutil,subprocess
ROOT=Path('D:/unity/project/UDT3/UDT3')
HERE=Path(__file__).resolve().parent
REVIEW=Path('D:/unity/project/UDT3/Review/first_year_balance_20261031')
REPO=Path('D:/GitHub/udt3-fantasy-career')
BRANCH='audit/first-year-balance-20261031'
BASE='ea14371f25dcfa78badcc9e1945737353a637c24'
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
def git(*args):return subprocess.check_output(['git',*args],cwd=REPO,text=True).strip()
def copy(a,b):b.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(a,b)
def main():
    receipt=json.loads((REVIEW/'final_receipt.json').read_text(encoding='utf-8'))
    assert receipt['status']=='CALCULATED_INDEPENDENTLY_VERIFIED_REVIEW_PENDING'
    assert git('status','--porcelain')=='' and git('rev-parse','HEAD')==BASE
    manifest=json.loads((REVIEW/'source_manifest.json').read_text(encoding='utf-8'))
    for item in manifest['files']:
        assert sha(ROOT/item['path'])==item['sha256'] and sha(REPO/item['path'])==item['sha256'],item['path']
    assert json.loads((REVIEW/'browser_verification.json').read_text(encoding='utf-8'))['status']=='PASS'
    subprocess.run(['git','switch','-c',BRANCH],cwd=REPO,check=True)
    for source in HERE.rglob('*'):
        if source.is_file() and '__pycache__' not in source.parts and source.suffix not in ('.log','.pyc'):
            copy(source,REPO/source.relative_to(ROOT))
    names=['models.json.gz','actual-tutorial-seed.json','actual-tutorial-player.json','play-audit.json',
           'source_manifest.json','final_receipt.json','independent_verification.json','independent_method.txt',
           'independent_source_arithmetic.json','event_reward_inputs.json','exploration_rest_xp_audit.json',
           'rules_findings.json','rules_inventory.txt','event_reward_findings.json','event_reward_findings.txt',
           'findings.json','review.html','browser_verification.json','route-comparison.png','review-desktop.png','review-mobile.png',
           '계산_검산_보고서.txt','계산_발견과_우선순위.txt','활동별_현재_비용과_XP.csv','첫해_28경로_비교.csv','전체_활동_원장.csv']
    for name in names:copy(REVIEW/name,REPO/'Documentation/Review/first_year_balance_20261031'/name)
    readme=REPO/'README.md'
    readme.write_text(readme.read_text(encoding='utf-8')+'\n첫해 현행 보상 검산(2026-10-31): 46활동 원본·28통제경로·2,464활동과 별도 Python54,501검사를 대조했습니다. 결과/한계/HTML/CSV는 `Documentation/Review/first_year_balance_20261031`입니다. 전체 원장은 `models.json.gz`를 해제하면 `models.json` SHA를 재현할 수 있습니다. 게임 수치·계절 콘텐츠·공개 데모는 변경하지 않았습니다.\n',encoding='utf-8',newline='\n')
    print('Verified audit tools and evidence copied into '+BRANCH+'; production source files unchanged.')
if __name__=='__main__':main()
