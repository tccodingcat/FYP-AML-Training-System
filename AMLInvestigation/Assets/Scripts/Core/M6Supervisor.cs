using System.Linq;

namespace AmlTrainer.Core
{
    public static class M6Supervisor
    {
        public static string Heading(InvestigationSession attempt)
        {
            var decision = attempt.Submission.Action == Disposition.Close ? "Closure" : "Referral";
            return decision + (attempt.Result.ActionScore == 30 ? " supported" : " needs review");
        }

        public static string Message(ScenarioDefinition scenario, InvestigationSession attempt)
        {
            var submission = attempt.Submission;
            var closing = submission.Action == Disposition.Close;
            if (scenario.Id == "P-CLOSE")
            {
                if (!closing)
                    return "The solicitor's statement matches the incoming sale proceeds and outgoing deposit. Which transaction remains unexplained after that comparison?";
                return Linked(submission, "legitimate", "PC-E1", "PC-E2")
                    ? "You linked the planned deposit and the solicitor's statement. Both entries match the documented property transaction, which supports closure."
                    : "The documented sale and deposit support closure. Link the customer profile and solicitor's statement to the finding that explains the payment.";
            }
            if (scenario.Id == "P-REQUEST")
            {
                if (!attempt.AvailableEvidence.Contains("PR-E3"))
                {
                    var next = "Request invoice INV-17 and the payer relationship to reconcile the receipt.";
                    return closing ? "The receipt is still unexplained. " + next
                        : "The payment fits the customer's line of work. Its reference leaves a question you can resolve. " + next;
                }
                if (!closing)
                    return "The reply matches the payer and HKD 28,000 receipt to invoice INV-17. Which concern still justifies referral after that match?";
                return Linked(submission, "legitimate", "PR-E1", "PR-E3")
                    ? "You matched the payer and receipt to INV-17 in the reply. That evidence resolves the original question and supports closure."
                    : "The payer and receipt match INV-17. Link the payment record and the reply to explain why this alert can close.";
            }

            if (M6Cases.HasRapidCitation(scenario, submission))
            {
                var pair = submission.CitedReceipt + " and " + submission.CitedOutflow;
                return closing
                    ? "You traced " + pair + ". The rapid outflow remains unexplained. What evidence supports closing the alert?"
                    : "Your cited entries " + pair + " show funds moving out shortly after receipt. That pattern and the declared personal use support internal review.";
            }
            return closing
                ? "The repeated receipts and outflows remain unexplained. Compare one pair with the customer's usual activity before closing."
                : "Internal review is warranted. Strengthen your record by linking the rapid-movement finding to a receipt and its corresponding outflow.";
        }

        private static bool Linked(DecisionSubmission submission, string reason, params string[] documents)
        {
            return submission.ReasonIds.Contains(reason) &&
                documents.All(id => submission.Pairs.Any(p => p.ReasonId == reason && p.EvidenceId == id));
        }
    }
}
