// Mide el MOBA fuera de Unity (equilibrio, duracion, heroes). Uso: Tools/Moba/arnes.sh [partidas]
// .NET y Mono dan partidas distintas con la misma semilla: comparar proporciones, no partidas sueltas.
using System; using System.Linq; using System.Collections.Generic; using System.Threading.Tasks; using SP.Moba;
static class P {
  // Copia de JuegoMoba.Equipos (ese archivo depende de la escena y no se compila aca): mantener igual.
  static (int[],int[]) Equipos(int semilla,int elegido){ var az=new Random(semilla); int[] Mez(){var l=Enumerable.Range(0,DatosMoba.Heroes.Length).ToArray(); for(int i=l.Length-1;i>0;i--){int j=az.Next(i+1);(l[i],l[j])=(l[j],l[i]);} return l;}
    var m=new List<int>(Mez()); m.Remove(elegido); m.Insert(0,elegido); var a=m.GetRange(0,DatosMoba.PorEquipo); var r=Mez().Where(x=>!a.Contains(x)).Take(DatosMoba.PorEquipo); return (a.ToArray(), r.ToArray()); }
  static SimMoba Jugar(int sem,int[] a,int[] c,Dificultad da,Dificultad dc){ var s=new SimMoba(sem,a,c,da,dc){GuardarEventos=false}; while(!s.Ganador.HasValue&&s.Tiempo<2700) s.Paso(0.1f); return s; }
  static SimMoba[] Lote(int n, Func<int,SimMoba> f){ var r=new SimMoba[n]; Parallel.For(0,n,i=>r[i]=f(i+1)); return r; }
  static void Ver(string nom, SimMoba[] r){ Console.WriteLine($"{nom}: Aurora {r.Count(s=>s.Ganador==Bando.Aurora)} / Ceniza {r.Count(s=>s.Ganador==Bando.Ceniza)} / sin {r.Count(s=>s.Ganador==null)}  dur {r.Average(s=>s.Tiempo)/60:0.0} [{r.Min(s=>s.Tiempo)/60:0.0}-{r.Max(s=>s.Tiempo)/60:0.0}]"); }
  static void Main(string[] args){
    MapaMoba.Camino(MapaMoba.Bases[0], MapaMoba.Muelles[0]);
    int n=args.Length>0?int.Parse(args[0]):30; var N=Dificultad.Normal;
    (int[],int[]) E(int i)=>Equipos(i,i%8);
    Ver("iguales NN        ", Lote(n,i=>Jugar(i,E(i).Item1,E(i).Item1,N,N)));
    var d=Lote(n,i=>Jugar(i,E(i).Item1,E(i).Item2,N,N)); Ver("distintos NN      ", d);
    var x=Lote(n,i=>Jugar(i,E(i).Item2,E(i).Item1,N,N)); Ver("distintos cambiados", x);
    Console.WriteLine($"  el equipo 1 gana de ambos lados: {Enumerable.Range(0,n).Count(i=>d[i].Ganador==Bando.Aurora&&x[i].Ganador==Bando.Ceniza)}, el equipo 2: {Enumerable.Range(0,n).Count(i=>d[i].Ganador==Bando.Ceniza&&x[i].Ganador==Bando.Aurora)}, gana siempre Aurora: {Enumerable.Range(0,n).Count(i=>d[i].Ganador==Bando.Aurora&&x[i].Ganador==Bando.Aurora)}, siempre Ceniza: {Enumerable.Range(0,n).Count(i=>d[i].Ganador==Bando.Ceniza&&x[i].Ganador==Bando.Ceniza)}");
    Ver("Dif(A) vs Nor     ", Lote(n,i=>Jugar(i,E(i).Item1,E(i).Item2,Dificultad.Dificil,N)));
    Ver("Nor vs Dif(C)     ", Lote(n,i=>Jugar(i,E(i).Item1,E(i).Item2,N,Dificultad.Dificil)));
    Ver("Nor vs Fac(C)     ", Lote(n,i=>Jugar(i,E(i).Item1,E(i).Item2,N,Dificultad.Facil)));
    { var dur=d.Concat(x).Select(s=>s.Tiempo/60f).OrderBy(v=>v).ToArray(); Console.WriteLine($"  duracion: mediana {dur[dur.Length/2]:0.0}, p10 {dur[dur.Length/10]:0.0}, p90 {dur[dur.Length*9/10]:0.0}, de 15 a 20: {100.0*dur.Count(v=>v>=15&&v<=20)/dur.Length:0}%"); }
    Console.WriteLine($"  >30 min: {100.0*d.Concat(x).Count(s=>s.Tiempo>1800)/(2*n):0}%  <8 min: {100.0*d.Concat(x).Count(s=>s.Tiempo<480)/(2*n):0}%  convoyes {d.Average(s=>s.Convoyes[0]+s.Convoyes[1]):0.0} arrollados {d.Average(s=>s.Arrollados):0.0} bajas {d.Average(s=>s.Bajas[0]+s.Bajas[1]):0.0} nivel {d.Average(s=>s.Heroes.Average(h=>h.NivelDeHeroe)):0.0}");
    // por heroe y por puesto
    var g=new double[8]; var t=new int[8]; var dan=new double[8]; var mu=new double[8]; var ba=new double[8];
    var pw=new int[8,3]; var pt=new int[8,3];
    foreach(var s in d.Concat(x)) foreach(var h in s.Heroes){ t[h.Indice]++; if(s.Ganador==h.Bando) g[h.Indice]++; dan[h.Indice]+=h.DanoAHeroes; mu[h.Indice]+=h.Muertes; ba[h.Indice]+=h.Bajas; int p=h.Bot.Puesto; pt[h.Indice,p]++; if(s.Ganador==h.Bando) pw[h.Indice,p]++; }
    for(int i=0;i<8;i++) Console.WriteLine($"  {DatosMoba.Heroes[i].Nombre,-8} gana {100*g[i]/t[i]:0}% ({t[i]})  bajas {ba[i]/t[i]:0.0} muertes {mu[i]/t[i]:0.0} dano {dan[i]/t[i]:0}  por puesto: "+string.Join(" ",Enumerable.Range(0,3).Select(p=>pt[i,p]==0?"-":$"{100*pw[i,p]/pt[i,p]}")));
  }
}
