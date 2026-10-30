using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
public static class DemoCardSimulation {
static readonly string[] Names={"initial10","balanced15","balanced20","balanced40","balanced100","executionSpecialized","earlyExecution","earlyTwoAxes"};
static readonly int[,] Bases={{1,1,1},{2,2,2},{2,2,2},{4,4,4},{10,10,10},{4,1,1},{2,1,1},{2,2,1}};
static readonly int[] Comps={10,15,20,40,100,20,13,15};
static int Outcome(int comp,int vigor,bool loss){return comp==0?4:!loss?0:vigor==0||comp>vigor?1:comp==vigor?2:3;}
public static int Run(int[] b,int[] e,int comp,int offset,int policy,int[] actions,int[] choices,int boost){int c=comp,v=comp+offset;bool loss=false;for(int t=0;t<7;t++){int d=b[choices[t]]+(t==boost?2:0)-e[policy==0?actions[t]:choices[t]];if(d<0){c=Math.Max(0,c+d);loss=true;}else if(d>0)v=Math.Max(0,v-d);if(c==0||v==0)break;}return Outcome(c,v,loss);}
static int[] Decode(int n){var x=new int[7];for(int i=0;i<7;i++){x[i]=n%3;n/=3;}return x;}
static bool Valid(int[] a){int mask=0;for(int i=0;i<7;i++){mask|=1<<a[i];if(i>=2&&a[i]==a[i-1]&&a[i]==a[i-2])return false;}return mask==7;}
static void ReferenceChecks(){// Hand-derived boundaries, independent from production source.
 int[] one={1,1,1},zero={0,0,0},cycle={0,1,2,0,1,2,0},always={0,0,0,0,0,0,0};
 if(Run(one,new[]{2,2,1},10,0,0,cycle,always,-1)!=3)throw new Exception("initial retreat");
 if(Run(one,new[]{2,2,1},10,0,1,cycle,new[]{2,2,2,2,2,2,2},-1)!=0)throw new Exception("same-axis lossless");
 if(Run(one,zero,10,0,0,cycle,always,-1)!=0)throw new Exception("lossless priority");
 if(Run(one,new[]{5,0,0},10,3,0,new[]{0,0,1,0,0,2,1},always,-1)!=4)throw new Exception("faint priority");
 if(Run(new[]{10,10,10},new[]{2,2,1},100,3,0,cycle,always,0)!=0)throw new Exception("high-stat lossless");
}
public static void Execute(string folder){Directory.CreateDirectory(folder);ReferenceChecks();var all=new List<int[]>();var allowed=new List<int[]>();for(int n=0;n<2187;n++){var x=Decode(n);all.Add(x);if(Valid(x))allowed.Add(x);}
 var csv=new StringBuilder("profile,baseE,baseI,baseC,composure,enemyE,enemyI,enemyC,offset,comparison,cardCount,rotation,schedules,PerfectResolve,Resolve,Endure,Retreat,Faint\n");
 var stress=new StringBuilder("profile,enemyE,enemyI,enemyC,offset,comparison,cardCount,actionSequences,boostSchedules,PerfectResolve,Resolve,Endure,Retreat,Faint\n");long total=0,stressTotal=0;int rows=0,stressRows=0;
 for(int p=0;p<Names.Length;p++){int[] b={Bases[p,0],Bases[p,1],Bases[p,2]};for(int e0=0;e0<=5;e0++)for(int e1=0;e1<=5-e0;e1++){int[] e={e0,e1,5-e0-e1};for(int offset=0;offset<=3;offset++)for(int policy=0;policy<2;policy++)for(int card=0;card<=1;card++){
 for(int rotation=0;rotation<3;rotation++){int[] acts=new int[7];for(int t=0;t<7;t++)acts[t]=(t+rotation)%3;var counts=new long[5];foreach(var choice in all)for(int boost=-1;boost<(card==0?0:7);boost++)counts[Run(b,e,Comps[p],offset,policy,acts,choice,boost)]++;long n=0;foreach(long x in counts)n+=x;total+=n;rows++;csv.Append(Names[p]+","+b[0]+","+b[1]+","+b[2]+","+Comps[p]+","+e[0]+","+e[1]+","+e[2]+","+offset+","+(policy==0?"EnemyActingAxis":"SameSelectedAxis")+","+card+","+rotation+","+n+","+string.Join(",",counts)+"\n");}
 // Strongest-axis response is pointwise optimal for a fixed boost time under each comparison policy.
 int best=0;for(int k=1;k<3;k++)if(b[k]-(policy==1?e[k]:0)>b[best]-(policy==1?e[best]:0))best=k;int[] optimal={best,best,best,best,best,best,best};var optCounts=new long[5];foreach(var acts in allowed)for(int boost=-1;boost<(card==0?0:7);boost++)optCounts[Run(b,e,Comps[p],offset,policy,acts,optimal,boost)]++;long sn=0;foreach(long x in optCounts)sn+=x;stressTotal+=sn;stressRows++;stress.Append(Names[p]+","+e[0]+","+e[1]+","+e[2]+","+offset+","+(policy==0?"EnemyActingAxis":"SameSelectedAxis")+","+card+","+allowed.Count+","+(card==0?1:8)+","+string.Join(",",optCounts)+"\n");
 }}Console.WriteLine("finished "+Names[p]);}
 File.WriteAllText(Path.Combine(folder,"all-player-schedules.csv"),csv.ToString(),new UTF8Encoding(true));File.WriteAllText(Path.Combine(folder,"all-enemy-sequences-optimal-response.csv"),stress.ToString(),new UTF8Encoding(true));
 File.WriteAllText(Path.Combine(folder,"summary.json"),"{\"playerScheduleCases\":"+total+",\"rows\":"+rows+",\"stressCases\":"+stressTotal+",\"stressRows\":"+stressRows+",\"allowedEnemySequences\":"+allowed.Count+",\"enemyDistributions\":21,\"profiles\":8,\"offsets\":[0,1,2,3],\"comparisons\":2,\"countsAreNotWinRates\":true}");Console.WriteLine("SIMULATION PASS cases="+total+" stress="+stressTotal);
}
}