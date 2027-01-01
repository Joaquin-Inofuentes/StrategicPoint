"""Compara BASE con el arbol de trabajo: GUID del .meta, miembros publicos y campos serializados de cada tipo tocado,
y cuantas lineas solo se movieron (tramos de 3 o mas identicos, sin contar la sangria) y cuantas se escribieron."""
import collections, os, re, subprocess
import metricas as m
import tipos

TRIVIAL = re.compile(r"^(\{|\}|\};|\)|\);)?$|^using ")


def git(*a):
    p = subprocess.run(["git", "-c", "core.quotepath=off", *a], capture_output=True, text=True, errors="replace")
    return p.stdout if p.returncode == 0 else None


def contar_movidas(quitadas, puestas, n=3):
    indice = collections.defaultdict(list)
    for i in range(len(quitadas) - n + 1):
        indice[tuple(quitadas[i:i + n])].append(i)
    usadas, movidas, j = set(), 0, 0
    while j <= len(puestas) - n:
        for i in indice.get(tuple(puestas[j:j + n]), ()):
            if not usadas.intersection(range(i, i + n)):
                k = 0
                while i + k < len(quitadas) and j + k < len(puestas) and i + k not in usadas and quitadas[i + k] == puestas[j + k]:
                    usadas.add(i + k)
                    k += 1
                movidas, j = movidas + k, j + k
                break
        else:
            j += 1
    return movidas


def revisar(base):
    nuevos = (git("ls-files", "--others", "--exclude-standard", "--", "*.cs") or "").split("\n")
    rutas = [f for f in (git("diff", "--name-only", "--no-renames", base, "--", "*.cs") or "").split("\n") + nuevos if f.startswith("Assets/")]
    fallas, antes, ahora, quitadas, puestas = [], collections.defaultdict(set), collections.defaultdict(set), [], []
    for f in sorted(set(rutas)):
        viejo = git("show", "%s:%s" % (base, f))
        nuevo = m.leer(".", f) if os.path.isfile(f) else None
        meta = git("show", "%s:%s.meta" % (base, f))
        if meta is not None:
            guid = re.search(r"guid: (\w+)", meta)
            hoy = re.search(r"guid: (\w+)", m.leer(".", f + ".meta")) if os.path.isfile(f + ".meta") else None
            if guid and (not hoy or hoy.group(1) != guid.group(1)):
                fallas.append("GUID cambiado o .meta perdido: " + f)
        for texto, destino in ((viejo, antes), (nuevo, ahora)):
            if texto is not None:
                for t, s in tipos.miembros(m.limpiar(texto)).items():
                    destino[t] |= s
        if viejo is None:
            puestas += [x for x in (l.strip() for l in nuevo.split("\n")) if not TRIVIAL.match(x)]
            continue
        diff = git("diff", "-U0", "--no-renames", base, "--", f) or ""
        for l in diff.split("\n"):
            if l[:1] in "+-" and not l.startswith(("+++", "---")):
                x = l[1:].strip()
                if not TRIVIAL.match(x):
                    (puestas if l[0] == "+" else quitadas).append(x)
    # Un tipo parcial puede tener miembros en archivos sin tocar: se completa con el resto de sus archivos.
    otros = [f for f in m.archivos(".") if f not in rutas and any(t.split(".")[-1] in f.split("/")[-1] for t in antes)]
    for f in otros:
        for t, s in tipos.miembros(m.limpiar(m.leer(".", f))).items():
            if t in antes:
                antes[t] |= s
                ahora[t] |= s
    for t in sorted(antes):
        menos, mas = antes[t] - ahora.get(t, set()), ahora.get(t, set()) - antes[t]
        # Al fusionar un partial desaparece su declaracion sin base; vale si la declaracion con base sigue igual.
        menos -= {x for x in menos if x.startswith("declara ") and any(y.startswith(x + " : ") for y in ahora.get(t, ()))}
        for signo, s in (("falta", menos), ("sobra", mas)):
            fallas += ["%s %s en %s" % (signo, x, t) for x in sorted(s)]
    mov = contar_movidas(quitadas, puestas)
    return fallas, "movidas identicas %d, escritas a mano +%d -%d" % (mov, len(puestas) - mov, len(quitadas) - mov)
