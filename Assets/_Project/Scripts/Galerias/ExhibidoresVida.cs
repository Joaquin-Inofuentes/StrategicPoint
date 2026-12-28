using System.Collections.Generic;
using System.Linq;
using SP.Combat;
using SP.Vida;
using SP.Vida.Fauna;
using SP.Vida.Plaga;
using UnityEngine;

namespace SP.Galerias
{
    // La Plaga: el cuerpo real de cada ficha, con sus animaciones; se lo puede hacer reaccionar.
    public sealed class ExhibidorDePlaga : Exhibidor
    {
        public override string Clave => "plaga";
        public override string Titulo => "LA PLAGA";
        public override string Unidad => "ZOMBIS";
        public override Color Color => new Color(0.46f, 0.2f, 0.17f);
        // En rediseno (sub24): no se muestran. Cuando esten listos, dejar esta lista vacia.
        public static readonly HashSet<string> Ocultos = new HashSet<string> { "ZOM-31", "ZOM-47", "ZOM-45", "ZOM-01" };
        public override int CuentaDelCatalogo => FabricaZombi.Fichas.Todos.Count(f => !Ocultos.Contains(f.Codigo));
        public override string Nota
        {
            get { int n = FabricaZombi.Fichas.Todos.Count - CuentaDelCatalogo; return n > 0 ? n + " EN REDISENO" : ""; }
        }
        protected override bool EsVariante(string id) => FabricaZombi.Fichas.EsVariante(id);

        protected override IEnumerable<KeyValuePair<string, Entrada>> Leer()
            => FabricaZombi.Fichas.Familias.SelectMany(fam => FabricaZombi.Fichas.Familia(fam).Where(f => !Ocultos.Contains(f.Codigo))
                .Select(f => new KeyValuePair<string, Entrada>(fam, new Entrada(f.Id, SinTildes(f.Nombre)))));

        static readonly string[] acciones = { "SU ANIMACION", "CAMINAR", "CORRER", "ATACAR", "RECIBIR UN TIRO", "MORIR", "QUIETO" };
        public override IReadOnlyList<string> Acciones => acciones;

        FichaZombi ficha;
        CuerpoPlaga cuerpo;
        string clip = Clips.Quieto;
        float t, reloj;
        Bounds medida;

        public string Clip => clip;

        public override void Mostrar(string id)
        {
            Limpiar();
            ficha = FabricaZombi.Fichas.Buscar(id);
            Objeto = new GameObject(ficha.Codigo);
            Objeto.transform.SetParent(Raiz, false);
            Objeto.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            cuerpo = (CuerpoPlaga)FabricaZombi.Actual.Armar(ficha, Objeto.transform);
            reloj = 0f;
            Hacer(0);
            Paso(0f);
            medida = Medir(Objeto, new Bounds(Vector3.up, Vector3.one));
        }

        public override void Hacer(int accion)
        {
            if (ficha == null) return;
            clip = accion == 1 ? Clips.Caminar : accion == 2 ? Clips.Correr : accion == 3 ? Clips.Atacar : accion == 4 ? Clips.Dano
                : accion == 5 ? Clips.Morir : accion == 6 ? Clips.Quieto : ficha.ClipPropio;
            t = 0f;
            Aviso = $"{ficha.Codigo} · VIDA {ficha.Vida} · VELOCIDAD {ficha.Velocidad:0.#} · {Titulo}: {acciones[accion]}\n{ficha.ComoGanarle}";
        }

        public override void Paso(float dt)
        {
            if (cuerpo == null) return;
            t += dt; reloj += dt;
            float velocidad = clip == Clips.Correr ? ficha.Velocidad * 1.8f : ficha.Velocidad;
            bool ciclico = clip == Clips.Caminar || clip == Clips.Correr || clip == Clips.Quieto || clip == ficha.ClipPropio;
            float duracion = cuerpo.Duracion(clip);
            // Lo que tiene fin vuelve solo; morir se queda un rato en el piso.
            if (clip == Clips.Atacar && t > duracion) t = 0f;
            else if (clip == Clips.Dano && t > duracion) Hacer(6);
            else if (clip == Clips.Morir && t > duracion + 2.5f) Hacer(6);
            cuerpo.Mezclar(clip, ciclico ? reloj : t, reloj * velocidad * 0.6f, 0.35f);
        }

        public override Bounds Encuadre()
        {
            float alto = cuerpo != null ? Mathf.Max(1f, cuerpo.Alto) : 2f;
            float ancho = cuerpo != null ? Mathf.Max(0.8f, cuerpo.Radio * 2f) : 1f;
            var b = new Bounds(new Vector3(0f, alto * 0.5f, 0f), new Vector3(ancho, alto, ancho));
            if (cuerpo != null) b.Encapsulate(medida);
            return b;
        }

        public override void Limpiar() { Borrar(Objeto); Objeto = null; cuerpo = null; ficha = null; }
    }

    // Animales: la conducta real (AnimalVida) en un corral redondo: camina, corre, oye un tiro, ataca un maniqui, muere.
    public sealed class ExhibidorDeAnimales : Exhibidor
    {
        public override string Clave => "animales";
        public override string Titulo => "ANIMALES";
        public override string Unidad => "ANIMALES";
        public override Color Color => new Color(0.24f, 0.4f, 0.2f);
        public override int CuentaDelCatalogo => FabricaAnimales.Cargar().Todos.Count;
        protected override bool EsVariante(string id) => FabricaAnimales.Cargar().EsVariante(id);

