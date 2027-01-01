using UnityEngine;
using static SP.Presentation.AudioDirector;

namespace SP.Presentation
{
    // Donde esta el oyente y si hay un muro en el medio.
    internal sealed class AudioDirectorOyente : AudioDirectorContexto
    {
        Transform listenerTf;

        internal AudioDirectorOyente(AudioDirector m, AudioDirectorEstado e) : base(m, e) { }

        readonly RaycastHit[] golpesOclusion = new RaycastHit[6];
        internal bool Ocluido(Vector3 position)
        {
            var l = ResolveListener();
            if (l == null) return false;
            var desde = l.position; var hacia = position;
            var d = hacia - desde; float dist = d.magnitude;
            if (dist < 4f) return false;   // pegado: nada se interpone
            int n = Physics.RaycastNonAlloc(desde, d / dist, golpesOclusion, dist - 0.5f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = golpesOclusion[i].collider;
                if (c == null || c.attachedRigidbody != null) continue;            // vehiculos, escombros
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null) continue;  // los cuerpos no tapan el sonido
                return true;
            }
            return false;
        }

        internal float DistanceToListener(Vector3 position) => DistanceOrUnknown(ResolveListener(), position);

        internal Transform ResolveListener()
        {
            if (listenerTf != null) return listenerTf;
            // El AudioListener vive en la camara principal (CamaraPrincipal.Actual, con cache). Sin camara no se barre
            // la escena buscando un listener: seria un barrido por disparo con cincuenta soldados.
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null)
            {
                listenerTf = cam.transform;
                LimitadorDeMezcla.PonerEn(cam.gameObject);
                return listenerTf;
            }
            return listenerTf;
        }
    }
}
