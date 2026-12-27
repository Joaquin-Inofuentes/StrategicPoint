using UnityEngine;
using SP.Secuencias;

namespace SP.Tutorial.Modos
{
    // Lo comun de las tres misiones en vehiculo (Secuencia): arma que recalienta, avisos en rojo antes del disparo y puntos de control.
    static class PasosDeSecuencia
    {
        public static void Mostrar(Secuencia s, PrimerosPasos t)
        {
            if (s.Automatico) return;
            Enganche.Mostrar(s, t, Esquina.ArribaIzquierda, 0f, () => s.Fase == FaseDeSecuencia.Jugando || s.Fase == FaseDeSecuencia.Caido);
        }

        public static Paso Disparar(Secuencia s) => new Paso("DISPARA", "APUNTA Y TIRA EN RAFAGAS: SI EL ARMA SE RECALIENTA, ESPERA.", "MOUSE LMB",
            () => () => s.Fase == FaseDeSecuencia.Jugando && s.Calor > 0.01f);

        public static Paso Destruir(Secuencia s, string titulo, string texto) => new Paso(titulo, texto, "LMB", () =>
        {
            int antes = s.Bajas;
            return () => s.Bajas > antes;
        });

        public static Paso PuntoDeControl(Secuencia s) => new Paso("LLEGA AL CONTROL", "CADA PUNTO DE CONTROL REPARA Y GUARDA EL AVANCE.", "W",
            () => () => s.PuntoActual > 0);

        // Un aviso rojo (o un cohete) que desaparece sin que la vida baje: se esquivo (o se bajo al que tiraba).
        public static Paso Esquivar(Secuencia s, string titulo, string texto, string teclas) => new Paso(titulo, texto, teclas, () =>
        {
            Blanco apunta = null;
            float dano = 0f;
            return () =>
            {
                if (apunta == null)
                {
                    foreach (var b in s.Blancos) if (b.Vivo && (b.Aviso > 0f || b.Proyectil)) { apunta = b; dano = s.DanoRecibido; break; }
                    return false;
                }
                if (apunta.Vivo && (apunta.Aviso >= 0f || apunta.Proyectil)) { if (s.DanoRecibido > dano) dano = float.PositiveInfinity; return false; }
                bool limpio = !float.IsPositiveInfinity(dano) && s.DanoRecibido <= dano;
                apunta = null;
                return limpio;
            };
        });
    }

    public static class ModoMoto
    {
        public static void Iniciar(MisionMoto m) => PasosDeSecuencia.Mostrar(m, Crear(m));

        public static PrimerosPasos Crear(MisionMoto m) => new PrimerosPasos("moto", "MOTO", new[]
        {
            new Paso("MANEJA", "A Y D CAMBIAN DE LINEA. W ACELERA Y S FRENA.", "A D", () =>
            {
                float antes = m.Lateral;
                return () => Mathf.Abs(m.Lateral - antes) > 1.5f;
            }),
            PasosDeSecuencia.Disparar(m),
            PasosDeSecuencia.Esquivar(m, "LUZ ROJA: TE APUNTAN", "CAMBIA DE LINEA ANTES DEL TIRO.", "A D"),
            new Paso("SALTA EL TRONCO", "LOS TRONCOS CRUZADOS SE PASAN CON ESPACIO.", "Espacio", () =>
            {
                float desde = m.Avance;
                return () => m.Obstaculos.Exists(o => o.Saltable && !o.Tocado && o.Z > desde && o.Z < m.Avance - 1f);
            }),
            new Paso("CRUZA EL VADO", "EL AGUA TE FRENA: ELEGI LA LINEA ANTES DE ENTRAR.", "A D", () =>
            {
                float desde = m.Avance;
                return () => !m.Vados.Exists(v => v.Hasta > desde) || m.Vados.Exists(v => v.Hasta > desde && m.Avance > v.Hasta);
            }),
            new Paso("SALTA CON LA RAMPA", "PONETE EN LA LINEA DE LA RAMPA PARA PASAR SOBRE EL CAMION.", "A D", () =>
            {
                float desde = m.Avance;
                return () => m.Rampas.Exists(r => r.Usada && r.Z > desde) || !m.Rampas.Exists(r => r.Z > m.Avance);
            }),
            new Paso("PASA EL TORNADO", "TE EMPUJA DE LADO Y PEGA DE CERCA. COMPENSA CON A Y D.", "A D", () =>
            {
                float desde = m.Avance;
                return () =>
                {
                    bool quedan = false;
                    foreach (var z in MisionMoto.ZonasDeTornado)
                    {
                        if (z <= desde) continue;
                        if (m.Avance > z + 35f) return true;
                        quedan = true;
                    }
                    return !quedan;
                };
            }),
        });
    }

