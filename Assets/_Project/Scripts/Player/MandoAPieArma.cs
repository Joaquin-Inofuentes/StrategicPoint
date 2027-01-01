using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;
using SP.Interaction;

namespace SP.Player
{
    // El arma en la mano: retroceso de camara y viewmodel.
    sealed class MandoAPieArma : MandoAPieContexto
    {
        internal MandoAPieArma(IMandoAPie mando) : base(mando) { }

        // Cubo pegado a la cámara (no al cuerpo): así se ve en primera
        // persona el arma equipada apuntando siempre hacia donde mirás,
        // con su propia forma/color según qué arma tenés en mano.
        internal GameObject weaponViewmodel;
        Renderer weaponViewmodelRenderer;

        // Retroceso visual del arma al disparar: sin esto el viewmodel
        // queda perfectamente inmovil pase lo que pase, y disparar se
        // siente como apretar un boton en vez de usar un arma. recoilKick
        // arranca en 1 en cada disparo y decae hacia 0; el desplazamiento
        // real se aplica en Z (hacia la camara) en UpdateWeaponViewmodel.
        float recoilKick;

        internal void OnShotFiredForRecoil(ShotFiredEvent evt)
        {
            if (Brain == null || Brain.Current == null || evt.ShooterId != Brain.Current.Id) return;
            recoilKick = 1f;
            // Culatazo real de camara, no solo del cubo del arma: sube la
            // mira un poco con cada disparo y se recupera sola. La
            // magnitud depende del arma (Heavy patea mas que Pistol),
            // igual que ya varia el retroceso del viewmodel via
            // WeaponCatalog.
            var spec = WeaponCatalog.Get(Brain.Current.Weapon.CurrentWeaponKind);
            // El daño ya varia por arma en el catalogo (Heavy pega mas
            // fuerte que Pistol): un proxy razonable de "cuanto empuja"
            // sin sumar un campo de recoil nuevo al catalogo.
            float kickDeg = Mathf.Clamp(spec.Damage * 0.025f, 0.6f, 3f);
            // Ronda 13 (punto 10): apuntando el retroceso de camara baja a un 40 % (la mira "se planta").
            kickDeg *= Mathf.Lerp(1f, 0.4f, Brain.Current.Weapon.Apuntado01);
            Rig.KickRecoil(kickDeg);
            // Francotirador con la mira puesta: el zoom rebota (se acerca, vuelve hacia atras y adelante y asienta en medio segundo).
            if (Brain.Current.Weapon.CurrentWeaponKind == WeaponKind.Sniper && Rig.EstaConZoom) Rig.RebotarZoom();
        }

        internal void UpdateWeaponViewmodel(WeaponHolder weapon)
        {
            if (Rig == null || Rig.Cam == null || weapon == null) return;

            if (weaponViewmodel == null) CrearViewmodel();

            weaponViewmodel.SetActive(true);
            DarFormaAlViewmodel(weapon);
            ColocarViewmodel(weapon);
        }

