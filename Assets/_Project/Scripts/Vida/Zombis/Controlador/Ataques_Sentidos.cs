using System.Collections.Generic;
using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("sentidos", "zombis")]
    public sealed class FamiliaSentidos : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaSentidos.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            36 => new AullidoEnCono(),
            37 => new OndaSorda(),
            39 => new GloboDeTinta(),
            40 => new SorboDeLuz(),
            _ => new DestelloCegador()
        };
    }

    // 36: aullido en cono hacia donde miraba al empezar: sacude la mira 1,5 s. De costado no llega.
    public sealed class AullidoEnCono : AtaqueZombi
    {
        const float Angulo = 60f;
        static readonly Color Aire = new Color(1f, 0.98f, 0.75f);
        public override float Alcance => 8f;
        public override float Distancia => 5f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 8f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCono(Pos, Plano(blanco - Pos).normalized, Alcance, Angulo, Aviso, Aire);

        public override void Iniciar(Vector3 blanco)
        {
            Vector3 frente = Plano(Frente).normalized;
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var v = Objetivos[i];
                if (v == null || !v.Salud.IsAlive) continue;
                Vector3 d = Plano(v.transform.position - Pos);
                if (d.magnitude > Alcance || Vector3.Angle(frente, d) > Angulo * 0.5f || !Vision.Libre(Boca, v.transform.position + Vector3.up * 0.6f)) continue;
                Danar(v, Dano);
                Poner(v, EstadoV.MiraSacudida, 1.5f);
            }
            Zona(new Zona { Forma = Forma.Cono, Pos = Pos, Dir = frente, Radio = Alcance, Angulo = Angulo, Vida = 0.6f, Aspecto = Aspecto.Onda, Color = Aire });
            for (int i = 1; i <= 3; i++) SP.Mensajeria.Dibuja.Zona.AvisoCono(Pos + Vector3.up * (0.3f * i), frente, Alcance * i / 3f, Angulo, 0.15f * i + 0.15f, Aire);
        }
    }

    // 37: onda sonora que se abre hasta 9 m: deja sordo 5 s. Carga larga: matarlo antes de que suelte.
    public sealed class OndaSorda : AtaqueZombi
    {
        const float Radio = 9f;
        static readonly Color Onda = new Color(0.45f, 0.62f, 1f);
        public override float Alcance => 8f;
        public override float Distancia => 6f;
        public override float Aviso => 1.4f;
        public override float Enfriamiento => 13f;
        public override bool NecesitaLinea => false;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Radio, Aviso, Onda);

        public override void Iniciar(Vector3 blanco)
        {
            Zona(new Zona { Forma = Forma.Anillo, Aspecto = Aspecto.Onda, Pos = Pos, Radio = Radio, Ancho = 1f, Vida = 0.7f, Dano = Dano, Estado = EstadoV.Sordo, EstadoSegundos = 5f, Color = Onda });
            // Ecos solo de vista.
            for (int i = 1; i <= 2; i++) Zona(new Zona { Forma = Forma.Anillo, Aspecto = Aspecto.Onda, Pos = Pos, Radio = Radio, Ancho = 0.3f, Demora = 0.18f * i, Vida = 0.7f, Color = Onda });
        }
    }

    // 39: un globo de tinta en arco lento: donde cae salpica 1,6 m y tapa la vista 4 s. Se esquiva de costado.
    public sealed class GloboDeTinta : AtaqueZombi
    {
        const float Gravedad = 9f, Vuelo = 0.8f, Salpica = 1.6f;
        static readonly Color Tinta = new Color(0.2f, 0.14f, 0.23f);
        public override float Alcance => 11f;
        public override float Distancia => 7f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 8f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), Salpica, Aviso + Vuelo, new Color(0.78f, 0.22f, 0.95f));

        public override void Iniciar(Vector3 blanco)
        {
            Vector3 desde = Boca + Vector3.up * 0.6f;   // sale por arriba: no choca con lo que tiene pegado
            float piso = Pos.y;
            int autor = Autor, dano = Dano;
            var tiro = CampoDeEfectos.Lanzar(new Tiro
            {
                Pos = desde, Vel = CampoDeEfectos.Arco(desde, blanco, Vuelo, Gravedad), Gravedad = Gravedad, Radio = 0.7f, Autor = autor,
                AlChocar = (t, v) =>
                {
                    CampoDeEfectos.Agregar(new Zona
                    {
                        Pos = new Vector3(t.Pos.x, piso, t.Pos.z), Radio = Salpica, Vida = 0.5f, Dano = dano, Autor = autor,
                        Estado = EstadoV.Tinta, EstadoSegundos = 4f, Color = Tinta
                    });
                    SP.Mensajeria.Dibuja.Zona.Explosion(t.Pos, 0.4f);
                }
            }, null, Tinta);
            if (tiro.Dibujo == null) return;
            var negro = SP.Enemigos.KitDeEnemigo.Material("plaga_hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
            for (int i = 0; i < 4; i++)
                SP.Enemigos.KitDeEnemigo.Pieza(tiro.Dibujo.transform, "gota", CuerpoPlaga.Esfera(0.26f - 0.055f * i), negro, new Vector3(0f, 0f, -0.24f * i));
        }
    }

    // 40: se bebe la luz: durante 6 s lo rodea una penumbra de 6,5 m que apaga HUD, mira y toda luz cercana. Alejarse.
    public sealed class SorboDeLuz : AtaqueZombi
    {
        const float Radio = 6.5f, Dura = 6f;
        static readonly Color Penumbra = new Color(0.11f, 0.08f, 0.2f);
        readonly List<Light> apagadas = new List<Light>();
        readonly List<float> alcances = new List<float>();
        Zona sombra;
        float queda, tic;

        public override float Alcance => 6f;
        public override float Distancia => 4f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 13f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Radio, Aviso, new Color(1f, 0.82f, 0.18f));

        public override void Iniciar(Vector3 blanco)
        {
            Cortar();
            queda = Dura; tic = 0f;
            sombra = Zona(new Zona
            {
                Pos = Pos, Radio = Radio, Vida = Dura, Sigue = T, DanoPorSegundo = Dano, Estado = EstadoV.HudApagado, EstadoSegundos = 0.6f,
                Color = Penumbra
            });
            Apagar();
        }

        public override void Paso(float dt)
        {
            if (queda <= 0f) return;
            queda -= dt; tic += dt;
            if (queda <= 0f) { Cortar(); return; }
            if (tic >= 0.5f) { tic = 0f; Apagar(); }   // las luces que entran al radio mientras camina
        }

        // Se les quita el alcance (no 'enabled' ni la intensidad: la linterna del jugador las reescribe cada cuadro).
        void Apagar()
        {
            foreach (var tipo in new[] { LightType.Point, LightType.Spot })
            foreach (var l in Light.GetLights(tipo, 0))
            {
                if (l.range <= 0.02f || DistPlana(l.transform.position, Pos) > Radio) continue;
                apagadas.Add(l); alcances.Add(l.range);
                l.range = 0.01f;
            }
        }

        void Cortar()
        {
            queda = 0f;
            for (int i = 0; i < apagadas.Count; i++) if (apagadas[i] != null) apagadas[i].range = alcances[i];
            apagadas.Clear(); alcances.Clear();
            if (sombra != null) sombra.Terminada = true;
            sombra = null;
        }

        public override void AlMorir() => Cortar();
        public override void Reiniciar() => Cortar();
    }

    // 38: destello: enceguece 3,5 s a quien lo estaba mirando.
    public sealed class DestelloCegador : AtaqueZombi
    {
        public override float Alcance => 10f;
        public override float Enfriamiento => 9f;
        public override float Aviso => 1.1f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Alcance, Aviso, new Color(1f, 0.98f, 0.75f));

        public override void Iniciar(Vector3 blanco)
        {
            SP.Mensajeria.Dibuja.Zona.Explosion(Boca, 0.7f);
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var v = Objetivos[i];
                if (v == null || !v.Salud.IsAlive || DistPlana(v.transform.position, Pos) > Alcance || !Vision.Libre(Boca, v.transform.position + Vector3.up * 0.6f)) continue;
                if (Vector3.Dot(Plano(v.transform.forward).normalized, Plano(Pos - v.transform.position).normalized) < 0.3f) continue;   // mirando a otro lado no afecta
                Danar(v, Dano);
                Poner(v, EstadoV.Cegado, 3.5f);
            }
        }
    }
}
