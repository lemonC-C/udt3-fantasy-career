using System;
using System.Collections.Generic;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class JobEvidenceState
    {
        public const string AddResultAdded = "ADDED";
        public const string AddResultDuplicateOperation = "DUPLICATE_OPERATION";
        public const string AddResultEventAlreadyHasPrimaryJob = "EVENT_ALREADY_HAS_PRIMARY_JOB";

        [SerializeField] private List<JobSelectionEvidenceRecord> primarySelections =
            new List<JobSelectionEvidenceRecord>();

        // Save15 keeps retired/changed choices verbatim, outside current evidence and its duplicate guard.
        [SerializeField] private List<JobSelectionEvidenceRecord> historicalSelections =
            new List<JobSelectionEvidenceRecord>();

        public IReadOnlyList<JobSelectionEvidenceRecord> PrimarySelections =>
            primarySelections;
        public IReadOnlyList<JobSelectionEvidenceRecord> HistoricalSelections => historicalSelections;
        internal bool HasHistoricalPayload => historicalSelections != null && historicalSelections.Count != 0;

        internal void InitializeLegacyHistory() => historicalSelections = new List<JobSelectionEvidenceRecord>();

        internal bool ValidateHistoryEnvelope()
        {
            if (primarySelections == null || historicalSelections == null) return false;
            var operations = new HashSet<string>(StringComparer.Ordinal);
            var events = new HashSet<string>(StringComparer.Ordinal);
            foreach (var record in primarySelections)
                if (!IsRecordValid(record) || !operations.Add(record.OperationId.Value) || !events.Add(record.EventId.Value))
                    return false;
            foreach (var record in historicalSelections)
                if (!IsRecordValid(record)) return false;
            return true;
        }

        private static bool IsRecordValid(JobSelectionEvidenceRecord record) => record != null &&
            !string.IsNullOrWhiteSpace(record.OperationId.Value) && !string.IsNullOrWhiteSpace(record.EventId.Value) &&
            !string.IsNullOrWhiteSpace(record.ResponsibilityChoiceId.Value) && !string.IsNullOrWhiteSpace(record.JobId.Value);

        internal void ArchiveSelection(JobSelectionEvidenceRecord record)
        {
            if (!primarySelections.Remove(record)) throw new InvalidOperationException("The planned job receipt is no longer current.");
            historicalSelections.Add(record);
        }

        public static JobEvidenceState CreateEmpty()
        {
            return new JobEvidenceState();
        }

        public bool TryAddPrimarySelection(
            StableId operationId,
            StableId eventId,
            StableId responsibilityChoiceId,
            StableId jobId,
            out string resultCode)
        {
            string operationValue = operationId.Value;
            string eventValue = eventId.Value;

            for (int i = 0; i < primarySelections.Count; i++)
            {
                JobSelectionEvidenceRecord existing = primarySelections[i];

                if (existing == null)
                {
                    continue;
                }

                if (existing.OperationId.Value == operationValue)
                {
                    resultCode = AddResultDuplicateOperation;
                    return false;
                }
            }

            for (int i = 0; i < primarySelections.Count; i++)
            {
                JobSelectionEvidenceRecord existing = primarySelections[i];

                if (existing == null)
                {
                    continue;
                }

                if (existing.EventId.Value == eventValue)
                {
                    resultCode = AddResultEventAlreadyHasPrimaryJob;
                    return false;
                }
            }

            primarySelections.Add(
                new JobSelectionEvidenceRecord(
                    operationId,
                    eventId,
                    responsibilityChoiceId,
                    jobId));

            resultCode = AddResultAdded;
            return true;
        }

        public int GetSelectedCount(string jobId)
        {
            int count = 0;

            for (int i = 0; i < primarySelections.Count; i++)
            {
                JobSelectionEvidenceRecord record = primarySelections[i];

                if (record != null &&
                    record.JobId.Value == jobId)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
