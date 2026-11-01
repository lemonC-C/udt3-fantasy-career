using System;
using System.Collections.Generic;
using System.Globalization;
using UDT3.State;

namespace UDT3.Runtime
{
    // Raw presence/type/duplicate checks prevent Unity defaults from inventing reward history.
    internal static class CoreXpSaveEnvelope
    {
        internal static bool ValidateState(RunState run)=>CoreXpRewardService.Validate(run,out _);

        internal static bool Validate(string json,RunState run)
        {
            if(run==null||!Members(json,out var root))return false;
            bool present=root.TryGetValue("coreXpRewards",out string payload);
            if(run.SaveVersion<25)return !present&&(run.CoreXpRewards==null||!run.CoreXpRewards.HasPayload);
            if(run.SaveVersion<25||run.SaveVersion>RunState.CurrentSaveVersion||!present||!Shape(payload,"","schemaVersion","ownedFullAlphaEnabled",
                "legacyExcludedEventIds,entries,receipts",out var state))return false;
            if(!Array(state["legacyExcludedEventIds"],out var exclusions))return false;
            foreach(string item in exclusions)if(!IsString(item))return false;
            if(!Array(state["entries"],out var entries)||!Array(state["receipts"],out var receipts))return false;
            foreach(string item in entries)
            {
                if(!Shape(item,"eventId,definitionHash,profileId,profileHash","contentVersion,sourceHalfMonth,definitionVersion","",
                    "routes,entryStats",out var entry)||!Array(entry["routes"],out var routes)||!Stats(entry["entryStats"]))return false;
                foreach(string route in routes)
                {
                    if(!Shape(route,"responsibilityChoiceId,jobId,styleChoiceId,styleAxis,styleSide,resultNodeId,resultStateId,statVariantId,depth,statIdUsed",
                        "bonusXp","","baseAmounts",out var r)||!Array(r["baseAmounts"],out var amounts))return false;
                    foreach(string amount in amounts)if(!Shape(amount,"statId","xp","","",out _))return false;
                }
            }
            foreach(string item in receipts)
            {
                if(!Shape(item,"eventId,definitionHash,profileId,profileHash,responsibilityChoiceId,jobId,styleChoiceId,styleAxis,styleSide,resultNodeId,resultStateId,statVariantId,depth,statIdUsed",
                    "sourceHalfMonth,contentVersion,definitionVersion,baseXp,bonusXp,totalXp","feedbackAcknowledged","statChanges",out var receipt)||
                    !Stats(receipt["statChanges"]))return false;
            }
            return ValidateState(run);
        }

        private static bool Stats(string json)
        {
            if(!Array(json,out var stats))return false;
            foreach(string stat in stats)
                if(!Shape(stat,"statId","beforeValue,beforeXp,afterValue,afterXp,awardedXp,discardedXp","","",out _))return false;
            return true;
        }
        private static bool Shape(string json,string strings,string integers,string booleans,string arrays,
            out Dictionary<string,string> members)
        {
            if(!Members(json,out members))return false;
            var expected=new HashSet<string>(StringComparer.Ordinal);
            foreach(string field in Fields(strings))if(!expected.Add(field)||!members.TryGetValue(field,out var value)||!IsString(value))return false;
            foreach(string field in Fields(integers))if(!expected.Add(field)||!members.TryGetValue(field,out var value)||
                !(field=="discardedXp"?long.TryParse(value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out _):
                    int.TryParse(value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out _)))return false;
            foreach(string field in Fields(booleans))if(!expected.Add(field)||!members.TryGetValue(field,out var value)||
                (value!="true"&&value!="false"))return false;
            foreach(string field in Fields(arrays))if(!expected.Add(field)||!members.TryGetValue(field,out var value)||
                value.Length<2||value[0]!='['||value[value.Length-1]!=']')return false;
            return expected.Count==members.Count;
        }
        private static IEnumerable<string> Fields(string value)=>string.IsNullOrEmpty(value)?System.Array.Empty<string>():value.Split(',');
        private static bool Array(string json,out List<string> values)=>MemoryCardSaveEnvelope.Array(json,out values);
        private static bool IsString(string value)
        {int i=0;return value!=null&&ReadString(value,ref i)&&i==value.Length;}

