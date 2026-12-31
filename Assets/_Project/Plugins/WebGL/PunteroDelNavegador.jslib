// Pausa: el juego necesita saber si el navegador tiene de verdad el puntero capturado (Esc lo suelta sin avisarle a la
// pagina con una tecla) y si la pestana esta a la vista. Solo lee el estado del documento; no guarda ni manda nada.
mergeInto(LibraryManager.library, {
  SP_PunteroIniciar: function () {
    if (Module.spPuntero) return;
    Module.spPuntero = { capturado: !!document.pointerLockElement };
    document.addEventListener("pointerlockchange", function () { Module.spPuntero.capturado = !!document.pointerLockElement; });
  },
  SP_PunteroCapturado: function () {
    return (Module.spPuntero ? Module.spPuntero.capturado : !!document.pointerLockElement) ? 1 : 0;
  },
  SP_PaginaVisible: function () {
    return (document.visibilityState !== "hidden" && document.hasFocus()) ? 1 : 0;
  }
});