        void CrearViewmodel()
        {
            weaponViewmodel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            weaponViewmodel.name = "WeaponViewmodel";
            var col = weaponViewmodel.GetComponent<Collider>();
            if (col != null) { if (Application.isPlaying) SP.Core.Decorado.SinColision(col); else DestroyImmediate(col); }
            weaponViewmodel.transform.SetParent(Rig.Cam.transform, false);
            // Un poco más lejos y más grande que el cubo del cuerpo: tan
            // cerca de la cámara y tan fino, casi no se veía (se perdía
            // contra el cielo, muy parecido de color). Corrido del
            // rincón inferior derecho, que es donde vive el HUD del
            // arma (le tapaba el viewmodel por encima).
            weaponViewmodel.transform.localPosition = new Vector3(0.28f, -0.22f, 0.65f);
            weaponViewmodel.transform.localRotation = Quaternion.identity;
            weaponViewmodelRenderer = weaponViewmodel.GetComponent<MeshRenderer>();
            // Unlit a propósito: con el shader Lit, bajo la luz plana de
            // la escena, un color como el del Rifle (celeste grisáceo)
            // queda casi idéntico al cielo de fondo y el cubo desaparece
            // a simple vista aunque esté perfectamente ubicado y activo.
            // Unlit + oscurecido garantiza contraste sin depender de la
            // iluminación de la escena.
            weaponViewmodelRenderer.sharedMaterial = SP.Presentation.SafeMaterial.Create(Color.white);

            // Del plan del usuario: "Al hacer zoom debe poner el arma
            // adelante de todo".
            //
            // El viewmodel cuelga de la camara a 0,65 m y mide 0,22 de
            // largo, o sea que su cara delantera queda a ~0,76 m. El
            // jugador puede pegarse a una pared hasta ~0,5 m de la
            // camara, asi que el arma queda literalmente DENTRO de la
            // pared: mismo buffer de profundidad que el mundo, la
            // pared gana, y el arma desaparece. Comprobado con una
            // captura contra el Muro: la pantalla entera es pared y no
            // se ve nada del arma.
            //
            // Un arma en primera persona no es geometria del mundo: es
            // parte de la interfaz. Se dibuja SIEMPRE por delante
            // (ZTest Always) y despues de toda la geometria opaca, que
            // es lo que hace cualquier shooter y lo que pide el plan.
            // El shader propio es la parte que de verdad lo arregla.
            // Probe primero con renderQueue = Overlay sobre URP/Lit y NO
            // alcanza: la cola cambia el orden de dibujado, no el test
            // de profundidad, asi que la pared se dibuja antes, escribe
            // su profundidad y el arma se descarta igual. Y URP/Lit ni
            // siquiera expone _ZTest (verificado con HasProperty), asi
            // que forzarlo por material era una llamada que no hacia
            // nada. Ver Assets/_Project/Shaders/ArmaEnPrimeraPersona.
            var shaderArma = Shader.Find("SP/ArmaEnPrimeraPersona");
            if (shaderArma != null)
            {
                var matArma = new Material(shaderArma);
                matArma.hideFlags = HideFlags.HideAndDontSave;
                // Transparent y no Overlay: con Overlay el arma se
                // dibujaba TAMBIEN por encima del HUD y tapaba la barra
                // de vida. Alcanza con quedar despues de la geometria
                // opaca; el ZTest Always del shader es lo que la saca
                // de adentro de la pared.
                matArma.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                weaponViewmodelRenderer.sharedMaterial = matArma;
            }
        }

        void DarFormaAlViewmodel(WeaponHolder weapon)
        {
            // Pedido explicito: "hay un cubito a la derecha, quitalo, ya
            // no debe verse -- ahora el arma esta sobre el soldado". Este
            // cubo nacio para representar el arma en primera persona
            // cuando el cuerpo no tenia un arma real colgada de la mano.
            // Ahora que ArmaEnLaMano cuelga el modelo real del hueso (ver
            // ArmaEnLaMano.Colgar) y la camara sigue por encima del
            // hombro (FollowOverShoulder, no un ojo en primera persona
            // pura), el jugador ya ve el arma real sobre el cuerpo del
            // soldado -- este segundo cubo de color solido pegado a la
            // camara quedo como un duplicado sin textura, siempre visible
            // en la esquina inferior derecha. Se sigue actualizando su
            // transform (retroceso, encuadre al apuntar) porque
            // MiraOptica.Asegurar cuelga el tubo de la mira de este mismo
            // transform -- solo se apaga lo que se DIBUJA de el.
            if (weaponViewmodelRenderer != null) weaponViewmodelRenderer.enabled = false;
            var spec = WeaponCatalog.Get(weapon.CurrentWeaponKind);
            // OJO: escalar spec.VisualScale (pensado para el cuerpo, con
            // el largo del cañón en Z) de golpe x2/x4 y ubicarlo a solo
            // 0.55-0.7 de la cámara hacía que la mitad del cubo en Z
            // quedara DETRÁS del punto focal de la cámara (near clip
            // 0.3), y ese cruce lo dejaba totalmente fuera del frustum:
            // por eso no se veía pese a estar activo, bien coloreado y
            // "dentro de cámara" según todo diagnóstico salvo la
            // profundidad real. Ancho/alto escalan con el arma pero la
            // profundidad se cablea fija y chica, y la distancia a la
            // cámara se aleja lo suficiente como para dejar margen real
            // delante del near clip.
            // Primer intento (0.18-0.35 de ancho) resultó gigante: tapaba
            // media pantalla en las capturas reales del demo. Un arma en
            // primera persona debe leerse como un detalle en la esquina,
            // no como una pared — bajado a un rango bien chico.
            float widthHeight = Mathf.Clamp(spec.VisualScale.x * 1.1f, 0.08f, 0.15f);
            const float depth = 0.22f;
            weaponViewmodel.transform.localScale = new Vector3(widthHeight, widthHeight, depth);
            weaponViewmodelRenderer.sharedMaterial.color = Color.Lerp(spec.Color, Color.black, 0.4f);

            // El retroceso decae rapido (recupera en ~0.12s) y empuja el
        }

