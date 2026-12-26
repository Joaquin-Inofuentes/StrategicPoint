// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Logic;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Operacion;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Probes
{
    /// <summary>
    /// Objetivos de la Operación que llevan contorno de categoría "objetivo" mientras siguen pendientes (sólo lectura):
    /// torres en pie (<c>TorreDestruible.Todas</c>, <c>Operacion/TorreDestruible.cs:35</c>; <c>EstaCaida</c>, <c>:44</c>),
    /// reflectores sanos (<c>ReflectorVigia.Todos</c>, <c>Operacion/ReflectorVigia.cs:41</c>; <c>EstaRoto</c>, <c>:58</c>),
    /// el generador (<c>OperacionDirector.generador</c>, <c>Operacion/OperacionDirector.cs:69</c>; <c>EstaCaido</c>,
    /// <c>Operacion/GeneradorDelCuartel.cs:21</c>), la computadora (<c>computadora</c>, <c>Operacion/OperacionDirector.cs:80</c>; <c>Completo</c>,
    /// <c>Operacion/OperacionTerminal.cs:37</c>) y las cargas (<c>cargaPorton</c>, <c>puestos[i].carga</c>;
    /// <c>EstaVolada</c>, <c>Operacion/CargaExplosiva.cs:56</c>).
    /// </summary>
    public sealed class SpOutlineObjectives
    {
        private readonly SpEntityIds _ids;

        public SpOutlineObjectives(SpEntityIds ids)
        {
            _ids = ids ?? throw new ArgumentNullException(nameof(ids));
        }

        public void AddTo(OutlineTargetTracker tracker)
        {
            IReadOnlyList<TorreDestruible> towers = TorreDestruible.Todas;
            for (int i = 0; i < towers.Count; i++)
            {
                Add(tracker, towers[i], towers[i] != null && !towers[i].EstaCaida);
            }

            IReadOnlyList<ReflectorVigia> searchlights = ReflectorVigia.Todos;
            for (int i = 0; i < searchlights.Count; i++)
            {
                Add(tracker, searchlights[i], searchlights[i] != null && !searchlights[i].EstaRoto);
            }

            OperacionDirector director = OperacionDirector.Instancia;
            if (director == null)
            {
                return;
            }

            Add(tracker, director.generador, director.generador != null && !director.generador.EstaCaido);
            Add(tracker, director.computadora, director.computadora != null && !director.computadora.Completo);
            Add(tracker, director.cargaPorton, director.cargaPorton != null && !director.cargaPorton.EstaVolada);
            PuestoDeVoladura[] posts = director.puestos ?? Array.Empty<PuestoDeVoladura>();
            for (int i = 0; i < posts.Length; i++)
            {
                CargaExplosiva charge = posts[i]?.carga;
                Add(tracker, charge, charge != null && !charge.EstaVolada);
            }
        }

        private void Add(OutlineTargetTracker tracker, Component objective, bool pending)
        {
            if (pending && objective.gameObject.activeInHierarchy)
            {
                tracker.Add(new OutlineCandidate(_ids.For(objective), OutlineCategory.Objective, objective.transform.position));
            }
        }
    }
}
