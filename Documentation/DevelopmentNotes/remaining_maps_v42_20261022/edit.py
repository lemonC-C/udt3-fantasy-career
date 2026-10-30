from pathlib import Path
import json,shutil,hashlib,os,uuid
R=Path(__file__).resolve().parent;P=Path('D:/unity/project/UDT3/UDT3');B=R/'baseline';B.mkdir(exist_ok=True)
def atomic(p,d):
 t=p.with_name(p.name+'.stage');assert not t.exists();t.write_bytes(d);os.replace(t,p);assert p.read_bytes()==d
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert not (B/'production_before.json').exists()
snapshot={str(p.relative_to(P)).replace('\\','/'):sha(p) for f in ('Assets','ProjectSettings','Packages') for p in (P/f).rglob('*') if p.is_file()};atomic(B/'production_before.json',json.dumps(snapshot).encode())
changed=[]
def edit(rel,fn):
 p=P/'Assets/_UDT3/Scripts'/rel;b=B/'source/Assets/_UDT3/Scripts'/rel;b.parent.mkdir(parents=True,exist_ok=True);assert not b.exists();shutil.copy2(p,b);old=p.read_text('utf-8');new=fn(old);assert new!=old;atomic(p,new.encode('utf-8'));changed.append(str(p.relative_to(P)).replace('\\','/'))
def map_edit(s):
 s=s.replace('int layoutVersion = 2','int layoutVersion = 3')
 s=s.replace('layoutVersion == 2 && IsDenseField(id)) return InBounds(x,y) && DenseLayout(id)[x,y]','UsesDetailedLayout(id,layoutVersion)) return InBounds(x,y) && DenseLayout(id,layoutVersion)[x,y]')
 s=s.replace('layoutVersion == 2 && IsDenseField(id)) return DensePath(id,x,y)','UsesDetailedLayout(id,layoutVersion)) return DensePath(id,x,y,layoutVersion)')
 s=s.replace('private static bool[,] DenseLayout(PreviewMapId id)','public static bool UsesDetailedLayout(PreviewMapId id,int layoutVersion) => IsKnownMap(id) && (layoutVersion == 3 || layoutVersion == 2 && IsDenseField(id));\n        private static readonly Dictionary<PreviewMapId,bool[,]> ExtendedLayouts = new Dictionary<PreviewMapId,bool[,]>();\n        private static bool[,] DenseLayout(PreviewMapId id,int layoutVersion)')
 s=s.replace('if(DenseLayouts.TryGetValue(id,out var cached))return cached;','// Version3 reuses the approved vegetation layout2 without changing a tile.\n            var layouts=IsDenseField(id)?DenseLayouts:ExtendedLayouts;\n            if(layouts.TryGetValue(id,out var cached))return cached;')
 s=s.replace('DenseLayouts.Add(id,result);return result;','layouts.Add(id,result);return result;')
 s=s.replace('private static bool DensePath(PreviewMapId id,int x,int y)','private static bool DensePath(PreviewMapId id,int x,int y,int layoutVersion)').replace('DenseLayout(id)[x,y]','DenseLayout(id,layoutVersion)[x,y]')
 return s
edit('ExplorationPreview/ExplorationPreviewMap.cs',map_edit)
edit('State/ExplorationMapState.cs',lambda s:s.replace('(layoutVersion != 1 && layoutVersion != 2)','(layoutVersion < 1 || layoutVersion > 3)'))
edit('State/ExplorationProgressState.cs',lambda s:s.replace('layoutVersion = 2, fieldId','layoutVersion = 3, fieldId'))
def input_edit(s):
 s=s.replace('            if (Time.realtimeSinceStartupAsDouble < nextStep) return;\n            nextStep = Time.realtimeSinceStartupAsDouble + .20;','            double now=Time.realtimeSinceStartupAsDouble;\n            if (now < nextStep || rendererView.IsVisualStepInFlight) return;\n            double step=rendererView.TileStepSeconds;\n            nextStep=nextStep>0 && now-nextStep<step ? nextStep+step : now+step;')
 return s
