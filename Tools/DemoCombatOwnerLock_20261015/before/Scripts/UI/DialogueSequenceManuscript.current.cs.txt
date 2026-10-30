using UnityEngine;
namespace UDT3.UI {
    // Presentation only: completion returns to the existing dialogue cursor and rules.
    public sealed class DialogueSequenceManuscript : PrologueManuscript {
        [HideInInspector] public string targetKey, sourceText;
        [HideInInspector] public bool omitted;
        public override string ValidationError() => omitted ? null : base.ValidationError();
        private static DialogueSequenceManuscript[] cached;
        [System.Serializable] private sealed class Alias { public string key, sourceKey; }
        [System.Serializable] private sealed class AliasFile { public Alias[] aliases; }
        private static System.Collections.Generic.Dictionary<string,string> aliases;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reload() { cached=null;aliases=null; }
        public static DialogueSequenceManuscript Find(string key,string text) {
            if(string.IsNullOrEmpty(key))return null;
            if(cached==null)cached=Resources.LoadAll<DialogueSequenceManuscript>("DialogueSequences");
            DialogueSequenceManuscript found=null;
            foreach(var entry in cached)if(entry.targetKey==key){if(found!=null)throw new System.InvalidOperationException("연출 원고 연결 중복: "+key);found=entry;}
            if(found==null) {
                if(aliases==null) {
                    aliases=new System.Collections.Generic.Dictionary<string,string>(System.StringComparer.Ordinal);
                    var file=Resources.Load<TextAsset>("DialogueSequences/CoreSequenceAliases");
                    if(file!=null)foreach(var alias in JsonUtility.FromJson<AliasFile>(file.text).aliases) {
                        if(string.IsNullOrEmpty(alias.key)||string.IsNullOrEmpty(alias.sourceKey)||aliases.ContainsKey(alias.key))throw new System.InvalidOperationException("연출 원고 별칭 연결 중복");
                        aliases.Add(alias.key,alias.sourceKey);
                    }
                }
                if(aliases.TryGetValue(key,out var legacy))foreach(var entry in cached)if(entry.targetKey==legacy) {
                    if(found!=null)throw new System.InvalidOperationException("연출 원고 연결 중복: "+legacy);found=entry;
                }
            }
            if(found!=null && text!=null && found.sourceText!=text)throw new System.InvalidOperationException("연출 원고의 원본 대사가 변경되었습니다. 공통 편집기에서 연결을 확인하세요: "+key);
            return found;
        }
    }
}
