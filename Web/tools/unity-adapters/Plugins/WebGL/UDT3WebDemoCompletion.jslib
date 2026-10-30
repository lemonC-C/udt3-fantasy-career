mergeInto(LibraryManager.library, {
  $UDT3WebDemoPersistence: {
    receiver: "",
    inFlight: false,
    completed: false,
    panel: null,
    message: null,
    retryButton: null,

    showStatus: function (text, canRetry) {
      if (!UDT3WebDemoPersistence.panel) {
        var panel = document.createElement("div");
        panel.id = "udt3-demo-save-status";
        panel.setAttribute("role", "status");
        panel.setAttribute("aria-live", "polite");
        panel.style.cssText = "position:fixed;left:16px;right:16px;bottom:20px;max-width:520px;margin:0 auto;padding:16px;box-sizing:border-box;border-radius:8px;background:#18251f;color:#fff;font:16px/1.5 system-ui,sans-serif;text-align:center;z-index:2147483647;box-shadow:0 4px 20px #0008;";
        var message = document.createElement("div");
        var retry = document.createElement("button");
        retry.type = "button";
        retry.textContent = "저장 확인 다시 시도";
        retry.style.cssText = "margin-top:12px;padding:8px 16px;font:inherit;cursor:pointer;";
        retry.onclick = function () {
          if (!UDT3WebDemoPersistence.inFlight && !UDT3WebDemoPersistence.completed) {
            SendMessage(UDT3WebDemoPersistence.receiver, "RetryPersistence", "");
          }
        };
        panel.appendChild(message);
        panel.appendChild(retry);
        document.body.appendChild(panel);
        UDT3WebDemoPersistence.panel = panel;
        UDT3WebDemoPersistence.message = message;
        UDT3WebDemoPersistence.retryButton = retry;
      }
      UDT3WebDemoPersistence.message.textContent = text;
      UDT3WebDemoPersistence.retryButton.style.display = canRetry ? "inline-block" : "none";
      UDT3WebDemoPersistence.retryButton.disabled = !canRetry;
    },

    fail: function (error) {
      if (UDT3WebDemoPersistence.completed) return;
      UDT3WebDemoPersistence.inFlight = false;
      var message = error && error.message ? error.message : String(error || "IndexedDB sync failed");
      UDT3WebDemoPersistence.showStatus("브라우저 저장을 확인하지 못했습니다. 창을 닫지 말고 다시 시도해 주세요.", true);
      SendMessage(UDT3WebDemoPersistence.receiver, "OnPersistenceFailed", message);
      window.dispatchEvent(new CustomEvent("udt3:save-error", {
        detail: { phase: "demo-completion", message: message }
      }));
    },

    flush: function (receiver) {
      if (UDT3WebDemoPersistence.inFlight || UDT3WebDemoPersistence.completed) return;
      UDT3WebDemoPersistence.receiver = receiver;
      UDT3WebDemoPersistence.inFlight = true;
      UDT3WebDemoPersistence.showStatus("브라우저에 저장 내용을 기록하고 있습니다. 완료될 때까지 이 창을 닫지 마세요.", false);
      try {
        FS.syncfs(false, function (error) {
          if (error) {
            UDT3WebDemoPersistence.fail(error);
            return;
          }
          UDT3WebDemoPersistence.inFlight = false;
          UDT3WebDemoPersistence.completed = true;
          UDT3WebDemoPersistence.showStatus("데모를 마쳤습니다. 이 브라우저에 저장했습니다. 이제 창을 닫아도 됩니다.", false);
          window.dispatchEvent(new CustomEvent("udt3:demo-complete", {
            detail: { saved: true }
          }));
          // The managed callback calls Application.Quit only after the completion event.
          SendMessage(UDT3WebDemoPersistence.receiver, "OnPersistenceSucceeded", "");
        });
      } catch (error) {
        UDT3WebDemoPersistence.fail(error);
      }
    }
  },

  UDT3WebFlushDemo__deps: ["$UDT3WebDemoPersistence", "$FS", "$UTF8ToString"],
  UDT3WebFlushDemo: function (receiverName) {
    UDT3WebDemoPersistence.flush(UTF8ToString(receiverName));
  }
});
