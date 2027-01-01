using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;
using SP.Mensajeria;

namespace SP.Vida.Plaga
{
    [FamiliaVida("explosivo", "zombis")]
    public sealed class FamiliaExplosivo : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaExplosivo.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            12 => new Lanzabubones(),
            13 => new Minador(),
            14 => new Racimo(),
            15 => new Detonador(),
            _ => new Kamikaze()
        };
    }

    // 11: corre, se hincha y estalla en 4 m; empuja y tambien lastima a la horda. Muerto antes, no estalla.
    public sealed class Kamikaze : AtaqueZombi
    {
        public override float Alcance => 2.8f;
        public override float Distancia => 1.5f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 30f;

        public override void Iniciar(Vector3 blanco)
        {
            var z = Zona(new Zona { Pos = Pos, Radio = 4f, Vida = 0.3f, Dano = Dano, AEnemigos = true, Aspecto = Aspecto.Fuego, Color = new Color(1f, 0.4f, 0.05f) });
            z.AlAlcanzar = (zona, v) => { var d = Plano(v.transform.position - zona.Pos).normalized; v.Arrastrar(d * 1.8f); Poner(v, EstadoV.Derribado, 0.7f); };
            Dibuja.Zona.Explosion(Pos + Vector3.up, 1.6f);
            Yo.Salud.TakeDamage(100000, Autor);
        }
    }

    // Lo comun de 12..15: cargas que son ObjetoPlaga (se rompen a tiros) con la zona de su estallido dibujada en el piso.
    // Todo vive en ObjetoPlaga y Zonas: sigue solo aunque el zombi muera.
    public abstract class AtaqueDeCargas : AtaqueZombi
    {
        protected static readonly Color Ambar = new Color(0.9f, 0.62f, 0.15f), Fuego = new Color(1f, 0.25f, 0.05f);

        protected static Transform Modelo(ObjetoPlaga o) => o.Modelo_;

        protected static void Adorno(ObjetoPlaga o, Mesh malla, Color color, Vector3 pos, Vector3? giro = null) =>
            KitDeEnemigo.Pieza(Modelo(o), "a", malla, KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(color), color * 0.55f, 0.7f, 0f, color * 1.4f), pos, giro);

        protected static ObjetoPlaga Volar(Vector3 desde, Vector3 cae, float vuelo, float gravedad, ObjetoPlaga o)
        {
            o.transform.position = desde;
            o.Velocidad_ = CampoDeEfectos.Arco(desde, new Vector3(cae.x, CampoDeEfectos.Piso, cae.z), vuelo, gravedad);
            o.Gravedad_ = gravedad;
            return o;
        }

        // La carga estalla cuando vence la mecha (la zona pasa a activa); rota a tiros antes, se desinfla sin dano.
        protected void Mecha(ObjetoPlaga carga, Zona estallido, float mecha)
        {
            estallido.Demora = mecha; estallido.Vida = 0.3f;
            estallido.AlTerminar = z => { if (z.Activa) Dibuja.Zona.Explosion(z.Pos + Vector3.up * 0.4f, z.Radio * 0.4f); };
            var zona = Zona(estallido);
            carga.Segundos = mecha;
            var modelo = Modelo(carga);
            float suelo = Pos.y;
            carga.AlPasarObjeto = (o, objetivos) =>
            {
                var p = o.transform.position;
                zona.Pos = new Vector3(p.x, suelo, p.z);
                float k = Mathf.Clamp01(o.Reloj_ / mecha);
                modelo.localScale = Vector3.one * (1f + 0.35f * k * Mathf.Abs(Mathf.Sin(o.Reloj_ * (6f + 18f * k))));
            };
            carga.AlTerminar = (o, roto) => { if (roto) zona.Terminada = true; };
        }
    }

    // 12: revolea una vejiga que rebota dos veces y revienta a los 1,5 s: aturde los oidos. Un tiro la pincha en el aire.
    public sealed class Lanzabubones : AtaqueDeCargas
    {
        const float Vuelo = 0.7f, G = 14f, SegundosDeMecha = 1.5f;
        public override float Alcance => 10f;
        public override float Distancia => 7f;
        public override float Aviso => 0.9f;
        public override float Enfriamiento => 6f;

        public override void Iniciar(Vector3 blanco)
        {
            var desde = Pos + Vector3.up * 1.6f + T.right * 0.35f + Frente * 0.4f;
            // Con dos rebotes recorre 1,09 veces la velocidad horizontal: el primer pique va a 0,64 del camino.
            var pique = Vector3.Lerp(desde, blanco, 0.64f);
            var o = Volar(desde, pique, Vuelo, G, ObjetoPlaga.Crear(desde, 30, 0.24f, CuerpoPlaga.Esfera(0.24f), Ambar, SegundosDeMecha, Autor));
            o.Rebotes = 2;
            Adorno(o, CuerpoPlaga.Aro(0.25f, 0.05f), Fuego, new Vector3(0f, 0.24f, 0f), new Vector3(0f, 0f, 25f));
            Adorno(o, CuerpoPlaga.Esfera(0.07f), Fuego, new Vector3(0f, 0.52f, 0f));
            Mecha(o, new Zona
            {
                Pos = Suelo(desde), Radio = 3f, Dano = Dano, AEnemigos = true, Aspecto = Aspecto.Fuego, Color = Ambar,
                Estado = EstadoV.Sordo, EstadoSegundos = 2.5f
            }, SegundosDeMecha);
        }
    }

    // 13: siembra tres quistes alrededor del blanco; se arman en 1,2 s y revientan en esquirlas al acercarse. A tiros se secan.
    public sealed class Minador : AtaqueDeCargas
    {
        public const float SegundosDeArmado = 1.2f, Gatillo = 1.8f, SegundosDeVida = 12f;
        public override float Alcance => 11f;
        public override float Distancia => 7f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 10f;

        public override void Iniciar(Vector3 blanco)
        {
            var hacia = Plano(blanco - Pos).normalized;
            if (hacia == Vector3.zero) hacia = Frente;
            var lado = Vector3.Cross(Vector3.up, hacia);
            Sembrar(blanco - hacia * 0.9f + lado * 0.5f);
            Sembrar(blanco + lado * 2.9f - hacia * 1.2f);
            Sembrar(blanco - lado * 2.7f - hacia * 2.2f);
        }

        void Sembrar(Vector3 cae)
        {
            var desde = Pos + Vector3.up * 1.2f;
            var o = Volar(desde, cae, 0.6f, 12f, ObjetoPlaga.Crear(desde, 25, 0.26f, CuerpoPlaga.Esfera(0.24f), Ambar, SegundosDeVida, Autor));
            for (int i = 0; i < 5; i++)
            {
                var giro = Quaternion.Euler(i == 0 ? 0f : 65f, i * 90f, 0f);
                Adorno(o, CuerpoPlaga.Cono(0.05f, 0.004f, 0.26f, 5), Fuego, new Vector3(0f, 0.26f, 0f) + giro * Vector3.up * 0.3f, giro.eulerAngles);
            }
            var suelo = Suelo(cae);
            var aro = Zona(new Zona { Pos = suelo, Radio = Gatillo, Vida = SegundosDeVida, Aspecto = Aspecto.Onda, Color = Ambar });
            var modelo = Modelo(o);
            int dano = Dano;
            o.AlTerminar = (x, roto) => aro.Terminada = true;
            o.AlPasarObjeto = (x, objetivos) =>
            {
                var p = x.transform.position;
                aro.Pos = new Vector3(p.x, suelo.y, p.z);
                if (x.Reloj_ < SegundosDeArmado) { modelo.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, x.Reloj_ / SegundosDeArmado); return; }
                modelo.localScale = Vector3.one * (1f + 0.18f * Mathf.Sin(x.Reloj_ * 9f));
                for (int i = 0; i < objetivos.Count; i++)
                {
                    var v = objetivos[i];
                    if (v == null || !v.Salud.IsAlive || DistPlana(v.transform.position, p) > Gatillo) continue;
                    Zona(new Zona
                    {
                        Pos = aro.Pos, Radio = 2.2f, Vida = 0.2f, Dano = dano, Aspecto = Aspecto.Fuego, Color = Fuego,
                        Estado = EstadoV.Sangrado, EstadoSegundos = 4f, EstadoMag = 3f
                    });
                    Dibuja.Zona.Explosion(aro.Pos + Vector3.up * 0.3f, 0.8f);
                    x.Terminar();
                    return;
                }
            };
        }
    }

    // 14: al morir suelta tres submuniciones que estallan 1,1 s despues de caer y dejan quemando.
    public sealed class Racimo : AtaqueDeCargas
    {
        const float Vuelo = 0.55f;
        bool solto;
        public override float Alcance => 2.5f;
        public override float Distancia => 2f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 30f;
        public override Disparador Disparador => Disparador.AlMorir;

        public override void Iniciar(Vector3 blanco)
        {
            if (solto) return;
            solto = true;
            var hacia = Plano(blanco - Pos);
            float lejos = Mathf.Clamp(hacia.magnitude, 1.2f, 3.2f);
            hacia = hacia.sqrMagnitude > 0.01f ? hacia.normalized : Frente;
            for (int i = -1; i <= 1; i++)
            {
                var cae = Pos + Quaternion.Euler(0f, i * 75f, 0f) * hacia * (i == 0 ? lejos : 2.6f);
                var desde = Pos + Vector3.up * 1.3f + T.right * (i * 0.4f);
                var o = Volar(desde, cae, Vuelo, 14f, ObjetoPlaga.Crear(desde, 30, 0.22f, CuerpoPlaga.Esfera(0.2f), Ambar, Vuelo + Aviso, Autor));
                Adorno(o, CuerpoPlaga.Aro(0.21f, 0.045f), Fuego, new Vector3(0f, 0.22f, 0f));
                for (int a = 0; a < 4; a++)
                    Adorno(o, CuerpoPlaga.Caja(0.03f, 0.2f, 0.14f), Ambar, new Vector3(0f, 0.48f, 0f) + Quaternion.Euler(0f, a * 90f, 0f) * new Vector3(0f, 0f, 0.1f), new Vector3(0f, a * 90f, 0f));
                Mecha(o, new Zona
                {
                    Pos = Suelo(desde), Radio = 2.1f, Dano = Dano, Aspecto = Aspecto.Fuego, Color = Fuego,
                    Estado = EstadoV.Quemado, EstadoSegundos = 2.5f, EstadoMag = 3f
                }, Vuelo + Aviso);
            }
        }

        public override void AlMorir()
        {
            var v = MasCercano(Pos);
            Iniciar(v != null ? v.transform.position : Pos + Frente * Distancia);
        }

        public override void Reiniciar() => solto = false;
    }

    // 15: revienta a distancia los cadaveres que haya cerca del blanco; los que falten los reemplaza con estacas-carnada que clava el.
    public sealed class Detonador : AtaqueDeCargas
    {
        const int Cargas = 3;
        const float Separacion = 2.7f, PrimeraMecha = 1.1f, Escalon = 0.3f, RadioDeEstallido = 2.4f;
        readonly List<Infectado> cadaveres = new List<Infectado>();
        public override float Alcance => 13f;
        public override float Distancia => 9f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 9f;

        public override void Iniciar(Vector3 blanco)
        {
            var hacia = Plano(blanco - Pos).normalized;
            if (hacia == Vector3.zero) hacia = Frente;
            cadaveres.Clear();
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count && cadaveres.Count < Cargas; i++)
            {
                var c = vivos[i];
                if (c == null || c == Yo || c is ObjetoPlaga || c.Salud.IsAlive || DistPlana(c.transform.position, blanco) > 4.5f) continue;
                cadaveres.Add(c);
            }
            int n = 0;
            foreach (var c in cadaveres) Cebar(c, c.transform.position, PrimeraMecha + Escalon * n++);
            // Estacas en fila hacia el blanco, la primera junto a sus pies (no adentro: el colisionador lo correria); de costado se sale de todas.
            var junto = blanco + Vector3.Cross(Vector3.up, hacia) * 0.8f;
            var lugares = new[] { 0f, -Separacion, Separacion };
            for (int i = 0; n < Cargas; i++, n++) Cebar(null, junto + hacia * lugares[i], PrimeraMecha + Escalon * n);
        }

        void Cebar(Infectado cadaver, Vector3 donde, float mecha)
        {
            var suelo = Suelo(donde);
            var o = ObjetoPlaga.Crear(suelo, 40, 0.28f, CuerpoPlaga.Cono(0.12f, 0.03f, 0.56f, 6), Ambar, mecha, Autor);
            Adorno(o, CuerpoPlaga.Caja(0.5f, 0.06f, 0.06f), Ambar, new Vector3(0f, 0.5f, 0f));
            Adorno(o, CuerpoPlaga.Esfera(0.12f), Fuego, new Vector3(0f, 0.86f, 0f));
            Adorno(o, CuerpoPlaga.Aro(0.24f, 0.05f), Fuego, new Vector3(0f, 0.1f, 0f));
            var zona = new Zona
            {
                Pos = suelo, Radio = RadioDeEstallido, Dano = Dano, AEnemigos = true, Aspecto = Aspecto.Fuego, Color = Fuego,
                Estado = EstadoV.Lento, EstadoSegundos = 2f, EstadoMag = 0.5f
            };
            Mecha(o, zona, mecha);
            if (cadaver == null) return;
            var estallar = zona.AlTerminar;
            zona.AlTerminar = z =>
            {
                estallar(z);
                if (z.Activa && cadaver != null && !cadaver.Salud.IsAlive) cadaver.Retirar();   // el cuerpo vuela en pedazos
            };
        }
    }
}
