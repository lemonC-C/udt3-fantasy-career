using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace UDT3.Runtime
{
    // Presence checks complement Unity's deserializer, which can initialize missing/null child objects.
    // This scanner handles JSON structure/escaped strings; it does not search arbitrary string contents for field names.
    internal static class MemoryCardSaveEnvelope
    {
        internal static bool Validate(string json, RunMemoryCollection collection,int version)
        {
            if (collection == null || !collection.ValidateEnvelope() ||
                !Member(json,"memoryCards",out string cards) || !Member(cards,"entries",out string entries) ||
                !Array(entries,out var items) || items.Count != collection.Entries.Count) return false;
            if(version<19 && !collection.ValidateLegacyEnvelope())return false;
            if(version>=19 && (!StringArray(cards,"equippedCardIds",collection.EquippedCardIds) || !StringArray(cards,"seenCardIds",collection.SeenCardIds)))return false;
            for (int i=0;i<items.Count;i++)
            {
                string item=items[i];
                foreach(string id in new[]{"cardId","routeId","sceneOccurrenceId","completionEvidenceId"})
                    if (!Member(item,id,out var token) || token.Length<2 || token[0]!='"') return false;
                if(version>=19 && (!Member(item,"imprintPolicy",out var policy) || !int.TryParse(policy,out int parsedPolicy) || parsedPolicy!=(int)collection.Entries[i].ImprintPolicy))return false;
                if (!Member(item,"imprint",out var imprint)) return false;
                string[] axes={"execution","insight","connection"};
                int[] values={collection.Entries[i].Imprint.Execution,collection.Entries[i].Imprint.Insight,collection.Entries[i].Imprint.Connection};
                for(int axis=0;axis<3;axis++)
                    if (!Member(imprint,axes[axis],out var number) ||
                        !int.TryParse(number,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int parsed) || parsed!=values[axis]) return false;
            }
            return true;
        }
        [Serializable] private sealed class StringBox { public string value; }
        private static bool StringArray(string json,string key,IReadOnlyList<string> expected){
            if(!Member(json,key,out var token)||!Array(token,out var values)||values.Count!=expected.Count)return false;
            for(int i=0;i<values.Count;i++){
                if(values[i]=="null"){if(expected[i]!=null)return false;continue;}
                if(values[i].Length<2||values[i][0]!='"')return false;
                if(JsonUtility.FromJson<StringBox>("{\"value\":"+values[i]+"}").value!=expected[i])return false;
            }return true;
        }
        internal static bool Member(string json,string key,out string value)
        {
            value=null; int cursor=0, matches=0;
            White(json,ref cursor);
            if(cursor>=json.Length || json[cursor++]!='{')return false;
            White(json,ref cursor);
            if(cursor<json.Length && json[cursor]=='}')return false;
            while(cursor<json.Length)
            {
                int start=cursor;
                if(!String(json,ref cursor))return false;
                string name=json.Substring(start+1,cursor-start-2);
                // Unity's writer emits canonical unescaped field names; reject encoded names rather than guess aliases.
                if(name.IndexOf('\\')>=0)return false;
                White(json,ref cursor);
                if(cursor>=json.Length || json[cursor++]!=':')return false;
                White(json,ref cursor); start=cursor;
                if(!Value(json,ref cursor))return false;
                if(name==key){matches++;value=json.Substring(start,cursor-start).Trim();}
                White(json,ref cursor);
                if(cursor>=json.Length)return false;
                char delimiter=json[cursor++];
                if(delimiter=='}'){White(json,ref cursor);return cursor==json.Length && matches==1;}
                if(delimiter!=',')return false;
                White(json,ref cursor);
            }
            return false;
        }
        internal static bool Array(string json,out List<string> items)
        {
            items=new List<string>(); int cursor=0; White(json,ref cursor);
            if(cursor>=json.Length || json[cursor++]!='[')return false;
            White(json,ref cursor);
            if(cursor<json.Length && json[cursor]==']'){cursor++;White(json,ref cursor);return cursor==json.Length;}
            while(cursor<json.Length)
            {
                int start=cursor;
                if(!Value(json,ref cursor))return false;
                items.Add(json.Substring(start,cursor-start).Trim()); White(json,ref cursor);
                if(cursor>=json.Length)return false;
                char delimiter=json[cursor++];
                if(delimiter==']'){White(json,ref cursor);return cursor==json.Length;}
                if(delimiter!=',')return false;
                White(json,ref cursor);
            }
            return false;
        }
        private static bool Value(string json,ref int cursor)
        {
            if(cursor>=json.Length)return false;
            if(json[cursor]=='"')return String(json,ref cursor);
            if(json[cursor]=='{' || json[cursor]=='[')
            {
                var closing=new Stack<char>(); closing.Push(json[cursor++]=='{'?'}':']');
                while(cursor<json.Length)
                {
                    char c=json[cursor];
                    if(c=='"'){if(!String(json,ref cursor))return false;continue;}
                    cursor++;
                    if(c=='{' || c=='[')closing.Push(c=='{'?'}':']');
                    else if(c=='}' || c==']')
                    { if(closing.Count==0 || closing.Pop()!=c)return false; if(closing.Count==0)return true; }
                }
                return false;
            }
            int start=cursor;
            while(cursor<json.Length && json[cursor]!=',' && json[cursor]!='}' && json[cursor]!=']')cursor++;
            return json.Substring(start,cursor-start).Trim().Length>0;
        }
        private static bool String(string json,ref int cursor)
        {
            if(cursor>=json.Length || json[cursor++]!='"')return false;
            while(cursor<json.Length)
            {
                char c=json[cursor++];
                if(c=='"')return true;
                if(c=='\\'){if(cursor>=json.Length)return false;cursor++;}
            }
            return false;
        }
        private static void White(string json,ref int cursor)
        {while(cursor<json.Length && char.IsWhiteSpace(json[cursor]))cursor++;}
    }
}
