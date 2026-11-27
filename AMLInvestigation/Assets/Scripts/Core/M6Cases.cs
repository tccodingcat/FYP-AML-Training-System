using System;
using System.Linq;

namespace AmlTrainer.Core
{
    public static class M6Cases
    {
        public static ScenarioDefinition Main()
        {
            var scenario = M3Ledger.CreateScenario();
            scenario.Id = "M6-L1";
            scenario.Version = scenario.RuleVersion = "M6.0";
            scenario.Title = "Account A101 review";
            scenario.Brief = "An alert was raised on 8 September. Compare the activity that day with the customer's usual payments. If you identify rapid onward movement, pin a receipt and the related outflow in Transactions. Cite the documents supporting each finding before submitting your decision.";
            var register = scenario.Evidence.Single(e => e.Id == "L1-E2");
            register.Title = "Account statement";
            register.Body = "A101 / 09 Aug to 10 Sep 2026 / HKD\n\nThe Transactions tab contains all 35 posted entries for this statement. Each entry lists its posting time, amount, direction, channel and counterparty. Compare alert-day entries with the customer's other activity.";
            for (int i = 1; i < 14; i += 2)
            {
                // These authored examples identify the seven corresponding entries in this case.
                var receipt = "T" + i.ToString("00");
                var outflow = "T" + (i + 1).ToString("00");
                scenario.RapidExamples.Add(new LedgerExample { Receipt = receipt, Outflow = outflow });
                var row = scenario.Transactions.Single(t => t.Id == outflow);
                row.Narrative = row.Channel == "ATM" ? "Cash withdrawal" : "Outgoing bank transfer";
            }
            return scenario;
        }

        public static ScenarioDefinition Practice(string id)
        {
            var scenario = ScenarioCatalog.CreateAll().Single(s => s.Id == id && s.IsPractice);
            scenario.Version = scenario.RuleVersion = "M6.0";
            scenario.Title = "Account " + scenario.Accounts.Single().Id + " review";
            scenario.Brief = "Review the payment alert. Use the account records to decide whether you can explain the movement of funds or need more information.";
            scenario.Reasons = scenario.Reasons.Where(r =>
                r.Id == "rapid" || r.Id == "legitimate" || r.Id == "gap" || r.Id == "profile").ToList();
            if (id == "P-CLOSE")
            {
                var statement = scenario.Evidence.Single(e => e.Id == "PC-E2");
                statement.Title = "Solicitor's completion statement";
                statement.Body = "01 Sep / Sale solicitor / HKD 600,000 due to Jamie Cheung from the completed sale.\n\n03 Sep / Purchase solicitor / HKD 600,000 due from Jamie Cheung for the deposit on a new property. Compare these dates, counterparties and amounts with the two ledger entries.";
            }
            else
            {
                var intake = scenario.Evidence.Single(e => e.Id == "PR-E2");
                intake.Title = "Documents on file";
                intake.Body = "The customer file includes the onboarding profile and payment reference. No invoice or payer confirmation was enclosed when the alert was opened.";
            }
            return scenario;
        }

        public static bool UsesCitations(ScenarioDefinition scenario) => scenario.RapidExamples?.Count > 0;

        public static bool HasRapidCitation(ScenarioDefinition scenario, DecisionSubmission submission)
        {
            return UsesCitations(scenario) && submission.ReasonIds.Contains("rapid") &&
                scenario.RapidExamples.Any(p => p.Receipt == submission.CitedReceipt && p.Outflow == submission.CitedOutflow) &&
                scenario.Transactions.Any(t => t.Id == submission.CitedReceipt && t.To == scenario.Accounts[0].Id) &&
                scenario.Transactions.Any(t => t.Id == submission.CitedOutflow && t.From == scenario.Accounts[0].Id);
        }
    }
}
