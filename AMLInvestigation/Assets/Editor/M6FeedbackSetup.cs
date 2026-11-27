using AmlTrainer.Unity;
using TMPro;
using UnityEngine;
using static M3ProjectSetup;

public static class M6FeedbackSetup
{
    public static void Configure(M2CasePresenter presenter)
    {
        var book = presenter.RecordBook;
        var page = presenter.FeedbackPage.transform;
        Place(presenter.FeedbackHeading.transform, 0, .86f, .68f, 1);
        book.AssessmentTotal = Text(page, "AssessmentTotal", .68f, .86f, 1, 1, 25, true);
        book.AssessmentTotal.alignment = TextAlignmentOptions.MidlineRight;
        book.SupervisorMessage = Text(page, "SupervisorMessage", 0, .71f, 1, .86f, 25, false);
        Fit(book.SupervisorMessage, 19, 25);
        for (int i = 0; i < book.MetricLabels.Length; i++)
        {
            float left = i * .25f;
            Place(book.MetricLabels[i].transform, left, .60f, left + .24f, .70f);
            Place(book.MetricBars[i].transform.parent, left, .55f, left + .235f, .578f);
        }
        Place(presenter.FeedbackCounter.transform, 0, .445f, 1, .54f);
        Place(presenter.FeedbackBody.transform, 0, .225f, 1, .445f);
        Fit(presenter.FeedbackBody, 18, 24);
        Fit(book.AttemptDetail, 17, 23);
    }

    private static void Fit(TMP_Text text, float min, float max)
    {
        text.enableAutoSizing = true;
        text.fontSizeMin = min;
        text.fontSizeMax = max;
    }
}
