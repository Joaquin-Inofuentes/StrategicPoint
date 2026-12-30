using UnityEngine;
using SP.Combat;

namespace SP.Actors
{
    // Las clases del juego, en un solo lugar: como se llama, que modelo lleva,
    // que armas trae (las teclas 1/2/3 son sus ranuras) y de que color es su
    // marca sobre la cabeza.
    //
    //   ASALTO       fusil + pistola + LANZACOHETES (mira de mildots, x2,4)
    //   FRANCOTIRADOR (rol Flanker) metralleta (arranca con disparo continuo) + fusil de francotirador + pistola. Bug #210: escuadra = francotirador, asalto, medico
    //   MEDICO       fusil + pistola, y cura a los aliados heridos
    //
    // Los enemigos no tienen clase propia: se les reparte una variante segun su
    // nombre (fusilero, comando, francotirador, explorador) con el mismo modelo
    // teñido de rojo.
    public static class SoldierClasses
    {
        public struct Def
        {
            public string Nombre;
            public string Malla;          // Resources/Soldados/Mesh_<Malla>
            public WeaponKind[] Loadout;
            public Color Color;
            public bool Enemigo;
            public SP.Tropa.PaletaDeTropa Paleta;
        }

        // Fichas del catalogo ya pasadas a Def, por bando: el rival de cualquier clase viste la paleta enemiga y marca roja.
        static readonly Color RojoRival = new Color(1f, 0.35f, 0.3f);
        static readonly Def?[,] deCatalogo = new Def?[2, System.Enum.GetValues(typeof(SP.Tropa.ClaseDeTropa)).Length];
        static Def DeCatalogo(SP.Tropa.ClaseDeTropa clase, TeamId bando)
        {
            int b = bando == TeamId.Enemy ? 1 : 0;
            var ya = deCatalogo[b, (int)clase];
            if (ya.HasValue) return ya.Value;
            var f = SP.Tropa.CatalogoDeTropa.De(clase);
            var d = new Def
            {
                Nombre = f.Nombre, Malla = f.Malla, Loadout = f.ArsenalPara(bando), Enemigo = b == 1, Color = b == 1 ? RojoRival : f.Color,
                Paleta = b == 1 ? SP.Tropa.PaletaDeTropa.Enemigo : f.Paleta
            };
            deCatalogo[b, (int)clase] = d;
            return d;
        }

        static readonly Def Asalto = new Def { Nombre = "ASALTO", Malla = "Asalto", Loadout = new[] { WeaponKind.Rifle, WeaponKind.Pistol, WeaponKind.Rocket }, Color = new Color(1f, 0.55f, 0.2f), Paleta = SP.Tropa.PaletaDeTropa.Asalto };
        static readonly Def Flanqueador = new Def { Nombre = "FRANCOTIRADOR", Malla = "Francotirador", Loadout = new[] { WeaponKind.Smg, WeaponKind.Sniper, WeaponKind.Pistol }, Color = new Color(0.3f, 0.9f, 0.85f), Paleta = SP.Tropa.PaletaDeTropa.Francotirador };
        static readonly Def Medico = new Def { Nombre = "MEDICO", Malla = "Medico", Loadout = new[] { WeaponKind.Rifle, WeaponKind.Pistol }, Color = new Color(0.45f, 1f, 0.5f), Paleta = SP.Tropa.PaletaDeTropa.Medico };
        static readonly Def Francotirador = new Def { Nombre = "FRANCOTIRADOR", Malla = "Francotirador", Loadout = new[] { WeaponKind.Sniper, WeaponKind.Pistol }, Color = new Color(0.7f, 0.8f, 1f), Paleta = SP.Tropa.PaletaDeTropa.Francotirador };

        // Enemigo PESADO (2026-11-07): mismo modelo y trimsheet del asalto, ensanchado por EnemigoPesado, con minigun.
        static readonly Def Pesado = new Def { Nombre = "PESADO", Malla = "Pesado", Loadout = new[] { WeaponKind.Minigun, WeaponKind.Pistol }, Color = new Color(0.62f, 0.2f, 0.95f), Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Pesado };   // 2026-11-13: violeta, para que no se confunda con los rojos enemigos ni con los azules aliados
        // Enemigo ESCUDERO (2026-11-13): escudo frontal que frena las balas, pistola, gira lento. Mismo modelo del asalto con paleta grafito y casco plateado.
        static readonly Def Escudero = new Def { Nombre = "ESCUDERO", Malla = "Asalto", Loadout = new[] { WeaponKind.Pistol }, Color = new Color(0.85f, 0.9f, 1f), Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Escudero };
        // Enemigo PERRO (2026-11-13): el cuerpo humano se oculta; PerroEnemigo arma el modelo del perro.
        static readonly Def Perro = new Def { Nombre = "PERRO", Malla = "Fusilero", Loadout = new WeaponKind[0], Color = new Color(1f, 0.6f, 0.1f), Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Enemigo };
        // Enemigos de la Fase Coherencia (7.E): sin armas de infanteria; cada Enemigo*.cs oculta el cuerpo, arma su modelo y ataca.
        static readonly Def Dron = DeCampo("DRON", new Color(1f, 0.25f, 0.2f));
        static readonly Def Fogonero = DeCampo("FOGONERO", new Color(1f, 0.45f, 0.1f));
        static readonly Def Mortero = DeCampo("MORTERO", new Color(0.85f, 0.2f, 0.15f));
        static readonly Def Mula = DeCampo("MULA", new Color(0.75f, 0.3f, 0.2f));
        static readonly Def Zapador = DeCampo("ZAPADOR", new Color(0.95f, 0.55f, 0.2f));
        static readonly Def Oficial = DeCampo("OFICIAL", new Color(0.9f, 0.15f, 0.35f));
        static Def DeCampo(string nombre, Color color) => new Def { Nombre = nombre, Malla = "Fusilero", Loadout = new WeaponKind[0], Color = color, Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Enemigo };

