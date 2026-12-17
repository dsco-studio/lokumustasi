// Unity disinda calistirmak icin kucuk yerine gecenler + komut satiri
using System; using System.Reflection; using System.Collections.Generic;
namespace UnityEngine {
 public static class Mathf { public static int Max(int a,int b)=>a>b?a:b; public static int Min(int a,int b)=>a<b?a:b; public static float Max(float a,float b)=>a>b?a:b; public static float Min(float a,float b)=>a<b?a:b;
  public static int Abs(int a)=>Math.Abs(a); public static float Abs(float a)=>Math.Abs(a); public static int Clamp(int v,int a,int b)=>v<a?a:v>b?b:v; public static float Clamp(float v,float a,float b)=>v<a?a:v>b?b:v; public static float Clamp01(float v)=>Clamp(v,0f,1f);
  public static int RoundToInt(float f)=>(int)Math.Round(f); public static int CeilToInt(float f)=>(int)Math.Ceiling(f); public static int FloorToInt(float f)=>(int)Math.Floor(f); }
 public struct Vector2Int : IEquatable<Vector2Int> { public int x,y; public Vector2Int(int a,int b){x=a;y=b;} public bool Equals(Vector2Int o)=>x==o.x&&y==o.y; public override bool Equals(object o)=>o is Vector2Int v&&Equals(v); public override int GetHashCode()=>x*397^y; public static bool operator==(Vector2Int a,Vector2Int b)=>a.Equals(b); public static bool operator!=(Vector2Int a,Vector2Int b)=>!a.Equals(b); public static Vector2Int operator+(Vector2Int a,Vector2Int b)=>new Vector2Int(a.x+b.x,a.y+b.y); public static Vector2Int operator-(Vector2Int a,Vector2Int b)=>new Vector2Int(a.x-b.x,a.y-b.y); public override string ToString()=>$"({x}, {y})"; }
 public static class Debug { public static void Log(object o)=>Console.WriteLine(o); }
}
namespace UnityEditor { public class InitializeOnLoadAttribute:Attribute{} public class MenuItem:Attribute{ public MenuItem(string s){} } public static class EditorApplication { public static Action update; public static bool isPlayingOrWillChangePlaymode,isCompiling; public static double timeSinceStartup; } }
static class P { static void Main(string[] a){ var t=typeof(LUBot); var f=BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public; int x=int.Parse(a[0]),y=int.Parse(a[1]),g=int.Parse(a[2]); t.GetMethod("Begin",f).Invoke(null,new object[]{x,y,g}); var run=t.GetMethod("RunLevel",f); var rows=(List<string>)t.GetField("rows",f).GetValue(null);
 for(int i=x;i<=y;i++){ run.Invoke(null,new object[]{i}); Console.WriteLine(rows[rows.Count-1]); } t.GetMethod("Finish",f).Invoke(null,null); } }
