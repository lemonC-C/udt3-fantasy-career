#if UNITY_EDITOR
using System;
using System.Text;

namespace UDT3.EditorTools
{
    /// <summary>Fixture-only tests of authoring validation; no Asset, runtime state or save is written.</summary>
    public static class StableIdRegistrySelfTest
    {
        private static int assertions;

        public static int Execute()
        {
            assertions = 0;
            ApprovedAndTypedReferences();
            InvalidDeclarations();
            EvidenceStatuses();
            ClosedDomains();
            EnumDomainsAndExactStrings();
            StylePairs();
            EvidencePayloads();
            ExplicitAssetScopes();
            DeterminismAndReadOnlyInputs();
            return assertions;
        }

        private static RegistryEntry Entry(string id, string kind, string status = "ApprovedExisting") =>
            new RegistryEntry { id = id, kind = kind, status = status, source = "SELF_TEST_FIXTURE_ONLY", notes = "Never registered as content." };

        private static RegistrySourceLedger Ledger(params RegistryEntry[] entries) =>
            new RegistrySourceLedger { status = "SELF_TEST_FIXTURE_ONLY", entries = entries };

        private static RegistryReference Reference(string id, string kind, string scope = "Current", bool local = false) =>
            new RegistryReference { id = id, kind = kind, scope = scope, localDefinition = local,
                path = "fixture/content", propertyPath = "fixture.reference", eventId = "EV_CORE_FIXTURE" };

        private static void Check(bool okay, string message)
        {
            assertions++;
            if (!okay) throw new InvalidOperationException("Registry self-test " + assertions + ": " + message);
        }

        private static void Finding(StableIdRegistryValidation validator, string code, string severity)
        {
            bool found = false;
            foreach (var item in validator.Findings)
                if (item.code == code && item.severity == severity) found = true;
            Check(found, "Missing " + severity + " / " + code);
        }

        private static void ApprovedAndTypedReferences()
        {
            var entries = new[] {
                Entry("JOB_FIXTURE", "Job"), Entry("STAT_FIXTURE", "Stat"),
                Entry("NPC_FIXTURE", "Npc"), Entry("N_FIXTURE", "Node"),
                Entry("CHO_FIXTURE", "Choice"), Entry("CH_FIXTURE", "Choice"),
                Entry("DLG_FIXTURE", "Dialogue"), Entry("OP_FIXTURE", "Operation"),
                Entry("BOOK_FIXTURE", "Item") };
            var validator = new StableIdRegistryValidation(Ledger(entries));
            foreach (var entry in entries) validator.Check(Reference(entry.id, entry.kind));
            validator.Check(Reference("NPC_FIXTURE", "Actor"));
            validator.Check(Reference("N_FIXTURE", "DialogueNode"));
            validator.Check(Reference("CHO_FIXTURE", "DialogueChoice"));
            validator.Check(Reference("DLG_FIXTURE", "DialogueScene"));
            validator.Check(Reference("OP_FIXTURE", "ResultOperation"));
            validator.Check(Reference("BOOK_FIXTURE", "InventoryItem"));
            Check(validator.Findings.Count == 0, "Approved references and declared kind families must pass.");
            Check(validator.Find("JOB_FIXTURE") == entries[0], "Find did not preserve the source declaration.");
            Check(validator.Find(null) == null, "Find(null) must be unknown.");

            validator.Check(Reference("JOB_FIXTURE", "Stat"));
            Finding(validator, "REFERENCE_KIND_MISMATCH", "ERROR");
            Check(validator.Count("ERROR") == 1, "Wrong kind must not create a false approved reference.");
            var mismatch = validator.Findings[0];
            Check(mismatch.path == "fixture/content" && mismatch.propertyPath == "fixture.reference" &&
                mismatch.eventId == "EV_CORE_FIXTURE" && mismatch.source == "SELF_TEST_FIXTURE_ONLY",
                "Typed error lost its content location or source provenance.");
        }

