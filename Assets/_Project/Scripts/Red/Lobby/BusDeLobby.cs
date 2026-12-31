using System;
using System.Collections.Generic;

namespace SP.Red.Lobby
{
    // Eventos entre la logica y las pantallas: la logica publica y no sabe quien escucha.
    public struct CambioLaPresencia { }
    public struct CambioLaInvitacion { public InviteRecord Registro; }
    public struct LlegoUnaInvitacion { public InvitacionEntrante Invitacion; }
    public struct SeFueLaInvitacion { public InvitacionEntrante Invitacion; public string Motivo; }   // Motivo vacio: la conteste yo
    public struct HayQueEntrar { public string Codigo; public InvitacionEntrante Invitacion; }
    public struct AvisoDeLobby { public string Texto; }

    public sealed class BusDeLobby
    {
        readonly Dictionary<Type, Delegate> oyentes = new Dictionary<Type, Delegate>();

        // Devuelve como darse de baja.
        public Action Suscribir<T>(Action<T> a)
        {
            oyentes.TryGetValue(typeof(T), out var d);
            oyentes[typeof(T)] = Delegate.Combine(d, a);
            return () => { if (oyentes.TryGetValue(typeof(T), out var v)) oyentes[typeof(T)] = Delegate.Remove(v, a); };
        }

        public void Publicar<T>(T evento)
        {
            if (!oyentes.TryGetValue(typeof(T), out var d) || d == null) return;
            foreach (var a in d.GetInvocationList())
                try { ((Action<T>)a)(evento); }
                catch (Exception e) { UnityEngine.Debug.LogException(e); }   // una pantalla rota no frena la logica
        }
    }
}
