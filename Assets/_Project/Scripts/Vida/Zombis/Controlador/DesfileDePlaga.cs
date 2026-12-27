using System.Collections.Generic;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Escena SC_Vida_Plaga: todos los tipos en filas, cada uno rotando entre su animacion propia, caminar y atacar.
    public sealed class DesfileDePlaga : MonoBehaviour
    {
        const int Columnas = 10;
        const float Separacion = 3f;
        readonly List<(CuerpoPlaga cuerpo, FichaZombi ficha)> todos = new List<(CuerpoPlaga, FichaZombi)>();
        Camera camara;
        float reloj;

        void Start()
        {
            var fichas = FabricaZombi.Fichas.Todos;
            for (int i = 0; i < fichas.Count; i++)
            {
                var sitio = new GameObject(fichas[i].Codigo).transform;
                sitio.SetParent(transform, false);
                sitio.localPosition = new Vector3((i % Columnas - (Columnas - 1) * 0.5f) * Separacion, 0f, -(i / Columnas) * Separacion * 1.4f);
                sitio.localRotation = Quaternion.Euler(0f, 180f, 0f);
                todos.Add(((CuerpoPlaga)FabricaZombi.Actual.Armar(fichas[i], sitio), fichas[i]));
            }
            camara = GetComponentInChildren<Camera>();
        }

        void Update()
        {
            reloj += Time.deltaTime;
            for (int i = 0; i < todos.Count; i++)
            {
                var (c, f) = todos[i];
                float t = (reloj + i * 0.37f) % 9f;
                string clip = t < 4f ? f.ClipPropio : t < 7f ? Clips.Caminar : Clips.Atacar;
                c.Mezclar(clip, clip == Clips.Atacar ? t - 7f : reloj, reloj * f.Velocidad * 0.4f, 0.25f);
            }
            if (camara != null)   // recorre las filas de ida y vuelta
                camara.transform.localPosition = new Vector3(0f, 7f, 12f - Mathf.PingPong(reloj * 0.8f, (todos.Count / Columnas) * Separacion * 1.4f));
        }
    }
}
