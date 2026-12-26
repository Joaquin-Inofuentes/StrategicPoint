using System;
using System.Collections.Generic;

namespace SP.Efectos
{
    // El orden es el bit de cada grupo en la mascara del panel (campoOffMask): no reordenar.
    public enum GrupoDeCampo { SueloYRastro, Vehiculos, Combate, FuegoYHumo, Ambiente, TacticoYPantalla }

    public sealed class FichaDeEfecto
    {
        public readonly string Codigo, Nombre;
        public readonly GrupoDeCampo Grupo;
        public readonly BiomaDeCampo Biomas;
        public readonly Func<EfectoDeCampo> Crear;

        public FichaDeEfecto(string codigo, string nombre, GrupoDeCampo grupo, BiomaDeCampo biomas, Func<EfectoDeCampo> crear)
        {
            Codigo = codigo;
            Nombre = nombre;
            Grupo = grupo;
            Biomas = biomas;
            Crear = crear;
        }
    }

    // Los 36 efectos (7.C). Nombres en mayusculas sin tilde (R13).
    public static class CatalogoDeCampo
    {
        const BiomaDeCampo Todos = BiomaDeCampo.Todos;
        const BiomaDeCampo Bosque = BiomaDeCampo.Bosque;
        const BiomaDeCampo Ruta = BiomaDeCampo.Ruta;
        const BiomaDeCampo Ciudad = BiomaDeCampo.Ciudad;
        const BiomaDeCampo Industrial = BiomaDeCampo.Industrial;

        static FichaDeEfecto F<T>(string codigo, string nombre, GrupoDeCampo grupo, BiomaDeCampo biomas = Todos)
            where T : EfectoDeCampo, new() => new FichaDeEfecto(codigo, nombre, grupo, biomas, () => new T());

        public static readonly IReadOnlyList<FichaDeEfecto> Todas = Array.AsReadOnly(new[]
        {
            F<CB01_HuellasDeOruga>("CB-01", "HUELLAS DE ORUGA", GrupoDeCampo.SueloYRastro),
            F<CB02_Rodadas>("CB-02", "RODADAS Y DERRAPES", GrupoDeCampo.SueloYRastro),
            F<CB03_BarroDeRodadura>("CB-03", "BARRO Y POLVO DE RODADURA", GrupoDeCampo.SueloYRastro),
            F<CB04_VegetacionAplastada>("CB-04", "VEGETACION APLASTADA", GrupoDeCampo.SueloYRastro, Bosque | Ruta),
            F<CB05_Pisadas>("CB-05", "PISADAS DE BOTA", GrupoDeCampo.SueloYRastro),
            F<CB06_Casquillos>("CB-06", "CASQUILLOS", GrupoDeCampo.SueloYRastro),
            F<CB07_Aceite>("CB-07", "ACEITE Y COMBUSTIBLE", GrupoDeCampo.SueloYRastro),
            F<CB08_Charcos>("CB-08", "CHARCOS REACTIVOS", GrupoDeCampo.SueloYRastro, Bosque | Ruta),
            F<CB09_RastroDeSangre>("CB-09", "RASTRO DE SANGRE", GrupoDeCampo.SueloYRastro),
            F<CB10_EscapeDiesel>("CB-10", "ESCAPE DIESEL", GrupoDeCampo.Vehiculos),
            F<CB11_OndaDeCanon>("CB-11", "ONDA DE BOCA DEL CANON", GrupoDeCampo.Vehiculos),
            F<CB12_ChispasDeRoce>("CB-12", "CHISPAS DE ROCE", GrupoDeCampo.Vehiculos),
            F<CB13_DanoDeVehiculo>("CB-13", "DANO PROGRESIVO", GrupoDeCampo.Vehiculos),
            F<CB14_MunicionEnCadena>("CB-14", "MUNICION EN CADENA", GrupoDeCampo.Vehiculos),
            F<CB15_CarcasaAlRojo>("CB-15", "CARCASA AL ROJO", GrupoDeCampo.Vehiculos),
            F<CB16_LavadoDeRotor>("CB-16", "LAVADO DE ROTOR", GrupoDeCampo.Vehiculos),
            F<CB17_EstelaDeCohete>("CB-17", "ESTELA DE COHETE", GrupoDeCampo.Combate),
            F<CB18_Rebotes>("CB-18", "REBOTES TRAZADORES", GrupoDeCampo.Combate),
            F<CB19_Supresion>("CB-19", "SUPRESION", GrupoDeCampo.Combate),
            F<CB20_Astillado>("CB-20", "ASTILLADO Y FUGA DE SACOS", GrupoDeCampo.Combate),
            F<CB21_Metralla>("CB-21", "METRALLA DE GRANADA", GrupoDeCampo.Combate),
            F<CB22_HumoTactico>("CB-22", "HUMO TACTICO", GrupoDeCampo.FuegoYHumo),
            F<CB23_Lanzallamas>("CB-23", "LANZALLAMAS", GrupoDeCampo.FuegoYHumo),
            F<CB24_Mortero>("CB-24", "MORTERO", GrupoDeCampo.FuegoYHumo),
            F<CB25_Bengala>("CB-25", "BENGALA DE ILUMINACION", GrupoDeCampo.FuegoYHumo),
            F<CB26_Reflectores>("CB-26", "REFLECTORES VOLUMETRICOS", GrupoDeCampo.Ambiente),
            F<CB27_Insectos>("CB-27", "INSECTOS Y LUCIERNAGAS", GrupoDeCampo.Ambiente),
            F<CB28_Viento>("CB-28", "VIENTO CON HOJAS Y PAPELES", GrupoDeCampo.Ambiente),
            F<CB29_FrenteLejano>("CB-29", "FRENTE LEJANO", GrupoDeCampo.Ambiente),
            F<CB30_Tormenta>("CB-30", "TORMENTA", GrupoDeCampo.Ambiente, Bosque),
            F<CB31_Vapor>("CB-31", "VAPOR Y ANTORCHA DE GAS", GrupoDeCampo.Ambiente, Industrial | Ciudad),
            F<CB32_LucesTacticas>("CB-32", "LUCES TACTICAS", GrupoDeCampo.TacticoYPantalla),
            F<CB33_Marcadores>("CB-33", "MARCADORES DE MANDO", GrupoDeCampo.TacticoYPantalla),
            F<CB34_Bandera>("CB-34", "BANDERA Y ESTANDARTE", GrupoDeCampo.TacticoYPantalla),
            F<CB35_Refuerzos>("CB-35", "DESPLIEGUE DE REFUERZOS", GrupoDeCampo.TacticoYPantalla),
            F<CB36_LenteSucia>("CB-36", "LENTE SUCIA", GrupoDeCampo.TacticoYPantalla),
        });

        public static FichaDeEfecto Buscar(string codigo)
        {
            for (int i = 0; i < Todas.Count; i++)
                if (string.Equals(Todas[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase)) return Todas[i];
            return null;
        }
    }
}