        void ColocarViewmodel(WeaponHolder weapon)
        {
            // arriba, volviendo sola a su lugar -- un punch, no un lerp
            // parejo, para que se note el golpe del disparo.
            recoilKick = Mathf.MoveTowards(recoilKick, 0f, Time.deltaTime * 8f);
            const float maxKickZ = 0.09f;
            const float maxKickY = 0.03f;

            // BUG REAL encontrado al medir la optica: apuntando, el arma se
            // iba FUERA DE PANTALLA. Cuelga en x=0,28 con z=0,65, o sea a
            // 22 grados del eje; con el FOV de cadera (60 vertical) eso cae
            // adentro, pero el zoom lo baja a 25 y el medio ancho horizontal
            // pasa a ~22 grados. Medido: viewport x = 1,88, casi el doble
            // del borde derecho. El arreglo anterior la puso por delante de
            // las paredes, pero seguia saliendose del encuadre justo al
            // apuntar -- y una mira invisible cuando se usa no sirve.
            //
            // Apuntando, el arma se centra, que es ademas lo que hace
            // cualquier shooter: la optica queda sobre el eje de la camara.
            apuntadoVisual = Mathf.MoveTowards(apuntadoVisual,
                Rig.EstaConZoom ? 1f : 0f, Time.deltaTime * 8f);
            var desdeLaCadera = new Vector3(0.28f, -0.22f, 0.65f);
            // La y de apuntado sube el arma hasta que el tubo de la optica
            // queda en el centro exacto de la pantalla.
            var apuntando = new Vector3(0f, -0.135f, 0.62f);
            var baseDelArma = Vector3.Lerp(desdeLaCadera, apuntando, apuntadoVisual);

            weaponViewmodel.transform.localPosition = new Vector3(
                baseDelArma.x,
                baseDelArma.y + maxKickY * recoilKick,
                baseDelArma.z - maxKickZ * recoilKick);

            // La optica (H1). El zoom que ya existia angosta el FOV de la
            // camara principal, o sea que acerca TODA la pantalla; una mira
            // de verdad amplia solo lo que se ve por el tubo. Ver
            // SP.Presentation.MiraOptica.
            if (Mira == null) Mira = MiraOptica.Asegurar(Rig.Cam.transform, weaponViewmodel.transform);
            if (Mira != null)
            {
                if (Mira.Forma != weapon.CurrentWeaponKind) Mira.Configurar(weapon.CurrentWeaponKind);
                Mira.Seguir(Rig.Cam, Rig.FovObjetivo);
                Mira.Mostrar(false);   // reemplazada por MirillaView (zoom real + reticula nitida)
            }
        }
    }
}
