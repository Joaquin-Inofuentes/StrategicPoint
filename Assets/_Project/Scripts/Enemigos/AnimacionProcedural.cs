using UnityEngine;

namespace SP.Enemigos
{
    // Fase de un movimiento repetido: avanza con dt (o con la distancia recorrida), nunca con Time.time.
    public struct Oscilador
    {
        public float Fase;   // en ciclos
        public float Avanzar(float ciclos) { Fase = Mathf.Repeat(Fase + ciclos, 1f); return Seno(); }
        public float Seno(float desfase = 0f) => Mathf.Sin((Fase + desfase) * Mathf.PI * 2f);
    }

    // Resorte amortiguado hacia 0: retrocesos, bamboleos al recibir impacto, antenas.
    public struct Resorte
    {
        public float Valor, Velocidad;
        public void Impulso(float v) => Velocidad += v;
        public float Tick(float dt, float rigidez = 120f, float amortiguacion = 12f)
        {
            while (dt > 0f)
            {
                float h = Mathf.Min(dt, 0.02f); dt -= h;   // pasos cortos: estable con cualquier dt
                Velocidad += (-rigidez * Valor - amortiguacion * Velocidad) * h;
                Valor += Velocidad * h;
            }
            return Valor;
        }
    }

    // Pata (o brazo) de dos huesos en el plano YZ: cadera -> rodilla -> pie. Las piezas visibles se cuelgan de Cadera, Rodilla y Pie.
    public sealed class PataDeDosHuesos
    {
        public Transform Cadera { get; private set; }
        public Transform Rodilla { get; private set; }
        public Transform Pie { get; private set; }
        public float Muslo { get; private set; }
        public float Pierna { get; private set; }

        public PataDeDosHuesos(Transform padre, string nombre, Vector3 posCadera, float muslo, float pierna)
        {
            Muslo = muslo; Pierna = pierna;
            Cadera = KitDeEnemigo.Nodo(padre, nombre + "_Cadera", posCadera);
            Rodilla = KitDeEnemigo.Nodo(Cadera, nombre + "_Rodilla", new Vector3(0f, -muslo, 0f));
            Pie = KitDeEnemigo.Nodo(Rodilla, nombre + "_Pie", new Vector3(0f, -pierna, 0f));
        }

        // Angulos en grados (giro sobre X; positivo lleva el hueso hacia atras).
        public void Pose(float cadera, float rodilla)
        {
            Cadera.localRotation = Quaternion.Euler(cadera, 0f, 0f);
            Rodilla.localRotation = Quaternion.Euler(rodilla, 0f, 0f);
        }

        // Lleva el pie a (z adelante, y arriba) respecto de la cadera (y negativo = abajo). rodillaAdelante = humana; false = invertida.
        public void Apoyar(float z, float y, bool rodillaAdelante = true)
        {
            Resolver(z, y, Muslo, Pierna, rodillaAdelante, out float c, out float r);
            Pose(c, r);
        }

        public static void Resolver(float z, float y, float muslo, float pierna, bool rodillaAdelante, out float cadera, out float rodilla)
        {
            float d = Mathf.Clamp(Mathf.Sqrt(z * z + y * y), Mathf.Abs(muslo - pierna) + 0.001f, muslo + pierna - 0.001f);
            float haciaElPie = Mathf.Atan2(-z, -y) * Mathf.Rad2Deg;
            float a = Mathf.Acos(Mathf.Clamp((muslo * muslo + d * d - pierna * pierna) / (2f * muslo * d), -1f, 1f)) * Mathf.Rad2Deg;
            float doblez = 180f - Mathf.Acos(Mathf.Clamp((muslo * muslo + pierna * pierna - d * d) / (2f * muslo * pierna), -1f, 1f)) * Mathf.Rad2Deg;
            float s = rodillaAdelante ? 1f : -1f;
            cadera = haciaElPie - s * a; rodilla = s * doblez;
        }
    }

    public static class AnimacionProcedural
    {
        // Recorrido del pie en un paso (fase 0..1): mitad apoyado yendo hacia atras, mitad en el aire hacia adelante. x = avance, y = altura.
        public static Vector2 Paso(float fase, float zancada, float altura)
        {
            fase = Mathf.Repeat(fase, 1f);
            if (fase < 0.5f) return new Vector2(Mathf.Lerp(0.5f, -0.5f, fase * 2f) * zancada, 0f);
            float k = (fase - 0.5f) * 2f;
            return new Vector2(Mathf.Lerp(-0.5f, 0.5f, k) * zancada, Mathf.Sin(k * Mathf.PI) * altura);
        }

        // Fase de la zancada segun lo caminado (los pies no patinan).
        public static float AvanceDeZancada(float metros, float zancada) => zancada > 0.001f ? metros / (zancada * 2f) : 0f;

        public static void Girar(Transform t, Vector3 eje, float gradosPorSegundo, float dt)
        {
            if (t != null) t.localRotation *= Quaternion.AngleAxis(gradosPorSegundo * dt, eje);
        }

        // Torreta o cabeza con inercia: devuelve el nuevo yaw.
        public static float GirarConInercia(float actual, float objetivo, ref float velocidad, float suavizado, float maxGradosPorSegundo, float dt) =>
            Mathf.SmoothDampAngle(actual, objetivo, ref velocidad, suavizado, maxGradosPorSegundo, dt);

        // Muerte: el modelo (origen en los pies) se vuelca 'grados' sobre 'eje', acelerando, y sube 'alzado' para no hundirse.
        public static void Desplome(Transform modelo, float t, float duracion, float grados, Vector3 eje, float alzado)
        {
            if (modelo == null) return;
            float k = Mathf.Clamp01(t / Mathf.Max(0.01f, duracion)); k *= k;
            modelo.localRotation = Quaternion.AngleAxis(grados * k, eje);
            var p = modelo.localPosition;
            p.y = -SP.Actors.SoldierMotor.PivoteSobrePiso + alzado * k; modelo.localPosition = p;
        }

        // Caida en espiral de un volador derribado. Mueve 'cuerpo' en el mundo; true cuando llego a pisoY (+ pivote).
        public static bool CaidaEnEspiral(Transform cuerpo, ref float velocidadVertical, float t, float pisoY, float dt)
        {
            velocidadVertical -= 9.8f * dt;
            var p = cuerpo.position;
            p.x += Mathf.Cos(t * 7f) * 1.5f * dt; p.z += Mathf.Sin(t * 7f) * 1.5f * dt;
            p.y += velocidadVertical * dt;
            float fondo = pisoY + SP.Actors.SoldierMotor.PivoteSobrePiso;
            bool llego = p.y <= fondo;
            if (llego) p.y = fondo;
            else cuerpo.Rotate(35f * dt, 540f * dt, 0f, Space.Self);
            cuerpo.position = p;
            return llego;
        }
    }
}