        private static bool Members(string json,out Dictionary<string,string> values)
        {
            values=new Dictionary<string,string>(StringComparer.Ordinal);
            if(string.IsNullOrWhiteSpace(json))return false;
            int i=0;White(json,ref i);if(i>=json.Length||json[i++]!='{')return false;
            White(json,ref i);
            if(i<json.Length&&json[i]=='}'){i++;White(json,ref i);return i==json.Length;}
            while(i<json.Length)
            {
                int start=i;if(!ReadString(json,ref i))return false;
                string key=json.Substring(start+1,i-start-2);
                if(key.IndexOf('\\')>=0||values.ContainsKey(key))return false;
                White(json,ref i);if(i>=json.Length||json[i++]!=':')return false;
                White(json,ref i);start=i;if(!Skip(json,ref i,0))return false;
                values.Add(key,json.Substring(start,i-start));White(json,ref i);
                if(i>=json.Length)return false;char delimiter=json[i++];
                if(delimiter=='}'){White(json,ref i);return i==json.Length;}
                if(delimiter!=',')return false;White(json,ref i);
            }
            return false;
        }
        private static bool Skip(string json,ref int i,int depth)
        {
            if(depth>64||i>=json.Length)return false;
            char c=json[i];if(c=='"')return ReadString(json,ref i);
            if(c=='{'||c=='[')
            {
                bool obj=c=='{';char end=obj?'}':']';i++;White(json,ref i);
                if(i<json.Length&&json[i]==end){i++;return true;}
                while(i<json.Length)
                {
                    if(obj){if(!ReadString(json,ref i))return false;White(json,ref i);if(i>=json.Length||json[i++]!=':')return false;White(json,ref i);}
                    if(!Skip(json,ref i,depth+1))return false;White(json,ref i);if(i>=json.Length)return false;
                    char delimiter=json[i++];if(delimiter==end)return true;if(delimiter!=',')return false;White(json,ref i);
                }
                return false;
            }
            foreach(string literal in new[]{"true","false","null"})
                if(i+literal.Length<=json.Length&&string.CompareOrdinal(json,i,literal,0,literal.Length)==0){i+=literal.Length;return true;}
            if(c=='-')i++;if(i>=json.Length||!Digit(json[i]))return false;
            if(json[i]=='0')i++;else while(i<json.Length&&Digit(json[i]))i++;
            if(i<json.Length&&json[i]=='.'){i++;int start=i;while(i<json.Length&&Digit(json[i]))i++;if(i==start)return false;}
            if(i<json.Length&&(json[i]=='e'||json[i]=='E'))
            {i++;if(i<json.Length&&(json[i]=='+'||json[i]=='-'))i++;int start=i;while(i<json.Length&&Digit(json[i]))i++;if(i==start)return false;}
            return true;
        }
        private static bool ReadString(string json,ref int i)
        {
            if(i>=json.Length||json[i++]!='"')return false;
            while(i<json.Length)
            {
                char c=json[i++];if(c=='"')return true;if(c<32)return false;if(c!='\\')continue;
                if(i>=json.Length)return false;c=json[i++];
                if(c=='u'){for(int n=0;n<4;n++)if(i>=json.Length||!Hex(json[i++]))return false;}
                else if(c!='"'&&c!='\\'&&c!='/'&&c!='b'&&c!='f'&&c!='n'&&c!='r'&&c!='t')return false;
            }
            return false;
        }
        private static bool Digit(char c)=>c>='0'&&c<='9';
        private static bool Hex(char c)=>Digit(c)||(c>='a'&&c<='f')||(c>='A'&&c<='F');
        private static void White(string json,ref int i)
        {while(i<json.Length&&(json[i]==' '||json[i]=='\t'||json[i]=='\r'||json[i]=='\n'))i++;}
    }
}
