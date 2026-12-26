// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Llama a los criterios de nivel N0..N7 de WP-25 (<c>DaVinci.VFXFinal.Integration.SP.Niveles.VfxCriteriosDeNivel
    /// .Evaluar(string tramo)</c>, PED-W25-06) y los convierte en <see cref="VfxCriterio"/>. Va por reflexión para que
    /// WP-18 compile con o sin WP-25 aplicado (el Integrador aplica W18 antes que W25). Si la capa no está, devuelve un
    /// N0 en FALLO con el motivo: un check "a" de Bosque, Ruta o Ciudad no puede dar verde sin la capa de nivel.
    /// No toca Unity: lee <c>Id</c>, <c>Ok</c>, <c>Detail</c> e <c>Informative</c> como campos o propiedades.
    /// </summary>
    public static class VfxCriteriosDeNivelPuente
    {
        public const string TipoDeWp25 = "DaVinci.VFXFinal.Integration.SP.Niveles.VfxCriteriosDeNivel";
        public const string MetodoDeWp25 = "Evaluar";

        /// <summary>Criterios N0..N7 para el tramo ("Bosque", "Ruta", "Ciudad").</summary>
        public static List<VfxCriterio> Evaluar(string tramo) => Evaluar(tramo, BuscarTipo(TipoDeWp25));

        /// <summary>Igual, con el tipo dado (null = capa ausente). Para las pruebas.</summary>
        public static List<VfxCriterio> Evaluar(string tramo, Type tipo)
        {
            if (tipo == null)
            {
                return Falla("capa de nivel de WP-25 ausente (" + TipoDeWp25 + " no está en el proyecto; aplicar W25)");
            }

            MethodInfo metodo = tipo.GetMethod(MetodoDeWp25, BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string) }, null);
            if (metodo == null)
            {
                return Falla(tipo.Name + "." + MetodoDeWp25 + "(string) no existe: cambió la firma de WP-25");
            }

            object resultados;
            try
            {
                resultados = metodo.Invoke(null, new object[] { tramo });
            }
            catch (TargetInvocationException e)
            {
                Exception interna = e.InnerException ?? e;
                return Falla("los criterios de nivel lanzaron " + interna.GetType().Name + ": " + interna.Message);
            }

            return Convertir(resultados);
        }

        /// <summary>Convierte la lista de WP-25 (<c>List&lt;LevelCheckResult&gt;</c> o cualquier secuencia con esos miembros).</summary>
        public static List<VfxCriterio> Convertir(object resultados)
        {
            var salida = new List<VfxCriterio>();
            if (resultados is IEnumerable secuencia)
            {
                foreach (object r in secuencia)
                {
                    if (r == null)
                    {
                        continue;
                    }

                    string id = Leer(r, "Id") as string;
                    object ok = Leer(r, "Ok");
                    if (string.IsNullOrEmpty(id) || !(ok is bool))
                    {
                        return Falla("un resultado de WP-25 no tiene Id/Ok (" + r.GetType().Name + ")");
                    }

                    object informativo = Leer(r, "Informative");
                    salida.Add(new VfxCriterio(id, (bool)ok, Leer(r, "Detail") as string ?? string.Empty, informativo is bool b && b));
                }
            }

            return salida.Count > 0 ? salida : Falla("los criterios de nivel no devolvieron nada");
        }

        private static object Leer(object o, string nombre)
        {
            Type t = o.GetType();
            FieldInfo campo = t.GetField(nombre, BindingFlags.Public | BindingFlags.Instance);
            if (campo != null)
            {
                return campo.GetValue(o);
            }

            PropertyInfo propiedad = t.GetProperty(nombre, BindingFlags.Public | BindingFlags.Instance);
            return propiedad != null ? propiedad.GetValue(o, null) : null;
        }

        private static Type BuscarTipo(string nombre)
        {
            Type t = typeof(VfxCriteriosDeNivelPuente).Assembly.GetType(nombre, false);
            if (t != null)
            {
                return t;
            }

            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                t = a.GetType(nombre, false);
                if (t != null)
                {
                    return t;
                }
            }

            return null;
        }

        private static List<VfxCriterio> Falla(string motivo) => new List<VfxCriterio> { new VfxCriterio("N0", false, motivo) };
    }
}
