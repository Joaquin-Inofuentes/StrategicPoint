using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Vida.Plaga
{
    [FamiliaVida("acido", "zombis")]
    public sealed class FamiliaAcido : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaAcido.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            2 => new VomitoCorrosivo(),
            3 => new SangreAPresion(),
            4 => new MorteroDeBilis(),
            5 => new RastroDeBabosa(),
            _ => new FrascoFermentado()
        };
    }

    // 1: arroja un frasco que queda fermentando en el piso y a los 2,5 s revienta (rompe la proteccion). A tiros se vacia sin reventar.
    public sealed class FrascoFermentado : AtaqueZombi
    {
        const float Fermento = 2.5f, Radio = 3.5f;
        static readonly Color Lima = new Color(0.55f, 1f, 0.1f);

        public override float Alcance => 11f;
        public override float Enfriamiento => 7f;
        public override float Distancia => 8f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), Radio, Aviso + Fermento, Lima);

        public override void Iniciar(Vector3 blanco)
        {
            var meta = new Vector3(blanco.x, CampoDeEfectos.Piso, blanco.z);
            var frasco = ObjetoPlaga.Crear(meta, 10, 0.3f, CuerpoPlaga.Esfera(0.26f), Lima, Fermento, Autor);
            var yo = this;
            frasco.AlPasarObjeto = (o, objetivos) => o.transform.localScale = Vector3.one * (1f + 0.6f * o.Reloj_ / Fermento);
            frasco.AlTerminar = (o, roto) =>
            {
                if (roto) return;
                Zona(new Zona { Pos = meta, Radio = Radio, Vida = 0.5f, Dano = Dano, Estado = EstadoV.Vulnerable, EstadoMag = 0.5f, EstadoSegundos = 5f, Color = Lima });
            };
        }
    }

    // Gotas solo para verse (radio 0: no chocan con nadie; el dano lo hacen las zonas).
    static class Salpicadura
    {
        public static readonly Color Verde = new Color(0.55f, 1f, 0.1f), Sangre = new Color(0.85f, 0.05f, 0.22f);

        public static void Gota(Vector3 desde, Vector3 velocidad, Color color, float tamano) =>
            CampoDeEfectos.Lanzar(new Tiro { Pos = desde, Vel = velocidad, Gravedad = 14f, Radio = 0f, Vida = 1.5f }, CuerpoPlaga.Esfera(0.09f), color, tamano);
    }

    // 2: vomita 2,2 s en un cono fijo de 5 m: dano por segundo y pegote que frena. Mientras vomita no gira: se lo flanquea.
    public sealed class VomitoCorrosivo : AtaqueZombi
    {
        const float Largo = 5f, Angulo = 60f;
        Zona cono;
        float queda, proxima;
        int gota;

        public override float Alcance => 4.6f;
        public override float Enfriamiento => 8f;
        public override float Distancia => 3.5f;

        public override void Iniciar(Vector3 blanco)
        {
            queda = VistaAcido.SegundosDeChorro; proxima = 0f; gota = 0;
            cono = Zona(new Zona { Forma = Forma.Cono, Pos = Pos, Dir = Frente, Radio = Largo, Angulo = Angulo, Vida = queda, DanoPorSegundo = Dano, Estado = EstadoV.Lento, EstadoMag = 0.55f, EstadoSegundos = 1f, Color = Salpicadura.Verde });
        }

        public override bool Mover(float dt, SupervivienteZombi blanco) => queda > 0f;

        public override void Paso(float dt)
        {
            if (queda <= 0f) return;
            queda -= dt; proxima -= dt;
            while (proxima <= 0f)
            {
                proxima += 0.05f; gota++;
                var dir = Quaternion.Euler(0f, Mathf.Sin(gota * 2.39996f) * Angulo * 0.45f, 0f) * cono.Dir;
                Salpicadura.Gota(Boca, dir * (4.5f + 3.5f * Mathf.Abs(Mathf.Sin(gota * 1.7f))) + Vector3.up * (0.6f + Mathf.Sin(gota * 3.1f)), Salpicadura.Verde, 0.8f + 0.7f * Mathf.Abs(Mathf.Sin(gota * 0.9f)));
            }
        }

        void Cortar()
        {
            if (cono != null) cono.Terminada = true;
            cono = null; queda = 0f;
        }

        public override void AlMorir() => Cortar();
        public override void Reiniciar() => Cortar();
    }

    // 3: herirlo le sube la presion (aviso) y revienta las ampollas en 3 m. Muerto no bombea, y a mas de 3 m no llega.
    public sealed class SangreAPresion : AtaqueZombi
    {
        const float Radio = 3f;
        bool herido;

        public override float Alcance => Radio;
        public override float Distancia => 2.4f;
        public override float Enfriamiento => 3.5f;
        public override bool NecesitaLinea => false;
        // Solo ataca si lo hirieron; recien entonces pasa por el ciclo normal (aviso, golpe) de ZombiVida.
        public override Disparador Disparador => herido ? Disparador.Cercania : Disparador.AlSerHerido;
        public override bool Puede(float distancia, bool linea) => herido;

        public override void AlHerido(int dano)
        {
            if (Yo.Fase == 0) herido = true;
        }

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Radio, Aviso, Salpicadura.Sangre);

        public override void Iniciar(Vector3 blanco)
        {
            herido = false;
            Zona(new Zona { Pos = Pos, Radio = Radio, Vida = 1.2f, Dano = Dano, Estado = EstadoV.Quemado, EstadoMag = 4f, EstadoSegundos = 2.5f, Color = Salpicadura.Sangre });
            var centro = Pos + Vector3.up * (Ficha.Alto * 0.7f);
            for (int i = 0; i < 28; i++)
            {
                var dir = Quaternion.Euler(0f, i * 137.5f, 0f) * Vector3.forward;
                Salpicadura.Gota(centro, dir * (2.5f + (i % 4) * 0.9f) + Vector3.up * (1.5f + (i % 3)), Salpicadura.Sangre, 0.9f + (i % 3) * 0.4f);
            }
        }

        public override void Reiniciar() => herido = false;
    }

    // 4: tira por elevacion a 20 m; la marca queda en el piso mientras el proyectil vuela. Se esquiva corriendose.
    public sealed class MorteroDeBilis : AtaqueZombi
    {
        const float Vuelo = 1.3f, Gravedad = 14f, Radio = 2.5f;

        public override float Alcance => 20f;
        public override float Distancia => 14f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 7f;
        public override bool NecesitaLinea => false;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(new Vector3(blanco.x, CampoDeEfectos.Piso, blanco.z), Radio, Aviso + Vuelo, Salpicadura.Verde);

        public override void Iniciar(Vector3 blanco)
        {
            var meta = new Vector3(blanco.x, CampoDeEfectos.Piso, blanco.z);
            var desde = Pos + Vector3.up * (Ficha.Alto * 1.3f) + Frente * 0.4f;
            CampoDeEfectos.Lanzar(new Tiro { Pos = desde, Vel = CampoDeEfectos.Arco(desde, meta, Vuelo, Gravedad), Gravedad = Gravedad, Radio = 0f, Vida = Vuelo + 0.3f }, CuerpoPlaga.Esfera(0.3f), Salpicadura.Verde);
            var z = Zona(new Zona { Pos = meta, Radio = Radio, Demora = Vuelo, Vida = 0.6f, Dano = Dano, Estado = EstadoV.Derribado, EstadoSegundos = 0.8f, Color = Salpicadura.Verde });
            z.AlTerminar = zona =>
            {
                for (int i = 0; i < 18; i++)
                    Salpicadura.Gota(zona.Pos + Vector3.up * 0.3f, Quaternion.Euler(0f, i * 137.5f, 0f) * Vector3.forward * (2f + i % 3) + Vector3.up * (3f + i % 4), Salpicadura.Verde, 1f + (i % 3) * 0.4f);
            };
        }
    }

    // 5: deja un rastro acido por donde pasa; su ataque es resbalar a traves del blanco, dejando la estela encima.
    public sealed class RastroDeBabosa : AtaqueZombi
    {
        const float Cada = 0.8f, VelocidadDeResbalon = 6f, DeMas = 1.6f;
        Vector3 ultima, direccion;
        float queda;
        bool arranco;

        public override float Alcance => 6f;
        public override float Distancia => 4.5f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 6f;

        void Mancha()
        {
            ultima = Pos;
            Zona(new Zona { Pos = Pos, Radio = 0.75f, Vida = 7f, DanoPorSegundo = Dano, Estado = EstadoV.Resbaladizo, EstadoSegundos = 0.8f, Color = new Color(0.66f, 0.85f, 0.12f) });
        }

        public override void Iniciar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            direccion = d.sqrMagnitude > 0.01f ? d.normalized : Frente;
            queda = Mathf.Min(d.magnitude, Alcance) + DeMas;
            Mancha();
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (queda <= 0f) return false;
            float paso = Mathf.Min(queda, VelocidadDeResbalon * dt);
            queda -= paso;
            var nueva = Pos + direccion * paso;
            if (NavMesh.SamplePosition(nueva, out var h, 0.6f, NavMesh.AllAreas)) nueva = h.position;
            T.position = nueva;
            return true;
        }

        public override void Paso(float dt)
        {
            if (!arranco) { arranco = true; ultima = Pos; return; }
            if (DistPlana(Pos, ultima) >= Cada) Mancha();
        }

        public override void AlMorir() { queda = 0f; Mancha(); }
        public override void Reiniciar() { queda = 0f; arranco = false; }
    }
}
