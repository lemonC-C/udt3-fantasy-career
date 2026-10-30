# Read-only final Normal QA; comparison images are diagnostic only.
from pathlib import Path
import sys,json
sys.path.insert(0,r'D:\CodexData\tmp\npc_registration_deps_20261011')
import cv2,numpy as np
from PIL import Image,ImageDraw
BASE=Path(r'N:\개인\0게임개발\UDT3\Art\NPC');QA=BASE/'_npc_work_20261011'/'qa_reference_v3'
FINAL=Path(sys.argv[1])
REFERENCE=Image.open(BASE/'All_Normal_Light.png').convert('RGBA')
NAMES=['Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro','Davida','Lydia','Martha','Phoebe','Rhoda','Yoanna']
sift=cv2.SIFT_create(nfeatures=5000,contrastThreshold=.012,edgeThreshold=18,sigma=1.2);bf=cv2.BFMatcher(cv2.NORM_L2)
def composite(im,color):
    b=Image.new('RGBA',im.size,color+(255,));b.alpha_composite(im);return np.array(b.convert('RGB'))
records=[]
for i,name in enumerate(NAMES):
    path=FINAL/name/(name+'_01_Normal.png');im=Image.open(path).convert('RGBA')
    src=Image.new('RGBA',(260,556),(255,255,255,0));src.alpha_composite(im.resize((260,520),Image.Resampling.LANCZOS),(0,28))
    x=(i%7)*260;y=(i//7)*556;target=REFERENCE.crop((x,y,x+260,y+556))
    a=composite(src,(255,255,255));b=composite(target,(255,255,255));sa=np.array(src)[:,:,3];ta=np.array(target)[:,:,3]
    sm=((sa>80)*255).astype(np.uint8);tm=((ta>80)*255).astype(np.uint8);tm[:30]=0;tm[535:]=0
    kp,dp=sift.detectAndCompute(cv2.cvtColor(a,cv2.COLOR_RGB2GRAY),sm);kq,dq=sift.detectAndCompute(cv2.cvtColor(b,cv2.COLOR_RGB2GRAY),tm)
    matches=[m for m,n in bf.knnMatch(dp,dq,k=2) if m.distance<.76*n.distance]
    pp=np.float64([kp[m.queryIdx].pt for m in matches]);qq=np.float64([kq[m.trainIdx].pt for m in matches])
    affine,ii=cv2.estimateAffine2D(pp,qq,method=cv2.RANSAC,ransacReprojThreshold=1.4,maxIters=8000,confidence=.999,refineIters=30)
    if affine is None:raise RuntimeError('Registration failed '+name)
    ok=ii.ravel().astype(bool)
    for _ in range(4):
        sx,tx=np.linalg.lstsq(np.c_[pp[ok,0],np.ones(ok.sum())],qq[ok,0],rcond=None)[0]
        sy,ty=np.linalg.lstsq(np.c_[pp[ok,1],np.ones(ok.sum())],qq[ok,1],rcond=None)[0]
        pred=pp*np.array([sx,sy])+np.array([tx,ty]);dist=np.linalg.norm(pred-qq,axis=1)
        ok=ii.ravel().astype(bool)&(dist<1.4)
    aligned=cv2.warpAffine(a,np.float64([[1,0,tx],[0,1,ty]]),(260,556),flags=cv2.INTER_LANCZOS4,borderValue=(255,255,255))
    # Color mask for alpha-bbox excludes alpha1 visual false fringes.
    arr=np.array(im);yy,xx=np.nonzero(arr[:,:,3]>8);bbox=[int(xx.min()),int(yy.min()),int(xx.max()+1),int(yy.max()+1)]
    record={'character':name,'path':str(path),'size':list(im.size),'significant_alpha_bbox':bbox,'matched_internal_features':int(ok.sum()),'reference_to_final_residual_scale_x':float(sx),'reference_to_final_residual_scale_y':float(sy),'reference_translation_vs_final_cell_px':[float(tx),float(ty)],'p95_affine_residual_px':float(np.quantile(dist[ok],.95)),'axis_scale_close_to_one_within_1pct':bool(abs(sx-1)<.01 and abs(sy-1)<.01)}
    records.append(record)
    debug=Image.new('RGB',(780,600),'white');draw=ImageDraw.Draw(debug)
    for col,(pic,label) in enumerate([(a,'Final Normal, fixed canvas scale'),(b,'User reference'),(aligned,'Final shifted to reference position')]):
        debug.paste(Image.fromarray(pic),(col*260,32));draw.text((col*260+5,8),label,fill='black')
    draw.text((5,588),f'{name}: remaining reference / final sx={sx:.6f}, sy={sy:.6f}; matched features={ok.sum()}',fill='black')
    debug.save(QA/(name+'_final_reference_debug.jpg'),quality=95)
    print(name,round(sx,6),round(sy,6),int(ok.sum()),round(record['p95_affine_residual_px'],4),bbox,flush=True)
report={'output_root':str(FINAL),'reference':str(BASE/'All_Normal_Light.png'),'scope':'Read-only13Normalreferencewidth/heightQA. Reference translation is allowed to differ because final feet baseline is common1968. Approved whole-character independentX/Yscale. Nohead-onlychanges.','results':records}
(QA/'final_reference_registration_qa.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')

