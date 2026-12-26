using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Core;
using SP.Enemigos;
using SP.Niveles;
using SP.UI;

namespace SP.Operacion
{
    // Fase Coherencia P3.10: enemigos especiales de la Operacion. Los fijos salen una vez por fase sobre el camino de la escuadra;
    // los de las tandas los decide ComposicionDeEnemigos en cada director de refuerzos.
    public partial class OperacionDirector
    {
        public const float SegundosAntesDeComponer = 3f;   // ya termino el traslado de la escuadra al empezar la fase
        readonly HashSet<ZonaDeComposicion> zonasCompuestas = new HashSet<ZonaDeComposicion>();
        int refuerzosDelOficial;

        void PrepararComposicion()
        {
            ComposicionDeEnemigos.Reiniciar();
            zonasCompuestas.Clear();
            EnemigoOficial.Refuerzos = RefuerzosDelOficial;
        }

        void SoltarComposicion()
        {
            if (EnemigoOficial.Refuerzos != null && ReferenceEquals(EnemigoOficial.Refuerzos.Target, this)) EnemigoOficial.Refuerzos = null;
        }

        void TickComposicion()
        {
            if (!Application.isPlaying || plantillaDeRefuerzo == null || !ComposicionDeEnemigos.Habilitada) return;
            var yo = Poseido();
            if (yo == null) return;
            var desde = yo.transform.position;
            switch (Fase)
            {
                case FaseOperacion.Puestos:
                    if (Reloj >= SegundosAntesDeComponer && baliza != null) ComponerEnElCamino(ZonaDeComposicion.N2Puestos, desde, baliza.Posicion);
                    break;
                case FaseOperacion.CentroDeDatos:
                    if (Reloj < SegundosAntesDeComponer || computadora == null) break;
                    ComponerEnElCamino(ZonaDeComposicion.N2Patio, desde, computadora.transform.position);
                    ComponerEnElCamino(ZonaDeComposicion.N2CentroDeDatos, desde, computadora.transform.position);
                    break;
                case FaseOperacion.Huir:
                    if (EnTanque && tanque != null) ComponerEnLaRuta();
                    break;
                case FaseOperacion.Extraer:
                    if (Reloj >= SegundosAntesDeComponer && heliAterrizaje != null) ComponerEnElCamino(ZonaDeComposicion.N2Extraccion, desde, heliAterrizaje.position);
                    break;
            }
        }

        // Lugar de cada fijo sobre el camino: fraccion del recorrido y corrimiento lateral.
        static void LugarEnElCamino(Especial quien, int numero, out float fraccion, out float lateral)
        {
            float lado = numero % 2 == 0 ? 1f : -1f;
            switch (quien)
            {
                case Especial.Mula: fraccion = 0.82f; lateral = 0f; break;
                case Especial.Mortero: fraccion = 0.55f; lateral = 6f; break;
                case Especial.Zapador: fraccion = 0.6f; lateral = 2f * lado; break;
                default: fraccion = 0.45f + 0.15f * numero; lateral = 4f * lado; break;
            }
        }

        void ComponerEnElCamino(ZonaDeComposicion zona, Vector3 desde, Vector3 hasta)
        {
            if (!zonasCompuestas.Add(zona)) return;
            ComposicionDeEnemigos.Colocar(zona, (quien, n) =>
            {
                LugarEnElCamino(quien, n, out float f, out float lateral);
                return CrearEspecial("Composicion_" + zona + "_" + (n + 1), ComposicionDeEnemigos.PuntoEnElCamino(desde, hasta, f, lateral), desde);
            });
        }

        // En el tanque el camino es su ruta: minas y drones por delante.
        void ComponerEnLaRuta()
        {
            if (!zonasCompuestas.Add(ZonaDeComposicion.N2Ruta)) return;
            ComposicionDeEnemigos.Colocar(ZonaDeComposicion.N2Ruta, (quien, n) =>
                CrearEspecial("Composicion_Ruta_" + (n + 1), PuntoDeLaRutaPorDelante(40f + 14f * n), tanque.transform.position));
        }

        Soldier CrearEspecial(string nombre, Vector3 suelo, Vector3 mirarA)
        {
            if (plantillaDeRefuerzo == null) return null;
            if (NavMesh.SamplePosition(suelo, out var h, 4f, NavMesh.AllAreas)) suelo = h.position;
            var frente = Plano(mirarA, suelo);
            var padre = plantillaDeRefuerzo.transform.parent;
            if (padre != null && !padre.gameObject.activeInHierarchy) padre = null;
            var go = Instantiate(plantillaDeRefuerzo, suelo + Vector3.up * SoldierMotor.PivoteSobrePiso,
                Quaternion.LookRotation(frente.sqrMagnitude > 0.01f ? frente.normalized : Vector3.forward, Vector3.up), padre);
            go.name = nombre;
            go.SetActive(true);
            var s = go.GetComponent<Soldier>();
            if (s == null) { Destroy(go); return null; }
            ApoyoEnElPiso.Apoyar(s.transform);
            return s;
        }

        // Las tandas que pide el Oficial Inhibidor.
        int RefuerzosDelOficial(Vector3 punto, int cantidad)
        {
            if (plantillaDeRefuerzo == null || !Application.isPlaying) return 0;
            var yo = Poseido();
            var meta = yo != null ? yo.transform.position : punto;
            int llegaron = 0;
            for (int i = 0; i < cantidad; i++)
            {
                var pos = punto + new Vector3((i - (cantidad - 1) * 0.5f) * 2f, 0f, 0f);
                pos.y -= SoldierMotor.PivoteSobrePiso;
                if (NavMesh.SamplePosition(pos, out var h, 6f, NavMesh.AllAreas)) pos = h.position;
                Soldier s;
                if (MansionActiva) s = CrearEnemigoMansion(pos);   // cuenta para la etapa de la mansion
                else
                {
                    s = CrearEspecial("Refuerzo_Oficial_" + (++refuerzosDelOficial), pos, meta);
                    if (s != null)
                    {
                        CazaDeEnemigos.Marcar(new[] { s });
                        if (s.Brain != null) { s.Brain.ReactivarNavegacion(); s.Brain.SetPatrolRoute(new[] { meta, meta }); }
                    }
                }
                if (s != null) llegaron++;
            }
            if (llegaron > 0) AlertQueue.Push("¡EL OFICIAL PIDIO REFUERZOS!", AlertPriority.Alta, 3f);
            return llegaron;
        }
    }
}
