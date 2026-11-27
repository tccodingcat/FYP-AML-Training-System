using AmlTrainer.Unity;
using TMPro;
using UnityEngine;
using static M3ProjectSetup;

public static class M6LedgerSetup
{
    public static void Configure(M2CasePresenter presenter)
    {
        UseTemplate(presenter);
        var tools = presenter.ExtendedDesk;
        var page = tools.LedgerPage.transform;
        var heading = page.Find("DetailHeading");
        Place(heading, .67f, .63f, .86f, .73f);
        tools.HintButton = MakeButton(page, "LedgerHint", "HINT", .86f, .64f, 1, .73f);
        Place(tools.TransactionDetail.transform, .67f, .255f, 1, .625f);
        tools.TransactionDetail.enableAutoSizing = true;
        tools.TransactionDetail.fontSizeMin = 16;
        tools.TransactionDetail.fontSizeMax = 22;
        tools.PinSummary = Text(page, "RapidPins", .67f, .195f, 1, .255f, 18, true);
        tools.PinRow = MakeButton(page, "PinLedgerRow", "PIN TO FINDING", .67f, .097f, 1, .187f);
        Place(tools.OpenLedgerDocument.transform, .67f, 0, 1, .088f);
    }
}
