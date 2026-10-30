# Read-only landmark/risk report. Diagnostic overlays are not delivery edits.
from pathlib import Path
import json
NPC=Path(r'N:\개인\0게임개발\UDT3\Art\NPC');WORK=NPC/'_npc_work_20261011';QA=NPC/'_npc_original_ratio_20261011'/'qa'
old=json.loads((WORK/'qa_original_uniform_v2'/'manual_face_landmarks.json').read_text(encoding='utf-8'))
plan=json.loads((WORK/'scripts'/'reference_plan_v3_1024x2048.json').read_text(encoding='utf-8'))
# shoulder, chest, waist/belt, hip, pelvis/crotch, knee, head-uniform-end, blend-end, full-hair-tip, hands intervals, props intervals
coords={
 'Baruch':(276,420,565,750,850,1130,300,450,228,[[415,510],[680,775]],[[335,540],[715,970]]),
 'Benaya':(235,310,415,480,560,700,235,315,155,[[325,375]],[[430,720]]),
 'Davida':(335,465,585,715,855,1230,365,510,670,[[740,870]],[[690,840]]),
 'Dido':(238,300,433,500,590,755,235,325,160,[[305,340],[340,375]],[[435,815]]),
 'Ethan':(370,455,615,750,825,1160,370,530,195,[[860,935]],[[80,530],[650,1050]]),
 'Gaio':(235,325,440,500,545,710,255,350,180,[[425,480],[520,588]],[[445,510]]),
 'Huram':(230,310,435,500,620,740,245,340,195,[[525,590]],[[525,630]]),
 'Idro':(235,305,398,495,670,790,250,350,215,[[325,395],[415,460]],[[290,330],[435,570]]),
 'Lydia':(230,285,440,500,585,745,240,335,425,[[345,400]],[[285,390],[430,535]]),
 'Martha':(238,285,350,420,450,560,270,360,205,[[295,360]],[[385,495]]),
 'Phoebe':(260,310,400,485,600,735,270,370,350,[[500,550]],[[425,545]]),
 'Rhoda':(200,255,315,380,440,540,225,315,195,[[400,430]],[[340,405]]),
 'Yoanna':(257,330,437,495,540,720,285,380,260,[[410,445],[520,590]],[[425,505],[490,650]])
}
chin_upper={
 'Baruch':{'Normal':214,'Happy':215,'Sad':230,'Surprised':240,'Worried':230,'Angry':225},
 'Benaya':{'Normal':204,'Happy':210,'Sad':215,'Surprised':205,'Worried':210,'Angry':220},
 'Davida':{'Normal':284,'Happy':285,'Sad':300,'Surprised':305,'Worried':305,'Angry':310},
 'Dido':{'Normal':205,'Happy':205,'Sad':210,'Surprised':210,'Worried':210,'Angry':215},
 'Ethan':{'Normal':296,'Happy':300,'Sad':310,'Surprised':325,'Worried':310,'Angry':325},
 'Gaio':{'Normal':201,'Happy':205,'Sad':210,'Surprised':210,'Worried':210,'Angry':215},
 'Huram':{'Normal':199,'Happy':215,'Sad':220,'Surprised':210,'Worried':220,'Angry':230},
 'Idro':{'Normal':198,'Happy':215,'Sad':225,'Surprised':225,'Worried':230,'Angry':230},
 'Lydia':{'Normal':186,'Happy':195,'Sad':205,'Surprised':205,'Worried':205,'Angry':205},
 'Martha':{'Normal':218,'Happy':230,'Sad':240,'Surprised':215,'Worried':220,'Angry':245},
 'Phoebe':{'Normal':210,'Happy':215,'Sad':215,'Surprised':225,'Worried':220,'Content':215},
 'Rhoda':{'Normal':183,'Happy':180,'Sad':205,'Surprised':180,'Worried':180,'Angry':190},
 'Yoanna':{'Normal':225,'Happy':235,'Sad':240,'Surprised':245,'Worried':245,'Angry':245}
}
risk={
 'Baruch':['Book crosses chest/blend region; y/x-varying body scale can curve book edges or flatten cover.','Capes, tassels, bag and scroll tubes cross different body slopes.','Surprised head is visibly lower in the original; protect its chin using native bounds, not Normal-derived crop ratio.','Happy raised forearm, Worried chin-hand and Angry pointing hand cross head/body blend.'],
 'Benaya':['Crossed gloved forearms occupy upper torso; strong compaction flattens gloves.','Happy raised elbow and Angry foreshortened fist intersect shoulder blend.','Scarf, cape and long sword span mapping zones; changing slope can bend sword/cape contour.'],
 'Davida':['Long hair descends to abouty670; strands below protected head band will compact with body. This is accepted shape adjustment, not a facial change.','Long bare forearms and clasped palms span waist-to-hip y740..870; compression changes hand aspect.','Skirt hides knees; knee coordinate is anatomical estimate, not a visible joint.'],
 'Dido':['White gloves at chest and thinking face are high-contrast: body compression changes finger/palm aspect and can expose blend artifacts.','Diagonal sword crossing waist to knee can curve under non-linear y mapping.','Long coat hides hips/knees; inferred joint coordinates have larger uncertainty.'],
 'Ethan':['Bow and arrows overlap protected head and body blend. Spatially varying derivative can change bow curvature and arrow shaft direction.','Happy raised elbow, Worried face-hand and Angry fist require seam-free continuous mapping.','Long ragged cape and dagger extend through torso/leg zones.'],
 'Gaio':['Bare normal forearms/palms are visibly proportionate in source; strong body compaction can squash palms.','Worried hand touches chin but forearm extends below guard.','Happy raised elbow and Surprised open hand span blend.'],
 'Huram':['Full beard must remain in uniform head band; Angry beard/chin extends lower than Normal.','Hammer head is a rigid rectangle: body XY compression alters its aspect unless protected as a separate geometric island.','Thick forearms and gloves flatten with body compression.'],
 'Idro':['Open palm at y325..395 is immediately below protected head band; severe compression changes palm/finger ratios.','Pendant, leaves, braided belt and long robe cross body slopes.','Surprised/Angry head orientation and chin reach differ fromNormal.'],
 'Lydia':['Long curls descend to abouty425 and beyond in variants; below-neck curls follow body map without redrawing.','Book and clasped forearms at y285..400 intersect blend; local edge curvature is a risk.','Spectacle lenses/eyes must remain entirely above uniform-head boundary.'],
 'Martha':['All six are sheet cells; local y must subtract exact crop origin before mapping.','Sad/Angry chin sits lower thanNormal; use shared safe head end270, not Normal neck231.','Happy bread basket and raised Surprised palms intersect blend; basket/grip aspect will change under body XY mapping.','Long dress occludes knees/hip; inferred joint coordinates have large uncertainty.'],
 'Phoebe':['Wavy hair reaches abouty350; lower curls reshape with body compression but original pixels/colors remain.','Forearms and joined palms span y400..550; compressing them can flatten fingers.','Basket and mortar/pestle props differ by expression and cross body zones.'],
 'Rhoda':['All twelve are sheet cells with different crop widths/heights: never force cells into341x768 before geometry.','Instrument neck/body spans head/torso blend, so non-linear mapping can curve strings/fretboard or change instrument aspect.','Hands close to face in Surprised and Worried require uniform face band and smooth shoulder blend.','Preserve ahoge above main crown and intact original sleeve alpha; do not use edited reference pixels.'],
 'Yoanna':['Hair ends near neck/shoulder abouty260; guard285 keeps source hair/earrings above initial warp.','Exposed muscular forearms and pointing fists can visibly flatten.','Belt, thigh holster and cloth pouch cross varying compression zones.']
}
chars=[];variants=[]
for c in old['characters']:
    name=c['character'];p=coords[name]
    visible=c.get('beard_tip_y',c['chin_y'])
    normal={
      'crown_y':c['crown_y'],'anatomical_chin_y':c.get('anatomical_chin_y',c['chin_y']),
      'visible_chin_or_beard_bottom_y':visible,'neck_transition_y':c['neck_transition_y'],'facecenterx':c['facecenterx'],
      'face_skin_x_bounds':[c['face_x_left'],c['face_x_right']],
      'shoulder_line_y':p[0],'upper_torso_center_y':p[1],'waist_or_belt_y':p[2],'hip_line_y':p[3],'pelvis_or_crotch_y':p[4],'knee_line_y':p[5],
      'feet_y':c['feet_baseline_y'],'lowest_hair_tip_y_approx':p[8],
      'normal_hand_y_intervals':p[9],'normal_prop_y_intervals':p[10],
      'uncertainty_px':{'crown':5,'chin':8,'neck_shoulder':15,'waist':15,'hip_pelvis':50 if name in['Baruch','Dido','Davida','Lydia','Martha','Phoebe','Idro'] else 20,'knee':60 if name in['Baruch','Dido','Davida','Martha','Phoebe','Idro'] else 20},
      'occlusion_note':'Hip/crotch and/or knee estimated through robe/skirt; no invisible anatomy asserted.' if name in['Baruch','Dido','Davida','Lydia','Martha','Phoebe','Idro'] else'Joint locations are approximate visible clothing/skin landmarks.'
    }
    subset=[a for a in plan if a['character']==name]
    normal_item=next(a for a in subset if a['expression']=='Normal' and '/Instrument/' not in a['output_relative'])
    nb=normal_item['source_bbox_in_crop'];nh=nb[3]-nb[1]
    char={
      'character':name,'source_normal_path':c['source'],'source_normal_size':c['source_size'],'normal_crop_xywh':normal_item.get('crop_rect',[0,0,*c['source_size']]),
      'coordinate_system':'Native source crop-local pixels. Normal top-left sheet coordinates equal full-source coordinates; other sheet entries subtract crop origin.',
      'normal':normal,'common_head_uniform_end_y':p[6],'common_body_blend_end_y':p[7],
      'common_uniform_face_margin_over_all_variant_chin_upper_bounds_px':p[6]-max(chin_upper[name].values()),
      'head_uniform_rule':'For every source point at or above common_head_uniform_end_y, X and Y share one scalar, so eyes, nose, mouth, chin, beard and upper hairstyle undergo no relative geometric distortion.',
      'long_hair_rule':'Hair pixels below protected head band follow continuous body compaction, explicitly acceptable per latest parent/user clarification. Keep original colors/alpha; no repainting.',
      'risks':risk[name],'variant_count':len(subset),'same_geometry_all_variants_rule':'Use same character-level head scalar, head end, blend end and body parameters for all six or twelve. Only source crop extraction and final canvas translation vary. Reuse exact original84crop plan; no per-cell pre-resize.'
    }
    chars.append(char)
    for a in subset:
        crop=a.get('crop_rect',[0,0,*a['source_size']]);bb=a['source_bbox_in_crop'];bh=bb[3]-bb[1]
        upper=chin_upper[name][a['expression']]
        if name=='Rhoda' and '/Instrument/' in a['output_relative']:
            upper={'Normal':190,'Happy':195,'Sad':205,'Surprised':185,'Worried':190,'Angry':200}[a['expression']]
        v={
          'character':name,'expression':a['expression'],'instrument_variant':'/Instrument/' in a['output_relative'],
          'source_path':a['source_path'],'source_size':a['source_size'],'crop_xywh':crop,'output_relative':a['output_relative'],
          'source_bbox_in_crop':bb,'source_bbox_height_relative_to_normal':bh/nh,
          'manual_visible_chin_or_beard_y_upper_bound':upper,
          'manual_bound_kind':'Conservative upper bound from source contact-sheet inspection, not exact point measurement. Approximately10..25px margin above observed lower face/beard.',
          'safe_transition_start_y_override':p[6],'safe_blend_end_y_override':p[7],
          'face_guard_min_margin_px':p[6]-upper,
          'full_canvas_fitting_unsafe':bool(abs(bh/nh-1)>.06 or abs(bb[1]-nb[1])>c['full_head_height_px']*.2),
          'source_canvas_resolution_outlier':a['source_size']!=c['source_size'],
          'geometry_override_reason':'Protect all visible chin/beard pixels using one shared native y band; do not infer face safety from whole alpha bbox or canvas occupancy.',
          'head_center_x_reference_normal':c['facecenterx']
        }
        if name=='Huram' and a['expression']=='Angry':v['obvious_outlier_note']='Beard extends lower than Normal; Normal anatomical chin175/beard189 must not be used as hard warp boundary.'
        if name=='Martha' and a['expression'] in['Sad','Angry']:v['obvious_outlier_note']='Lower tilted face/chin than Normal; original Normal neck231 is not a universal protected-head cutoff.'
        if name=='Baruch' and a['expression']=='Surprised':v['obvious_outlier_note']='Original crown/head is visibly lower in canvas than Normal. Whole-canvas fit may align hair incorrectly.'
        if name=='Rhoda':v['obvious_outlier_note']='Sheet row origins differ between main778 and Instrument774 split. Apply local y, never raw fullsheet y.'
        variants.append(v)
