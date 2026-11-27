using System;
using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Button=UnityEngine.UI.Button;
using Image=UnityEngine.UI.Image;

namespace AmlTrainer.Unity
{
    public sealed class M11SaveSlotCard:MonoBehaviour,IPointerClickHandler
    {
        public Button Select;
        public M11HomeShell Shell;
        public TMP_Text SlotLabel,CaseTitle,LegacyTitle,Progress,Timestamp;
        public Image Surface,SelectedBorder,AutoMarker;
        public GameSave Save {get;private set;}
        public int Number {get;private set;}
        Action selected;Action<Vector2> context;
        bool bound,wasSelected;
        void Start(){Select.onClick.AddListener(()=>selected?.Invoke());}
        public void Bind(int number,string label,GameSave save,string caseTitle,bool isSelected,Action select,Action<Vector2> rightClick)
        {
            Action apply=()=>Apply(number,label,save,caseTitle,isSelected,select,rightClick);
            if(bound&&Save!=null&&Save.Id!=save?.Id&&gameObject.activeInHierarchy&&Shell?.Ready==true&&!Shell.Settings.Value.ReduceMotion)
                Shell.Motion.ReplaceCard(this,apply);
            else apply();
        }
        void Apply(int number,string label,GameSave save,string caseTitle,bool isSelected,Action select,Action<Vector2> rightClick)
        {
            Number=number;Save=save;selected=select;context=rightClick;Select.interactable=save!=null;
            SlotLabel.text=label;CaseTitle.text=save==null?"Empty Slot":caseTitle;
            LegacyTitle.text=save!=null&&save.Name!=label?Short(save.Name,29):"";
            var d=save?.Progress?.Draft;int findings=d?.ReasonIds?.Count??0,links=(d?.Pairs?.Count??0)+(d?.TransactionLinks?.Count??0);
            Progress.text=save==null?"":findings+" findings / "+links+" links\n"+((save.Progress.Session.Requested?.Count??0)>0?"Request sent":"No request sent")+
                (save.Progress.HasAction?" / action selected":"");
            Timestamp.text=save==null?"":TimeLabel(save.UpdatedUtc);
            if(bound&&wasSelected!=isSelected&&Shell?.Ready==true)Shell.Motion.Selection(this,isSelected);
            else if(!bound){Surface.color=isSelected?M11Theme.Selected:M11Theme.Paper;SelectedBorder.color=isSelected?M11Theme.Teal:M11Theme.Edge;}
            bound=true;wasSelected=isSelected;
            AutoMarker.gameObject.SetActive(number==0);SlotLabel.color=save==null?M11Theme.Muted:M11Theme.Ink;
        }
        public void OnPointerClick(PointerEventData data){if(data.button==PointerEventData.InputButton.Right&&Save!=null)context?.Invoke(data.position);}
        public static string Short(string text,int limit)=>string.IsNullOrEmpty(text)?"":text.Length>limit?text.Substring(0,limit-3)+"...":text;
        public static string TimeLabel(string utc)=>DateTimeOffset.TryParse(utc,out var time)?time.ToLocalTime().ToString("dd MMM yyyy, HH:mm"):"Time unavailable";
    }
}
