mergeInto(LibraryManager.library, {
  UDT3_WebPreparationReload: function() { window.location.reload(); },
  UDT3_WebPreparationSignal: function(eventNamePtr, jsonPtr) {
    var name = UTF8ToString(eventNamePtr);
    var detail = JSON.parse(UTF8ToString(jsonPtr));
    window.dispatchEvent(new CustomEvent(name, { detail: detail }));
  }
});
