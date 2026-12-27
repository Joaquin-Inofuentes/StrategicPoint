using UnityEngine;

namespace SP.Moba
{
    public sealed partial class SimMoba
    {
        public int LanzadasTotales;
        public readonly int[,] Lanzadas = new int[8, 4];   // por heroe y habilidad (para las comprobaciones)

        public bool Lista(UnidadHeroe h, int i)
            => h.Viva && h.Aturdido <= 0f && h.Rangos[i] > 0 && h.Esperas[i] <= 0f && h.Mana >= h.Datos.Habilidades[i].Mana;

        static float DanoDe(UnidadHeroe h, Habilidad a, int rango)
        {
            float d = a.Dano + a.DanoPorRango * (rango - 1) + h.Poder * a.DanoPorPoder + h.Ataque * a.DanoPorAtaque;
            return a.Dano <= 0f && a.DanoPorAtaque <= 0f ? 0f : d * (h.Coloso > 0f ? 1.18f : 1f);
        }

        // punto: donde apunta. objetivo: opcional (si la forma necesita uno y no llega, se busca el mas cercano al punto).
        public bool Lanzar(UnidadHeroe h, int i, Vector2 punto, Unidad objetivo = null)
        {
            if (Ganador.HasValue || !Lista(h, i)) return false;
            var a = h.Datos.Habilidades[i];
            int rango = h.Rangos[i];
            float dano = DanoDe(h, a, rango);
            Vector2 dir = punto - h.Pos;
            float dist = dir.magnitude;
            dir = dist > 0.01f ? dir / dist : h.Mira;
            switch (a.Forma)
            {
                case FormaDeHabilidad.Proyectil:
                    Proyectiles.Add(new Proyectil { Pos = h.Pos, Dir = dir, Velocidad = a.Alcance > 30f ? 34f : 22f, Resta = a.Alcance, Radio = a.Radio, Dano = dano, Origen = h, Bando = h.Bando, Habilidad = a });
                    break;
                case FormaDeHabilidad.ZonaEnPunto:
                {
                    punto = h.Pos + dir * Mathf.Min(dist, a.Alcance);
                    bool persiste = a.Duracion > 0f || a.Demora <= 0f;
                    float dura = a.Duracion > 0f ? a.Duracion : a.Demora <= 0f ? 3f : 0f;
                    Zonas.Add(new Zona { Pos = punto, Radio = a.Radio, Demora = a.Demora, Dura = dura, Cada = persiste ? dura / (a.Aturde > 0f ? 4f : a.Demora > 0f ? 3f : 4f) : 0f, Dano = dano, Origen = h, Bando = h.Bando, Habilidad = a });
                    break;
                }
                case FormaDeHabilidad.ZonaPropia:
                    Golpear(h, h.Pos, a.Radio, a, dano);
                    break;
                case FormaDeHabilidad.Salto:
                {
                    Vector2 desde = h.Pos;
                    h.Pos = MapaMoba.Sacar(h.Pos + dir * Mathf.Min(dist, a.Alcance), h.Radio);
                    h.Mira = dir; h.Camino = null; h.Inmovilizado = 0f;
                    Emitir(TipoDeEvento.Salto, desde, h.Datos.Color, b: h.Pos, u: h);
                    if (a.Cadencia > 0f) Potenciar(h, a);
                    if (dano > 0f) Golpear(h, h.Pos, a.Radio, a, dano);
                    break;
                }
                case FormaDeHabilidad.SobreEnemigo:
                {
                    var o = objetivo != null && objetivo.Viva && Enemigos(h, objetivo) && !objetivo.EsEstructura && Distancia(h, objetivo) <= a.Alcance + 0.5f
                        ? objetivo : MasCercano(punto, 6f, x => Enemigos(h, x) && !x.EsEstructura && Distancia(h, x) <= a.Alcance + 0.5f);
                    if (o == null) return false;
                    if (a.Ejecuta > 0f) dano += a.Ejecuta * (o.VidaMax - o.Vida) * (o.Tipo == TipoDeUnidad.Monstruo ? 0.3f : 1f);
                    h.Mira = (o.Pos - h.Pos).normalized;
                    Emitir(a.Saltos > 0 ? TipoDeEvento.Rayo : TipoDeEvento.Golpe, o.Pos, h.Datos.Color, 1.4f, h.Pos, u: h);
                    Aplicar(h, o, a, dano, h.Pos);
                    var previo = o;
                    var tocados = new System.Collections.Generic.HashSet<Unidad> { o };
                    for (int s = 0; s < a.Saltos; s++)
                    {
                        var n = MasCercano(previo.Pos, 7f, x => Enemigos(h, x) && !x.EsEstructura && !tocados.Contains(x));
                        if (n == null) break;
                        tocados.Add(n);
                        Emitir(TipoDeEvento.Rayo, n.Pos, h.Datos.Color, 1f, previo.Pos);
                        Aplicar(h, n, a, dano * 0.7f, previo.Pos);
                        previo = n;
                    }
                    break;
                }
                case FormaDeHabilidad.CurarAliado:
                {
                    UnidadHeroe mejor = null;
                    foreach (var x in Heroes)
                        if (x.Viva && x.Bando == h.Bando && Vector2.Distance(x.Pos, h.Pos) <= a.Alcance && (mejor == null || x.Fraccion < mejor.Fraccion)) mejor = x;
                    if (mejor == null || mejor.Fraccion > 0.95f) return false;
                    Curar(h, mejor, a.Curacion + 45f * (rango - 1) + h.Poder * 0.6f);
                    Emitir(TipoDeEvento.Rayo, mejor.Pos, h.Datos.Color, 1f, h.Pos);
                    break;
                }
                case FormaDeHabilidad.Mejora:
                    if (a.AlEquipo)
                    {
                        foreach (var x in Heroes) if (x.Viva && x.Bando == h.Bando && Vector2.Distance(x.Pos, h.Pos) <= a.Radio) Potenciar(x, a, h, rango);
                        Emitir(TipoDeEvento.Area, h.Pos, h.Datos.Color, a.Radio);
                    }
                    else { Potenciar(h, a, h, rango); Emitir(TipoDeEvento.Area, h.Pos, h.Datos.Color, 2f); }
                    break;
                case FormaDeHabilidad.Trampa:
                {
                    punto = h.Pos + dir * Mathf.Min(dist, a.Alcance);
                    Zonas.Add(new Zona { Pos = punto, Radio = a.Radio, Dura = a.Duracion, Dano = dano, Origen = h, Bando = h.Bando, Habilidad = a, Trampa = true });
                    break;
                }
                case FormaDeHabilidad.Torreta:
                {
                    punto = MapaMoba.Sacar(h.Pos + dir * Mathf.Min(dist, a.Alcance), 0.8f);
                    var t = Nueva(new Unidad(), h.Bando, TipoDeUnidad.Ingenio, punto, 300f + 60f * rango + h.Poder);
                    t.Ataque = dano; t.Alcance = a.Radio; t.Periodo = 0.9f; t.Radio = 0.7f; t.Vence = Tiempo + a.Duracion; t.Dueno = h;
                    break;
                }
            }
            h.Mana -= a.Mana;
            h.Esperas[i] = a.Espera * (1f - h.Recarga);
            h.Regresando = 0f;
            LanzadasTotales++;
            Lanzadas[h.Indice, i]++;
            return true;
        }

