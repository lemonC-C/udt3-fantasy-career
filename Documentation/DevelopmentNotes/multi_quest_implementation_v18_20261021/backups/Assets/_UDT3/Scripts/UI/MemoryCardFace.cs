using System;
using UnityEngine;
using UDT3.Core;

namespace UDT3.UI
{
    /// <summary>The same parchment, artwork and engraving layout in storage and combat.</summary>
    public static class MemoryCardFace
    {
        public static void Draw(Rect bounds,string title,CombatVector values,Sprite art,float scale,bool registered,
            Action<string,Rect,Color,bool> ornament,Action<string,string,Rect,int,Color> label,Action<Rect,Sprite> artwork)
        {
            float w=bounds.width,h=bounds.height,inset=Mathf.Max(2,2.5f*scale);
            var ink=new Color(.28f,.21f,.15f);var gold=new Color(.65f,.49f,.26f);
            Rect R(float x,float y,float width,float height)=>new Rect(bounds.x+x,bounds.y+y,width,height);
            ornament("Parchment",R(inset,inset,w-2*inset,h-2*inset),new Color(.98f,.94f,.84f),false);
            float pad=inset+3*scale,header=h*.19f,footer=h*.27f,artY=header,artH=h-header-footer;
            var artRect=R(pad,artY,w-2*pad,artH);
            if(art!=null)artwork(artRect,art);
            else ornament("Unassigned Artwork",artRect,new Color(.88f,.82f,.69f),false);
            ornament("Upper Engraved Rule",R(pad,header-2*scale,w-2*pad,Mathf.Max(1,scale)),gold,false);
            ornament("Lower Engraved Rule",R(pad,h-footer,w-2*pad,Mathf.Max(1,scale)),gold,false);
            label("Card Name",title,R(pad,inset,w-2*pad,header-inset-2*scale),13,ink);
            float col=(w-2*pad)/3,labelY=h-footer+4*scale;
            string[] names={"실행","통찰","연결"};int[] numbers={values.Execution,values.Insight,values.Connection};
            for(int i=0;i<3;i++)
            {
                label("Axis "+i,names[i],R(pad+i*col,labelY,col,footer*.34f),10,ink);
                label("Value "+i,numbers[i].ToString(),R(pad+i*col,labelY+footer*.34f,col,footer*.4f),14,ink);
            }
            float d=3*scale;
            foreach(float x in new[]{inset+2*scale,w-inset-2*scale-d})
                foreach(float y in new[]{inset+2*scale,h-inset-2*scale-d})
                    ornament("Corner Engraving",R(x,y,d,d),gold,true);
            if(registered)
            {
                float badgeH=14*scale;var badge=R(pad,artY+artH-badgeH,w-2*pad,badgeH);
                ornament("Registered Ribbon",badge,new Color(.24f,.29f,.22f,.92f),false);
                label("Registered Label","등록카드",badge,10,new Color(1,.96f,.83f));
            }
        }
    }
}
