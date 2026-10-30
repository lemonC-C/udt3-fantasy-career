from pathlib import Path
p=Path('D:/unity/project/UDT3/UDT3/Assets/_UDT3/Scripts/UI/DialogueVisuals.cs')
s=p.read_text(encoding='utf-8')
s=s.replace('if(kind==0||kind==3)a=Mathf.Clamp01(2.5f-Mathf.Abs(radius-39));','if(kind==3)a=Mathf.Clamp01(2.5f-Mathf.Abs(radius-39));')
a='if(kind==0)a=Mathf.Max(a,Line(v,new Vector2(39,31),new Vector2(60,48),3),Line(v,new Vector2(60,48),new Vector2(39,65),3));'
b='''if(kind==0){
     // Auto: central A enclosed by a circular arrow, matching the approved reference silhouette.
     float angle=Mathf.Atan2(v.y-48,v.x-48)*Mathf.Rad2Deg;if(angle<0)angle+=360;
     if(angle>=32&&angle<=330)a=Mathf.Clamp01(2.7f-Mathf.Abs(radius-37));
     a=Mathf.Max(a,Line(v,new Vector2(80,67),new Vector2(72,68),2.7f),Line(v,new Vector2(80,67),new Vector2(82,76),2.7f));
     a=Mathf.Max(a,Line(v,new Vector2(35,31),new Vector2(48,66),3),Line(v,new Vector2(48,66),new Vector2(61,31),3));
     a=Mathf.Max(a,Line(v,new Vector2(40,44),new Vector2(56,44),2.7f));
    }'''
assert a in s;s=s.replace(a,b);p.write_text(s,encoding='utf-8')
print('Auto icon changed to circular arrow with central A')
