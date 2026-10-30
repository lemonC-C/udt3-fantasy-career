/* Review-only animation renderer. Source images are immutable RGBA textures. */
(() => {
  const gpu=document.createElement('canvas');
  const gl=gpu.getContext('webgl',{alpha:true,premultipliedAlpha:false,preserveDrawingBuffer:true,antialias:true});
  if(!gl)throw Error('WebGL을 사용할 수 없습니다.');
  const vertexSource='attribute vec2 pos;varying vec2 uv;void main(){uv=pos*.5+.5;gl_Position=vec4(pos,0.,1.);}';
  const buffer=gl.createBuffer();gl.bindBuffer(gl.ARRAY_BUFFER,buffer);gl.bufferData(gl.ARRAY_BUFFER,new Float32Array([-1,-1,1,-1,-1,1,-1,1,1,-1,1,1]),gl.STATIC_DRAW);
  const programs=new Map(),textures=new Map(),images=new Map();let serial=0;
  const f=v=>Number(v??0).toFixed(8);
  const vec=a=>`vec2(${f(a[0])},${f(a[1])})`;
  function compile(type,src){const s=gl.createShader(type);gl.shaderSource(s,src);gl.compileShader(s);if(!gl.getShaderParameter(s,gl.COMPILE_STATUS))throw Error(gl.getShaderInfoLog(s));return s;}
  function setup(config){
    if(programs.has(config.id))return programs.get(config.id);
    const lines=[];
    for(const r of config.regions??[]){
      const c=vec(r.c),radius=vec(r.r),pivot=vec(r.pivot??r.c);
      const gate=r.fixedFromY!=null?`*(1.-smoothstep(${f(r.fixedFromY-40)},${f(r.fixedFromY)},p.y))`:'';
      const mask=r.maskGLSL?`*clamp((${r.maskGLSL}),0.,1.)`:'';
      const wave=`(sin(phase*${f(r.cycles??2)}+${f(r.phase??0)})-sin(${f(r.phase??0)}))`;
      lines.push(`{float w=blob(p,${c},${radius})${gate}${mask};vec2 q=p-${pivot};d+=(${vec(r.move??[0,0])}+vec2(-q.y,q.x)*${f(r.rotate??0)})*${wave}*w;}`);
    }
    const mapping=config.shaderBody?`vec2 p=point;${config.shaderBody}return p;`:`vec2 p=point;vec2 d=vec2(0.);${lines.join('\n')}return point-d*strength;`;
    const source=`precision highp float;varying vec2 uv;uniform sampler2D art;uniform float phase;uniform float strength;
      float blob(vec2 p,vec2 c,vec2 r){vec2 q=(p-c)/r;float dd=dot(q,q);float w=exp(-2.*dd)*(1.-smoothstep(2.,2.5,dd));return w<.01?0.:w;}
      ${config.shaderHelpers??''}
      vec2 mapping(vec2 point){${mapping}}
      void main(){vec2 size=${vec(config.size)};vec2 p=(vec2(uv.x,1.-uv.y)*size-size*.5)/${f(config.scale??.9)}+size*.5;
      vec2 s=mapping(p);${config.shaderBody?'s=mix(p,s,strength);':''}
      vec2 t=vec2(s.x/size.x,1.-s.y/size.y);if(t.x<0.||t.y<0.||t.x>1.||t.y>1.)gl_FragColor=vec4(0.);else gl_FragColor=texture2D(art,t);}`;
    const program=gl.createProgram();const vs=compile(gl.VERTEX_SHADER,vertexSource),fs=compile(gl.FRAGMENT_SHADER,source);
    gl.attachShader(program,vs);gl.attachShader(program,fs);gl.linkProgram(program);gl.deleteShader(vs);gl.deleteShader(fs);
    if(!gl.getProgramParameter(program,gl.LINK_STATUS))throw Error(config.id+': '+gl.getProgramInfoLog(program));
    const entry={program,pos:gl.getAttribLocation(program,'pos'),phase:gl.getUniformLocation(program,'phase'),strength:gl.getUniformLocation(program,'strength')};programs.set(config.id,entry);return entry;
  }
  function ensure(id){
    if(images.has(id))return images.get(id);
    const promise=new Promise((resolve,reject)=>{const img=new Image();img.onload=()=>resolve(img);img.onerror=()=>reject(Error(id+': 이미지를 불러오지 못했습니다.'));img.src=ACTIVITY_IMAGES[id];});
    images.set(id,promise);return promise;
  }
  function textureFor(id,img){
    if(textures.has(id)){const e=textures.get(id);e.used=++serial;return e.texture;}
    if(textures.size>=8){const [key,entry]=[...textures.entries()].sort((a,b)=>a[1].used-b[1].used)[0];gl.deleteTexture(entry.texture);textures.delete(key);}
    const t=gl.createTexture();gl.bindTexture(gl.TEXTURE_2D,t);gl.pixelStorei(gl.UNPACK_FLIP_Y_WEBGL,true);gl.texImage2D(gl.TEXTURE_2D,0,gl.RGBA,gl.RGBA,gl.UNSIGNED_BYTE,img);
    gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MIN_FILTER,gl.LINEAR);gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MAG_FILTER,gl.LINEAR);gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_S,gl.CLAMP_TO_EDGE);gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_T,gl.CLAMP_TO_EDGE);
    textures.set(id,{texture:t,used:++serial});return t;
  }
  function steam(ctx,c,t,width,height,strength){
    if(!c.steam||strength===0)return;ctx.save();const scale=c.scale??.9;ctx.scale(width/c.size[0],height/c.size[1]);ctx.translate(c.size[0]*.5,c.size[1]*.5);ctx.scale(scale,scale);ctx.translate(-c.size[0]*.5,-c.size[1]*.5);
    for(const [x,y,offset] of c.steam)for(let k=0;k<3;k++){const age=((t/3+k/3+offset)%1+1)%1,alpha=Math.sin(Math.PI*age)*.48;const yy=y-12-age*78,sway=Math.sin(t/6*Math.PI*2+age*3+k)*7,len=18+age*20;ctx.beginPath();ctx.moveTo(x+sway,yy);ctx.bezierCurveTo(x+sway-10,yy-len*.32,x+sway+10,yy-len*.68,x+sway+2,yy-len);ctx.strokeStyle=`rgba(147,162,186,${alpha})`;ctx.lineWidth=2.9;ctx.lineCap='round';ctx.stroke();}ctx.restore();
  }
  function draw(config,img,canvas,t,strength=1){
    const {width,height}=canvas;if(gpu.width!==width||gpu.height!==height){gpu.width=width;gpu.height=height;}
    const p=setup(config);gl.useProgram(p.program);gl.bindBuffer(gl.ARRAY_BUFFER,buffer);gl.enableVertexAttribArray(p.pos);gl.vertexAttribPointer(p.pos,2,gl.FLOAT,false,0,0);
    gl.activeTexture(gl.TEXTURE0);gl.bindTexture(gl.TEXTURE_2D,textureFor(config.id,img));
    gl.uniform1f(p.phase,((t%6+6)%6)/6*Math.PI*2);gl.uniform1f(p.strength,strength);gl.viewport(0,0,width,height);gl.clearColor(0,0,0,0);gl.clear(gl.COLOR_BUFFER_BIT);gl.drawArrays(gl.TRIANGLES,0,6);
    const ctx=canvas.getContext('2d');ctx.clearRect(0,0,width,height);ctx.drawImage(gpu,0,0);steam(ctx,config,((t%6+6)%6),width,height,strength);
  }
  window.ActivityMotion={ensure,draw,setup,textureCount:()=>textures.size};
})();
