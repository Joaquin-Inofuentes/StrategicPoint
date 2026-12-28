using System.Collections.Generic;
using System.Linq;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Mil.Fx.Controlador;
using SP.Mil.Fx.Modelo;
using SP.Mil.Geo.Controlador;
using SP.Mil.Geo.Modelo;
using SP.Mil.Piezas.Controlador;
using SP.Mil.Piezas.Modelo;
using SP.Vehicles;
using UnityEngine;

namespace SP.Galerias
{
    public sealed class ExhibidorDeEfectos : Exhibidor
    {
        public override string Clave => "efectos";
        public override string Titulo => "EFECTOS";
        public override string Unidad => "EFECTOS";
        public override Color Color => new Color(0.42f, 0.2f, 0.45f);
        public override int CuentaDelCatalogo => CatalogoFx.Actual.Todos.Count;
        protected override bool EsVariante(string id) => CatalogoFx.Actual.EsVariante(id);

        protected override IEnumerable<KeyValuePair<string, Entrada>> Leer()
            => CatalogoFx.Actual.Familias.SelectMany(fam => CatalogoFx.Actual.Familia(fam)
                .Select(f => new KeyValuePair<string, Entrada>(fam, new Entrada(f.Id, Legible(f.Id)))));

        FichaFx ficha;
        float espera;
        bool repetir = true;
        static readonly string[] acciones = { "DISPARAR DE NUEVO", "REPETIR SOLO SI / NO" };
        public override IReadOnlyList<string> Acciones => acciones;

        string seRepite, aMano;

        public override void Mostrar(string id)
        {
            FxMil.QuitarTodos();
            ficha = CatalogoFx.Actual.Buscar(id);
            // Los dos textos se arman una vez por ficha: el efecto se repite solo y cada vez pedia memoria.
            if (ficha != null) { seRepite = ficha.Uso + "  (se repite solo)"; aMano = ficha.Uso + "  (ESPACIO para disparar)"; }
            Lanzar();
        }

        void Lanzar()
        {
            if (ficha == null) return;
            FxMil.Lanzar(ficha.Id, Vector3.zero, Vector3.up);
            espera = Mathf.Clamp(ficha.Duracion + 0.4f, 1.2f, 5f);
            Aviso = repetir ? seRepite : aMano;
        }

        public override void Hacer(int accion)
        {
            if (accion == 1) repetir = !repetir;
            FxMil.QuitarTodos();
            Lanzar();
        }

        public override void Paso(float dt)
        {
            if (!repetir) return;
            espera -= dt;
            if (espera <= 0f) Lanzar();
        }

        public override Bounds Encuadre() => new Bounds(new Vector3(0f, 1.2f, 0f), new Vector3(5f, 3f, 5f));

        // Sin crear nucleos al salir: en OnDestroy de la escena quedarian objetos sueltos.
        public override void Limpiar()
        {
            FxMil.QuitarTodos();
            if (SP.Vfx.VfxNucleo.Existe) SP.Vfx.VfxNucleo.Actual.Limpiar();
            if (SP.Mil.Fx.Vista.NucleoMil.Existe) SP.Mil.Fx.Vista.NucleoMil.Actual.Limpiar();
            ficha = null;
        }
    }

    public sealed class ExhibidorDeGeometria : Exhibidor
    {
        public override string Clave => "geometria";
        public override string Titulo => "GEOMETRIA";
        public override string Unidad => "PIEZAS DE ESCENARIO";
        public override Color Color => new Color(0.45f, 0.36f, 0.2f);
        public override int CuentaDelCatalogo => CatalogoGeo.Actual.Todos.Count;
        protected override bool EsVariante(string id) => CatalogoGeo.Actual.EsVariante(id);

        protected override IEnumerable<KeyValuePair<string, Entrada>> Leer()
            => CatalogoGeo.Actual.Familias.SelectMany(fam => CatalogoGeo.Actual.Familia(fam)
                .Select(f => new KeyValuePair<string, Entrada>(fam, new Entrada(f.Id, Legible(f.Id)))));

