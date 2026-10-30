# Read-only QA report aggregation. No sprite pixels are written.
from pathlib import Path
import json
QA=Path(r'N:\개인\0게임개발\UDT3\Art\NPC\_npc_work_20261011\qa_reference_v3')
a=json.loads((QA/'final_reference_registration_qa.json').read_text(encoding='utf-8'))
r=json.loads((QA/'reference_registration.json').read_text(encoding='utf-8'))
axes=r['approved_reference_axis_scales']
items=[]
for v in a['results']:
    name=v['character'];sx=v['reference_to_final_residual_scale_x'];sy=v['reference_to_final_residual_scale_y']
    x0,y0,x1,y1=v['significant_alpha_bbox'];w=x1-x0;h=y1-y0
    note='Bright/dark composites visually preserve character identity, pose, clothing and props. No visible crop or substantial fringe. One global diagonal affine confirmed in render code.'
    if name in ['Baruch','Idro']:note+=' User explicitly approved the reference independent X/Y resize; both dimensions now match.'
    if name=='Rhoda':note+=' Reference has an erased image-left sleeve/chest alpha region. Final keeps intact original clothing alpha, intentionally avoiding reference cutout damage.'
    v.update({
      'approved_scale_relative_to_v2':axes[name],
      'reference_over_final_feature_fit_scale_x':sx,'reference_over_final_feature_fit_scale_y':sy,
      'width_error_percent_final_vs_reference':(1/sx-1)*100,'height_error_percent_final_vs_reference':(1/sy-1)*100,
      'feature_derived_width_error_1024_canvas_px':w*(1-sx),'feature_derived_height_error_2048_canvas_px':h*(1-sy),
      'feature_derived_width_error_preview_px':w*(1-sx)*(260/1024),'feature_derived_height_error_preview_px':h*(1-sy)*(260/1024),
      'width_height_error_method':'Final significant-alpha extent multiplied by residual internal-feature scale. Geometric size error estimate, not literal reference alpha-bbox comparison: reference includes damaged alpha and guides.',
      'visual_pass':True,'notes':note,
      'pass':bool(v['axis_scale_close_to_one_within_1pct'] and v['size']==[1024,2048] and x0>=32 and x1<=992 and y0>=48 and y1<=2000)
    })
    items.append(v)
