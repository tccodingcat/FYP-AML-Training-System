using System.Collections.Generic;
using System;
using System.Linq;
namespace AmlTrainer.Core
{
    public static class ScenarioCatalog
    {
        public const string Guidance="HKMA (2023), Guidance Paper on Transaction Monitoring, Transaction Screening and Suspicious Transaction Reporting, section 2.1. https://www.hkma.gov.hk/media/eng/doc/key-information/guidelines-and-circular/2023/20230209e2a2.pdf";
        public static List<ScenarioDefinition> CreateAll() => new List<ScenarioDefinition> { Level1(),Level2(),Legitimate(),Inquiry() };
        static ScenarioDefinition Base(string id,string title,string brief,bool practice=false)
        {
            return new ScenarioDefinition { Id=id,Title=title,Brief=brief,IsPractice=practice,
                Provenance="Fictional teaching dataset inspired by typologies discussed in the FYP proposal. Names, amounts, dates, links and replies are invented, not evidence from the original prosecution. Internal escalation only; not an STR or legal advice.",
                Reasons=new List<ReasonData> {
                    new ReasonData{Id="profile",Label="Activity inconsistent with stated income/purpose"},
                    new ReasonData{Id="rapid",Label="Rapid onward movement of funds"},
                    new ReasonData{Id="network",Label="Connected accounts / common control"},
                    new ReasonData{Id="unsupported",Label="Explanation lacks supporting records"},
                    new ReasonData{Id="legitimate",Label="Documented, plausible source and use of funds"},
                    new ReasonData{Id="gap",Label="A specific material information gap remains"},
                    new ReasonData{Id="nationality",Label="Name or nationality alone proves laundering"},
                    new ReasonData{Id="amount",Label="Any large payment proves criminal activity"} } };
        }
        static AccountData Account(string id,string name,string job,string income,string purpose,float x=0,float y=0)
            =>new AccountData { Id=id,Name=name,Occupation=job,MonthlyIncome=income,Purpose=purpose,X=x,Y=y };
        static EvidenceData E(string id,string title,string body,bool visible=true)
            =>new EvidenceData {Id=id,Title=title,Body=body,InitiallyAvailable=visible,Source="Synthetic scenario record v1.0; amounts in HKD. Not an original case exhibit."};
        static RuleData Rule(string id,string reason,string explanation,params string[] evidence)
            =>new RuleData {Id=id,ReasonId=reason,Explanation=explanation,Evidence=evidence,Requires=evidence,Source=Guidance+" Numerical/time thresholds are scenario settings, not HKMA universal thresholds."};
        static ActionPolicy Policy(string explanation,params Disposition[] accepted)=>new ActionPolicy {Explanation=explanation,Accepted=accepted};
        static TransactionData Tx(string id,string from,string to,DateTime time,double amount,string channel,string note)
            =>new TransactionData {Id=id,From=from,To=to,Time=time.ToString("yyyy-MM-dd HH:mm"),Amount=amount,Channel=channel,Narrative=note};
        static ScenarioDefinition Level1()
        {
            var s=Base("L1","01 / The pass-through account","You are a junior monitoring analyst. An alert concerns unusual turnover in personal account A101. Compare the customer profile, transaction chronology and explanation. Document findings and decide whether to close or refer for internal review. You may ask for specific supporting material, but a request is not a prerequisite to escalation.");
            s.Accounts.Add(Account("A101","Alex Lam (fictional)","Part-time delivery worker","HKD 12,000","Salary and everyday spending"));
            s.Evidence.AddRange(new[] {
                E("L1-E1","Customer onboarding profile","A101: Alex Lam, part-time delivery worker. Declared monthly income HKD 12,000. Expected use: salary and personal spending. No trading business declared."),
                E("L1-E2","Transaction ledger extract","T01-T15: seven incoming payments from seven distinct remitters total HKD 280,000. Each is followed 20 minutes later by an outward cash withdrawal/transfer of HKD 39,000. Total outward movement HKD 273,000. An additional HKD 12,000 salary arrives next day. See Transactions for every row."),
                E("L1-E3","Declared account purpose","At onboarding the customer expected one salary credit monthly, ordinary shopping and rent. No third-party collection arrangement or merchant activity was declared."),
                E("L1-E4","Customer explanation","Customer says: 'Friends asked me to receive money and pass it on. I keep a small fee.' No invoices, employment agreement or relationship records accompany this unsolicited explanation."),
                E("L1-E5","Branch accessibility note","Customer uses a branch close to public transport. This is an ordinary service preference and provides no independent evidence of illicit activity."),
                E("L1-E6","Requested supporting documents","Requested relationship details and invoices could not be provided. This does not prove a crime. It does not resolve the mismatch or rapid pass-through pattern.",false) });
            var start=new DateTime(2026,9,8,9,0,0);
            for(int i=0;i<7;i++) { s.Transactions.Add(Tx("T"+(i*2+1).ToString("00"),"Remitter-"+(i+1),"A101",start.AddMinutes(i*60),40000,"FPS","Third-party receipt"));s.Transactions.Add(Tx("T"+(i*2+2).ToString("00"),"A101",i%2==0?"Cash":"Recipient-"+(i+1),start.AddMinutes(i*60+20),39000,i%2==0?"ATM":"Transfer","Onward movement")); }
            s.Transactions.Add(Tx("T15","Employer","A101",start.AddDays(1),12000,"Payroll","Monthly salary"));
            s.Requests.Add(new RequestData {Id="support",Label="Ask for invoices and relationship details",Reply="No supporting documents could be provided. L1-E6 is now available.",Reveals=new[]{"L1-E6"}});
            s.Requests.Add(new RequestData {Id="occupation",Label="Confirm current occupation",Reply="Customer confirms delivery work; no change to the declared profile."});
            s.Rules.Add(Rule("L1-R1","profile","Compare HKD 280,000 third-party inflows with HKD 12,000 monthly income and personal account purpose.","L1-E1","L1-E2","L1-E3"));
            s.Rules.Add(Rule("L1-R2","rapid","Repeated outward movement within 20 minutes is a scenario-specific pass-through pattern, not a universal legal threshold.","L1-E2"));
            s.Rules.Add(Rule("L1-R3","unsupported","The fee-based receipt explanation is not supported by records; uncertainty is not proof of a crime.","L1-E4"));
            s.Rules.Add(Rule("L1-R4","unsupported","The requested supporting records were unavailable and the existing concerns remain unresolved.","L1-E6"));
            var policy=Policy("Available profile, ledger and explanation justify internal escalation. The targeted supporting-record request is also useful, but need not delay referral. Closing leaves the documented concerns unresolved.",Disposition.Escalate,Disposition.RequestInformation);policy.AcceptedRequestIds=new[]{"support"};s.Policies.Add(policy);
            return s;
        }
        static ScenarioDefinition Level2()
        {
            var s=Base("L2","02 / Following the network","Review five linked accounts in a fictional reduced network inspired by the JUSTICEGATE typology. Trace funds, compare customer purposes, and distinguish observed links from assumptions. Account links are generated only from the 30 listed transactions. Mark relevant accounts/routes and link your network findings to evidence.");s.IsNetwork=true;
            s.Accounts.AddRange(new[] {Account("A201","Morgan Chan","Student","HKD 6,000","Personal spending",.12f,.72f),Account("A202","Riley Wong","Shop assistant","HKD 16,000","Salary",.12f,.25f),Account("A203","Harbour Supplies Ltd","Small trader","Declared sales HKD 80,000","Supplier payments",.48f,.50f),Account("A204","Taylor Ho","Driver","HKD 18,000","Salary",.83f,.73f),Account("A205","Quinn Lee","Freelancer","HKD 22,000","Client payments",.83f,.25f)});
            s.Evidence.AddRange(new[] {
                E("L2-E1","Customer profiles","A201: student, 6,000/month. A202: shop assistant, 16,000. A203: small trader, declared sales 80,000/month. A204: driver, 18,000. A205: freelancer, 22,000. All amounts HKD. No pooled collection service declared."),
                E("L2-E2","Linked transaction ledger","Six cycles: A201->A203 30,000; A202->A203 30,000; A203->A204 35,000; A203->A205 24,000; A204->A205 34,000. 30 transactions total. A203 receives 360,000 and sends 354,000 across six days. Review timestamps and routes."),
                E("L2-E3","Timing comparison","In each cycle A201/A202 pay A203 at 09:00/09:05. A203 pays A204/A205 at 09:20/09:25. A204 pays A205 at 09:40. Sequence repeats on six days. Timing supports coordination, but alone does not prove common ownership."),
                E("L2-E4","Shared contact record","A201, A202 and A203 declared the same contact phone in the synthetic onboarding records. It is a corroborating link, not proof that they are one person."),
                E("L2-E5","Device review memo","The same device identifier accessed A201 and A202 online banking within the study window. The memo is a prewritten teaching record; no live tracking service is connected."),
                E("L2-E6","Cash-origin memo","Prewritten investigator memo reports cash funding of A201 and A202 before the displayed inter-account transactions. External cash legs are not included in the 30-row network ledger. Source remains unclear."),
                E("L2-E7","Virtual-asset onward memo","A prewritten memo reports A205's later transfer to a virtual-asset service. The external leg is not in the network ledger. Use of crypto by itself does not prove laundering; assess the whole path."),
                E("L2-E8","Trader's explanation","A203 describes the receipts as sales collections and onward payments as supplier settlement. No invoices or supplier agreements were provided with the initial explanation."),
                E("L2-E9","Account service preferences","All five customers chose electronic statements. This common preference is not meaningful independent evidence of common control."),
                E("L2-E10","Requested contracts and invoices","The company could not supply the requested underlying invoices or supplier contracts. The profile mismatch, repeated routing and corroborating links remain unresolved.",false) });
            var start=new DateTime(2026,9,14,9,0,0);int n=1;
            for(int i=0;i<6;i++) foreach(var t in new[]{Tx("", "A201","A203",start.AddDays(i),30000,"Transfer","Collection"),Tx("","A202","A203",start.AddDays(i).AddMinutes(5),30000,"Transfer","Collection"),Tx("","A203","A204",start.AddDays(i).AddMinutes(20),35000,"Transfer","Supplier stated"),Tx("","A203","A205",start.AddDays(i).AddMinutes(25),24000,"Transfer","Supplier stated"),Tx("","A204","A205",start.AddDays(i).AddMinutes(40),34000,"Transfer","Onward")}) {t.Id="N"+(n++).ToString("00");s.Transactions.Add(t);}
            s.Requests.Add(new RequestData {Id="contracts",Label="Request invoices and supplier contracts",Reply="Supporting records unavailable. L2-E10 added.",Reveals=new[]{"L2-E10"}});
            s.Rules.Add(Rule("L2-R1","profile","Personal profiles and declared sales do not explain the scale and pooled collection activity.","L2-E1","L2-E2"));
            s.Rules.Add(Rule("L2-R2","rapid","Repeated collection and redistribution within the same hour supports a coordinated flow hypothesis.","L2-E2","L2-E3"));
            s.Rules.Add(Rule("L2-R3","network","Transaction paths plus shared contact/device data support an account-link hypothesis; avoid claiming proven ownership.","L2-E2","L2-E4","L2-E5"));
            s.Rules.Add(Rule("L2-R4","unsupported","Assess unexplained cash origins, onward virtual-asset movement and unsupported trading explanation together, not crypto alone.","L2-E6","L2-E7","L2-E8"));
            s.Rules.Add(Rule("L2-R5","unsupported","The inquiry did not resolve the missing commercial rationale.","L2-E10"));
            var policy=Policy("Refer the connected activity for internal review with a documented path and supporting evidence. The targeted contracts request is also useful; neither action declares guilt or files an external STR.",Disposition.Escalate,Disposition.RequestInformation);policy.AcceptedRequestIds=new[]{"contracts"};s.Policies.Add(policy);return s;
        }
        static ScenarioDefinition Legitimate()
        {
            var s=Base("P-CLOSE","Practice / An explained payment","Fictional teaching variation: a high-value payment is not automatically suspicious. Review its documented source, destination and customer purpose.",true);
            s.Accounts.Add(Account("P301","Jamie Cheung","Engineer","HKD 40,000","Salary; planned property deposit"));
            s.Evidence.AddRange(new[]{E("PC-E1","Profile and planned deposit","Customer previously notified the bank of a property sale and planned purchase deposit."),E("PC-E2","Completion statement and matched ledger","A solicitor's completion statement supports HKD 600,000 property-sale proceeds. The incoming remitter and outgoing conveyancing firm match the documents; dates and amounts reconcile."),E("PC-E3","Service preference","Customer prefers mobile banking. This is not an adverse indicator.")});
            s.Transactions.Add(Tx("PC-T1","Sale solicitor","P301",new DateTime(2026,9,1,10,0,0),600000,"Transfer","Sale proceeds"));s.Transactions.Add(Tx("PC-T2","P301","Purchase solicitor",new DateTime(2026,9,3,11,0,0),600000,"Transfer","Documented deposit"));
            s.Rules.Add(Rule("PC-R1","legitimate","The known purpose and reconciled independent records provide a plausible explanation in this limited teaching scenario.","PC-E1","PC-E2"));
            s.Policies.Add(Policy("Close this alert with the documented rationale; a large amount alone is insufficient for escalation in this scenario.",Disposition.Close));return s;
        }
        static ScenarioDefinition Inquiry()
        {
            var s=Base("P-REQUEST","Practice / The missing invoice","Fictional teaching variation: an expected business payment has an abbreviated reference. Decide what specific information is needed. A request returns you to the case; reassess after the reply.",true);
            s.Accounts.Add(Account("P401","Pat Ng","Freelance designer","HKD 25,000","Client invoices"));
            s.Evidence.AddRange(new[]{E("PR-E1","Profile and receipt","Freelance designer expects client receipts. A HKD 28,000 payment references 'INV-17' but the underlying invoice is not on file. No rapid onward movement appears in this case."),E("PR-E2","Missing supporting invoice","The receipt's purpose cannot yet be reconciled. Request invoice INV-17 and payer relationship; a generic suspicion is not a substitute for this targeted question."),E("PR-E3","Invoice and payer confirmation","Invoice INV-17 records HKD 28,000 design services. The named client, payer, date and amount match the receipt. Supporting delivery confirmation is supplied.",false)});
            s.Transactions.Add(Tx("PR-T1","Design client","P401",new DateTime(2026,9,5,12,0,0),28000,"Transfer","INV-17"));
            s.Requests.Add(new RequestData{Id="invoice",Label="Request invoice INV-17 and payer relationship",Reply="Invoice and payer confirmation received. PR-E3 is now available; return to investigation and reassess.",Reveals=new[]{"PR-E3"}});
            s.Requests.Add(new RequestData{Id="address",Label="Request another address copy",Reply="Address unchanged. This does not resolve the payment-purpose question."});
            var gap=Rule("PR-R1","gap","A specific missing invoice prevents reconciliation; request it and the payer relationship.","PR-E1","PR-E2");gap.Excludes=new[]{"PR-E3"};s.Rules.Add(gap);
            s.Rules.Add(Rule("PR-R2","legitimate","The supplied invoice and payer details reconcile with the customer profile and receipt.","PR-E1","PR-E3"));
            var before=Policy("Seek invoice INV-17 and payer relationship. Closing is premature; current evidence does not justify an unsupported escalation.",Disposition.RequestInformation);before.Excludes=new[]{"PR-E3"};before.AcceptedRequestIds=new[]{"invoice"};s.Policies.Add(before);
            var after=Policy("The targeted reply resolves the material gap. Close with the reconciled documents cited.",Disposition.Close);after.Requires=new[]{"PR-E3"};s.Policies.Add(after);return s;
        }
    }
}
