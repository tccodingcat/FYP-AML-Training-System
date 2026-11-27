using AmlTrainer.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Button=UnityEngine.UI.Button;

namespace AmlTrainer.Unity
{
    public sealed class M10SaveEntry:MonoBehaviour,IPointerClickHandler
    {
        public M9HomeMenu Home;
        public int Slot;
        public TMP_Text Title,Details;
        public Button Edit;
        public TMP_InputField NameInput;
        public string SaveId {get;private set;}
        public bool IsEditing {get;private set;}
        string saveName;
        void Start()
        {
            Edit.onClick.AddListener(()=>Home.BeginRename(this));
            NameInput.onSubmit.AddListener(_=>Home.CommitRename(this));
            NameInput.onDeselect.AddListener(_=>{if(IsEditing)Home.CancelRename();});
        }
        public void Bind(GameSave save)
        {
            if(IsEditing && SaveId!=save.Id)Home.CancelRename();
            SaveId=save.Id;saveName=save.Name??"Investigation";
            string displayed=saveName.Length>38?saveName.Substring(0,35)+"...":saveName;
            Title.text=(save.Id==GameSaveStore.AutosaveId?"AUTOSAVE":"MANUAL")+" / "+displayed;
            Details.text=save.Progress.Session.ScenarioId+" / "+System.DateTime.Parse(save.UpdatedUtc).ToLocalTime().ToString("dd MMM HH:mm:ss");
            PositionEdit();
        }
        void OnRectTransformDimensionsChange(){if(Title!=null&&Edit!=null)PositionEdit();}
        void PositionEdit()
        {
            float width=((RectTransform)transform).rect.width;if(width<=0)return;
            float x=Mathf.Clamp(.025f+(Title.GetPreferredValues(Title.text).x+10)/width,.20f,.86f);
            var edit=(RectTransform)Edit.transform;edit.anchorMin=new Vector2(x,.51f);edit.anchorMax=new Vector2(x+.105f,.96f);
            edit.offsetMin=edit.offsetMax=Vector2.zero;
            Title.rectTransform.anchorMax=new Vector2(x-.012f,.96f);
        }
        public void BeginEditing()
        {
            IsEditing=true;Title.gameObject.SetActive(false);Edit.gameObject.SetActive(false);
            NameInput.gameObject.SetActive(true);NameInput.SetTextWithoutNotify(saveName);NameInput.ActivateInputField();NameInput.Select();
        }
        public void EndEditing()
        {
            IsEditing=false;NameInput.DeactivateInputField();NameInput.gameObject.SetActive(false);
            Title.gameObject.SetActive(true);Edit.gameObject.SetActive(true);
        }
        public void OnPointerClick(PointerEventData data)
        {
            if(data.button==PointerEventData.InputButton.Right)Home.OpenSaveContext(Slot,data.position);
        }
    }
}