        public override void Mostrar(string id)
        {
            Limpiar();
            var f = CatalogoGeo.Actual.Buscar(id);
            Objeto = FabricaGeo.Actual.Crear(id, Vector3.zero, Quaternion.identity, Raiz);
            if (f != null) Aviso = $"{Legible(f.Grupo)} · {f.Ancho:0.#} x {f.Alto:0.#} x {f.Fondo:0.#} m" + (f.Solida ? " · SOLIDA" : "") + (f.Cobertura ? " · SIRVE DE COBERTURA" : "");
        }

        public override void Limpiar() { Borrar(Objeto); Objeto = null; FabricaGeo.Actual.Vaciar(); }
    }

    // Piezas: armas y torretas disparan a un blanco, los vehiculos se abordan y se manejan, lo demas se acciona.
    public sealed class ExhibidorDePiezas : Exhibidor
    {
        public override string Clave => "piezas";
        public override string Titulo => "PIEZAS Y PREFABS";
        public override string Unidad => "PIEZAS";
        public override Color Color => new Color(0.2f, 0.36f, 0.28f);
        public override int CuentaDelCatalogo => CatalogoDePiezas.Actual.Todos.Count;
        protected override bool EsVariante(string id) => CatalogoDePiezas.Actual.EsVariante(id);

        protected override IEnumerable<KeyValuePair<string, Entrada>> Leer()
            => CatalogoDePiezas.Actual.Familias.SelectMany(fam => CatalogoDePiezas.Actual.Familia(fam)
                .Select(f => new KeyValuePair<string, Entrada>(fam, new Entrada(f.Id, Legible(f.Texto("nombre", f.Id))))));

        const float Distancia = 3.5f;
        FichaDePieza ficha;
        ArmaMil arma;
        VehiculoMil vehiculo;
        InteractuableMil cosa;
        TorretaMil torreta;
        Soldier blanco, tripulante;
        GameObject piscina, balaPrototipo;
        ProjectilePool pool;
        List<string> acciones = new List<string>();
        public override IReadOnlyList<string> Acciones => acciones;
        public override bool Conducible => tripulante != null && vehiculo != null;

        public float VidaDelBlanco => blanco != null ? blanco.Health.Current : 0f;
        public int Disparos => arma != null ? arma.Disparos : 0;
        public ClaseDePieza? Clase => ficha?.Clase;

        public override void Entrar(Transform raiz)
        {
            base.Entrar(raiz);
            if (ProjectilePool.Activo != null) return;
            balaPrototipo = new GameObject("BalaDeGaleria");
            balaPrototipo.transform.SetParent(raiz, false);
            var p = balaPrototipo.AddComponent<Projectile>();
            balaPrototipo.SetActive(false);
            piscina = new GameObject("BalasDeGaleria");
            piscina.transform.SetParent(raiz, false);
            pool = piscina.AddComponent<ProjectilePool>(); pool.Registrar();
            pool.Configure(p, 32);
        }