report={
 'task':'Original NPC source geometric compact-ratio preparation; no AI redraw, segmentation or delivery edits.',
 'source_archive':str(NPC/'NPC.zip'),'source_root':str(WORK/'source'),'normal_count':13,'variant_count':len(variants),
 'latest_policy':'Head XY uniform; continuous blend into geometric body compaction allowed. Older fullbodyuniform-only and v3BOTH policy are historical. Below-neck longhair may compact as shape adjustment with original source pixels/colors/alpha retained.',
 'measurement_method':'Manual native-pixel grid inspection of13OriginalNormal fullbody sources and13contact sheets containingall84upper-body variants. Normal crown/chin/face center reused and rechecked from earlier native-grid landmarks. Torso/hip/knee are approximate; occlusion and uncertainty explicitly recorded. Conservative variant chin upper bounds support safe shared mapping and are not precise head-size calibration.',
 'same_transform_strategy':['Apply exact crop_xywh without resizing source cells. Map crop-local native coordinates.','One common head scalar and body compaction function per character across all6/12. Common head_uniform_end_y is below all visible chin/beard bounds.','Use continuous derivative transition, not paste/separate-head seam. Per-variant final XY translation may center and align feet1968; translations do not alter anatomy.','If normalization uses variant-specific pre-scale, transform head guard y by that same pre-scale and shift. Never mix native guard coordinates with normalized-canvas y.','Do not use alpha top as head crown: raised hands, bows, props and ahoge can extend above it. Source canvas resolution is identical within each character, but original pose/head placement differs.','No monotonic mapping can preserve all hand/prop aspect ratios while also compacting their y bands; these need visual QA. Continuous blending prevents seams but does not mathematically eliminate local aspect changes.'],
 'continuous_y_mapping_example':{
   'variables':'c=crown; a=head_uniform_end; b=blend_end; L=b-a; s=headuniformscale; r=bodyverticalscale/headscale; F=feet. Native crop-local y.',
   'y_le_a':'f(y)=s*(y-c)',
   'a_lt_y_lt_b':'u=(y-a)/L; f(y)=s*(a-c)+s*L*(u-(1-r)*(u^3-0.5*u^4))',
   'y_ge_b':'f(y)=s*(a-c)+s*L*(1+r)/2+s*r*(y-b)',
   'properties':'df/dy smoothly changes froms tosr using smoothstep3u^2-2u^3. Require r>0 for invertible monotonic sampling; head derivative is exactlys.',
   'solve_r_for_target_stature_H':'r=(H/s-(a-c)-L/2)/(L/2+F-b). If non-positive, selected target height cannot fit the locked head/transition length.',
   'body_X_blend_note':'If body X also changes, keep source-row x scale exactlys up througha and use smooth continuous X blend belowa. Variable row Xscale can curve diagonals; no face row may enter the blend.'
 },
 'characters':chars,'variant_overrides':variants,
 'diagnostics':'*_original_body_grid.jpg and *_variant_head_safety.jpg are source-only inspection visualizations; not deliverable sprites.'
}
(QA/'source_proportion_landmarks.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'saved':str(QA/'source_proportion_landmarks.json'),'normal_count':len(chars),'variant_count':len(variants),'common_head_ends':{c['character']:c['common_head_uniform_end_y'] for c in chars}},ensure_ascii=False))