edit('UI/ManualExplorationMapView.cs',input_edit)
def renderer_edit(s):
 s=s.replace('= 2;\n        public Vector2 Position','= 3;\n        public Vector2 Position')
 s=s.replace('public float TileStepSeconds => Mathf.Max(VisualStepSeconds, 1f / Mathf.Clamp(walkingSpeed, 1, 8));','public float TileStepSeconds => 1f / Mathf.Clamp(walkingSpeed, 1, 8);\n        public bool IsVisualStepInFlight => visualStepActive && Time.unscaledTime-visualStepStarted < TileStepSeconds-.0001f;\n        [Header("플레이어 · 흰색 둥근 입체 인형")]\n        public bool useWhiteMannequin=true;\n        public Color mannequinColor=new Color(.96f,.955f,.93f,1);\n        [Range(.5f,1.5f)] public float mannequinScale=1;')
 s=s.replace('        private const float VisualStepSeconds = .14f;','        private Transform mannequinRoot,leftArm,rightArm,leftLeg,rightLeg;\n        private Material mannequinMaterial;\n        private readonly List<MeshRenderer> mannequinParts=new List<MeshRenderer>();\n        private float gaitWeight,gaitPhase;')
 s=s.replace('            playerArtwork.enabled = false;','            playerArtwork.enabled = false;\n            BuildWhiteMannequin();',1)
 s=s.replace('int layoutVersion = 2','int layoutVersion = 3').replace('layoutVersion != 1 && layoutVersion != 2','layoutVersion < 1 || layoutVersion > 3')
 s=s.replace('if(CurrentLayoutVersion==2 && ExplorationPreviewMap.IsDenseField(id))','if(ExplorationPreviewMap.UsesDetailedLayout(id,CurrentLayoutVersion) && !WaterArtworkActive)')
 # The water path retains its special shore-only placement rule; raise shore prop density for new version3.
 s=s.replace('if(hash%11==0 && activeTheme.tree!=null)','if(hash%(CurrentLayoutVersion==3?4:11)==0 && activeTheme.tree!=null)')
 s=s.replace('else if(hash%7==0 && activeTheme.rock!=null)','else if(hash%(CurrentLayoutVersion==3?5:7)==0 && activeTheme.rock!=null)')
 s=s.replace('bool treeAnchor=(x+(int)id)%2==0 && (y+(int)id/2)%2==0;','var biome=ExplorationPreviewMap.Definition(id).Biome;\n            int spacing=biome==PreviewBiome.Village||biome==PreviewBiome.CastleSquare?4:\n                biome==PreviewBiome.Pasture||biome==PreviewBiome.Forest||biome==PreviewBiome.Cliff?2:3;\n            bool treeAnchor=(x+(int)id)%spacing==0 && (y+(int)id/2)%spacing==0;')
 s=s.replace('if(input.sqrMagnitude<.0001f||reviewStepCooldown>.0001f)return;','if(input.sqrMagnitude<.0001f||reviewStepCooldown>.0001f||IsVisualStepInFlight)return;')
 s=s.replace('/VisualStepSeconds','/TileStepSeconds').replace('Vector2.Lerp(visualStepFrom,Position,t*t*(3-2*t))','Vector2.Lerp(visualStepFrom,Position,t)').replace('VisualStepSeconds*.5f','TileStepSeconds*.5f')
 s=s.replace('            var frames=ArtworkActive?activeTheme.playerFrames:null;','            if(mannequinRoot!=null)mannequinRoot.gameObject.SetActive(useWhiteMannequin);\n            if(useWhiteMannequin && mannequinRoot!=null)\n            {\n                playerBody.enabled=playerHead.enabled=playerArtwork.enabled=false;\n                AnimateWhiteMannequin();return;\n            }\n            var frames=ArtworkActive?activeTheme.playerFrames:null;')
 anchor='        private void UpdateRoute()'
 addition='''        private void BuildWhiteMannequin()
        {
            var shader=Shader.Find("UDT3/Exploration/WhiteMannequin");
            if(shader==null)throw new System.InvalidOperationException("흰색 인형 셰이더가 없습니다.");
            mannequinMaterial=new Material(shader){name="흰색 인형 · 공용 재질"};generated.Add(mannequinMaterial);
            mannequinRoot=new GameObject("흰색 인형 · 머리와 둥근 팔다리").transform;mannequinRoot.SetParent(player.transform,false);
            if(EmbeddedMode)mannequinRoot.gameObject.layer=EmbeddedLayer;
            MannequinPart("둥근 머리",PrimitiveType.Sphere,mannequinRoot,new Vector3(0,1.02f,0),new Vector3(.31f,.31f,.31f));
            MannequinPart("목",PrimitiveType.Capsule,mannequinRoot,new Vector3(0,.84f,0),new Vector3(.09f,.065f,.09f));
            MannequinPart("몸통",PrimitiveType.Capsule,mannequinRoot,new Vector3(0,.64f,0),new Vector3(.19f,.23f,.16f));
            leftArm=MannequinJoint("왼팔",new Vector3(-.16f,.78f,0));rightArm=MannequinJoint("오른팔",new Vector3(.16f,.78f,0));
            MannequinPart("왼팔 둥근 막대",PrimitiveType.Capsule,leftArm,new Vector3(0,-.18f,0),new Vector3(.085f,.22f,.085f));
            MannequinPart("오른팔 둥근 막대",PrimitiveType.Capsule,rightArm,new Vector3(0,-.18f,0),new Vector3(.085f,.22f,.085f));
            leftLeg=MannequinJoint("왼다리",new Vector3(-.07f,.45f,0));rightLeg=MannequinJoint("오른다리",new Vector3(.07f,.45f,0));
            MannequinPart("왼다리 둥근 막대",PrimitiveType.Capsule,leftLeg,new Vector3(0,-.20f,0),new Vector3(.105f,.22f,.105f));
            MannequinPart("오른다리 둥근 막대",PrimitiveType.Capsule,rightLeg,new Vector3(0,-.20f,0),new Vector3(.105f,.22f,.105f));
        }
        private Transform MannequinJoint(string title,Vector3 position)
        {
            var joint=new GameObject(title).transform;joint.SetParent(mannequinRoot,false);joint.localPosition=position;
            if(EmbeddedMode)joint.gameObject.layer=EmbeddedLayer;return joint;
        }
        private void MannequinPart(string title,PrimitiveType type,Transform parent,Vector3 position,Vector3 scale)
        {
            var part=GameObject.CreatePrimitive(type);part.name=title;part.transform.SetParent(parent,false);part.transform.localPosition=position;part.transform.localScale=scale;
            if(EmbeddedMode)part.layer=EmbeddedLayer;
            var collider=part.GetComponent<Collider>();collider.enabled=false;DestroyOwned(collider);
            var renderer=part.GetComponent<MeshRenderer>();renderer.sharedMaterial=mannequinMaterial;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;mannequinParts.Add(renderer);
        }
        private void AnimateWhiteMannequin()
        {
            float dt=Mathf.Min(Time.unscaledDeltaTime,.1f);gaitWeight=Mathf.MoveTowards(gaitWeight,visualStepActive?1:0,dt*10);
            gaitPhase+=dt/Mathf.Max(.05f,TileStepSeconds)*Mathf.PI;
            float swing=Mathf.Sin(gaitPhase)*28*gaitWeight;
            mannequinRoot.localScale=Vector3.one*mannequinScale;
            mannequinRoot.localPosition=new Vector3(0,Mathf.Abs(Mathf.Sin(gaitPhase))*.018f*gaitWeight,0);
            mannequinRoot.localRotation=Quaternion.Euler(0,playerDirection==1?75:playerDirection==2?-75:playerDirection==3?180:0,0);
            leftLeg.localRotation=Quaternion.Euler(swing,0,-3);rightLeg.localRotation=Quaternion.Euler(-swing,0,3);
            leftArm.localRotation=Quaternion.Euler(-swing*.8f,0,-12);rightArm.localRotation=Quaternion.Euler(swing*.8f,0,12);
            mannequinMaterial.SetColor("_Color",mannequinColor);
            int order=FeetOrder(visualPosition.y)+1;foreach(var part in mannequinParts)part.sortingOrder=order;
            playerShadow.transform.localPosition=new Vector3(0,.015f,.02f);playerShadow.transform.localScale=new Vector3(.48f,.15f,1);playerShadow.sortingOrder=order-1;
        }
'''
 assert anchor in s;s=s.replace(anchor,addition+anchor);return s
