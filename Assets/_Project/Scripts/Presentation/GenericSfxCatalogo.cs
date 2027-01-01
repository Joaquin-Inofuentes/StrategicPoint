using UnityEngine;

namespace SP.Presentation
{
    // Que sintesis le toca a cada SfxKind sin grabacion (los datos: frecuencias, duraciones, parciales).
    internal static class GenericSfxCatalogo
    {
        static AudioClip GenerateMetallic(float[] partials, float[] weights, float duration, float decay, float noise, int seed, string name) => GenericSfxSintesis.GenerateMetallic(partials, weights, duration, decay, noise, seed, name);
        static AudioClip GenerateNoiseBurst(float lowAmount, float highAmount, float duration, float decay, float attack, int seed, string name) => GenericSfxSintesis.GenerateNoiseBurst(lowAmount, highAmount, duration, decay, attack, seed, name);
        static AudioClip GenerateWhizz() => GenericSfxSintesis.GenerateWhizz();
        static AudioClip GenerateSwoosh() => GenericSfxSintesis.GenerateSwoosh();
        static AudioClip GenerateArpegio(float[] notas, float duracionNota, string name) => GenericSfxSintesis.GenerateArpegio(notas, duracionNota, name);
        static AudioClip GenerateSweep(float f0, float f1, float duration, float decay, string name) => GenericSfxSintesis.GenerateSweep(f0, f1, duration, decay, name);
        static AudioClip GenerateTone(float freq, float duration, float decay, string name) => GenericSfxSintesis.GenerateTone(freq, duration, decay, name);