        protected override IEnumerable<KeyValuePair<string, Entrada>> Leer()
        {
            var c = FabricaAnimales.Cargar();
            return c.Familias.SelectMany(fam => c.Familia(fam).Select(f => new KeyValuePair<string, Entrada>(fam, new Entrada(f.Id, SinTildes(f.Nombre)))));
        }

        static readonly string[] acciones = { "SU ANIMACION", "CAMINAR", "CORRER", "OIR UN TIRO", "ATACAR AL MANIQUI", "HERIRLO", "MATARLO", "REVIVIRLO" };
        public override IReadOnlyList<string> Acciones => acciones;
        const float Radio = 4f;

        FabricaAnimales fabrica;
        AnimalVida animal;
        GameObject maniqui;
        int modo, vuelta;
        float reloj;

        public AnimalVida Animal => animal;

        public override void Mostrar(string id)
        {
            Limpiar();
            fabrica = new FabricaAnimales();
            Objeto = fabrica.Crear(id, Vector3.zero, Quaternion.Euler(0f, 145f, 0f), Raiz);
            animal = Objeto.GetComponent<AnimalVida>();
            animal.Autonomo = false; animal.Manual = true;
            if (animal.Ficha.Acuatico) animal.NivelDelAgua = 0f;
            reloj = 0f;
            Hacer(0);
        }

        public override void Hacer(int accion)
        {
            if (animal == null) return;
            if (accion != 7 && !animal.Vida.IsAlive) { Aviso = "ESTA MUERTO: REVIVIRLO"; return; }
            modo = accion; vuelta = 0;
            animal.Calmar();
            if (accion != 4) { Borrar(maniqui); maniqui = null; }
            var f = animal.Ficha;
            string nota = "";
            switch (accion)
            {
                case 3: animal.Estimular(Estimulo.Disparo, animal.transform.position + animal.transform.forward * 5f, 1f); nota = "REACCION: " + Legible(f.Reaccion); break;
                case 4:
                    Borrar(maniqui);
                    maniqui = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    maniqui.name = "Maniqui"; maniqui.transform.SetParent(Raiz, false);
                    float talla = Mathf.Clamp(animal.Cuerpo.Alto, 0.2f, 1.2f);
                    maniqui.transform.localScale = new Vector3(0.4f, 0.5f, 0.4f) * talla;
                    maniqui.transform.position = animal.transform.position + animal.transform.forward * (animal.Alcance * 0.8f) + Vector3.up * (0.5f * talla);
                    maniqui.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("galeria_blanco", new Color(0.8f, 0.28f, 0.2f), 0.1f);
                    var h = maniqui.AddComponent<Health>(); h.Initialize(810000, 1000);
                    animal.Atacar(h);
                    nota = f.Dano > 0 ? "PEGA " + f.Dano : "NO HACE DANO";
                    break;
                case 5: animal.Vida.TakeDamage(Mathf.Max(1, animal.Vida.MaxHealth / 5), -1); nota = "VIDA " + animal.Vida.Current; break;
                case 6: animal.Vida.TakeDamage(100000, -1); break;
                case 7:
                    animal.Reiniciar_(820000);
                    animal.transform.position = Vector3.zero; animal.transform.rotation = Quaternion.Euler(0f, 145f, 0f); modo = 0;
                    break;
            }
            Aviso = $"{f.Codigo} · {acciones[accion]}" + (nota.Length > 0 ? " · " + nota : "");
        }

        public override void Paso(float dt)
        {
            if (animal == null) return;
            reloj += dt;
            if ((modo == 1 || modo == 2) && animal.Vida.IsAlive)
            {
                float a = vuelta * Mathf.PI / 4f;
                var destino = new Vector3(Mathf.Sin(a) * Radio, animal.transform.position.y, Mathf.Cos(a) * Radio);
                var d = destino - animal.transform.position; d.y = 0f;
                if (d.magnitude < 1f) vuelta++;
                animal.IrA(destino, modo == 2);
            }
            animal.Paso(dt);
            if (modo == 0 && animal.Vida.IsAlive) animal.Cuerpo.Posar(animal.Ficha.ClipPropio, reloj, 0f);
            // El que huye o vuela no se va de la galeria.
            var p = animal.transform.position;
            var plano = new Vector3(p.x, 0f, p.z);
            if (plano.magnitude > Radio * 2f) { plano = plano.normalized * Radio * 2f; animal.transform.position = new Vector3(plano.x, p.y, plano.z); }
        }

        public override Bounds Encuadre()
        {
            if (animal == null) return base.Encuadre();
            float alto = Mathf.Max(0.3f, animal.Cuerpo.Alto), largo = Mathf.Max(0.3f, animal.Cuerpo.Largo);
            var b = new Bounds(animal.transform.position + Vector3.up * alto * 0.5f, new Vector3(largo, alto, largo));
            if (maniqui != null && Vector3.Distance(maniqui.transform.position, animal.transform.position) < animal.Alcance + largo + 1f)
                b.Encapsulate(Medir(maniqui, b));
            return b;
        }

        public override void Limpiar()
        {
            Borrar(maniqui); maniqui = null;
            Borrar(Objeto); Objeto = null; animal = null; fabrica = null;
        }
    }
}
