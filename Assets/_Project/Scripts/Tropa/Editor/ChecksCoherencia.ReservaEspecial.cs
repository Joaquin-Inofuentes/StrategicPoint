using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Enemigos;
using SP.Horda;
using SP.Presentation;
using SP.Tropa;

namespace SP.EditorTools
{
    // UNI-RESERVA-03: el infectado (un soldado convertido) vuelve a la reserva ya armado y sale como uno nuevo de su especie.
    // Antes la reserva rechazaba a todo enemigo especial: en Horda cada infectado se llevaba un cuerpo precalentado y no lo devolvia.
    public static partial class ChecksCoherencia
    {
        [Coherencia("UNI-RESERVA-03")]
        static List<string> UniReservaDeInfectados()
        {
            var f = new List<string>();
            var d = DomEscenario();
            var dueno = new object();
            try
            {
                ReservaDeSoldados.Activar(dueno);
                var punto = new Vector3(60f, 0f, 60f);
                EnemigoInfectado Nacer(EspecieDeInfectado e, int vida) => EnemigoInfectado.Nacer(d.prefabEnemigo, null, "Infectado_prueba", e, vida, punto, Vector3.forward);
                int Visibles(EnemigoInfectado e) => e.Modelo.GetComponentsInChildren<Renderer>(true).Count(r => r.enabled);
                // Lo del cuerpo humano que quedo a la vista (los marcadores de unidad no cuentan: no se ocultan nunca).
                int Humanos(EnemigoInfectado e) => e.GetComponentsInChildren<Renderer>(true)
                    .Count(r => r.enabled && !r.transform.IsChildOf(e.Modelo) && !UnitLocatorCylinder.EsMarcador(r, e.transform));

                foreach (var especie in new[] { EspecieDeInfectado.Salado, EspecieDeInfectado.Coloso, EspecieDeInfectado.Anzuelo })
                {
                    var a = Nacer(especie, 77);
                    if (a == null || !a.Montado) { f.Add($"{especie}: no nace montado"); continue; }
                    var cuerpo = a.gameObject;
                    int idViejo = a.Soldado.Id, piezas = Visibles(a), humanos = Humanos(a), capas = a.Soldado.Health.CapasDeCabeza;
                    var pose = a.Modelo.localRotation;
                    var tamano = a.Soldado.GetComponent<Collider>().bounds.size;
                    if (humanos != 0) f.Add($"{especie}: recien nacido deja {humanos} piezas del cuerpo humano a la vista");

                    // Una vida entera: piensa, muere, se desploma y lo retiran.
                    for (int i = 0; i < 10; i++) a.Tick(0.05f);
                    a.Soldado.Health.TakeDamage(100000, -1);
                    for (int i = 0; i < 40; i++) a.Tick(0.05f);
                    if (!a.Muerto) { f.Add($"{especie}: no muere"); continue; }
                    a.Soldado.Health.MorirDeVerdad();
                    FabricaDeSoldados.Retirar(a.Soldado);
                    if (cuerpo == null) { f.Add($"{especie}: el retirado se destruyo en vez de guardarse"); continue; }
                    ActorRegistry.Rebarrer();
                    if (cuerpo.activeSelf || ActorRegistry.All.Contains(a.Soldado)) f.Add($"{especie}: guardado pero a la vista");
                    if (EnemigoDeCampo.CuantosVivos<EnemigoInfectado>() != 0) f.Add($"{especie}: guardado y sigue contando entre los vivos");

                    // Otra especie no se lleva ese cuerpo: tiene otro modelo.
                    var distinta = especie == EspecieDeInfectado.Corredor ? EspecieDeInfectado.Odre : EspecieDeInfectado.Corredor;
                    var otro = Nacer(distinta, 50);
                    if (otro == null) { f.Add($"{especie}: no nace el de otra especie"); continue; }
                    if (otro.gameObject == cuerpo) f.Add($"{especie}: un {distinta} salio con el cuerpo del {especie}");

                    var b = Nacer(especie, 123);
                    if (b == null || b.gameObject != cuerpo) { f.Add($"{especie}: no se reuso el cuerpo"); continue; }
                    if (b != a) f.Add($"{especie}: se le agrego otro componente de infectado");
                    if (b.GetComponents<EnemigoDeCampo>().Length != 1) f.Add($"{especie}: {b.GetComponents<EnemigoDeCampo>().Length} componentes de enemigo");
                    if (b.Soldado.Id == idViejo) f.Add($"{especie}: conserva el numero del anterior");
                    if (!ActorRegistry.All.Contains(b.Soldado) || ActorRegistry.FindById(b.Soldado.Id) != b.Soldado) f.Add($"{especie}: no esta registrado");
                    var vida = b.Soldado.Health;
                    if (!vida.IsAlive || vida.MuerteDefinitiva || vida.Current != 123 || vida.MaxHealth != 123) f.Add($"{especie}: vida {vida.Current}/{vida.MaxHealth}, muerto {vida.MuerteDefinitiva}");
                    if (vida.ActorId != b.Soldado.Id) f.Add($"{especie}: la vida quedo con el numero del anterior");
                    if (vida.CapasDeCabeza != capas) f.Add($"{especie}: capas de cabeza {vida.CapasDeCabeza} (nuevo: {capas})");
                    if (!b.Montado || b.Muerto || b.Reloj != 0f || b.Avisando || b.Ataques != 0 || b.Avisos != 0 || b.Blanco != null || b.Presa != null || b.Gritos != 0)
                        f.Add($"{especie}: recuerda la vida anterior (muerto {b.Muerto}, reloj {b.Reloj}, ataques {b.Ataques}, avisos {b.Avisos})");
                    if (b.Especie != especie) f.Add($"{especie}: salio un {b.Especie}");
                    if (Quaternion.Angle(b.Modelo.localRotation, pose) > 1f) f.Add($"{especie}: el modelo quedo desplomado");
                    if (Visibles(b) != piezas) f.Add($"{especie}: {Visibles(b)} piezas del modelo a la vista (nuevo: {piezas})");
                    if (Humanos(b) != 0) f.Add($"{especie}: {Humanos(b)} piezas del cuerpo humano a la vista");
                    if (b.Soldado.Brain != null && (b.Soldado.Brain.enabled || !b.Soldado.Brain.Anulado)) f.Add($"{especie}: el cerebro de soldado volvio a prenderse");
                    if ((b.Soldado.GetComponent<Collider>().bounds.size - tamano).magnitude > 0.01f) f.Add($"{especie}: cambio el tamano de la colision");
                    if (EnemigoDeCampo.CuantosVivos<EnemigoInfectado>() != 2) f.Add($"{especie}: vivos {EnemigoDeCampo.CuantosVivos<EnemigoInfectado>()} (esperados 2)");
                    // Y vive otra vida: recibe dano, muere y vuelve a guardarse.
                    int antes = vida.Current;
                    vida.TakeDamage(10, -1); b.Tick(0.05f);
                    if (vida.Current >= antes) f.Add($"{especie}: el reusado no recibe dano");
                    vida.TakeDamage(100000, -1);
                    for (int i = 0; i < 40; i++) b.Tick(0.05f);
                    if (!b.Muerto) f.Add($"{especie}: el reusado no muere");
                    FabricaDeSoldados.Retirar(b.Soldado);
                    if (cuerpo == null || cuerpo.activeSelf) f.Add($"{especie}: la segunda vez no se guardo");
                    otro.Soldado.Health.TakeDamage(100000, -1); otro.Tick(0.05f);
                    FabricaDeSoldados.Retirar(otro.Soldado);
                }

                // Sin la reserva activa nada cambia: el retirado se destruye.
                ReservaDeSoldados.Desactivar(dueno);
                var suelto = Nacer(EspecieDeInfectado.Salado, 60);
                if (suelto == null) f.Add("sin reserva no nace");
                else
                {
                    var go = suelto.gameObject;
                    suelto.Soldado.Health.TakeDamage(100000, -1);
                    FabricaDeSoldados.Retirar(suelto.Soldado);
                    if (go != null) f.Add("sin reserva, el retirado no se destruyo");
                }
            }
            finally { ReservaDeSoldados.Desactivar(dueno); d.Liberar(); }
            return f;
        }
    }
}
