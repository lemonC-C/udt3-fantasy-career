using System;using System.IO;using System.Text;using System.Collections.Generic;
public static class FirstBattleGrowth {
public sealed class Card {public string Id,Owner;public int Mode,Energy,Fatigue,Gold,Efficiency,Gate;public int[] Xp;public Card(string id,int mode,string owner,int[] xp,int energy,int fatigue,int gold,int efficiency,int gate){Id=id;Mode=mode;Owner=owner;Xp=xp;Energy=energy;Fatigue=fatigue;Gold=gold;Efficiency=efficiency;Gate=gate;}}
public static Card[] Cards={new Card("ACT_WORK_HERBALIST_DRY_HERBS",1,"NPC_HERBALIST",new int[]{0,0,0,0,10,0,0,0,0},23,6,12,4,4),
new Card("ACT_WORK_TAILOR_MENDING_ASSIST",1,"NPC_TAILOR",new int[]{0,0,10,0,0,0,0,0,0},23,5,12,2,4),
new Card("ACT_WORK_STOREKEEPER_DELIVERY_SORT",1,"NPC_STOREKEEPER",new int[]{0,0,0,0,0,10,0,0,0},23,7,13,5,4),
new Card("ACT_WORK_MERCHANT_STALL_ASSIST",1,"NPC_MERCHANT",new int[]{0,0,0,0,0,10,0,0,0},23,6,13,5,4),
new Card("ACT_WORK_INNKEEPER_ROOM_TABLE_PREP",1,"NPC_INNKEEPER",new int[]{0,0,0,0,0,0,10,0,0},23,6,12,6,4),
new Card("ACT_WORK_MUSICIAN_PERFORMANCE_PREP",1,"NPC_MUSICIAN",new int[]{0,0,0,0,0,0,0,0,10},23,4,11,8,4),
new Card("ACT_WORK_SCRIBE_DOCUMENT_COPY",1,"NPC_SCRIBE",new int[]{0,0,0,10,0,0,0,0,0},23,4,11,3,4),
new Card("ACT_WORK_BLACKSMITH_COLD_HORSESHOE_SORT",1,"NPC_BLACKSMITH",new int[]{0,0,10,0,0,0,0,0,0},23,8,14,2,4),
new Card("ACT_TRAIN_SELF_STAMINA_BASIC",0,"",new int[]{4,2,0,0,0,2,0,0,0},18,4,0,-1,0),
new Card("ACT_TRAIN_SELF_KNOWLEDGE_BASIC",0,"",new int[]{0,0,0,4,2,0,0,0,2},18,4,0,-1,1),
new Card("ACT_TRAIN_SELF_AGILITY_BASIC",0,"",new int[]{2,4,0,0,0,0,0,0,2},18,4,0,-1,0),
new Card("ACT_TRAIN_SELF_CRAFT_BASIC",0,"",new int[]{0,0,4,0,2,0,0,0,2},18,4,0,-1,0),
new Card("ACT_TRAIN_SELF_OBSERVATION_BASIC",0,"",new int[]{0,0,0,0,4,0,2,0,2},18,4,0,-1,1),
new Card("ACT_TRAIN_SELF_EMPATHY_BASIC",0,"",new int[]{0,0,0,2,2,0,4,0,0},18,4,0,-1,2),
new Card("ACT_TRAIN_SELF_CREATIVITY_BASIC",0,"",new int[]{0,0,0,2,0,2,0,0,4},18,4,0,-1,0),
new Card("ACT_REST_HOME",4,"",new int[]{0,0,0,0,0,0,0,0,0},0,-50,0,-1,0),
new Card("ACT_VISIT_CHIEF",3,"NPC_CHIEF",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_GUARD",3,"NPC_GUARD",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_SCRIBE",3,"NPC_SCRIBE",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_STOREKEEPER",3,"NPC_STOREKEEPER",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_MERCHANT",3,"NPC_MERCHANT",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_HERBALIST",3,"NPC_HERBALIST",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_INNKEEPER",3,"NPC_INNKEEPER",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_BLACKSMITH",3,"NPC_BLACKSMITH",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_TAILOR",3,"NPC_TAILOR",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_INSTRUCTOR",3,"NPC_INSTRUCTOR",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_HUNTER",3,"NPC_HUNTER",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_MUSICIAN",3,"NPC_MUSICIAN",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_VISIT_COACHMAN",3,"NPC_COACHMAN",new int[]{0,0,0,0,0,0,0,0,0},10,2,0,-1,0),
new Card("ACT_LEARN_HERBALIST_IDENTIFY_HERBS",2,"NPC_HERBALIST",new int[]{0,0,0,0,20,0,0,0,0},24,6,-60,-1,3),
new Card("ACT_LEARN_BLACKSMITH_FORGE_RING",2,"NPC_BLACKSMITH",new int[]{0,0,20,0,0,0,0,0,0},24,6,-60,-1,3),
new Card("ACT_LEARN_TAILOR_MAKE_TRAVEL_BAG",2,"NPC_TAILOR",new int[]{0,0,0,0,0,0,0,0,20},24,6,-60,-1,3),
new Card("ACT_LEARN_GUARD_PATROL_ROUTE",2,"NPC_GUARD",new int[]{0,20,0,0,0,0,0,0,0},24,6,-60,-1,3),
new Card("ACT_LEARN_STOREKEEPER_LOGISTICS",2,"NPC_STOREKEEPER",new int[]{0,0,0,0,0,20,0,0,0},24,6,-60,-1,3),
new Card("ACT_LEARN_COACHMAN_CART_ROUTE",2,"NPC_COACHMAN",new int[]{0,20,0,0,0,0,0,0,0},24,6,-60,-1,3),
new Card("ACT_LEARN_MERCHANT_TRADE_JUDGMENT",2,"NPC_MERCHANT",new int[]{0,0,0,0,0,20,0,0,0},24,6,-60,-1,3),
new Card("ACT_LEARN_INSTRUCTOR_STAMINA_BASIC",2,"NPC_INSTRUCTOR",new int[]{20,0,0,0,0,0,0,0,0},24,6,-60,-1,0),
new Card("ACT_LEARN_HUNTER_READ_TRACKS",2,"NPC_HUNTER",new int[]{0,0,0,0,20,0,0,0,0},24,6,-60,-1,3),
new Card("ACT_LEARN_INNKEEPER_GUEST_OPERATIONS",2,"NPC_INNKEEPER",new int[]{0,0,0,0,0,0,20,0,0},24,6,-60,-1,3),
new Card("ACT_LEARN_MUSICIAN_COMPOSE_PERFORMANCE",2,"NPC_MUSICIAN",new int[]{0,0,0,0,0,0,0,0,20},24,6,-60,-1,3),
new Card("ACT_LEARN_SCRIBE_COMPARE_RECORDS",2,"NPC_SCRIBE",new int[]{0,0,0,20,0,0,0,0,0},24,6,-60,-1,3)};
static int[] lookup=BuildLookup();static int[] BuildLookup(){int[] r=new int[1001];for(int n=0;n<r.Length;n++){int v=10,left=n;while(v<100&&left>=8+(v-10)/2){left-=8+(v-10)/2;v++;}r[n]=v;}return r;}
public static int Value(int xp){return lookup[xp];}
public static int[] Axes(int[] xp){int[] a=new int[3];for(int k=0;k<3;k++)a[k]=(Value(xp[k*3])+Value(xp[k*3+1])+Value(xp[k*3+2])+15)/30;return a;}
static int Budget(int f){return 100-(f>=80?30:f>=60?20:f>=30?10:0);}
static bool Eligible(Card c,HashSet<string> visited,bool talked,int h){if(c.Gate==1||c.Gate==3)return false;if(c.Gate==2)return talked;if(c.Mode==1)return h>0&&visited.Contains(c.Owner);return true;}
static int Weight(int mode,int policy){int[,] weights={{1,1,1,1,1},{1,1,1,1,1},{16,1,2,1,1},{2,12,2,1,1},{12,1,8,1,1}};return weights[policy,mode];}
static Card Choose(List<Card> choices,int policy,Random random){if(policy==1)return choices[random.Next(choices.Count)];int[] cnt=new int[5];foreach(var c in choices)cnt[c.Mode]++;int sum=0;for(int i=0;i<5;i++)if(cnt[i]>0)sum+=Weight(i,policy);int n=random.Next(sum),mode=0;for(;mode<5;mode++){if(cnt[mode]==0)continue;if(n<Weight(mode,policy))break;n-=Weight(mode,policy);}var candidates=choices.FindAll(c=>c.Mode==mode);if(policy==4&&(mode==0||mode==1)){int best=-1;foreach(var c in candidates){int score=c.Xp[0]+c.Xp[1]+c.Xp[2];if(score>best)best=score;}candidates=candidates.FindAll(c=>c.Xp[0]+c.Xp[1]+c.Xp[2]==best);}return candidates[random.Next(candidates.Count)];}
static void Execute(Card c,int[] xp,ref int gold,ref int fatigue){int gain=c.Gold;if(c.Mode==1){int val=Value(xp[c.Efficiency]);int tier=val>=80?4:val>=60?3:val>=40?2:val>=20?1:0;gain=(gain*(100+5*tier)+50)/100;}gold+=gain;if(gold<0)throw new Exception("negative gold");fatigue=Math.Max(0,Math.Min(100,fatigue+c.Fatigue));for(int i=0;i<9;i++)xp[i]+=c.Xp[i];}
public static int[] Run(int policy,Random random,out string planText,out int[] monthly,out int[] modeCounts,out int finalGold,out int finalFatigue){int[] xp=new int[9];int gold=0,fatigue=0;var visits=new HashSet<string>();bool talked=false;var history=new List<string>();monthly=new int[27];modeCounts=new int[5];for(int h=0;h<6;h++){if(h==1)gold+=60;int energy=Budget(fatigue),reservedGold=0;var plan=new List<Card>();bool visitFirst=random.Next(2)==0;for(int slot=0;slot<4;slot++){var opts=new List<Card>();foreach(var c in Cards){if(!Eligible(c,visits,talked,h)||c.Energy>energy||Math.Max(0,-c.Gold)>gold-reservedGold)continue;if(h==0&&slot<2){bool mustVisit=slot==(visitFirst?0:1);if(mustVisit){if(c.Mode!=3||!Array.Exists(Cards,w=>w.Mode==1&&w.Owner==c.Owner))continue;}else if(c.Mode!=0)continue;}if(h==1&&slot<2&&c.Mode!=(slot==0?1:2))continue;opts.Add(c);}if(opts.Count==0)throw new Exception("no plan options");var picked=Choose(opts,policy,random);plan.Add(picked);energy-=picked.Energy;reservedGold+=Math.Max(0,-picked.Gold);}
 foreach(var c in plan){Execute(c,xp,ref gold,ref fatigue);history.Add(c.Id);modeCounts[c.Mode]++;if(c.Mode==3){visits.Add(c.Owner);talked=true;}}
 if(h%2==1)for(int i=0;i<9;i++)monthly[(h/2)*9+i]=Value(xp[i]);}
 planText=string.Join("|",history);finalGold=gold;finalFatigue=fatigue;return xp;}
public static void ExecuteSimulation(string folder){Directory.CreateDirectory(folder);var csv=new StringBuilder("policy,n,any2,execution2,insight2,connection2,axis3,meanE,meanI,meanC,minFinalStat,maxFinalStat,meanComposure,meanGold,meanFatigue,train,work,learn,visit,rest\n");var examples=new StringBuilder("policy,axes,values,xp,gold,fatigue,plan\n");var months=new StringBuilder("policy,month,stat,min,max,mean\n");for(int p=0;p<5;p++){var rng=new Random(20261015+p);int n=100000,hit=0,three=0,min=100,max=10;int[] hits=new int[3];long[] sums=new long[3],counts=new long[5];long composure=0,goldSum=0,fatigueSum=0;long[] msum=new long[27];int[] mmin=new int[27],mmax=new int[27];for(int j=0;j<27;j++)mmin[j]=100;bool saved=false;for(int run=0;run<n;run++){string plan;int[] month,mc;int g,f;int[] xp=Run(p,rng,out plan,out month,out mc,out g,out f);var a=Axes(xp);if(a[0]==2||a[1]==2||a[2]==2)hit++;if(a[0]>=3||a[1]>=3||a[2]>=3)three++;int vsum=0;for(int k=0;k<9;k++){int v=Value(xp[k]);vsum+=v;min=Math.Min(min,v);max=Math.Max(max,v);}composure+=vsum/9;goldSum+=g;fatigueSum+=f;for(int k=0;k<3;k++){if(a[k]==2)hits[k]++;sums[k]+=a[k];}for(int k=0;k<5;k++)counts[k]+=mc[k];for(int k=0;k<27;k++){mmin[k]=Math.Min(mmin[k],month[k]);mmax[k]=Math.Max(mmax[k],month[k]);msum[k]+=month[k];}if(!saved&&(a[0]==2||a[1]==2||a[2]==2)){examples.Append(p+","+string.Join("/",a)+","+string.Join("/",Array.ConvertAll(xp,Value))+","+string.Join("/",xp)+","+g+","+f+","+plan+"\n");saved=true;}}
 csv.Append(p+","+n+","+hit+","+string.Join(",",hits)+","+three+","+(double)sums[0]/n+","+(double)sums[1]/n+","+(double)sums[2]/n+","+min+","+max+","+(double)composure/n+","+(double)goldSum/n+","+(double)fatigueSum/n+","+string.Join(",",Array.ConvertAll(counts,x=>(double)x/n))+"\n");for(int j=0;j<27;j++)months.Append(p+","+(3+j/9)+","+(j%9)+","+mmin[j]+","+mmax[j]+","+(double)msum[j]/n+"\n");Console.WriteLine("policy "+p+" hit="+hit+"/"+n);}
 File.WriteAllText(Path.Combine(folder,"conditional-probability.csv"),csv.ToString(),new UTF8Encoding(true));File.WriteAllText(Path.Combine(folder,"axis2-witnesses.csv"),examples.ToString(),new UTF8Encoding(true));File.WriteAllText(Path.Combine(folder,"monthly.csv"),months.ToString(),new UTF8Encoding(true));}
public static void Replay(string[] ids,string destination){var xp=new int[9];int gold=0,f=0;var known=new HashSet<string>();bool talked=false;var log=new StringBuilder("step,activity,gold,fatigue,remainingEnergy,values,axes\n");for(int h=0;h<6;h++){if(h==1)gold+=60;int energy=Budget(f),reserved=0;var plan=new List<Card>();for(int s=0;s<4;s++){var c=Array.Find(Cards,x=>x.Id==ids[h*4+s]);if(c==null||!Eligible(c,known,talked,h)||c.Energy>energy||Math.Max(0,-c.Gold)>gold-reserved)throw new Exception("invalid replay "+h+" "+s);energy-=c.Energy;reserved+=Math.Max(0,-c.Gold);plan.Add(c);}foreach(var c in plan){Execute(c,xp,ref gold,ref f);if(c.Mode==3){known.Add(c.Owner);talked=true;}log.Append(log.Length+","+c.Id+","+gold+","+f+","+energy+","+string.Join("/",Array.ConvertAll(xp,Value))+","+string.Join("/",Axes(xp))+"\n");}}
 File.WriteAllText(destination,log.ToString(),new UTF8Encoding(true));}
}
