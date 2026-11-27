# Project context — baseline 2026-11-28

## Objective

An FYP serious-game prototype for training frontline banking staff to assess AML alerts through simulated investigations, reasoned decisions, deterministic feedback and auditable learning records. Public Hong Kong cases inform scenario design; simulated customer, transaction and evidence data must not be represented as real bank data.

## Scope

- Offline, English-language Windows training prototype made with Unity and C#.
- Inspect profiles, transaction histories and supporting evidence; cite evidence, pair it with findings, request specific information and submit an appropriate decision.
- Rule-based grading assesses structured investigation choices with explanatory feedback. Free-text notes are not automatically graded.
- Learning records and save slots are local. Escalation means internal review, not filing an STR. This is not a production AML monitoring or legal decision system.
- The research proposal envisioned individual and linked-account investigation. The original prototype includes Level 2 network investigation; the latest M11 desk (with M10 preserved) focuses on its existing Level 1/practice sequence. Integrating Level 2 into that desk is not assumed complete. M11 adds Home/slots/Records/S1 Settings, without changing M8 grading or Format 1 saves.

## Shared source of truth

Read `../README.md` for current run and test instructions; `Requirements-and-rules.md`, `Implementation-ledger.md`, and latest milestone documentation for specifics. Use actual implementation and dated evidence to settle discrepancies. Proposal documents are academic references, not evidence that a feature exists. Retain academic drafts and raw research material outside the repository.

## Research acceptance

Formal participant recruitment, study protocol approval, pilot testing, independent measurement, content/domain review and a second Windows machine acceptance test remain separate work. Game scoring is not itself proof of improved learning outcomes.

