# Read-only independent registration against the actual old JPEG review sheet.
from pathlib import Path
import sys,json
sys.path.insert(0,r'D:\CodexData\tmp\npc_registration_deps_20261011')
import cv2,numpy as np
from PIL import Image,ImageDraw
BASE=Path(r'N:\개인\0게임개발\UDT3\Art\NPC');QA=BASE/'_npc_work_20261011'/'qa_reference_v3'
OLD=BASE/'NPC_UniformScale_1024x2048_v2_20261011'
j=json.loads((QA/'reference_registration.json').read_text(encoding='utf-8'))
old=np.array(Image.open(OLD/'Previews'/'All_Normal_Light.jpg').convert('RGB'))
ref=Image.open(BASE/'All_Normal_Light.png').convert('RGBA')
sift=cv2.SIFT_create(nfeatures=5000,contrastThreshold=.012,edgeThreshold=18,sigma=1.2)
bf=cv2.BFMatcher(cv2.NORM_L2)
for r in j['results']:
    x,y,w,h=r['cell_xywh'];a=old[y:y+h,x:x+w]
    rr=ref.crop((x,y,x+w,y+h));bg=Image.new('RGBA',(w,h),(255,255,255,255));bg.alpha_composite(rr);b=np.array(bg.convert('RGB'))
    rgba=Image.open(r['source_sprite']).convert('RGBA').resize((260,520),Image.Resampling.LANCZOS)
    mask=np.zeros((556,260),np.uint8);mask[28:548]=((np.array(rgba)[:,:,3]>80)*255).astype(np.uint8)
    tm=((np.array(rr)[:,:,3]>80)*255).astype(np.uint8);tm[:30]=0;tm[535:]=0
    p,d=sift.detectAndCompute(cv2.cvtColor(a,cv2.COLOR_RGB2GRAY),mask);q,e=sift.detectAndCompute(cv2.cvtColor(b,cv2.COLOR_RGB2GRAY),tm)
    matches=[m for m,n in bf.knnMatch(d,e,k=2) if m.distance<.76*n.distance]
    pp=np.float64([p[m.queryIdx].pt for m in matches]);qq=np.float64([q[m.trainIdx].pt for m in matches])
    af,ii=cv2.estimateAffine2D(pp,qq,method=cv2.RANSAC,ransacReprojThreshold=1.1,maxIters=8000,confidence=.999,refineIters=30)
    ok=ii.ravel().astype(bool)
    def solve(ok):
        sx,tx=np.linalg.lstsq(np.c_[pp[ok,0],np.ones(ok.sum())],qq[ok,0],rcond=None)[0]
        sy,ty=np.linalg.lstsq(np.c_[pp[ok,1],np.ones(ok.sum())],qq[ok,1],rcond=None)[0]
        mat=np.array([[sx,0,tx],[0,sy,ty]])
        dist=np.linalg.norm(pp@mat[:,:2].T+mat[:,2]-qq,axis=1)
        return mat,dist
    for _ in range(3):
        mat,dist=solve(ok);ok=ii.ravel().astype(bool)&(dist<1.1)
    mat,dist=solve(ok)
    sx,sy=float(mat[0,0]),float(mat[1,1]);ratio=sx/sy
    r['actual_old_preview_crosscheck']={'method':'Independent SIFT/robust axis-affine on actual old preview JPEG; controls for original preview resampling differences.','feature_matches':len(matches),'inliers':int(ok.sum()),'scale_x':sx,'scale_y':sy,'x_to_y_ratio':ratio,'anisotropy_percent':100*(ratio-1),'matrix':mat.tolist(),'median_residual_px':float(np.median(dist[ok])),'p95_residual_px':float(np.quantile(dist[ok],.95)),'rmse_residual_px':float(np.sqrt(np.mean(dist[ok]**2)))}
    r['recommended_height_matched_uniform_scale_relative_to_v2']=sy
    r['recommended_uniform_scale_method']='Use vertical scale measured against actual v2 preview as a single X/Y scalar for the entire source character; final positioning should use a common feet baseline. Do not reproduce reference horizontal compression.'
    r['confirmed_nonuniform_reference_resize']=bool(abs(ratio-1)>.01)
    # Original alpha bbox is stable and not contaminated by baseline/title.
    bb=r['source_alpha_bbox_preview'];r['estimated_target_stature_from_v2_alpha_preview_px']=(bb[3]-bb[1])*sy
    r['estimated_target_stature_from_v2_alpha_1024x2048_px']=(bb[3]-bb[1])*sy/(260/1024)
    r['estimated_target_feet_cell_y']=bb[3]*sy+float(mat[1,2])
    r['estimated_target_crown_cell_y']=bb[1]*sy+float(mat[1,2])
    print(r['character'],round(sx,7),round(sy,7),round((ratio-1)*100,4),int(ok.sum()),round(r['actual_old_preview_crosscheck']['p95_residual_px'],4),flush=True)
# Debug dark composition emphasizes transparency changes in reference; originals are never edited.
dark=Image.new('RGBA',ref.size,(35,40,48,255));dark.alpha_composite(ref);dark.convert('RGB').save(QA/'reference_alpha_on_dark_debug.jpg',quality=95)
j['summary']={
 'confirmed_nonuniform_reference_resize':['Baruch','Idro'],
 'other_characters':'Remaining eleven registrations differ less than1% between X/Y scale and are compatible with uniform whole-character scale.',
 'geometric_morph_assessment':'Internal feature matches are distributed across heads, torso and legs and fit one axis-aligned affine to subpixel residuals. No additional internal geometric morph is evident. This does not assert pixel identity: source/reference resampling, background removal and alpha differences remain.',
 'final_preservation_rule':'Prior user instruction to preserve original head/body proportions means one height-derived scalar applies to both axes for every final sprite. Baruch and Idro reference widths should not be reproduced literally.',
 'debug_only':'All generated images in this QA directory are inspection visualizations, not deliverable NPC sprites.'
}
(QA/'reference_registration.json').write_text(json.dumps(j,ensure_ascii=False,indent=2),encoding='utf-8')