    public static class ModoLancha
    {
        public static void Iniciar(MisionLancha m) => PasosDeSecuencia.Mostrar(m, Crear(m));

        public static PrimerosPasos Crear(MisionLancha m) => new PrimerosPasos("lancha", "LANCHA", new[]
        {
            new Paso("TOMA EL TIMON", "A Y D GIRAN. ESQUIVA LAS MINAS; EL OLEAJE MUEVE LA MIRA.", "A D", () =>
            {
                float antes = m.Lateral;
                return () => Mathf.Abs(m.Lateral - antes) > 2f;
            }),
            PasosDeSecuencia.Disparar(m),
            PasosDeSecuencia.Destruir(m, "HUNDE UNA AMENAZA", "BAJA UNA ESCOLTA O REVENTA UNA MINA A TIROS."),
            PasosDeSecuencia.Esquivar(m, "LUZ ROJA: TE APUNTAN", "MOVE LA LANCHA ANTES DEL TIRO.", "A D"),
            PasosDeSecuencia.PuntoDeControl(m),
            new Paso("HUNDI LA BARCAZA", "ES LA URRACA. HUNDILA ANTES DE QUE CRUCE LA FRONTERA.", "LMB",
                () => () => m.Fase == FaseDeSecuencia.Final || m.Fase == FaseDeSecuencia.Completada),
        });
    }

    public static class ModoArtillero
    {
        public static void Iniciar(MisionArtillero m) => PasosDeSecuencia.Mostrar(m, Crear(m));

        public static PrimerosPasos Crear(MisionArtillero m) => new PrimerosPasos("artillero", "HELICOPTERO", new[]
        {
            new Paso("MOVE EL HELICOPTERO", "A Y D LO ADELANTAN O FRENAN. W Y S LO SUBEN O BAJAN.", "W A S D", () =>
            {
                var antes = m.Esquiva;
                return () => (m.Esquiva - antes).magnitude > 3f;
            }),
            PasosDeSecuencia.Disparar(m),
            PasosDeSecuencia.Destruir(m, "CUBRI AL CONVOY", "LOS CAMIONES DE ABAJO SON TUYOS. BAJA UN ENEMIGO."),
            PasosDeSecuencia.Esquivar(m, "COHETES Y LUCES", "REVENTALOS EN EL AIRE O CORRE EL HELICOPTERO.", "W A S D"),
            PasosDeSecuencia.PuntoDeControl(m),
            new Paso("EL TREN BLINDADO", "PARA LA LOCOMOTORA ANTES DE QUE LLEGUE AL PASO DEL CONVOY.", "LMB",
                () => () => m.TrenDetenido || m.TrenLlego),
            new Paso("EL HELICOPTERO RIVAL", "DERRIBALO Y CORRETE DE SUS COHETES.", "LMB W A S D", () =>
            {
                bool visto = false;
                return () =>
                {
                    if (m.Rival != null && m.Rival.Vivo) { visto = true; return false; }
                    return visto || (m.Rival == null && m.Avance > MisionArtillero.SalidaDelRival + 200f);
                };
            }),
        });
    }
}
