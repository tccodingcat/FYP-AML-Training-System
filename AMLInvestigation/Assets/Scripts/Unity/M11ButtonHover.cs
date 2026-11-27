using UnityEngine;
using UnityEngine.EventSystems;

namespace AmlTrainer.Unity
{
    public sealed class M11ButtonHover:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        public RectTransform Content;
        bool hover;Vector2 baseline;M11HomeShell shell;
        void Awake(){baseline=Content.anchoredPosition;shell=GetComponentInParent<Canvas>()?.GetComponentInChildren<M11HomeShell>();}
        void OnDisable(){hover=false;if(Content!=null)Content.anchoredPosition=baseline;}
        public void OnPointerEnter(PointerEventData data){hover=true;}
        public void OnPointerExit(PointerEventData data){hover=false;}
        void Update()
        {
            bool reduce=shell?.Settings?.Value?.ReduceMotion??false;
            if(reduce){Content.anchoredPosition=baseline;return;}
            Content.anchoredPosition=Vector2.MoveTowards(Content.anchoredPosition,baseline+Vector2.up*(hover&&!reduce?3:0),Time.unscaledDeltaTime*20);
        }
    }
}
