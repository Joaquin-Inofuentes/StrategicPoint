using System.Collections.Generic;
using System.Linq;
using SP.Vida;
using SP.Vida.Gente;
using UnityEngine;

namespace SP.Galerias
{
    // Civiles: el cuerpo y la conducta reales (CivilVida): rutina, paso, carrera y como reacciona cada uno a un tiro.
    public sealed class ExhibidorDeCiviles : Exhibidor
    {
        public override string Clave => "civiles";
        public override string Titulo => "CIVILES";
        public override string Unidad => "CIVILES";
        public override Color Color => new Color(0.17f, 0.36f, 0.46f);
        public override int CuentaDelCatalogo => CargaCiviles.Catalogo.Todos.Count;
        protected override bool EsVariante(string id) => CargaCiviles.Catalogo.EsVariante(id);

        protected override IEnumerable<KeyValuePair<string, Entrada>> Leer()
        {
            var c = CargaCiviles.Catalogo;
            return c.Familias.SelectMany(fam => c.Familia(fam).Select(f => new KeyValuePair<string, Entrada>(fam, new Entrada(f.Id, SinTildes(f.Nombre)))));
        }

        static readonly string[] acciones = { "SU RUTINA", "CAMINAR", "CORRER", "OIR UN TIRO", "HERIRLO", "MATARLO", "REVIVIRLO" };
        // A los chicos no se les ofrece herirlos ni matarlos.
        static readonly string[] accionesDeMenor = { "SU RUTINA", "CAMINAR", "CORRER", "OIR UN TIRO" };
        public static bool EsMenor(FichaCivil f) => f.Edad == "nino" || f.Edad == "adolescente";
        public override IReadOnlyList<string> Acciones => civil != null && EsMenor(civil.Ficha) ? accionesDeMenor : acciones;
        const float Radio = 3f;
        static readonly Quaternion DeFrente = Quaternion.Euler(0f, 160f, 0f);

        FabricaCiviles fabrica;
        CivilVida civil;
        int modo, vuelta;

        public CivilVida Civil => civil;

        public override void Mostrar(string id)
        {
            Limpiar();
            fabrica = new FabricaCiviles();
            Objeto = fabrica.Crear(id, Vector3.zero, DeFrente, Raiz);
            civil = Objeto.GetComponent<CivilVida>();
            civil.AutoPaso = false; civil.Ambulante = false;
            Hacer(0);
        }

        public override void Hacer(int accion)
        {
            if (civil == null || accion < 0 || accion >= Acciones.Count) return;
            if (accion != 6 && !civil.Salud.IsAlive) { Aviso = "ESTA MUERTO: REVIVIRLO"; return; }
            modo = accion; vuelta = 0;
            var f = civil.Ficha;
            string nota = "";
            switch (accion)
            {
                case 0: case 6: civil.Reiniciar(Vector3.zero, DeFrente); break;
                case 1: case 2: SeguirRonda(); break;
                case 3:
                    civil.Ordenar("rutina", f.ClipPropio);
                    civil.Estimular(Estimulo.Disparo, civil.transform.position + civil.transform.forward * 5f, 1f);
                    nota = "REACCION: " + Legible(f.Reaccion);
                    break;
                case 4: civil.Salud.TakeDamage(Mathf.Max(1, civil.Salud.MaxHealth / 5), -1); nota = "VIDA " + civil.Salud.Current; break;
                case 5: civil.Salud.TakeDamage(100000, -1); break;
            }
            Aviso = $"{f.Codigo} · {acciones[accion]}" + (nota.Length > 0 ? " · " + nota : "");
        }

        // Caminar y correr dan vueltas en redondo dentro de la galeria.
        void SeguirRonda()
        {
            float a = vuelta++ * Mathf.PI / 4f;
            bool corre = modo == 2;
            civil.Ordenar(corre ? "volver" : "caminar", corre ? Clips.Correr : Clips.Caminar);
            civil.Ir(new Vector3(Mathf.Sin(a) * Radio, 0f, Mathf.Cos(a) * Radio), corre ? civil.Ficha.VelocidadCorrer : civil.Ficha.VelocidadCaminar);
        }

        public override void Paso(float dt)
        {
            if (civil == null) return;
            civil.Paso(dt);
            if ((modo == 1 || modo == 2) && civil.Salud.IsAlive && civil.Estado == "rutina") SeguirRonda();
            // El que huye no se va de la galeria.
            var p = civil.transform.position;
            var plano = new Vector3(p.x, 0f, p.z);
            if (plano.magnitude > Radio * 2f) { plano = plano.normalized * Radio * 2f; civil.transform.position = new Vector3(plano.x, p.y, plano.z); }
        }

        public override Bounds Encuadre()
        {
            if (civil == null) return base.Encuadre();
            float alto = Mathf.Max(1f, civil.Cuerpo.Alto), ancho = Mathf.Max(1f, civil.Cuerpo.Radio * 3f);
            return new Bounds(civil.transform.position + Vector3.up * alto * 0.5f, new Vector3(ancho, alto, ancho));
        }

        public override void Limpiar() { Borrar(Objeto); Objeto = null; civil = null; fabrica = null; }
    }
}
