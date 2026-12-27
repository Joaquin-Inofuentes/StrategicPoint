using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Vehiculo destruido. E: modo (torreta|ruedas|vuelco|doble|incendio|rotor|municion|aplastado|soplete|caida) y sus conteos.
    // En los pasos propios: Patron = clase:..., Forma = como se reparte.
    [FamiliaMil("derribo_vehiculo", "Vehiculos y maquinaria")]
    public sealed class Familia_DerriboVehiculo : FamiliaFx
    {
        public override string Uso => "Vehiculo derribado: piezas que saltan, fuego y columna de humo";

        static PasoFx Propio(string capa, string paleta, int cuenta, string clase, string forma, float radio, float vel, float tam, float vida)
        {
            var q = Paso(TipoDePaso.Chorro, capa, paleta, cuenta);
            q.Patron = clase; q.Forma = forma; q.Radio = radio; q.Velocidad = vel; q.Tamano = tam; q.Vida = vida;
            return q;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "torreta");
            float r = p.F("radio", 1.5f), alto = p.F("alto", 3f);
            int piezas = p.N("piezas", 24), fuego = p.N("fuego", 50), humo = p.N("columna", 60);

            var bola = Propio("Fuego", "fuego", fuego, "f:", modo, r, r * 1.1f, 0.45f, 1.6f);
            var trozos = Propio("Esquirla", "metal", piezas, "p:", modo, r, p.F("vel", 6f), 0.3f, 1.8f);
            trozos.Gravedad = -0.6f;
            var col = Propio("Humo", "humo", humo, "h:", modo, r, alto / 1.6f, 0.5f, 1.6f);
            col.Alto = alto; col.Duracion = 0.8f; col.Retardo = 0.15f;
            if (modo == "doble") { bola.Duracion = 0.4f; bola.Pulsos = 2; trozos.Duracion = 0.4f; trozos.Pulsos = 2; }
            if (modo == "incendio") { bola.Duracion = 1.4f; bola.Velocidad = 1f; }
            if (modo == "municion") { trozos.Capa = "Chispa"; trozos.Paleta = "chispa"; trozos.Duracion = 1.2f; trozos.Pulsos = p.N("pulsos", 6); trozos.Tamano = 0.12f; }
            if (modo == "aplastado") { bola.Tamano = 0.9f; col.Tamano = 0.9f; trozos.Tamano = 0.4f; }
            if (modo == "soplete") { bola.Duracion = 1.2f; bola.Velocidad = alto * 1.5f; bola.Vida = 0.8f; }
            pasos.Add(bola); pasos.Add(trozos); pasos.Add(col);

            switch (modo)
            {
                case "torreta":
                {
                    var torre = Malla("cubo", "metal", r * 0.8f, 1f);
                    torre.Alto = r * 0.45f; torre.Subida = alto;
                    pasos.Add(torre);
                    var canon = Malla("tubo", "hollin", r * 0.35f, 1f);
                    canon.Alto = r * 1.4f; canon.Subida = alto * 1.25f;
                    pasos.Add(canon);
                    break;
                }
                case "ruedas":
                case "vuelco":
                {
                    var c = Cinta(modo, "gris", r * 2.4f, 1f, p.N("ruedas", 4));
                    c.Alto = alto * 0.45f; c.Tamano = 0.22f; c.Duracion = 0.55f;
                    pasos.Add(c);
                    break;
                }
                case "rotor":
                {
                    var aspas = Malla("aspas", "metal", r * 2.6f, 1.3f);
                    aspas.Alto = 0.5f; aspas.Subida = alto * 0.8f;
                    pasos.Add(aspas);
                    var c = Cinta("rizo", "naranja", r, 1.3f, 2);
                    c.Alto = alto; c.Lados = 2; c.Duracion = 0.9f; c.Tamano = 0.14f;
                    pasos.Add(c);
                    break;
                }
                case "municion":
                {
                    var y = Paso(TipoDePaso.Rayo, "Brillo", "fuegoclaro", p.N("trazas", 8));
                    y.Patron = "fibonacci"; y.Radio = r * 2.2f; y.Alto = 0.3f; y.Duracion = 1.1f; y.Pulsos = 4; y.Vida = 0.25f; y.Tamano = 0.15f; y.Abanico = 0.1f;
                    pasos.Add(y);
                    break;
                }
                case "aplastado":
                {
                    var a = Fig("Anillo", "polvo", r * 2.8f, 0.8f);
                    pasos.Add(a);
                    pasos.Add(Sello("grieta", "hollin", r * 3f, 2f));
                    break;
                }
                case "caida":
                {
                    var c = Cinta("picada", "humo", r * 2.5f, 1.4f, 1);
                    c.Alto = alto; c.Tamano = 0.35f; c.Duracion = 0.2f;
                    pasos.Add(c);
                    break;
                }
            }
            if (p.B("onda")) pasos.Add(Fig("Anillo", "fuegoclaro", r * 2f, 0.4f));
            pasos.Add(Sello("quemadura", "hollin", r * 2f, 2.2f));
            pasos.Add(Luz("fuego", r * 4f, 0.6f));
            pasos.Add(Sonido("explosion"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || p.Patron.Length < 2 || p.Patron[1] != ':') { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            char clase = p.Patron[0];
            string modo = p.Forma;
            var e = azar.EnEsfera();
            var arriba = new Vector3(0f, 1f, 0f);
            float u = (i + 0.5f) / n, v = p.Velocidad * azar.Entre(0.6f, 1.15f), r = p.Radio;
            pos = e * (r * 0.25f) + new Vector3(0f, 0.4f, 0f);
            Vector3 d = new Vector3(e.x, Mathf.Abs(e.y) + 0.4f, e.z).normalized;
            switch (modo)
            {
                case "torreta":
                    if (clase == 'p') d = new Vector3(e.x * 0.35f, 1f, e.z * 0.35f).normalized;
                    if (clase == 'h') { pos = Plano(i * Aureo) * (r * 0.2f) + arriba * (u * p.Alto * 0.5f); d = arriba; }
                    break;
                case "ruedas":
                    if (clase == 'p') d = new Vector3(e.x, 0.25f, e.z).normalized;
                    if (clase == 'h') { pos = Plano((i % 4 + 0.5f) * Tau / 4f) * (r * 1.8f) + e * 0.2f; d = arriba; v *= 0.45f; }
                    break;
                case "vuelco":
                    if (clase == 'f') { pos = new Vector3(u * r * 1.5f, 0.3f, e.z * 0.4f); d = new Vector3(1f, 0.3f, e.z * 0.3f).normalized; }
                    if (clase == 'p') d = new Vector3(1f, 0.3f + e.y * 0.5f, e.z * 0.45f).normalized;
                    if (clase == 'h') { pos = new Vector3(u * r, 0.4f, e.z * 0.3f); d = new Vector3(0.8f, 0.7f, 0f).normalized; }
                    break;
                case "doble":
                {
                    float lado = i < n / 2 ? -1f : 1f;
                    pos += new Vector3(lado * r * 1.5f, lado > 0f ? 0.6f : 0f, 0f);
                    if (clase == 'h') { pos = new Vector3(lado * r * 1.5f + e.x * 0.3f, u * p.Alto * 0.3f, e.z * 0.3f); d = new Vector3(lado * 0.2f, 1f, 0f).normalized; }
                    break;
                }
                case "incendio":
                    pos = new Vector3((azar.U() * 2f - 1f) * r * 2f, 0.1f, e.z * r * 0.35f);
                    if (clase == 'f') d = arriba;
                    if (clase == 'h') { pos.x = (i % 3 - 1) * r * 1.6f + e.x * 0.25f; d = arriba; v *= 0.7f; }
                    if (clase == 'p') { d = new Vector3(e.x * 0.5f, 1f, e.z).normalized; v *= 0.35f; }
                    break;
                case "rotor":
                    if (clase == 'p') { d = (Plano(i % 4 * Tau / 4f) + arriba * 0.45f + e * 0.08f).normalized; }
                    if (clase == 'h') { float a = u * Tau * 3f; pos = Plano(a) * (r * 0.8f) + arriba * (u * p.Alto); d = new Vector3(-Mathf.Sin(a), 0.2f, Mathf.Cos(a)).normalized; v *= 0.4f; }
                    break;
                case "municion":
                    if (clase == 'p') d = new Vector3(e.x * 0.8f, 1f, e.z * 0.8f).normalized;
                    if (clase == 'h') { pos = Plano(i * Aureo) * (r * Mathf.Sqrt(u)) + arriba * 0.2f; d = new Vector3(pos.x, 1f, pos.z).normalized; v *= 0.6f; }
                    break;
                case "aplastado":
                    if (clase != 'h') { d = (Plano(u * Tau) + arriba * 0.08f).normalized; pos = d * (r * 0.5f) + arriba * 0.15f; }
                    else { pos = Plano(i * Aureo) * r + arriba * 0.1f; d = (Plano(i * Aureo) * 0.8f + arriba * 0.35f).normalized; v *= 0.5f; }
                    break;
                case "soplete":
                    if (clase == 'f') { pos = e * 0.1f + arriba * 0.5f; d = (arriba + e * 0.07f).normalized; }
                    if (clase == 'p') d = new Vector3(e.x, 0.15f, e.z).normalized;
                    if (clase == 'h') { pos = Plano(i * Aureo) * (r * (0.3f + u)) + arriba * p.Alto; d = (Plano(i * Aureo) + arriba * 0.1f).normalized; v *= 0.5f; }
                    break;
                case "caida":
                    if (clase == 'f') pos += arriba * p.Alto;
                    if (clase == 'p') { pos = arriba * p.Alto + e * 0.3f; d = new Vector3(e.x, e.y - 0.5f, e.z).normalized; v *= 0.6f; }
                    if (clase == 'h') { pos = new Vector3(e.x * r, 0.2f, e.z * r); d = (arriba + new Vector3(e.x, 0f, e.z)).normalized; v *= 0.4f; }
                    break;
            }
            vel = d * v;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float a = (copia + 0.5f) * Tau / Mathf.Max(1, p.Cuenta);
            var salto = new Vector3(0f, 4f * p.Alto * t * (1f - t), 0f);
            switch (p.Forma)
            {
                case "ruedas": return Plano(a) * (p.Radio * t) + salto;
                case "vuelco": return new Vector3(p.Radio * t * (0.6f + 0.25f * copia), 0f, (copia - (p.Cuenta - 1) * 0.5f) * 0.4f) + salto * (1f - 0.2f * copia);
                case "rizo": return Plano(t * Tau * Mathf.Max(1, p.Lados) + a) * (p.Radio * (0.4f + t)) + new Vector3(0f, p.Alto * t, 0f);
                case "picada": return new Vector3(-p.Radio * (1f - t), p.Alto + (1f - t) * (1f - t) * p.Alto * 0.6f, 0f);
                default: return base.Camino(p, copia, t);
            }
        }
    }
}