        void Potenciar(UnidadHeroe x, Habilidad a, UnidadHeroe origen = null, int rango = 1)
        {
            float mas = 1f + 0.2f * (rango - 1);
            var m = x.Bono;
            m.Tiempo = a.Duracion; m.Velocidad = a.Velocidad; m.Cadencia = a.Cadencia * mas; m.Fuerza = a.Fuerza * mas; m.Armadura = a.Armadura * mas;
            if (a.Escudo > 0f) { x.Escudo = a.Escudo * mas + (origen != null ? origen.Poder * 0.5f : 0f); x.EscudoTiempo = a.Duracion; }
            if (a.Curacion > 0f && origen != null) Curar(origen, x, a.Curacion * mas + origen.Poder * 0.5f);
        }

        void Curar(UnidadHeroe de, UnidadHeroe a, float cuanto)
        {
            float real = Mathf.Min(cuanto, a.VidaMax - a.Vida);
            a.Vida += real; de.Curado += real;
            Emitir(TipoDeEvento.Curacion, a.Pos, new Color(0.4f, 1f, 0.5f), 1.2f, u: a);
        }

        void Golpear(Unidad origen, Vector2 centro, float radio, Habilidad a, float dano)
        {
            Emitir(TipoDeEvento.Area, centro, origen is UnidadHeroe h ? h.Datos.Color : DatosMoba.ColoresDeBando[(int)origen.Bando], radio);
            for (int i = Unidades.Count - 1; i >= 0; i--)
            {
                if (i >= Unidades.Count) continue;
                var x = Unidades[i];
                if (!x.Viva || !Enemigos(origen, x) || x.EsEstructura) continue;
                float r = radio + x.Radio;
                if ((x.Pos - centro).sqrMagnitude <= r * r) Aplicar(origen, x, a, dano, centro);
            }
        }

