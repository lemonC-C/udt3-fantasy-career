# Read-only registration and inspection visualization. Never writes deliverable sprites.
from pathlib import Path
import sys, json, math
sys.path.insert(0, r'D:\CodexData\tmp\npc_registration_deps_20261011')
import cv2, numpy as np
from PIL import Image, ImageDraw, ImageFont
BASE=Path(r'N:\개인\0게임개발\UDT3\Art\NPC')
WORK=BASE/'_npc_work_20261011'
QA=WORK/'qa_reference_v3'
QA.mkdir(exist_ok=True)
OLD=BASE/'NPC_UniformScale_1024x2048_v2_20261011'
names=['Baruch','Benaya','Dido','Ethan','Gaio','Huram','Idro','Davida','Lydia','Martha','Phoebe','Rhoda','Yoanna']
ref=Image.open(BASE/'All_Normal_Light.png').convert('RGBA')
oldsheet=Image.open(OLD/'Previews'/'All_Normal_Light.jpg').convert('RGB')
scale_preview=260/1024
results=[]
sift=cv2.SIFT_create(nfeatures=5000,contrastThreshold=0.012,edgeThreshold=18,sigma=1.2)
bf=cv2.BFMatcher(cv2.NORM_L2)
def white(rgba):
    out=Image.new('RGBA',rgba.size,(255,255,255,255));out.alpha_composite(rgba);return np.array(out.convert('RGB'))
def bbox(a):
    ys,xs=np.nonzero(a);return [int(xs.min()),int(ys.min()),int(xs.max()+1),int(ys.max()+1)] if len(xs) else None
def robust_axis(src,dst,inliers):
    ok=inliers.copy()
    for it in range(4):
        x=np.linalg.lstsq(np.column_stack((src[ok,0],np.ones(ok.sum()))),dst[ok,0],rcond=None)[0]
        y=np.linalg.lstsq(np.column_stack((src[ok,1],np.ones(ok.sum()))),dst[ok,1],rcond=None)[0]
        pred=src*np.array([x[0],y[0]])+np.array([x[1],y[1]])
        dist=np.linalg.norm(pred-dst,axis=1)
        nextok=inliers & (dist<max(1.4,float(np.median(dist[ok]))*3))
        if nextok.sum()<8:break
        ok=nextok
    return np.array([[x[0],0,x[1]],[0,y[0],y[1]]]),ok,dist
def uniform_fit(src,dst,ok):
    # Least-squares single scale, two translations, no rotation.
    n=int(ok.sum()); ss=src[ok]; dd=dst[ok]
    C=np.zeros((2*n,3));b=dd.reshape(-1)
    C[0::2,0]=ss[:,0];C[1::2,0]=ss[:,1];C[0::2,1]=1;C[1::2,2]=1
    v=np.linalg.lstsq(C,b,rcond=None)[0]
    return np.array([[v[0],0,v[1]],[0,v[0],v[2]]])
def stats(src,dst,m,ok):
    d=np.linalg.norm(src@m[:,:2].T+m[:,2]-dst,axis=1)
    return {'median_px':float(np.median(d[ok])),'p95_px':float(np.quantile(d[ok],.95)),'rmse_px':float(np.sqrt(np.mean(d[ok]**2)))}