        internal static AudioClip Generate(SfxKind kind)
        {
            // Fase Coherencia: los valores nuevos (desde OrugaBarro) tienen su generador aparte.
            if (kind >= SfxKind.OrugaBarro) return SfxSinteticoDeCampo.Generar(kind);

            // Choque metalico: antes un impacto en el vehiculo sonaba
            // (SfxKind.Hit) identico a un balazo en un soldado -- un tono
            // puro no suena a metal, hace falta sumar un par de parciales
            // desafinados entre si (asi suena una campana o una chapa).
            if (kind == SfxKind.VehicleHit) return GenerateMetalClang();

            // Item 192: las tres colas por material NO son tonos. Un
            // impacto contra tierra o piedra no tiene altura musical
            // reconocible, y GenerateTone (una senoidal pura) siempre
            // suena a nota -- por eso salen por generadores propios y se
            // devuelven antes del switch de frecuencia de abajo.
            if (kind == SfxKind.ImpactMetal) return GenerateBulletMetal();
            if (kind == SfxKind.ImpactDirt) return GenerateDirtThud();
            if (kind == SfxKind.ImpactStone) return GenerateStoneCrack();
            // Item 194: idem, pero ademas necesita barrido de frecuencia.
            if (kind == SfxKind.BulletWhizz) return GenerateWhizz();

            // Pisadas: fallback por si Resources/Audio/Sfx/Footstep* no
            // tiene clips todavia -- un golpe corto de ruido filtrado,
            // igual que ImpactDirt/ImpactStone, pero mas corto y sin la
            // cola larga de un impacto real.
            if (kind == SfxKind.FootstepGrass) return GenerateNoiseBurst(0.965f, 0.999f, 0.09f, 42f, 0.004f, 71, "FootstepGrass");
            if (kind == SfxKind.FootstepConcrete) return GenerateNoiseBurst(0.72f, 0.985f, 0.06f, 48f, 0.002f, 73, "FootstepConcrete");

            // Transicion FPS<->RTS: a esto no le hace falta un clip real
            // (no busca "sonar autentico" a nada del mundo real), asi que
            // es procedural A PROPOSITO y no solo un respaldo -- mismo
            // barrido de frecuencia que GenerateWhizz pero mas largo y con
            // una envolvente de campana mas suave, que es justo lo que
            // pide un "fiush" de cambio de vista.
            if (kind == SfxKind.CameraSwoosh) return GenerateSwoosh();

            // Paleta de feedback de las acciones tacticas (todas procedurales
            // a proposito: son "avisos de interfaz", no sonidos del mundo).
            switch (kind)
            {
                // Tomar cobertura: dos notas ascendentes, "recibido".
                case SfxKind.CoverTake: return GenerateSweep(520f, 780f, 0.16f, 9f, "CoverTake");
                // Cobertura destruida: golpe grave que cae.
                case SfxKind.CoverLost: return GenerateSweep(240f, 70f, 0.32f, 6f, "CoverLost");
                // Holograma: chirrido agudo corto de "escaneo".
                case SfxKind.HoloOn: return GenerateSweep(900f, 1500f, 0.11f, 14f, "HoloOn");
                // Cambio de asiento: dos toques mecanicos.
                case SfxKind.SeatChange: return GenerateSweep(700f, 420f, 0.13f, 10f, "SeatChange");
                // Todos suben / todos bajan: barrido largo hacia arriba / abajo.
                case SfxKind.BoardAll: return GenerateSweep(300f, 900f, 0.28f, 5f, "BoardAll");
                case SfxKind.ExitAll: return GenerateSweep(900f, 300f, 0.28f, 5f, "ExitAll");
                case SfxKind.FollowCall: return GenerateSweep(440f, 660f, 0.2f, 7f, "FollowCall");
                case SfxKind.Crouch: return GenerateSweep(360f, 240f, 0.09f, 16f, "Crouch");
                case SfxKind.WeaponSwitch: return GenerateSweep(1100f, 760f, 0.08f, 20f, "WeaponSwitch");
                case SfxKind.Reload: return GenerateSweep(500f, 1000f, 0.12f, 12f, "Reload");
                case SfxKind.Select: return GenerateSweep(820f, 1080f, 0.07f, 22f, "Select");
                case SfxKind.EnemySpotted: return GenerateSweep(1250f, 950f, 0.22f, 6f, "EnemySpotted");
                // Cañon de un tanque enemigo: cuerpo grave con caida.
                case SfxKind.TankFire: return GenerateSweep(140f, 45f, 0.5f, 4f, "TankFire");
                // Tutorial: tecla que se ilumina, sub-paso, paso completo y victoria.
                case SfxKind.TutKey: return GenerateSweep(1300f, 1700f, 0.05f, 24f, "TutKey");
                case SfxKind.TutSub: return GenerateArpegio(new[] { 660f, 990f }, 0.09f, "TutSub");
                case SfxKind.TutStep: return GenerateArpegio(new[] { 523f, 659f, 784f }, 0.11f, "TutStep");
                case SfxKind.TutVictory: return GenerateArpegio(new[] { 523f, 659f, 784f, 1047f, 784f, 1047f, 1319f }, 0.16f, "TutVictory");
                // Ronda 7: sintesis dedicada (SfxSintetico).
                case SfxKind.Explosion: return SfxSintetico.Explosion();
                case SfxKind.Logro: return SfxSintetico.Logro();
                case SfxKind.ObjetivoCumplido: return SfxSintetico.ObjetivoCumplido();
                case SfxKind.ImpactoPesado: return SfxSintetico.ImpactoPesado();
                case SfxKind.BalaImpacto: return SfxSintetico.BalaImpacto();
                case SfxKind.Orugas: return SfxSintetico.Orugas();
                case SfxKind.MotorCamioneta: return SfxSintetico.MotorCamioneta();
                case SfxKind.RuedasCamioneta: return SfxSintetico.RuedasCamioneta();
                case SfxKind.AmbienteDesierto: return SfxSintetico.AmbienteDesierto();
                case SfxKind.DestruccionVehiculo: return SfxSintetico.DestruccionVehiculo();
                case SfxKind.VidrioRoto: return SfxSintetico.VidrioRoto();
                case SfxKind.PasoPesado: return SfxSintetico.PasoPesado();
                case SfxKind.Ladrido: return SfxSintetico.Ladrido(false);
                case SfxKind.LadridoCorto: return SfxSintetico.Ladrido(true);
                case SfxKind.GruniidoDePerro: return SfxSintetico.GruniidoDePerro();
                case SfxKind.PasoDePerro: return SfxSintetico.PasoDePerro();
                case SfxKind.ImpactoEscudo: return SfxSintetico.ImpactoEscudo();
                case SfxKind.GrenadePin: return SfxSintetico.GranadaSeguro();
                case SfxKind.GrenadeThrow: return SfxSintetico.GranadaLanzada();
                case SfxKind.GrenadeBounce: return SfxSintetico.GranadaRebote();
                case SfxKind.KnifeSwing: return SfxSintetico.CuchilloTajo();
                case SfxKind.KnifeHit: return SfxSintetico.CuchilloImpacto();
                case SfxKind.KnifeBlood: return SfxSintetico.CuchilloSangre();
                case SfxKind.RejaAbriendo: return SfxSintetico.RejaAbriendo();
                case SfxKind.Jump: return SfxSintetico.Salto();
                case SfxKind.Land: return SfxSintetico.Aterrizaje();
                case SfxKind.RadialOpen: return SfxSintetico.RadialAbrir();
                case SfxKind.RadialTick: return SfxSintetico.RadialTick();
                case SfxKind.RadialConfirm: return SfxSintetico.RadialConfirmar();
                case SfxKind.RadialCancel: return SfxSintetico.RadialCancelar();
                case SfxKind.HealStart: return SfxSintetico.CuracionInicio();
                case SfxKind.HealDone: return SfxSintetico.CuracionFin();
                case SfxKind.Revive: return SfxSintetico.Reanimar();
                case SfxKind.BombPlant: return SfxSintetico.CargaPlantada();
                case SfxKind.BombTick: return SfxSintetico.CargaTic();
                // Pedido explicito: "un sonido q denote eso de mas municion" --
                // antes MunicionPickup reusaba HealDone (pensado para curarse,
                // no para juntar balas). Arpegio corto y agudo, tipo "moneda",
                // distinto de cualquier otro feedback positivo del juego.
                case SfxKind.AmmoPickup: return GenerateArpegio(new[] { 1046f, 1568f }, 0.06f, "AmmoPickup");
            }

            float freq, duration, decay;
            switch (kind)
            {
                case SfxKind.Shoot: freq = 900f; duration = 0.08f; decay = 18f; break;
                case SfxKind.Hit: freq = 220f; duration = 0.12f; decay = 10f; break;
                case SfxKind.Death: freq = 110f; duration = 0.5f; decay = 3f; break;
                case SfxKind.Order: freq = 660f; duration = 0.1f; decay = 12f; break;
                case SfxKind.Swap: freq = 1200f; duration = 0.15f; decay = 8f; break;
                // Clic seco de gatillo vacio: muy corto, sin tono musical
                // reconocible, para que se lea como un "no" mecanico y no
                // como una nota mas del resto de la paleta de sonidos.
                case SfxKind.EmptyClick: freq = 2400f; duration = 0.035f; decay = 60f; break;
                // Un cañon necesita DOS capas para sonar potente, no un
                // tono unico: el cuerpo grave que da el peso y el crack
                // agudo que da el golpe. Se reproducen juntas.
                case SfxKind.CannonBody: freq = 55f; duration = 0.55f; decay = 4f; break;
                case SfxKind.CannonCrack: freq = 1700f; duration = 0.07f; decay = 32f; break;
                // Mecanismo de recarga: se dispara al COMPLETARSE el
                // cooldown, no al iniciarlo, para que el artillero pueda
                // mirar el campo en vez del HUD.
                case SfxKind.TurretReloaded: freq = 480f; duration = 0.09f; decay = 26f; break;
                // Quejido del herido: es SfxKind.Hit a pitch 0.75 pero como clip
                // propio. Bajarle el pitch al AudioSource compartido no funciona:
                // PlayOneShot no captura el pitch, lo lee en vivo cada frame.
                case SfxKind.Wounded: freq = 165f; duration = 0.16f; decay = 7.5f; break;
                // Latido: un golpe grave y corto, no una nota. Con una frecuencia
                // musical reconocible sonaria como parte de la paleta de avisos en
                // vez de como una senal corporal.
                case SfxKind.Heartbeat: freq = 55f; duration = 0.22f; decay = 9f; break;
                default: freq = 500f; duration = 0.08f; decay = 14f; break;
            }
            return GenerateTone(freq, duration, decay, kind.ToString());
        }

