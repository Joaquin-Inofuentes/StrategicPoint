using UnityEditor;
using UnityEditor.SceneManagement;

namespace SP.EditorTools
{
    // Recorre la campana entera en Play, jugada por pilotos (deja Docs/FASE_TOTAL/historia_campana.tsv):
    //   Tools/Linux/unity_cola.sh campana -nographics -executeMethod SP.EditorTools.JugarCampana.Correr -historiaauto <carpeta>
    public static class JugarCampana
    {
        [InitializeOnLoadMethod]
        static void Enchufar()
        {
            SP.Historia.RecorridoDeHistoria.PilotoDeSuelo = PilotoDeNiveles.PasoExterno;
            SP.Historia.RecorridoDeHistoria.SoltarPiloto = PilotoDeNiveles.SoltarPasoExterno;
            SP.Historia.RecorridoDeHistoria.PilotoDeOperacion = global::Grabador.PilotarSinGrabar;
        }

        public static void Correr()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.EnterPlaymode();
        }
    }
}