        private static void InvalidDeclarations()
        {
            var validator = new StableIdRegistryValidation(Ledger(
                Entry("JOB_FIXTURE", "Job"), Entry("JOB_FIXTURE", "Job")));
            Finding(validator, "REGISTRY_DUPLICATE_ID", "ERROR");
            Check(validator.Count("ERROR") == 1, "Duplicate permanent ID must be rejected once.");

            validator = new StableIdRegistryValidation(Ledger(
                Entry("JOB_FIXTURE", "Job"), Entry("JOB_FIXTURE", "Stat")));
            Finding(validator, "REGISTRY_DUPLICATE_ID", "ERROR");
            Check(validator.Find("JOB_FIXTURE").kind == "Job", "Duplicate kind must not replace the first definition.");

            validator = new StableIdRegistryValidation(Ledger(Entry("JOB_FIXTURE", "Stat")));
            Finding(validator, "REGISTRY_NAMESPACE", "ERROR");
            validator = new StableIdRegistryValidation(Ledger(null, Entry(" ", "Job")));
            Finding(validator, "REGISTRY_EMPTY_ID", "ERROR");
            Check(validator.Count("ERROR") == 2, "Null and blank definitions must both be reported.");
            validator = new StableIdRegistryValidation(null);
            Finding(validator, "REGISTRY_INPUT_MISSING", "ERROR");
            validator = new StableIdRegistryValidation(new RegistrySourceLedger());
            Finding(validator, "REGISTRY_INPUT_MISSING", "ERROR");

            var noSource = Entry("JOB_FIXTURE", "Job"); noSource.source = "";
            validator = new StableIdRegistryValidation(Ledger(noSource));
            Finding(validator, "REGISTRY_SOURCE_MISSING", "ERROR");
            validator = new StableIdRegistryValidation(Ledger(Entry("JOB_FIXTURE", "Job", "UnspecifiedApproval")));
            Finding(validator, "REGISTRY_STATUS_UNKNOWN", "ERROR");
        }

        private static void EvidenceStatuses()
        {
            var validator = new StableIdRegistryValidation(Ledger(Entry("JOB_FIXTURE", "Job", "Tombstone")));
            Check(validator.Count("ERROR") == 0, "Tombstone declaration itself must be preserved.");
            validator.Check(Reference("JOB_FIXTURE", "Job", "Historical"));
            Finding(validator, "HISTORICAL_TOMBSTONE_PRESERVED", "INFO");
            Check(validator.Count("ERROR") == 0, "Historical Tombstone must not be treated as current content.");
            validator.Check(Reference("JOB_FIXTURE", "Job"));
            Finding(validator, "CURRENT_TOMBSTONE_REFERENCE", "ERROR");
            Check(validator.Find("JOB_FIXTURE").status == "Tombstone", "Current check must not activate or alias a Tombstone.");
            Check(validator.Find("JOB_ALCHEMIST") == null, "Checking a Tombstone must not create an Alchemist alias.");

            validator = new StableIdRegistryValidation(Ledger(Entry("MEM_FIXTURE", "Memory", "Candidate")));
            validator.Check(Reference("MEM_FIXTURE", "Memory"));
            Finding(validator, "CURRENT_CANDIDATE_REFERENCE", "ERROR");

            validator = new StableIdRegistryValidation(Ledger(Entry("MEM_FIXTURE", "Memory", "Historical")));
            validator.Check(Reference("MEM_FIXTURE", "Memory", "Historical"));
            Check(validator.Findings.Count == 0, "Historical declaration must remain available to historical inspection.");
            validator.Check(Reference("MEM_FIXTURE", "Memory"));
            Finding(validator, "CURRENT_HISTORICAL_REFERENCE", "ERROR");

            validator = new StableIdRegistryValidation(Ledger(Entry("MEM_FIXTURE", "Memory", "ObservedUnverified")));
            validator.Check(Reference("MEM_FIXTURE", "Memory"));
            Finding(validator, "CURRENT_APPROVAL_UNVERIFIED", "GAP");
            Check(validator.Count("ERROR") == 0 && validator.Count("GAP") == 1, "Observed evidence must not be fabricated approval or an unknown-ID error.");

            validator = new StableIdRegistryValidation(Ledger(Entry("MEM_FIXTURE", "Memory", "CurrentTargetReview")));
            validator.Check(Reference("MEM_FIXTURE", "Memory"));
            Finding(validator, "CURRENT_REVIEW_TARGET_REFERENCE", "GAP");
            Check(validator.Count("ERROR") == 0, "Exact REVIEW target is distinct from a final LOCK.");

            validator = new StableIdRegistryValidation(Ledger());
            validator.Check(Reference("MEM_FIXTURE", "Memory"));
            Finding(validator, "UNREGISTERED_REFERENCE", "ERROR");
            validator = new StableIdRegistryValidation(Ledger());
            validator.Check(Reference("MEM_FIXTURE", "Memory", "Current", true));
            Finding(validator, "LOCAL_APPROVAL_UNVERIFIED", "GAP");
            Check(validator.Find("MEM_FIXTURE") == null, "Local structural evidence must not register a canonical ID.");

            validator = new StableIdRegistryValidation(Ledger());
            validator.Check(Reference("STAT_FIXTURE", "Job"));
            Finding(validator, "REFERENCE_NAMESPACE", "ERROR");
            Finding(validator, "UNREGISTERED_REFERENCE", "ERROR");
            validator.Check(null); validator.Check(Reference("", "Job"));
            Check(validator.Count("ERROR") == 2, "Optional empty references must not invent content or diagnostics.");
        }

