mergeInto(LibraryManager.library, {
  UDT3TelemetryAllowed: function () {
    return window.__udt3TelemetryAllowed === true ? 1 : 0;
  },
  UDT3TelemetrySnapshot__deps: ["$UTF8ToString"],
  UDT3TelemetrySnapshot: function (jsonPointer) {
    // The gate is checked again so consent withdrawal also stops an in-flight Unity call.
    if (window.__udt3TelemetryAllowed !== true) return;
    try {
      var json = UTF8ToString(jsonPointer);
      if (!json || json.length > 131072) return;
      var payload = JSON.parse(json);
      if (!payload || payload.schemaVersion !== 1 || (payload.build !== "v121" && payload.build !== "v122")) return;
      window.dispatchEvent(new CustomEvent("udt3:telemetry", { detail: payload }));
    } catch (_) {
      // Transport errors must never break the game or its IndexedDB save.
    }
  }
});
