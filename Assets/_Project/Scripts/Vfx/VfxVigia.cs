using System.Collections.Generic;
using SP.Ambiente;
using SP.Bestiario;
using SP.Zombis;
using UnityEngine;
using Peligro = SP.Ambiente.Peligro;

namespace SP.Vfx
{
    // Efectos que salen de MIRAR listas publicas de otros modulos, sin tocar sus archivos: peligros de ambiente
    // (lavado de rotor, bandas de viento del huracan) y rasgos activos del bestiario. Solo lee.
    public sealed class VfxVigia : MonoBehaviour
    {
        const float Cada = 0.15f;
        float resto;
        int pasada;

        public static void Crear()
        {
            var go = new GameObject("SP_VfxVigia");
            DontDestroyOnLoad(go);
            go.AddComponent<VfxVigia>();
            go.AddComponent<VfxHistoria>();
        }

        UnityEngine.SceneManagement.Scene vista;
        int cuadrosDeEscena;

        void Update()
        {
            // Dos pasadas por nivel: al cargar y un segundo despues (los mapas que se arman por codigo).
            var activa = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (activa != vista) { vista = activa; cuadrosDeEscena = 0; }
            if (cuadrosDeEscena <= 60 && (cuadrosDeEscena == 2 || cuadrosDeEscena == 60)) Vfx.Precalentar(activa);
            if (cuadrosDeEscena <= 60) cuadrosDeEscena++;

            resto += Time.deltaTime;
            if (resto < Cada) return;
            resto = 0f;
            Revisar(pasada++);
        }

        // Devuelve cuantos efectos pidio (para las pruebas).
        public static int Revisar(int pasada)
        {
            if (Vfx.Apagado) return 0;
            int n = 0;
            for (int i = 0; i < Peligro.Activos.Count; i++)
            {
                var p = Peligro.Activos[i];
                if (p is HelicopteroDeAtaque heli) n += Rotor(heli);
                else if (p is Huracan h && h.Fase == FaseDelHuracan.Rafaga) n += Bandas(h, pasada);
            }
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
                if (vivos[i] is InfectadoDeBestiario b && b.Salud != null && b.Salud.IsAlive && !b.Ignorable) n += Rasgo(b);
            return n;
        }

        // Polvo en anillo debajo del helicoptero cuando vuela bajo.
        static int Rotor(HelicopteroDeAtaque heli)
        {
            var pos = heli.transform.position;
            if (!Physics.Raycast(pos + Vector3.down * 2f, Vector3.down, out var piso, 18f, ~0, QueryTriggerInteraction.Ignore)) return 0;
            Vfx.Caida(piso.point, Mathf.Lerp(1.8f, 0.9f, piso.distance / 18f));
            return 1;
        }

        // Rayas que cruzan en la direccion del viento alrededor de la camara.
        static int Bandas(Huracan h, int pasada)
        {
            var cam = SP.Core.CamaraPrincipal.Actual;
            var centro = cam != null ? cam.transform.position : h.transform.position;
            var d = h.Direccion.normalized;
            var lado = Vector3.Cross(Vector3.up, d);
            for (int i = 0; i < 4; i++)
            {
                float a = (pasada * 4 + i) * 0.618f;
                var p = centro + lado * ((Mathf.Repeat(a, 1f) - 0.5f) * 24f) + Vector3.up * (Mathf.Repeat(a * 7f, 1f) * 4f - 1f) + d * ((Mathf.Repeat(a * 3f, 1f) - 0.5f) * 20f);
                if ((p - centro).sqrMagnitude > 36f) Vfx.Trazador(p, p + d * 2.5f, new Color(0.85f, 0.9f, 1f, 0.16f), 0.025f);   // cerca de la camara se ven enormes
            }
            return 4;
        }

        // Un efecto por rasgo ACTIVO, asi se entiende por que ese enemigo corre, aguanta o sana.
        static int Rasgo(InfectadoDeBestiario b)
        {
            int n = 0;
            var t = b.transform;
            void Poner(EstadoVfx e) { Vfx.Estado(t, e, Cada * 3f); n++; }
            if (b.Furor > 1f) Poner(EstadoVfx.Enfurecido);
            if (b.Aceleron > 0f) Poner(EstadoVfx.Potenciado);
            if (b.Resguardo > 0f) Poner(EstadoVfx.Escudo);
            if (b.Ficha.Defensa == Defensa.Regenera && b.Salud.Current < b.Salud.MaxHealth) Poner(EstadoVfx.Curando);
            return n;
        }
    }
}
