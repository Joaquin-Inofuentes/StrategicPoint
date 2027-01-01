using System.Collections.Generic;
using UnityEngine;
using SP.Actors;

namespace SP.Operacion
{
    // Bug #295 ("rediseno de la defensa de la plaza"): UN solo puesto, la plaza. Un civil al centro al que hay que proteger, los aliados quedan
    // anclados ahi (se pueden desplegar a mano), los enemigos entran por los bordes del mapa y vienen a la vista, y los francotiradores
    // aparecen de a uno en las azoteas. Este archivo tiene todo lo nuevo; el resto del mando (OperacionDirector.Mando.cs) sigue igual con 1 sector.
    public partial class OperacionDirector
    {
        // ---- la plaza ----
        public const float RadioDeLaPlaza = 26f;
        public const float RadioDeAncla = 22f, SegundosAntesDeVolver = 20f;

        // ---- el civil ----
        public const int VidaDelCivilDeLaPlaza = 600;
        public const float RadioDeAtaqueAlCivil = 10f, DanoAlCivilPorEnemigoPorSegundo = 14f;
        public const float SegundosDeCalmaParaCurar = 6f, CuracionDelCivilPorSegundo = 6f;

        PlazaDeResistir defensa;
        PlazaDeResistir defensaDeLaPlaza => defensa ??= new PlazaDeResistir(new AdaptadorDeLaPlaza(this));
        public Soldier CivilDeLaPlaza => defensaDeLaPlaza.CivilDeLaPlaza;
        public bool CivilVivo => defensaDeLaPlaza.CivilVivo;
        public float VidaDelCivilPorcentaje => defensaDeLaPlaza.VidaDelCivilPorcentaje;

        // ---- entradas desde fuera del mapa ----
        // Puntos justo afuera de LimiteDeLaZonaJugable (258..386 x 158..304) sobre las calles que salen del mapa. Si el punto no esta sobre la malla
        // se usa el punto de malla mas cercano (el borde). 0 NORTE, 1 ESTE, 2 OESTE, 3 SUR.
        public static readonly Vector3[] EntradasDelMapa =
        {
            new Vector3(322f, 0f, 312f), new Vector3(394f, 0f, 228f), new Vector3(250f, 0f, 228f), new Vector3(322f, 0f, 150f),
        };
        public static readonly string[] NombresDeEntrada = { "NORTE", "ESTE", "OESTE", "SUR" };

        public static Vector3 EntradaDelMapa(int i)
        {
            var p = EntradasDelMapa[Mathf.Clamp(i, 0, EntradasDelMapa.Length - 1)];
            if (UnityEngine.AI.NavMesh.SamplePosition(p, out var h, 30f, UnityEngine.AI.NavMesh.AllAreas)) return new Vector3(h.position.x, 0f, h.position.z);
            return p;
        }

        // ---- azoteas: donde se para cada tirador (x, altura del techo, z) ----
        // Casa_15, Casa_2, Casa_10, Casa_5, Casa_6 y Casa_1 (techos planos de 5-6 m a 33-50 m de la plaza), el tirador en el borde del lado de la plaza.
        public static readonly Vector3[] Azoteas =
        {
            new Vector3(344.5f, 5f, 210f), new Vector3(300.5f, 6f, 252.5f), new Vector3(302f, 6f, 195f),
            new Vector3(341f, 5f, 251.5f), new Vector3(358f, 6f, 253f), new Vector3(283.5f, 5f, 252.5f),
        };
        // Cuando sale cada uno, como fraccion del reloj efectivo, y cuantos pueden estar vivos a la vez.
        public static readonly float[] FraccionDeFrancotirador = { 0.12f, 0.28f, 0.44f, 0.58f, 0.72f, 0.85f };
        public const int FrancotiradoresVivosMaximos = 3;

        List<FrancotiradorDeAzotea> francotiradores => defensaDeLaPlaza.francotiradores;
        public int AzoteasActivadas { get => defensaDeLaPlaza.AzoteasActivadas; private set => defensaDeLaPlaza.AzoteasActivadas = value; }
        public IReadOnlyList<FrancotiradorDeAzotea> FrancotiradoresDeAzotea => defensaDeLaPlaza.FrancotiradoresDeAzotea;
        public int FrancotiradoresVivos => defensaDeLaPlaza.FrancotiradoresVivos;
        public Vector3 CentroDeLaPlaza => defensaDeLaPlaza.CentroDeLaPlaza;
        public int AliadosQueVolvieron => defensaDeLaPlaza.AliadosQueVolvieron;

        void IniciarLaPlaza() => defensaDeLaPlaza.IniciarLaPlaza();
        void TickCivilDeLaPlaza(float dt) => defensaDeLaPlaza.TickCivilDeLaPlaza(dt);
        void TickAnclaDeLaPlaza(float dt) => defensaDeLaPlaza.TickAnclaDeLaPlaza(dt);
        void TickFrancotiradoresDeAzotea() => defensaDeLaPlaza.TickFrancotiradoresDeAzotea();
        FrancotiradorDeAzotea ActivarFrancotirador(int i, bool avisar) => defensaDeLaPlaza.ActivarFrancotirador(i, avisar);
        void QuitarLaPlaza() => defensaDeLaPlaza.QuitarLaPlaza();

        sealed class AdaptadorDeLaPlaza : IOperacionPlaza
        {
            readonly OperacionDirector d;
            internal AdaptadorDeLaPlaza(OperacionDirector d) { this.d = d; }
            public Transform Plaza => d.plaza;
            public GameObject[] PrefabsDeMiliciano => d.prefabsDeMiliciano;
            public GameObject PlantillaDeRefuerzo => d.plantillaDeRefuerzo;
            public OperacionHud Hud => d.hud;
            public Dictionary<int, int> OrdenSector => d.ordenSector;
            public float SegundosDeResistencia => d.segundosDeResistencia;
            public float RelojEfectivo => d.RelojEfectivo;
            public FaseOperacion Fase => d.Fase;
            public void Perder(string motivo) => d.Perder(motivo);
        }
    }
}
