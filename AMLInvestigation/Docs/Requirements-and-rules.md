# Requirements and rule traceability

| Proposal objective | Implementation | Verification |
|---|---|---|
| 1 Investigate training approaches | FYP literature review retained; prototype applies active evidence analysis and explanatory feedback | Literature appraisal remains the author's research responsibility |
| 2 Analyze Hong Kong typologies | Synthetic L1 mule-account pattern; L2 linked-account pattern | Catalog integrity and source separation |
| 3 Interactive scenarios and progression | Two main levels, two practices, free navigation, replay, feedback acknowledgement | Runtime smoke and participant tasks |
| 4 Rule-based Unity prototype | Pure C# engine, immutable scenario copies, structured reasons, 25/25/30/20 score | Core regression suite, Unity build and UI checks |
| Expected evaluation report | Study protocol, alternate test forms, questionnaires, result-report template | Real participant collection and analysis pending |

## Source boundary

The proposal's Luo Jiayou and JUSTICEGATE accounts motivate teaching typologies.
The game's names, transaction rows, timing, remitters, amounts, profiles, device
memo, replies and links are synthetic. They must not be cited as facts from those
investigations. The synthetic scenarios reduce complexity and do not reproduce
the real-world case files.

HKMA's *Guidance paper on transaction monitoring, screening and suspicious
transaction reporting* (2023), section 2.1, supports reviewing alerts against
customer information, relevant enquiries and documented close/escalate decisions:
https://www.hkma.gov.hk/media/eng/doc/key-information/guidelines-and-circular/2023/20230209e2a2.pdf

This supports the workflow, not these invented numerical cutoffs or the educational
weights. No rule claims that 20 minutes, HKD 40,000, one device, nationality or use
of virtual assets is a universal regulatory threshold or proof of guilt.

## Encoded rules

| Rule | Finding | Supporting records | Activation | Acceptable final action |
|---|---|---|---|---|
| L1-R1 | Profile/purpose mismatch | L1-E1,E2,E3 | Available from start | Internal escalation |
| L1-R2 | Rapid repeated onward movement | L1-E2 | Available from start | Internal escalation |
| L1-R3 | Unsupported fee-based explanation | L1-E4 | Available from start | Internal escalation |
| L1-R4 | Inquiry unresolved | L1-E6 | After support request only | Internal escalation |
| L2-R1 | Pooled activity inconsistent with profiles | L2-E1,E2 | Available from start | Internal escalation |
| L2-R2 | Repeating short-delay routing | L2-E2,E3 | Available from start | Internal escalation |
| L2-R3 | Corroborated account-link hypothesis | L2-E2,E4,E5 | Available from start | Internal escalation |
| L2-R4 | Unexplained origin/use and unsupported trade | L2-E6,E7,E8 | Available from start | Internal escalation |
| L2-R5 | Commercial rationale still unresolved | L2-E10 | After contracts request only | Internal escalation |
| PC-R1 | Documented legitimate source/use | PC-E1,E2 | Available from start | Close |
| PR-R1 | Specific missing invoice | PR-E1,E2 | Before PR-E3 is obtained | Targeted invoice request, nonterminal |
| PR-R2 | Receipt reconciled with invoice | PR-E1,E3 | After invoice request | Close |

Rules with the same reason are merged for reason scoring; unique evidence and
unique reason-evidence links define the other denominators. Duplicates never
increase scores. Only active rules appear in feedback. Irrelevant service-preference
cards test selectivity. A profile name/nationality and a high amount alone are
deliberately unsupported reason choices.

Requests need not precede escalation in either main level. Unavailable information
does not remove an already-supported basis for referral. Repeated requests are
rejected without revealing more material or creating another score snapshot.

## Scope decisions

The graph shows only the five visible accounts and the 30 inter-account rows.
Cash funding and external virtual-asset movement are separate prewritten memos,
not unlisted graph edges. Time is recorded for analysis, never rewarded. Score
does not gate the next level. Anonymous codes are local labels, not authentication.
