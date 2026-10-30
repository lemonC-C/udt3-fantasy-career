using System;
using System.Collections.Generic;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public sealed class VisitPreludeDefinition
    {
        [SerializeField] private string preludeId;
        [SerializeField] private int contentVersion;
        [SerializeField] private string npcId;
        [SerializeField] private string activityId;
        [SerializeField] private RoutineDialogueLine[] lines;
        public string PreludeId=>preludeId;
        public int ContentVersion=>contentVersion;
        public string NpcId=>npcId;
        public string ActivityId=>activityId;
        public IReadOnlyList<RoutineDialogueLine> Lines=>Array.AsReadOnly(lines);
        public static VisitPreludeDefinition FromJson(string json)
        {var d=JsonUtility.FromJson<VisitPreludeDefinition>(json);d?.Validate();return d;}
        public void Validate()
        {
            if(string.IsNullOrWhiteSpace(preludeId)||contentVersion<1||string.IsNullOrWhiteSpace(npcId)||
                string.IsNullOrWhiteSpace(activityId)||lines==null||lines.Length==0)throw new ArgumentException("Invalid visit prelude header.");
            foreach(var line in lines)
                if(line==null||string.IsNullOrWhiteSpace(line.Text)||
                    (line.SpeakerKind!="Narration" && (line.SpeakerKind!="Dialogue"||line.SpeakerId!=npcId||string.IsNullOrWhiteSpace(line.SpeakerLabel))))
                    throw new ArgumentException("Invalid visit prelude line.");
        }
    }
}
