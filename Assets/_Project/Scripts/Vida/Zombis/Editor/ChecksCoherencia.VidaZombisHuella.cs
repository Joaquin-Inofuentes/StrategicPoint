using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SP.Red;
using SP.Vida.Plaga;
using SP.Zombis;
using UnityEngine;

namespace SP.EditorTools
{
    // VIDA-ZOM-HUELLA: cada ataque en una arena de grilla de 1 m. VIDA-ZOM-CONTRA: el contra declarado baja >= 25 % lo recibido.
    public static partial class ChecksCoherencia
    {
        public sealed class VzHuellaDe
        {
            public FichaZombi Ficha;
            public readonly HashSet<int> Celdas = new HashSet<int>();
            public int DanoMaximo, Estados;
            public float Aviso, Duracion;
        }

        const float VzDt = 0.05f, VzSegundos = 16f, VzReaccion = 0.4f;
        const int VzVida = 100000;

        static SupervivienteZombi VzMuneco(List<GameObject> basura, Vector3 p)
        {
            var go = new GameObject("muneco", typeof(CharacterController));
            basura.Add(go);
            go.transform.position = p;
            var v = go.AddComponent<SupervivienteZombi>();
            v.Preparar(); v.Salud.Initialize(SupervivienteZombi.PrimerId + basura.Count, VzVida);
            go.transform.LookAt(new Vector3(0f, p.y, 0f));
            return v;
        }

        static void VzLimpiar(List<GameObject> basura)
        {
            CampoDeEfectos.Limpiar(); EstadosDeVictima.Limpiar();
            foreach (var g in basura) if (g != null) { if (g.TryGetComponent<Infectado>(out var i)) i.Retirar(); UnityEngine.Object.DestroyImmediate(g); }   // en edicion no corre OnDestroy
            basura.Clear();
        }

        static ZombiVida VzZombi(List<GameObject> basura, FichaZombi f)
        {
            var z = ZombiVida.Crear(null, f, basura.Count);
            basura.Add(z.gameObject);
            z.Aparecer(Vector3.zero);
            return z;
        }

        // Ejecuta el ataque de z contra 'objetivos' tal como lo hace el zombi (aviso, golpe, efecto); 'cada' puede mover o defender.
        static void VzEjecutar(ZombiVida z, List<SupervivienteZombi> objetivos, SupervivienteZombi carnada, Action<float> cada)
        {
            var a = z.Ataque;
            z.Alerta = true; z.Recarga = 0f; z.Carnada = carnada;
            float golpe = -1f;
            for (float t = 0f; t < VzSegundos; t += VzDt)
            {
                if (a.Disparador == Disparador.AlSerHerido && golpe < 0f && t >= 0.2f) { z.Salud.TakeDamage(5, carnada.Salud.ActorId); golpe = t; }
                if (a.Disparador == Disparador.AlMorir && golpe < 0f && t >= 0.2f) { z.Salud.TakeDamage(1000000, carnada.Salud.ActorId); golpe = t; }
                cada(t);
                if (z.Salud.IsAlive || z.Muerto >= 0f) z.Paso(VzDt, objetivos);
                CampoDeEfectos.Paso(VzDt, objetivos);
                if (z.Ataques >= 1 && z.Ataque.Disparador == Disparador.Cercania) z.Recarga = 999f;   // una sola vez
                Physics.SyncTransforms();
            }
        }