        public override void Mostrar(string id)
        {
            QuitarPieza();
            ficha = CatalogoDePiezas.Actual.Buscar(id);
            Objeto = FabricaDePiezas.Actual.Crear(id, Vector3.zero, Quaternion.identity, Raiz);
            if (Objeto == null) return;
            arma = Objeto.GetComponent<ArmaMil>(); vehiculo = Objeto.GetComponent<VehiculoMil>();
            cosa = Objeto.GetComponent<InteractuableMil>(); torreta = Objeto.GetComponent<TorretaMil>();
            // La galeria avanza todo con su propio Paso: los Update de la pieza repetirian el tiempo.
            if (arma != null) arma.enabled = false;
            if (torreta != null) torreta.enabled = false;
            acciones = new List<string>();
            if (vehiculo != null)
            {
                acciones.Add("ABORDAR / BAJAR");
                if (vehiculo.Vehiculo.TorretaCanon != null || vehiculo.Vehiculo.TorretaMetralleta != null) acciones.Add("DISPARAR");
                Aviso = $"VEHICULO · {vehiculo.Datos.Asientos} ASIENTOS · VIDA {vehiculo.Datos.Vida} · ABORDA y maneja con WASD";
            }
            else if (arma != null)
            {
                arma.transform.position = new Vector3(0f, 1.1f, 0f);
                PonerBlanco(arma.Datos.Modo == "melee" || arma.Datos.Modo == "mina" ? Mathf.Min(1.4f, arma.Datos.Alcance * 0.8f) : Mathf.Min(Distancia, arma.Datos.Alcance * 0.8f));
                acciones.Add(torreta != null ? "ACTIVAR TORRETA" : "DISPARAR AL BLANCO");
                acciones.Add("REPONER BLANCO");
                Aviso = $"{(torreta != null ? "TORRETA" : "ARMA")} · {Legible(arma.Datos.Modo)} · DANO {arma.Datos.Dano} · CARGADOR {arma.Datos.Cargador}";
            }
            else if (cosa != null)
            {
                bool destructible = ficha.Clase == ClaseDePieza.Destructible;
                acciones.Add(cosa.GetPrompt(null));
                acciones.Add(destructible ? "PEGARLE UN TIRO" : "DANAR");
                acciones.Add("RESTAURAR");
                Aviso = $"{Legible(ficha.Clase.ToString())} · EFECTO: {Legible(cosa.Datos.Efecto)}";
            }
        }

        void PonerBlanco(float a)
        {
            QuitarBlanco();
            blanco = Soldado("Blanco", TeamId.Enemy, new Vector3(0f, 0f, a), new Color(0.8f, 0.28f, 0.2f));
        }

        Soldier Soldado(string nombre, TeamId bando, Vector3 donde, Color color)
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(Raiz, false);
            go.transform.position = donde;
            go.AddComponent<Health>();
            var c = go.AddComponent<CapsuleCollider>(); c.radius = 0.45f; c.height = 1.8f; c.center = new Vector3(0f, 0.9f, 0f);
            var cuerpo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Borrar(cuerpo.GetComponent<Collider>());
            cuerpo.transform.SetParent(go.transform, false);
            cuerpo.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            cuerpo.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
            cuerpo.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("galeria_" + nombre.ToLowerInvariant(), color, 0.1f);
            var s = go.AddComponent<Soldier>();
            s.Configure(nombre, bando, default, 100000);
            s.Bootstrap();
            // Es un muneco: ni decide ni se mueve.
            if (s.Brain != null) s.Brain.enabled = false;
            if (s.Motor != null) s.Motor.enabled = false;
            ActorRegistry.Register(s);
            return s;
        }

        void Quitar(ref Soldier s)
        {
            if (s == null) return;
            ActorRegistry.Unregister(s);
            Borrar(s.gameObject);
            s = null;
        }
        void QuitarBlanco() => Quitar(ref blanco);

        public override void Hacer(int accion)
        {
            if (Objeto == null) return;
            if (vehiculo != null)
            {
                if (accion == 0) Abordar();
                else Canonazo();
                return;
            }
            if (arma != null)
            {
                if (accion == 1) { PonerBlanco(blanco != null ? blanco.transform.position.z : Distancia); arma.OnSpawn(); return; }
                if (torreta != null) { torreta.enabled = false; torretaActiva = !torretaActiva; Aviso = torretaActiva ? "TORRETA ACTIVA" : "TORRETA EN ESPERA"; return; }
                var boca = arma.Vista.Boca.position;
                var mira = blanco != null ? blanco.transform.position + Vector3.up * 0.9f - boca : arma.transform.forward;
                if (arma.Datos.Modo == "melee") mira = arma.transform.forward;
                if (arma.Datos.Modo == "arrojar" || arma.Datos.Gravedad > 0f) mira += Vector3.up * 0.8f;
                if (arma.TryFire(arma.Datos.Modo == "melee" ? arma.transform.position : boca, mira)) Aviso = arma.Datos.Modo == "mina" ? "MINA PLANTADA" : "DISPARO";
                else Aviso = arma.RecargaRestante > 0f ? "RECARGANDO..." : "ESPERANDO LA CADENCIA";
                return;
            }
            if (cosa == null) return;
            if (accion == 0)
            {
                bool usado = cosa.Usar(null);
                Aviso = usado ? $"ACCIONADO ({cosa.UsosHechos}) · ESTADO {cosa.Estado + 1} DE {cosa.Datos.Estados}" : "SIN USOS: RESTAURA LA PIEZA";
            }
            else if (accion == 1) { cosa.Danar(Mathf.Max(1, cosa.Datos.Vida / 3)); Aviso = cosa.Destruido ? "DESTRUIDA" : "VIDA " + cosa.Vida; }
            else { cosa.OnSpawn(); Aviso = "RESTAURADA"; }
        }

