using AmlTrainer.Core;

static class M6FeedbackTests
{
    public static void Run(Action<string, Action> check)
    {
        void Expect(string text, string expected)
        {
            if (!text.Contains(expected, StringComparison.OrdinalIgnoreCase))
                throw new Exception($"Expected '{expected}' in '{text}'");
        }

        check("supervisor distinguishes earned marks from a wrong final decision", () =>
        {
            var scenario = ScenarioCatalog.CreateAll().Single(s => s.Id == "L1");
            scenario.Id = "M6-L1";
            var controller = new SessionController(scenario, "P1");
            controller.Submit(new DecisionSubmission { Action = Disposition.Close });
            Expect(M6Supervisor.Heading(controller.Session), "Closure needs review");
            Expect(M6Supervisor.Message(scenario, controller.Session), "unexplained");
        });
        check("supervisor distinguishes documented property proceeds from a claimed rationale", () =>
        {
            var scenario = ScenarioCatalog.CreateAll().Single(s => s.Id == "P-CLOSE");
            var controller = new SessionController(scenario, "P1");
            controller.Submit(new DecisionSubmission { Action = Disposition.Close });
            Expect(M6Supervisor.Heading(controller.Session), "Closure supported");
            Expect(M6Supervisor.Message(scenario, controller.Session), "Link");
        });
        check("supervisor cites the trainee's own rapid pair on referral and closure", () =>
        {
            var scenario = M6Cases.Main();
            foreach (var action in new[] { Disposition.Close, Disposition.Escalate })
            {
                var controller = new SessionController(scenario, "P1");
                controller.Submit(new DecisionSubmission
                {
                    Action = action, ReasonIds = new() { "rapid" },
                    CitedReceipt = "T07", CitedOutflow = "T08"
                });
                Expect(M6Supervisor.Message(scenario, controller.Session), "T07 and T08");
                Expect(M6Supervisor.Heading(controller.Session), action == Disposition.Close ? "Closure needs review" : "Referral supported");
            }
        });
        check("supervisor distinguishes unsupported referral when the practice records reconcile", () =>
        {
            var scenario = ScenarioCatalog.CreateAll().Single(s => s.Id == "P-CLOSE");
            var controller = new SessionController(scenario, "P1");
            controller.Submit(new DecisionSubmission { Action = Disposition.Escalate });
            Expect(M6Supervisor.Heading(controller.Session), "Referral needs review");
            Expect(M6Supervisor.Message(scenario, controller.Session), "statement matches");
        });
        check("supervisor explains invoice closure using only the available reply", () =>
        {
            var scenario = ScenarioCatalog.CreateAll().Single(s => s.Id == "P-REQUEST");
            foreach (bool requested in new[] {false, true})
            {
                var controller = new SessionController(scenario, "P1");
                if (requested) controller.Request(new DecisionSubmission
                    { Action = Disposition.RequestInformation, RequestId = "invoice" });
                controller.Submit(new DecisionSubmission { Action = Disposition.Close });
                Expect(M6Supervisor.Heading(controller.Session), requested ? "Closure supported" : "Closure needs review");
                Expect(M6Supervisor.Message(scenario, controller.Session), requested ? "payer" : "request");
            }
        });
    }
}
