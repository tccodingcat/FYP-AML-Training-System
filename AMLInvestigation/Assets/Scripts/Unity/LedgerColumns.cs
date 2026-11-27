using System.Globalization;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;

namespace AmlTrainer.Unity
{
    public sealed class LedgerColumns : MonoBehaviour
    {
        public TMP_Text Entry, Posted, Flow, Amount, Channel;
        public void Display(TransactionData transaction,bool incoming)
        {
            Entry.text=transaction.Id;
            Posted.text=transaction.Time.Substring(5);
            Flow.text=incoming?"IN":"OUT";
            Amount.text=transaction.Amount.ToString("N2",CultureInfo.InvariantCulture);
            Channel.text=transaction.Channel;
        }
    }
}