        void Aplicar(Unidad origen, Unidad o, Habilidad a, float dano, Vector2 desde)
        {
            bool grande = o.Tipo == TipoDeUnidad.Monstruo && o.Clase == 1;
            if (!grande)
            {
                if (a.Aturde > 0f) o.Aturdido = Mathf.Max(o.Aturdido, a.Aturde);
                if (a.Inmoviliza > 0f) o.Inmovilizado = Mathf.Max(o.Inmovilizado, a.Inmoviliza);
                if (a.Lentitud > 0f) { o.Lento = Mathf.Max(o.Lento, a.DuracionLentitud); o.LentoFuerza = a.Lentitud; }
                Vector2 d = o.Pos - desde;
                if (a.Empuje > 0f && d.sqrMagnitude > 0.01f) o.Pos = MapaMoba.Sacar(o.Pos + d.normalized * a.Empuje, o.Radio);
                if (a.Atrae > 0f && origen != null) o.Pos = MapaMoba.Sacar(origen.Pos + (o.Pos - origen.Pos).normalized * (origen.Radio + o.Radio + 0.6f), o.Radio);
                if (o is UnidadHeroe oh && (a.Aturde > 0f || a.Atrae > 0f)) { oh.Regresando = 0f; oh.Camino = null; }
            }
            Danar(origen, o, dano, false);
        }

        void PasoDeProyectiles(float dt)
        {
            for (int i = 0; i < Proyectiles.Count; i++)
            {
                var p = Proyectiles[i];
                if (p.Sigue != null)
                {
                    if (!p.Sigue.Viva) { p.Muerto = true; continue; }
                    Vector2 d = p.Sigue.Pos - p.Pos;
                    float l = d.magnitude, paso = p.Velocidad * dt;
                    if (l <= paso + p.Sigue.Radio * 0.5f) { p.Muerto = true; Danar(p.Origen, p.Sigue, p.Dano, true); }
                    else { p.Dir = d / l; p.Pos += p.Dir * paso; }
                    continue;
                }
                float avance = Mathf.Min(p.Resta, p.Velocidad * dt);
                Vector2 a = p.Pos, b = a + p.Dir * avance;
                for (int j = Unidades.Count - 1; j >= 0 && !p.Muerto; j--)
                {
                    var x = Unidades[j];
                    if (!x.Viva || x.Bando == p.Bando || x.EsEstructura || p.Tocados.Contains(x)) continue;
                    Vector2 ab = b - a;
                    float t = ab.sqrMagnitude < 0.0001f ? 0f : Mathf.Clamp01(Vector2.Dot(x.Pos - a, ab) / ab.sqrMagnitude);
                    float r = p.Radio + x.Radio;
                    if ((a + ab * t - x.Pos).sqrMagnitude > r * r) continue;
                    p.Tocados.Add(x);
                    Emitir(TipoDeEvento.Golpe, x.Pos, DatosMoba.ColoresDeBando[(int)p.Bando], 1f, a);
                    Aplicar(p.Origen, x, p.Habilidad, p.Dano, x.Pos - p.Dir);
                    if (!p.Habilidad.Perfora) p.Muerto = true;
                }
                p.Pos = b; p.Resta -= avance;
                if (p.Resta <= 0.01f) p.Muerto = true;
            }
            Proyectiles.RemoveAll(p => p.Muerto);
        }

        void PasoDeZonas(float dt)
        {
            for (int i = 0; i < Zonas.Count; i++)
            {
                var z = Zonas[i];
                if (z.Demora > 0f)
                {
                    z.Demora -= dt;
                    if (z.Demora > 0f) continue;
                    if (z.Dura <= 0f) { Golpear(z.Origen, z.Pos, z.Radio, z.Habilidad, z.Dano); z.Muerta = true; continue; }
                }
                z.Dura -= dt;
                if (z.Trampa)
                {
                    if (MasCercano(z.Pos, z.Radio, x => x.Bando != z.Bando && !x.EsEstructura) != null) { Golpear(z.Origen, z.Pos, z.Radio, z.Habilidad, z.Dano); z.Muerta = true; }
                }
                else
                {
                    z.Proximo -= dt;
                    if (z.Proximo <= 0f && z.Dura > -0.05f) { z.Proximo = z.Cada; Golpear(z.Origen, z.Pos, z.Radio, z.Habilidad, z.Dano); }
                }
                if (z.Dura <= 0f) z.Muerta = true;
            }
            Zonas.RemoveAll(z => z.Muerta);
        }
    }
}