for idx,name in enumerate(names):
    col=idx%7;row=idx//7;x=col*260;y=row*556
    sprite=Image.open(OLD/name/(name+'_01_Normal.png')).convert('RGBA')
    src_rgba=Image.new('RGBA',(260,556),(255,255,255,0))
    # Source preview matches old whole-canvas 260x520 rendering geometry.
    src_rgba.alpha_composite(sprite.resize((260,520),Image.Resampling.LANCZOS),(0,28))
    src_rgb=white(src_rgba)
    target=ref.crop((x,y,x+260,y+556));dst_rgb=white(target)
    sa=np.array(src_rgba)[:,:,3]
    ta=np.array(target)[:,:,3]
    sm=(sa>80).astype(np.uint8)*255
    tm=(ta>80).astype(np.uint8)*255;tm[:30,:]=0;tm[535:,:]=0
    # Alpha line/text features can exist, but character features and alpha mask dominate.
    sg=cv2.cvtColor(src_rgb,cv2.COLOR_RGB2GRAY);tg=cv2.cvtColor(dst_rgb,cv2.COLOR_RGB2GRAY)
    k1,d1=sift.detectAndCompute(sg,sm);k2,d2=sift.detectAndCompute(tg,tm)
    matches=[]
    for pair in bf.knnMatch(d1,d2,k=2):
        if len(pair)==2 and pair[0].distance<.76*pair[1].distance:matches.append(pair[0])
    pp=np.float64([k1[m.queryIdx].pt for m in matches]);qq=np.float64([k2[m.trainIdx].pt for m in matches])
    affine,ii=cv2.estimateAffine2D(pp,qq,method=cv2.RANSAC,ransacReprojThreshold=1.5,maxIters=8000,confidence=.999,refineIters=30)
    if affine is None:raise RuntimeError('Registration failed '+name)
    inliers=ii.ravel().astype(bool)
    axis,ok,dist=robust_axis(pp,qq,inliers)
    uniform=uniform_fit(pp,qq,ok)
    sx=float(axis[0,0]);sy=float(axis[1,1])
    # Source alpha silhouette extent; target main components separate from labels.
    srcbb=bbox(sa>128)
    trimmed=tm.copy();trimmed[:35]=0
    cc,labels,st,cent=cv2.connectedComponentsWithStats(trimmed,8)
    keep=np.zeros_like(tm)
    for i in range(1,cc):
        if st[i,cv2.CC_STAT_AREA]>90 and st[i,cv2.CC_STAT_HEIGHT]>8:
            keep[labels==i]=255
    dstbb=bbox(keep)
    # Fit y independent of width: this preserves source body ratio when used as one scalar.
    height_uniform=np.array([[sy,0,axis[0,2]],[0,sy,axis[1,2]]])
    # Recenter height-derived uniform result to the reference feature mean.
    height_uniform[0,2]=float(np.mean(qq[ok,0]-sy*pp[ok,0]))
    ratio=sx/sy
    region=[]
    for label,lo,hi in [('head',srcbb[1],srcbb[1]+(srcbb[3]-srcbb[1])*.25),('torso',srcbb[1]+(srcbb[3]-srcbb[1])*.25,srcbb[1]+(srcbb[3]-srcbb[1])*.7),('legs',srcbb[1]+(srcbb[3]-srcbb[1])*.7,srcbb[3])]:
        ro=ok&(pp[:,1]>=lo)&(pp[:,1]<hi)
        if ro.sum()>=4:region.append({'region':label,'inliers':int(ro.sum()),'axis_fit_rmse_px':stats(pp,qq,axis,ro)['rmse_px']})
    reg={
        'character':name,'cell_xywh':[x,y,260,556],'source_sprite':str(OLD/name/(name+'_01_Normal.png')),
        'source_to_reference_preview_factor':scale_preview,'feature_matches':len(matches),'affine_inliers':int(inliers.sum()),'axis_inliers':int(ok.sum()),
        'axis_scale_x_relative_to_v2':sx,'axis_scale_y_relative_to_v2':sy,
        'x_to_y_scale_ratio':ratio,'anisotropy_percent':100*(ratio-1),
        'axis_translation_cell_px':[float(axis[0,2]),float(axis[1,2])],
        'full_affine_cell_matrix':affine.tolist(),'axis_matrix':axis.tolist(),'uniform_least_squares_matrix':uniform.tolist(),
        'height_matched_uniform_scale_relative_to_v2':sy,'height_matched_uniform_matrix':height_uniform.tolist(),
        'source_alpha_bbox_preview':srcbb,'reference_character_alpha_bbox_preview':dstbb,
        'expected_registered_source_alpha_bbox_preview':[float(srcbb[0]*sx+axis[0,2]),float(srcbb[1]*sy+axis[1,2]),float(srcbb[2]*sx+axis[0,2]),float(srcbb[3]*sy+axis[1,2])],
        'axis_residual':stats(pp,qq,axis,ok),'uniform_fit_residual':stats(pp,qq,uniform,ok),'height_uniform_residual':stats(pp,qq,height_uniform,ok),'region_checks':region,
        'inlier_point_pairs':[{'source':[float(v) for v in p],'reference':[float(v) for v in q]} for p,q in zip(pp[ok],qq[ok])]
    }
    if abs(ratio-1)<.01:
        reg['classification']='compatible_with_uniform_whole_character_scale_within_1_percent_registration_tolerance'
    elif abs(ratio-1)<.025:
        reg['classification']='minor_nonuniform_scale_detected'
    else:reg['classification']='nonuniform_scale_detected'
    reg['morph_assessment']='No clear internal morphology change detected from well-distributed matched features.' if reg['axis_residual']['p95_px']<1.7 and len(region)>=2 else 'Needs visual assessment; geometric fit alone does not exclude local edits.'
    results.append(reg)
    # Only debug comparison previews are written.
    fitted=cv2.warpAffine(src_rgb,axis,(260,556),flags=cv2.INTER_LANCZOS4,borderValue=(255,255,255))
    heightfitted=cv2.warpAffine(src_rgb,height_uniform,(260,556),flags=cv2.INTER_LANCZOS4,borderValue=(255,255,255))
    blended=cv2.addWeighted(dst_rgb,.5,fitted,.5,0)
    diff=np.clip(np.abs(dst_rgb.astype(float)-fitted.astype(float))*3,0,255).astype(np.uint8)
    debug=Image.new('RGB',(1040,600),'white')
    draw=ImageDraw.Draw(debug)
    for j,(arr,title) in enumerate([(dst_rgb,'User reference'),(fitted,'Independent X/Y affine'),(heightfitted,'Height-matched uniform'),(blended,'Reference / affine overlay')]):
        debug.paste(Image.fromarray(arr),(j*260,32));draw.text((j*260+5,8),title,fill='black')
    draw.text((5,589),f'{name}: sx={sx:.6f} sy={sy:.6f}; sx/sy={ratio:.6f}; axis p95={reg["axis_residual"]["p95_px"]:.3f}px; matches={int(ok.sum())}',fill='black')
    debug.save(QA/(name+'_registration_debug.jpg'),quality=95)
    cv2.imwrite(str(QA/(name+'_difference_x3.png')),cv2.cvtColor(diff,cv2.COLOR_RGB2BGR))
    print(name,round(sx,6),round(sy,6),round(100*(ratio-1),3),int(ok.sum()),round(reg['axis_residual']['p95_px'],3),flush=True)
report={
    'reference':str(BASE/'All_Normal_Light.png'),'reference_size':list(ref.size),'reference_mode':ref.mode,
    'source_set':str(OLD),'method':'Read-only SIFT internal features from Normal RGBA sprites rendered at the known old preview factor 260/1024; transparent reference composited on white for feature detection. RANSAC full affine, then robust independent X/Y least-squares, versus one-scalar uniform least-squares and height-matched uniform. Original sprites are never modified. Title/baseline features excluded by masks. Debug comparisons are inspection artifacts only.',
    'coordinate_system':'Each cell local x in0..259,y in0..555. Source is old v2 complete 1024x2048 canvas mapped260x520 atcell y28. Relative sx/sy are multipliers of v2 sprite whole-body size.',
    'classification_thresholds':'1% axis-ratio deviation allowed for source/preview resampling and feature measurement. Measured affine changes beyond2.5% classified nonuniform. This is a measurement tolerance, not permission to distort final proportions.',
    'results':results
}
(QA/'reference_registration.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print('Saved',str(QA/'reference_registration.json'),flush=True)

