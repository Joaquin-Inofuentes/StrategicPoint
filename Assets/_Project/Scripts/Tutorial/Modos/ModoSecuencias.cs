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

        public static Paso Disparar(Secuencia s) => new Paso("DISPARA", "APUNTÁ Y TIRÁ EN RAFAGAS: SI EL ARMA SE RECALIENTA, ESPERÁ.", "MOUSE LMB",
            () => () => s.Fase == FaseDeSecuencia.Jugando && s.Calor > 0.01f);

        public static Paso Destruir(Secuencia s, string titulo, string texto) => new Paso(titulo, texto, "LMB", () =>
        {
            int antes = s.Bajas;
            return () => s.Bajas > antes;
        });

        // En la moto el jugador acelera; en lancha y helicoptero maneja el compañero y el jugador solo pide la esquiva.
        public static Paso PuntoDeControl(Secuencia s, string texto = "CADA PUNTO DE CONTROL REPARA Y GUARDA EL AVANCE.", string teclas = "W") =>
            new Paso("LLEGÁ AL CONTROL", texto, teclas, () => () => s.PuntoActual > 0);

        public const string ControlConPiloto = "TU COMPAÑERO MANEJA: AGUANTÁ HASTA EL CONTROL, QUE REPARA Y GUARDA.";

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
            PasosDeSecuencia.Esquivar(m, "LUZ ROJA: TE APUNTAN", "CAMBIÁ DE LINEA ANTES DEL TIRO.", "A D"),
            new Paso("SALTÁ EL TRONCO", "LOS TRONCOS CRUZADOS SE PASAN CON ESPACIO.", "Espacio", () =>
            {
                float desde = m.Avance;
                return () => m.Obstaculos.Exists(o => o.Saltable && !o.Tocado && o.Z > desde && o.Z < m.Avance - 1f);
            }),
            new Paso("CRUZÁ EL VADO", "EL AGUA TE FRENA: ELEGÍ LA LINEA ANTES DE ENTRAR.", "A D", () =>
            {
                float desde = m.Avance;
                return () => !m.Vados.Exists(v => v.Hasta > desde) || m.Vados.Exists(v => v.Hasta > desde && m.Avance > v.Hasta);
            }),
            new Paso("SALTÁ CON LA RAMPA", "PONETE EN LA LINEA DE LA RAMPA PARA PASAR SOBRE EL CAMION.", "A D", () =>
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
            new Paso("PEDÍ QUE ESQUIVE", "CON A Y D LA LANCHA SE CORRE. OJO CON LAS MINAS; EL OLEAJE MUEVE LA MIRA.", "A D", () =>
            {
                // Alejarse del medio: volver al medio lo hace el timonel sin que nadie pida nada.
                float antes = Mathf.Abs(m.Lateral);
                return () =>
                {
                    antes = Mathf.Min(antes, Mathf.Abs(m.Lateral));
                    return Mathf.Abs(m.Lateral) - antes > 2f;
                };
            }),
            PasosDeSecuencia.Disparar(m),
            PasosDeSecuencia.Destruir(m, "HUNDÍ UNA AMENAZA", "BAJÁ UNA ESCOLTA O REVENTÁ UNA BOMBA CERCA DE ELLAS: LAS HUNDE."),
            PasosDeSecuencia.Esquivar(m, "LUZ ROJA: TE APUNTAN", "PEDÍ LA ESQUIVA ANTES DEL TIRO.", "A D"),
            PasosDeSecuencia.PuntoDeControl(m, PasosDeSecuencia.ControlConPiloto, "A D"),
            new Paso("LEÉ EL RIO", "ROCAS CON BOYA, OLAS CON PASO, ALETAS: TODO SE VE VENIR. ELEGÍ LA LINEA.", "A D", () =>
            {
                float desde = m.Avance;
                return () => m.Rocas.Exists(r => r.Z > desde && r.Z < m.Avance - 3f && !r.Tocada);
            }),
            new Paso("HUNDÍ LA BARCAZA", "ES LA URRACA. TIRALE A ELLA Y A LAS BOMBAS QUE SUELTA.", "LMB",
                () => () => m.Fase == FaseDeSecuencia.Final || m.Fase == FaseDeSecuencia.Completada),
        });
    }

    public static class ModoArtillero
    {
        public static void Iniciar(MisionArtillero m) => PasosDeSecuencia.Mostrar(m, Crear(m));

        public static PrimerosPasos Crear(MisionArtillero m) => new PrimerosPasos("artillero", "HELICOPTERO", new[]
        {
            new Paso("PEDÍ QUE ESQUIVE", "EL PILOTO VUELA. CON A D Y W S LE PEDIS QUE SE CORRA, SUBA O BAJE.", "W A S D", () =>
            {
                float antes = m.Esquiva.magnitude;
                return () =>
                {
                    antes = Mathf.Min(antes, m.Esquiva.magnitude);
                    return m.Esquiva.magnitude - antes > 3f;
                };
            }),
            PasosDeSecuencia.Disparar(m),
            PasosDeSecuencia.Destruir(m, "CUBRÍ AL CONVOY", "LOS CAMIONES DE ABAJO SON TUYOS. CADA CONTROL LOS REPARA."),
            PasosDeSecuencia.Esquivar(m, "COHETES Y LUCES", "BAJALOS O PEDÍ LA ESQUIVA. LOS DRONES VIENEN DE CUALQUIER LADO.", "W A S D"),
            // Fase 4: ocupa el lugar del paso del control (el tope son siete); lo que ensenaba quedo en CUBRÍ AL CONVOY.
            new Paso("EL TREN DE CARGA", "BAJÁ A TODOS LOS DE LOS VAGONES: EL TREN FRENA Y QUEDA ATRAS.", "LMB",
                () => () => m.Carga.Frenadas > 0 || m.Carga.Escapes > 0 || m.TrenDetenido),
            new Paso("EL TREN BLINDADO", "PARÁ LA LOCOMOTORA ANTES DE QUE LLEGUE AL PASO DEL CONVOY.", "LMB",
                () => () => m.TrenDetenido || m.TrenLlego),
            new Paso("EL HELICOPTERO RIVAL", "DERRIBALO Y PEDÍ ESQUIVAR SUS COHETES.", "LMB W A S D", () =>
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