        static readonly Def Civil = new Def { Nombre = "CIVIL", Malla = "Civil", Loadout = new WeaponKind[0], Color = new Color(1f, 0.9f, 0.4f), Paleta = SP.Tropa.PaletaDeTropa.Civil };

        static readonly Def[] Enemigos =
        {
            new Def { Nombre = "FUSILERO", Malla = "Fusilero", Loadout = new[] { WeaponKind.Rifle, WeaponKind.Pistol }, Color = RojoRival, Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Enemigo },
            new Def { Nombre = "COMANDO", Malla = "Asalto", Loadout = new[] { WeaponKind.Heavy, WeaponKind.Pistol }, Color = RojoRival, Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Enemigo },
            new Def { Nombre = "FUSILERO", Malla = "Fusilero", Loadout = new[] { WeaponKind.Rifle, WeaponKind.Pistol }, Color = RojoRival, Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Enemigo },
            new Def { Nombre = "EXPLORADOR", Malla = "Flanqueador", Loadout = new[] { WeaponKind.Smg, WeaponKind.Pistol }, Color = RojoRival, Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Enemigo },
            new Def { Nombre = "FRANCOTIRADOR", Malla = "Francotirador", Loadout = new[] { WeaponKind.Sniper, WeaponKind.Pistol }, Color = RojoRival, Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Enemigo },
            new Def { Nombre = "FUSILERO", Malla = "Fusilero", Loadout = new[] { WeaponKind.Rifle, WeaponKind.Pistol }, Color = RojoRival, Enemigo = true, Paleta = SP.Tropa.PaletaDeTropa.Enemigo },
        };

        public static Def Para(Soldier s)
        {
            // El recluta del catalogo no necesita el nombre del objeto (leerlo pide memoria cada vez que se lo viste).
            if (SP.Tropa.CatalogoDeTropa.Existe(s.Clase) && s.DisplayName != null && (s.DisplayName.StartsWith("Recluta_", System.StringComparison.Ordinal)
                || s.DisplayName.StartsWith("Rival_", System.StringComparison.Ordinal) || s.DisplayName.StartsWith("Rts", System.StringComparison.Ordinal)))
                return DeCatalogo(s.Clase, s.Team);
            if (s.Team == TeamId.Enemy)
            {
                if (s.name.StartsWith("Pesado", System.StringComparison.Ordinal)) return Pesado;
                if (s.name.StartsWith("Escudero", System.StringComparison.Ordinal)) return Escudero;
                if (s.name.StartsWith("Perro", System.StringComparison.Ordinal)) return Perro;
                if (s.name.StartsWith(SP.Enemigos.EnemigoDron.Prefijo, System.StringComparison.Ordinal)) return Dron;
                if (s.name.StartsWith(SP.Enemigos.EnemigoFogonero.Prefijo, System.StringComparison.Ordinal)) return Fogonero;
                if (s.name.StartsWith(SP.Enemigos.EnemigoMortero.Prefijo, System.StringComparison.Ordinal)) return Mortero;
                if (s.name.StartsWith(SP.Enemigos.EnemigoMula.Prefijo, System.StringComparison.Ordinal)) return Mula;
                if (s.name.StartsWith(SP.Enemigos.EnemigoZapador.Prefijo, System.StringComparison.Ordinal)) return Zapador;
                if (s.name.StartsWith(SP.Enemigos.EnemigoOficial.Prefijo, System.StringComparison.Ordinal)) return Oficial;
                if (SP.Tropa.CatalogoDeTropa.Existe(s.Clase)) return DeCatalogo(s.Clase, s.Team);
                // Solo escenas viejas: a quien no trae clase se le reparte una por su nombre.
                int h = 0;
                foreach (char c in s.name) h = h * 31 + c;
                return Enemigos[(h == int.MinValue ? 0 : Mathf.Abs(h)) % Enemigos.Length];   // Abs(int.MinValue) sigue siendo negativo -> indice fuera de rango
            }
            if (SP.Tropa.CatalogoDeTropa.Existe(s.Clase)) return DeCatalogo(s.Clase, s.Team);
            switch (s.Role)
            {
                case RoleType.Assault: return Asalto;
                case RoleType.Flanker: return Flanqueador;
                case RoleType.Sniper: return Francotirador;
                case RoleType.Civilian: return Civil;
                default: return Medico;
            }
        }

        public static string NombreDe(Soldier s) => Para(s).Nombre;
    }
}
