using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AmlTrainer.Unity
{
    public sealed class M11Motion:MonoBehaviour
    {
        public M11HomeShell Shell;
        public bool IsAnimating=>ui.Count>0;
        public GameObject CurrentPage=>target;
        public float TransitionElapsed {get;private set;}
        readonly M11Timeline ui=new M11Timeline(),toast=new M11Timeline();
        readonly object pageKey=new object(),popKey=new object(),contextKey=new object(),toastKey=new object();
        readonly object shadeKey=new object();
        readonly Dictionary<UnityEngine.UI.Graphic,Color> shades=new Dictionary<UnityEngine.UI.Graphic,Color>();
        readonly Dictionary<GameObject,Vector2> poses=new Dictionary<GameObject,Vector2>();
        GameObject[] pages;GameObject target;bool blocked,firstHome=true;
        bool Reduced=>Shell.Settings?.Value?.ReduceMotion??false;
        public void Configure(params GameObject[] values)
        {pages=values;foreach(var p in pages)poses[p]=((RectTransform)p.transform).anchoredPosition;}
        static CanvasGroup Group(GameObject value)=>value.GetComponent<CanvasGroup>()??value.AddComponent<CanvasGroup>();
        static float Ease(float t)=>1-Mathf.Pow(1-t,3);
        void Update(){ui.Tick(Time.unscaledDeltaTime);toast.Tick(Time.unscaledDeltaTime);}
        void Pose(GameObject value,float alpha,Vector2 offset)
        {Group(value).alpha=alpha;((RectTransform)value.transform).anchoredPosition=poses[value]+offset;}
        public void SetBlocked(bool value)
        {
            if(blocked==value)return;blocked=value;
            foreach(var p in pages){var group=Group(p);group.interactable=group.blocksRaycasts=!blocked&&p==target&&!pageMoving;}
        }
        bool pageMoving;
        public void Show(GameObject value)
        {
            CancelAndFinish();var old=pages.Where(p=>p.activeSelf&&p!=value).ToArray();target=value;
            if(Reduced){Finish();return;}
            bool home=value==Shell.HomePage,initial=home&&firstHome;float duration=home?(initial?.22f:.18f):.24f;
            if(home)firstHome=false;pageMoving=true;value.SetActive(true);Group(value).interactable=Group(value).blocksRaycasts=false;
            foreach(var p in old)Group(p).interactable=Group(p).blocksRaycasts=false;
            ui.Play(pageKey,duration,t=>{
                TransitionElapsed=t*duration;float ease=Ease(t);Pose(value,ease,home?Vector2.zero:Vector2.right*28*(1-ease));
                foreach(var p in old){float close=Mathf.Clamp01(t*duration/.18f);Pose(p,1-close,p==Shell.HomePage?Vector2.zero:Vector2.left*24*Ease(close));}
            },Finish);
            if(initial)
                for(int i=0;i<Shell.HomeActions.Length;i++)
                {
                    var item=Shell.HomeActions[i].gameObject;var r=(RectTransform)item.transform;Vector2 origin=r.anchoredPosition;
                    ui.Play(item,.22f,t=>{Group(item).alpha=Ease(t);r.anchoredPosition=origin+Vector2.down*8*(1-Ease(t));},()=>{r.anchoredPosition=origin;Group(item).alpha=1;},i*.05f);
                }
            else foreach(var card in value.GetComponentsInChildren<M11SaveSlotCard>().Select((c,i)=>new{Card=c,Index=i}))
            {var item=card.Card.gameObject;ui.Play(item,.18f,t=>Group(item).alpha=Ease(t),()=>Group(item).alpha=1,card.Index*.03f);}
        }
        public void CancelAndFinish()
        {
            ui.FinishAll();if(target!=null)Finish();
            Shell.DialogRoot.transform.localScale=Vector3.one;Group(Shell.DialogRoot).alpha=1;
        }
        public void PreferenceChanged()
        {
            CancelAndFinish();if(!Reduced)return;toast.Clear();Shell.ToastRoot.SetActive(false);
            ((RectTransform)Shell.ToastRoot.transform).offsetMin=((RectTransform)Shell.ToastRoot.transform).offsetMax=Vector2.zero;
        }
        public void Shade(UnityEngine.UI.Graphic image)
        {
            if(!shades.TryGetValue(image,out var color)){color=image.color;shades[image]=color;}ui.Cancel(shadeKey);image.color=color;
            if(!Reduced)ui.Play(shadeKey,.2f,t=>{var tint=color;tint.a*=Ease(t);image.color=tint;});
        }
        void Finish()
        {
            pageMoving=false;if(pages==null)return;
            foreach(var p in pages){Pose(p,1,Vector2.zero);p.SetActive(p==target);Group(p).interactable=Group(p).blocksRaycasts=!blocked&&p==target;}
            if(target!=null&&!blocked)Shell.FocusPage(target);
        }
        public void Pop(GameObject value)
        {
            ui.Cancel(popKey);value.transform.localScale=Vector3.one;Group(value).alpha=1;
            if(!Reduced)ui.Play(popKey,.2f,t=>{value.transform.localScale=Vector3.one*Mathf.Lerp(.96f,1,Ease(t));Group(value).alpha=Ease(t);});
        }
        public void Context(GameObject value)
        {
            ui.Cancel(contextKey);Group(value).alpha=1;if(!Reduced)ui.Play(contextKey,.15f,t=>Group(value).alpha=Ease(t));
        }
        public void Toast(GameObject value)
        {
            toast.Cancel(toastKey);value.SetActive(true);var rect=(RectTransform)value.transform;
            rect.offsetMin=rect.offsetMax=Vector2.zero;Vector2 origin=rect.anchoredPosition;
            float duration=Reduced?.1f:.2f;
            toast.Play(toastKey,duration,t=>{Group(value).alpha=Ease(t);rect.anchoredPosition=origin+(Reduced?Vector2.zero:Vector2.down*12*(1-Ease(t)));},
                ()=>toast.Play(toastKey,1.8f,_=>{},()=>toast.Play(toastKey,duration,t=>Group(value).alpha=1-t,()=>{value.SetActive(false);rect.anchoredPosition=origin;Group(value).alpha=1;})));
        }
        public void Selection(M11SaveSlotCard card,bool selected)
        {
            Color background=selected?M11Theme.Selected:M11Theme.Paper,border=selected?M11Theme.Teal:M11Theme.Edge;
            ui.Cancel(card.Surface);var from=card.Surface.color;var fromBorder=card.SelectedBorder.color;
            if(Reduced){card.Surface.color=background;card.SelectedBorder.color=border;return;}
            ui.Play(card.Surface,.15f,t=>{card.Surface.color=Color.Lerp(from,background,Ease(t));card.SelectedBorder.color=Color.Lerp(fromBorder,border,Ease(t));});
        }
        public void ReplaceCard(M11SaveSlotCard card,Action apply)
        {
            var group=Group(card.gameObject);group.interactable=group.blocksRaycasts=false;bool applied=false;
            ui.Play(card.gameObject,.2f,t=>{
                if(t<.5f)group.alpha=1-2*t;
                else{if(!applied){apply();applied=true;}group.alpha=2*t-1;}
            },()=>{if(!applied)apply();group.alpha=1;group.interactable=group.blocksRaycasts=true;});
        }
    }
}