        bool torretaActiva;

        void Abordar()
        {
            if (tripulante == null)
            {
                tripulante = Soldado("Tripulante", TeamId.Player, vehiculo.transform.position + Vector3.left * 3f, new Color(0.25f, 0.5f, 0.85f));
                if (!vehiculo.Vehiculo.Mount(tripulante, null, true)) { Quitar(ref tripulante); Aviso = "NO SE PUDO ABORDAR"; return; }
                Aviso = "A BORDO · WASD para andar";
            }
            else
            {
                vehiculo.Vehiculo.Dismount(tripulante);
                Quitar(ref tripulante);
                Aviso = "PIE A TIERRA";
            }
        }

        void Canonazo()
        {
            var w = vehiculo.Vehiculo.TorretaCanon != null ? vehiculo.Vehiculo.TorretaCanon : vehiculo.Vehiculo.TorretaMetralleta;
            if (w == null) return;
            Aviso = w.TryFire() ? "DISPARO" : "ESPERANDO LA CADENCIA";
        }

        public override void Conducir(float acelerador, float giro, float dt)
        {
            if (!Conducible) return;
            if (Mathf.Approximately(acelerador, 0f) && Mathf.Approximately(giro, 0f)) vehiculo.Motor.Brake(dt);
            else vehiculo.Motor.Drive(acelerador, giro, dt);
        }

        public override void Paso(float dt)
        {
            if (arma != null)
            {
                if (torreta != null && torretaActiva) torreta.Tick(dt);
                arma.Tick(dt);
            }
            else if (vehiculo == null && cosa != null) cosa.Vista.Tick(dt);
            if (vehiculo != null)
            {
                vehiculo.Vehiculo.TorretaCanon?.Tick(dt);
                vehiculo.Vehiculo.TorretaMetralleta?.Tick(dt);
            }
            // Sin WorldSimulationDriver en la galeria: las balas las avanza ella.
            SpatialGrid.Rebuild();
            var balas = Projectile.ActiveInstances;
            for (int i = balas.Count - 1; i >= 0; i--)
                if (i < balas.Count && balas[i] != null && balas[i].gameObject.activeSelf) balas[i].Tick(dt);
        }

        // Con blanco, de costado: arma y blanco se ven sin taparse.
        public override float? RumboInicial => blanco != null ? 265f : (float?)null;

        public override Bounds Encuadre()
        {
            var b = base.Encuadre();
            if (blanco != null) b.Encapsulate(Medir(blanco.gameObject, new Bounds(blanco.transform.position + Vector3.up * 0.9f, Vector3.one)));
            return b;
        }

        void QuitarPieza()
        {
            torretaActiva = false;
            if (tripulante != null && vehiculo != null) vehiculo.Vehiculo.Dismount(tripulante);
            Quitar(ref tripulante);
            QuitarBlanco();
            if (cosa != null) SesionLog.QuitarGuardable(cosa);
            if (vehiculo != null) Vehicle.Todos.Remove(vehiculo.Vehiculo);
            Borrar(Objeto);
            Objeto = null; arma = null; vehiculo = null; cosa = null; torreta = null; ficha = null;
            FabricaDePiezas.Actual.Vaciar();
            acciones = new List<string>();
        }

        public override void Limpiar()
        {
            QuitarPieza();
            if (piscina != null) { Borrar(piscina); Borrar(balaPrototipo); ProjectilePool.ReiniciarActivo(); piscina = null; }
        }
    }
}
