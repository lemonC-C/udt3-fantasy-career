using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.State;

namespace UDT3.Runtime
{
    /// <summary>Exact raw shape check in addition to semantic cursor/source validation.
    /// Missing/duplicate/unknown nested fields cannot inherit JsonUtility defaults.
    /// </summary>
    public static class EndingSaveEnvelope
    {
        public static bool ValidateState(RunState run,out string reason)=>EndingSequenceService.ValidateState(run,out reason);
        public static bool ValidateRaw(string json,RunState run,out string reason)
        {
            reason="";if(run==null||string.IsNullOrWhiteSpace(json))return Fail("Missing ending save envelope.",out reason);
            bool found=MemoryCardSaveEnvelope.Member(json,"endingProgress",out string raw);
            if(run.SaveVersion<EndingSequenceService.IntroducedSaveVersion)
            {
                if(run.EndingProgress?.HasPayload==true)return Fail("Legacy state claims a new ending occurrence.",out reason);
                if(!found||raw=="null")return true;
                if(!Equivalent(raw,JsonUtility.ToJson(EndingProgressState.CreateEmpty())))return Fail("Old save contains new meaningful ending payload.",out reason);
                return true;
            }
            if(!found||raw=="null"||run.EndingProgress==null||!Equivalent(raw,JsonUtility.ToJson(run.EndingProgress)))
                return Fail("Ending raw schema is missing, duplicated or incompatible.",out reason);
            return ValidateState(run,out reason);
        }
        public static bool ValidateRaw(string json,RunState run)=>ValidateRaw(json,run,out _);
        private static bool Equivalent(string raw,string canonical)
        {
            raw=raw.Trim();canonical=canonical.Trim();
            if(canonical.StartsWith("{",StringComparison.Ordinal))
            {
                var a=Keys(raw);var b=Keys(canonical);if(a==null||b==null||a.Count!=b.Count)return false;
                foreach(string key in b)
                    if(!a.Contains(key)||!MemoryCardSaveEnvelope.Member(raw,key,out string left)||
                        !MemoryCardSaveEnvelope.Member(canonical,key,out string right)||!Equivalent(left,right))return false;
                return true;
            }
            if(canonical.StartsWith("[",StringComparison.Ordinal))
            {
                if(!MemoryCardSaveEnvelope.Array(raw,out var a)||!MemoryCardSaveEnvelope.Array(canonical,out var b)||a.Count!=b.Count)return false;
                for(int i=0;i<a.Count;i++)if(!Equivalent(a[i],b[i]))return false;return true;
            }
            if(canonical.StartsWith("\"",StringComparison.Ordinal))
            {
                if(!raw.StartsWith("\"",StringComparison.Ordinal)||!raw.EndsWith("\"",StringComparison.Ordinal))return false;
                try{return JsonUtility.FromJson<StringBox>("{\"value\":"+raw+"}").value==JsonUtility.FromJson<StringBox>("{\"value\":"+canonical+"}").value;}
                catch(ArgumentException){return false;}
            }
            return raw==canonical;
        }
        [Serializable] private sealed class StringBox{public string value="";}
        private static HashSet<string> Keys(string json)
        {
            int i=0;White(json,ref i);if(i>=json.Length||json[i++]!='{')return null;
            var keys=new HashSet<string>(StringComparer.Ordinal);White(json,ref i);
            if(i<json.Length&&json[i]=='}'){i++;White(json,ref i);return i==json.Length?keys:null;}
            while(i<json.Length)
            {
                if(json[i]!='"')return null;int start=++i;
                while(i<json.Length&&json[i]!='"'){if(json[i]=='\\'||json[i]<32)return null;i++;}
                if(i>=json.Length)return null;string name=json.Substring(start,i-start);i++;
                if(!keys.Add(name))return null;White(json,ref i);if(i>=json.Length||json[i++]!=':')return null;White(json,ref i);
                if(!SkipValue(json,ref i))return null;White(json,ref i);if(i>=json.Length)return null;
                char end=json[i++];if(end=='}'){White(json,ref i);return i==json.Length?keys:null;}
                if(end!=',')return null;White(json,ref i);
            }
            return null;
        }
        private static bool SkipValue(string s,ref int i)
        {
            if(i>=s.Length)return false;
            if(s[i]=='"')return SkipString(s,ref i);
            if(s[i]=='{'||s[i]=='[')
            {
                var stack=new Stack<char>();stack.Push(s[i++]=='{'?'}':']');
                while(i<s.Length)
                {
                    if(s[i]=='"'){if(!SkipString(s,ref i))return false;continue;}
                    char c=s[i++];if(c=='{'||c=='[')stack.Push(c=='{'?'}':']');
                    else if(c=='}'||c==']'){if(stack.Count==0||stack.Pop()!=c)return false;if(stack.Count==0)return true;}
                }
                return false;
            }
            int start=i;while(i<s.Length&&s[i]!=','&&s[i]!='}'&&s[i]!=']')i++;
            return i>start&&!string.IsNullOrWhiteSpace(s.Substring(start,i-start));
        }
        private static bool SkipString(string s,ref int i)
        {
            if(i>=s.Length||s[i++]!='"')return false;
            while(i<s.Length){char c=s[i++];if(c=='"')return true;if(c<32)return false;if(c=='\\'){if(i>=s.Length)return false;i++;}}
            return false;
        }
        private static void White(string s,ref int i){while(i<s.Length&&char.IsWhiteSpace(s[i]))i++;}
        private static bool Fail(string text,out string reason){reason=text;return false;}
    }
}
