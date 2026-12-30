using System.Text.RegularExpressions;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.EditorTools
{
    // I1 (2026-12-15, pedidos #81-#90 del dueno): checks permanentes. Los de comportamiento viven en el codigo fuente (lo visual se verifico en Play) y los numericos usan las constantes reales.
    public static partial class HeadlessTestRunner
    {
        static void ChecksI1()
        {
            TestLog.Phase("FASE I1 - pedidos #81-#90 (tutorial, botiquin, vehiculos, cuchillo, helipuerto, Halcon, RTS)");
            // #83: el boton del tutorial lleva al NIVEL 1 (Strategic Point, el del bosque) y no a la Operacion.
            Check("I1/#83: el boton final del tutorial dice JUGAR NIVEL 1", SP.Tutorial.VictoriaTutorial.TextoBotonSiguiente == "JUGAR NIVEL 1");
            string tm = FuenteH1("Tutorial/TutorialManager.cs");
            int i = tm.IndexOf("public void IrAlNivel1()");
            string cuerpo = i >= 0 ? tm.Substring(i, Mathf.Min(700, tm.Length - i)) : "";
            Check("I1/#83: IrAlNivel1 carga SC_Gameplay", cuerpo.Contains("SceneLoader.Cargar(\"SC_Gameplay\")") && !cuerpo.Contains("SC_Operacion"));
            // #81: el paso 'disparar' apunta solo, una vez.
            Check("I1/#81: el paso 'disparar' del tutorial apunta una vez al enemigo", FuenteH1("Tutorial/TutorialManager.Simple.cs").Contains("ApuntarUnaVezA(objDummy)"));
            // #84: el botiquin suelta particulas al recogerlo.
            Check("I1/#84: la caja de suministros (botiquin) lanza particulas al recogerla", FuenteH1("Player/CajaDeSuministros.cs").Contains("SparkleBurstFx.Spawn"));
            // #85: x1,5 de velocidad en TODOS los vehiculos y x2 de dano del canon del jugador contra vehiculos.
            Check($"I1/#85: multiplicador de velocidad de los vehiculos = {SP.Vehicles.VehicleMotor.MultiplicadorDeVelocidad:0.0}", Mathf.Approximately(SP.Vehicles.VehicleMotor.MultiplicadorDeVelocidad, 1.5f));
            Check("I1/#85: el canon del jugador hace el doble de dano a vehiculos", Regex.IsMatch(FuenteH1("Vehicles/TurretWeapon.cs"), @"multiplicadorVsVehiculo:\s*SP\.Combat\.Bandos\.ConVentaja\(team\) \? 2f : 1f")
                && SP.Combat.Bandos.ConVentaja(SP.Combat.TeamId.Player) && !SP.Combat.Bandos.ConVentaja(SP.Combat.TeamId.Enemy));   // en RTS y bandera no lo tiene nadie: COH-RTS-07
            // #86: un solo [F] derriba un obstaculo destructible (cuchillo).
            string wh = FuenteH1("Combat/WeaponHolder.cs");
            Check("I1/#86: el cuchillo derriba obstaculos destructibles de un golpe (Demoler) y respeta lo indestructible por diseno", wh.Contains("BuscarObstaculoDeCuchillo()") && wh.Contains("obstaculo.Demoler(") && wh.Contains("DestructibilidadDelNivel.PorDiseno(c) != null"));
            // #87/#88: helipuerto de la azotea sin capas coplanares y sin sendas pintadas.
            string r20 = FuenteH1("Presentation/AjustesDeNivelR20.cs");
            Check("I1/#87: el helipuerto separa sus capas (plataforma +20 mm, disco +45 mm, borde +75 mm)", r20.Contains("Y + 0.010f, c.z), new Vector3(13f, 0.010f, 13f)") && r20.Contains("Y + 0.045f") && r20.Contains("pos.y = Y + 0.075f"));
            Check("I1/#88: las sendas amarillas con flechas de la azotea ya no se arman", Regex.IsMatch(r20, @"//\s*ArmarSendas\(pintura, senda, amarillo\);"));
            // #89: cualquier impacto en el lateral iluminado del Halcon le saca al menos el 25 % de la vida.
            string he = FuenteH1("Operacion/HelicopteroEnemigo.cs");
            Check($"I1/#89: un impacto en el lateral iluminado saca >= {SP.Operacion.HelicopteroEnemigo.FraccionMinimaPorLateral * 100f:0} % de la vida maxima", SP.Operacion.HelicopteroEnemigo.FraccionMinimaPorLateral >= 0.25f && he.Contains("FraccionMinimaPorLateral"));
            // #90: el foco RTS y el recuadro del minimapa siguen al techo de la mansion.
            Check("I1/#90: la camara RTS sube su foco al techo cuando el soldado esta en la azotea", FuenteH1("Camera/CameraRig.cs").Contains("PisoRtsBajoElFoco()") && FuenteH1("UI/MinimapFollow.cs").Contains("rig.RtsFoco.y"));
            // #82: el arma se cuelga de la mano al reactivarse el soldado.
            Check("I1/#82: ArmaEnLaMano reintenta colgar el arma en OnEnable", FuenteH1("Presentation/ArmaEnLaMano.cs").Contains("void OnEnable()"));
        }
    }
}
