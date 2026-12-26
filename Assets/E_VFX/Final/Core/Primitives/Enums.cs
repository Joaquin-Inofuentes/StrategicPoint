// VFXFinal · WP-10 · contrato v2-SP (v1 sin cambios de valor; sólo se agregan valores y enumeraciones)
namespace DaVinci.VFXFinal.Core
{
    /// <summary>Tipo de entidad de juego.</summary>
    public enum EntityKind
    {
        Unknown = 0,
        Player = 1,
        Soldier = 2,
        Enemy = 3,
        Ally = 4,
        Destructible = 5,
        Flammable = 6,
        Prop = 7,
    }

    /// <summary>Material de una superficie: decide partículas, sonido y decals de un impacto.</summary>
    public enum SurfaceKind
    {
        Dirt = 0,
        Grass = 1,
        Wood = 2,
        Concrete = 3,
        Metal = 4,
        Glass = 5,
        Flesh = 6,
        Water = 7,
        Snow = 8,
    }

    /// <summary>Origen del daño.</summary>
    public enum DamageKind
    {
        Bullet = 0,
        Explosion = 1,
        Fire = 2,
        Melee = 3,
        Fall = 4,
    }

    /// <summary>Tipo de explosión.</summary>
    public enum ExplosionKind
    {
        Shell = 0,
        Grenade = 1,
        Incendiary = 2,
        Barrel = 3,
    }

    /// <summary>Tipo de granada.</summary>
    public enum GrenadeKind
    {
        Incendiary = 0,
        Fragmentation = 1,
    }

    /// <summary>Tema del nivel (decide atmósfera y clima).</summary>
    public enum LevelTheme
    {
        Forest = 0,
        City = 1,

        /// <summary>Ruta (tramo de la huida). Lo que no es City se trata como bosque en Fase 1.</summary>
        Road = 2,
    }

    /// <summary>Precipitación del clima.</summary>
    public enum PrecipitationKind
    {
        None = 0,
        Rain = 1,
        Ash = 2,
    }

    /// <summary>Categoría del contorno estilo L4D2. Los valores 1 a 6 son los índices de color de la feature de outline.</summary>
    public enum OutlineCategory
    {
        None = 0,
        Ally = 1,
        Item = 2,
        Weapon = 3,
        Objective = 4,
        Enemy = 5,
        EnemyElite = 6,
    }

    /// <summary>Ciclo de vida del soldado: Vivo, Golpeado, Cayendo, Muerto, Disolviendo, Retirado.</summary>
    public enum SoldierState
    {
        Alive = 0,
        Hit = 1,
        Falling = 2,
        Dead = 3,
        Dissolving = 4,
        Gone = 5,
    }

    /// <summary>Color del humo de señal.</summary>
    public enum SignalColor
    {
        Red = 0,
        Green = 1,
        Yellow = 2,
        Violet = 3,
    }

    /// <summary>Sonidos que puede pedir un <c>SoundCue</c> (los clips los asigna la tabla de sonidos de la vista).</summary>
    public enum SoundId
    {
        None = 0,
        ShellWhistle = 1,
        ExplosionNear = 2,
        ExplosionFar = 3,
        GrenadeBounce = 4,
        FireLoop = 5,
        GlassBreak = 6,
        BulletImpact = 7,
        Collapse = 8,
        Flare = 9,
        RainLoop = 10,

        // ---- v2-SP: logros
        HitMarker = 11,
        HitMarkerKill = 12,
        Headshot = 13,
        KillConfirm = 14,
        StreakUp = 15,
        StreakLost = 16,
        MultiKill2 = 17,
        MultiKill3 = 18,
        ObjectiveDone = 19,
        Pickup = 20,
        MissionComplete = 21,
        MissionFailed = 22,
        MedalUnlock = 23,
        Victory = 24,
        Defeat = 25,

        // ---- v2-SP: clima
        WindLoop = 26,
        AshWind = 27,

        // ---- v2-SP: fuego
        FireIgnite = 28,
        EmbersCrackle = 29,

        // ---- v2-SP: bengala
        FlareIgnite = 30,
        FlareLoop = 31,
        FlareLaunch = 32,
        FlareBurst = 33,

        // ---- v2-SP: explosión, refuerzos a bajo volumen
        EarRing = 34,
        DebrisFall = 35,

        // ---- v2-SP: panel de opciones
        UiToggle = 36,
        UiSlider = 37,
    }