        private static void ClosedDomains()
        {
            var ledger = Ledger(Entry("JOB_FIXTURE_A", "Job"), Entry("JOB_FIXTURE_B", "Job"));
            ledger.requirements = new[] { new RegistryRequirement { kind = "Job", ids = new[] { "JOB_FIXTURE_A", "JOB_FIXTURE_B" } } };
            var validator = new StableIdRegistryValidation(ledger);
            Check(validator.Findings.Count == 0, "Exact closed active domain must pass.");

            ledger = Ledger(Entry("JOB_FIXTURE_A", "Job"));
            ledger.requirements = new[] { new RegistryRequirement { kind = "Job", ids = new[] { "JOB_FIXTURE_A", "JOB_FIXTURE_B" } } };
            validator = new StableIdRegistryValidation(ledger);
            Finding(validator, "REQUIRED_DOMAIN_MISSING", "ERROR");

            ledger = Ledger(Entry("JOB_FIXTURE_A", "Job"), Entry("JOB_FIXTURE_B", "Job"));
            ledger.requirements = new[] { new RegistryRequirement { kind = "Job", ids = new[] { "JOB_FIXTURE_A" } } };
            validator = new StableIdRegistryValidation(ledger);
            Finding(validator, "REQUIRED_DOMAIN_EXTRA", "ERROR");

            ledger = Ledger(Entry("JOB_FIXTURE_A", "Job", "Tombstone"));
            ledger.requirements = new[] { new RegistryRequirement { kind = "Job", ids = new[] { "JOB_FIXTURE_A" } } };
            validator = new StableIdRegistryValidation(ledger);
            Finding(validator, "REQUIRED_DOMAIN_INACTIVE", "ERROR");

            ledger = Ledger(Entry("JOB_FIXTURE_A", "Job"), Entry("JOB_FIXTURE_OLD", "Job", "Tombstone"));
            ledger.requirements = new[] { new RegistryRequirement { kind = "Job", ids = new[] { "JOB_FIXTURE_A" } } };
            validator = new StableIdRegistryValidation(ledger);
            Check(validator.Findings.Count == 0, "A preserved Tombstone outside the current closed domain is not an active extra.");

            ledger = Ledger(Entry("JOB_FIXTURE_A", "Job"));
            ledger.requirements = new[] { new RegistryRequirement { kind = "Job", ids = new[] { "JOB_FIXTURE_A", "JOB_FIXTURE_A" } } };
            validator = new StableIdRegistryValidation(ledger);
            Finding(validator, "REQUIRED_DOMAIN_DUPLICATE", "ERROR");
        }

