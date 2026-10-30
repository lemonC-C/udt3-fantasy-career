using UnityEngine;
namespace UDT3.UI {
    // Presentation only: completion returns to the existing dialogue cursor and rules.
    public sealed class DialogueSequenceManuscript : PrologueManuscript {
        [HideInInspector] public string targetKey, sourceText;
        [HideInInspector] public bool omitted;
        public override string ValidationError() => omitted ? null : base.ValidationError();
        private static DialogueSequenceManuscript[] cached;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reload() { cached=null; }
        public static DialogueSequenceManuscript Find(string key,string text) {
            if(string.IsNullOrEmpty(key))return null;
            if(cached==null)cached=Resources.LoadAll<DialogueSequenceManuscript>("DialogueSequences");
            DialogueSequenceManuscript found=null;
            foreach(var entry in cached)if(entry.targetKey==key){if(found!=null)throw new System.InvalidOperationException("연출 원고 연결 중복: "+key);found=entry;}
            if(found!=null && text!=null && found.sourceText!=text)throw new System.InvalidOperationException("연출 원고의 원본 대사가 변경되었습니다. 공통 편집기에서 연결을 확인하세요: "+key);
            return found;
        }
    }
}
