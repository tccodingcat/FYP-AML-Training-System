using System;
using System.Collections.Generic;
using System.Linq;

namespace AmlTrainer.Core
{
    public static class PolicyEngine
    {
        public static bool Applies(IEnumerable<string> requires, IEnumerable<string> excludes, ISet<string> available)
            => requires.All(available.Contains) && !excludes.Any(available.Contains);

        public static EvaluationResult Evaluate(ScenarioDefinition scenario, InvestigationSession session, DecisionSubmission submission)
        {
            var result = new EvaluationResult();
            // Authority is scenario data plus the session's acquired evidence, never UI text or viewed flags.
            var available = new HashSet<string>(session.AvailableEvidence.Intersect(scenario.Evidence.Select(e => e.Id)));
            var active = scenario.Rules.Where(r => Applies(r.Requires, r.Excludes, available)).ToList();
            var expectedEvidence = new HashSet<string>(active.SelectMany(r => r.Evidence).Where(available.Contains));
            var expectedReasons = new HashSet<string>(active.Select(r => r.ReasonId));
            var chosenEvidence = new HashSet<string>(submission.EvidenceIds);
            var chosenReasons = new HashSet<string>(submission.ReasonIds);
            var expectedPairs = new HashSet<string>(active.SelectMany(r => r.Evidence.Where(available.Contains).Select(e => r.ReasonId + "|" + e)));
            var chosenPairs = new HashSet<string>(submission.Pairs.Select(p => p.ReasonId + "|" + p.EvidenceId));
            int validPairs = submission.Pairs.Where(p => chosenReasons.Contains(p.ReasonId) && chosenEvidence.Contains(p.EvidenceId))
                .Select(p => p.ReasonId + "|" + p.EvidenceId).Distinct().Count(expectedPairs.Contains);
            result.EvidenceScore = Score(25, chosenEvidence.Count(expectedEvidence.Contains), expectedEvidence.Count, chosenEvidence.Count(e => !expectedEvidence.Contains(e)), 5);
            result.ReasonScore = Score(25, chosenReasons.Count(expectedReasons.Contains), expectedReasons.Count, chosenReasons.Count(r => !expectedReasons.Contains(r)), 10);
            bool citeRows = M6Cases.UsesCitations(scenario);
            bool pairedRows = citeRows && M6Cases.HasRapidCitation(scenario, submission);
            bool transactionMode=scenario.TransactionLinkRules.Count>0;
            result.PairScore = Score(citeRows ? 12 : 20, validPairs, expectedPairs.Count, chosenPairs.Count - validPairs, 5)
                + (pairedRows ? 8 : 0);
            if(transactionMode)
            {
                int transactions=M8Cases.TransactionScore(scenario,submission,expectedReasons,out var explanation);
                result.PairScore=Score(12,validPairs,expectedPairs.Count,chosenPairs.Count-validPairs,5)+transactions;
                result.Feedback.Add(explanation);
            }
            var policy = scenario.Policies.LastOrDefault(p => Applies(p.Requires, p.Excludes, available));
            bool requestValid = submission.Action != Disposition.RequestInformation ||
                (scenario.Requests.Any(r => r.Id == submission.RequestId && !session.Requested.Contains(r.Id)) &&
                policy != null && policy.AcceptedRequestIds.Contains(submission.RequestId));
            result.ActionScore = policy != null && policy.Accepted.Contains(submission.Action) && requestValid ? 30 : 0;
            result.Total = result.EvidenceScore + result.ReasonScore + result.ActionScore + result.PairScore;
            foreach (var r in active)
            {
                result.TriggeredRules.Add(r.Id);
                bool supported = chosenReasons.Contains(r.ReasonId) && r.Evidence.Where(available.Contains).All(e => chosenPairs.Contains(r.ReasonId + "|" + e) && chosenEvidence.Contains(e));
                if (citeRows && r.ReasonId == "rapid") supported &= pairedRows;
                result.Feedback.Add((supported ? "Supported: " : "Review: ") + r.Explanation + " [" + r.Id + "; evidence " + string.Join(", ", r.Evidence) + "]");
            }
            if (citeRows && !transactionMode)
            {
                string receipt = string.IsNullOrEmpty(submission.CitedReceipt) ? "none" : submission.CitedReceipt;
                string outflow = string.IsNullOrEmpty(submission.CitedOutflow) ? "none" : submission.CitedOutflow;
                result.Feedback.Add("Rapid movement / cited receipt: " + receipt + ", cited outflow: " + outflow + ". " +
                    (pairedRows ? "These entries support the finding (+8 linking points)." :
                    "Compare the receipt with the near-equal outflow 20 minutes later. An ordinary salary credit alone does not establish this pattern (0/8 row-link points)."));
            }
            result.Feedback.Add((result.ActionScore == 30 ? "Appropriate action. " : "Reconsider the action. ") + (policy?.Explanation ?? "No applicable action policy; contact the facilitator."));
            foreach (var e in chosenEvidence.Except(expectedEvidence).OrderBy(x => x)) result.Feedback.Add("Evidence " + e + " is not relevant/available for the active findings (-5 evidence points).");
            foreach (var r in chosenReasons.Except(expectedReasons).OrderBy(x => x)) result.Feedback.Add("Reason " + r + " is not supported by the available material (-10 reason points).");
            if (chosenPairs.Count > validPairs) result.Feedback.Add("Unsupported or unselected reason-evidence links: " + (chosenPairs.Count - validPairs) + " (-5 pairing points each).");
            result.Feedback.Add("Optional notes are saved for human review, not automatically scored. All component scores are clamped to their ranges.");
            return result;
        }
        static int Score(int maximum, int correct, int expected, int wrong, int penalty)
            => Math.Max(0, Math.Min(maximum, (expected == 0 ? 0 : (int)Math.Round(maximum * correct / (double)expected, MidpointRounding.AwayFromZero)) - wrong * penalty));
    }
}
