using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UDT3.UI
{
    public sealed partial class TitleScreenView
    {
        MusicRoomView musicRoom;
        Coroutine musicRoomReturn;
        public bool IsMusicRoomOpen => musicRoom != null && musicRoom.IsOpen;
        public MusicRoomView MusicRoom => musicRoom;

        void InitializeMusicRoomButton()
        {
            if (titlePanel == null) return;
            foreach (var button in titlePanel.GetComponentsInChildren<Button>(true))
            {
                if (button.name != "Music") continue;
                button.interactable = true;
                var label = button.GetComponentInChildren<Text>(true);
                if (label != null) { label.text = "뮤직룸"; label.color = GameGuiTheme.Ink; }
                button.onClick.RemoveListener(ShowMusicRoom);
                button.onClick.AddListener(ShowMusicRoom);
            }
        }

        public void ShowMusicRoom()
        {
            if (IsMenuTransitioning || IsQuitConfirmationOpen || IsMusicRoomOpen || FlowScreenFade.Get().IsBusy) return;
            if (musicRoom == null)
            {
                var room = new GameObject("Music Room · 뮤직룸", typeof(RectTransform));
                musicRoom = room.AddComponent<MusicRoomView>();
                musicRoom.Build(feedback != null ? feedback.font : null, BackFromMusicRoom);
            }
            titleGroup.alpha = 0;
            titleGroup.interactable = titleGroup.blocksRaycasts = false;
            menuGroup.interactable = menuGroup.blocksRaycasts = false;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            musicRoom.Show();
        }

        public void BackFromMusicRoom()
        {
            if (!IsMusicRoomOpen || musicRoom.IsClosing || musicRoomReturn != null) return;
            var pending = StartCoroutine(ReturnFromMusicRoom());
            // A paused/empty room can finish its close immediately; do not retain
            // an already-completed handle after the coroutine cleared it.
            musicRoomReturn = IsMusicRoomOpen ? pending : null;
        }

        IEnumerator ReturnFromMusicRoom()
        {
            var closingRoom = musicRoom;
            yield return closingRoom.HideWithFade();
            if (musicRoom != closingRoom) { musicRoomReturn = null; yield break; }
            titleGroup.alpha = 1;
            titleGroup.interactable = titleGroup.blocksRaycasts = true;
            menuGroup.interactable = menuGroup.blocksRaycasts = true;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            musicRoomReturn = null;
        }

        void DisposeMusicRoom()
        {
            if (musicRoomReturn != null) { StopCoroutine(musicRoomReturn); musicRoomReturn = null; }
            if (musicRoom == null) return;
            musicRoom.Hide();
            Destroy(musicRoom.gameObject);
            musicRoom = null;
        }
    }
}
