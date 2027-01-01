using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;
using static SP.Tutorial.TutorialManager;

namespace SP.Tutorial
{
    // Pasos como datos: camara, moverse, disparar, cambiar, agacharse, saltar, mirar y armas.
    sealed class TutorialManagerPasosBasicos : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        internal TutorialManagerPasosBasicos(TutorialManager m, TutorialManagerConsultas consultas) : base(m) { this.consultas = consultas; }

        // Reenvios a otras partes (los genera mover.py).
        float Yaw() => consultas.Yaw();
        void QuitarBalizasDeDisparo() => consultas.QuitarBalizasDeDisparo();
        void QuitarBalizasDeAliados() => consultas.QuitarBalizasDeAliados();

        internal void Definir()
        {
            Camara(); Wasd(); Correr(); Disparar(); Cambiar(); Agacharse(); Saltar(); Mira(); Arsenal();
        }

        void Camara()
        {
            var f = Flags;
            // 1 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "camara", Titulo = "MOVER LA CÁMARA", Teclas = "MOUSE", Acento = cian,
                Subs = new[]
                {
                    S("Mirá a los costados (izquierda y derecha)", "Mové el MOUSE hacia los costados para girar la cámara.", "Si la cámara no gira, hacé clic dentro de la ventana del juego.", () => f.camaraHorizontal, v => f.camaraHorizontal = v),
                    S("Mirá arriba y abajo", "Ahora mové el MOUSE hacia arriba y hacia abajo.", "Subí y bajá el mouse: la mira sigue tu mano.", () => f.camaraVertical, v => f.camaraVertical = v),
                },
                AlEntrar = () => { ultimoYaw = Yaw(); ultimoPitch = driver.Rig.Pitch; acumYaw = acumPitch = 0f; },
                Evaluar = () =>
                {
                    float y = Yaw(), p = driver.Rig.Pitch;
                    acumYaw += Mathf.Abs(Mathf.DeltaAngle(ultimoYaw, y));
                    acumPitch += Mathf.Abs(p - ultimoPitch);
                    ultimoYaw = y; ultimoPitch = p;
                    if (acumYaw >= 50f) f.camaraHorizontal = true;
                    if (acumPitch >= 18f) f.camaraVertical = true;
                },
            });
        }

        void Wasd()
        {
            var f = Flags;
            // 2 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "wasd", Titulo = "MOVERSE CON W A S D", Teclas = "W A S D", Acento = cian, OcultarSubs = true,
                Subs = new[]
                {
                    S("W · adelante", null, null, () => f.teclaW, v => f.teclaW = v),
                    S("A · izquierda", null, null, () => f.teclaA, v => f.teclaA = v),
                    S("S · atrás", null, null, () => f.teclaS, v => f.teclaS = v),
                    S("D · derecha", null, null, () => f.teclaD, v => f.teclaD = v),
                },
                MensajeVivo = () =>
                {
                    var faltan = new List<string>();
                    if (!f.teclaW) faltan.Add("W"); if (!f.teclaA) faltan.Add("A"); if (!f.teclaS) faltan.Add("S"); if (!f.teclaD) faltan.Add("D");
                    return "Apretá cada tecla y caminá. Cada una se ilumina al apretarla.\nFaltan: " + string.Join("  ", faltan);
                },
                Evaluar = () =>
                {
                    var kb = Keyboard.current; if (kb == null) return; var m = SP.Player.MandoFps.Mover;
                    if (kb.wKey.isPressed || m.y > 0.5f) f.teclaW = true;
                    if (kb.aKey.isPressed || m.x < -0.5f) f.teclaA = true;
                    if (kb.sKey.isPressed || m.y < -0.5f) f.teclaS = true;
                    if (kb.dKey.isPressed || m.x > 0.5f) f.teclaD = true;
                },
            });
        }

        void Correr()
        {
            var f = Flags;
            // 2b ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "correr", Titulo = "CORRER CON SHIFT", Teclas = "Shift W", Acento = verde,
                Subs = new[]
                {
                    S("Mantené SHIFT y caminá adelante (W)", "Mantené SHIFT mientras caminás hacia adelante con W: corrés, las piernas se aceleran y tus aliados corren con vos.", "SHIFT izquierdo y W a la vez. No sirve agachado ni apuntando.", () => f.corre, v => f.corre = v),
                    S("Soltá SHIFT: volvés a caminar", "Soltá SHIFT: volvés al paso normal.", "Dejá de apretar SHIFT sin dejar de caminar.", () => f.caminaDeNuevo, v => f.caminaDeNuevo = v),
                },
                AlEntrar = () => { tCorriendo = 0f; },
                Evaluar = () =>
                {
                    var c = driver.Brain.Current; if (c == null) return;
                    if (c.Motor.Corriendo) { tCorriendo += Time.deltaTime; if (tCorriendo >= 1.2f) f.corre = true; }
                    else if (f.corre) f.caminaDeNuevo = true;
                },
            });
        }

        void Disparar()
        {
            var f = Flags;
            // 3 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "disparar", Titulo = "DISPARAR", Teclas = "LMB R", Acento = naranja,
                Subs = new[]
                {
                    S("Eliminá al enemigo quieto (rojo)", "Apuntá la mira al ENEMIGO ROJO y dispará con el CLIC IZQUIERDO (mantenelo para ráfaga).", "Llevá el punto de la mira sobre el soldado. Si no hay balas, recargá con R.", () => f.disparoEnemigo, v => f.disparoEnemigo = v),
                    S("Dispará a la pared gris", "Ahora dispará a la PARED GRIS: la bala levanta cubitos amarillos y no la rompe.", "La pared gris es indestructible: solo comprueba el impacto.", () => f.disparoPared, v => f.disparoPared = v),
                    S("Destruí la caja amarilla", "Dispará a la CAJA AMARILLA hasta destruirla: cada impacto la daña.", "Seguí disparando a la caja hasta que se derrumbe.", () => f.disparoDestruible, v => f.disparoDestruible = v),
                },
                AlEntrar = () =>
                {
                    if (objDummy != null) balizaDummy = TutorialBeacon.Crear("ENEMIGO QUIETO", new Color(1f, 0.3f, 0.25f), objDummy.position, objDummy, 1.2f, 10f);
                    if (objPared != null) balizaPared = TutorialBeacon.Crear("PARED (no se rompe)", new Color(0.75f, 0.78f, 0.85f), objPared.position, null, 1.4f, 8f);
                    if (objDestruible != null) balizaDestruible = TutorialBeacon.Crear("CAJA DESTRUCTIBLE", new Color(1f, 0.86f, 0.15f), objDestruible.position, null, 1.4f, 8f);
                },
                Evaluar = () =>
                {
                    if (f.disparoEnemigo && balizaDummy != null) { balizaDummy.Quitar(); balizaDummy = null; }
                    if (f.disparoPared && balizaPared != null) { balizaPared.Quitar(); balizaPared = null; }
                    if (f.disparoDestruible && balizaDestruible != null) { balizaDestruible.Quitar(); balizaDestruible = null; }
                    if (dummy != null && !dummy.Health.IsAlive) f.disparoEnemigo = true;
                },
                AlSalir = QuitarBalizasDeDisparo,
            });
        }

        void Cambiar()
        {
            var f = Flags;
            // 4 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "cambiar", Titulo = "CAMBIAR DE SOLDADO (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Mantené Q: se abre el radial de órdenes", "Mantené apretada la tecla [Q]: se abre el RADIAL. Siempre ofrece IR ALLÍ, CUBRIRSE y POSICIÓN; lo demás aparece en DORADO solo si apuntás a algo con lo que se puede interactuar.", "Mantené Q sin soltarla. Un TOQUE corto de Q hace otra cosa: ejecuta al instante la acción rápida de lo que mirás (ATACAR al enemigo, CURAR/REANIMAR al herido o caído, que un aliado te SIGA).", () => f.radialAbierto, v => f.radialAbierto = v),
                    S("Apuntá a un aliado → Q → POSEER (dorado)", "MIRÁ a un aliado (columna celeste) y mantené [Q]: arriba aparece POSEER en dorado. Mové el mouse hacia ARRIBA (POSEER), seguí hacia AFUERA hasta POSEER A ESTE y soltá Q: tomás su control.", "Primero dejá al aliado en el centro de la mira; recién después mantené Q (la mira se congela al abrirse).", () => f.cambioDeSoldado, v => f.cambioDeSoldado = v),
                },
                AlEntrar = () =>
                {
                    soldadoInicial = driver.Brain.Current;
                    foreach (var s in driver.Squad)
                        if (s != null && s != soldadoInicial)
                            balizasAliados.Add(TutorialBeacon.Crear(s.DisplayName.ToUpperInvariant() + " · aliado", cian, s.transform.position, s.transform, 1f, 12f));
                },
                Evaluar = () =>
                {
                    if (driver.RadialAbierto) f.radialAbierto = true;
                    if (driver.Brain.Current != soldadoInicial) { f.cambioDeSoldado = true; f.radialAbierto = true; }
                },
                AlSalir = QuitarBalizasDeAliados,
            });
        }

        void Agacharse()
        {
            var f = Flags;
            // 5 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "agacharse", Titulo = "AGACHARSE", Teclas = "X", Acento = verde,
                Subs = new[]
                {
                    S("Mantené X: te agachás", "Mantené apretada la tecla X: tu soldado se agacha (menos visible y más preciso).", "Está abajo a la izquierda del teclado, al lado de la C.", () => f.agachado, v => f.agachado = v),
                    S("Soltá X: te levantás", "Soltá X para volver a ponerte de pie.", "Basta con dejar de apretar X.", () => f.levantado, v => f.levantado = v),
                },
                Evaluar = () =>
                {
                    var c = driver.Brain.Current;
                    if (c == null) return;
                    if (c.Motor.IsCrouching) f.agachado = true;
                    else if (f.agachado) f.levantado = true;
                },
            });
        }

        void Saltar()
        {
            var f = Flags;
            // 5b (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "saltar", Titulo = "SALTAR", Teclas = "Espacio", Acento = verde,
                Subs = new[]
                {
                    S("ESPACIO: saltás", "Apretá la barra ESPACIADORA: tu soldado salta. Mirá el cuerpo: las piernas se recogen en el aire y no se hunde en el piso.", "Barra espaciadora. No se puede saltar agachado ni desde la torreta.", () => f.salta, v => f.salta = v),
                    S("Aterrizás", "Esperá a caer: al tocar el piso suena el golpe y la cámara se sacude un poco.", "Cae solo, no hace falta apretar nada.", () => f.aterriza, v => f.aterriza = v),
                },
                AlEntrar = () => { saltoVisto = false; },
                Evaluar = () =>
                {
                    var c = driver.Brain.Current; if (c == null) return;
                    if (c.Motor.IsJumping) { f.salta = true; saltoVisto = true; }
                    else if (saltoVisto) f.aterriza = true;
                },
            });
        }

        void Mira()
        {
            var f = Flags;
            // 6 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "mira", Titulo = "APUNTAR: MIRA EN PRIMERA PERSONA", Teclas = "RMB LMB", Acento = naranja,
                Subs = new[]
                {
                    S("Mantené el CLIC DERECHO: apuntás", "Mantené apretado el CLIC DERECHO: apuntás con la mira del arma y la cámara hace zoom.", "Mantené el botón derecho del mouse apretado (no lo sueltes todavía).", () => f.apuntaConZoom, v => f.apuntaConZoom = v),
                    S("La cámara pasa a los OJOS del soldado", "Sin soltar: la cámara viaja de encima del hombro a los ojos del soldado (primera persona). Fijate cómo la mira respira.", "Seguí manteniendo el clic derecho un segundo más.", () => f.apuntaEnPrimeraPersona, v => f.apuntaEnPrimeraPersona = v),
                    S("Dispará mientras apuntás", "Sin soltar el clic derecho, dispará con el CLIC IZQUIERDO.", "Con el derecho apretado, clic izquierdo para disparar.", () => f.disparaConZoom, v => f.disparaConZoom = v),
                    S("Soltá: vuelve el encuadre normal", "Soltá el clic derecho: la cámara vuelve a verte por encima del hombro.", "Basta con soltar el botón derecho.", () => f.sueltaLaMira, v => f.sueltaLaMira = v),
                },
                Evaluar = () =>
                {
                    if (driver.Rig.EstaConZoom) f.apuntaConZoom = true;
                    if (driver.Rig.AdsBlendSuave > 0.9f) f.apuntaEnPrimeraPersona = true;
                    if (f.disparaConZoom && !driver.Rig.EstaConZoom && driver.Rig.AdsBlend < 0.1f) f.sueltaLaMira = true;
                },
            });
        }

        void Arsenal()
        {
            var f = Flags;
            // 6b (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "arsenal", Titulo = "ARMAS: MIRA Y SONIDO PROPIOS", Teclas = "1 2 3 R RMB", Acento = naranja,
                Subs = new[]
                {
                    S("1 / 2 / 3 o rueda: cambiás de arma", "Cambiá de arma con [1] [2] [3] (o la rueda del mouse). Cada arma suena distinto al sacarla, al disparar y al recargar, y tiene su PROPIA MIRA (cruz, punto, anillo, chevrón, mildot...).", "Apretá 2 o 3 (o girá la rueda del mouse).", () => f.armaCambiada, v => f.armaCambiada = v),
                    S("Dispará y recargá con R", "Dispará unas balas y apretá [R]: cada arma recarga con su propia secuencia (cargador, cerrojo, cartuchos, tapa de la caja...) y avisa RECARGANDO.", "Primero gastá una bala con el clic izquierdo: con el cargador lleno no recarga.", () => f.armaRecargada, v => f.armaRecargada = v),
                    S("Apuntá con la otra arma: otra mira", "Mantené el CLIC DERECHO con esta arma: la retícula de la mira es distinta a la anterior.", "Clic derecho mantenido con el arma que acabas de elegir.", () => f.armaNuevaApuntada, v => f.armaNuevaApuntada = v),
                },
                AlEntrar = () =>
                {
                    var w = driver.Brain.Current != null ? driver.Brain.Current.Weapon : null;
                    armaInicial = w != null ? w.CurrentWeaponKind : WeaponKind.Rifle;
                    armasVistas.Clear(); armasVistas.Add(armaInicial);
                },
                Evaluar = () =>
                {
                    var w = driver.Brain.Current != null ? driver.Brain.Current.Weapon : null; if (w == null) return;
                    armasVistas.Add(w.CurrentWeaponKind);
                    if (armasVistas.Count >= 2) f.armaCambiada = true;
                    if (w.IsReloading) f.armaRecargada = true;
                    if (f.armaCambiada && w.CurrentWeaponKind != armaInicial && driver.Rig.EstaConZoom && driver.Rig.AdsBlend > 0.55f) f.armaNuevaApuntada = true;
                },
            });
        }
    }
}
