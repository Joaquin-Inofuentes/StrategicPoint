using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Vida.Plaga
{
    [FamiliaVida("emboscada", "zombis")]
    public sealed class FamiliaEmboscada : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaEmboscada.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            51 => new Excavacion(),
            52 => new Surtidor(),
            53 => new Cepos(),
            54 => new EspinaLarga(),
            _ => new Acecho()
        };
    }

    // 51: se hunde, corre bajo tierra, marca donde estas y revienta desde abajo. El que sigue moviendose ya no esta ahi.
    public sealed class Excavacion : AtaqueZombi
    {
        const float Hundirse = 0.3f, Fijar = 0.35f, Brotar = 0.9f, Salir = 1.3f, Radio = 1.5f;
        static readonly Color Tierra = new Color(0.9f, 0.62f, 0.15f);
        float t;
        bool activo, fijado, salio;
        Vector3 punto, desde;
        Zona marca;
        GameObject monton;

        public override float Alcance => 11f;
        public override float Distancia => 7f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 8f;
        public override bool NecesitaLinea => false;

        public override void Iniciar(Vector3 blanco)
        {
            Cancelar();
            t = 0f; activo = true; fijado = salio = false;
            punto = Suelo(blanco); desde = Pos;
            Monton();
        }

        // El lomo de tierra que delata por donde va.
        void Monton()
        {
            monton = KitDeEnemigo.Nodo(T, "Monton", Vector3.zero).gameObject;
            var barro = KitDeEnemigo.Material("plaga_herrumbre", new Color(0.46f, 0.2f, 0.07f), 0.12f);
            var sombra = KitDeEnemigo.Material("plaga_hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
            KitDeEnemigo.Pieza(monton.transform, "m", MallaProcedural.Cupula(0.7f, 10, 3), barro, Vector3.zero, null, new Vector3(1f, 0.45f, 1.2f));
            for (int i = 0; i < 9; i++)
            {
                float a = i * 2.39996f, r = 0.45f + 0.06f * i;
                KitDeEnemigo.Pieza(monton.transform, "p", MallaProcedural.Caja(new Vector3(0.22f, 0.18f, 0.2f), 0.04f), i % 3 == 0 ? sombra : barro,
                    new Vector3(Mathf.Cos(a) * r, 0.07f, Mathf.Sin(a) * r), new Vector3(i * 37f, i * 71f, i * 13f));
            }
        }

        void Mover_(Vector3 p)
        {
            if (NavMesh.SamplePosition(p, out var h, 0.8f, NavMesh.AllAreas)) p = h.position;
            T.position = p;
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (!activo) return false;
            t += dt;
            float hondo = Ficha.Alto * 1.6f;
            if (!salio) Yo.AlturaExtra = -hondo * Mathf.Clamp01(t / Hundirse);
            if (!salio && t >= Hundirse * 0.6f) Enterrado(true);
            if (!fijado && t >= Fijar)
            {
                fijado = true;
                var v = MasCercano(punto, 10f);
                if (v != null) punto = Suelo(v.transform.position);
                desde = Pos;
                marca = Zona(new Zona
                {
                    Pos = punto, Radio = Radio, Demora = Brotar - Fijar, Vida = 0.35f, Dano = Dano, Estado = EstadoV.Derribado, EstadoSegundos = 1.2f,
                    Aspecto = Aspecto.Bloques, Color = Tierra
                });
                SP.Mensajeria.Dibuja.Zona.AvisoCircular(punto, Radio, Brotar - Fijar, Tierra);
            }
            if (fijado && !salio)
            {
                Mover_(Vector3.Lerp(desde, punto, Mathf.Clamp01((t - Fijar) / ((Brotar - Fijar) * 0.8f))));
                if (t >= Brotar)
                {
                    salio = true;
                    Enterrado(false);
                    SP.Mensajeria.Dibuja.Zona.Explosion(punto + Vector3.up * 0.2f, 0.7f);
                }
            }
            if (salio)
            {
                float k = Mathf.Clamp01((t - Brotar) / (Salir - Brotar));
                Yo.AlturaExtra = k >= 1f ? 0f : Mathf.Lerp(-hondo, 0f, Mathf.Clamp01(k * 2.5f)) + Mathf.Sin(k * Mathf.PI) * 0.9f;
                if (k >= 1f) { activo = false; QuitarMonton(); return false; }
            }
            if (monton != null) monton.transform.localScale = Vector3.one * (salio ? 1.3f : Mathf.Clamp01(t / Hundirse) * (1f + 0.12f * Mathf.Sin(t * 30f)));
            return true;
        }

        // Bajo tierra no se lo puede apuntar ni acertar.
        void Enterrado(bool si)
        {
            Yo.Invisible = si;
            var c = Yo.GetComponent<Collider>();
            if (Yo.Salud.IsAlive) c.enabled = !si;
        }

        void QuitarMonton() { CampoDeEfectos.Destruir(monton); monton = null; }

        void Cancelar()
        {
            if (activo && Yo != null) { Yo.AlturaExtra = 0f; Enterrado(false); }
            activo = false;
            QuitarMonton();
        }

        public override void AlMorir()
        {
            if (marca != null && !marca.Activa) marca.Terminada = true;
            marca = null;
            Cancelar();
        }

        public override void Reiniciar() { marca = null; Cancelar(); }
    }

    // 52: pisa fuerte y la presion busca tus pies: la marca hierve y a los 0,9 s un chorro te lanza por el aire.
    public sealed class Surtidor : AtaqueZombi
    {
        const float Radio = 1.7f, Demora = 0.9f, Vuelo = 0.8f, AlturaDeVuelo = 2.2f;
        static readonly Color Agua = new Color(0.60f, 0.95f, 1f);

        public override float Alcance => 12f;
        public override float Distancia => 8f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 7f;
        public override bool NecesitaLinea => false;

        public override void Iniciar(Vector3 blanco)
        {
            var lanzados = new List<SupervivienteZombi>();
            float alturaPrevia = 0f;
            var zona = Zona(new Zona
            {
                Pos = Suelo(blanco), Radio = Radio, Demora = Demora, Vida = Vuelo + 0.1f, Dano = Dano,
                Estado2 = EstadoV.Derribado, EstadoSegundos = 1.6f, Aspecto = Aspecto.Onda, Color = Agua
            });
            SP.Mensajeria.Dibuja.Zona.AvisoCircular(zona.Pos, Radio, Demora, Agua);
            var chorro = Chorro(zona);
            zona.AlAlcanzar = (z, v) => lanzados.Add(v);
            zona.AlPasar = (z, dt, objetivos) =>
            {
                float k = Mathf.Clamp01((z.Reloj - z.Demora) / Vuelo);
                float h = 4f * AlturaDeVuelo * k * (1f - k);
                for (int i = 0; i < lanzados.Count; i++) if (lanzados[i] != null) lanzados[i].Arrastrar(Vector3.up * (h - alturaPrevia));
                alturaPrevia = h;
                if (chorro != null) chorro.localScale = new Vector3(1f + 0.25f * Mathf.Sin(z.Reloj * 40f), Mathf.Max(0.01f, Mathf.Sin(Mathf.Min(1f, k * 1.3f) * Mathf.PI)), 1f);
            };
        }

        static Transform Chorro(Zona z)
        {
            if (z.Dibujo == null) return null;
            var agua = KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(Agua), Agua * 0.55f, 0.7f, 0f, Agua * 1.4f);
            var raiz = KitDeEnemigo.Nodo(z.Dibujo.transform, "Chorro", Vector3.zero);
            KitDeEnemigo.Pieza(raiz, "c", MallaProcedural.TroncoDeCono(0.6f, 0.3f, 2.4f, 10), agua, new Vector3(0f, 1.2f, 0f));
            for (int i = 0; i < 14; i++)
            {
                float a = i * 2.39996f, r = 0.35f + 0.08f * (i % 5);
                KitDeEnemigo.Pieza(raiz, "g", MallaProcedural.Capsula(0.14f + 0.03f * (i % 3), 0.45f, 8, 2), agua, new Vector3(Mathf.Cos(a) * r, 1.6f + 0.1f * i, Mathf.Sin(a) * r));
            }
            raiz.localScale = new Vector3(1f, 0.01f, 1f);
            return raiz;
        }
    }

    // 53: arroja tres cepos que quedan al ras del piso. Muerden al que pisa y lo retienen; a tiros se rompen y sueltan.
    public sealed class Cepos : AtaqueZombi
    {
        const float Vuelo = 0.6f, Armado = 1.1f, Gatillo = 0.85f, Retiene = 2.5f, SegundosDeVida = 20f;
        static readonly Color Ambar = new Color(0.9f, 0.62f, 0.15f);

        public override float Alcance => 10f;
        public override float Distancia => 6.5f;
        public override float Aviso => 0.9f;
        public override float Enfriamiento => 9f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), Gatillo, Aviso, Ambar);

        public override void Iniciar(Vector3 blanco)
        {
            var hacia = Plano(blanco - Pos).normalized;
            if (hacia == Vector3.zero) hacia = Frente;
            var lado = Vector3.Cross(Vector3.up, hacia);
            Arrojar(blanco);
            Arrojar(blanco + lado * 2.3f - hacia * 0.9f);
            Arrojar(blanco - lado * 2.1f - hacia * 1.7f);
        }

        void Arrojar(Vector3 cae)
        {
            var desde = Pos + Vector3.up * 1.3f + Frente * 0.4f;
            var o = ObjetoPlaga.Crear(desde, 25, 0.24f, MallaProcedural.Anillo(0.42f, 0.07f, 16), Ambar, SegundosDeVida, Autor);
            o.Velocidad_ = CampoDeEfectos.Arco(desde, new Vector3(cae.x, CampoDeEfectos.Piso, cae.z), Vuelo, 12f);
            o.Gravedad_ = 12f;
            var modelo = o.Modelo_;
            modelo.GetChild(0).localPosition = new Vector3(0f, 0.04f, 0f);
            var hierro = KitDeEnemigo.Material("plaga_plomo", new Color(0.24f, 0.26f, 0.28f), 0.55f);
            var diente = KitDeEnemigo.Material("plaga_hueso", new Color(0.86f, 0.82f, 0.68f), 0.4f);
            KitDeEnemigo.Pieza(modelo, "plato", MallaProcedural.Cilindro(0.16f, 0.04f, 10), hierro, new Vector3(0f, 0.03f, 0f));
            var quijadas = new Transform[2];
            for (int q = 0; q < 2; q++)
            {
                quijadas[q] = KitDeEnemigo.Nodo(modelo, "Quijada", new Vector3(0f, 0.05f, 0f), new Vector3(0f, q * 180f, 0f));
                for (int k = 0; k < 5; k++)
                {
                    float a = (-60f + 30f * k) * Mathf.Deg2Rad;
                    var p = new Vector3(Mathf.Sin(a) * 0.4f, 0f, Mathf.Cos(a) * 0.4f);
                    KitDeEnemigo.Pieza(quijadas[q], "a", MallaProcedural.Caja(new Vector3(0.22f, 0.05f, 0.07f), 0.01f), hierro, p, new Vector3(0f, a * Mathf.Rad2Deg, 0f));
                    KitDeEnemigo.Pieza(quijadas[q], "d", MallaProcedural.TroncoDeCono(0.04f, 0.004f, 0.16f, 4), diente, p + Vector3.up * 0.09f);
                }
            }
            SupervivienteZombi presa = null;
            int dano = Dano, autor = Autor;
            o.AlPasarObjeto = (yo, objetivos) =>
            {
                if (presa != null)
                {
                    EstadosDeVictima.Aplicar(presa, EstadoV.Pegado, 0.2f, 1f, autor);
                    return;
                }
                if (yo.Reloj_ < Armado) return;
                for (int i = 0; i < objetivos.Count; i++)
                {
                    var v = objetivos[i];
                    if (v == null || !v.Salud.IsAlive || DistPlana(v.transform.position, yo.transform.position) > Gatillo || EstadosDeVictima.Tiene(v, EstadoV.Pegado)) continue;
                    presa = v;
                    EstadosDeVictima.Danar(v, dano, autor);
                    EstadosDeVictima.Aplicar(v, EstadoV.Pegado, 0.2f, 1f, autor);
                    for (int q = 0; q < 2; q++) quijadas[q].localRotation = Quaternion.Euler(-72f, q * 180f, 0f);
                    yo.Segundos = yo.Reloj_ + Retiene;
                    break;
                }
            };
            o.AlTerminar = (yo, roto) => { if (roto && presa != null) EstadosDeVictima.Quitar(presa, EstadoV.Pegado); };
        }
    }

    // 54: un laser te sigue 1,5 s y sale una espina que atraviesa hasta 40 m. Una pared en medio la detiene.
    public sealed class EspinaLarga : AtaqueZombi
    {
        const float Largo = 40f, Grueso = 0.5f, Fogonazo = 0.18f;
        static readonly Color Sangre = new Color(0.85f, 0.05f, 0.22f);
        LineRenderer linea;
        Vector3 objetivo;
        float fogonazo;

        public override float Alcance => Largo;
        public override float Distancia => 22f;
        public override float Aviso => 1.5f;
        public override float Enfriamiento => 6f;
        public override bool SigueApuntando => true;

        public override void AlAvisar(Vector3 blanco)
        {
            objetivo = blanco; fogonazo = 0f;
            if (!Application.isPlaying) return;
            if (linea == null)
            {
                linea = new GameObject("Mira").AddComponent<LineRenderer>();
                linea.transform.SetParent(T, false);
                linea.sharedMaterial = KitDeEnemigo.Luz(Sangre); linea.positionCount = 2;
                linea.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            linea.enabled = true; linea.widthMultiplier = 0.025f;
        }

        public override void Paso(float dt)
        {
            if (linea == null || !linea.enabled) return;
            if (fogonazo > 0f) { fogonazo -= dt; if (fogonazo <= 0f) linea.enabled = false; return; }
            if (Yo.Fase != 1) { linea.enabled = false; return; }
            var v = MasCercano(Pos, Largo);
            if (v != null) objetivo = v.transform.position;
            linea.SetPosition(0, Boca); linea.SetPosition(1, objetivo);
        }

        public override void Iniciar(Vector3 blanco)
        {
            var desde = Boca;
            var dir = (blanco - desde).normalized;
            var plano = Plano(dir).normalized;
            var fin = desde + dir * Largo;
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var v = Objetivos[i];
                if (v == null || !v.Salud.IsAlive) continue;
                var p = v.transform.position;
                var hasta = Plano(p - desde);
                float a = Vector3.Dot(hasta, plano);
                if (a < 0f || a > Largo || (hasta - plano * a).magnitude > Grueso || !Vision.Libre(desde, p)) continue;
                Danar(v, Dano);
                Poner(v, EstadoV.Lento, 2.5f, 0.55f);
                Poner(v, EstadoV.Sangrado, 3f, 2f);
            }
            SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, plano, Plano(blanco - Pos).magnitude, 0.25f, Fogonazo, Sangre);
            if (linea != null) { linea.enabled = true; linea.widthMultiplier = 0.11f; linea.SetPosition(0, desde); linea.SetPosition(1, Vision.Libre(desde, blanco) ? fin : blanco); fogonazo = Fogonazo; }
        }

        void Apagar() { fogonazo = 0f; if (linea != null) linea.enabled = false; }
        public override void AlMorir() => Apagar();
        public override void Reiniciar() => Apagar();
    }

    // 55: de lejos no se lo ve (solo su sombra y los ojos). Rodea hasta tu espalda y corta: por detras pega el triple.
    public sealed class Acecho : AtaqueZombi
    {
        const float Rodeo = 0.55f, Corte = 0.75f, Fin = 1.1f, Junto = 1.15f, SeDelata = 2.5f;
        Renderer[] piezas;
        SupervivienteZombi presa;
        float t, visto, angulo0, giro, radio0;
        bool activo, corto, oculto;

        public override float Alcance => 5f;
        public override float Distancia => 3.5f;
        public override float Aviso => 0.85f;
        public override float Enfriamiento => 6f;
        public override float FactorDeVelocidad => oculto ? 1.25f : 1f;
        public override byte Dato => (byte)(oculto ? 1 : 0);

        public override void AlAvisar(Vector3 blanco) { visto = SeDelata; Ocultar(false); }

        public override void Paso(float dt)
        {
            visto -= dt;
            var v = MasCercano(Pos, 30f);
            Ocultar(!activo && visto <= 0f && Yo.Alerta && Yo.Fase == 0 && v != null && DistPlana(v.transform.position, Pos) > 2.5f);
        }

        void Ocultar(bool si)
        {
            if (si == oculto) return;
            oculto = si;
            Yo.Invisible = si;
            piezas ??= Yo.Cuerpo.Raiz.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < piezas.Length; i++)
                if (!Yo.Cuerpo.Senales.Contains(piezas[i]))
                    piezas[i].shadowCastingMode = si ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On;
        }

        public override void Iniciar(Vector3 blanco)
        {
            presa = MasCercano(blanco, 2f) ?? MasCercano(Pos, Alcance);
            if (presa == null) return;
            var centro = presa.transform.position;
            var yo = Plano(Pos - centro);
            var atras = -Plano(presa.transform.forward);
            // Con una pared a la espalda no hay por donde: ataca de frente.
            if (!Vision.Libre(centro, centro + atras.normalized * (Junto + 0.3f))) atras = yo;
            radio0 = yo.magnitude;
            angulo0 = Mathf.Atan2(yo.x, yo.z) * Mathf.Rad2Deg;
            giro = Mathf.DeltaAngle(angulo0, Mathf.Atan2(atras.x, atras.z) * Mathf.Rad2Deg);
            t = 0f; activo = true; corto = false;
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (!activo) return false;
            if (presa == null || !presa.Salud.IsAlive) { activo = false; return false; }
            t += dt;
            var centro = Suelo(presa.transform.position);
            if (!corto)
            {
                float k = CuerpoPlaga.Suave(Mathf.Clamp01(t / Rodeo));
                var p = centro + Quaternion.Euler(0f, angulo0 + giro * k, 0f) * new Vector3(0f, 0f, Mathf.Lerp(radio0, Junto, k));
                if (NavMesh.SamplePosition(p, out var h, 0.6f, NavMesh.AllAreas)) p = h.position;
                if (Vision.Libre(Pos + Vector3.up * 0.5f, p + Vector3.up * 0.5f)) T.position = p;
                Ocultar(t < Rodeo);
            }
            var mira = Plano(centro - Pos);
            if (mira.sqrMagnitude > 0.01f) T.rotation = Quaternion.LookRotation(mira);
            if (!corto && t >= Corte) Cortar(mira);
            if (t < Fin) return true;
            activo = false;
            return false;
        }

        void Cortar(Vector3 mira)
        {
            corto = true; visto = SeDelata; Ocultar(false);
            var zona = Zona(new Zona { Forma = Forma.Cono, Pos = Pos, Dir = mira, Radio = 1.8f, Angulo = 100f, Vida = 0.1f, Aspecto = Aspecto.Nada });
            var desde = Pos;
            int dano = Dano, autor = Autor;
            zona.AlAlcanzar = (z, v) =>
            {
                bool espalda = Vector3.Dot(Plano(v.transform.forward).normalized, Plano(desde - v.transform.position).normalized) < -0.2f;
                EstadosDeVictima.Danar(v, espalda ? dano * 3 : dano, autor);
                if (espalda) EstadosDeVictima.Aplicar(v, EstadoV.Sangrado, 4f, 2f, autor);
            };
        }

        public override void AlHerido(int dano) { visto = SeDelata; Ocultar(false); }
        void Parar() { activo = false; presa = null; visto = 0f; if (Yo != null) Ocultar(false); }
        public override void AlMorir() => Parar();
        public override void Reiniciar() => Parar();
    }
}