        private static void EnumDomainsAndExactStrings()
        {
            var ledger = Ledger(Entry("JOB_FIXTURE", "Job"));
            ledger.enumDomains = new[] {
                new RegistryRequirement { kind = "FixtureResult", ids = new[] { "NONE", "FOUND" } },
                new RegistryRequirement { kind = "FixtureStatVariant", ids = new[] { "NONE", "BASIC" } } };
            var validator = new StableIdRegistryValidation(ledger);
            Check(validator.Findings.Count == 0, "Same enum token in distinct type domains must be legal.");
            Check(validator.ContainsEnum("FixtureResult", "NONE") && validator.ContainsEnum("FixtureStatVariant", "NONE"),
                "Per-kind enum lookup must retain both NONE values.");
            Check(!validator.ContainsEnum("FixtureResult", "BASIC") && !validator.ContainsEnum("FixtureStatVariant", "FOUND"),
                "Enum values must not leak across kinds.");
            Check(!validator.ContainsEnum("FixtureResult", "0") && !validator.ContainsEnum("FixtureResult", "none") &&
                !validator.ContainsEnum("fixtureresult", "NONE") && !validator.ContainsEnum(null, null),
                "Numeric ordinal and case-insensitive lookups must not become string authority.");
            Check(validator.Find("job_fixture") == null && !StableIdRegistryValidation.NamespaceMatches("job_fixture", "Job"),
                "Stable IDs must retain exact ordinal string comparison.");
            validator.Check(Reference("0", "Job"));
            Finding(validator, "REFERENCE_NAMESPACE", "ERROR");
            Finding(validator, "UNREGISTERED_REFERENCE", "ERROR");

            ledger = Ledger();
            ledger.enumDomains = new[] { new RegistryRequirement { kind = "FixtureResult", ids = new[] { "NONE", "NONE" } } };
            validator = new StableIdRegistryValidation(ledger);
            Finding(validator, "ENUM_VALUE_DUPLICATE", "ERROR");
            ledger.enumDomains = new[] {
                new RegistryRequirement { kind = "FixtureResult", ids = new[] { "NONE" } },
                new RegistryRequirement { kind = "FixtureResult", ids = new[] { "FOUND" } } };
            validator = new StableIdRegistryValidation(ledger);
            Finding(validator, "ENUM_DOMAIN_DUPLICATE", "ERROR");
        }

        private static void StylePairs()
        {
            var validator = new StableIdRegistryValidation(Ledger());
            string[,] pairs = { { "AXIS_EI", "STYLE_E", "STYLE_I" }, { "AXIS_SN", "STYLE_S", "STYLE_N" },
                { "AXIS_TF", "STYLE_T", "STYLE_F" }, { "AXIS_JP", "STYLE_J", "STYLE_P" } };
            for (int index = 0; index < pairs.GetLength(0); index++)
            {
                validator.CheckAxisSides(pairs[index, 0], pairs[index, 1], pairs[index, 2], "fixture/axis", "SELF_TEST_FIXTURE_ONLY");
                validator.CheckAxisSides(pairs[index, 0], pairs[index, 2], pairs[index, 1], "fixture/axis", "SELF_TEST_FIXTURE_ONLY");
            }
            Check(validator.Findings.Count == 0, "Four approved axes must allow their distinct pair in either display order.");
            validator.CheckAxisSides("AXIS_EI", "STYLE_E", "STYLE_E", "fixture/axis", "SELF_TEST_FIXTURE_ONLY");
            validator.CheckAxisSides("AXIS_EI", "STYLE_E", "STYLE_F", "fixture/axis", "SELF_TEST_FIXTURE_ONLY");
            validator.CheckAxisSides("AXIS_UNKNOWN", "STYLE_E", "STYLE_I", "fixture/axis", "SELF_TEST_FIXTURE_ONLY");
            validator.CheckAxisSides(null, null, null, "fixture/axis", "SELF_TEST_FIXTURE_ONLY");
            Check(validator.Count("ERROR") == 4, "Duplicate, cross-axis, unknown and null pairs must each fail.");
            Finding(validator, "AXIS_SIDE_PAIR", "ERROR");
        }

