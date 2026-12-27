# Generador del material de marketing

Requiere Node, Python (Pillow, reportlab), ffmpeg y las imagenes/FBX bajados con `git lfs pull`.

    npm install
    python3 unity2json.py   # mallas de soldado del juego a JSON
    node build.js      # renderiza las 100 propuestas en out/
    node gifs.js       # GIF animados en gif/
    python3 pdf.py     # arma Docs/Marketing_Final/Strategic_Point_100_propuestas.pdf
