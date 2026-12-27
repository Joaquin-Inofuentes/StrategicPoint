# sub11 · MOBA "Tres Sendas"

## Hecho
- La partida automatica corre en Play (`XVFB=1 ... BuilderMoba.Jugar -mobaauto <carpeta>`): 0 errores, 11 capturas en `sub11_capturas/`.
- Arreglado al mirar las capturas: el boton del menu quedaba tapado por CATASTROFES; W/E decian "nivel 5"; la recarga se escribia
  encima del nombre; el cartel de muerte atravesaba la tienda; patas del Coloso y borde del mapa.
- El jugador elige que habilidad sube (botones +, Ctrl+QWER, cruceta arriba en mando). Los bots reparten solos como antes.
- Niebla de guerra para el jugador (unidades, barras, efectos, apuntado y minimapa).
- Pruebas nuevas COH-MOBA-07 (boton), 08 (equilibrio) y 09 (eleccion y niebla).

## Medido
- COH-MOBA 01-09 en verde. 02 y 06, que la linea base daba en falla, ya pasaban antes de mis cambios.
- Coherencia global: 265 OK, 2 fallas ajenas (COH-AMB-06, COH-BES-12). Suite: 4 fallas, igual que la linea base.
- Equilibrio por bando, equipos distintos, 600 partidas fuera de Unity: Aurora 49-50 %. En Unity (COH-MOBA-08): 18/30.
  El "5 de 30" de los pendientes no se reproduce con el codigo actual (antes de tocar nada: 17/30, 14/30 con equipos cambiados).
- Dificil contra normal: ~81 % (600 partidas); en Unity 18/20.
- Heroes: Vigia ganaba 65-67 %; con ataque 60 (+3.8/nivel), alcance 9 y definitiva 220 (+120) gana 62 %. Todos entre 45 y 62 %.

## Limites (sin verificar o sin hacer)
- Nadie jugo con raton, teclado ni mando: clics en "+", Ctrl+QWER y la tienda solo se comprobaron por codigo y capturas.
- La niebla no oscurece el terreno 3D, solo el minimapa; los bots ven todo.
- Duracion entre 8.5 y ~33 min: alguna partida pasa los 30 del criterio TOT-MOBA-PARTIDA del plan.
- No se hicieron las TOT-MOBA-* del plan (duelos espejo, relevo de heroe, GOAP). Sin voces ni musica propias.
- COH-MOBA-08 suma unos 3 minutos a la coherencia.

## Archivos fuera de S/Moba
- Ninguno. Para sub04 (menu unificado): `MenuMoba.Agregar` ahora ocupa la columna derecha, dos filas bajo JUGAR.
