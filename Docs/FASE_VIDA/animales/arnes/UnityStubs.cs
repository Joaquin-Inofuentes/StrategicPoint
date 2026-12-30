// UnityEngine SIMULADO para el arnes de fauna (evaluar.sh). No forma parte del juego: vive fuera de Assets.
// Solo matematica, jerarquia de Transform y mallas. Si una familia usa algo de UnityEngine que falta aca, agregalo (avisa al integrador).
using System; using System.Collections.Generic;
namespace UnityEngine {
 public struct Vector2 { public float x,y; public Vector2(float x,float y){this.x=x;this.y=y;} public static Vector2 operator+(Vector2 a,Vector2 b)=>new Vector2(a.x+b.x,a.y+b.y); public static Vector2 operator-(Vector2 a,Vector2 b)=>new Vector2(a.x-b.x,a.y-b.y); public static Vector2 operator*(Vector2 a,float k)=>new Vector2(a.x*k,a.y*k); public static Vector2 operator*(float k,Vector2 a)=>a*k; public static Vector2 operator/(Vector2 a,float k)=>new Vector2(a.x/k,a.y/k);
  public static Vector2 zero=>new Vector2(0,0); public static Vector2 one=>new Vector2(1,1); public static Vector2 up=>new Vector2(0,1); public static Vector2 right=>new Vector2(1,0); public float magnitude=>MathF.Sqrt(x*x+y*y); public float sqrMagnitude=>x*x+y*y; public Vector2 normalized{get{var m=magnitude;return m>1e-6f?this/m:zero;}} }
 public struct Vector3 { public float x,y,z; public Vector3(float x,float y,float z=0){this.x=x;this.y=y;this.z=z;}
  public static Vector3 zero=>new Vector3(0,0,0); public static Vector3 one=>new Vector3(1,1,1); public static Vector3 up=>new Vector3(0,1,0); public static Vector3 down=>new Vector3(0,-1,0); public static Vector3 right=>new Vector3(1,0,0); public static Vector3 left=>new Vector3(-1,0,0); public static Vector3 forward=>new Vector3(0,0,1); public static Vector3 back=>new Vector3(0,0,-1);
  public static Vector3 operator+(Vector3 a,Vector3 b)=>new Vector3(a.x+b.x,a.y+b.y,a.z+b.z); public static Vector3 operator-(Vector3 a,Vector3 b)=>new Vector3(a.x-b.x,a.y-b.y,a.z-b.z); public static Vector3 operator-(Vector3 a)=>new Vector3(-a.x,-a.y,-a.z);
  public static Vector3 operator*(Vector3 a,float k)=>new Vector3(a.x*k,a.y*k,a.z*k); public static Vector3 operator*(float k,Vector3 a)=>a*k; public static Vector3 operator/(Vector3 a,float k)=>a*(1/k);
  public static bool operator==(Vector3 a,Vector3 b)=>(a-b).sqrMagnitude<1e-10f; public static bool operator!=(Vector3 a,Vector3 b)=>!(a==b);
  public override bool Equals(object o)=>o is Vector3 v&&v==this; public override int GetHashCode()=>0;
  public float sqrMagnitude=>x*x+y*y+z*z; public float magnitude=>MathF.Sqrt(sqrMagnitude); public Vector3 normalized{get{var m=magnitude;return m>1e-6f?this*(1/m):zero;}} public void Normalize(){this=normalized;}
  public static float Dot(Vector3 a,Vector3 b)=>a.x*b.x+a.y*b.y+a.z*b.z; public static Vector3 Cross(Vector3 a,Vector3 b)=>new Vector3(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x);
  public static Vector3 Scale(Vector3 a,Vector3 b)=>new Vector3(a.x*b.x,a.y*b.y,a.z*b.z); public static Vector3 Min(Vector3 a,Vector3 b)=>new Vector3(MathF.Min(a.x,b.x),MathF.Min(a.y,b.y),MathF.Min(a.z,b.z)); public static Vector3 Max(Vector3 a,Vector3 b)=>new Vector3(MathF.Max(a.x,b.x),MathF.Max(a.y,b.y),MathF.Max(a.z,b.z));
  public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>a+(b-a)*Mathf.Clamp01(t); public static Vector3 LerpUnclamped(Vector3 a,Vector3 b,float t)=>a+(b-a)*t;
  public static Vector3 negativeInfinity=>new Vector3(float.NegativeInfinity,float.NegativeInfinity,float.NegativeInfinity); public static Vector3 positiveInfinity=>new Vector3(float.PositiveInfinity,float.PositiveInfinity,float.PositiveInfinity);
  public static float Distance(Vector3 a,Vector3 b)=>(a-b).magnitude; public static float Angle(Vector3 a,Vector3 b){float d=MathF.Sqrt(a.sqrMagnitude*b.sqrMagnitude);return d<1e-15f?0:MathF.Acos(Mathf.Clamp(Dot(a,b)/d,-1,1))*Mathf.Rad2Deg;}
  public static float SignedAngle(Vector3 a,Vector3 b,Vector3 eje)=>Angle(a,b)*(Dot(eje,Cross(a,b))>=0?1:-1);
  public static Vector3 Project(Vector3 v,Vector3 n){var m=n.sqrMagnitude;return m<1e-12f?zero:n*(Dot(v,n)/m);} public static Vector3 ProjectOnPlane(Vector3 v,Vector3 n)=>v-Project(v,n);
  public static Vector3 Reflect(Vector3 d,Vector3 n)=>d-n*(2*Dot(n,d)); public static Vector3 ClampMagnitude(Vector3 v,float m)=>v.magnitude>m?v.normalized*m:v;
  public static Vector3 MoveTowards(Vector3 a,Vector3 b,float d){var v=b-a;var m=v.magnitude;return m<=d||m<1e-9f?b:a+v*(d/m);}
  public static Vector3 RotateTowards(Vector3 a,Vector3 b,float rad,float mag){var g=Angle(a,b)*Mathf.Deg2Rad;return g<1e-6f?b:Slerp(a,b,Mathf.Clamp01(rad/g));}
  public float this[int i]{get=>i==0?x:i==1?y:z; set{if(i==0)x=value;else if(i==1)y=value;else z=value;}}
  public static Vector3 Slerp(Vector3 a,Vector3 b,float t){t=Mathf.Clamp01(t);var na=a.normalized;var nb=b.normalized;float d=Mathf.Clamp(Dot(na,nb),-1,1);float th=MathF.Acos(d)*t;var r=(nb-na*d).normalized;return (na*MathF.Cos(th)+r*MathF.Sin(th))*Mathf.Lerp(a.magnitude,b.magnitude,t);}
 }
 public struct Quaternion { public float x,y,z,w; public Quaternion(float x,float y,float z,float w){this.x=x;this.y=y;this.z=z;this.w=w;} public static Quaternion identity=>new Quaternion(0,0,0,1);
  public static Quaternion operator*(Quaternion a,Quaternion b)=>new Quaternion(a.w*b.x+a.x*b.w+a.y*b.z-a.z*b.y, a.w*b.y+a.y*b.w+a.z*b.x-a.x*b.z, a.w*b.z+a.z*b.w+a.x*b.y-a.y*b.x, a.w*b.w-a.x*b.x-a.y*b.y-a.z*b.z);
  public static Vector3 operator*(Quaternion q,Vector3 v){var u=new Vector3(q.x,q.y,q.z);var t=Vector3.Cross(u,v)*2f;return v+t*q.w+Vector3.Cross(u,t);}
  public static Quaternion AngleAxis(float deg,Vector3 ax){ax=ax.normalized;float h=deg*Mathf.Deg2Rad*0.5f;var s=MathF.Sin(h);return new Quaternion(ax.x*s,ax.y*s,ax.z*s,MathF.Cos(h));}
  public static Quaternion Euler(float x,float y,float z)=>AngleAxis(y,Vector3.up)*AngleAxis(x,Vector3.right)*AngleAxis(z,Vector3.forward);
  public static Quaternion Euler(Vector3 e)=>Euler(e.x,e.y,e.z);
  public static Quaternion Slerp(Quaternion a,Quaternion b,float t)=>SlerpUnclamped(a,b,Mathf.Clamp01(t));
  public static Quaternion SlerpUnclamped(Quaternion a,Quaternion b,float t){float d=a.x*b.x+a.y*b.y+a.z*b.z+a.w*b.w;if(d<0){b=new Quaternion(-b.x,-b.y,-b.z,-b.w);d=-d;}float k0=1-t,k1=t;if(d<0.9995f){float th=MathF.Acos(d),sn=MathF.Sin(th);k0=MathF.Sin((1-t)*th)/sn;k1=MathF.Sin(t*th)/sn;}return Norm(new Quaternion(a.x*k0+b.x*k1,a.y*k0+b.y*k1,a.z*k0+b.z*k1,a.w*k0+b.w*k1));}
  public static Quaternion Lerp(Quaternion a,Quaternion b,float t){t=Mathf.Clamp01(t);if(a.x*b.x+a.y*b.y+a.z*b.z+a.w*b.w<0)b=new Quaternion(-b.x,-b.y,-b.z,-b.w);return Norm(new Quaternion(a.x+(b.x-a.x)*t,a.y+(b.y-a.y)*t,a.z+(b.z-a.z)*t,a.w+(b.w-a.w)*t));}
  public static Quaternion RotateTowards(Quaternion a,Quaternion b,float g){float n=Angle(a,b);return n==0?b:SlerpUnclamped(a,b,MathF.Min(1,g/n));}
  public static float Dot(Quaternion a,Quaternion b)=>a.x*b.x+a.y*b.y+a.z*b.z+a.w*b.w;
  public static Quaternion LookRotation(Vector3 f)=>LookRotation(f,Vector3.up);
  public Quaternion normalized=>Norm(this);
  public Vector3 eulerAngles{get{var f=this*Vector3.forward;var u=this*Vector3.up;var r=this*Vector3.right;float x=MathF.Asin(Mathf.Clamp(-f.y,-1,1)),y,z;if(MathF.Abs(f.y)<0.99999f){y=MathF.Atan2(f.x,f.z);z=MathF.Atan2(r.y,u.y);}else{y=MathF.Atan2(-r.z,r.x);z=0;}return new Vector3(Mathf.Repeat(x*Mathf.Rad2Deg,360),Mathf.Repeat(y*Mathf.Rad2Deg,360),Mathf.Repeat(z*Mathf.Rad2Deg,360));}}
  public static Quaternion Inverse(Quaternion q)=>new Quaternion(-q.x,-q.y,-q.z,q.w);
  public static float Angle(Quaternion a,Quaternion b){float d=MathF.Min(MathF.Abs(a.x*b.x+a.y*b.y+a.z*b.z+a.w*b.w),1f);return d>0.999999f?0:MathF.Acos(d)*2f*Mathf.Rad2Deg;}
  public static Quaternion FromToRotation(Vector3 a,Vector3 b){a=a.normalized;b=b.normalized;var d=Vector3.Dot(a,b);if(d<-0.99999f){var o=Vector3.Cross(Vector3.right,a);if(o.sqrMagnitude<1e-6f)o=Vector3.Cross(Vector3.up,a);return AngleAxis(180,o);}var c=Vector3.Cross(a,b);return Norm(new Quaternion(c.x,c.y,c.z,1+d));}
  static Quaternion Norm(Quaternion q){var m=MathF.Sqrt(q.x*q.x+q.y*q.y+q.z*q.z+q.w*q.w);return new Quaternion(q.x/m,q.y/m,q.z/m,q.w/m);}
  public static Quaternion LookRotation(Vector3 f,Vector3 up){var z=f.normalized;var x=Vector3.Cross(up,z).normalized;var y=Vector3.Cross(z,x);
   float m00=x.x,m01=y.x,m02=z.x,m10=x.y,m11=y.y,m12=z.y,m20=x.z,m21=y.z,m22=z.z;float tr=m00+m11+m22;Quaternion q;
   if(tr>0){var s=MathF.Sqrt(tr+1)*2;q=new Quaternion((m21-m12)/s,(m02-m20)/s,(m10-m01)/s,s/4);}
   else if(m00>m11&&m00>m22){var s=MathF.Sqrt(1+m00-m11-m22)*2;q=new Quaternion(s/4,(m01+m10)/s,(m02+m20)/s,(m21-m12)/s);}
   else if(m11>m22){var s=MathF.Sqrt(1+m11-m00-m22)*2;q=new Quaternion((m01+m10)/s,s/4,(m12+m21)/s,(m02-m20)/s);}
   else{var s=MathF.Sqrt(1+m22-m00-m11)*2;q=new Quaternion((m02+m20)/s,(m12+m21)/s,s/4,(m10-m01)/s);}return Norm(q);}
 }
 public struct Matrix4x4 { public float[] m; public static Matrix4x4 identity=>TRS(Vector3.zero,Quaternion.identity,Vector3.one);
  public static Matrix4x4 TRS(Vector3 p,Quaternion q,Vector3 s){var cx=q*new Vector3(s.x,0,0);var cy=q*new Vector3(0,s.y,0);var cz=q*new Vector3(0,0,s.z);return new Matrix4x4{m=new float[]{cx.x,cy.x,cz.x,p.x, cx.y,cy.y,cz.y,p.y, cx.z,cy.z,cz.z,p.z, 0,0,0,1}};}
  public static Matrix4x4 operator*(Matrix4x4 a,Matrix4x4 b){var r=new float[16];for(int i=0;i<4;i++)for(int j=0;j<4;j++){float s=0;for(int k=0;k<4;k++)s+=a.m[i*4+k]*b.m[k*4+j];r[i*4+j]=s;}return new Matrix4x4{m=r};}
  public Vector3 MultiplyPoint3x4(Vector3 p)=>new Vector3(m[0]*p.x+m[1]*p.y+m[2]*p.z+m[3], m[4]*p.x+m[5]*p.y+m[6]*p.z+m[7], m[8]*p.x+m[9]*p.y+m[10]*p.z+m[11]); }
 public static class Mathf { public const float PI=MathF.PI, Deg2Rad=PI/180f, Rad2Deg=180f/PI;
  public static float Sin(float a)=>MathF.Sin(a); public static float Cos(float a)=>MathF.Cos(a); public static float Tan(float a)=>MathF.Tan(a); public static float Acos(float a)=>MathF.Acos(a); public static float Asin(float a)=>MathF.Asin(a); public static float Atan2(float a,float b)=>MathF.Atan2(a,b); public static float Sqrt(float a)=>MathF.Sqrt(a); public static float Exp(float a)=>MathF.Exp(a); public static float Abs(float a)=>MathF.Abs(a); public static float Pow(float a,float b)=>MathF.Pow(a,b); public static float Floor(float a)=>MathF.Floor(a); public static int RoundToInt(float a)=>(int)MathF.Round(a);
  public static float Max(float a,float b)=>a>b?a:b; public static int Max(int a,int b)=>a>b?a:b; public static float Max(float a,float b,float c)=>Max(a,Max(b,c)); public static float Min(float a,float b)=>a<b?a:b; public static int Min(int a,int b)=>a<b?a:b; public static float Min(float a,float b,float c)=>Min(a,Min(b,c));
  public static float Clamp(float v,float a,float b)=>v<a?a:v>b?b:v; public static int Clamp(int v,int a,int b)=>v<a?a:v>b?b:v; public static float Clamp01(float v)=>Clamp(v,0,1);
  public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp01(t); public static float SmoothStep(float a,float b,float t){t=Clamp01(t);t=-2*t*t*t+3*t*t;return b*t+a*(1-t);}
  public static float Repeat(float t,float l)=>Clamp(t-MathF.Floor(t/l)*l,0,l); public static int FloorToInt(float a)=>(int)MathF.Floor(a); public static int CeilToInt(float a)=>(int)MathF.Ceiling(a); public static float Ceil(float a)=>MathF.Ceiling(a); public static float Round(float a)=>MathF.Round(a);
  public static float Atan(float a)=>MathF.Atan(a); public static float Log(float a)=>MathF.Log(a); public static float Log(float a,float b)=>MathF.Log(a,b); public static float Log10(float a)=>MathF.Log10(a);
  public static float Sign(float a)=>a>=0?1:-1; public const float Infinity=float.PositiveInfinity, NegativeInfinity=float.NegativeInfinity, Epsilon=float.Epsilon;
  public static int Abs(int a)=>a<0?-a:a; public static float Max(params float[] v){float m=v[0];foreach(var x in v)m=Max(m,x);return m;} public static float Min(params float[] v){float m=v[0];foreach(var x in v)m=Min(m,x);return m;}
  public static float LerpUnclamped(float a,float b,float t)=>a+(b-a)*t; public static float InverseLerp(float a,float b,float v)=>a==b?0:Clamp01((v-a)/(b-a));
  public static float PingPong(float t,float l){t=Repeat(t,l*2);return l-Abs(t-l);} public static float DeltaAngle(float a,float b){float d=Repeat(b-a,360);return d>180?d-360:d;}
  public static float LerpAngle(float a,float b,float t)=>a+DeltaAngle(a,b)*Clamp01(t); public static float MoveTowards(float a,float b,float d)=>Abs(b-a)<=d?b:a+Sign(b-a)*d;
  public static float MoveTowardsAngle(float a,float b,float d){var x=DeltaAngle(a,b);return -d<x&&x<d?b:MoveTowards(a,a+x,d);}
  public static bool Approximately(float a,float b)=>Abs(b-a)<Max(1e-6f*Max(Abs(a),Abs(b)),1e-44f); }
 public struct Color { public float r,g,b,a; public Color(float r,float g,float b,float a=1){this.r=r;this.g=g;this.b=b;this.a=a;} public static Color magenta=>new Color(1,0,1); public static Color white=>new Color(1,1,1); public static Color black=>new Color(0,0,0); public static implicit operator Color(Color32 c)=>new Color(c.r/255f,c.g/255f,c.b/255f,c.a/255f); }
 public struct Color32 { public byte r,g,b,a; public Color32(byte r,byte g,byte b,byte a){this.r=r;this.g=g;this.b=b;this.a=a;} }
 public class Object { public string name; public static void Destroy(Object o){} public static void DestroyImmediate(Object o){} }
 public class Shader : Object { public bool isSupported=true; }
 public class Material : Object { public Shader shader=new Shader(); }
 public struct CombineInstance { public Mesh mesh; public Matrix4x4 transform; }
 public class Mesh : Object { public List<Vector3> v=new List<Vector3>(); public List<List<int>> subs=new List<List<int>>{new List<int>()}; public Bounds bounds;
  public void SetVertices(List<Vector3> l){v=new List<Vector3>(l);} public void SetTriangles(List<int> t,int s){subs=new List<List<int>>{new List<int>(t)};}
  public void RecalculateNormals(){} public void RecalculateBounds(){if(v.Count==0)return;var a=v[0];var b=v[0];foreach(var p in v){a=Vector3.Min(a,p);b=Vector3.Max(b,p);}bounds.SetMinMax(a,b);}
  public void CombineMeshes(CombineInstance[] c,bool merge,bool usem){v=new List<Vector3>();var all=new List<List<int>>();var one=new List<int>();foreach(var ci in c){int o=v.Count;foreach(var p in ci.mesh.v)v.Add(usem?ci.transform.MultiplyPoint3x4(p):p);var t=new List<int>();foreach(var s in ci.mesh.subs)foreach(var i in s){t.Add(i+o);one.Add(i+o);}all.Add(t);}subs=merge?new List<List<int>>{one}:all;RecalculateBounds();}
  public int subMeshCount=>subs.Count; public uint GetIndexCount(int i)=>(uint)subs[i].Count; public Vector3[] vertices=>v.ToArray(); public int[] triangles{get{var l=new List<int>();foreach(var s in subs)l.AddRange(s);return l.ToArray();}} public Vector3[] normals=>new Vector3[0]; }
 public struct Bounds { public Vector3 center,extents; public void SetMinMax(Vector3 a,Vector3 b){center=(a+b)*0.5f;extents=(b-a)*0.5f;} public Vector3 min=>center-extents; public Vector3 max=>center+extents; public Vector3 size=>extents*2; }
 public class Component : Object { public GameObject gameObject; public Transform transform=>gameObject.transform; public T GetComponent<T>() where T:Component => gameObject.GetComponent<T>(); }
 public class MeshFilter : Component { public Mesh sharedMesh; }
 public class Renderer : Component { public Material[] sharedMaterials; public UnityEngine.Rendering.LightProbeUsage lightProbeUsage; }
 public class MeshRenderer : Renderer {}
 public class Collider : Component {}
 public class GameObject : Object { public Transform transform; List<Component> cs=new List<Component>();
  public GameObject(string n){name=n;transform=new Transform{gameObject=this};}
  public T AddComponent<T>() where T:Component,new(){var c=new T{gameObject=this};cs.Add(c);return c;} public T GetComponent<T>() where T:Component {foreach(var c in cs)if(c is T t)return t;return null;} public T[] GetComponentsInChildren<T>() where T:Component => new T[0]; }
 public class Transform : Component { public Transform parent; List<Transform> kids=new List<Transform>(); public Vector3 localPosition; Quaternion giro=Quaternion.identity; public Quaternion localRotation{get=>giro;set=>giro=value.normalized;}   // como Unity, se guarda normalizado
  public Vector3 localScale=Vector3.one;
  public new string name=>gameObject.name; public int childCount=>kids.Count; public Transform GetChild(int i)=>kids[i];
  public void SetParent(Transform p,bool w=true){if(parent!=null)parent.kids.Remove(this);parent=p;if(p!=null)p.kids.Add(this);}
  public Transform Find(string n){foreach(var k in kids)if(k.name==n)return k;return null;}
  public Quaternion rotation{get=>parent==null?localRotation:parent.rotation*localRotation; set=>localRotation=parent==null?value:Quaternion.Inverse(parent.rotation)*value;}
  public Vector3 position{get=>parent==null?localPosition:parent.TransformPoint(localPosition); set=>localPosition=parent==null?value:parent.InverseTransformPoint(value);}
  public Vector3 lossyScale=>parent==null?localScale:Vector3.Scale(parent.lossyScale,localScale);
  public Vector3 eulerAngles{get=>rotation.eulerAngles; set=>rotation=Quaternion.Euler(value);} public Vector3 localEulerAngles{get=>localRotation.eulerAngles; set=>localRotation=Quaternion.Euler(value);}
  public Vector3 forward=>rotation*Vector3.forward; public Vector3 up=>rotation*Vector3.up; public Vector3 right=>rotation*Vector3.right;
  public Vector3 TransformDirection(Vector3 v)=>rotation*v; public Vector3 InverseTransformDirection(Vector3 v)=>Quaternion.Inverse(rotation)*v;
  public Vector3 TransformPoint(Vector3 p){var q=localPosition+localRotation*Vector3.Scale(localScale,p);return parent==null?q:parent.TransformPoint(q);}
  public Vector3 InverseTransformPoint(Vector3 p){if(parent!=null)p=parent.InverseTransformPoint(p);var q=Quaternion.Inverse(localRotation)*(p-localPosition);return new Vector3(q.x/localScale.x,q.y/localScale.y,q.z/localScale.z);}
  public Matrix4x4 localToWorldMatrix{get{var m=Matrix4x4.TRS(localPosition,localRotation,localScale);return parent==null?m:parent.localToWorldMatrix*m;}}
  public Matrix4x4 worldToLocalMatrix{get{var o=InverseTransformPoint(Vector3.zero);var x=InverseTransformPoint(Vector3.right)-o;var y=InverseTransformPoint(Vector3.up)-o;var z=InverseTransformPoint(Vector3.forward)-o;
   return new Matrix4x4{m=new float[]{x.x,y.x,z.x,o.x, x.y,y.y,z.y,o.y, x.z,y.z,z.z,o.z, 0,0,0,1}};}} }
 public static class Application { public static bool isPlaying=>false; }
 public static class Debug { public static void Log(object o){} }
 public enum RuntimeInitializeLoadType { SubsystemRegistration }
 public class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t){} }
}
namespace UnityEngine.Rendering { public enum LightProbeUsage { Off, BlendProbes } }
namespace UnityEditor { class X{} }
namespace SP.Presentation { public static class LuzLegible { public static bool SinSondas=>false; } }
namespace SP.Enemigos {
 using UnityEngine;
 public static class KitDeEnemigo { public static Transform Nodo(Transform p,string n,Vector3 pos,Vector3? e=null){var g=new GameObject(n);g.transform.SetParent(p,false);g.transform.localPosition=pos;if(e.HasValue)g.transform.localRotation=Quaternion.Euler(e.Value);return g.transform;}
  static Dictionary<string,Material> m=new Dictionary<string,Material>(); public static Material Material(string k,Color c,float s=0.3f,float metal=0f,Color? emision=null){if(!m.TryGetValue(k,out var v))m[k]=v=new Material{name=k.Substring(6)};return v;} }
}
namespace SP.EditorTools { }
namespace SP.Vida.Fauna { public class FabricaAnimales { public static void Recargar(){} public static CatalogoAnimales Cargar()=>null; } }
