from pathlib import Path
root=Path('D:/CodexData/temp/UDT3-Prologue-20261014/Assets/_UDT3/Scripts')
p=root/'UI/MemoryDeckView.cs'
s=p.read_text(encoding='utf-8-sig')
start=s.index('        private void DecorateCard(')
end=s.index('        private void Rebuild(',start)
s=s[:start]+'''        private void DecorateCard(RectTransform r,CapturedMemory card,bool registered){
            MemoryCardFace.Draw(new Rect(0,0,r.sizeDelta.x,r.sizeDelta.y),Title(card.CardId),card.Imprint,MemoryCardLibrary.Artwork(card.CardId),scale,registered,
                (name,area,color,diamond)=>{var image=Ornament(name,r,area.x,area.y,area.width,area.height,color);if(diamond)image.rectTransform.localEulerAngles=new Vector3(0,0,45);},
                (name,value,area,size,color)=>CardLabel(name,r,value,area.x,area.y,area.width,area.height,size,color),
                (area,art)=>{
                    var artFrame=Detail("Card Artwork",r,area.x,area.y,area.width,area.height);var image=artFrame.gameObject.AddComponent<RawImage>();image.texture=art.texture;image.raycastTarget=false;
                    float source=(float)art.texture.width/art.texture.height,target=area.width/area.height;
                    image.uvRect=source>target?new Rect((1-target/source)*.5f,0,target/source,1):new Rect(0,(1-source/target)*.5f,1,source/target);
                    image.color=new Color(1,.97f,.91f);
                });
        }
'''+s[end:]
p.write_text(s,encoding='utf-8')
p=root/'Debug/MemoryCombatPlayTest.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('float width=size.x<900?148:174,height=size.x<900?132:170;','float width=size.x<900?132:148,height=width*1.5f;')
start=s.index('            var old=GUI.contentColor; if(used)')
end=s.index('\n        private void DrawOutcome()',start)
s=s[:start]+'''            DrawMemoryCardFace(rect,card,used);
            if(Event.current.type==EventType.Repaint)RenderedCardCount++;
            visualScope?.Dispose();
        }
'''+s[end:]
p.write_text(s,encoding='utf-8')