        private static void EvidencePayloads()
        {
            var validator = new StableIdRegistryValidation(Ledger());
            validator.CheckEvidencePayload("OP_FIXTURE_JOB", "EV_CORE_FIXTURE", "EV_CORE_FIXTURE",
                "CHO_FIXTURE_RESP", "CHO_FIXTURE_RESP", "JOB_FIXTURE", "JOB_FIXTURE", null, "", "fixture/job");
            validator.CheckEvidencePayload("OP_FIXTURE_STYLE", "EV_CORE_FIXTURE", "EV_CORE_FIXTURE",
                "CHO_FIXTURE_STYLE_J", "CHO_FIXTURE_STYLE_J", "AXIS_JP", "AXIS_JP", "STYLE_J", "STYLE_J", "fixture/style");
            Check(validator.Findings.Count == 0, "Matching Job and Style provenance and payloads must pass.");

            void RejectPayload(string operationId, string eventId, string sourceEventId,
                string expectedChoiceId, string sourceChoiceId, string expectedKey, string actualKey,
                string expectedValue, string actualValue, string path)
            {
                var invalid = new StableIdRegistryValidation(Ledger());
                invalid.CheckEvidencePayload(operationId, eventId, sourceEventId, expectedChoiceId, sourceChoiceId,
                    expectedKey, actualKey, expectedValue, actualValue, path);
                Finding(invalid, "EVIDENCE_PAYLOAD_MISMATCH", "ERROR");
                Check(invalid.Count("ERROR") == 1 && invalid.Findings[0].id == operationId &&
                    invalid.Findings[0].kind == "Operation" && invalid.Findings[0].eventId == eventId &&
                    invalid.Findings[0].path == path && invalid.Findings[0].propertyPath == "resultOperations",
                    "Corrupt payload must retain its operation and source location without duplicate errors.");
            }

            RejectPayload("OP_FIXTURE_JOB", "EV_CORE_FIXTURE", "EV_CORE_OTHER",
                "CHO_FIXTURE_RESP", "CHO_FIXTURE_RESP", "JOB_FIXTURE", "JOB_FIXTURE", null, "", "fixture/job-event");
            RejectPayload("OP_FIXTURE_JOB", "EV_CORE_FIXTURE", "EV_CORE_FIXTURE",
                "CHO_FIXTURE_RESP", "CHO_FIXTURE_OTHER", "JOB_FIXTURE", "JOB_FIXTURE", null, "", "fixture/job-choice");
            RejectPayload("OP_FIXTURE_JOB", "EV_CORE_FIXTURE", "EV_CORE_FIXTURE",
                "CHO_FIXTURE_RESP", "CHO_FIXTURE_RESP", "JOB_FIXTURE", "JOB_OTHER", null, "", "fixture/job-key");
            RejectPayload("OP_FIXTURE_STYLE", "EV_CORE_FIXTURE", "EV_CORE_OTHER",
                "CHO_FIXTURE_STYLE_J", "CHO_FIXTURE_STYLE_J", "AXIS_JP", "AXIS_JP", "STYLE_J", "STYLE_J", "fixture/style-event");
            RejectPayload("OP_FIXTURE_STYLE", "EV_CORE_FIXTURE", "EV_CORE_FIXTURE",
                "CHO_FIXTURE_STYLE_J", "CHO_FIXTURE_STYLE_P", "AXIS_JP", "AXIS_JP", "STYLE_J", "STYLE_J", "fixture/style-choice");
            RejectPayload("OP_FIXTURE_STYLE", "EV_CORE_FIXTURE", "EV_CORE_FIXTURE",
                "CHO_FIXTURE_STYLE_J", "CHO_FIXTURE_STYLE_J", "AXIS_JP", "AXIS_TF", "STYLE_J", "STYLE_J", "fixture/style-axis");
            RejectPayload("OP_FIXTURE_STYLE", "EV_CORE_FIXTURE", "EV_CORE_FIXTURE",
                "CHO_FIXTURE_STYLE_J", "CHO_FIXTURE_STYLE_J", "AXIS_JP", "AXIS_JP", "STYLE_J", "STYLE_P", "fixture/style-side");
            RejectPayload("OP_FIXTURE_STYLE", "EV_CORE_FIXTURE", "EV_CORE_FIXTURE",
                "CHO_FIXTURE_STYLE_J", "CHO_FIXTURE_STYLE_J", "AXIS_JP", "AXIS_JP", "STYLE_J", null, "fixture/style-missing-side");
        }

