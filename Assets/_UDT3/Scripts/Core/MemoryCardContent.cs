using System;
using System.Collections.Generic;

namespace UDT3.Core
{
    public enum MemoryImprintPolicy { StandardFive, CommemorativeEqualSix }
    public static class MemoryImprintRules {
        public static bool IsValid(CombatVector value,MemoryImprintPolicy policy) => value.IsNonNegative &&
            (policy==MemoryImprintPolicy.StandardFive ? value.Total==5 : policy==MemoryImprintPolicy.CommemorativeEqualSix && value.Execution==2 && value.Insight==2 && value.Connection==2);
    }
    // Authored content only. This type neither decides eligibility nor invents an Imprint.
    public sealed class MemoryCaptureRoute
    {
        public string Id { get; }
        public CombatVector Imprint { get; }
        public MemoryImprintPolicy Policy { get; }
        public MemoryCaptureRoute(string id, CombatVector imprint,MemoryImprintPolicy policy=MemoryImprintPolicy.StandardFive)
        {
            if(string.IsNullOrWhiteSpace(id) || id != id.Trim()) throw new ArgumentException("Invalid route ID.");
            if(!MemoryImprintRules.IsValid(imprint,policy)) throw new ArgumentException("Imprint must match its authored policy.");
            Id=id;Imprint=imprint;Policy=policy;
        }
    }
    public sealed class MemoryCardContent
    {
        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        public string Family { get; }
        public IReadOnlyList<MemoryCaptureRoute> Routes { get; }
        public MemoryCardContent(string id,string title,string description,string family,IEnumerable<MemoryCaptureRoute> routes)
        {
            if(string.IsNullOrWhiteSpace(id) || id!=id.Trim() || string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description) || string.IsNullOrWhiteSpace(family)) throw new ArgumentException("Incomplete card content.");
            if(routes==null)throw new ArgumentNullException(nameof(routes));
            var copy=new List<MemoryCaptureRoute>();var ids=new HashSet<string>(StringComparer.Ordinal);
            foreach(var route in routes)
            {
                if(route==null || !ids.Add(route.Id))throw new ArgumentException("Null or duplicate route.");
                copy.Add(route);
            }
            if(copy.Count==0)throw new ArgumentException("At least one authored route required.");
            Id=id;Title=title;Description=description;Family=family;Routes=copy.AsReadOnly();
        }
    }
}
