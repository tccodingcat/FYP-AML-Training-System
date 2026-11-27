using System;
using System.Collections.Generic;
using System.Linq;

namespace AmlTrainer.Core
{
    public enum LedgerDirection { All, Incoming, Outgoing }

    public static class M3Ledger
    {
        public static ScenarioDefinition CreateScenario()
        {
            var scenario=ScenarioCatalog.CreateAll().Single(s=>s.Id=="L1");
            scenario.Id="M3-L1";
            scenario.Version="M3.2";
            scenario.RuleVersion="M3.1";
            scenario.Title="The pass-through account";
            scenario.Reasons=scenario.Reasons.Where(r=>new[]{"profile","rapid","unsupported","amount"}.Contains(r.Id)).ToList();
            scenario.Brief="Review account A101. Explore the dated transactions, compare them with the customer records, and document your findings. You can request supporting information before deciding whether to close the alert or refer it for internal review.";
            AddAccountHistory(scenario);
            scenario.Evidence[1].Body="Alert extract / 08 Sep 2026 / T01-T14\n\nSeven remitters each paid in HKD 40,000 (HKD 280,000 total). Each receipt was followed 20 minutes later by a cash withdrawal or transfer of HKD 39,000 (HKD 273,000 total).\n\nT15 is a separate salary credit on 09 Sep. The full register also includes earlier pay, rent, shopping and a refund. Use Transactions to compare these entries with the alert extract.";
            scenario.Evidence.Single(e=>e.Id=="L1-E6").Title="Supporting records";
            scenario.Requests.Single(r=>r.Id=="support").Reply="The customer could not provide the requested invoices or relationship records. The branch recorded this outcome in E6.";
            return scenario;
        }

        private static void AddAccountHistory(ScenarioDefinition scenario)
        {
            void Add(string id,string time,string counterparty,bool credit,double amount,string channel,string description)
            {
                scenario.Transactions.Add(new TransactionData {
                    Id=id, Time="2026-"+time, From=credit?counterparty:"A101", To=credit?"A101":counterparty,
                    Amount=amount, Channel=channel, Narrative=description
                });
            }
            Add("B01","08-09 09:00","Employer",true,12000,"Payroll","August salary");
            Add("B02","08-10 18:32","Market Lane Grocer",false,186.40,"Card","Groceries");
            Add("B03","08-11 07:48","City Transit",false,120,"Card","Travel card top-up");
            Add("B04","08-13 11:06","Harbour Mobile",false,88,"Direct debit","Mobile plan");
            Add("B05","08-15 12:21","Neighbourhood Pharmacy",false,134,"Card","Pharmacy purchase");
            Add("B06","08-16 08:05","Corner Cafe",false,36,"Card","Breakfast");
            Add("B07","08-17 20:43","Sam W.",true,85.50,"FPS","Transfer reference: shared dinner");
            Add("B08","08-19 10:15","District Electric",false,315.60,"Direct debit","Electricity bill");
            Add("B09","08-21 17:58","City Books",false,220,"Card","Books");
            Add("B10","08-23 13:10","Station Supply",false,64.50,"Card","Accessories");
            Add("B11","08-25 16:07","Station Supply",true,64.50,"Refund","Refund for purchase B10");
            Add("B12","08-28 19:22","Market Lane Grocer",false,273.80,"Card","Groceries");
            Add("B13","09-01 08:12","Residential landlord",false,4500,"Transfer","September rent");
            Add("B14","09-03 07:41","City Transit",false,150,"Card","Travel card top-up");
            Add("B15","09-05 19:04","Noodle House",false,78,"Card","Dinner");
            Add("B16","09-06 14:16","Neighbourhood Pharmacy",false,112,"Card","Pharmacy purchase");
            Add("B17","09-07 18:45","Cash",false,400,"ATM","Cash withdrawal");
            Add("B18","09-08 07:53","Corner Cafe",false,42,"Card","Breakfast");
            Add("B19","09-09 18:22","Market Lane Grocer",false,214.20,"Card","Groceries");
            Add("B20","09-10 20:11","Lee C.",true,110,"FPS","Transfer reference: shared meal");
        }

        public static List<TransactionData> Filter(ScenarioDefinition scenario, LedgerDirection direction, string channel, double minimum, double? maximum = null)
        {
            var account=scenario.Accounts.Single().Id;
            return scenario.Transactions
                .Where(t=>t.To==account || t.From==account)
                .Where(t=>direction!=LedgerDirection.Incoming || t.To==account)
                .Where(t=>direction!=LedgerDirection.Outgoing || t.From==account)
                .Where(t=>string.IsNullOrEmpty(channel) || t.Channel==channel)
                .Where(t=>t.Amount>=minimum)
                .Where(t=>!maximum.HasValue || t.Amount<=maximum.Value)
                .OrderBy(t=>t.Time,StringComparer.Ordinal)
                .ThenBy(t=>t.Id,StringComparer.Ordinal)
                .ToList();
        }
    }
}