    /// <summary>Zona del cuerpo de un impacto a un soldado. (v2-SP; origen: v2)</summary>
    public enum HitZone
    {
        Body = 0,
        Head = 1,
    }

    /// <summary>
    /// Tipo de objetivo del guion (lo traduce el puente desde la fase del juego). (v2-SP; origen: v2)
    /// </summary>
    public enum ObjectiveKind
    {
        Collect = 0,
        Eliminate = 1,
        Burn = 2,
        CallStrike = 3,
        Destroy = 4,
        Reach = 5,
        Defend = 6,
        Interact = 7,
        Survive = 8,
    }

    /// <summary>Estado de un objetivo (baliza de LG-06). (v2-SP; origen: v2)</summary>
    public enum ObjectiveState
    {
        Hidden = 0,
        Active = 1,
        Completed = 2,
        Failed = 3,
    }

    /// <summary>Por qué falló una misión. (v2-SP; origen: v2)</summary>
    public enum MissionFailReason
    {
        PlayerDead = 0,
        ObjectiveLost = 1,
        Timeout = 2,
        Aborted = 3,
    }

    /// <summary>Qué se levantó del suelo. (v2-SP; origen: v2+S01)</summary>
    public enum PickupKind
    {
        Weapon = 0,
        Grenades = 1,
        Flares = 2,
        Medkit = 3,
        /// <summary>Munición (MunicionPickup del juego sin EsGranada).</summary>
        Ammo = 4,
    }

    /// <summary>
    /// Los doce logros (anexo E SP, sección 2). El valor es el bit de la máscara de logros. (v2-SP; origen: v2 (lista
    /// nueva))
    /// </summary>
    public enum AchievementId
    {
        PrimeraSangre = 0,
        Tirador = 1,
        Furia = 2,
        DobleBaja = 3,
        TripleBaja = 4,
        Granadero = 5,
        Demoledor = 6,
        Apagon = 7,
        Derribatorres = 8,
        Cazatanques = 9,
        Medico = 10,
        Veterano = 11,
    }

    /// <summary>Nivel de la medalla de un logro. (v2-SP; origen: v2)</summary>
    public enum MedalTier
    {
        Bronze = 0,
        Silver = 1,
        Gold = 2,
    }

    /// <summary>Tipo de cartel de misión (LG-08). (v2-SP; origen: v2)</summary>
    public enum BannerKind
    {
        MissionStart = 0,
        MissionComplete = 1,
        MissionFailed = 2,
    }

    /// <summary>Sub-objetivos del juego que el puente traduce (anexo D SP, sección 6). (v2-SP; origen: SP)</summary>
    public enum SubObjectiveKind
    {
        /// <summary>GeneradorDelCuartel.Cayo.</summary>
        Generator = 0,
        /// <summary>TorreDestruible.Cayo.</summary>
        Tower = 1,
        /// <summary>ReflectorVigia.Roto.</summary>
        Searchlight = 2,
        /// <summary>OperacionTerminal (evento de instancia).</summary>
        Terminal = 3,
        /// <summary>CargaExplosiva (eventos de instancia AlPlantar y AlExplotar).</summary>
        Charge = 4,
        /// <summary>HelicopteroEnemigo.AlDerribarse (evento de instancia).</summary>
        Helicopter = 5,
        /// <summary>TanqueJefe.AlRendirse (evento de instancia).</summary>
        Tank = 6,
        /// <summary>Reanimacion.Revivido.</summary>
        Revive = 7,
    }

    /// <summary>
    /// Qué produjo una explosión del juego (el hecho v1 ExplosionOccurred no lo lleva). (v2-SP; origen: S01)
    /// </summary>
    public enum ExplosionSource
    {
        Unknown = 0,
        /// <summary>Granada de mano (GrenadeExplodedEvent).</summary>
        HandGrenade = 1,
        /// <summary>Proyectil explosivo (Projectile.ExplodeAt: sin evento en el juego, lo detecta una sonda).</summary>
        Projectile = 2,
        /// <summary>Vehículo destruido (VehicleDestroyedEvent).</summary>
        Vehicle = 3,
        /// <summary>Carga explosiva (CargaExplosiva.AlExplotar).</summary>
        Charge = 4,
        /// <summary>Estructura que cae (TorreDestruible.Cayo, GeneradorDelCuartel.Cayo).</summary>
        Structure = 5,
    }

