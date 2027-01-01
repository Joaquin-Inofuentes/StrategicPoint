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
            47 => new SurcoDeAstillas(),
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

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), Radio, Aviso + Vuelo, new Color(1f, 0.45f, 0.1f));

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
                SP.Mensajeria.Dibuja.Zona.Explosion(Pos + Vector3.up * 0.2f, 0.7f);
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

    // 47: hunde el frontal y levanta una grieta de astillas que avanza hasta el blanco y queda 4 s como barrera. Se esquiva de costado.
    public sealed class SurcoDeAstillas : AtaqueZombi
    {
        const float Paso_ = 1.4f, Radio = 0.9f, Barrera = 4f;
        static readonly Color Hueso = new Color(0.86f, 0.8f, 0.62f);

        public override float Alcance => 11f;
        public override float Distancia => 8f;
        public override float Aviso => 1.1f;
        public override float Enfriamiento => 8f;

        public override void AlAvisar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, d, Mathf.Min(d.magnitude + 2f, 12f), Radio * 2f, Aviso, Hueso);
        }

        public override void Iniciar(Vector3 blanco)
        {
            var d = Plano(blanco - Pos);
            var dir = d.sqrMagnitude > 0.01f ? d.normalized : Frente;
            float largo = Mathf.Min(d.magnitude + 2f, 12f);
            int n = 0;
            for (float x = 1.4f; x <= largo; x += Paso_, n++)
                Zona(new Zona { Pos = Pos + dir * x, Radio = Radio, Demora = n * 0.07f, Vida = Barrera, Dano = Dano, DanoPorSegundo = 1f, Estado = EstadoV.Lento, EstadoMag = 0.45f, EstadoSegundos = 1.5f, Aspecto = Aspecto.Bloques, Color = Hueso });
        }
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

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), Radio, Aviso + 0.6f, new Color(1f, 0.45f, 0.1f));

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
            SP.Mensajeria.Dibuja.Zona.Explosion(suelo + Vector3.up * 0.3f, 0.9f);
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

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(Pos), Radio, Aviso, new Color(1f, 0.45f, 0.1f));

        public override void Iniciar(Vector3 blanco)
        {
            Zona(new Zona
            {
                Forma = Forma.Anillo, Pos = Pos, Radio = Radio, Ancho = 1.2f, Vida = 0.8f, Dano = Dano, Aspecto = Aspecto.Onda,
                Color = new Color(0.4f, 0.37f, 0.35f), Estado2 = EstadoV.Derribado, EstadoSegundos = 1.3f
            });
            SP.Mensajeria.Dibuja.Zona.Explosion(Pos + Frente * 0.4f + Vector3.up * 0.2f, 1f);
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
            SP.Mensajeria.Dibuja.Zona.AvisoCono(Pos, Plano(blanco - Pos), Alcance, Barrido * 2f, Aviso, new Color(0.9f, 0.2f, 0.4f));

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
