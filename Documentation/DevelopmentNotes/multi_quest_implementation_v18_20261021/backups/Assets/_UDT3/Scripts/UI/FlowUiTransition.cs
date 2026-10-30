using System.Collections;
using UnityEngine;
namespace UDT3.UI
{
    public sealed class FlowUiTransition : MonoBehaviour
    {
        public CanvasGroup content;
        public bool IsBusy { get; private set; }
        void Awake()
        {
            if(content!=null && FlowSession.Get().seamlessSceneEntryPending)
            { content.alpha=0;content.interactable=content.blocksRaycasts=false; }
        }
        public IEnumerator FadeTo(float target){if(content!=null){content.alpha=target;content.interactable=content.blocksRaycasts=target>0;}IsBusy=false;yield break;}
    }
}