        public static VzHuellaDe VzHuella(FichaZombi f)
        {
            var basura = new List<GameObject>();
            var apagado = SP.Vfx.Vfx.Apagado; SP.Vfx.Vfx.Apagado = true;
            var h = new VzHuellaDe { Ficha = f };
            try
            {
                CampoDeEfectos.Limpiar(); EstadosDeVictima.Limpiar();
                var z = VzZombi(basura, f);
                float d = Mathf.Clamp(z.Ataque.Distancia, 1.2f, 9f);
                var carnada = VzMuneco(basura, new Vector3(0f, 0f, d));
                var objetivos = new List<SupervivienteZombi> { carnada };
                var lugares = new List<Vector3> { carnada.transform.position };
                for (int x = -9; x <= 9; x++)
                    for (int c = -5; c <= 14; c++)
                    {
                        var p = new Vector3(x + 0.25f, 0f, c + 0.25f);
                        if ((p - carnada.transform.position).magnitude < 0.6f || p.magnitude < 0.6f) continue;
                        objetivos.Add(VzMuneco(basura, p)); lugares.Add(p);
                    }
                var estados = new int[objetivos.Count];
                var vidas = objetivos.Select(o => o.Salud.Current).ToArray();
                Physics.SyncTransforms();
                z.SinAtaque = false;
                float ultimo = 0f;
                VzEjecutar(z, objetivos, carnada, t =>
                {
                    for (int i = 0; i < objetivos.Count; i++)
                    {
                        var o = objetivos[i];
                        int m = 0;
                        for (int e = 0; e < EstadosDeVictima.Cuantos; e++) if (EstadosDeVictima.Tiene(o, (EstadoV)e)) m |= 1 << e;
                        if (m != 0 || o.Salud.Current < vidas[i]) ultimo = t;
                        vidas[i] = o.Salud.Current;
                        estados[i] |= m;
                        if ((o.transform.position - lugares[i]).sqrMagnitude > 0.0025f) { estados[i] |= 1 << 30; o.Teletransportar(lugares[i]); }
                    }
                });
                for (int i = 0; i < objetivos.Count; i++)
                {
                    int dano = VzVida - objetivos[i].Salud.Current;
                    if (dano <= 0 && estados[i] == 0) continue;
                    var p = lugares[i];
                    h.Celdas.Add(Mathf.FloorToInt(p.x + 20) * 100 + Mathf.FloorToInt(p.z + 20));
                    h.DanoMaximo = Mathf.Max(h.DanoMaximo, dano);
                    h.Estados |= estados[i];
                }
                h.Aviso = z.Ataque.Aviso; h.Duracion = ultimo;
            }
            finally { VzLimpiar(basura); SP.Vfx.Vfx.Apagado = apagado; }
            return h;
        }

        static bool VzCerca(float a, float b) => Mathf.Abs(a - b) <= 0.25f * Mathf.Max(a, b) + 0.01f;

        static string VzNombres(int m) => string.Join(",", Enum.GetValues(typeof(EstadoV)).Cast<EstadoV>().Where(e => (m & (1 << (int)e)) != 0).Select(e => e.ToString())) + ((m & (1 << 30)) != 0 ? ",Desplazado" : "");

        [Coherencia("VIDA-ZOM-HUELLA")]
        static List<string> VzHuellas()
        {
            var mal = new List<string>();
            var lista = new List<VzHuellaDe>();
            var informe = new StringBuilder("id\tataque\tentrega\tefecto\tcontra\tceldas\tdano_max\testados\taviso_s\tduracion_s\n");
            foreach (var f in VzFichas)
            {
                VzHuellaDe h;
                try { h = VzHuella(f); }
                catch (Exception e) { mal.Add($"{f.Id}: excepcion {e.Message}"); Debug.LogException(e); continue; }
                lista.Add(h);
                informe.AppendLine($"{f.Id}\t{f.Ataque}\t{f.Entrega}\t{f.Efecto}\t{f.Contra}\t{h.Celdas.Count}\t{h.DanoMaximo}\t{VzNombres(h.Estados)}\t{h.Aviso.ToString("0.0", VzInv)}\t{h.Duracion.ToString("0.0", VzInv)}");
                if (h.Celdas.Count == 0) mal.Add(f.Id + ": el ataque no alcanza nada");
                if (h.Aviso < 0.8f) mal.Add($"{f.Id}: aviso {h.Aviso} < 0,8");
            }
            for (int i = 0; i < lista.Count; i++)
                for (int j = i + 1; j < lista.Count; j++)
                {
                    var a = lista[i]; var b = lista[j];
                    if (a.Estados != b.Estados || a.Celdas.Count == 0) continue;
                    int y = a.Celdas.Count(b.Celdas.Contains), o = a.Celdas.Count + b.Celdas.Count - y;
                    if (y / (float)o > 0.6f && VzCerca(a.Aviso, b.Aviso) && VzCerca(a.Duracion, b.Duracion) && VzCerca(a.DanoMaximo, b.DanoMaximo))
                        mal.Add($"huella igual: {a.Ficha.Id} ~ {b.Ficha.Id}");
                }
            Directory.CreateDirectory(VzDocs); File.WriteAllText(VzDocs + "huellas.tsv", informe.ToString());
            return mal;
        }

