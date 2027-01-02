using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using SP.Core;

namespace SP.EditorTools
{
    // Version web: niveles, voces, musica y ayudas se bajan aparte del arranque (PaquetesWeb, PaquetesEnWeb).
    public static class ChecksDePaquetesWeb
    {
        [Coherencia("WEB-PAQUETES-INDICE cada recurso sabe en que archivo viaja y fuera de la web no cambia nada")]
        static List<string> Indice()
        {
            var f = new List<string>();
            var i = new IndiceDePaquetes();
            i.paquetes.Add(new IndiceDePaquetes.Paquete { nombre = "voces", carpetas = { "Audio/Voces/" } });
            i.paquetes.Add(new IndiceDePaquetes.Paquete { nombre = "musica", carpetas = { "Audio/" } });
            i.niveles.Add(new IndiceDePaquetes.Nivel { escena = "SC_RTS", paquetes = { "voces" } });
            i = JsonUtility.FromJson<IndiceDePaquetes>(JsonUtility.ToJson(i));
            if (i.DelRecurso("audio/voces/v_01")?.nombre != "voces") f.Add("no gana la carpeta mas precisa");
            if (i.DelRecurso("Audio/Usuario/menu1-loop")?.nombre != "musica") f.Add("no encuentra el paquete de la musica");
            if (i.DelRecurso("UI/Estilo/x") != null) f.Add("un recurso del arranque figura en un paquete");
            if (i.De("SC_RTS")?.paquetes.Count != 1 || i.De("SC_MainMenu") != null) f.Add("los niveles no se leen bien");
            if (PaquetesWeb.Activo || !PaquetesWeb.Lista("SC_RTS")) f.Add("en el editor un nivel quedaria esperando una bajada");
            return f;
        }

        // Un Resources.Load directo de algo que viaja aparte da nulo en la web y nadie se entera.
        [Coherencia("WEB-PAQUETES-PUERTA lo que viaja aparte se pide solo por RecursosCache")]
        static List<string> Puerta()
        {
            var f = new List<string>();
            string raiz = Application.dataPath + "/_Project/Scripts";
            var directo = new System.Text.RegularExpressions.Regex(@"Resources\.Load(All|Async)?<(?!TextAsset)\w+>\(");
            foreach (var ruta in Directory.GetFiles(raiz, "*.cs", SearchOption.AllDirectories).Select(r => r.Replace('\\', '/')))
            {
                if (ruta.Contains("/Editor/") || ruta.EndsWith("/RecursosCache.cs")) continue;
                foreach (var l in File.ReadAllLines(ruta).Select(l => l.Trim()))
                    if (!l.StartsWith("//") && directo.IsMatch(l) && !l.Contains("\"Audio/Sfx/")) f.Add(Path.GetFileName(ruta) + ": " + l);
            }
            return f;
        }
    }
}