        private static void ExplicitAssetScopes()
        {
            const string path = "Assets/Fixture/HistoricalCore.asset";
            const string guid = "fixture-known-guid";
            var declared = new RegistryAssetScope { path = path, guid = guid, source = "SELF_TEST_FIXTURE_ONLY" };
            var historical = new[] { declared };
            Check(StableIdRegistryValidation.ClassifyCoreAsset(path, guid, false, historical) == "Historical",
                "Historical classification requires exact path, GUID and retained source.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset(path, guid, true, historical) == "Current",
                "Current Catalog membership must override a historical declaration.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset("Assets/Fixture/NewCore.asset", "fixture-new-guid", true, null) == "Current",
                "A current Catalog asset is current even without a historical list.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset("Assets/Fixture/NewCore.asset", "fixture-new-guid", false, historical) == "Unclassified",
                "New asset outside the Catalog must not become historical automatically.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset(path, "fixture-wrong-guid", false, historical) == "Unclassified",
                "Path reuse with a different GUID must not inherit historical scope.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset("Assets/Fixture/OtherCore.asset", guid, false, historical) == "Unclassified",
                "Matching GUID at another path must not inherit an unrelated historical declaration.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset(path, guid, false, null) == "Unclassified",
                "Missing historical list must preserve unclassified state.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset(path, guid, false, new RegistryAssetScope[] { null }) == "Unclassified",
                "Null historical entry must not suppress classification diagnostics.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset(path, guid, false,
                new[] { new RegistryAssetScope { path = path, guid = guid, source = " " } }) == "Unclassified",
                "An unsourced historical entry must not waive current-data validation.");
            Check(StableIdRegistryValidation.ClassifyCoreAsset(path.ToLowerInvariant(), guid, false, historical) == "Unclassified",
                "Historical path evidence must use exact ordinal matching.");
            Check(declared.path == path && declared.guid == guid && declared.source == "SELF_TEST_FIXTURE_ONLY",
                "Asset classification mutated its historical evidence.");
        }

        private static void DeterminismAndReadOnlyInputs()
        {
            var entry = Entry("MEM_FIXTURE", "Memory", "Candidate");
            var ledger = Ledger(entry);
            var reference = Reference("MEM_FIXTURE", "Memory");
            var first = new StableIdRegistryValidation(ledger);
            var second = new StableIdRegistryValidation(ledger);
            first.Check(reference); second.Check(reference);
            Check(Trace(first) == Trace(second), "Same source and reference must produce the same ordered findings.");
            Check(ledger.entries.Length == 1 && ReferenceEquals(ledger.entries[0], entry) &&
                entry.id == "MEM_FIXTURE" && entry.kind == "Memory" && entry.status == "Candidate" &&
                entry.source == "SELF_TEST_FIXTURE_ONLY" && entry.notes == "Never registered as content." &&
                !entry.currentTargetReview, "Validation mutated evidence or inferred approval.");
            Check(reference.id == "MEM_FIXTURE" && reference.kind == "Memory" && reference.scope == "Current" &&
                reference.path == "fixture/content" && reference.propertyPath == "fixture.reference" &&
                reference.eventId == "EV_CORE_FIXTURE" && !reference.localDefinition,
                "Validation mutated a content reference.");
        }

        private static string Trace(StableIdRegistryValidation validator)
        {
            var result = new StringBuilder();
            foreach (var finding in validator.Findings)
                result.Append(finding.severity).Append('|').Append(finding.code).Append('|').Append(finding.id).Append('|')
                    .Append(finding.kind).Append('|').Append(finding.path).Append('|').Append(finding.propertyPath).Append('|')
                    .Append(finding.eventId).Append('|').Append(finding.source).Append('|').Append(finding.message).Append('\n');
            return result.ToString();
        }
    }
}
#endif
