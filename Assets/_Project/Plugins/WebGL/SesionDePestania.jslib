// Datos que duran lo que dura la pestaña: sobreviven a F5 y no a cerrarla. Sin permiso (modo privado estricto) no guarda nada.
mergeInto(LibraryManager.library, {
  SP_PestaniaLeer: function (clave) {
    var v = "";
    try { v = sessionStorage.getItem(UTF8ToString(clave)) || ""; } catch (e) {}
    var n = lengthBytesUTF8(v) + 1, p = _malloc(n);
    stringToUTF8(v, p, n);
    return p;
  },
  SP_PestaniaGuardar: function (clave, valor) {
    try { sessionStorage.setItem(UTF8ToString(clave), UTF8ToString(valor)); } catch (e) {}
  }
});
