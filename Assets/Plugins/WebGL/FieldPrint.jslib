mergeInto(LibraryManager.library, {
  SaveFieldPrint: function (data, len, filename) {
    var blob = new Blob([HEAPU8.slice(data, data + len)], { type: "image/png" });
    var url = URL.createObjectURL(blob), a = document.createElement("a");
    a.href = url; a.download = UTF8ToString(filename); document.body.appendChild(a);
    a.click(); a.remove(); setTimeout(function () { URL.revokeObjectURL(url); }, 30000);
  },
  GetViewportHeight: function () {
    return (window.visualViewport ? window.visualViewport.height : window.innerHeight) | 0;
  },
  GetViewportMinSide: function () {
    var w = window.visualViewport ? window.visualViewport.width : window.innerWidth;
    var h = window.visualViewport ? window.visualViewport.height : window.innerHeight;
    return Math.min(w, h) | 0;
  },
  OpenFieldLink: function (url) {
    var href = UTF8ToString(url);
    // Unity reacts a frame after the tap, still inside the browser's user-activation window.
    var w = window.open(href, "_blank");
    if (w) { try { w.opener = null; } catch (e) {} return; }
    // Blocked (strict browsers): retry on the next tap within five seconds.
    var expiresAt = Date.now() + 5000;
    var once = function () {
      document.removeEventListener("pointerup", once, true);
      clearTimeout(timeout);
      if (Date.now() < expiresAt) window.open(href, "_blank");
    };
    var timeout = setTimeout(function () { document.removeEventListener("pointerup", once, true); }, 5000);
    document.addEventListener("pointerup", once, true);
  }
});
