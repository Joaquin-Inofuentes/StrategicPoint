using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Vida.Plaga
{
    [FamiliaVida("agarre", "zombis")]
    public sealed class FamiliaAgarre : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaAgarre.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            32 => new AbrazoConstrictor(),
            33 => new GargajoDeResina(),
            34 => new BrazosReptantes(),
            35 => new LlamadoHipnotico(),
            _ => new Molinete()
        };
    }

    // 31: clava las patas y hace girar el cuello como el aspa de un molino. Cerca del eje no llega: hay que meterse.
    public sealed class Molinete : AtaqueZombi
    {
        const float Eje = 3f, Largo = 8f, Ancho = 1.2f, Giro = 150f, Dura = 4f, Respiro = 1.5f;
        static readonly Color Rosa = new Color(0.9f, 0.2f, 0.4f);
        readonly Dictionary<SupervivienteZombi, float> golpeados = new Dictionary<SupervivienteZombi, float>();
        Zona aspa;

        public override float Alcance => 10f;
        public override float Enfriamiento => 8f;
        public override float Distancia => 8f;
        public override float Aviso => 1.2f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Eje + Largo, Aviso, Rosa);

        public override void Iniciar(Vector3 blanco)
        {
            golpeados.Clear();
            var eje = Pos;
            var inicio = Quaternion.Euler(0f, -110f, 0f) * Plano(blanco - Pos).normalized;
            aspa = Zona(new Zona { Forma = Forma.Linea, Pos = eje + inicio * Eje, Dir = inicio, Radio = Largo, Ancho = Ancho, Vida = Dura, Color = Rosa });
            aspa.AlPasar = (z, dt, objetivos) =>
            {
                var d = Quaternion.Euler(0f, Giro * (z.Reloj - z.Demora), 0f) * inicio;
                z.Dir = d; z.Pos = eje + d * Eje;
                for (int i = 0; i < objetivos.Count; i++)
                {
                    var o = objetivos[i];
                    if (o == null || !o.Salud.IsAlive || !z.Contiene(o.transform.position)) continue;
                    if (golpeados.TryGetValue(o, out var cuando) && z.Reloj - cuando < Respiro) continue;
                    golpeados[o] = z.Reloj;
                    Danar(o, Dano);
                    Poner(o, EstadoV.Lento, 1.2f, 0.5f);
                }
            };
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (aspa == null) return false;
            if (Yo.Fase != 2 || aspa.Terminada) { Soltar(); return false; }
            return true;
        }

        void Soltar() { if (aspa != null) aspa.Terminada = true; aspa = null; }
        public override void AlMorir() => Soltar();
        public override void Reiniciar() { Soltar(); golpeados.Clear(); }
    }

    // 32: se abalanza sobre donde estabas y, si te alcanza, se enrosca: sin moverte ni disparar. Solo un companero te libera
    // (haciendole dano o apartandolo); solo, afloja recien a los nueve segundos.
    public sealed class AbrazoConstrictor : AtaqueZombi
    {
        const float Salto = 0.3f, Apreton = 9f, DanoParaSoltar = 60f;
        static readonly Color Carne = new Color(0.9f, 0.2f, 0.4f);
        SupervivienteZombi presa;
        VistaAgarre.PoseViva pose;
        Vector3 desde, hasta, punto;
        float k, queda, resto, recibido;
        int zafadas;
        bool saltando;

        public override float Alcance => 5f;
        public override float Distancia => 3.5f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 7f;

        VistaAgarre.PoseViva Pose => pose ??= VistaAgarre.Viva(Yo.Cuerpo);

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Plano(blanco - Pos).magnitude, 1.4f, Aviso, Carne);

        public override void Iniciar(Vector3 blanco)
        {
            punto = Suelo(blanco); desde = Pos;
            var d = Plano(punto - desde);
            hasta = desde + d.normalized * Mathf.Max(0f, d.magnitude - VistaAgarre.LargoDelAbrazo(Ficha));
            k = 0f; saltando = true;
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (presa != null) return true;
            if (!saltando) return false;
            k = Mathf.Min(1f, k + dt / Salto);
            Llevar(Vector3.Lerp(desde, hasta, k));
            if (k < 1f) return true;
            saltando = false;
            var v = MasCercano(punto, 1.1f);
            if (v == null || !v.EnPie || !v.Agarrable || !Vision.Libre(Pos + Vector3.up, v.transform.position)) return false;
            presa = v; queda = Apreton; resto = recibido = 0f; zafadas = v.Zafadas;   // si se suelta forcejeando, afloja
            v.Agarrado(Yo);
            // Se acomoda para que la presa quede en el centro de los anillos.
            var hacia = Plano(v.transform.position - Pos);
            if (hacia.sqrMagnitude > 0.01f) T.rotation = Quaternion.LookRotation(hacia);
            Llevar(Suelo(v.transform.position) - Frente * VistaAgarre.LargoDelAbrazo(Ficha));
            return true;
        }

        void Llevar(Vector3 p)
        {
            if (NavMesh.SamplePosition(p, out var h, 0.6f, NavMesh.AllAreas)) p = h.position;
            if (Vision.Libre(Pos + Vector3.up * 0.5f, p + Vector3.up * 0.5f)) T.position = p;
        }

        public override void Paso(float dt)
        {
            if (presa == null)
            {
                if (Pose.Valor > 0f) Pose.Valor = Mathf.Max(0f, Pose.Valor - dt / 0.4f);
                return;
            }
            queda -= dt;
            // Apartado de un empujon (o la presa arrastrada lejos) tambien se suelta.
            bool apartado = DistPlana(presa.transform.position, Pos) > VistaAgarre.LargoDelAbrazo(Ficha) + 1f;
            if (queda <= 0f || apartado || presa.Zafadas != zafadas || !presa.EnPie || !presa.Salud.IsAlive || recibido >= DanoParaSoltar) { Soltar(); return; }
            Pose.Valor = Mathf.Min(1f, Pose.Valor + dt / 0.3f);
            Poner(presa, EstadoV.Pegado, 0.2f);
            Poner(presa, EstadoV.Desarmado, 0.2f);
            Poner(presa, EstadoV.SinCuracion, 0.2f);
            resto += Dano * dt; int n = (int)resto; if (n > 0) { resto -= n; Danar(presa, n); }
        }

        public override void AlHerido(int dano) { if (presa != null) recibido += dano; }

        void Soltar()
        {
            if (presa != null) { presa.Soltado(Yo); Yo.Recarga = Enfriamiento; }
            presa = null;
        }

        public override void AlMorir() { Soltar(); saltando = false; Pose.Valor = 0f; }
        public override void Reiniciar() { if (presa != null) presa.Soltado(Yo); presa = null; saltando = false; Pose.Valor = 0f; }
    }

    // 33: escupe por elevacion un charco de resina que pega los pies. Su nudo es un blanco: reventarlo deshace el charco.
    public sealed class GargajoDeResina : AtaqueZombi
    {
        const float Vuelo = 0.75f, Gravedad = 13f, Radio = 2.2f, Dura = 7f;
        static readonly Color Ambar = new Color(1f, 0.74f, 0.2f);

        public override float Alcance => 10f;
        public override float Distancia => 7f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 10f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(new Vector3(blanco.x, CampoDeEfectos.Piso, blanco.z), Radio, Aviso + Vuelo, Ambar);

        public override void Iniciar(Vector3 blanco)
        {
            var meta = new Vector3(blanco.x, CampoDeEfectos.Piso, blanco.z);
            var desde = Pos + Vector3.up * (Ficha.Alto * 0.9f) + Frente * 0.4f;
            CampoDeEfectos.Lanzar(new Tiro
            {
                Pos = desde, Vel = CampoDeEfectos.Arco(desde, meta, Vuelo, Gravedad), Gravedad = Gravedad, Autor = Autor, Radio = 0f, Vida = Vuelo + 0.4f,
                AlChocar = (t, v) => Charco(meta)
            }, CuerpoPlaga.Esfera(0.28f), Ambar);
        }

        void Charco(Vector3 donde)
        {
            var zona = Zona(new Zona { Pos = donde, Radio = Radio, Vida = Dura, DanoPorSegundo = Dano, Estado = EstadoV.Pegado, EstadoSegundos = 0.35f, Color = Ambar });
            var haciaMi = Plano(Pos - donde);
            haciaMi = haciaMi.sqrMagnitude > 0.01f ? haciaMi.normalized : Vector3.forward;
            var nudo = ObjetoPlaga.Crear(donde + haciaMi * 1.4f, 70, 0.3f, CuerpoPlaga.Esfera(0.3f), Ambar, Dura, Autor);
            var m = nudo.Modelo_;
            var resina = KitDeEnemigo.Material("plaga_hongo", new Color(0.72f, 0.46f, 0.14f), 0.2f);
            for (int i = 0; i < 7; i++)
            {
                var q = Quaternion.Euler(0f, i * 51.4f, 0f);
                KitDeEnemigo.Pieza(m, "hebra", MallaProcedural.TroncoDeCono(0.09f, 0.02f, 0.7f, 5), resina, q * new Vector3(0f, 0.15f, 0.38f), new Vector3(75f, i * 51.4f, 0f));
            }
            nudo.AlTerminar = (o, roto) => zona.Terminada = true;
        }
    }

    // 34: se saca los dos brazos, que reptan hasta los tobillos: uno frena, los dos clavan al piso. A tiros se revientan.
    public sealed class BrazosReptantes : AtaqueZombi
    {
        const float Rapidez = 2.6f, Dura = 9f;
        static readonly Color Carne = new Color(0.9f, 0.2f, 0.4f);
        readonly ObjetoPlaga[] brazos = new ObjetoPlaga[2];
        readonly bool[] prendido = new bool[2];
        VistaAgarre.PoseViva pose;

        public override float Alcance => 9f;
        public override float Distancia => 6f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 11f;
        public override bool Puede(float distancia, bool linea) => brazos[0] == null && brazos[1] == null && base.Puede(distancia, linea);

        VistaAgarre.PoseViva Pose => pose ??= VistaAgarre.Viva(Yo.Cuerpo);

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Plano(blanco - Pos).magnitude, 1.6f, Aviso, Carne);

        public override void Iniciar(Vector3 blanco)
        {
            var presa = MasCercano(blanco, 2.5f) ?? MasCercano(Pos, Alcance);
            if (presa == null) return;
            var costado = Vector3.Cross(Vector3.up, Frente);
            for (int i = 0; i < 2; i++) Soltar(i, Suelo(Pos + Frente * 0.4f + costado * (i == 0 ? -0.6f : 0.6f)), presa);
        }

        void Soltar(int n, Vector3 donde, SupervivienteZombi presa)
        {
            var o = ObjetoPlaga.Crear(donde, 40, 0.18f, CuerpoPlaga.Esfera(0.14f), Carne, Dura, Autor);
            var m = o.Modelo_;
            var piel = KitDeEnemigo.Material("plaga_" + ColorUtility.ToHtmlStringRGB(new Color(0.55f, 0.42f, 0.52f)), new Color(0.55f, 0.42f, 0.52f), 0.25f);
            var hueso = KitDeEnemigo.Material("plaga_hueso", new Color(0.86f, 0.82f, 0.68f), 0.4f);
            // Antebrazo que arrastra, mano por delante y dedos que caminan.
            KitDeEnemigo.Pieza(m, "antebrazo", MallaProcedural.TroncoDeCono(0.07f, 0.1f, 0.6f, 7), piel, new Vector3(0f, 0.13f, -0.3f), new Vector3(90f, 0f, 0f));
            KitDeEnemigo.Pieza(m, "mano", CuerpoPlaga.Caja(0.24f, 0.09f, 0.2f), piel, new Vector3(0f, 0.11f, 0.1f));
            var dedos = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                dedos[i] = KitDeEnemigo.Nodo(m, "dedo", new Vector3((i - 1.5f) * 0.075f, 0.11f, 0.2f));
                KitDeEnemigo.Pieza(dedos[i], "d", MallaProcedural.TroncoDeCono(0.028f, 0.006f, 0.24f, 5), hueso, new Vector3(0f, -0.02f, 0.11f), new Vector3(100f, 0f, 0f));
            }
            brazos[n] = o; prendido[n] = false;
            Pose.Valor = Mathf.RoundToInt(Pose.Valor) | (1 << n);
            var mia = Pose;
            float resto = 0f, antes = 0f;
            int dano = Dano, autor = Autor;
            o.AlPasarObjeto = (yo, objetivos) =>
            {
                float dt = yo.Reloj_ - antes; antes = yo.Reloj_;
                if (presa == null || !presa.Salud.IsAlive) { yo.Terminar(); return; }
                var d = Plano(presa.transform.position - yo.transform.position);
                for (int i = 0; i < 4; i++) dedos[i].localRotation = Quaternion.Euler(28f * Mathf.Sin(yo.Reloj_ * (prendido[n] ? 7f : 15f) + i * 1.6f), 0f, 0f);
                if (!prendido[n] && d.magnitude < 0.6f) prendido[n] = true;
                if (!prendido[n])
                {
                    yo.Velocidad_ = d.normalized * Rapidez;
                    yo.transform.rotation = Quaternion.LookRotation(d);
                    return;
                }
                // Prendido al tobillo: va con la presa.
                yo.Velocidad_ = Vector3.zero;
                var tobillo = presa.transform.position + presa.transform.right * (n == 0 ? -0.25f : 0.25f);
                yo.transform.position = new Vector3(tobillo.x, yo.transform.position.y, tobillo.z);
                yo.transform.rotation = presa.transform.rotation * Quaternion.Euler(-35f, 0f, 0f);
                EstadosDeVictima.Aplicar(presa, EstadoV.Lento, 0.3f, 0.45f, autor);
                if (prendido[1 - n]) EstadosDeVictima.Aplicar(presa, EstadoV.Pegado, 0.3f, 1f, autor);
                resto += dano * dt; int x = (int)resto; if (x > 0) { resto -= x; EstadosDeVictima.Danar(presa, x, autor); }
            };
            o.AlTerminar = (x, roto) =>
            {
                if (brazos[n] != x) return;
                brazos[n] = null; prendido[n] = false;
                mia.Valor = Mathf.RoundToInt(mia.Valor) & ~(1 << n);   // le vuelve a crecer
            };
        }

        public override void Reiniciar()
        {
            for (int i = 0; i < 2; i++) { if (brazos[i] != null) brazos[i].Terminar(); brazos[i] = null; prendido[i] = false; }
            Pose.Valor = 0f;
        }
    }

    // 35: canal de cuatro segundos que te hace caminar hacia el. Se corta si deja de verte.
    public sealed class LlamadoHipnotico : AtaqueZombi
    {
        const float Dura = 4.5f;
        static readonly Color Trance = new Color(0.78f, 0.22f, 0.95f);
        readonly GameObject[] aros = new GameObject[4];
        SupervivienteZombi presa;
        VistaAgarre.PoseViva pose;
        float queda, resto;

        public override float Alcance => 10f;
        public override float Distancia => 7f;
        public override float Aviso => 1.3f;
        public override float Enfriamiento => 9f;
        public override bool SigueApuntando => true;

        VistaAgarre.PoseViva Pose => pose ??= VistaAgarre.Viva(Yo.Cuerpo);

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Plano(blanco - Pos).magnitude, 0.6f, Aviso, Trance);

        public override void Iniciar(Vector3 blanco)
        {
            var v = MasCercano(blanco, 1.5f);
            if (v == null || !Ve(v)) return;
            presa = v; queda = Dura; resto = 0f;
            var mat = KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(Trance), Trance * 0.55f, 0.7f, 0f, Trance * 1.4f);
            for (int i = 0; i < aros.Length; i++)
            {
                aros[i] = new GameObject("AroDeTrance");
                KitDeEnemigo.Pieza(aros[i].transform, "a", MallaProcedural.Anillo(0.45f, 0.06f, 20), mat, Vector3.zero, new Vector3(90f, 0f, 0f));
            }
        }

        bool Ve(SupervivienteZombi v) => Vision.Libre(Pos + Vector3.up, v.transform.position);

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (presa == null) return false;
            Yo.Mirar(presa.transform.position - Pos, dt);
            return true;
        }

        public override void Paso(float dt)
        {
            if (presa == null) return;
            queda -= dt;
            if (queda <= 0f || !presa.Salud.IsAlive || !Ve(presa)) { Cortar(); return; }
            Pose.Valor = Mathf.Min(1f, Pose.Valor + dt / 0.25f);
            Poner(presa, EstadoV.Atraido, 0.2f, 0.8f, Pos);
            resto += Dano * dt; int n = (int)resto; if (n > 0) { resto -= n; Danar(presa, n); }
            // Los aros viajan de la presa al ojo, cerrandose: se ve quien llama a quien.
            Vector3 ojo = Boca + Vector3.up * 0.25f, lejos = presa.transform.position + Vector3.up * 0.5f;
            for (int i = 0; i < aros.Length; i++)
            {
                if (aros[i] == null) continue;
                float k = Mathf.Repeat((Dura - queda) * 0.9f + i / (float)aros.Length, 1f);
                aros[i].transform.position = Vector3.Lerp(lejos, ojo, k);
                var dir = ojo - lejos;
                if (dir.sqrMagnitude > 0.01f) aros[i].transform.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, 0f, k * 180f);
                aros[i].transform.localScale = Vector3.one * (1.2f - 0.8f * k);
            }
        }

        void Cortar()
        {
            presa = null; queda = 0f;
            Pose.Valor = 0f;
            for (int i = 0; i < aros.Length; i++) { CampoDeEfectos.Destruir(aros[i]); aros[i] = null; }
        }

        public override void AlMorir() => Cortar();
        public override void Reiniciar() => Cortar();
    }
}
