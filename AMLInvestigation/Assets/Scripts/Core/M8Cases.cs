using System;
using System.Collections.Generic;
using System.Linq;

namespace AmlTrainer.Core
{
    public static class M8Cases
    {
        public static ScenarioDefinition Create(string id)
        {
            var s=id=="M6-L1"?M6Cases.Main():M6Cases.Practice(id);
            s.Version=s.RuleVersion="M8.0";
            if(id=="M6-L1")
            {
                var alerts=s.RapidExamples.SelectMany(p=>new[]{p.Receipt,p.Outflow}).ToArray();
                s.TransactionLinkRules.Add(new TransactionLinkRule{ReasonId="profile",AllowedIds=alerts.Concat(new[]{"B01","T15"}).ToArray(),RequiresAlert=true});
                s.TransactionLinkRules.Add(new TransactionLinkRule{ReasonId="rapid",AllowedIds=alerts,RequiresRapidPair=true});
                s.Brief="Review the alert on 8 September against the customer's usual activity. Select transactions individually or use Select filtered, then Pin selected to collect an extract in the folder. In the notebook, link supporting documents and pinned transactions to the appropriate findings before deciding.";
            }
            else s.TransactionLinkRules.Add(new TransactionLinkRule{ReasonId="legitimate",AllowedIds=s.Transactions.Select(t=>t.Id).ToArray(),RequiresAll=true});
            return s;
        }

        public static int TransactionScore(ScenarioDefinition scenario,DecisionSubmission submission,ISet<string> activeReasons,out string explanation)
        {
            var rules=scenario.TransactionLinkRules.Where(r=>activeReasons.Contains(r.ReasonId)).ToList();
            var pinned=new HashSet<string>(submission.PinnedTransactionIds??new List<string>());
            var known=new HashSet<string>(scenario.Transactions.Select(t=>t.Id));
            var links=(submission.TransactionLinks??new List<TransactionReasonLink>()).Where(l=>l!=null)
                .GroupBy(l=>l.ReasonId+"|"+l.TransactionId).Select(g=>g.First()).ToList();
            int wrong=links.Count(l=>!submission.ReasonIds.Contains(l.ReasonId) || !pinned.Contains(l.TransactionId) || !known.Contains(l.TransactionId) ||
                !rules.Any(r=>r.ReasonId==l.ReasonId && r.AllowedIds.Contains(l.TransactionId)));
            int supported=0;
            foreach(var rule in rules)
            {
                var ids=new HashSet<string>(links.Where(l=>l.ReasonId==rule.ReasonId && pinned.Contains(l.TransactionId) && known.Contains(l.TransactionId)).Select(l=>l.TransactionId));
                bool valid=submission.ReasonIds.Contains(rule.ReasonId) && ids.Any(rule.AllowedIds.Contains);
                if(rule.RequiresRapidPair)valid &= scenario.RapidExamples.Any(p=>ids.Contains(p.Receipt)&&ids.Contains(p.Outflow));
                if(rule.RequiresAlert)valid &= scenario.RapidExamples.Any(p=>ids.Contains(p.Receipt)||ids.Contains(p.Outflow));
                if(rule.RequiresAll)valid &= rule.AllowedIds.All(ids.Contains);
                if(valid)supported++;
            }
            int earned=rules.Count==0?0:(int)Math.Round(8d*supported/rules.Count,MidpointRounding.AwayFromZero);
            int score=Math.Max(0,earned-2*wrong);
            explanation=$"Transaction links: {score}/8. Supported finding groups: {supported}/{rules.Count}. Incorrect transaction-reason links: {wrong} (-2 each). Pinning alone earns no points. Documents are assessed separately (12 linking points).";
            return score;
        }
    }
}
