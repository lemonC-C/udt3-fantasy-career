mergeInto(LibraryManager.library, {
  UDT3NameInput_Show__deps: ["$UTF8ToString"],
  UDT3NameInput_Show: function (jsonPointer) {
    try {
      var client = window.UDT3NameInput;
      if (!client || typeof client.show !== "function") return 0;
      var config = JSON.parse(UTF8ToString(jsonPointer));
      return client.show(config) === false ? 0 : 1;
    } catch (_) { return 0; }
  },
  UDT3NameInput_Update__deps: ["$UTF8ToString"],
  UDT3NameInput_Update: function (jsonPointer) {
    try {
      var client = window.UDT3NameInput;
      if (!client || typeof client.update !== "function") return 0;
      var config = JSON.parse(UTF8ToString(jsonPointer));
      return client.update(config) === false ? 0 : 1;
    } catch (_) { return 0; }
  },
  UDT3NameInput_Hide__deps: ["$UTF8ToString"],
  UDT3NameInput_Hide: function (jsonPointer) {
    try {
      var client = window.UDT3NameInput;
      if (!client || typeof client.hide !== "function") return 0;
      var request = JSON.parse(UTF8ToString(jsonPointer));
      return client.hide(request.requestId) === false ? 0 : 1;
    } catch (_) { return 0; }
  }
});
