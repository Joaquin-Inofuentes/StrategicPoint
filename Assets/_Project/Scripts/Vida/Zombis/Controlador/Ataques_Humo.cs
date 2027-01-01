using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Vida.Plaga
{
    [FamiliaVida("humo", "zombis")]
    public sealed class FamiliaHumo : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaHumo.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            7 => new AlientoAsfixiante(),
            8 => new EstelaDeCeniza(),
            9 => new RociadaDeOxido(),
            10 => new OndaDeMiasma(),
            _ => new NubeFumigena()
        };
    }

    // 6: nube de 6 m por 12 s entre el y el blanco: no se puede apuntar a traves; adentro se ve mal.
    public sealed class NubeFumigena : AtaqueZombi
    {
        public override float Alcance => 14f;
        public override float Enfriamiento => 14f;
        public override float Distancia => 7f;

        public override void Iniciar(Vector3 blanco) =>
            Zona(new Zona
            {
                Pos = Suelo(Vector3.Lerp(Pos, blanco, 0.6f)), Radio = 6f, Vida = 12f, Aspecto = Aspecto.Nube, TapaVision = true,
                Estado = EstadoV.Tinta, EstadoSegundos = 0.6f, DanoPorSegundo = Dano, Color = new Color(0.45f, 0.44f, 0.43f)
            });
    }

    // 7: bocanada pesada sobre el blanco que se le arrastra 3 s y se asienta: adentro casi no se camina y falta el aire.
    public sealed class AlientoAsfixiante : AtaqueZombi
    {
        const float Radio = 3.2f, Persigue = 3f;
        static readonly Color Gas = new Color(0.62f, 0.6f, 0.16f);
        public override float Alcance => 8f;
        public override float Distancia => 5.5f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 11f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), Radio, Aviso, Gas);

        public override void Iniciar(Vector3 blanco)
        {
            var z = Zona(new Zona
            {
                Pos = Suelo(blanco), Radio = Radio, Vida = 8f, Aspecto = Aspecto.Nube, Color = Gas,
                Estado = EstadoV.Lento, EstadoMag = 0.45f, EstadoSegundos = 0.8f, DanoPorSegundo = Dano
            });
            z.AlPasar = (zona, dt, objetivos) =>
            {
                zona.Velocidad = Vector3.zero;
                if (zona.Reloj > Persigue) return;
                var v = MasCercano(zona.Pos, 8f);
                if (v == null) return;
                var d = Plano(v.transform.position - zona.Pos);
                if (d.sqrMagnitude > 0.09f) zona.Velocidad = d.normalized * 0.8f;
            };
        }
    }

    // 8: carga recta que atraviesa al blanco dejando una estela de ceniza ardiente. La estela lo tapa: por detras las balas entran poco.
    public sealed class EstelaDeCeniza : AtaqueZombi
    {
        const float Rapidez = 10f, Ancho = 2.4f, Queda = 5f;
        static readonly Color Ceniza = new Color(0.4f, 0.37f, 0.35f);
        static readonly RaycastHit[] golpes = new RaycastHit[16];

        Zona estela;
        Transform puffs;
        Vector3 dir;
        float resta, recorrido, proximaPantalla;
        bool cargando;
        readonly List<SupervivienteZombi> atropellados = new List<SupervivienteZombi>();

        public override float Alcance => 11f;
        public override float Distancia => 7f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 9f;

        public override void Reiniciar() { cargando = false; estela = null; puffs = null; atropellados.Clear(); }
        public override void AlMorir() => cargando = false;

        public override void AlAvisar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, d, Mathf.Min(d.magnitude + 4f, 13f), Ancho, Aviso, new Color(1f, 0.45f, 0.1f));
        }

        public override void Iniciar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            dir = d.sqrMagnitude > 0.01f ? d.normalized : Frente;
            resta = Mathf.Min(d.magnitude + 4f, 13f); recorrido = 0f; proximaPantalla = 1f; cargando = true; atropellados.Clear();
            T.rotation = Quaternion.LookRotation(dir);
            estela = Zona(new Zona
            {
                Forma = Forma.Linea, Pos = Pos, Dir = dir, Radio = 0.3f, Ancho = Ancho, Vida = resta / Rapidez + Queda, Aspecto = Aspecto.Nada, Color = Ceniza,
                Estado = EstadoV.Quemado, EstadoMag = 4f, EstadoSegundos = 1.5f, Estado2 = EstadoV.Tinta
            });
            puffs = ArmarPuffs(estela, resta);
        }

        // La estela crece con la carrera: los copos ya estan puestos y se van encendiendo.
        static Transform ArmarPuffs(Zona z, float largo)
        {
            var raiz = new GameObject("Zona_Estela");
            KitDeEnemigo.Nodo(raiz.transform, "Borde", Vector3.zero);
            var relleno = KitDeEnemigo.Nodo(raiz.transform, "Relleno", Vector3.zero);
            var gris = KitDeEnemigo.Material("plaga_estela_ceniza", new Color(0.33f, 0.31f, 0.3f), 0.02f);
            var brasa = KitDeEnemigo.Material("plaga_estela_brasa", new Color(0.7f, 0.25f, 0.05f), 0.4f, 0f, new Color(1.4f, 0.45f, 0.08f));
            var malla = MallaProcedural.Capsula(0.45f, 0.9f, 8, 2);
            var chispa = MallaProcedural.Caja(new Vector3(0.12f, 0.04f, 0.18f));
            int n = Mathf.CeilToInt(largo / 0.55f);
            for (int i = 0; i < n; i++)
            {
                float x = Mathf.Sin(i * 2.39996f) * Ancho * 0.3f;
                var copo = KitDeEnemigo.Nodo(relleno, "c", new Vector3(x, 0f, i * 0.55f));
                KitDeEnemigo.Pieza(copo, "h", malla, gris, new Vector3(0f, 0.35f + (i % 3) * 0.38f, 0f), null, Vector3.one * (0.75f + (i % 4) * 0.17f));
                KitDeEnemigo.Pieza(copo, "b", chispa, brasa, new Vector3(-x * 0.8f, 0.05f, 0.1f), new Vector3(0f, i * 67f, 0f));
                copo.gameObject.SetActive(false);
            }
            z.Dibujo = raiz;
            z.Aspecto = Aspecto.Nube;
            raiz.transform.SetPositionAndRotation(z.Pos, Quaternion.LookRotation(z.Dir));
            return relleno;
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (!cargando) return false;
            if (Yo.Fase != 2) { cargando = false; return false; }
            float paso = Mathf.Min(Rapidez * dt, resta);
            if (Pared(paso + 0.5f)) { cargando = false; return false; }
            var nueva = Pos + dir * paso;
            if (NavMesh.SamplePosition(nueva, out var h, 0.6f, NavMesh.AllAreas)) nueva = h.position;
            T.position = nueva;
            resta -= paso; recorrido += paso;
            if (estela != null && !estela.Terminada)
            {
                estela.Radio = recorrido;
                if (puffs != null) for (int i = 0; i < puffs.childCount && i * 0.55f <= recorrido - 0.5f; i++) puffs.GetChild(i).gameObject.SetActive(true);
            }
            if (recorrido >= proximaPantalla)
            {
                proximaPantalla += 2.5f;
                Zona(new Zona { Pos = Pos - dir * 1f, Radio = 1.4f, Vida = Queda, Aspecto = Aspecto.Nada, TapaVision = true });
            }
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var v = Objetivos[i];
                if (v == null || !v.Salud.IsAlive || DistPlana(v.transform.position, Pos) > 1.3f || atropellados.Contains(v)) continue;
                atropellados.Add(v);
                Danar(v, Dano);
                Poner(v, EstadoV.Derribado, 0.8f);
                var lado = Vector3.Cross(Vector3.up, dir);
                v.Arrastrar(lado * (Vector3.Dot(v.transform.position - Pos, lado) < 0f ? -1.2f : 1.2f));
            }
            if (resta <= 0.001f) cargando = false;
            return true;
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

        // Por detras, a traves de la estela, se le acierta poco: hay que tirarle de frente.
        public override int Mitigar(int dano, Vector3 desde) =>
            estela != null && !estela.Terminada && Vector3.Dot(Plano(desde - Pos), Frente) < 0f ? Mathf.Max(1, dano * 2 / 5) : dano;
    }

    // 9: chorro de herrumbre en cono: el arma se traba (cadencia a la mitad) por varios segundos.
    public sealed class RociadaDeOxido : AtaqueZombi
    {
        const float Largo = 9f, Angulo = 42f;
        static readonly Color Oxido = new Color(0.72f, 0.33f, 0.08f);
        public override float Alcance => 8f;
        public override float Distancia => 6f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 10f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCono(Pos, Plano(blanco - Pos), Largo, Angulo, Aviso, Oxido);

        public override void Iniciar(Vector3 blanco) =>
            Zona(new Zona
            {
                Forma = Forma.Cono, Pos = Pos, Dir = Plano(blanco - Pos), Radio = Largo, Angulo = Angulo, Vida = 3.5f, Aspecto = Aspecto.Nube, Color = Oxido,
                Dano = Dano, Estado = EstadoV.ArmaTrabada, EstadoSegundos = 5f
            });
    }

    // 10: anillo de miasma que se abre desde el: quien lo cruza no puede curarse por 10 s.
    public sealed class OndaDeMiasma : AtaqueZombi
    {
        const float Radio = 8f;
        const int Copos = 28;
        static readonly Color Miasma = new Color(0.5f, 0.2f, 0.66f);
        public override float Alcance => 6.5f;
        public override float Distancia => 5f;
        public override float Aviso => 1.3f;
        public override float Enfriamiento => 13f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Radio, Aviso, Miasma);

        public override void Iniciar(Vector3 blanco)
        {
            var z = Zona(new Zona
            {
                Forma = Forma.Anillo, Pos = Pos, Radio = Radio, Ancho = 1.4f, Vida = 2.8f, Aspecto = Aspecto.Onda, Color = Miasma,
                Dano = Dano, Estado = EstadoV.SinCuracion, EstadoSegundos = 10f
            });
            var copos = new Transform[Copos];
            var mat = KitDeEnemigo.Material("plaga_onda_miasma", new Color(0.32f, 0.2f, 0.38f), 0.05f, 0f, Miasma * 0.25f);
            var malla = MallaProcedural.Capsula(0.45f, 0.9f, 8, 2);
            for (int i = 0; i < Copos; i++) copos[i] = KitDeEnemigo.Pieza(z.Dibujo.transform, "m", malla, mat, Vector3.zero).transform;
            z.AlPasar = (zona, dt, objetivos) =>
            {
                float r = zona.RadioDeOnda;
                for (int i = 0; i < copos.Length; i++)
                {
                    float a = i * Mathf.PI * 2f / copos.Length;
                    copos[i].localPosition = new Vector3(Mathf.Sin(a) * r, 0.3f + (i % 3) * 0.28f + 0.1f * Mathf.Sin(zona.Reloj * 7f + i), Mathf.Cos(a) * r);
                    copos[i].localScale = Vector3.one * (0.6f + 0.25f * (i % 2) + 0.2f * Mathf.Sin(zona.Reloj * 5f + i * 1.7f));
                }
            };
        }
    }
}
