using System.Collections.Generic;
using System.Linq;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Controlador
{
    // Escena SC_GaleriaMilFx: navegar por grupo, familia y efecto; repetir o pasar en automatico.
    public sealed class GaleriaMilFxDemo : MonoBehaviour
    {
        List<string> grupos;
        int grupo, familia, efecto;
        bool automatico = true;
        float espera;

        List<string> Familias => CatalogoFx.Actual.Familias.Where(f => CatalogoFx.Actual.Familia(f)[0].Grupo == grupos[grupo]).ToList();
        FichaFx Actual { get { var f = Familias; var l = CatalogoFx.Actual.Familia(f[Mod(familia, f.Count)]); return l[Mod(efecto, l.Count)]; } }
        static int Mod(int a, int n) => (a % n + n) % n;

        void Start()
        {
            grupos = CatalogoFx.Actual.Todos.Select(f => f.Grupo).Distinct().OrderBy(g => g).ToList();
        }

        void Lanzar()
        {
            FxMil.QuitarTodos();
            var f = Actual;
            FxMil.Lanzar(f.Id, Vector3.zero, Vector3.up);
            espera = Mathf.Clamp(f.Duracion + 0.3f, 1f, 5f);
        }

        void Update()
        {
            if (grupos == null || grupos.Count == 0) return;
            espera -= Time.deltaTime;
            if (espera > 0f) return;
            if (automatico) efecto++;
            Lanzar();
        }

        bool Fila(string rotulo, ref int valor)
        {
            GUILayout.BeginHorizontal();
            bool cambio = false;
            if (GUILayout.Button("<", GUILayout.Width(40f))) { valor--; cambio = true; }
            GUILayout.Label(rotulo, GUILayout.Width(300f));
            if (GUILayout.Button(">", GUILayout.Width(40f))) { valor++; cambio = true; }
            GUILayout.EndHorizontal();
            return cambio;
        }

        void OnGUI()
        {
            if (grupos == null || grupos.Count == 0) return;
            var f = Actual;
            bool cambio = false;
            if (Fila("Grupo: " + f.Grupo, ref grupo)) { grupo = Mod(grupo, grupos.Count); familia = efecto = 0; cambio = true; }
            if (Fila("Familia: " + f.Familia, ref familia)) { efecto = 0; cambio = true; }
            if (Fila(f.Id + " - " + f.Uso, ref efecto)) cambio = true;
            automatico = GUILayout.Toggle(automatico, "Pasar solo");
            if (cambio) Lanzar();
        }
    }
}
