using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Rts;
using SP.Tropa;

namespace SP.EditorTools
{
    // Los numeros de las diez clases de siempre: los de la ficha ya puestos en un soldado, los de cada modo y lo que hace su arma al tirar.
    // Docs/FASE_TOTAL/clases_base.tsv se escribio con el codigo anterior a los tipos especializados (e5c7a317), con este mismo archivo:
    //   unity_cola.sh huella -nographics -executeMethod SP.EditorTools.HuellaDeClases.Escribir
    public static class HuellaDeClases
    {
        public const string Archivo = "Docs/FASE_TOTAL/clases_base.tsv";

        public static void Escribir()
        {
            File.WriteAllText(Archivo, Texto());
            EditorApplication.Exit(0);
        }

        static string N(float x) => x.ToString("0.####", CultureInfo.InvariantCulture);

        public static string Texto()
        {
            var sb = new StringBuilder("clase\tbando\tsoldado\tarma\n");
            var d = ChecksCoherencia.EscenarioDeDominio();
            try
            {
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                    for (var c = ClaseDeTropa.Fusilero; c <= ClaseDeTropa.Obrero; c++)
                        sb.Append(c).Append('\t').Append(bando).Append('\t').Append(Fila(d, c, bando)).Append('\n');
            }
            finally { d.Liberar(); }
            sb.Append("# Dominio\n");
            for (var t = TipoDeCompra.Fusilero; t <= TipoDeCompra.BlindadoPesado; t++)
            {
                var i = CatalogoDeUnidades.Item(t);
                sb.Append($"{t}\t{i.Categoria}\t{i.Nombre}\t{i.Costo}\t{i.MaximoSimultaneo}\t{N(i.SegundosDeEntrega)}\t{i.Clase}\t{string.Join(",", i.Integrantes)}\t{i.ElijeLaIA}\n");
            }
            sb.Append("# RTS\n");
            for (var t = TipoDeUnidad.Obrero; t <= TipoDeUnidad.TanquePesado; t++)
            {
                var u = RtsCatalogo.De(t);
                sb.Append($"{t}\t{u.Nombre}\t{u.Costo}\t{u.Cupo}\t{u.Vida}\t{N(u.Segundos)}\t{N(u.Vision)}\t{N(u.Alcance)}\t{u.DanoAEdificios}\t{N(u.Cadencia)}\t{u.Productor}\t{u.Requiere}\t{u.Clase}\t{N(u.Rapidez)}\n");
            }
            return sb.ToString();
        }

        static string Fila(DominioDirector d, ClaseDeTropa clase, TeamId bando)
        {
            var s = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = bando == TeamId.Player ? d.prefabAliado : d.prefabEnemigo, Nombre = "Medido", Bando = bando, Clase = clase,
                Vida = TiendaDeUnidades.VidaDe(clase, 1f), Rumbo = Quaternion.identity, Punto = new Vector3(60f, 0f, 60f), Vision = bando == TeamId.Enemy ? 22f : 0f, Ataque = 13f });
            var w = s.Weapon;
            var sb = new StringBuilder($"{s.ClassName} rol={s.Role} vida={s.Health.MaxHealth} rapidez={N(s.Motor.FactorDeClase)} paso={N(s.Motor.MoveSpeed)} granadas={w.Granadas} "
                + $"alcance={N(s.Brain.EffectiveAttackRange)} vision={N(s.Brain.EffectiveVisionRange)} malla={SoldierClasses.Para(s).Malla}\t");
            // Cada arma de su arsenal tira 6 segundos al mismo punto con el mismo azar: tiros, balas que quedan y por donde salieron.
            for (int i = 0; i < w.Loadout.Count; i++)
            {
                w.EquipFromLoadout(i);
                Random.InitState(4321);
                int tiros = 0; var suma = Vector3.zero;
                for (float t = 0f; t < 6f; t += 0.05f)
                {
                    if (w.TryFire(s.transform.position + Vector3.up * 0.5f, Vector3.forward)) { tiros++; suma += w.UltimaDireccion; }
                    w.Tick(0.05f);
                }
                sb.Append($"{w.CurrentWeaponKind}:tiros={tiros},balas={w.CurrentAmmo},desvio={N(suma.x * 1000f)}/{N(suma.y * 1000f)} ");
            }
            FabricaDeSoldados.Retirar(s);
            return sb.ToString().TrimEnd();
        }
    }

    public static partial class ChecksCoherencia
    {
        // Para que HuellaDeClases mida con el mismo escenario que las pruebas de Dominio (con balas).
        internal static DominioDirector EscenarioDeDominio()
        {
            var d = DomEscenario();
            var pool = new GameObject("Proyectiles").AddComponent<ProjectilePool>();
            pool.transform.SetParent(d.transform);
            pool.Configure(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Projectile.prefab").GetComponent<Projectile>(), 40);
            pool.Registrar();
            return d;
        }
    }
}
