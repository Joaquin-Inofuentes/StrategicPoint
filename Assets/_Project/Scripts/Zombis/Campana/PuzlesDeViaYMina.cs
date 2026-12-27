using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Red;

namespace SP.Zombis
{
    // Piezas de puzle de los capitulos 4 y 5: cargar entre dos, cambios de via, montacargas por turnos y carrera contra el derrumbe.

    // Cargar entre dos: cada punta la toma una persona ([Usar] sostenido); el bulto va en el medio de los dos. Con las manos ocupadas no
    // se dispara y se camina despacio. [Empujar] suelta; si se separan demasiado o uno cae, se cae el bulto.
    public sealed partial class PuzleCargarDeADos : Puzle
    {
        public const float SeparacionMaxima = 3.6f, AlturaDelBulto = 0.75f, RadioDeEntrega = 3f, SegundosDeTomar = 0.4f;
        public readonly Transform Bulto, Destino;
        readonly string que;
        readonly List<SupervivienteZombi> puntas = new List<SupervivienteZombi>(2);
        public Action<string> AlAvisar;
        Vector3 origen;
        bool guardado;

        public PuzleCargarDeADos(Transform bulto, Transform destino, string que)
        {
            Bulto = bulto; Destino = destino; this.que = que;
            origen = bulto.position; guardado = true;
        }

        public int Portadores => puntas.Count;
        public bool Lleva(SupervivienteZombi s) => puntas.Contains(s);
        public override string Pista => "uno en cada punta, caminen juntos hasta la marca amarilla";
        public override string Estado => Resuelto ? "" : puntas.Count == 0 ? "(tomalo de una punta)" : puntas.Count == 1 ? "(falta la otra punta)" : $"(a {Mathf.RoundToInt(Plano(new EstadoDeRed.Punto(Bulto.position).Valor, Destino.position))} m)";

        public override void Usables(List<Usable> lista, Func<bool> activo) => lista.Add(new Usable
        {
            Donde = () => Bulto.position, Radio = 2.4f, Sostener = SegundosDeTomar,
            Disponible = s => activo() && !Resuelto && puntas.Count < 2 && !puntas.Contains(s),
            Texto = s => "Mantene [E] para tomar " + que + (puntas.Count == 0 ? " (hacen falta dos)" : ""),
            Accion = Tomar
        });

        public void Tomar(SupervivienteZombi s)
        {
            if (puntas.Count >= 2 || puntas.Contains(s) || !s.EnPie) return;
            puntas.Add(s); s.Cargando = true;
            AlAvisar?.Invoke(puntas.Count == 1 ? s.Nombre + " tomo una punta: falta la otra" : "La tienen entre dos ([V] suelta)");
        }

        public void Soltar(string porQue = null)
        {
            foreach (var s in puntas) s.Cargando = false;
            puntas.Clear();
            var p = Bulto.position; p.y = origen.y; Bulto.position = p;
            if (porQue != null) AlAvisar?.Invoke(porQue);
        }

        public override void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt)
        {
            if (Resuelto || puntas.Count == 0) return;
            for (int i = puntas.Count - 1; i >= 0; i--)
            {
                var s = puntas[i];
                if (!s.EnPie || s.AgarradoPor != null) { Soltar("¡Se cayo " + que + "!"); return; }
                if (Sesion.Actual.TryComando(s.Jugador, out var c) && c.Empujar) { Soltar(s.Nombre + " solto " + que); return; }
                if (puntas.Count == 1 && Plano(s.transform.position, Bulto.position) > 3f) { Soltar(); return; }
            }
            if (puntas.Count < 2) return;
            Vector3 a = puntas[0].transform.position, b = puntas[1].transform.position;
            if (Plano(a, b) > SeparacionMaxima) { Soltar("Se separaron: se cayo " + que); return; }
            var medio = (a + b) * 0.5f;
            Bulto.position = new Vector3(medio.x, medio.y - 1.05f + AlturaDelBulto, medio.z);
            if (Plano(a - b, Vector3.zero) > 0.3f) Bulto.rotation = Quaternion.LookRotation(new Vector3(b.x - a.x, 0f, b.z - a.z));
            if (Plano(Bulto.position, Destino.position) <= RadioDeEntrega) Entregar();
        }

        void Entregar()
        {
            Soltar();
            Bulto.position = Destino.position + Vector3.up * 0.55f;
            Resolver();
        }