edit('ExplorationPreview/ExplorationTilemapPreview.cs',renderer_edit)
shader='''Shader "UDT3/Exploration/WhiteMannequin"
{
 Properties { _Color("흰색 인형 색",Color)=(.96,.955,.93,1) }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
  Pass
  {
   Tags { "LightMode"="Universal2D" }
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Back
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct Attributes { float4 positionOS:POSITION;float3 normalOS:NORMAL; };
   struct Varyings { float4 positionCS:SV_POSITION;float3 normalWS:TEXCOORD0; };
   CBUFFER_START(UnityPerMaterial)
    half4 _Color;
   CBUFFER_END
   Varyings vert(Attributes v){Varyings o;o.positionCS=TransformObjectToHClip(v.positionOS.xyz);o.normalWS=TransformObjectToWorldNormal(v.normalOS);return o;}
   half4 frag(Varyings i):SV_Target
   {
    float diffuse=saturate(dot(normalize(i.normalWS),normalize(float3(-.5,.75,-1))));
    return half4(_Color.rgb*(.64+.36*diffuse),_Color.a);
   }
   ENDHLSL
  }
 }
}
'''
rel='Assets/_UDT3/Art/Exploration/WhiteMannequin.shader';p=P/rel;assert not p.exists();atomic(p,shader.encode());atomic(Path(str(p)+'.meta'),('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\nShaderImporter:\n  externalObjects: {}\n  defaultTextures: []\n  nonModifiableTextures: []\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n').encode())
atomic(R/'changes.json',json.dumps({'sources':changed,'newFiles':[rel,rel+'.meta']},indent=2).encode())
print('Remaining layouts,shared timing/linear glide and native white mannequin implemented; original sources backed up.')
