// El navegador solo deja abrir una pestaña dentro de un gesto real: se deja preparado al apretar y se abre al soltar.
mergeInto(LibraryManager.library, {
  SP_AbrirAlSoltar: function (url) {
    var destino = UTF8ToString(url);
    document.addEventListener("pointerup", function () { window.open(destino, "_blank", "noopener"); }, { once: true, capture: true });
  }
});
