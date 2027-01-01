using System.Collections.Generic;
using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("voltio", "zombis")]
    public sealed class FamiliaVoltio : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaVoltio.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            22 => new PistaDeEscarcha(),
            23 => new ArcoVoltaico(),
            24 => new PulsoElectrico(),
            25 => new DescargaEstatica(),
            _ => new AlientoGelido()
        };
    }

    // 21: sopla 2,4 s en cono. Cada rafaga frena mas; a la sexta congela 2 s. Una pared entre ambos corta el soplo.
    public sealed class AlientoGelido : AtaqueZombi
    {
        const float Soplo = 2.4f, Rafaga = 0.3f, Angulo = 50f;
        const int RafagasParaCongelar = 6;
        readonly Dictionary<SupervivienteZombi, int> frio = new Dictionary<SupervivienteZombi, int>();
        float queda, tic;
        Zona niebla;

        public override float Alcance => 7f;
        public override float Distancia => 5f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 9f;
        public override bool NecesitaLinea => false;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCono(Pos, Plano(blanco - Pos).normalized, Alcance, Angulo, Aviso, new Color(0.6f, 0.95f, 1f));

        public override void Iniciar(Vector3 blanco)
        {
            frio.Clear(); queda = Soplo; tic = Rafaga;
            niebla = Zona(new Zona { Forma = Forma.Cono, Pos = Pos, Dir = Frente, Radio = Alcance, Angulo = Angulo, Vida = Soplo, Sigue = T, Aspecto = Aspecto.Nube, Color = new Color(0.75f, 0.92f, 1f) });
        }

        public override void Paso(float dt)
        {
            if (queda <= 0f) return;
            if (Yo.Fase != 2) { Cortar(); return; }
            queda -= dt; tic += dt;
            if (tic < Rafaga) return;
            tic -= Rafaga;
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var v = Objetivos[i];
                if (v == null || !v.Salud.IsAlive) continue;
                Vector3 d = Plano(v.transform.position - Pos);
                if (d.magnitude > Alcance || Vector3.Angle(Frente, d) > Angulo * 0.5f || !Vision.Libre(Boca, v.transform.position + Vector3.up * 0.6f)) continue;
                frio.TryGetValue(v, out var n);
                frio[v] = ++n;
                Danar(v, Dano);
                Poner(v, EstadoV.Lento, 2.5f, Mathf.Max(0.25f, 0.85f - 0.12f * n));
                if (n == RafagasParaCongelar) Poner(v, EstadoV.Congelado, 2f);
            }
        }

        // Sopla plantado y gira despacio: flanqueandolo de cerca tambien se sale del cono.
        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (queda <= 0f) return false;
            Yo.Mirar(blanco.transform.position - Pos, dt * 0.1f);
            return true;
        }

        void Cortar()
        {
            queda = 0f;
            if (niebla != null) niebla.Terminada = true;
            niebla = null; frio.Clear();
        }

        public override void AlMorir() => Cortar();
        public override void Reiniciar() => Cortar();
    }

    // 22: una pista de hielo de 3,5 m: se patina; el que va rapido se cae. Caminando despacio o quieto casi no hace nada.
    public sealed class PistaDeEscarcha : AtaqueZombi
    {
        const float Segura = 1.5f;   // m/s
        readonly Dictionary<SupervivienteZombi, Vector3> antes = new Dictionary<SupervivienteZombi, Vector3>();
        readonly Dictionary<SupervivienteZombi, float> proxima = new Dictionary<SupervivienteZombi, float>();

        public override float Alcance => 9f;
        public override float Distancia => 6f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 10f;
        public override bool SigueApuntando => true;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), 3.5f, Aviso, new Color(0.6f, 0.95f, 1f));

        public override void Iniciar(Vector3 blanco)
        {
            antes.Clear(); proxima.Clear();
            Zona(new Zona
            {
                Pos = Suelo(blanco), Radio = 3.5f, Vida = 8f, Dano = Dano, Estado = EstadoV.Resbaladizo, EstadoSegundos = 0.5f,
                Color = new Color(0.72f, 0.9f, 1f), AlPasar = Patinar
            });
        }

        void Patinar(Zona z, float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (dt <= 0f) return;
            for (int i = 0; i < objetivos.Count; i++)
            {
                var v = objetivos[i];
                if (v == null || !v.Salud.IsAlive) continue;
                Vector3 p = v.transform.position;
                bool visto = antes.TryGetValue(v, out var q);
                antes[v] = p;
                if (!visto || !z.Contiene(p) || DistPlana(p, q) / dt < Segura) continue;
                if (proxima.TryGetValue(v, out var cuando) && z.Reloj < cuando) continue;
                proxima[v] = z.Reloj + 1.5f;
                Danar(v, Dano + 8);
                Poner(v, EstadoV.Derribado, 0.8f);
            }
        }

        public override void Reiniciar() { antes.Clear(); proxima.Clear(); }
    }

    // 23: un rayo al mas cercano que salta a los que esten a menos de 4 m (hasta 3). Corto alcance: alejarse o separarse.
    public sealed class ArcoVoltaico : AtaqueZombi
    {
        const float Salto = 4f;
        const int Blancos = 3;
        readonly List<SupervivienteZombi> cadena = new List<SupervivienteZombi>(Blancos);

        public override float Alcance => 8f;
        public override float Distancia => 6f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 6f;
        public override bool SigueApuntando => true;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Alcance, Aviso, new Color(0.45f, 0.62f, 1f));

        public override void Iniciar(Vector3 blanco)
        {
            cadena.Clear();
            Vector3 desde = Pos + Vector3.up * (Yo.Cuerpo.Alto * 1.1f);
            var v = MasCercano(blanco, 2f) ?? MasCercano(Pos, Alcance);
            if (v == null || DistPlana(v.transform.position, Pos) > Alcance || !Vision.Libre(Boca, v.transform.position + Vector3.up * 0.6f)) return;
            while (v != null)
            {
                Vector3 hasta = v.transform.position + Vector3.up * 0.2f;
                SP.Mensajeria.Dibuja.Zona.Rayo(desde, hasta, new Color(0.55f, 0.75f, 1f), 0.14f, 0.45f);
                cadena.Add(v);
                Danar(v, cadena.Count == 1 ? Dano : Dano * 2 / 3);
                Poner(v, EstadoV.MiraSacudida, 1.5f);
                desde = hasta;
                v = cadena.Count < Blancos ? Siguiente(v) : null;
            }
        }

        SupervivienteZombi Siguiente(SupervivienteZombi de)
        {
            SupervivienteZombi mejor = null; float md = Salto;
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var o = Objetivos[i];
                if (o == null || !o.Salud.IsAlive || cadena.Contains(o)) continue;
                float d = DistPlana(o.transform.position, de.transform.position);
                if (d < md && Vision.Libre(de.transform.position + Vector3.up * 0.6f, o.transform.position + Vector3.up * 0.6f)) { md = d; mejor = o; }
            }
            return mejor;
        }

        public override void Reiniciar() => cadena.Clear();
    }

    // 24: onda de 10 m que apaga HUD, minimapa y mira 5 s. Carga larga y visible: matarlo antes.
    public sealed class PulsoElectrico : AtaqueZombi
    {
        const float Radio = 10f;

        public override float Alcance => 8f;
        public override float Distancia => 5.5f;
        public override float Aviso => 1.6f;
        public override float Enfriamiento => 14f;
        public override bool NecesitaLinea => false;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Radio, Aviso, new Color(0.45f, 0.62f, 1f));

        public override void Iniciar(Vector3 blanco)
        {
            Zona(new Zona
            {
                Forma = Forma.Anillo, Aspecto = Aspecto.Onda, Pos = Pos, Radio = Radio, Ancho = 1.2f, Vida = 0.9f, Dano = Dano,
                Estado = EstadoV.HudApagado, EstadoSegundos = 5f, Color = new Color(0.45f, 0.62f, 1f)
            });
            SP.Mensajeria.Dibuja.Zona.Explosion(Pos + Vector3.up, 0.6f);
        }
    }

    // 25: junta carga con cada metro que camina y la descarga al tener a alguien cerca: radio, dano y traba del arma crecen con ella.
    // Pegarle la drena y lo frena.
    public sealed class DescargaEstatica : AtaqueZombi
    {
        const float MetrosParaLlena = 18f;
        float carga, frenado;
        Vector3 previa;

        public float Carga => carga;
        public override float Alcance => 3.8f;
        public override float Distancia => 3f;
        public override float Aviso => 0.9f;
        public override float Enfriamiento => 4f;
        public override float FactorDeVelocidad => frenado > 0f ? 0.45f : 1f + 0.25f * carga;
        public override byte Dato => (byte)Mathf.RoundToInt(carga * 15f);

        public override void Paso(float dt)
        {
            frenado -= dt;
            float d = DistPlana(Pos, previa); previa = Pos;
            if (d < 1f) carga = Mathf.Min(1f, carga + d / MetrosParaLlena);
        }

        public override void AlHerido(int dano) { carga = Mathf.Max(0f, carga - dano / 250f); frenado = 0.6f; }

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, 3.5f + 2.5f * carga, Aviso, new Color(0.45f, 0.62f, 1f));

        public override void Iniciar(Vector3 blanco)
        {
            float radio = 3.5f + 2.5f * carga;
            Zona(new Zona
            {
                Pos = Pos, Radio = radio, Vida = 0.4f, Dano = Mathf.RoundToInt(Dano * (1f + 1.5f * carga)), Aspecto = Aspecto.Hilos,
                Estado = EstadoV.ArmaTrabada, EstadoSegundos = 2f + 2f * carga, Color = new Color(0.55f, 0.75f, 1f)
            });
            for (int i = 0; i < 6; i++)
                SP.Mensajeria.Dibuja.Zona.Rayo(Pos + Vector3.up, Pos + Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0f, 0.1f, radio), new Color(0.55f, 0.75f, 1f), 0.1f, 0.3f);
            carga = 0f;
        }

        public override void Reiniciar() { carga = 0f; frenado = 0f; previa = Pos; }
    }
}
