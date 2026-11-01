using System;
using System.Collections.Generic;
using UDT3.Core;

namespace UDT3.State
{
    // Integration prerequisite: existing MemoryState declaration becomes partial;
    // keep its existing serialized callbackConsumedIds field and all older IDs.
    public partial class MemoryState
    {
        public bool HasConsumedCallback(string id)
        {
            if(string.IsNullOrWhiteSpace(id)||callbackConsumedIds==null)return false;
            foreach(var item in callbackConsumedIds)if(item.Value==id)return true;
            return false;
        }
        internal bool TryConsumeCallback(string id)
        {
            if(string.IsNullOrWhiteSpace(id)||id!=id.Trim()||callbackConsumedIds==null||HasConsumedCallback(id))return false;
            callbackConsumedIds.Add(new StableId(id));return true;
        }
        public bool ValidateCallbackConsumedIds()
        {
            if(callbackConsumedIds==null)return false;
            var found=new HashSet<string>(StringComparer.Ordinal);
            foreach(var item in callbackConsumedIds)
                if(string.IsNullOrWhiteSpace(item.Value)||item.Value!=item.Value.Trim()||!found.Add(item.Value))return false;
            return true;
        }
    }
}
