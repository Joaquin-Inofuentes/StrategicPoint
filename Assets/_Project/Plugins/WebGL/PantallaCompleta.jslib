// La pantalla completa la maneja la pagina (Tools/Web/ajustar_web.py), no Unity: al pedirla Unity cambia dos veces el tamano del lienzo y a
// veces se queda dibujando sobre una textura borrada (imagen oscura o blanca hasta recargar).
mergeInto(LibraryManager.library, {
  SP_PantallaPoner: function (si) { if (window.SP_pantallaCompleta) window.SP_pantallaCompleta(!!si); },
  SP_PantallaActiva: function () { return document.fullscreenElement ? 1 : 0; }
});
