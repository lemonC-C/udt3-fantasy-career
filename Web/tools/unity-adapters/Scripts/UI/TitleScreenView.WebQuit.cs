#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace UDT3.UI
{
    public sealed partial class TitleScreenView
    {
        [DllImport("__Internal")]
        private static extern void UDT3WebRequestQuit();
        private static void RequestBrowserQuit() { UDT3WebRequestQuit(); }
    }
}
#endif
