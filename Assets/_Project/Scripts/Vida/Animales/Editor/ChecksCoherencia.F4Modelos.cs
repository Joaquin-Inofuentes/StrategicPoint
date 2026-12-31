using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Tropa;
using SP.Vida.Fauna;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Los cuatro de la escuadra zombi (Sal Negra y arenas de olas usan las mismas clases) nacen con cuerpo dibujado, no solo con armas.
        // El corte de la cinematica, que dejaba a uno sin cuerpo, se juega en PartidaDeSalNegra -teclado (paso 2).
        [Coherencia("F4-G-CUERPO")]
        static List<string> F4CuerpoDeLosCuatro()
        {
            var f = new List<string>();
            var aliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            for (int i = 0; i < 4; i++)
            {
                var s = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = aliado, Nombre = "Soldado_" + (i + 1), Bando = TeamId.Player, Clase = SP.Zombis.SalNegraDirector.Clases[i], Vida = 100, Punto = new Vector3(i * 2f, 0f, 0f), Rumbo = Quaternion.identity, RadioDeMalla = 0.01f });
                var piel = s.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if (piel == null || !piel.enabled || !piel.gameObject.activeInHierarchy || piel.sharedMesh == null || piel.sharedMesh.vertexCount < 100 || piel.sharedMaterial == null) f.Add(s.Clase + ": sin cuerpo");
                Object.DestroyImmediate(s.gameObject);
            }
            ActorRegistry.Clear();
            return f;
        }

        // Todos los tanques (los del juego y los de Mil): ninguna pieza suelta en el aire ni solidos con las caras para adentro.
        [Coherencia("F4-G-TANQUES")]
        static List<string> F4GeometriaDeTanques()
        {
            var f = new List<string>(); int n = 0;
            foreach (var (id, ruta) in GeometriaDeVehiculos.Tanques())
            {
                var go = GeometriaDeVehiculos.Instanciar(ruta);
                if (go == null) { f.Add(id + ": falta el prefab"); continue; }
                var sueltas = new List<string>(); var invertidas = new List<string>();
                GeometriaDeVehiculos.Revisar(go, sueltas, invertidas);
                foreach (var x in sueltas) f.Add(id + " suelta: " + x);
                foreach (var x in invertidas) f.Add(id + " invertida: " + x);
                Object.DestroyImmediate(go); n++;
            }
            if (n < 38) f.Add("solo se revisaron " + n);
            return f;
        }

        // Ningun animal tiene piezas flotando (manchas, cuernos, colas separadas del cuerpo), posado quieto.
        [Coherencia("F4-G-ANIMALES-ENTEROS")]
        static List<string> F4AnimalesEnteros()
        {
            var f = new List<string>(); var vista = new VistaAnimales();
            foreach (var ficha in FabricaAnimales.Cargar().Todos)
            {
                var padre = new GameObject("x");
                var c = (CuerpoAnimal)vista.Armar(ficha, padre.transform);
                c.Posar(SP.Vida.Clips.Quieto, 0f, 0f);
                var sueltas = PiezasDespegadas.Revisar(c, PiezasDespegadas.Holgura(c));
                if (sueltas.Count > 0) f.Add(ficha.Id + " " + ficha.Nombre + ": " + string.Join(" + ", sueltas));
                Object.DestroyImmediate(padre);
            }
            return f;
        }

        // Cada animal del catalogo, con la capsula apagada como la deja la fauna de paisaje: el tiro de un soldado le saca vida y lo mata.
        [Coherencia("F4-G-DANO")]
        static List<string> F4DanoALaFauna()
        {
            var f = new List<string>();
            ActorRegistry.Clear(); SP.Red.Sesion.Reiniciar();
            var aliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            var s = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = aliado, Nombre = "Tirador", Bando = TeamId.Player, Clase = ClaseDeTropa.Fusilero, Vida = 100, Punto = Vector3.zero, Rumbo = Quaternion.identity, RadioDeMalla = 0.01f });
            var fab = new FabricaAnimales(); var padre = new GameObject("fauna");
            foreach (var ficha in fab.Catalogo.Todos)
            {
                var go = fab.Crear(ficha.Id, new Vector3(0f, 0f, 15f), Quaternion.Euler(0f, 90f, 0f), padre.transform);
                var a = go.GetComponent<AnimalVida>();
                var capsula = go.GetComponent<CapsuleCollider>(); capsula.enabled = false;
                var centro = go.transform.TransformPoint(capsula.center);
                if (!a.Cruza(centro - Vector3.forward * 10f, Vector3.forward, AnimalVida.AlcanceDeBala, out _)) f.Add(ficha.Id + ": el tiro al medio no lo cruza");
                if (a.Cruza(centro - Vector3.forward * 10f + Vector3.up * 8f, Vector3.forward, AnimalVida.AlcanceDeBala, out _)) f.Add(ficha.Id + ": un tiro 8 m arriba lo cruza");
                Object.DestroyImmediate(go);
            }
            // La explosion lo mata (por el aviso de siempre de Projectile) y las balas tambien, con el evento real del arma.
            var vaca = fab.Crear("bovidos-01", new Vector3(0f, 0f, 8f), Quaternion.Euler(0f, 90f, 0f), padre.transform).GetComponent<AnimalVida>();
            vaca.SendMessage("OnEnable");
            int antes = vaca.Vida.Current;
            Projectile.AlExplotar?.Invoke(vaca.transform.position + Vector3.up, 4f, TipoDeExplosion.Granada);
            if (vaca.Vida.Current >= antes) f.Add("una granada encima no la lastima");
            // Un tiro del fusil: se publica el aviso de siempre con la boca y la direccion del arma.
            var arma = s.Weapon; var centroDeVaca = vaca.transform.TransformPoint(vaca.GetComponent<CapsuleCollider>().center);
            s.transform.position = new Vector3(0f, 1f, -5f);
            typeof(WeaponHolder).GetProperty("UltimaBoca").SetValue(arma, centroDeVaca - Vector3.forward * 12f);
            typeof(WeaponHolder).GetProperty("UltimaDireccion").SetValue(arma, Vector3.forward);
            vaca.Reiniciar_(900001);
            antes = vaca.Vida.Current;
            if (ActorRegistry.FindById(s.Id) != s) ActorRegistry.Register(s);
            for (int i = 0; i < 40 && vaca.Vida.IsAlive; i++) EventBus.Instance.Publish(new ShotFiredEvent(s.Id));
            if (vaca.Vida.Current >= antes) f.Add("el tiro de un soldado no la lastima");
            if (vaca.Vida.IsAlive) f.Add("no muere con 40 tiros");
            vaca.Paso(0.1f);
            if (vaca.Estado != "muerto" || vaca.Clip != SP.Vida.Clips.Morir) f.Add("muerta no cae: " + vaca.Estado);
            vaca.SendMessage("OnDisable");
            Object.DestroyImmediate(padre); Object.DestroyImmediate(s.gameObject);
            ActorRegistry.Clear();
            return f;
        }
    }
}