        // Lo recibido por un bot: dano + 4 por cada segundo con un estado puesto.
        static float VzRecibido(FichaZombi f, bool conContra)
        {
            var basura = new List<GameObject>();
            var apagado = SP.Vfx.Vfx.Apagado; SP.Vfx.Vfx.Apagado = true;
            try
            {
                CampoDeEfectos.Limpiar(); EstadosDeVictima.Limpiar();
                var z = VzZombi(basura, f);
                z.Aguante = SP.Vida.Plaga.PlagaEnJuego.Aguante;   // la vida que tiene en partida
                z.Aparecer(Vector3.zero);
                float d = Mathf.Clamp(z.Ataque.Distancia, 1.2f, 9f);
                var v = VzMuneco(basura, new Vector3(0f, 0f, d));
                var objetivos = new List<SupervivienteZombi> { v };
                Physics.SyncTransforms();
                float segundos = 0f;
                var contra = f.Contra;
                GameObject muro = null;
                float enfriando = VzReaccion;
                // El piloto responde como en la partida: un tiro del fusil cada Cadencia, con linea de vista y si puede usar el arma.
                void Tirar(Infectado blanco)
                {
                    if (enfriando > 0f || blanco == null || !blanco.Salud.IsAlive) return;
                    if (EstadosDeVictima.Tiene(v, EstadoV.Desarmado) || EstadosDeVictima.Tiene(v, EstadoV.Congelado) || EstadosDeVictima.Tiene(v, EstadoV.Derribado) || EstadosDeVictima.Tiene(v, EstadoV.ArmaTrabada)) return;
                    var ojos = v.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
                    if (!Vision.Libre(ojos, blanco.transform.position + Vector3.up * blanco.AlturaDeBlanco)) return;
                    enfriando = SupervivienteZombi.Cadencia;
                    blanco.Salud.TakeDamage(blanco.Mitigar(SupervivienteZombi.DanoPorTiro, ojos), v.Salud.ActorId);
                }
                VzEjecutar(z, objetivos, v, t =>
                {
                    for (int e = 0; e < EstadosDeVictima.Cuantos; e++) if (EstadosDeVictima.Tiene(v, (EstadoV)e)) segundos += VzDt;
                    bool libre = !EstadosDeVictima.Tiene(v, EstadoV.Pegado) && !EstadosDeVictima.Tiene(v, EstadoV.Congelado) && !EstadosDeVictima.Tiene(v, EstadoV.Derribado);
                    var pos = v.transform.position;
                    Vector3 delZombi = pos - z.transform.position; delZombi.y = 0f;
                    Vector3 mover = Vector3.zero;
                    if (!conContra)
                    {
                        // Sin el contra: se queda donde esta, mirando al zombi (si el contra es quedarse quieto, da vueltas).
                        if (contra == Contra.Quieto) mover = new Vector3(Mathf.Cos(t * 2f), 0f, Mathf.Sin(t * 2f));
                    }
                    else switch (contra)
                    {
                        case Contra.Alejarse: mover = delZombi.normalized; break;
                        case Contra.Acercarse: if (delZombi.magnitude > 1.2f) mover = -delZombi.normalized; break;
                        case Contra.Lateral: if (t < z.Ataque.Aviso + 0.8f) mover = Vector3.right; break;
                        case Contra.Flanquear: mover = Vector3.Cross(Vector3.up, delZombi.normalized); break;
                        case Contra.Salir:
                            foreach (var zona in CampoDeEfectos.Zonas)
                                if (zona.Contiene(pos)) { var s = pos - zona.Pos; s.y = 0f; mover = s.sqrMagnitude > 0.05f ? s.normalized : Vector3.right; break; }
                            break;
                        case Contra.MatarLejos:
                        case Contra.MatarAntes:
                            enfriando -= VzDt;
                            Tirar(z);
                            break;
                        case Contra.DispararObjeto:
                            ObjetoPlaga cercano = null;
                            foreach (var o in ObjetoPlaga.Activos)
                                if (o.Salud.IsAlive && (cercano == null || (o.transform.position - v.transform.position).sqrMagnitude < (cercano.transform.position - v.transform.position).sqrMagnitude)) cercano = o;
                            if (cercano == null) enfriando = Mathf.Max(enfriando, VzReaccion);   // cada objeto nuevo pide apuntar
                            else { enfriando -= VzDt; Tirar(cercano); }
                            break;
                        case Contra.Cubrirse:
                            if (muro == null) { muro = GameObject.CreatePrimitive(PrimitiveType.Cube); basura.Add(muro); muro.transform.position = new Vector3(0f, 1f, d - 1.2f); muro.transform.localScale = new Vector3(4f, 4f, 0.3f); Physics.SyncTransforms(); }
                            // Sin malla de navegacion el zombi atravesaria la pared: se la trata como solida.
                            if (z.transform.position.z > d - 1.8f) z.transform.position = new Vector3(z.transform.position.x, z.transform.position.y, d - 1.8f);
                            break;
                        case Contra.NoMirar:
                            if (t > 0.3f) v.transform.rotation = Quaternion.LookRotation(delZombi);
                            break;
                        case Contra.Espalda: v.transform.rotation = Quaternion.LookRotation(-delZombi); break;
                        case Contra.Sacudir:
                            var cmd = new ComandoDeJugador { Empujar = true };
                            EstadosDeVictima.Filtrar(v, ref cmd);
                            break;
                    }
                    if (libre && mover != Vector3.zero)
                    {
                        float factor = EstadosDeVictima.Tiene(v, EstadoV.Lento) ? EstadosDeVictima.Magnitud(v, EstadoV.Lento) : 1f;
                        v.Arrastrar(mover * (SupervivienteZombi.Velocidad * factor * VzDt));
                    }
                });
                return VzVida - v.Salud.Current + segundos * 4f;
            }
            finally { VzLimpiar(basura); SP.Vfx.Vfx.Apagado = apagado; }
        }

        [Coherencia("VIDA-ZOM-CONTRA")]
        static List<string> VzContras()
        {
            var mal = new List<string>();
            var informe = new StringBuilder("id\tcontra\tsin\tcon\tbaja_pct\n");
            foreach (var f in VzFichas)
            {
                float sin, con;
                try { sin = VzRecibido(f, false); con = VzRecibido(f, true); }
                catch (Exception e) { mal.Add($"{f.Id}: excepcion {e.Message}"); Debug.LogException(e); continue; }
                float baja = sin <= 0f ? 0f : 1f - con / sin;
                informe.AppendLine($"{f.Id}\t{f.Contra}\t{sin:0}\t{con:0}\t{baja * 100f:0}");
                if (baja < 0.25f) mal.Add($"{f.Id}: el contra {f.Contra} baja {baja * 100f:0}% (sin {sin:0}, con {con:0})");
            }
            Directory.CreateDirectory(VzDocs); File.WriteAllText(VzDocs + "contras.tsv", informe.ToString());
            return mal;
        }
    }
}
