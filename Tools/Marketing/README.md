# Generador del material de marketing

    npm install
    python3 unity2json.py   # mallas de soldado del juego a JSON
    node final.js           # arte de tienda (tamaños de Steam) en final/
    node titulo_libre.js    # falla si algún personaje pisa el título
    node build.js           # las 100 propuestas en out/
    node gifs.js            # GIF animados en gif/
    python3 promote.py      # el arte final pasa a ser las propuestas 20, 40, 60 y 80
    python3 pdf.py          # PDF en Docs/Marketing_Final/
    python3 entregar.py     # copia arte, ícono .ico y GIF a Docs/Marketing_Final/kit_recomendado
    python3 capturas.py     # capturas de diciembre aclaradas para pagina_tienda.html

Antes hay que bajar con `git lfs pull` los modelos, texturas, animaciones y capturas.

`node opt.js` repite la primera ronda (`best.json`, `iteraciones.csv`) y `node opt2.js`
la segunda, que no deja que un personaje pise el título (`best2.json`, `iteraciones2.csv`).
El puntaje es una heurística propia sobre la miniatura; `final.js` aplica encima
correcciones hechas a ojo, y `AUD` en `params.js` (pose del héroe con la cara a la vista,
salida de la auditoría) se aplica al final.

Reglas de Steam usadas para las cápsulas: solo arte y nombre del juego, y el fondo
de biblioteca sin texto (partner.steamgames.com/doc/store/assets, consultado 2026-12-27).

## Tráiler

    node trailer.js 0 1     # cuadros de las escenas animadas en fr/ (un solo proceso: en paralelo faltó memoria)
    python3 flick.py        # avisa si algún cuadro parpadea (también marca el temblor de cámara de las explosiones: mirar esos cuadros)
    node assemble.js ../../Docs/Marketing_Final/trailer/Strategic_Point_trailer.mp4

Las tomas de campaña y zombis ocurren dentro de `SM_Nivel_Completo` y la de RTS dentro de
`SM_Nivel_RTS2`. Cada toma dura un número entero de pulsos de la música (`B` y `LEAD` en
`trailer.js`), así los cortes caen sobre el pulso. `assemble.js` rotula cada toma como
«captura del juego», «recreación animada» o «partida grabada». Solo se usan capturas de
diciembre de `Assets/Validacion~`.

### Poner grabaciones reales

Grabar la partida (1920×1080) y dejar el clip como `grabaciones/<toma>.mp4`; `assemble.js`
lo usa en lugar de la escena. Nombres: escuadra, combate, goliat, canon, campanario,
llegada, helipuerto, tab, tut1, zombis1, zombis2, rts1, rts2, dom1, dom2, ctf1, ctf2,
moba1, moba2, final. Cada clip tiene que durar al menos lo que dura la toma (ver
`SHOTS` y `CAPS` en `trailer.js`).

## Tráiler actual: todo animado

El tráiler ya no usa capturas: abre con una cinemática (tomas `c_*`) y todas las escenas
son recreaciones animadas. Lo anterior sobre `CAPS` quedó sin efecto.

    node prueba.js dom1@0.5        # cuadro de prueba en pr/
    MODO=zombis node assemble.js t_zombis.mp4   # tráiler de un modo
    # modos: campana tutorial zombis rts dominio bandera moba
