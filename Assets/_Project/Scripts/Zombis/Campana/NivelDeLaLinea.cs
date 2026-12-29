using System.Collections.Generic;
using UnityEngine;

namespace SP.Zombis
{
    // Lo comun de los capitulos 4 y 5: Costra y Farolero, linternas de los bots y capturas de sus piezas.
    public abstract class NivelDeLaLinea : NivelDePuzles
    {
        public const float RadioDeApagado = 17f;

        int creados;

        public InfectadoCostra CrearCostra(Vector3 p)
        {
            var i = Infectado.Crear<InfectadoCostra>(transform, 700 + creados++, "Costra");
            i.AlArrollar = (c, s) => { Sonar("caida"); Avisar($"¡La Costra se llevo a {s.Nombre}! Pegale en la espalda"); };
            i.Aparecer(p); Especiales.Add(i);
            return i;
        }

        public InfectadoFarolero CrearFarolero(Vector3 p, float rumbo = 180f)
        {
            var i = Infectado.Crear<InfectadoFarolero>(transform, 700 + creados++, "Farolero");
            i.AlEnfurecer = f => { Sonar("grito"); Avisar("¡La luz enfurecio al Farolero!"); };
            i.Aparecer(p); i.transform.rotation = Quaternion.Euler(0f, rumbo, 0f); Especiales.Add(i);
            return i;
        }

        // Los bots apagan la linterna cerca de un Farolero tranquilo (la persona la maneja con [F]).
        protected override void AvanzarFase(float dt)
        {
            for (int k = 0; k < Supervivientes.Count; k++)
            {
                if ((k == 0 && !Automatico) || SP.Red.Sesion.Actual.EsRemoto(k) || SP.Red.CampanaEnRed.EsDeOtroJugador(Supervivientes[k].Cuerpo)) continue;
                var s = Supervivientes[k];
                bool prendida = true;
                foreach (var e in Especiales)
                    if (e is InfectadoFarolero f && f.Salud.IsAlive && !f.Enfurecido && (f.transform.position - s.transform.position).sqrMagnitude < RadioDeApagado * RadioDeApagado) { prendida = false; break; }
                s.Linterna = prendida;
            }
            base.AvanzarFase(dt);
        }

        public override string FotoSugerida(JuegoZombi juego, float enFase)
        {
            var yo = juego.Yo;
            var ojo = juego.Camara.transform;
            foreach (var x in Especiales)
            {
                if (!x.Salud.IsAlive || !(x is InfectadoCostra || x is InfectadoFarolero)) continue;
                Vector3 v = x.transform.position - yo.transform.position;
                if (v.magnitude < 12f && Vector3.Angle(ojo.forward, v) < 28f && Vision.Libre(ojo.position, x.transform.position + Vector3.up * 1.2f))
                    return x is InfectadoCostra ? "especial_costra" : "especial_farolero";
            }
            var e = Actual;
            if (e != null)
            {
                string nombre = (EtapaActual + 3) + "_" + e.Puzle.GetType().Name.Substring("Puzle".Length).ToLowerInvariant();
                switch (e.Puzle)
                {
                    case PuzleCargarDeADos c: return c.Portadores == 2 && TiempoEnLaEtapa > 6f ? nombre : null;
                    case PuzleCambioDeVia v: return v.Visto[0] && TiempoEnLaEtapa > 4f ? nombre : null;
                    case PuzleMontacargas m: return m.Viajes == 0 && TiempoEnLaEtapa > 5f ? nombre : null;
                    case PuzleCarrera r: return r.Transcurrido > 12f ? nombre : null;
                }
            }
            return base.FotoSugerida(juego, enFase);
        }
    }
}
