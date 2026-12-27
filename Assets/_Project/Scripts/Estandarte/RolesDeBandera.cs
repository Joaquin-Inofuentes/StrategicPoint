using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

namespace SP.Estandarte
{
    public enum RolDeBandera { Atacante, Defensor, Escolta, Recuperador, Portador }

    public struct UnidadDeRol
    {
        public int Id;
        public Vector3 Posicion;
    }

    public struct OrdenDeRol
    {
        public RolDeBandera Rol;
        public Vector3 Destino;
    }

    // IA con roles: reparte la tropa de un bando segun el estado de las dos banderas. Puro y determinista.
    public static class RolesDeBandera
    {
        public const float ParteDeRecuperadores = 0.5f, ParteDeDefensores = 0.25f;
        public const int Escoltas = 2;
        const float ConservaElRol = 0.6f;   // ventaja de quien ya lo tenia: no cambian a cada paso

        // carril: cuanto se abren los atacantes a los costados mientras no cruzaron la mitad del mapa.
        public static void Asignar(TeamId bando, PartidaDeBandera p, IReadOnlyList<UnidadDeRol> tropa, float carril,
            Dictionary<int, OrdenDeRol> ordenes)
        {
            var propia = p.De(bando);
            var ajena = p.De(ReglasDeBandera.Rival(bando));
            var libres = new List<UnidadDeRol>(tropa);
            libres.Sort((a, b) => a.Id.CompareTo(b.Id));
            var previas = new Dictionary<int, OrdenDeRol>(ordenes);
            ordenes.Clear();

            var eje = ajena.Casa - propia.Casa; eje.y = 0f;
            float largo = Mathf.Max(1f, eje.magnitude);
            eje /= largo;
            var lado = Vector3.Cross(Vector3.up, eje);

            bool llevamos = ajena.Estado == EstadoDeEstandarte.Llevado;
            int portador = llevamos ? libres.FindIndex(u => u.Id == ajena.PortadorId) : -1;
            if (portador >= 0)
            {
                // Con la propia fuera, espera al lado de la base: al volver, con pisarla anota.
                var destino = propia.Estado == EstadoDeEstandarte.EnBase ? propia.Casa : propia.Casa + lado * 3f;
                ordenes[libres[portador].Id] = new OrdenDeRol { Rol = RolDeBandera.Portador, Destino = destino };
                libres.RemoveAt(portador);
            }
            int total = libres.Count;

            // Empate trabado: llevamos la suya y la nuestra esta afuera. Nadie anota hasta recuperarla y la base esta vacia:
            // quedan las escoltas y todos los demas van por el ladron.
            bool trabado = llevamos && propia.Estado != EstadoDeEstandarte.EnBase;

            if (propia.Estado != EstadoDeEstandarte.EnBase)
            {
                int n = Mathf.Max(1, trabado ? total - Escoltas : Mathf.RoundToInt(total * ParteDeRecuperadores));
                Tomar(libres, previas, ordenes, RolDeBandera.Recuperador, n, propia.Posicion, i => propia.Posicion);
            }
            if (llevamos)
                Tomar(libres, previas, ordenes, RolDeBandera.Escolta, Escoltas, ajena.Posicion,
                    i => ajena.Posicion + eje * 3f + lado * (i % 2 == 0 ? 2.5f : -2.5f));
            int defensores = !trabado && total > 1 ? Mathf.Max(1, Mathf.RoundToInt(total * ParteDeDefensores)) : 0;
            Tomar(libres, previas, ordenes, RolDeBandera.Defensor, defensores, propia.Casa,
                i => propia.Casa + Quaternion.Euler(0f, i * 100f - 50f, 0f) * eje * 7f);

            // El resto ataca: por tres carriles hasta pasar la mitad y despues derecho a la bandera.
            foreach (var u in libres)
            {
                var destino = ajena.Posicion;
                float avance = Vector3.Dot(u.Posicion - propia.Casa, eje);
                if (!llevamos && avance < largo * 0.45f)
                    destino = propia.Casa + eje * (largo * 0.5f) + lado * (carril * (Mathf.Abs(u.Id) % 3 - 1));
                else if (llevamos) destino = propia.Casa + eje * (largo * 0.55f);   // ya la tienen: cubrir la retirada
                ordenes[u.Id] = new OrdenDeRol { Rol = RolDeBandera.Atacante, Destino = destino };
            }
        }

        static void Tomar(List<UnidadDeRol> libres, Dictionary<int, OrdenDeRol> previas, Dictionary<int, OrdenDeRol> ordenes,
            RolDeBandera rol, int cuantos, Vector3 punto, Func<int, Vector3> destino)
        {
            for (int i = 0; i < cuantos && libres.Count > 0; i++)
            {
                int mejor = 0;
                float menor = float.MaxValue;
                for (int k = 0; k < libres.Count; k++)
                {
                    float d = Vector3.Distance(libres[k].Posicion, punto);
                    if (previas.TryGetValue(libres[k].Id, out var o) && o.Rol == rol) d *= ConservaElRol;
                    if (d < menor) { menor = d; mejor = k; }
                }
                ordenes[libres[mejor].Id] = new OrdenDeRol { Rol = rol, Destino = destino(i) };
                libres.RemoveAt(mejor);
            }
        }
    }
}
