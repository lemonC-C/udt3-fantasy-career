mergeInto(LibraryManager.library, {
  UDT3WebRequestQuit__deps: ["$FS"],
  UDT3WebRequestQuit: function () {
    if (window.__udt3QuitInFlight) return;
    window.__udt3QuitInFlight = true;
    try {
      FS.syncfs(false, function (error) {
        window.__udt3QuitInFlight = false;
        if (error) {
          window.dispatchEvent(new CustomEvent("udt3:save-error", {
            detail: { phase: "quit", message: "브라우저 저장을 확인하지 못했습니다. 게임 화면으로 돌아가 다시 시도해 주세요." }
          }));
          return;
        }
        window.dispatchEvent(new CustomEvent("udt3:quit-request", { detail: { saved: true } }));
      });
    } catch (error) {
      window.__udt3QuitInFlight = false;
      window.dispatchEvent(new CustomEvent("udt3:save-error", {
        detail: { phase: "quit", message: "브라우저 저장 확인을 시작하지 못했습니다. 게임 화면으로 돌아가 다시 시도해 주세요." }
      }));
    }
  }
});
