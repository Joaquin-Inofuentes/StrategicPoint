using SP.Enemigos;
using UnityEngine;

namespace SP.Bestiario
{
    // Señas de cada modulo: una pieza grande por movimiento, ataque, defensa y habilidad. Sirven para leer la mecanica de lejos (el counter
    // se ve en el cuerpo) y para que dos tipos de la misma familia no tengan la misma silueta. Las medidas salen del tamaño del cuerpo ya
    // armado (u), asi sirven igual en un rastrero de medio metro que en un coloso.
    public sealed partial class CuerpoDeBestiario
    {
        Bounds caja;      // del cuerpo con su adorno, en el espacio de Raiz
        float u;          // unidad de las señas
        Transform soporte;
        Material vivo;   // el acento sin tanto brillo: en piezas grandes el emisivo del acento quema a blanco

        void Senas(FichaDeEnemigo f)
        {
            bool primera = true;
            foreach (var m in Raiz.GetComponentsInChildren<MeshFilter>())
            {
                var b = m.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var p = Raiz.InverseTransformPoint(m.transform.TransformPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))));
                    if (primera) { caja = new Bounds(p, Vector3.zero); primera = false; } else caja.Encapsulate(p);
                }
            }
            u = Mathf.Clamp(Mathf.Max(caja.size.y, caja.size.x) * 0.55f, 0.55f, 1.25f);
            soporte = bipedo != null ? bipedo.Torso : tronco != null && silueta != Silueta.Gusano && silueta != Silueta.Raigon ? tronco : Raiz;
            vivo = KitDeEnemigo.Material("best_" + f.Paleta + "_sena", Acento * 0.6f, 0.35f, 0f, Acento * 0.25f);
            SenaDeMovimiento(f.Locomocion);
            SenaDeAtaque(f.Ataque);
            SenaDeDefensa(f.Defensa);
            SenaDeHabilidad(f.Habilidad);
        }

        // Pieza puesta en coordenadas de Raiz y colgada del tronco (acompaña la animacion).
        void S(Mesh m, Material mat, float x, float y, float z, float rx = 0f, float ry = 0f, float rz = 0f)
        {
            var r = Pz(Raiz, "Sena", m, mat, V(x, y, z), V(rx, ry, rz));
            r.transform.SetParent(soporte, true);
        }

        float Arriba => caja.max.y;
        float Atras => caja.min.z;
        float Adelante => caja.max.z;
        float Izq => caja.min.x;
        float Der => caja.max.x;
        float Medio => caja.center.y;
        float Bajo => Mathf.Max(0.05f, caja.min.y);

        Mesh Palo(float largo, float grueso = 0.05f) => MallaProcedural.Cilindro(grueso * u, largo * u, 6);
        Mesh Bloque(float x, float y, float z) => Caja(x * u, y * u, z * u);
        Mesh Pico(float ancho, float largo) => Cono(ancho * u, 0.004f, largo * u, 6);
        Mesh Bola(float r) => Esf(r * u);

        void SenaDeMovimiento(Locomocion l)
        {
            switch (l)
            {
                case Locomocion.Corre:     // aletas largas hacia atras, a la altura de la cadera
                    S(Bloque(0.06f, 0.14f, 0.7f), dura, Izq, Bajo + 0.25f * u, Atras - 0.15f * u, 15f, -12f);
                    S(Bloque(0.06f, 0.14f, 0.7f), dura, Der, Bajo + 0.25f * u, Atras - 0.15f * u, 15f, 12f);
                    break;
                case Locomocion.Salta:     // dos codos de resorte que sobresalen arriba y atras
                    S(Palo(0.8f, 0.07f), ropa, Izq - 0.05f * u, Medio, Atras, 45f);
                    S(Palo(0.8f, 0.07f), ropa, Der + 0.05f * u, Medio, Atras, 45f);
                    S(Bola(0.14f), dura, Izq - 0.05f * u, Medio + 0.28f * u, Atras - 0.28f * u);
                    S(Bola(0.14f), dura, Der + 0.05f * u, Medio + 0.28f * u, Atras - 0.28f * u);
                    break;
                case Locomocion.Repta:     // faldon ancho pegado al piso
                    S(Bloque(1.5f, 0.1f, 0.5f), ropa, 0f, Bajo + 0.05f * u, Atras);
                    break;
                case Locomocion.Embiste:   // espolon adelante, a media altura
                    S(Pico(0.22f, 0.65f), dura, 0f, Medio - 0.1f * u, Adelante + 0.2f * u, 90f);
                    break;
                case Locomocion.Zigzag:    // una sola aleta, ladeada
                    S(Bloque(0.08f, 0.7f, 0.45f), dura, Der + 0.2f * u, Medio + 0.2f * u, Atras, 0f, 0f, -35f);
                    break;
                case Locomocion.Parpadea:  // esquirlas flotando alrededor
                    S(Bola(0.13f), vivo, Izq - 0.3f * u, Arriba - 0.1f * u, 0f);
                    S(Bola(0.1f), vivo, Der + 0.35f * u, Medio + 0.1f * u, 0f);
                    S(Bola(0.08f), vivo, Der + 0.1f * u, Arriba + 0.2f * u, Atras);
                    break;
                case Locomocion.Flota:     // vejiga encima
                    S(Bola(0.3f), piel, 0f, Arriba + 0.35f * u, Atras * 0.5f);
                    S(Palo(0.3f, 0.025f), ropa, 0f, Arriba + 0.05f * u, Atras * 0.5f);
                    break;
                case Locomocion.Cava:      // palas delanteras
                    S(Bloque(0.34f, 0.09f, 0.5f), dura, Izq, Bajo + 0.18f * u, Adelante + 0.12f * u, -25f, -20f);
                    S(Bloque(0.34f, 0.09f, 0.5f), dura, Der, Bajo + 0.18f * u, Adelante + 0.12f * u, -25f, 20f);
                    break;
                case Locomocion.Acecha:    // capucha ancha y baja sobre la cabeza
                    S(Cono(0.55f * u, 0.12f * u, 0.3f * u, 8), ropa, 0f, Arriba + 0.02f * u, 0.05f);
                    break;
                case Locomocion.Rueda:     // dos aros laterales
                    S(MallaProcedural.Anillo(0.42f * u, 0.1f * u, 14), dura, Izq - 0.06f * u, Bajo + 0.42f * u, 0f, 0f, 0f, 90f);
                    S(MallaProcedural.Anillo(0.42f * u, 0.1f * u, 14), dura, Der + 0.06f * u, Bajo + 0.42f * u, 0f, 0f, 0f, 90f);
                    break;
                case Locomocion.Anida:     // nido: dos caparazones abiertos a los lados, pegados al piso
                    S(MallaProcedural.Cupula(0.5f * u, 10, 3), ropa, Izq - 0.15f * u, Bajo, -0.1f * u);
                    S(MallaProcedural.Cupula(0.5f * u, 10, 3), ropa, Der + 0.15f * u, Bajo, -0.1f * u);
                    break;
                case Locomocion.Fijo:      // cepo de piedras que lo clava al piso
                    for (int i = 0; i < 6; i++)
                        S(Pico(0.17f, 0.42f), dura, Mathf.Cos(i * 1.047f) * (caja.extents.x + 0.15f * u), 0.18f * u, Mathf.Sin(i * 1.047f) * (caja.extents.z + 0.15f * u));
                    break;
            }
        }

        void SenaDeAtaque(Ataque a)
        {
            switch (a)
            {
                case Ataque.Mazazo:    // dos cabezas de maza a los lados
                    S(Bloque(0.4f, 0.4f, 0.4f), dura, Izq - 0.2f * u, Medio, 0.15f * u);
                    S(Bloque(0.4f, 0.4f, 0.4f), dura, Der + 0.2f * u, Medio, 0.15f * u);
                    break;
                case Ataque.Escupe:    // trompa larga
                    S(Palo(0.6f, 0.1f), piel, 0f, Arriba - 0.35f * u, Adelante + 0.22f * u, 90f);
                    S(MallaProcedural.Anillo(0.13f * u, 0.06f * u, 10), vivo, 0f, Arriba - 0.35f * u, Adelante + 0.52f * u, 90f);
                    break;
                case Ataque.Estalla:   // buche enorme al frente y abajo
                    S(Bola(0.38f), vivo, 0f, Medio - 0.15f * u, Adelante);
                    break;
                case Ataque.Cable:     // brazo de gancho extendido a un costado
                    S(Palo(0.95f, 0.045f), dura, Der + 0.4f * u, Medio + 0.1f * u, 0.1f * u, 0f, 0f, 90f);
                    S(MallaProcedural.Anillo(0.2f * u, 0.07f * u, 10), vivo, Der + 0.98f * u, Medio + 0.1f * u, 0.1f * u, 90f);
                    break;
                case Ataque.Rayo:      // vara con bulbo, alta e inclinada
                    S(Palo(0.9f, 0.035f), dura, Izq - 0.1f * u, Arriba + 0.1f * u, 0.2f * u, 35f, 0f, 20f);
                    S(Bola(0.14f), vivo, Izq - 0.25f * u, Arriba + 0.45f * u, 0.45f * u);
                    break;
                case Ataque.Lluvia:    // tubo de mortero hacia arriba y atras
                    S(Cono(0.14f * u, 0.22f * u, 0.75f * u, 8), dura, 0.12f * u, Arriba + 0.1f * u, Atras, -35f);
                    break;
                case Ataque.Rocia:     // dos tanques bajos a los costados
                    S(MallaProcedural.Capsula(0.18f * u, 0.65f * u, 8, 2), ropa, Izq - 0.12f * u, Bajo + 0.4f * u, -0.15f * u, 90f);
                    S(MallaProcedural.Capsula(0.18f * u, 0.65f * u, 8, 2), ropa, Der + 0.12f * u, Bajo + 0.4f * u, -0.15f * u, 90f);
                    break;
                case Ataque.Grito:     // bocina ancha al frente
                    S(Cono(0.07f * u, 0.38f * u, 0.45f * u, 10), dura, 0f, Arriba - 0.25f * u, Adelante + 0.2f * u, 90f);
                    break;
                case Ataque.Drena:     // aguijon largo hacia abajo y adelante
                    S(Pico(0.09f, 0.9f), vivo, 0f, Medio - 0.25f * u, Adelante + 0.22f * u, 135f);
                    break;
                case Ataque.Topetazo:  // testuz: una barra ancha
                    S(Bloque(1.05f, 0.2f, 0.18f), dura, 0f, Arriba - 0.18f * u, Adelante);
                    break;
                case Ataque.Rafaga:    // cuatro cuchillas al frente y afuera
                    for (int i = 0; i < 4; i++)
                        S(Pico(0.07f, 0.6f), dura, (i % 2 == 0 ? Izq : Der), Medio + (i < 2 ? 0.2f : -0.2f) * u, Adelante, 90f, i % 2 == 0 ? -30f : 30f);
                    break;
            }
        }

        void SenaDeDefensa(Defensa d)
        {
            switch (d)
            {
                case Defensa.Pulso:     // dos aros parados, delante y detras
                    S(MallaProcedural.Anillo(0.55f * u, 0.09f * u, 16), dura, 0f, Medio, Adelante + 0.1f * u, 90f);
                    S(MallaProcedural.Anillo(0.55f * u, 0.09f * u, 16), dura, 0f, Medio, Atras - 0.1f * u, 90f);
                    break;
                case Defensa.Frente:    S(Bloque(0.75f, 0.85f, 0.07f), dura, 0f, Mathf.Max(0.43f * u, Medio), Adelante + 0.06f * u); break;
                case Defensa.Umbral:    S(Bloque(0.55f, 0.55f, 0.12f), dura, 0f, Medio, Atras - 0.05f * u); S(Bloque(0.95f, 0.16f, 0.4f), dura, 0f, Arriba - 0.2f * u, 0f); break;
                case Defensa.Regenera:  for (int i = 0; i < 3; i++) S(Bola(0.17f - 0.03f * i), vivo, Izq + 0.1f * u * i, Arriba - 0.15f * u * i, Atras * 0.6f); break;
                case Defensa.Caparazon: S(MallaProcedural.Cupula(0.55f * u, 10, 4), dura, 0f, Medio, Atras * 0.7f, -60f); break;
                case Defensa.Esquiva:   S(Bloque(0.05f, 0.5f, 0.6f), ropa, 0f, Medio, Atras - 0.3f * u, 30f); break;
                case Defensa.Sigilo:    S(Cono(0.5f * u, 0.1f * u, 0.8f * u, 8), ropa, 0f, Medio - 0.1f * u, Atras * 0.8f); break;
                case Defensa.Lejania:   for (int i = -1; i <= 1; i++) S(Palo(0.55f, 0.03f), dura, i * 0.28f * u, Arriba + 0.18f * u, Atras * 0.8f, -20f, 0f, -i * 30f); break;
                case Defensa.Tope:      S(MallaProcedural.Anillo(Mathf.Max(caja.extents.x, caja.extents.z) + 0.12f * u, 0.12f * u, 18), dura, 0f, Medio, 0f); break;
                case Defensa.Nuca:      S(Bola(0.27f), vivo, 0f, Arriba - 0.05f * u, Atras - 0.1f * u); break;
                case Defensa.Espinas:
                    for (int i = 0; i < 7; i++) { float r = (i - 3) * 0.5f; S(Pico(0.07f, 0.5f), dura, Mathf.Sin(r) * (caja.extents.x + 0.12f * u), Medio + Mathf.Cos(r) * (caja.extents.y + 0.1f * u), Atras * 0.4f, 0f, 0f, -r * Mathf.Rad2Deg); }
                    break;
            }
        }

        void SenaDeHabilidad(Habilidad h)
        {
            float t = Arriba;
            switch (h)
            {
                case Habilidad.Bramido:   S(Cono(0.06f * u, 0.3f * u, 0.55f * u, 8), dura, Izq - 0.2f * u, Medio + 0.25f * u, 0f, 0f, 0f, 90f); S(Cono(0.06f * u, 0.3f * u, 0.55f * u, 8), dura, Der + 0.2f * u, Medio + 0.25f * u, 0f, 0f, 0f, -90f); break;
                case Habilidad.Llama:     S(Cono(0.06f * u, 0.3f * u, 0.55f * u, 8), vivo, -0.2f * u, t + 0.22f * u, Atras * 0.5f, -15f, 0f, 20f); break;
                case Habilidad.Cura:      S(Palo(0.95f), dura, Izq - 0.1f * u, t, 0f); S(Bloque(0.55f, 0.13f, 0.08f), vivo, Izq - 0.1f * u, t + 0.3f * u, 0f); break;
                case Habilidad.Furia:     S(Pico(0.14f, 0.75f), vivo, Izq, t + 0.1f * u, 0f, 0f, 0f, 40f); S(Pico(0.14f, 0.75f), vivo, Der, t + 0.1f * u, 0f, 0f, 0f, -40f); break;
                case Habilidad.Acelera:   S(Palo(1.1f, 0.03f), dura, Der, t + 0.1f * u, Atras * 0.6f); S(Bloque(0.04f, 0.32f, 0.6f), vivo, Der, t + 0.48f * u, Atras * 0.6f - 0.3f * u); break;
                case Habilidad.Escuda:    S(MallaProcedural.Anillo(0.55f * u, 0.09f * u, 18), vivo, 0f, t + 0.3f * u, 0f); break;
                case Habilidad.Telarana:  for (int i = -1; i <= 1; i += 2) { S(Palo(0.9f, 0.035f), ropa, i * (caja.extents.x + 0.25f * u), Medio + 0.35f * u, Atras, 0f, 0f, i * 60f); S(Palo(0.7f, 0.035f), ropa, i * (caja.extents.x + 0.6f * u), Medio + 0.28f * u, Atras, 0f, 0f, -i * 20f); } break;
                case Habilidad.Iman:      S(Bloque(0.6f, 0.14f, 0.14f), dura, 0f, t + 0.1f * u, Atras * 0.5f); S(Bloque(0.14f, 0.42f, 0.14f), vivo, -0.23f * u, t + 0.37f * u, Atras * 0.5f); S(Bloque(0.14f, 0.42f, 0.14f), vivo, 0.23f * u, t + 0.37f * u, Atras * 0.5f); break;
                case Habilidad.Mina:      S(Bola(0.2f), dura, Izq - 0.1f * u, Bajo + 0.2f * u, Atras * 0.7f); S(Bola(0.2f), dura, Der + 0.1f * u, Bajo + 0.2f * u, Atras * 0.7f); S(Bola(0.2f), vivo, 0f, Bajo + 0.3f * u, Atras - 0.2f * u); break;
                case Habilidad.Revive:    S(Palo(1f, 0.035f), ropa, Der + 0.05f * u, t - 0.05f * u, Adelante * 0.7f, 20f); S(Bola(0.15f), vivo, Der + 0.05f * u, t + 0.42f * u, Adelante * 0.7f + 0.17f * u); S(MallaProcedural.Anillo(0.22f * u, 0.04f * u, 10), dura, Der + 0.05f * u, t + 0.42f * u, Adelante * 0.7f + 0.17f * u, 90f); break;
                case Habilidad.Evade:     S(Palo(1f, 0.055f), piel, 0f, Medio, Atras - 0.45f * u, 75f); S(Bola(0.18f), dura, 0f, Medio + 0.13f * u, Atras - 0.95f * u); break;
                case Habilidad.Vela:      S(Bloque(1.15f, 0.8f, 0.04f), ropa, 0f, t + 0.15f * u, Atras - 0.08f * u, -10f); break;
            }
        }
    }
}
