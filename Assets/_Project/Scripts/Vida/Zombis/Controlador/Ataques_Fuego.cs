using SP.Enemigos;
using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("fuego", "zombis")]
    public sealed class FamiliaFuego : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaFuego.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            17 => new AbrazoEnLlamas(),
            18 => new LluviaDeBrasas(),
            19 => new MuroDeFuego(),
            20 => new BolaDeMagma(),
            _ => new ChorroDeLanzallamas()
        };
    }

    // Lo comun del fuego: colores, llamas sobre las zonas y brasas que solo se ven.
    static class Fuego
    {
        public static readonly Color Naranja = new Color(1f, 0.4f, 0.03f), Amarillo = new Color(1f, 0.8f, 0.15f);
        static Material Mat(Color c) => KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(c), c * 0.55f, 0.7f, 0f, c * 1.4f);

        // Llama extra dentro del relleno de una zona de Aspecto.Fuego: late con ella.
        public static void Lengua(Zona z, Vector3 local, float radio, float alto, Color color)
        {
            if (z.Dibujo == null) return;
            KitDeEnemigo.Pieza(z.Dibujo.transform.GetChild(1), "llama", MallaProcedural.TroncoDeCono(radio, 0.02f, alto, 5), Mat(color), local + Vector3.up * (alto * 0.5f));
        }

        // Bola encendida sin efecto propio (el dano lo hacen las zonas). La gravedad minima evita el chequeo de paredes.
        public static void Chispa(Vector3 desde, Vector3 velocidad, float segundos, float tam, Color color, int autor) =>
            CampoDeEfectos.Lanzar(new Tiro { Pos = desde, Vel = velocidad, Gravedad = 0.01f, Radio = -1f, Vida = segundos, Autor = autor }, CuerpoPlaga.Esfera(1f), color, tam);
    }

    // 16: chorro de 2 s en cono que gira despacio con el zombi; donde barrio queda el piso ardiendo.
    public sealed class ChorroDeLanzallamas : AtaqueZombi
    {
        const float Segundos = 2f, GiroPorSegundo = 30f;
        Zona cono;
        float queda, chispa;
        int n;

        public override float Alcance => 6f;
        public override float Distancia => 4.5f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 8f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCono(Pos, Plano(blanco - Pos).normalized, Alcance, 45f, Aviso, Fuego.Naranja);

        public override void Iniciar(Vector3 blanco)
        {
            queda = Segundos; chispa = 0f; n = 0;
            cono = Zona(new Zona
            {
                Forma = Forma.Cono, Aspecto = Aspecto.Fuego, Pos = Pos, Dir = Frente, Radio = Alcance, Angulo = 45f, Vida = Segundos, Sigue = T,
                DanoPorSegundo = Dano, Estado = EstadoV.Quemado, EstadoMag = 4f, EstadoSegundos = 3f, Color = Fuego.Naranja
            });
        }

        public override void Paso(float dt)
        {
            if (queda <= 0f) return;
            queda -= dt; chispa -= dt;
            while (chispa <= 0f)
            {
                chispa += 0.05f; n++;
                var dir = Quaternion.Euler(Mathf.Sin(n * 1.7f) * 5f, Mathf.Sin(n * 2.4f) * 20f, 0f) * Frente;
                Fuego.Chispa(Pos + Vector3.up * (Yo.Cuerpo.Alto * 0.6f) + Frente * 0.9f, dir * 13f + Vector3.down * 1.2f, Alcance / 14f, 0.1f + 0.05f * (n % 3), n % 2 == 0 ? Fuego.Naranja : Fuego.Amarillo, Autor);
            }
            if (queda > 0f) return;
            var eje = Frente;
            for (int i = 0; i < 3; i++)
                Zona(new Zona { Aspecto = Aspecto.Fuego, Pos = Pos + eje * (2.2f + i * 1.6f), Radio = 0.7f + i * 0.2f, Vida = 4f, DanoPorSegundo = Dano * 0.5f, Estado = EstadoV.Quemado, EstadoMag = 3f, EstadoSegundos = 1.5f, Color = Fuego.Naranja });
        }

        // Mientras echa fuego no camina y gira lento: se lo puede rodear.
        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (queda <= 0f) return false;
            var d = Plano(blanco.transform.position - Pos);
            if (d.sqrMagnitude > 0.01f) T.rotation = Quaternion.RotateTowards(T.rotation, Quaternion.LookRotation(d), GiroPorSegundo * dt);
            return Yo.Fase != 2;
        }

        void Cortar() { queda = 0f; if (cono != null) { cono.Terminada = true; cono.Sigue = null; } cono = null; }
        public override void AlMorir() => Cortar();
        public override void Reiniciar() => Cortar();
    }

    // 17: arde siempre (tocarlo prende), se lanza a abrazar y al morir queda un charco de fuego.
    public sealed class AbrazoEnLlamas : AtaqueZombi
    {
        const float RadioDeContacto = 1.2f;
        Zona aura;
        SupervivienteZombi presa;
        float carga;

        public override float Alcance => 7f;
        public override float Distancia => 5.5f;
        public override float Aviso => 0.9f;
        public override float Enfriamiento => 6f;
        public override float FactorDeVelocidad => carga > 0f ? 2.2f : 1f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, DistPlana(blanco, Pos), 1.2f, Aviso, Fuego.Amarillo);

        public override void Iniciar(Vector3 blanco)
        {
            presa = MasCercano(blanco, 2f);
            if (presa != null) carga = 2.5f;
        }

        public override void Paso(float dt)
        {
            if (!Yo.Salud.IsAlive) return;
            if (aura != null && !aura.Terminada && CampoDeEfectos.Zonas.Contains(aura)) return;
            aura = Zona(new Zona { Aspecto = Aspecto.Nada, Pos = Pos, Sigue = T, Radio = RadioDeContacto, Vida = 2f, Estado = EstadoV.Quemado, EstadoMag = Dano * 0.5f, EstadoSegundos = 3f });
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (carga <= 0f || Yo.Fase == 2) return false;
            carga -= dt;
            if (presa == null || !presa.Salud.IsAlive) { carga = 0f; return false; }
            if (DistPlana(presa.transform.position, Pos) <= 1f)
            {
                carga = 0f;
                Danar(presa, Dano);
                Poner(presa, EstadoV.Quemado, 4f, Dano * 0.5f);
                SP.Mensajeria.Dibuja.Zona.Explosion(Pos + Vector3.up, 0.6f);
                return false;
            }
            Yo.Caminar(presa.transform.position, dt);
            return true;
        }

        void Apagar() { carga = 0f; presa = null; if (aura != null) { aura.Terminada = true; aura.Sigue = null; } aura = null; }

        public override void AlMorir()
        {
            Apagar();
            var z = Zona(new Zona { Aspecto = Aspecto.Fuego, Pos = Pos, Radio = 2f, Demora = 0.4f, Vida = 6f, DanoPorSegundo = Dano * 0.7f, Estado = EstadoV.Quemado, EstadoMag = 4f, EstadoSegundos = 2f, Color = Fuego.Amarillo });
            Fuego.Lengua(z, Vector3.zero, 0.5f, 1.3f, Fuego.Naranja);
        }

        public override void Reiniciar() => Apagar();
    }

    // 18: marca un circulo sobre el blanco y durante 4 s llueven brasas al azar adentro; cada una avisa donde cae.
    public sealed class LluviaDeBrasas : AtaqueZombi
    {
        const float Radio = 3.5f, Segundos = 4f, Caida = 0.7f;
        Zona marca;
        System.Random azar;
        float proxima;
        int n;

        public override float Alcance => 13f;
        public override float Distancia => 8f;
        public override float Aviso => 1.3f;
        public override float Enfriamiento => 11f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), Radio, Aviso, Fuego.Naranja);

        public override void Iniciar(Vector3 blanco)
        {
            azar = new System.Random(Ficha.Semilla);
            proxima = 0f; n = 0;
            marca = Zona(new Zona { Aspecto = Aspecto.Onda, Pos = Suelo(blanco), Radio = Radio, Vida = Segundos, Color = Fuego.Naranja });
            // La marca queda aunque el zombi muera: las brasas ya estan en el aire.
            marca.AlPasar = (z, dt, objetivos) =>
            {
                proxima -= dt;
                while (proxima <= 0f) { proxima += 0.2f; Soltar(z.Pos); }
            };
        }

        void Soltar(Vector3 centro)
        {
            // La primera y una de cada seis van al medio; el resto al azar.
            float a = (float)azar.NextDouble() * Mathf.PI * 2f, k = n++ % 6 == 0 ? 0f : Mathf.Sqrt((float)azar.NextDouble()) * (Radio - 0.6f);
            var p = centro + new Vector3(Mathf.Cos(a) * k, 0f, Mathf.Sin(a) * k);
            Fuego.Chispa(p + Vector3.up * 7f, Vector3.down * (7f / Caida), Caida, 0.2f, n % 2 == 0 ? Fuego.Naranja : Fuego.Amarillo, Autor);
            Zona(new Zona { Aspecto = Aspecto.Fuego, Pos = p, Radio = 0.9f, Demora = Caida, Vida = 0.9f, Dano = Dano, Estado = EstadoV.Quemado, EstadoMag = 3f, EstadoSegundos = 2f, Color = Fuego.Naranja });
        }

        public override void Reiniciar() { if (marca != null) marca.Terminada = true; marca = null; }
    }

    // 19: la palada enciende una zanja hasta mas alla del blanco: un muro de fuego de 8 s que parte el terreno.
    public sealed class MuroDeFuego : AtaqueZombi
    {
        const float Largo = 13f, Ancho = 1.4f, Avance = 0.5f;

        public override float Alcance => 11f;
        public override float Distancia => 7f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 13f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Largo, Ancho, Aviso, Fuego.Amarillo);

        public override void Iniciar(Vector3 blanco)
        {
            var dir = Plano(blanco - Pos); dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Frente;
            var z = Zona(new Zona
            {
                Forma = Forma.Linea, Aspecto = Aspecto.Fuego, Pos = Pos + dir * 1.2f, Dir = dir, Radio = Largo, Ancho = Ancho, Vida = 8f,
                Dano = Dano, DanoPorSegundo = Dano * 0.6f, Estado = EstadoV.Quemado, EstadoMag = 4f, EstadoSegundos = 2f, Color = Fuego.Naranja
            });
            for (int i = 0; i < 22; i++)
                Fuego.Lengua(z, new Vector3((i % 3 - 1) * 0.22f, 0f, (i + 0.5f) / 22f * Largo), 0.34f, 1.2f + 0.5f * ((i * 7) % 3), i % 2 == 0 ? Fuego.Naranja : Fuego.Amarillo);
            // El fuego corre por la zanja en vez de aparecer entero.
            z.Radio = 0.5f;
            z.AlPasar = (zona, dt, objetivos) =>
            {
                zona.Radio = Mathf.Lerp(0.5f, Largo, (zona.Reloj - zona.Demora) / Avance);
                var relleno = zona.Dibujo != null ? zona.Dibujo.transform.GetChild(1) : null;
                if (relleno == null) return;
                for (int i = 0; i < relleno.childCount; i++)
                {
                    var h = relleno.GetChild(i);
                    if (h.localPosition.z > zona.Radio) h.localScale = Vector3.zero;
                }
            };
        }
    }

    // 20: bola de magma lenta que rueda en linea recta y deja un reguero ardiendo; si te pega, ademas te frena.
    public sealed class BolaDeMagma : AtaqueZombi
    {
        const float Velocidad = 4.5f, Segundos = 3.2f;

        public override float Alcance => 12f;
        public override float Distancia => 7f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 9f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Velocidad * Segundos, 1.8f, Aviso, Fuego.Naranja);

        public override void Iniciar(Vector3 blanco)
        {
            var dir = Plano(blanco - Pos); dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Frente;
            var bola = Zona(new Zona
            {
                Aspecto = Aspecto.Onda, Pos = Pos + dir * 1.4f, Dir = dir, Velocidad = dir * Velocidad, Radio = 0.9f, Vida = Segundos,
                Dano = Dano, Color = Fuego.Naranja
            });
            bola.AlAlcanzar = (z, v) => { Poner(v, EstadoV.Lento, 2.5f, 0.55f); Poner(v, EstadoV.Quemado, 3f, 5f); };
            var roca = new GameObject("Bola").transform;
            if (bola.Dibujo != null)
            {
                roca.SetParent(bola.Dibujo.transform, false); roca.localPosition = new Vector3(0f, 0.55f, 0f);
                KitDeEnemigo.Pieza(roca, "nucleo", CuerpoPlaga.Esfera(0.55f), KitDeEnemigo.Luz(Fuego.Naranja), Vector3.zero);
                for (int i = 0; i < 9; i++)
                {
                    var q = Quaternion.Euler(i * 73f, i * 137f, 0f);
                    KitDeEnemigo.Pieza(roca, "costra", CuerpoPlaga.Caja(0.34f, 0.34f, 0.14f), KitDeEnemigo.Material("plaga_oscuro", new Color(0.09f, 0.08f, 0.08f), 0.15f), q * Vector3.forward * 0.52f, q.eulerAngles);
                }
            }
            else CampoDeEfectos.Destruir(roca.gameObject);
            float resto = 0f;
            bola.AlPasar = (z, dt, objetivos) =>
            {
                if (roca != null) roca.Rotate(dt * Velocidad / 0.55f * Mathf.Rad2Deg, 0f, 0f, Space.Self);
                resto -= dt;
                if (resto > 0f) return;
                resto += 0.3f;
                Zona(new Zona { Aspecto = Aspecto.Fuego, Pos = z.Pos, Radio = 0.8f, Demora = 0.15f, Vida = 4f, DanoPorSegundo = Dano * 0.5f, Estado = EstadoV.Quemado, EstadoMag = 3f, EstadoSegundos = 1.5f, Color = Fuego.Naranja });
            };
            SP.Mensajeria.Dibuja.Zona.Explosion(Boca, 0.5f);
        }
    }
}
