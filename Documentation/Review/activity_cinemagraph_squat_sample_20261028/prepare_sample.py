from pathlib import Path
import re

ROOT=Path(__file__).resolve().parent
PREVIOUS=ROOT.parent/'activity_cinemagraph_sample_20261028'
html=(PREVIOUS/'sample.template.html').read_text(encoding='utf-8')
replacements={
    '차 한잔 · 활동 애니메이션 샘플':'스쿼트 · 활동 애니메이션 샘플',
    'ACTIVITY MOTION STUDY · 01':'ACTIVITY MOTION STUDY · 02',
    '디모데와 차 한잔':'개인수련 · 체력 훈련',
    '원래 그림에 작은 손짓과 고개 움직임, 찻잔의 김을 더한 6초 반복 샘플입니다.':'앉았다 올라오는 동작이 분명하게 보이도록 만든 스쿼트 반복 샘플입니다.',
    '두 익명 인물이 차를 나누는 기존 결과 그림':'매트 위에서 스쿼트하는 익명 인물의 기존 결과 그림',
    '찻잔의 김과 작은 손짓이 반복되는 애니메이션':'발과 매트를 고정하고 상체가 올라갔다 내려오는 스쿼트 애니메이션',
    '살짝 끄덕이는 고개 · 작은 손짓 · 천천히 피어오르는 김':'3초에 한 번 앉았다 올라오기 · 팔과 상체 연동 · 발과 매트 고정',
    'const LOOP=6,W=1672,H=941;':'const LOOP=6,W=1672,H=940;'
}
for old,new in replacements.items():
    if old not in html: raise ValueError(old)
    html=html.replace(old,new)
html=html.replace('object-fit:contain}.stage.dark','object-fit:contain}.stage img{transform:scale(.87)}.stage.dark')
fragment='''precision highp float;varying vec2 uv;uniform sampler2D art;uniform float phase;
float upperWeight(float y){return 1.-smoothstep(550.,724.,y);}
void main(){
vec2 size=vec2(1672.,940.);
vec2 p=vec2(uv.x,1.-uv.y)*size;
// Keep the head clear of the frame while allowing a visible 66px rise.
p=(p-size*.5)/.87+size*.5;
float lift=(1.-cos(phase*2.))*.5;
vec2 s=p;
// Invert the vertical deformation, preserving the head shape and planted feet.
for(int i=0;i<12;i++){s.y=p.y+66.*lift*upperWeight(s.y);}
float w=upperWeight(s.y);
s.x=p.x+sin(phase*2.)*4.*w;
// Add a small forward tilt at the bottom of the squat; the neck blends out.
float head=1.-smoothstep(414.,478.,s.y);
float angle=sin(phase*2.)*.014*head;
vec2 q=s-vec2(820.,472.);
s+=vec2(q.y,-q.x)*angle;
vec2 t=vec2(s.x/size.x,1.-s.y/size.y);
if(t.x<0.||t.y<0.||t.x>1.||t.y>1.)gl_FragColor=vec4(0.);else gl_FragColor=texture2D(art,t);
}'''
html,n=re.subn(r'precision highp float;.*?\n\}`\)\);',lambda m:fragment+'`));',html,count=1,flags=re.S)
if n!=1: raise ValueError('fragment replacement failed')
html,n=re.subn(r'function steam\(.*?\nfunction render\(t\)\{.*?\nfunction tick',
'''function render(t){if(!isReady)return;const phase=(t%LOOP)/LOOP*Math.PI*2;gl.uniform1f(phaseLoc,phase);gl.viewport(0,0,gpu.width,gpu.height);gl.clearColor(0,0,0,0);gl.clear(gl.COLOR_BUFFER_BIT);gl.drawArrays(gl.TRIANGLES,0,6);ctx.clearRect(0,0,scene.width,scene.height);ctx.drawImage(gpu,0,0);}
function tick''',html,count=1,flags=re.S)
if n!=1: raise ValueError('render replacement failed')
(ROOT/'sample.template.html').write_text(html,encoding='utf-8')
build=(PREVIOUS/'build_sample.py').read_text(encoding='utf-8')
build=build.replace('ART_REST_FRIEND_TEA.png','ACT_TRAIN_SELF_STAMINA_BASIC.png').replace('디모데와 차 한잔','개인수련 체력 스쿼트').replace('tea_loop','squat_loop').replace('Original RGBA texture, local WebGL deformation and procedural steam; no generated video','Original RGBA texture, local WebGL squat deformation with fixed feet and mat; no generated video')
(ROOT/'build_sample.py').write_text(build,encoding='utf-8')
print('Prepared one additional squat scene. Previous tea sample is unchanged.')
