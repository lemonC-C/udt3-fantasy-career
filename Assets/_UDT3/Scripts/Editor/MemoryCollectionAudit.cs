#if UNITY_EDITOR
using System;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;

namespace UDT3.EditorTools
{
    public static class MemoryCollectionAudit
    {
        private static int checks;
        private static void Check(bool okay){checks++;if(!okay)throw new InvalidOperationException("Memory collection assertion "+checks);}
        private static void Reject(Action action){bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}Check(rejected);}
        public static void Execute()
        {
            checks=0;
            var a=new MemoryCaptureRoute("fixture-route-a",new CombatVector(4,1,0));
            var b=new MemoryCaptureRoute("fixture-route-b",new CombatVector(1,1,3));
            var source=new[]{a,b};var card=new MemoryCardContent("fixture-card","검증 기억","검증용","fixture-family",source);
            source[0]=b;Check(card.Routes[0]==a);
            var collection=new RunMemoryCollection();var view=collection.Entries;
            Check(collection.TryCapture(card,a.Id,"scene-1","completed-1",out var first)==MemoryCaptureResult.Captured);
            Check(view.Count==1 && first.Imprint.Execution==4 && first.Imprint.Connection==0);
            for(int i=0;i<20;i++)Check(collection.TryCapture(card,a.Id,"scene-1","completed-1",out var retry)==MemoryCaptureResult.AlreadyOwned && ReferenceEquals(first,retry));
            Check(collection.TryCapture(card,b.Id,"scene-2","completed-2",out var duplicate)==MemoryCaptureResult.AlreadyOwned && duplicate.RouteId==a.Id);
            var other=new MemoryCardContent("fixture-card-2","검증2","검증용","fixture-family",new[]{a});
            Check(collection.TryCapture(other,a.Id,"scene-1","completed-1",out _)==MemoryCaptureResult.SceneAlreadyCaptured);
            Check(collection.TryCapture(other,"unknown","scene-2","completed-2",out _)==MemoryCaptureResult.UnknownRoute);
            Check(collection.TryCapture(other,a.Id,"scene-2","",out _)==MemoryCaptureResult.InvalidRequest);
            Check(collection.TryCapture(null,a.Id,"scene-2","completed-2",out _)==MemoryCaptureResult.InvalidRequest);
            Check(collection.Entries.Count==1);
            Check(collection.TryCapture(other,a.Id,"scene-2","completed-2",out _)==MemoryCaptureResult.Captured);
            Check(collection.Entries.Count==2); // Failed duplicate-card requests must not consume scene-2.
            var anotherRun=new RunMemoryCollection();
            Check(anotherRun.TryCapture(card,b.Id,"scene-1","completed-1",out var otherRun)==MemoryCaptureResult.Captured && otherRun.Imprint.Connection==3);
            Check(first.Imprint.Execution==4 && first.RouteId==a.Id && collection.Entries.Count==2);
            int shapes=0;
            for(int e=0;e<=5;e++)for(int i=0;i<=5-e;i++){new MemoryCaptureRoute("shape",new CombatVector(e,i,5-e-i));shapes++;}
            Check(shapes==21);
            Reject(()=>new MemoryCaptureRoute("bad",new CombatVector(-1,3,3)));
            Reject(()=>new MemoryCaptureRoute("bad",new CombatVector(2,2,2)));
            Reject(()=>new MemoryCaptureRoute("bad",new CombatVector(int.MaxValue,int.MaxValue,0)));
            Reject(()=>new MemoryCaptureRoute(" ",new CombatVector(5,0,0)));
            Reject(()=>new MemoryCardContent("bad","name","desc","family",new[]{a,a}));
            Reject(()=>new MemoryCardContent("bad","name","desc","family",Array.Empty<MemoryCaptureRoute>()));
            Reject(()=>new MemoryCardContent("bad","name","desc","family",new MemoryCaptureRoute[]{null}));
            Debug.Log("[UDT3] MEMORY COLLECTION AUDIT PASS | Assertions:"+checks+" | Shapes:21 | Replay:20 | FirstImprint:UNCHANGED | OneSceneOneCard:PASS | RunIsolation:PASS | Persistence:SEPARATE_SAVE18_AUDIT | CanonIds:NONE");
        }
    }
}
#endif
