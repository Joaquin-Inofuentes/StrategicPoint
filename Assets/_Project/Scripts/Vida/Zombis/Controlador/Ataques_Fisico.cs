using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Vida.Plaga
{
    [FamiliaVida("fisico", "zombis")]
    public sealed class FamiliaFisico : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaFisico.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            47 => new EmbestidaDeAriete(),
            48 => new LanzamientoDeEscombro(),
            49 => new PisadaSismica(),
            50 => new Latigazo(),
            _ => new SaltoAplastante()
        };
    }

    // 46: marca el lugar, salta por el aire y cae encima. La caida aplasta y derriba; de costado se escapa.
    public sealed class SaltoAplastante : AtaqueZombi
    {
        const float Vuelo = 0.8f, Radio = 2.2f, Altura = 2.6f;
        static readonly Color Polvo = new Color(0.4f, 0.37f, 0.35f);
        Vector3 desde, hasta;
        float reloj;
        bool volando;
        Zona caida;

        public override float Alcance => 10f;
        public override float Distancia => 7f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 6f;

        public override void AlAvisar(Vector3 blanco) => SP.Vfx.Vfx.AvisoCircular(Suelo(blanco), Radio, Aviso + Vuelo, new Color(1f, 0.45f, 0.1f));

        public override void Iniciar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            var dir = d.sqrMagnitude > 0.01f ? d.normalized : Frente;
            desde = Pos;
            hasta = Suelo(blanco) - dir * 0.6f;
            if (NavMesh.SamplePosition(hasta, out var h, 1.5f, NavMesh.AllAreas)) hasta = h.position;
            T.rotation = Quaternion.LookRotation(dir);
            reloj = 0f; volando = true;
            caida = Zona(new Zona
            {
                Pos = Suelo(blanco), Radio = Radio, Demora = Vuelo, Vida = 0.25f, Dano = Dano, Aspecto = Aspecto.Bloques, Color = Polvo,
                Estado2 = EstadoV.Derribado, EstadoSegundos = 1.1f
            });
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (!volando) return false;
            if (Yo.Fase != 2) { Cortar(); return false; }
            reloj += dt;
            float k = Mathf.Clamp01(reloj / Vuelo);
            T.position = Vector3.Lerp(desde, hasta, k);
            Yo.AlturaExtra = Mathf.Sin(k * Mathf.PI) * Altura;
            if (k >= 1f)
            {
                volando = false; caida = null; Yo.AlturaExtra = 0f;
                SP.Vfx.Vfx.Explosion(Pos + Vector3.up * 0.2f, 0.7f);
            }
            return true;
        }

        // Si lo frenan en el aire no hay golpe.
        void Cortar()
        {
            if (caida != null && !caida.Activa) caida.Terminada = true;
            caida = null; volando = false; Yo.AlturaExtra = 0f;
        }

        public override void AlMorir() => Cortar();
        public override void Reiniciar() => Cortar();
    }

    // 47: baja el frontal y carga en linea recta llevandose puesto lo que encuentre; al frenar lo aplasta.
    // Si choca una pared queda aturdido. De frente el hueso frena casi todas las balas.
    public sealed class EmbestidaDeAriete : AtaqueZombi
    {
        const float Rapidez = 9f, Ancho = 2f;
        static readonly RaycastHit[] golpes = new RaycastHit[16];
        readonly List<SupervivienteZombi> llevados = new List<SupervivienteZombi>();
        Vector3 dir;
        float resta, proximoPolvo;
        bool cargando;

        public override float Alcance => 11f;
        public override float Distancia => 8f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 7f;

        public override void AlAvisar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            SP.Vfx.Vfx.AvisoLinea(Pos, d, Mathf.Min(d.magnitude + 3f, 13f), Ancho, Aviso, new Color(1f, 0.25f, 0.05f));
        }

        public override void Iniciar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            dir = d.sqrMagnitude > 0.01f ? d.normalized : Frente;
            resta = Mathf.Min(d.magnitude + 3f, 13f); proximoPolvo = 0f; cargando = true; llevados.Clear();
            T.rotation = Quaternion.LookRotation(dir);
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (!cargando) return false;
            if (Yo.Fase != 2) { Reiniciar(); return false; }
            float paso = Mathf.Min(Rapidez * dt, resta);
            if (Pared(paso + 0.9f)) { Frenar(); Yo.Aturdido = 2.5f; return false; }
            var nueva = Pos + dir * paso;
            if (NavMesh.SamplePosition(nueva, out var h, 0.6f, NavMesh.AllAreas)) nueva = h.position;
            T.position = nueva;
            resta -= paso; proximoPolvo -= paso;
            if (proximoPolvo <= 0f)
            {
                proximoPolvo = 1.6f;
                Zona(new Zona { Pos = Pos - dir * 0.8f, Radio = 0.8f, Vida = 0.6f, Aspecto = Aspecto.Nube, Color = new Color(0.4f, 0.37f, 0.35f) });
            }
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var v = Objetivos[i];
                if (v == null || !v.Salud.IsAlive) continue;
                var d = Plano(v.transform.position - Pos);
                if (d.magnitude > 1.5f || Vector3.Dot(d, dir) < -0.2f) continue;
                if (!llevados.Contains(v))
                {
                    llevados.Add(v);
                    Danar(v, Dano);
                    Poner(v, EstadoV.Derribado, 1.2f);
                }
                v.Arrastrar(dir * paso);
            }
            if (resta <= 0.001f) Frenar();
            return true;
        }

        // Al detenerse aplasta a los que todavia lleva en el frontal.
        void Frenar()
        {
            cargando = false;
            foreach (var v in llevados)
                if (v != null && v.Salud.IsAlive && DistPlana(v.transform.position, Pos) <= 2.2f) Danar(v, Dano / 2);
            llevados.Clear();
        }

        bool Pared(float largo)
        {
            int n = Physics.RaycastNonAlloc(Pos + Vector3.up * 0.7f, dir, golpes, largo, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = golpes[i].collider;
                if (c is CharacterController || c.TryGetComponent<Infectado>(out _) || c.GetComponentInParent<SP.Actors.Soldier>() != null) continue;
                return true;
            }
            return false;
        }

        public override int Mitigar(int dano, Vector3 desde) =>
            Vector3.Dot(Plano(desde - Pos).normalized, Frente) > 0.7f ? Mathf.Max(1, dano / 4) : dano;

        public override void AlMorir() => Reiniciar();
        public override void Reiniciar() { cargando = false; llevados.Clear(); }
    }

    // 48: revolea un cascote recto y pesado. Revienta donde pega y deja escombros que frenan; una pared lo para.
    public sealed class LanzamientoDeEscombro : AtaqueZombi
    {
        const float Rapidez = 14f, Radio = 2.3f;
        static readonly Color Gris = new Color(0.55f, 0.55f, 0.57f);

        public override float Alcance => 12f;
        public override float Distancia => 8f;
        public override float Aviso => 1.3f;
        public override float Enfriamiento => 6f;

        public override void AlAvisar(Vector3 blanco) => SP.Vfx.Vfx.AvisoCircular(Suelo(blanco), Radio, Aviso + 0.6f, new Color(1f, 0.45f, 0.1f));

        public override void Iniciar(Vector3 blanco)
        {
            var desde = Pos + Vector3.up * 1.8f + Frente * 0.7f;
            var t = new Tiro { Pos = desde, Vel = (blanco - desde).normalized * Rapidez, Radio = 0.9f, Vida = 2f, Autor = Autor };
            t.AlChocar = (x, victima) => Reventar(x.Pos);
            CampoDeEfectos.Lanzar(t, null, Gris);
            var roca = KitDeEnemigo.Nodo(t.Dibujo.transform, "Roca", Vector3.zero);
            var m = KitDeEnemigo.Material("plaga_humo", Gris, 0.05f);
            KitDeEnemigo.Pieza(roca, "a", CuerpoPlaga.Caja(0.55f, 0.45f, 0.5f), m, Vector3.zero);
            KitDeEnemigo.Pieza(roca, "b", CuerpoPlaga.Caja(0.4f, 0.4f, 0.4f), m, new Vector3(0.12f, 0.1f, 0.08f), new Vector3(35f, 40f, 0f));
            t.AlPasar = (x, dt) => roca.localRotation *= Quaternion.Euler(420f * dt, 90f * dt, 0f);
        }

        void Reventar(Vector3 donde)
        {
            var suelo = Suelo(donde);
            var golpe = Zona(new Zona { Pos = suelo, Radio = Radio, Vida = 0.2f, Aspecto = Aspecto.Onda, Color = Gris });
            int dano = Dano;
            golpe.AlAlcanzar = (z, v) =>
            {
                if (!Vision.Libre(z.Pos + Vector3.up * 0.8f, v.transform.position + Vector3.up * 0.3f)) return;
                Danar(v, dano);
                Poner(v, EstadoV.Derribado, 0.6f);
            };
            Zona(new Zona
            {
                Pos = suelo, Radio = Radio * 0.8f, Vida = 4f, Aspecto = Aspecto.Bloques, Color = Gris,
                Estado = EstadoV.Lento, EstadoMag = 0.55f, EstadoSegundos = 0.5f
            });
            SP.Vfx.Vfx.Explosion(suelo + Vector3.up * 0.3f, 0.9f);
        }
    }

    // 49: levanta la pierna enorme y la descarga: una onda por el piso que derriba hasta 6 m.
    public sealed class PisadaSismica : AtaqueZombi
    {
        const float Radio = 6f;
        public override float Alcance => 5f;
        public override float Distancia => 3.5f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 7f;

        public override void AlAvisar(Vector3 blanco) => SP.Vfx.Vfx.AvisoCircular(Suelo(Pos), Radio, Aviso, new Color(1f, 0.45f, 0.1f));

        public override void Iniciar(Vector3 blanco)
        {
            Zona(new Zona
            {
                Forma = Forma.Anillo, Pos = Pos, Radio = Radio, Ancho = 1.2f, Vida = 0.8f, Dano = Dano, Aspecto = Aspecto.Onda,
                Color = new Color(0.4f, 0.37f, 0.35f), Estado2 = EstadoV.Derribado, EstadoSegundos = 1.3f
            });
            SP.Vfx.Vfx.Explosion(Pos + Frente * 0.4f + Vector3.up * 0.2f, 1f);
        }
    }

    // 50: barre con el latigo entre 2,7 y 8 m: corta y arranca el arma. Pegado al cuerpo no alcanza.
    public sealed class Latigazo : AtaqueZombi
    {
        const float Muerto = 3f, Largo = 5f, Barrido = 35f;
        public override float Alcance => 8f;
        public override float Distancia => 6f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 5f;
        public override bool SigueApuntando => true;
        public override bool Puede(float distancia, bool linea) => distancia >= Muerto && base.Puede(distancia, linea);

        public override void AlAvisar(Vector3 blanco) =>
            SP.Vfx.Vfx.AvisoCono(Pos, Plano(blanco - Pos), Alcance, Barrido * 2f, Aviso, new Color(0.9f, 0.2f, 0.4f));

        public override void Iniciar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            var dir = d.sqrMagnitude > 0.01f ? d.normalized : Frente;
            var centro = Pos;
            var inicio = Quaternion.Euler(0f, -Barrido, 0f) * dir;
            var zona = Zona(new Zona
            {
                Forma = Forma.Linea, Pos = centro + inicio * Muerto, Dir = inicio, Radio = Largo, Ancho = 1.5f, Vida = 0.4f, Dano = Dano,
                Aspecto = Aspecto.Onda, Color = new Color(0.9f, 0.2f, 0.4f), Estado = EstadoV.Sangrado, EstadoMag = 3f, EstadoSegundos = 3f
            });
            zona.AlPasar = (z, dt, objetivos) =>
            {
                z.Dir = Quaternion.Euler(0f, Mathf.Lerp(-Barrido, Barrido, (z.Reloj - z.Demora) / z.Vida), 0f) * dir;
                z.Pos = centro + z.Dir * Muerto;
            };
            zona.AlAlcanzar = (z, v) => Poner(v, EstadoV.Desarmado, 2.5f);
        }
    }
}