    /// <summary>Qué guion del juego produjo la fase. (v2-SP; origen: S01)</summary>
    public enum MissionTrack
    {
        /// <summary>SC_Operacion: OperacionDirector y FaseOperacion.</summary>
        Operation = 0,
        /// <summary>SC_Gameplay (Nivel 1): MisionDirector.CambioDeFase.</summary>
        Village = 1,
        /// <summary>SC_Tutorial.</summary>
        Tutorial = 2,
        /// <summary>SC_Nivel3, SC_Nivel4, SC_Nivel5 y SC_Dominio: <c>SP.Niveles.GuiaDeNivel</c>.</summary>
        Campaign = 3,
    }

    /// <summary>Cómo quedó la partida con la fase nueva. (v2-SP; origen: S01)</summary>
    public enum PhaseOutcome
    {
        InProgress = 0,
        Victory = 1,
        Defeat = 2,
    }

    /// <summary>Momento de una granada de mano viva. (v2-SP; origen: S01)</summary>
    public enum GrenadeStage
    {
        Thrown = 0,
        Bounced = 1,
        /// <summary>Explotó o desapareció: el espejo deja de seguirla.</summary>
        Gone = 2,
    }

    /// <summary>Qué le pasó a un destruible del juego. (v2-SP; origen: S01)</summary>
    public enum DestructibleChange
    {
        /// <summary>ObstacleMarker.Golpeado.</summary>
        Hit = 0,
        /// <summary>ObstacleMarker.Derrumbado.</summary>
        Collapsed = 1,
        /// <summary>Demolicion.Demolido.</summary>
        Demolished = 2,
    }

    /// <summary>Estado del fuego de un objeto o área (sonda de fuego). (v2-SP; origen: S01)</summary>
    public enum IgnitionState
    {
        Ignited = 0,
        Burning = 1,
        BurnedOut = 2,
    }

    /// <summary>Momento de un sub-objetivo. (v2-SP; origen: S01)</summary>
    public enum SubObjectiveStage
    {
        Started = 0,
        Completed = 1,
    }

    /// <summary>Por qué los espejos tienen que olvidar lo que llevaban. (v2-SP; origen: S01)</summary>
    public enum ResyncReason
    {
        /// <summary>PartidaGuardada.Restaurada.</summary>
        SaveRestored = 0,
        /// <summary>La fase retrocedió o saltó.</summary>
        PhaseJump = 1,
        /// <summary>Se cargó un sector (SceneManager.sceneLoaded: el juego no avisa el fin de carga).</summary>
        SectorLoaded = 2,
    }

    /// <summary>
    /// Cómo le llega a un efecto el apagado y la intensidad (anexo F: clases de control). (v2-SP; origen: v2)
    /// </summary>
    public enum EffectControlKind
    {
        /// <summary>La compuerta no deja pasar sus cues.</summary>
        Event = 0,
        /// <summary>Tiene estado que queda: recibe EffectTuningCue.</summary>
        Persistent = 1,
        /// <summary>Pasada de pantalla completa: se desactiva la pasada.</summary>
        Screen = 2,
    }

    /// <summary>Canal del juego por el que suena un clip nuestro (anexo E SP, 4.1). (v2-SP; origen: SP)</summary>
    public enum AudioChannel
    {
        /// <summary>Explosiones, fuego, vidrio, bengalas.</summary>
        Sfx = 0,
        /// <summary>Logros e interfaz del panel.</summary>
        Ui = 1,
        /// <summary>Lluvia, viento, ceniza.</summary>
        Ambient = 2,
    }

    /// <summary>
    /// Perfil espacial de un clip (en el juego, uno de los PerfilEspacial de AudioDirector). (v2-SP; origen: SP)
    /// </summary>
    public enum AudioSpatial
    {
        /// <summary>Sin espacialidad (interfaz).</summary>
        Flat2D = 0,
        Default3D = 1,
        Shot3D = 2,
        Explosion3D = 3,
    }

    /// <summary>
    /// Pasadas de post proceso de los efectos de cursada en el renderer del juego (U-03, WP-28). (v2-SP; origen: SP
    /// (si U-03))
    /// </summary>
    public enum CursadaPass
    {
        /// <summary>Pixelado.</summary>
        Pixelate = 0,
        /// <summary>Tramado (dither).</summary>
        Dither = 1,
    }
}