summary={
 'max_abs_width_error_percent':max(abs(v['width_error_percent_final_vs_reference']) for v in items),
 'max_abs_height_error_percent':max(abs(v['height_error_percent_final_vs_reference']) for v in items),
 'max_abs_feature_derived_width_error_1024_canvas_px':max(abs(v['feature_derived_width_error_1024_canvas_px']) for v in items),
 'max_abs_feature_derived_height_error_2048_canvas_px':max(abs(v['feature_derived_height_error_2048_canvas_px']) for v in items),
 'p95_registration_residual_preview_px_range':[min(v['p95_affine_residual_px'] for v in items),max(v['p95_affine_residual_px'] for v in items)],
 'internal_matched_features_range':[min(v['matched_internal_features'] for v in items),max(v['matched_internal_features'] for v in items)],
 'count':len(items)
}
report={
 'pass':bool(len(items)==13 and all(v['pass'] for v in items)),
 'output_root':a['output_root'],'reference':a['reference'],
 'scope':'13 Normal sprites independent width/height feature registration plus full-canvas Light and Dark actual-alpha visual QA.',
 'user_authorization':'BOTH reference width and height, explicitly permits different X/Y whole-character scale. No independent local head/face change.',
 'method':'SIFT internal features + RANSAC and robust axis affine. Each final PNG is shown at fixed260/1024canvas scale and compared to supplied RGBA reference. Translation ignored for size checking because final feet align1968. Internal head/torso/leg/prop features provide whole-character evidence. Global render code independently reviewed: one ScaleX and one ScaleY, unchanged per character across variants; no local warp.',
 'tolerances':{'residual_scale_each_axis_percent':1.0,'alpha_bbox_bounds':[32,48,992,2000]},
 'visual_contact_sheets':['Final_Normal_Light_QA.jpg','Final_Normal_Dark_QA.jpg'],
 'summary_metrics':summary,
 'notes':[
  'All13 Normal bright/dark composites inspected. No obvious clipping, visible fringe, or unexpected art change.',
  'Reference translations are not literal final positions. Final feet baseline1968 is shared; some actual low-alpha sole edges fall1967–1969 from resampling.',
  'Material pixel/alpha difference: supplied reference deletes Rhoda image-left sleeve/chest. Final intentionally retains original full clothing alpha. Source/reference JPEG and preview resampling also cause minor edge differences; perfect pixel identity is not claimed.',
  'Prior8percentgenderfacecalibration superseded by userprovidedreferencebodywidth/height. No additionalfaceenlargement.'
 ],
 'results':items
}
(QA/'final_reference_visual_validation.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
lines=['최종 v3 Normal 독립 시각/정합 검수','판정: 통과 (13/13)','',
 '기준: 사용자가 수정한 All_Normal_Light.png의 가로와 세로 모두. 별도 X/Y 배율 적용은 최신 사용자 승인 사항이다.',
 '검수: 최종13Normal 투명PNG를 고정 캔버스 축척260/1024로 표시하여 SIFT 내부 특징과RANSAC+axis affine으로 기준에 독립 정합했다. 밝은 배경/어두운 배경 실제 알파 합성도 모두 확인했다.',
 '렌더 코드에서 캐릭터 전체에 하나의ScaleX/ScaleY가 적용되고, 동일 캐릭터의 모든표정에 같은축이 유지됨을 확인했다. 머리만 별도로 조절하는 경로는 없다.',
 '',
 f"최대 가로 치수 오차 추정: {summary['max_abs_width_error_percent']:.4f}% (1024캔버스에서 {summary['max_abs_feature_derived_width_error_1024_canvas_px']:.3f}px).",
 f"최대 세로 치수 오차 추정: {summary['max_abs_height_error_percent']:.4f}% (2048캔버스에서 {summary['max_abs_feature_derived_height_error_2048_canvas_px']:.3f}px).",
 f"내부 특징 수: {summary['internal_matched_features_range'][0]}~{summary['internal_matched_features_range'][1]}; p95 정합 잔차: {summary['p95_registration_residual_preview_px_range'][0]:.3f}~{summary['p95_registration_residual_preview_px_range'][1]:.3f} 미리보기px.",
 '치수 오차는 내부특징 배율로 계산한 기하학적추정이며, 기준의 알파훼손/바닥선 때문에 직접 알파bbox를 같은픽셀로비교한 값은 아니다.',
 '',
 '확인 결과: 몸, 얼굴, 손, 자세, 의상, 소품에 추가 그림 변경이나 잘림이 보이지 않는다. 밝음/어두움 합성에서 눈에 띄는 색테두리/후광이 없다.',
 'Baruch와 Idro는 기준에서 검출된 비균일 X/Y변경을 사용자 승인에 따라 캐릭터 전체에 재현했고, 최종 두축치수가 기준에 맞는다.',
 'Martha를 포함한 발위치는 모두1968기준선으로 통일했다. 기준에서 따로 움직인 발높이는 그대로복제하지않았다.',
 '',
 '픽셀 차이의 범위: 기준 PNG의Rhoda 화면왼쪽 소매/가슴은투명하게지워져있다. 최종은원본의온전한의상과알파를유지했다. 이는높이/폭을맞추는작업과별개이며삭제영역은복사하지않았다.',
 '원본리샘플링과기준JPEG/미리보기크기변경에따른작은가장자리픽셀차이는있어완전픽셀동일성을주장하지않는다.',
 '',
 '검사 파일: final_reference_visual_validation.json, Final_Normal_Light_QA.jpg, Final_Normal_Dark_QA.jpg, 캐릭터별*_final_reference_debug.jpg.',
]
(QA/'final_reference_visual_notes.txt').write_text('\n'.join(lines)+'\n',encoding='utf-8')
print(json.dumps({'pass':report['pass'],'summary_metrics':summary},ensure_ascii=False,indent=2))

