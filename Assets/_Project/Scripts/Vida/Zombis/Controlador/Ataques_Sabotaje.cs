using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Zombis
{
    // [vida-zombis] lo que el Ladron le saca y le devuelve al superviviente.
    public sealed partial class SupervivienteZombi
    {
        public void RobarMunicion(int maxCargador, int maxReserva, out int delCargador, out int deReserva)
        {
            delCargador = Mathf.Min(Balas, maxCargador); deReserva = Mathf.Min(Reserva, maxReserva);
            Balas -= delCargador; Reserva -= deReserva;
            if (delCargador > 0) Recargando = 0f;
        }

        public void DevolverMunicion(int alCargador, int aReserva)
        {
            int entra = Mathf.Min(alCargador, Cargador - Balas);
            Balas += entra;
            Reserva = Mathf.Min(ReservaMaxima, Reserva + aReserva + alCargador - entra);
        }
    }
}

namespace SP.Vida.Plaga
{
    [FamiliaVida("sabotaje", "zombis")]
    public sealed class FamiliaSabotaje : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaSabotaje.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            57 => new LatigazoDesarmador(),
            58 => new CampoMagnetico(),
            59 => new PozoDeGravedad(),
            60 => new BurbujaTemporal(),
            _ => new TironLadron()
        };
    }

    // 56: corre hasta la presa, le arranca el cargador y parte de la reserva y huye. Si muere, devuelve todo.
    public sealed class TironLadron : AtaqueZombi
    {
        const float Carrera = 9f, Huida = 4f;
        static readonly Color Oro = new Color(1f, 0.74f, 0.2f);
        readonly Dictionary<SupervivienteZombi, Vector2Int> botin = new Dictionary<SupervivienteZombi, Vector2Int>();
        SupervivienteZombi presa;
        float corriendo, huyendo;

        public override float Alcance => 8f;
        public override float Distancia => 6f;
        public override float Aviso => 0.9f;
        public override float Enfriamiento => 7f;
        public override float FactorDeVelocidad => huyendo > 0f ? 1.35f : 1f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Plano(blanco - Pos).magnitude, 1f, Aviso, Oro);

        public override void Iniciar(Vector3 blanco)
        {
            presa = MasCercano(blanco, 2f) ?? MasCercano(Pos, Alcance);
            corriendo = presa != null ? 1.3f : 0f;
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (corriendo > 0f)
            {
                corriendo -= dt;
                if (presa == null || !presa.Salud.IsAlive) { corriendo = 0f; return false; }
                var d = Plano(presa.transform.position - Pos);
                if (d.magnitude > 1.05f)
                {
                    var p = Pos + d.normalized * Mathf.Min(Carrera * dt, d.magnitude - 0.9f);
                    if (NavMesh.SamplePosition(p, out var h, 0.6f, NavMesh.AllAreas)) p = h.position;
                    T.position = p;
                    Yo.Mirar(d, dt * 3f);
                }
                else Robar(presa);
                return true;
            }
            if (huyendo <= 0f || Yo.Fase != 0) return false;
            huyendo -= dt;
            if (huyendo <= 0f) { Yo.Corriendo = false; return false; }
            var lejos = Plano(Pos - blanco.transform.position);
            Yo.Corriendo = true;
            Yo.Caminar(Pos + (lejos.sqrMagnitude > 0.01f ? lejos.normalized : -Frente) * 4f, dt);
            return true;
        }

        void Robar(SupervivienteZombi v)
        {
            corriendo = 0f; huyendo = Huida;
            v.RobarMunicion(SupervivienteZombi.Cargador, SupervivienteZombi.Cargador * 2, out var c, out var r);
            botin.TryGetValue(v, out var ya);
            botin[v] = ya + new Vector2Int(c, r);
            Danar(v, Dano);
            SP.Mensajeria.Dibuja.Zona.Texto(v.transform.position + Vector3.up * 1.4f, "-" + (c + r) + " BALAS", Oro);
            SP.Mensajeria.Dibuja.Zona.Rayo(v.transform.position + Vector3.up * 0.3f, Boca, Oro, 0.1f, 0.3f);
        }

        public override void AlMorir()
        {
            corriendo = huyendo = 0f;
            foreach (var par in botin)
            {
                if (par.Key == null) continue;
                par.Key.DevolverMunicion(par.Value.x, par.Value.y);
                SP.Mensajeria.Dibuja.Zona.Rayo(Pos + Vector3.up, par.Key.transform.position + Vector3.up * 0.3f, Oro, 0.1f, 0.4f);
                SP.Mensajeria.Dibuja.Zona.Texto(par.Key.transform.position + Vector3.up * 1.4f, "+" + (par.Value.x + par.Value.y) + " BALAS", Oro);
            }
            botin.Clear();
        }

        public override void Reiniciar() { botin.Clear(); presa = null; corriendo = huyendo = 0f; if (Yo != null) Yo.Corriendo = false; }
    }

    // 57: latigazo en linea que te arranca el arma y la tira 3 m al costado. Sin arma hasta que camines a levantarla (o 8 s).
    public sealed class LatigazoDesarmador : AtaqueZombi
    {
        const float Largo = 6.5f, AnchoDeLinea = 1.2f, SinArma = 8f, Tirada = 3f, Vuelo = 0.45f;
        static readonly Color Rojo = new Color(1f, 0.25f, 0.05f);

        public override float Alcance => 6.2f;
        public override float Distancia => 5f;
        public override float Aviso => 0.9f;
        public override float Enfriamiento => 10f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Largo, AnchoDeLinea, Aviso, Rojo);

        public override void Iniciar(Vector3 blanco)
        {
            var dir = Plano(blanco - Pos).normalized;
            if (dir == Vector3.zero) dir = Frente;
            Zona(new Zona { Forma = Forma.Linea, Pos = Pos, Dir = dir, Radio = Largo, Ancho = AnchoDeLinea, Vida = 0.25f, Dano = Dano, Aspecto = Aspecto.Hilos, Color = Rojo, AlAlcanzar = Desarmar });
            SP.Mensajeria.Dibuja.Zona.Rayo(Pos + Vector3.up, Pos + dir * Largo + Vector3.up * 0.6f, Rojo, 0.16f, 0.25f);
        }

        void Desarmar(Zona golpe, SupervivienteZombi v)
        {
            if (!v.Salud.IsAlive) return;
            Poner(v, EstadoV.Desarmado, SinArma);
            var desde = v.transform.position;
            var caida = Suelo(desde + Vector3.Cross(Vector3.up, golpe.Dir) * Tirada);
            var arma = Zona(new Zona { Pos = desde, Radio = 0.8f, Vida = SinArma, Aspecto = Aspecto.Nada, Color = Rojo });
            arma.Dibujo = ArmaSuelta();
            arma.Dibujo.transform.position = desde;
            var giro = arma.Dibujo.transform.GetChild(1).GetChild(0);
            arma.AlPasar = (z, dt, objetivos) =>
            {
                float k = Mathf.Clamp01(z.Reloj / Vuelo);
                z.Pos = Vector3.Lerp(desde, caida, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 1.4f);
                giro.localRotation = Quaternion.Euler(0f, k * 620f, 0f);
                if (k < 1f) return;
                if (v == null || !v.Salud.IsAlive) { z.Terminada = true; return; }
                if (DistPlana(v.transform.position, caida) > z.Radio) return;
                EstadosDeVictima.Quitar(v, EstadoV.Desarmado);
                z.Terminada = true;
                SP.Mensajeria.Dibuja.Zona.Texto(caida + Vector3.up, "ARMA RECUPERADA", new Color(0.86f, 0.82f, 0.68f));
            };
        }

        // El fusil en el piso, con un aro rojo para verlo. Dos hijos (borde y relleno), como espera el dibujo de las zonas.
        static GameObject ArmaSuelta()
        {
            var go = new GameObject("ArmaSuelta");
            var borde = KitDeEnemigo.Nodo(go.transform, "Borde", Vector3.zero);
            var relleno = KitDeEnemigo.Nodo(go.transform, "Relleno", Vector3.zero);
            var fusil = KitDeEnemigo.Nodo(relleno, "Fusil", new Vector3(0f, 0.1f, 0f));
            var negro = KitDeEnemigo.Material("plaga_hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
            var cromo = KitDeEnemigo.Material("plaga_cromo", new Color(0.75f, 0.76f, 0.8f), 0.85f);
            var luz = KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(Rojo), Rojo * 0.55f, 0.7f, 0f, Rojo * 1.4f);
            KitDeEnemigo.Pieza(fusil, "caja", MallaProcedural.Caja(new Vector3(0.1f, 0.14f, 0.55f), 0.02f), negro, Vector3.zero);
            KitDeEnemigo.Pieza(fusil, "cano", MallaProcedural.Caja(new Vector3(0.05f, 0.05f, 0.42f), 0.01f), cromo, new Vector3(0f, 0.02f, 0.47f));
            KitDeEnemigo.Pieza(fusil, "culata", MallaProcedural.Caja(new Vector3(0.08f, 0.12f, 0.24f), 0.02f), negro, new Vector3(0f, -0.04f, -0.38f));
            KitDeEnemigo.Pieza(fusil, "cargador", MallaProcedural.Caja(new Vector3(0.07f, 0.1f, 0.12f), 0.015f), cromo, new Vector3(0.09f, -0.03f, 0.08f), new Vector3(0f, 0f, 90f));
            KitDeEnemigo.Pieza(borde, "aro", MallaProcedural.Anillo(0.8f, 0.07f, 20), luz, new Vector3(0f, 0.05f, 0f));
            return go;
        }
    }

    // 58: 6 s de campo. Entre 2,5 y 7 m desvia las balas y tira del metal del arma; pegado a el no hace nada.
    public sealed class CampoMagnetico : AtaqueZombi
    {
        const float Radio = 7f, Hueco = 2.5f, Duracion = 6f, Pulso = 1f;
        static readonly Color Azul = new Color(0.45f, 0.62f, 1f);
        Zona campo;
        float queda, tic;

        public override float Alcance => 7f;
        public override float Distancia => 6f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 11f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Radio, Aviso, Azul);

        public override int Mitigar(int dano, Vector3 desde) => queda > 0f && DistPlana(desde, Pos) > Hueco ? 0 : dano;

        public override void Iniciar(Vector3 blanco)
        {
            Apagar();
            queda = Duracion; tic = Pulso * 0.7f;
            campo = Zona(new Zona { Pos = Pos, Radio = Radio, Vida = Duracion, Sigue = T, Aspecto = Aspecto.Onda, Color = Azul });
            if (campo.Dibujo == null) return;
            var mat = KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(Azul), Azul * 0.55f, 0.7f, 0f, Azul * 1.4f);
            var raiz = campo.Dibujo.transform;
            KitDeEnemigo.Pieza(raiz, "hueco", MallaProcedural.Anillo(Hueco, 0.07f, 28), mat, new Vector3(0f, 0.08f, 0f));
            var lineas = new Transform[4];
            for (int i = 0; i < lineas.Length; i++)
            {
                lineas[i] = KitDeEnemigo.Nodo(raiz, "Linea", new Vector3(0f, 0.12f, 0f));
                KitDeEnemigo.Pieza(lineas[i], "a", MallaProcedural.Anillo(1f, 0.025f, 28), mat, Vector3.zero);
            }
            // Ondas que se cierran hacia el iman.
            campo.AlPasar = (z, dt, objetivos) =>
            {
                for (int i = 0; i < lineas.Length; i++)
                {
                    float k = 1f - Mathf.Repeat(z.Reloj * 0.8f + i / 4f, 1f), r = Mathf.Lerp(Hueco, Radio, k);
                    lineas[i].localScale = new Vector3(r, 1f, r);
                    lineas[i].localPosition = new Vector3(0f, 0.12f + (1f - k) * 1.2f, 0f);
                }
            };
        }

        public override void Paso(float dt)
        {
            if (queda <= 0f) return;
            queda -= dt; tic += dt;
            if (tic < Pulso) return;
            tic -= Pulso;
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var v = Objetivos[i];
                if (v == null || !v.Salud.IsAlive) continue;
                float d = DistPlana(v.transform.position, Pos);
                if (d > Radio || d <= Hueco) continue;
                Danar(v, Dano);
                Poner(v, EstadoV.MiraSacudida, 0.8f);
                SP.Mensajeria.Dibuja.Zona.Rayo(v.transform.position + Vector3.up * 0.4f, Pos + Vector3.up * Yo.Cuerpo.Alto, Azul, 0.06f, 0.2f);
            }
        }

        // Plantado mientras sostiene el campo: solo gira.
        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (queda <= 0f) return false;
            Yo.Mirar(blanco.transform.position - Pos, dt * 0.3f);
            return true;
        }

        void Apagar() { queda = 0f; if (campo != null) campo.Terminada = true; campo = null; }
        public override void AlMorir() => Apagar();
        public override void Reiniciar() => Apagar();
    }

    // 59: abre un nucleo entre el y la presa: 3 s chupando todo lo que ve y despues lo expulsa. Una pared en el medio lo anula.
    public sealed class PozoDeGravedad : AtaqueZombi
    {
        const float Radio = 4.5f, Atraccion = 3f, Expulsion = 0.3f, Delante = 2.5f;
        static readonly Color Violeta = new Color(0.66f, 0.3f, 0.85f);
        readonly HashSet<SupervivienteZombi> lanzados = new HashSet<SupervivienteZombi>();
        Vector3 centro;
        Zona pozo;

        public override float Alcance => 9f;
        public override float Distancia => 7f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 12f;
        public override bool NecesitaLinea => false;

        public override void AlAvisar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            centro = Suelo(Pos + d.normalized * Mathf.Max(0f, d.magnitude - Delante));
            SP.Mensajeria.Dibuja.Zona.AvisoCircular(centro, Radio, Aviso, Violeta);
        }

        public override void Iniciar(Vector3 blanco)
        {
            lanzados.Clear();
            pozo = Zona(new Zona { Pos = centro, Radio = Radio, Vida = Atraccion + Expulsion, Aspecto = Aspecto.Onda, Color = Violeta, AlPasar = Tirar });
            if (pozo.Dibujo == null) return;
            var raiz = pozo.Dibujo.transform;
            var negro = KitDeEnemigo.Material("plaga_hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
            var mat = KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(Violeta), Violeta * 0.55f, 0.7f, 0f, Violeta * 1.4f);
            KitDeEnemigo.Pieza(raiz, "ojo", CuerpoPlaga.Esfera(0.45f), negro, new Vector3(0f, 1.2f, 0f));
            var aros = new Transform[4];
            for (int i = 0; i < aros.Length; i++)
            {
                aros[i] = KitDeEnemigo.Nodo(raiz, "Espiral", new Vector3(0f, 0.1f, 0f));
                KitDeEnemigo.Pieza(aros[i], "a", MallaProcedural.Anillo(1f, 0.04f, 24), mat, Vector3.zero);
            }
            var antes = pozo.AlPasar;
            pozo.AlPasar = (z, dt, objetivos) =>
            {
                antes(z, dt, objetivos);
                bool fuera = z.Reloj >= Atraccion;
                for (int i = 0; i < aros.Length; i++)
                {
                    float k = Mathf.Repeat(z.Reloj * 1.1f + i / 4f, 1f);
                    float r = Mathf.Max(0.1f, (fuera ? k : 1f - k) * Radio);
                    aros[i].localScale = new Vector3(r, 1f, r);
                    aros[i].localPosition = new Vector3(0f, 0.1f + (1f - r / Radio) * 1.1f, 0f);
                }
            };
        }

        void Tirar(Zona z, float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            bool fuera = z.Reloj >= Atraccion;
            var ojo = z.Pos + Vector3.up * 1.2f;
            for (int i = 0; i < objetivos.Count; i++)
            {
                var v = objetivos[i];
                if (v == null || !v.Salud.IsAlive || !z.Contiene(v.transform.position)) continue;
                if (!Vision.Libre(ojo, v.transform.position + Vector3.up * 0.6f)) continue;   // a cubierto no llega
                var d = Plano(v.transform.position - z.Pos);
                if (!fuera)
                {
                    Poner(v, EstadoV.Atraido, 0.3f, 0.6f, z.Pos);
                    if (d.magnitude > 0.5f) v.Arrastrar(-d.normalized * (2.2f * dt));
                    continue;
                }
                if (lanzados.Add(v))
                {
                    EstadosDeVictima.Quitar(v, EstadoV.Atraido);
                    Danar(v, Dano);
                    Poner(v, EstadoV.Derribado, 1.2f);
                    SP.Mensajeria.Dibuja.Zona.Explosion(ojo, 0.5f);
                }
                v.Arrastrar((d.sqrMagnitude > 0.04f ? d.normalized : Frente) * (10f * dt));
            }
        }

        public override void AlMorir() { if (pozo != null) pozo.Terminada = true; pozo = null; }
        public override void Reiniciar() { AlMorir(); lanzados.Clear(); }
    }

    // 60: burbuja de 4 m y 8 s donde todo va a la mitad: vos, tus disparos y los proyectiles. Desde afuera se le pega normal.
    public sealed class BurbujaTemporal : AtaqueZombi
    {
        const float Radio = 4f;
        static readonly Color Cian = new Color(0.60f, 0.95f, 1f);
        readonly HashSet<Tiro> frenados = new HashSet<Tiro>();
        Zona burbuja;

        public override float Alcance => 8f;
        public override float Distancia => 6f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 13f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), Radio, Aviso, Cian);

        // Lo que se dispara desde adentro llega con la mitad de fuerza.
        public override int Mitigar(int dano, Vector3 desde) =>
            burbuja != null && !burbuja.Terminada && burbuja.Contiene(desde) ? Mathf.Max(1, dano / 2) : dano;

        public override void Iniciar(Vector3 blanco)
        {
            Apagar();
            burbuja = Zona(new Zona
            {
                Pos = Suelo(blanco), Radio = Radio, Vida = 8f, DanoPorSegundo = Dano, Estado = EstadoV.TiempoLento, EstadoSegundos = 0.4f,
                Aspecto = Aspecto.Onda, Color = Cian
            });
            Transform horas = null, minutos = null;
            if (burbuja.Dibujo != null)
            {
                var raiz = burbuja.Dibujo.transform;
                var mat = KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(Cian), Cian * 0.55f, 0.7f, 0f, Cian * 1.4f);
                // El domo: tres meridianos y dos paralelos; en el piso, las doce marcas y dos agujas.
                var meridiano = MallaProcedural.Anillo(Radio, 0.035f, 28);
                for (int i = 0; i < 3; i++) KitDeEnemigo.Pieza(raiz, "m", meridiano, mat, Vector3.zero, new Vector3(90f, i * 60f, 0f));
                for (int i = 1; i <= 2; i++)
                    KitDeEnemigo.Pieza(raiz, "p", MallaProcedural.Anillo(Radio * Mathf.Cos(i * 30f * Mathf.Deg2Rad), 0.035f, 28), mat, new Vector3(0f, Radio * Mathf.Sin(i * 30f * Mathf.Deg2Rad), 0f));
                for (int i = 0; i < 12; i++)
                    KitDeEnemigo.Pieza(raiz, "h", MallaProcedural.Caja(new Vector3(0.12f, 0.03f, 0.55f)), mat, Quaternion.Euler(0f, i * 30f, 0f) * new Vector3(0f, 0.05f, Radio * 0.8f), new Vector3(0f, i * 30f, 0f));
                horas = KitDeEnemigo.Nodo(raiz, "Horas", new Vector3(0f, 0.07f, 0f));
                minutos = KitDeEnemigo.Nodo(raiz, "Minutos", new Vector3(0f, 0.08f, 0f));
                KitDeEnemigo.Pieza(horas, "a", MallaProcedural.Caja(new Vector3(0.18f, 0.03f, Radio * 0.45f)), mat, new Vector3(0f, 0f, Radio * 0.22f));
                KitDeEnemigo.Pieza(minutos, "a", MallaProcedural.Caja(new Vector3(0.1f, 0.03f, Radio * 0.68f)), mat, new Vector3(0f, 0f, Radio * 0.34f));
            }
            burbuja.AlPasar = (z, dt, objetivos) =>
            {
                if (horas != null) { horas.localRotation = Quaternion.Euler(0f, z.Reloj * 8f, 0f); minutos.localRotation = Quaternion.Euler(0f, z.Reloj * 45f, 0f); }
                // Los proyectiles en vuelo entran frenados a la mitad y recuperan al salir.
                var tiros = CampoDeEfectos.Tiros;
                for (int i = 0; i < tiros.Count; i++)
                {
                    var t = tiros[i];
                    bool dentro = z.Contiene(t.Pos);
                    if (dentro && frenados.Add(t)) t.Vel *= 0.5f;
                    else if (!dentro && frenados.Remove(t)) t.Vel *= 2f;
                }
            };
        }

        void Apagar()
        {
            if (burbuja != null) burbuja.Terminada = true;
            burbuja = null;
            foreach (var t in frenados) t.Vel *= 2f;
            frenados.Clear();
        }

        public override void AlMorir() => Apagar();
        public override void Reiniciar() => Apagar();
    }
}
