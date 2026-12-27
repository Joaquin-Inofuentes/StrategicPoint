# Generador del material de marketing

    npm install
    python3 unity2json.py   # mallas de soldado del juego a JSON
    node final.js           # arte de tienda (tamaños de Steam) en final/
    node build.js           # las 100 propuestas en out/
    node gifs.js            # GIF animados en gif/
    python3 promote.py      # el arte final pasa a ser las propuestas 20, 40, 60 y 80
    python3 pdf.py          # PDF en Docs/Marketing_Final/

Antes hay que bajar con `git lfs pull` los modelos, texturas, animaciones y capturas.

`node opt.js` repite la primera ronda (`best.json`, `iteraciones.csv`) y `node opt2.js`
la segunda, que no deja que un personaje pise el título (`best2.json`, `iteraciones2.csv`).
El puntaje es una heurística propia sobre la miniatura; `final.js` aplica encima
correcciones hechas a ojo.

Reglas de Steam usadas para las cápsulas: solo arte y nombre del juego, y el fondo
de biblioteca sin texto (partner.steamgames.com/doc/store/assets, consultado 2026-12-27).
