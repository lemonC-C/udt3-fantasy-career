using System;
using System.Security.Cryptography;
using System.Text;
using UDT3.Core;
namespace UDT3.UI
{
    // Authoring lookup key only, never a new saved story/content identity.
    public static class DialogueSequenceIdentity
    {
        public static string ForCore(CoreEventDefinition core,DialoguePresentationBlock block,DialoguePresentationVariant variant,int line)
        {
            if(core==null||block==null||variant==null||line<0)throw new ArgumentException("A Core presentation source is required.");
            string source=block.SourceNodeId.Value;
            if(string.IsNullOrEmpty(source))source=block.DialogueBlockId.Value;
            if(string.IsNullOrEmpty(source))throw new ArgumentException("Core presentation has no source Node or Dialogue Block ID.");
            string selection=variant.VariantId.Value;
            if(string.IsNullOrEmpty(selection)) {
                // Condition identities survive text edits and variant reordering.
                var signature=new StringBuilder();
                foreach(string value in new[]{variant.ConditionType,variant.ConditionKey.Value,variant.ConditionValue,
                    variant.SecondaryConditionType,variant.SecondaryConditionKey.Value,variant.SecondaryConditionValue,variant.Fallback?"1":"0"}) {
                    string part=value??"";signature.Append(part.Length).Append(':').Append(part);
                }
                using(var hash=SHA256.Create())selection="$condition_"+BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(signature.ToString()))).Replace("-","").Substring(0,24);
            }
            return "core:"+core.EventId.Value+":schema"+core.ContentSchemaVersion+":"+source+":"+selection+":"+line;
        }
    }
}
