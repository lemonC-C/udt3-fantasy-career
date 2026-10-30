using UDT3.Core;
using UDT3.State;

namespace UDT3.Runtime
{
    public sealed class VisitPreludeSession
    {
        readonly RunState state;
        public VisitPreludeDefinition Definition {get;}
        public VisitPreludeProgress Progress {get;}
        public RoutineDialogueLine CurrentLine=>Definition.Lines[Progress.LineIndex];
        VisitPreludeSession(VisitPreludeDefinition d,RunState s,VisitPreludeProgress p){Definition=d;state=s;Progress=p;}
        public static bool TryBegin(VisitPreludeDefinition d,RunState s,RoutineDialogueSession next,
            bool? npcPresent,bool? shortPublicWorkEnding,bool? unsafeOrPrivate,bool explicitTest,string sourceEventId,
            out VisitPreludeSession session,out string reason)
        {
            session=null;reason="PRELUDE_CONDITIONS_UNCONFIRMED";
            if(npcPresent!=true||shortPublicWorkEnding!=true||unsafeOrPrivate!=false)return false;
            if(s==null||s.SaveVersion!=RunState.CurrentSaveVersion||!s.TryUpgradeLegacyVersion()||next==null||next.IsComplete||
                !ReferenceEquals(s.RoutineDialogue.Active,next.Progress)||next.Progress.NodeId!=next.Definition.OpeningNodeId||
                next.Progress.LineIndex!=0||!string.IsNullOrEmpty(next.Progress.ChoiceId)||s.LifeCoreVisitActive||
                s.FindVisitAbsence(next.Progress.HalfMonthOffset,next.Progress.SlotIndex,next.Definition.ActivityId)!=null)
            {reason="PRELUDE_NEXT_DIALOGUE_INVALID";return false;}
            if(d==null){reason="PRELUDE_CONTENT_MISSING";return false;}d.Validate();
            if(d.NpcId!=next.Definition.NpcId||d.ActivityId!=next.Definition.ActivityId||
                (explicitTest?!string.IsNullOrEmpty(sourceEventId):string.IsNullOrWhiteSpace(sourceEventId)))
            {reason="PRELUDE_OWNER_OR_SOURCE_INVALID";return false;}
            var old=s.VisitPrelude;
            if(old!=null && old.Matches(next.Progress.HalfMonthOffset,next.Progress.SlotIndex,next.Definition.ActivityId))
            {reason="PRELUDE_ALREADY_SELECTED";return false;}
            if(old!=null&&!old.Completed){reason="PRELUDE_PENDING";return false;}
            var progress=new VisitPreludeProgress(d,next.Progress,next.Definition.OpeningNodeId,explicitTest,sourceEventId);
            s.SetVisitPrelude(progress);session=new VisitPreludeSession(d,s,progress);reason="";return true;
        }
        public static bool TryRestore(VisitPreludeDefinition d,RunState s,out VisitPreludeSession session,out string reason)
        {
            session=null;reason="PRELUDE_RESTORE_INVALID";
            if(d==null||s?.VisitPrelude==null)return false;d.Validate();
            if(!s.VisitPrelude.Validate(s)||!s.VisitPrelude.Matches(d))return false;
            session=new VisitPreludeSession(d,s,s.VisitPrelude);reason="";return true;
        }
        public bool TryAdvance(int expectedLine,out string reason)
        {
            reason="PRELUDE_STALE_OR_INVALID";
            if(!ReferenceEquals(state.VisitPrelude,Progress)||Progress.Completed||Progress.LineIndex!=expectedLine||
                !Progress.Validate(state)||!Progress.Matches(Definition))return false;
            Progress.Advance();reason="";return true;
        }
    }
}