        // Primer companero en pie que no es el lider (el que toma la otra punta).
        static SupervivienteZombi Companero(SupervivienteZombi lider, IReadOnlyList<SupervivienteZombi> equipo)
        {
            foreach (var s in equipo) if (s != lider && s.EnPie) return s;
            return null;
        }

        static SupervivienteZombi Primero(IReadOnlyList<SupervivienteZombi> equipo)
        {
            foreach (var s in equipo) if (s.EnPie) return s;
            return null;
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto) return false;
            if (!Lleva(lider))
            {
                paso = new PasoDeBot { Destino = Bulto.position + new Vector3(0f, 0f, -1f), Mira = Bulto.position, Radio = 0.8f, Usar = true, Sostener = true };
                return true;
            }
            // Ya la tiene: espera al otro y, entre los dos, va a la marca.
            bool juntos = puntas.Count == 2 && Plano(puntas[0].transform.position, puntas[1].transform.position) < 2.6f;
            paso = new PasoDeBot { Destino = juntos ? Destino.position : lider.transform.position, Mira = Destino.position, Radio = 0.6f };
            return true;
        }

        public override bool ParaAyudante(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> equipo, out PasoDeBot paso)
        {
            paso = default;
            var lider = Primero(equipo);
            if (Resuelto || lider == null) return false;
            var otro = Lleva(quien) ? quien : puntas.Count == 0 || (puntas.Count == 1 && puntas[0] == lider) ? Companero(lider, equipo) : null;
            if (quien != otro) return false;
            if (!Lleva(quien)) { paso = new PasoDeBot { Destino = Bulto.position + new Vector3(0f, 0f, 1f), Mira = Bulto.position, Radio = 0.8f, Usar = true, Sostener = true }; return true; }
            if (puntas.Count < 2) { paso = new PasoDeBot { Destino = quien.transform.position, Mira = Bulto.position, Radio = 0.5f }; return true; }
            // Sigue al que guia, un paso atras.
            var guia = puntas[0] == quien ? puntas[1] : puntas[0];
            var atras = quien.transform.position - guia.transform.position; atras.y = 0f;
            if (atras.sqrMagnitude < 0.04f) atras = -guia.transform.forward;
            paso = new PasoDeBot { Destino = guia.transform.position + atras.normalized * 1.3f, Mira = guia.transform.position, Radio = 0.35f };
            return true;
        }

        public override void Reiniciar()
        {
            base.Reiniciar(); Soltar();
            if (guardado) { Bulto.position = origen; Bulto.rotation = Quaternion.identity; }
        }

        public override void Forzar() { Entregar(); }
    }

    // Cambio de via: las palancas estan en la cabina y la posicion correcta de cada cambio solo se ve parado junto a su poste, abajo.
    // Lo que ve uno queda anotado en pantalla para todos. Con los tres bien, la palanca de la cabina autoriza el paso.
    public sealed partial class PuzleCambioDeVia : Puzle
    {
        public const float RadioDeVista = 2.6f, RadioDeCabina = 7f, SegundosDeCambio = 0.6f;
        public readonly bool[] Solucion, Puesta, Visto;
        public readonly Transform[] Palancas, Postes;
        public readonly PuzlePalanca Autorizar;
        public Action<int> AlCambiar;
        public Action<int, SupervivienteZombi> AlVer;

        public PuzleCambioDeVia(Transform[] palancas, Transform[] postes, Transform autorizar, System.Random azar)
        {
            Palancas = palancas; Postes = postes;
            Solucion = new bool[palancas.Length]; Puesta = new bool[palancas.Length]; Visto = new bool[palancas.Length];
            bool alguno = false;
            for (int i = 0; i < Solucion.Length; i++) { Solucion[i] = azar.Next(2) == 1; alguno |= Solucion[i]; }
            if (!alguno) Solucion[azar.Next(Solucion.Length)] = true;   // que nunca venga resuelto
            Autorizar = new PuzlePalanca(autorizar, "autorizar el paso del tren") { Puede = Correctas };
            Autorizar.AlResolver = Resolver;
        }

        public static string Nombre(bool desvio) => desvio ? "DESVIO" : "RECTA";

        public bool Correctas()
        {
            for (int i = 0; i < Solucion.Length; i++) if (Puesta[i] != Solucion[i]) return false;
            return true;
        }

        public string Anotado
        {
            get
            {
                var t = "";
                for (int i = 0; i < Solucion.Length; i++) t += (i > 0 ? " · " : "") + "C" + (i + 1) + " " + (Visto[i] ? Nombre(Solucion[i]) : "?");
                return t;
            }
        }

        public override string Estado => "(" + Anotado + ")";
        public override string Pista { get { var t = ""; for (int i = 0; i < Solucion.Length; i++) t += (i > 0 ? " · " : "") + "cambio " + (i + 1) + " " + Nombre(Solucion[i]); return t; } }

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            for (int i = 0; i < Palancas.Length; i++)
            {
                int k = i;
                lista.Add(new Usable
                {
                    Donde = () => Palancas[k].position, Radio = 1.5f, Sostener = SegundosDeCambio,
                    Disponible = s => activo() && !Resuelto,
                    Texto = s => $"Mantene [E] · cambio {k + 1}: {Nombre(Puesta[k])}" + (Visto[k] ? $" (el poste pide {Nombre(Solucion[k])})" : " (que alguien mire el poste)"),
                    Accion = s => Cambiar(k)
                });
            }
            Autorizar.Usables(lista, activo);
        }

        public void Cambiar(int k) { Puesta[k] = !Puesta[k]; AlCambiar?.Invoke(k); }

        public override void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt)
        {
            if (Resuelto) return;
            for (int k = 0; k < Postes.Length; k++)
            {
                if (Visto[k]) continue;
                foreach (var s in equipo)
                    if (s.EnPie && Plano(s.transform.position, Postes[k].position) <= RadioDeVista) { Visto[k] = true; AlVer?.Invoke(k, s); break; }
            }
        }

        int SinVer() { for (int i = 0; i < Visto.Length; i++) if (!Visto[i]) return i; return -1; }
        int Mal() { for (int i = 0; i < Visto.Length; i++) if (Visto[i] && Puesta[i] != Solucion[i]) return i; return -1; }

        PasoDeBot EnElPoste(int k) => new PasoDeBot { Destino = Postes[k].position, Mira = Postes[k].position, Radio = 1.4f };

        PasoDeBot EnLaPalanca(int k)
        {
            var p = PasoDeBot.Frente(Palancas[k], true); p.Radio = 0.3f; return p;
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto) return false;
            int mal = Mal();
            if (mal >= 0) { paso = EnLaPalanca(mal); return true; }
            if (SinVer() < 0) { Autorizar.ParaElLider(lider, out paso); return true; }
            // El lider se queda en la cabina; el que baja es el companero.
            paso = new PasoDeBot { Destino = Palancas[1].position - Palancas[1].forward * 1.6f, Mira = Palancas[1].position, Radio = 0.6f };
            return true;
        }

        public override bool ParaAyudante(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> equipo, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto) return false;
            SupervivienteZombi lider = null, ayudante = null;
            foreach (var s in equipo)
            {
                if (!s.EnPie) continue;
                if (lider == null) lider = s;
                else if (ayudante == null) { ayudante = s; break; }
            }
            if (quien != ayudante) return false;
            bool liderEnCabina = Plano(lider.transform.position, Palancas[1].position) <= RadioDeCabina;
            int sinVer = SinVer(), mal = Mal();
            if (liderEnCabina)
            {
                if (sinVer < 0) return false;
                paso = EnElPoste(sinVer);
                return true;
            }
            // El que guia esta abajo: el companero opera las palancas con lo que se va anotando.
            if (mal >= 0) { paso = EnLaPalanca(mal); return true; }
            if (sinVer < 0) return Autorizar.ParaElLider(quien, out paso);
            paso = new PasoDeBot { Destino = Palancas[1].position - Palancas[1].forward * 1.6f, Mira = Palancas[1].position, Radio = 0.6f };
            return true;
        }

        public override void Reiniciar()
        {
            base.Reiniciar(); Autorizar.Reiniciar();
            for (int i = 0; i < Puesta.Length; i++) { Puesta[i] = false; Visto[i] = false; AlCambiar?.Invoke(i); }
        }

        public override void Forzar()
        {
            for (int i = 0; i < Puesta.Length; i++) { Puesta[i] = Solucion[i]; Visto[i] = true; AlCambiar?.Invoke(i); }
            Autorizar.Bajar();
        }
    }

    // Montacargas por turnos: entran dos en la jaula y otro mueve el torno. Primero el torno de abajo; despues el de arriba sube al resto.
    // Si queda uno solo con vida, el torno lo sube a el.
    public sealed partial class PuzleMontacargas : Puzle
    {
        public const float RadioDeJaula = 1.8f, SegundosDeTorno = 4.5f, AltoDeArriba = 2.5f;
        public const int Capacidad = 2;
        public readonly Transform Jaula, TornoAbajo, TornoArriba, Llegada;
        readonly float alto;
        public int Viajes { get; private set; }
        public Action<int> AlViajar;
        float anim = 1f;
        IReadOnlyList<SupervivienteZombi> equipo;
        readonly List<SupervivienteZombi> pasajeros = new List<SupervivienteZombi>(Capacidad);

        public PuzleMontacargas(Transform jaula, Transform tornoAbajo, Transform tornoArriba, Transform llegada)
        {
            Jaula = jaula; TornoAbajo = tornoAbajo; TornoArriba = tornoArriba; Llegada = llegada;
            alto = llegada.position.y - jaula.position.y;
        }

        public static bool Arriba(SupervivienteZombi s) => s.transform.position.y > AltoDeArriba;
        public override string Pista => "dos en la jaula y uno en el torno; desde arriba suban al resto";
        public override string Estado
        {
            get
            {
                if (equipo == null) return "";
                int arriba = 0, vivos = 0;
                foreach (var s in equipo) if (s.Vivo) { vivos++; if (Arriba(s)) arriba++; }
                return $"(arriba {arriba}/{vivos} · entran {Capacidad})";
            }
        }

        bool EnLaJaula(SupervivienteZombi s) => s.Vivo && !Arriba(s) && Plano(s.transform.position, Jaula.position) <= RadioDeJaula;

        bool Solo(SupervivienteZombi operador)
        {
            if (equipo == null) return false;
            foreach (var s in equipo) if (s != operador && s.Vivo) return false;
            return true;
        }

        bool HayPasaje(SupervivienteZombi operador)
        {
            if (equipo == null) return false;
            if (Solo(operador)) return true;
            foreach (var s in equipo) if (s != operador && EnLaJaula(s)) return true;
            return false;
        }

        public override void Usables(List<Usable> lista, Func<bool> activo)
        {
            foreach (var torno in new[] { TornoAbajo, TornoArriba })
            {
                var t = torno;
                lista.Add(new Usable
                {
                    Donde = () => t.position, Radio = 1.6f, Sostener = SegundosDeTorno,
                    Disponible = s => activo() && !Resuelto && s.EnPie && HayPasaje(s),
                    Texto = s => "Mantene [E] para mover el torno del montacargas",
                    Accion = Subir
                });
            }
        }

        public void Subir(SupervivienteZombi operador)
        {
            pasajeros.Clear();
            if (Solo(operador)) pasajeros.Add(operador);
            foreach (var s in equipo)
                if (s != operador && pasajeros.Count < Capacidad && EnLaJaula(s)) pasajeros.Add(s);
            for (int i = 0; i < pasajeros.Count; i++)
                pasajeros[i].Teletransportar(Llegada.position + new Vector3(-0.7f + 1.4f * i, 1.05f, 0f));
            if (pasajeros.Count == 0) return;
            Viajes++; anim = 0f;
            AlViajar?.Invoke(pasajeros.Count);
        }

        public override void Paso(IReadOnlyList<SupervivienteZombi> grupo, float dt)
        {
            equipo = grupo;
            if (anim < 1f)
            {
                anim = Mathf.Min(1f, anim + dt / 2f);
                var p = Jaula.localPosition;
                // Sube con los pasajeros y vuelve a bajar vacia.
                Jaula.localPosition = new Vector3(p.x, Mathf.Sin(anim * Mathf.PI) * alto, p.z);
            }
            if (Resuelto) return;
            int arriba = 0;
            foreach (var s in grupo) { if (!s.Vivo) continue; if (!Arriba(s)) return; arriba++; }
            if (arriba > 0) Resolver();
        }

        // El mismo plan para el lider y para los companeros: cada uno sabe si le toca subir, mover el torno o esperar.
        PasoDeBot Plan(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> grupo)
        {
            equipo = grupo;
            SupervivienteZombi primeroArriba = null;
            int arriba = 0;
            var abajo = new List<SupervivienteZombi>(4);
            foreach (var s in grupo)
            {
                if (!s.EnPie) continue;
                if (Arriba(s)) { if (primeroArriba == null) primeroArriba = s; arriba++; }
                else abajo.Add(s);
            }
            if (Arriba(quien))
            {
                if (quien == primeroArriba && abajo.Count > 0) return PasoDeBot.Frente(TornoArriba, true, 0.9f);
                var lugar = Llegada.position + new Vector3(-1.5f + quien.Jugador, 0f, 2.2f);
                return new PasoDeBot { Destino = lugar, Mira = lugar, Radio = 0.8f };
            }
            SupervivienteZombi operador = null;
            if (arriba == 0 && abajo.Count > 1)
            {
                operador = abajo[abajo.Count - 1];
                foreach (var s in abajo) if (Plano(s.transform.position, TornoAbajo.position) < 1.6f) { operador = s; break; }
            }
            else if (abajo.Count == 1 && Solo(quien)) operador = quien;
            if (quien == operador) return PasoDeBot.Frente(TornoAbajo, true, 0.9f);
            int lugarEnLaFila = 0;
            foreach (var s in abajo) { if (s == quien) break; if (s != operador) lugarEnLaFila++; }
            if (lugarEnLaFila < Capacidad)
                return new PasoDeBot { Destino = Jaula.position + new Vector3(-0.7f + 1.4f * lugarEnLaFila, 0f, 0f), Mira = Jaula.position, Radio = 0.5f };
            var espera = Jaula.position + new Vector3(quien.Jugador % 2 == 0 ? -2.5f : 2.5f, 0f, -3.2f);
            return new PasoDeBot { Destino = espera, Mira = espera, Radio = 1f };
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            paso = default;
            if (Resuelto || equipo == null) return false;
            paso = Plan(lider, equipo);
            return true;
        }

        public override bool ParaAyudante(SupervivienteZombi quien, IReadOnlyList<SupervivienteZombi> grupo, out PasoDeBot paso)
        {
            paso = default;
            equipo = grupo;
            if (Resuelto || !quien.EnPie) return false;
            paso = Plan(quien, grupo);
            return true;
        }

        public override void Reiniciar()
        {
            base.Reiniciar(); Viajes = 0; anim = 1f;
            Jaula.localPosition = new Vector3(Jaula.localPosition.x, 0f, Jaula.localPosition.z);
        }

        public override void Forzar()
        {
            if (equipo != null)
            {
                int i = 0;
                foreach (var s in equipo) if (s.Vivo) s.Teletransportar(Llegada.position + new Vector3(-1.5f + i++, 1.05f, 1f));
            }
            Resolver();
        }
    }

    // Carrera contra el derrumbe: hay que llegar a la meta antes de que el techo se venga abajo; despues cada segundo lastima.
    public sealed partial class PuzleCarrera : Puzle
    {
        public const float RadioDeMeta = 4f, SegundosEntreGolpes = 1f;
        public const int DanoPorGolpe = 7;
        readonly Transform meta;
        public readonly float Limite;
        public float Transcurrido { get; private set; }
        public Action<float> AlAvanzar;       // 0..1 del limite
        public Action AlDerrumbar;
        float golpe;

        public PuzleCarrera(Transform meta, float limite) { this.meta = meta; Limite = limite; }

        public override string Estado => Transcurrido < Limite ? $"({Mathf.CeilToInt(Limite - Transcurrido)} s)" : "(¡SE DERRUMBA!)";

        public override void Paso(IReadOnlyList<SupervivienteZombi> equipo, float dt)
        {
            if (Resuelto) return;
            Transcurrido += dt;
            AlAvanzar?.Invoke(Mathf.Clamp01(Transcurrido / Limite));
            foreach (var s in equipo) if (s.EnPie && Plano(s.transform.position, meta.position) <= RadioDeMeta) { Resolver(); return; }
            if (Transcurrido < Limite) return;
            golpe -= dt;
            if (golpe > 0f) return;
            golpe = SegundosEntreGolpes;
            foreach (var s in equipo) if (s.EnPie) s.Salud.TakeDamage(DanoPorGolpe, -1);
            AlDerrumbar?.Invoke();
        }

        public override bool ParaElLider(SupervivienteZombi lider, out PasoDeBot paso)
        {
            paso = new PasoDeBot { Destino = meta.position, Mira = meta.position, Radio = RadioDeMeta * 0.4f };
            return !Resuelto;
        }

        public override void Reiniciar() { base.Reiniciar(); Transcurrido = golpe = 0f; AlAvanzar?.Invoke(0f); }
    }
}
