using System;
using System.Collections.Generic;

namespace UDT3.Core
{
    // Authored content only. This type neither decides eligibility nor invents an Imprint.
    public sealed class MemoryCaptureRoute
    {
        public string Id { get; }
        public CombatVector Imprint { get; }
        public MemoryCaptureRoute(string id, CombatVector imprint)
        {
            if(string.IsNullOrWhiteSpace(id) || id != id.Trim()) throw new ArgumentException("Invalid route ID.");
            if(!imprint.IsNonNegative || imprint.Total != 5) throw new ArgumentException("Imprint must total five nonnegative points.");
            Id=id;Imprint=imprint;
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