        // Golpe de chasis: los parciales de siempre, movidos tal cual al
        // helper parametrizado. Mismos numeros y misma semilla, asi que el
        // clip que sale es EXACTAMENTE el de antes -- generalizar no puede
        // cambiar como suena un sonido que ya estaba aprobado.
        internal static AudioClip GenerateMetalClang()
            => GenerateMetallic(MetalClangPartials, MetalClangWeights, 0.22f, 14f, 0.08f, 7, "VehicleHit");

        internal static readonly float[] MetalClangPartials = { 180f, 410f, 730f };
        internal static readonly float[] MetalClangWeights = { 0.5f, 0.32f, 0.22f };

        // Item 192, metal: bala contra blindaje. Mismo enfoque
        // multi-parcial que el golpe de chasis, pero con parciales MAS
        // AGUDOS, decaimiento mucho mas rapido y mas ruido: un balazo
        // puntual sobre chapa es un "tink" que no hace resonar el casco
        // entero, y si sonara igual que GenerateMetalClang el jugador no
        // podria distinguir "le pegue al tanque" de "el tanque comio un
        // golpe grande".
        internal static readonly float[] BulletMetalPartials = { 620f, 1370f, 2480f };
        internal static readonly float[] BulletMetalWeights = { 0.44f, 0.30f, 0.20f };

        internal static AudioClip GenerateBulletMetal()
            => GenerateMetallic(BulletMetalPartials, BulletMetalWeights, 0.15f, 27f, 0.14f, 11, "ImpactMetal");

        // Item 192, tierra: rafaga de ruido de BAJA frecuencia con
        // envolvente rapida. Un impacto en el piso es un golpe sordo sin
        // altura: todo lo que aporta informacion esta en los graves y en
        // lo rapido que se apaga.
        internal static AudioClip GenerateDirtThud()
            => GenerateNoiseBurst(0.985f, 0.9995f, 0.13f, 32f, 0.002f, 31, "ImpactDirt");

        // Item 192, piedra: media frecuencia y cola bastante mas larga que
        // la tierra. La piedra devuelve energia (rebota, astilla) donde la
        // tierra la absorbe -- esa diferencia de COLA es justamente la que
        // le dice al jugador contra que material esta disparando.
        internal static AudioClip GenerateStoneCrack()
            => GenerateNoiseBurst(0.90f, 0.995f, 0.30f, 11f, 0.001f, 53, "ImpactStone");
    }
}
