using System;
using UnityEngine;
using UnityEngine.UI;
namespace UDT3.UI
{
    public sealed class FlowSaveSlotPanel : MonoBehaviour
    {
        public Button[] slots;
        public Text[] captions;
        public Text heading,feedback;
        public Button back;
        private Action<int> chosen;
        public void Present(bool saving,Action<int> onChosen)
        {
            chosen=onChosen;heading.text=saving ? "저장할 슬롯을 선택하세요" : "이어갈 저장을 선택하세요";
            if(feedback!=null)feedback.text="";
            for(int i=0;i<slots.Length;i++)
            {
                int choice=saving ? i+1 : i;bool visible=choice<=FlowSaveSlots.Count;
                slots[i].gameObject.SetActive(visible);if(!visible)continue;
                captions[i].text=FlowSaveSlots.Caption(choice);
                slots[i].interactable=saving || FlowSaveSlots.Read(choice,out _);
                slots[i].onClick.RemoveAllListeners();slots[i].onClick.AddListener(()=>chosen?.Invoke(choice));
                var feedback=slots[i].GetComponent<FlowButtonPressFeedback>();
                if(feedback==null)feedback=slots[i].gameObject.AddComponent<FlowButtonPressFeedback>();
                feedback.BindClickAudio();
            }
        }
    }
}
