using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("invocacion", "zombis")]
    public sealed class FamiliaInvocacion : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaInvocacion.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            42 => new PuestaDeHuevos(),
            43 => new Marionetas(),
            44 => new CriaArrojada(),
            45 => new BilisMarcadora(),
            _ => new EnjambreSuelto()
        };
    }

    // Lo comun de lo que se invoca: piezas con los materiales de la plaga y muñequitos armados sobre un ObjetoPlaga.
    public abstract class AtaqueDeInvocacion : AtaqueZombi
    {
        protected static readonly Color Ambar = new Color(1f, 0.74f, 0.2f), Violeta = new Color(0.66f, 0.3f, 0.85f);
        protected static readonly Color Brasa = new Color(1f, 0.25f, 0.05f), Bilis = new Color(0.55f, 1f, 0.1f);

        protected static Material Luz(Color c) => KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(c), c * 0.55f, 0.7f, 0f, c * 1.4f);
        protected static Material Oscuro => KitDeEnemigo.Material("plaga_oscuro", new Color(0.09f, 0.08f, 0.08f), 0.15f);
        protected static Material Hueso => KitDeEnemigo.Material("plaga_hueso", new Color(0.86f, 0.82f, 0.68f), 0.4f);
        protected static Material Cruda => KitDeEnemigo.Material("plaga_bofe", new Color(0.5f, 0.27f, 0.31f), 0.55f);
        protected static Material Cascara => KitDeEnemigo.Material("plaga_huevo", new Color(0.82f, 0.72f, 0.66f), 0.75f);
        protected static Material Carne => KitDeEnemigo.Material("plaga_larva", new Color(0.95f, 0.5f, 0.55f), 0.6f);

        protected static void Parte(Transform padre, Mesh malla, Material mat, Vector3 pos, Vector3? giro = null) => KitDeEnemigo.Pieza(padre, "a", malla, mat, pos, giro);

        // Un zombi chico: cabeza, ojos y cuatro miembros con pivote (brazos 0-1, piernas 2-3) para animarlos.
        protected static Transform[] Munequito(Transform m, float alto, Material piel, Color ojos)
        {
            var miembros = new Transform[4];
            Parte(m, CuerpoPlaga.Caja(alto * 0.26f, alto * 0.34f, alto * 0.18f), piel, new Vector3(0f, alto * 0.55f, 0f));
            Parte(m, CuerpoPlaga.Esfera(alto * 0.15f), piel, new Vector3(0f, alto * 0.87f, alto * 0.03f));
            for (int s = -1; s <= 1; s += 2)
                Parte(m, CuerpoPlaga.Esfera(alto * 0.035f), Luz(ojos), new Vector3(s * alto * 0.06f, alto * 0.9f, alto * 0.17f));
            for (int i = 0; i < 4; i++)
            {
                float lado = i % 2 == 0 ? -1f : 1f; bool brazo = i < 2;
                miembros[i] = KitDeEnemigo.Nodo(m, "Miembro" + i, new Vector3(lado * alto * (brazo ? 0.18f : 0.08f), alto * (brazo ? 0.68f : 0.4f), 0f));
                Parte(miembros[i], CuerpoPlaga.Caja(alto * 0.08f, alto * (brazo ? 0.34f : 0.4f), alto * 0.08f), brazo ? piel : Oscuro, new Vector3(0f, -alto * (brazo ? 0.17f : 0.2f), 0f));
            }
            return miembros;
        }

        protected static void Andar(Transform[] m, float t, bool garras)
        {
            float s = Mathf.Sin(t * 9f);
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? 1f : -1f;
                m[i].localRotation = Quaternion.Euler(garras ? -95f - 45f * s * lado : -70f + 20f * s * lado, 0f, 0f);
                m[i + 2].localRotation = Quaternion.Euler(30f * s * lado, 0f, 0f);
            }
        }

        // El vivo mas cercano a lo invocado (no al zombi).
        protected static SupervivienteZombi Presa(IReadOnlyList<SupervivienteZombi> objetivos, Vector3 donde, float radio)
        {
            SupervivienteZombi mejor = null; float md = radio;
            for (int i = 0; i < objetivos.Count; i++)
            {
                var v = objetivos[i];
                if (v == null || !v.Salud.IsAlive) continue;
                float d = DistPlana(v.transform.position, donde);
                if (d < md) { md = d; mejor = v; }
            }
            return mejor;
        }

        // Camina hasta la presa; true si ya la tiene a mano.
        protected static bool Perseguir(ObjetoPlaga o, SupervivienteZombi presa, float rapidez)
        {
            if (presa == null) { o.Velocidad_ = Vector3.zero; return false; }
            var d = Plano(presa.transform.position - o.transform.position);
            if (d.sqrMagnitude > 0.001f) o.transform.rotation = Quaternion.LookRotation(d);
            bool cerca = d.magnitude < 0.9f;
            o.Velocidad_ = cerca ? Vector3.zero : d.normalized * rapidez;
            return cerca;
        }
    }

    // 41: suelta una nube de avispas que persigue 8 s: pica y sacude la mira. Es mas lenta que un superviviente; humo y fuego la deshacen.
    public sealed class EnjambreSuelto : AtaqueDeInvocacion
    {
        const float Radio = 1.2f, Segundos = 8f, Rapidez = 3.4f;
        const int Bichos = 24;

        public override float Alcance => 11f;
        public override float Distancia => 6f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 12f;

        public override void AlAvisar(Vector3 blanco) => SP.Vfx.Vfx.AvisoCircular(Pos, Radio, Aviso, Ambar);

        public override void Iniciar(Vector3 blanco)
        {
            var z = Zona(new Zona
            {
                Pos = Suelo(Pos + Frente * 0.6f), Radio = Radio, Vida = Segundos, Aspecto = Aspecto.Nada, Color = Ambar,
                DanoPorSegundo = Dano, Estado = EstadoV.MiraSacudida, EstadoSegundos = 0.5f
            });
            var nube = new GameObject("Zona_Enjambre");
            var borde = KitDeEnemigo.Nodo(nube.transform, "Borde", Vector3.zero);
            var relleno = KitDeEnemigo.Nodo(nube.transform, "Relleno", Vector3.zero);
            KitDeEnemigo.Pieza(borde, "a", MallaProcedural.Anillo(Radio, 0.05f, 24), Luz(Ambar), new Vector3(0f, 0.05f, 0f));
            var bichos = new Transform[Bichos];
            var cuerpo = CuerpoPlaga.Caja(0.07f, 0.06f, 0.12f); var ala = CuerpoPlaga.Caja(0.17f, 0.012f, 0.05f);
            for (int i = 0; i < Bichos; i++)
            {
                var b = KitDeEnemigo.Nodo(relleno, "Avispa", Vector3.zero);
                bichos[i] = KitDeEnemigo.Nodo(b, "Vuelo", Vector3.zero);
                Parte(bichos[i], cuerpo, i % 3 == 0 ? Luz(Ambar) : Oscuro, Vector3.zero);
                Parte(bichos[i], ala, Hueso, new Vector3(0f, 0.04f, 0f));
            }
            nube.transform.position = z.Pos;
            z.Dibujo = nube;
            z.AlPasar = (zona, dt, objetivos) =>
            {
                for (int i = 0; i < Bichos; i++)
                {
                    float a = zona.Reloj * (4f + 0.37f * (i % 5)) + i * 2.39996f, r = Radio * (0.25f + 0.11f * (i % 7));
                    bichos[i].localPosition = new Vector3(Mathf.Cos(a) * r, 1.1f + 0.6f * Mathf.Sin(a * 1.7f + i), Mathf.Sin(a) * r);
                    bichos[i].localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 30f * Mathf.Sin(zona.Reloj * 40f + i));
                }
                var presa = Presa(objetivos, zona.Pos, 30f);
                var d = presa == null ? Vector3.zero : Plano(presa.transform.position - zona.Pos);
                zona.Velocidad = d.sqrMagnitude > 0.06f ? d.normalized * Rapidez : Vector3.zero;
                // Meterla en humo o fuego la dispersa.
                for (int i = 0; i < CampoDeEfectos.Zonas.Count; i++)
                {
                    var otra = CampoDeEfectos.Zonas[i];
                    if (otra != zona && otra.Activa && (otra.TapaVision || otra.Aspecto == Aspecto.Fuego) && otra.Contiene(zona.Pos)) { zona.Terminada = true; return; }
                }
            };
        }
    }

    // 42: pone tres huevos entre ella y el blanco; a los 5 s eclosionan en larvas que muerden y traban las piernas. Rotos a tiros, nada.
    public sealed class PuestaDeHuevos : AtaqueDeInvocacion
    {
        public const float SegundosDeEclosion = 5f, VidaDeLarva = 8f;

        public override float Alcance => 10f;
        public override float Distancia => 6.5f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 13f;

        public override void Iniciar(Vector3 blanco)
        {
            var hacia = Plano(blanco - Pos).normalized;
            if (hacia == Vector3.zero) hacia = Frente;
            var lado = Vector3.Cross(Vector3.up, hacia);
            float medio = Mathf.Max(1.5f, DistPlana(blanco, Pos) * 0.45f);
            for (int i = -1; i <= 1; i++) Huevo(Suelo(Pos + hacia * (medio - Mathf.Abs(i) * 0.7f) + lado * (i * 1.8f)), i + 1);
        }

        void Huevo(Vector3 donde, int n)
        {
            var huevo = ObjetoPlaga.Crear(donde, 35, 0.32f, CuerpoPlaga.Esfera(0.3f), Ambar, SegundosDeEclosion + n * 0.3f, Autor);
            var m = huevo.transform.Find("Modelo");
            var cascara = m.Find("p");
            cascara.GetComponent<MeshRenderer>().sharedMaterial = Cascara;
            cascara.localScale = new Vector3(1f, 1.35f, 1f);
            for (int i = 0; i < 5; i++)
            {
                var q = Quaternion.Euler(0f, i * 72f, 0f);
                Parte(m, CuerpoPlaga.Esfera(0.09f), Luz(Ambar), q * new Vector3(0f, 0.34f + 0.09f * (i % 2), 0.27f));
                Parte(m, CuerpoPlaga.Cono(0.07f, 0.01f, 0.4f, 5), Carne, q * new Vector3(0f, 0.04f, 0.33f), new Vector3(78f, i * 72f, 0f));
            }
            var aro = Zona(new Zona { Pos = donde, Radio = 0.7f, Vida = 20f, Aspecto = Aspecto.Onda, Color = Ambar });
            float mecha = huevo.Segundos;
            int dano = Dano, autor = Autor;
            huevo.AlPasarObjeto = (o, objetivos) =>
            {
                float k = Mathf.Clamp01(o.Reloj_ / mecha);
                m.localScale = Vector3.one * (0.8f + 0.35f * k + 0.12f * k * Mathf.Sin(o.Reloj_ * (5f + 20f * k)));
                m.localRotation = Quaternion.Euler(0f, 0f, 14f * k * k * Mathf.Sin(o.Reloj_ * 17f));
            };
            huevo.AlTerminar = (o, roto) =>
            {
                aro.Terminada = true;
                if (!roto) Larva(o.transform.position, dano, autor);
            };
        }

        static void Larva(Vector3 donde, int dano, int autor)
        {
            var larva = ObjetoPlaga.Crear(donde, 25, 0.2f, CuerpoPlaga.Esfera(0.18f), Ambar, VidaDeLarva, autor);
            var m = larva.transform.Find("Modelo");
            m.Find("p").GetComponent<MeshRenderer>().sharedMaterial = Carne;
            var anillos = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                anillos[i] = KitDeEnemigo.Nodo(m, "Anillo", new Vector3(0f, 0.16f - 0.025f * i, -0.19f * (i + 1)));
                Parte(anillos[i], CuerpoPlaga.Esfera(0.16f - 0.035f * i), i % 2 == 0 ? Cruda : Carne, Vector3.zero);
            }
            for (int s = -1; s <= 1; s += 2) Parte(m, CuerpoPlaga.Cono(0.045f, 0.004f, 0.2f, 5), Hueso, new Vector3(s * 0.08f, 0.14f, 0.21f), new Vector3(90f, -s * 20f, 0f));
            float proxima = 0f;
            larva.AlPasarObjeto = (o, objetivos) =>
            {
                for (int i = 0; i < anillos.Length; i++)
                    anillos[i].localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(o.Reloj_ * 11f - i * 1.6f));
                var presa = Presa(objetivos, o.transform.position, 14f);
                if (!Perseguir(o, presa, 2.4f) || o.Reloj_ < proxima) return;
                proxima = o.Reloj_ + 1f;
                EstadosDeVictima.Danar(presa, dano, autor);
                EstadosDeVictima.Aplicar(presa, EstadoV.Lento, 1.4f, 0.65f, autor);
            };
        }
    }

    // 43: canaliza y levanta dos cadaveres (o restos del suelo) como marionetas. Caen si lo matan, lo empujan o le pegan fuerte.
    public sealed class Marionetas : AtaqueDeInvocacion
    {
        const float Dura = 10f, Levantarse = 1.2f;
        const int Aguante = 35;
        readonly ObjetoPlaga[] titeres = new ObjetoPlaga[2];
        float resta;
        int golpeado;
        bool canalizando;

        public override float Alcance => 11f;
        public override float Distancia => 7f;
        public override float Aviso => 1.3f;
        public override float Enfriamiento => 9f;

        public override void AlAvisar(Vector3 blanco) => SP.Vfx.Vfx.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Plano(blanco - Pos).magnitude, 1.6f, Aviso, Violeta);

        public override void Iniciar(Vector3 blanco)
        {
            Soltar();
            canalizando = true; resta = Dura; golpeado = 0;
            var hacia = Plano(blanco - Pos).normalized;
            if (hacia == Vector3.zero) hacia = Frente;
            var lado = Vector3.Cross(Vector3.up, hacia);
            int n = 0;
            var vivos = Infectado.Vivos;
            for (int i = vivos.Count - 1; i >= 0 && n < titeres.Length; i--)
            {
                if (i >= vivos.Count) continue;
                var c = vivos[i];
                if (c == null || c == Yo || c is ObjetoPlaga || c.Salud.IsAlive || DistPlana(c.transform.position, Pos) > 10f) continue;
                Titere(n++, Suelo(c.transform.position));
                c.Retirar();
            }
            for (; n < titeres.Length; n++) Titere(n, Suelo(Pos + hacia * 2.4f + lado * (n == 0 ? -1.6f : 1.6f)));
        }

        void Titere(int n, Vector3 donde)
        {
            var o = titeres[n] = ObjetoPlaga.Crear(donde, 70, 0.4f, CuerpoPlaga.Esfera(0.14f), Violeta, Dura + 1f, Autor);
            var m = o.transform.Find("Modelo");
            var miembros = Munequito(m, 1.45f, Cruda, Violeta);
            var hilo = KitDeEnemigo.Nodo(m, "Hilo", Vector3.zero);
            Parte(hilo, MallaProcedural.Caja(new Vector3(0.02f, 0.02f, 1f)), Luz(Violeta), Vector3.zero);
            var yo = Yo;
            int dano = Dano, autor = Autor;
            float proxima = Levantarse;
            o.AlPasarObjeto = (t, objetivos) =>
            {
                if (yo == null || !yo.Salud.IsAlive) { t.Terminar(); return; }
                float k = Mathf.Clamp01(t.Reloj_ / Levantarse);
                m.localRotation = Quaternion.Euler(-85f * (1f - k), 0f, 7f * Mathf.Sin(t.Reloj_ * 6f) * k);
                m.localPosition = Vector3.up * (0.12f * Mathf.Abs(Mathf.Sin(t.Reloj_ * 9f)) * k);
                var presa = k < 1f ? null : Presa(objetivos, t.transform.position, 16f);
                bool cerca = Perseguir(t, presa, 2.5f);
                if (k < 1f) { for (int i = 0; i < 4; i++) miembros[i].localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? -1f : 1f) * 70f * (1f - k)); }
                else Andar(miembros, t.Reloj_ + n, cerca);
                Atar(hilo, t.transform.position + Vector3.up * 1.4f, yo.transform.position + Vector3.up * 2.4f);
                if (!cerca || t.Reloj_ < proxima) return;
                proxima = t.Reloj_ + 1.2f;
                EstadosDeVictima.Danar(presa, dano, autor);
                EstadosDeVictima.Aplicar(presa, EstadoV.Pegado, 0.35f, 1f, autor);
            };
        }

        static void Atar(Transform hilo, Vector3 a, Vector3 b)
        {
            var d = b - a;
            if (d.sqrMagnitude < 0.01f) return;
            hilo.SetPositionAndRotation((a + b) * 0.5f, Quaternion.LookRotation(d));
            var escala = hilo.parent.lossyScale;
            hilo.localScale = new Vector3(1f, 1f, d.magnitude / Mathf.Max(0.01f, escala.z));
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (!canalizando) return false;
            resta -= dt;
            bool quedan = false;
            for (int i = 0; i < titeres.Length; i++) quedan |= titeres[i] != null && titeres[i].Salud.IsAlive;
            // Un empujon lo saca de la fase de golpe: se le van los hilos.
            if (resta <= 0f || !quedan || Yo.Fase != 2) { Soltar(); return false; }
            if (blanco != null) Yo.Mirar(blanco.transform.position - Pos, dt);
            return true;
        }

        public override void AlHerido(int dano)
        {
            if (!canalizando) return;
            golpeado += dano;
            if (golpeado < Aguante) return;
            Soltar();
            Yo.Aturdido = 1.5f;
        }

        void Soltar()
        {
            canalizando = false;
            for (int i = 0; i < titeres.Length; i++)
            {
                if (titeres[i] != null) titeres[i].Terminar();
                titeres[i] = null;
            }
        }

        public override void AlMorir() => Soltar();
        public override void Reiniciar() => Soltar();
    }

    // 44: catapulta una cria viva en arco. Cae derribando y sigue a zarpazos; en el aire es un blanco facil.
    public sealed class CriaArrojada : AtaqueDeInvocacion
    {
        const float Vuelo = 1.1f, G = 13f, Impacto = 1.6f, VidaDeCria = 9f;

        public override float Alcance => 12f;
        public override float Distancia => 8f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 7f;

        public override void AlAvisar(Vector3 blanco) => SP.Vfx.Vfx.AvisoCircular(Suelo(blanco), Impacto, Aviso + Vuelo, Brasa);

        public override void Iniciar(Vector3 blanco)
        {
            var desde = Pos + Vector3.up * 2.3f - Frente * 0.3f;
            var cae = new Vector3(blanco.x, CampoDeEfectos.Piso, blanco.z);
            var o = ObjetoPlaga.Crear(desde, 30, 0.35f, CuerpoPlaga.Esfera(0.12f), Brasa, Vuelo + VidaDeCria, Autor);
            o.transform.position = desde;
            o.Velocidad_ = CampoDeEfectos.Arco(desde, cae, Vuelo, G);
            o.Gravedad_ = G;
            var m = o.transform.Find("Modelo");
            var miembros = Munequito(m, 0.95f, Cruda, Brasa);
            var marca = Zona(new Zona { Pos = Suelo(blanco), Radio = Impacto, Vida = Vuelo + 0.3f, Aspecto = Aspecto.Onda, Color = Brasa });
            int dano = Dano, autor = Autor;
            float suelo = Pos.y, proxima = 0f;
            bool cayo = false;
            o.AlPasarObjeto = (c, objetivos) =>
            {
                var p = c.transform.position;
                if (!cayo)
                {
                    m.localRotation = Quaternion.Euler(c.Reloj_ * 520f, 0f, 0f);
                    for (int i = 0; i < 4; i++) miembros[i].localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? -1f : 1f) * (110f + 30f * Mathf.Sin(c.Reloj_ * 20f + i)));
                    if (c.Reloj_ < 0.3f || p.y > CampoDeEfectos.Piso + 0.01f) return;
                    cayo = true; c.Gravedad_ = 0f; c.Velocidad_ = Vector3.zero; m.localRotation = Quaternion.identity;
                    marca.Terminada = true;
                    proxima = c.Reloj_ + 1.2f;
                    var z = new Zona
                    {
                        Pos = new Vector3(p.x, suelo, p.z), Radio = Impacto, Vida = 0.2f, Dano = dano, Color = Brasa, Autor = autor,
                        Estado = EstadoV.Derribado, EstadoSegundos = 0.9f
                    };
                    CampoDeEfectos.Agregar(z);
                    return;
                }
                var presa = Presa(objetivos, p, 14f);
                bool cerca = Perseguir(c, presa, 3f);
                Andar(miembros, c.Reloj_, cerca);
                if (!cerca || c.Reloj_ < proxima) return;
                proxima = c.Reloj_ + 1.1f;
                EstadosDeVictima.Danar(presa, 5, autor);
            };
            o.AlTerminar = (c, roto) => marca.Terminada = true;
        }
    }

    // 45: escupe bilis que marca 8 s: la horda entera se despierta, va por el marcado y le pega mas fuerte. Una pared para el escupitajo.
    public sealed class BilisMarcadora : AtaqueDeInvocacion
    {
        public const float SegundosDeMarca = 8f;
        const float Rapidez = 15f;

        public override float Alcance => 12f;
        public override float Distancia => 9f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 11f;

        public override void AlAvisar(Vector3 blanco) => SP.Vfx.Vfx.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Plano(blanco - Pos).magnitude, 1f, Aviso, Bilis);

        public override void Iniciar(Vector3 blanco)
        {
            var desde = Boca;
            var tiro = CampoDeEfectos.Lanzar(new Tiro
            {
                Pos = desde, Vel = (blanco - desde).normalized * Rapidez, Autor = Autor, Radio = 0.85f, Vida = Alcance * 1.15f / Rapidez,
                AlChocar = (t, v) => Salpicar(Suelo(t.Pos))
            }, CuerpoPlaga.Esfera(0.2f), Bilis);
            for (int i = 1; i <= 3; i++) Parte(tiro.Dibujo.transform, CuerpoPlaga.Esfera(0.16f - 0.035f * i), Luz(Bilis), new Vector3(0f, 0.04f * (i % 2), -0.27f * i));
        }

        void Salpicar(Vector3 donde)
        {
            var z = Zona(new Zona { Pos = donde, Radio = 1.4f, Vida = 0.3f, Dano = Dano, Color = Bilis });
            z.AlAlcanzar = (zona, v) => Marcar(v);
        }

        void Marcar(SupervivienteZombi v)
        {
            Poner(v, EstadoV.Marcado, SegundosDeMarca);
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
                if (vivos[i] != null && !(vivos[i] is ObjetoPlaga) && DistPlana(vivos[i].transform.position, v.transform.position) < 35f) vivos[i].Alerta = true;
            // La baliza sobre la cabeza sigue al marcado mientras dure.
            var baliza = Zona(new Zona { Pos = v.transform.position, Radio = 0.9f, Vida = SegundosDeMarca, Sigue = v.transform, Aspecto = Aspecto.Onda, Color = Bilis });
            if (baliza.Dibujo == null) return;
            var flecha = KitDeEnemigo.Nodo(baliza.Dibujo.transform, "Flecha", new Vector3(0f, 2.1f, 0f));
            Parte(flecha, MallaProcedural.TroncoDeCono(0.01f, 0.22f, 0.36f, 4), Luz(Bilis), Vector3.zero);
            Parte(flecha, MallaProcedural.Anillo(0.34f, 0.04f, 16), Luz(Bilis), new Vector3(0f, 0.3f, 0f));
            baliza.AlPasar = (zona, dt, objetivos) =>
            {
                flecha.localPosition = new Vector3(0f, 2.1f + 0.12f * Mathf.Sin(zona.Reloj * 5f), 0f);
                flecha.localRotation = Quaternion.Euler(0f, zona.Reloj * 140f, 0f);
                if (v == null || !v.Salud.IsAlive) zona.Terminada = true;
            };
        }
    }
}
