using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
namespace TheEmpire {
public static class RunFile {
 static string Hash(string s){using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(Encoding.UTF8.GetBytes(s)));}
 public static void Put(string p,string s,bool backup){
  Directory.CreateDirectory(Path.GetDirectoryName(p));
  File.WriteAllText(p+".tmp",Hash(s)+"\n"+s);
  if(File.Exists(p))File.Replace(p+".tmp",p,backup?p+".bak":null);
  else File.Move(p+".tmp",p);
 }
 public static string Read(string p){
  string t=File.ReadAllText(p);int n=t.IndexOf('\n');
  if(n<0||Hash(t.Substring(n+1))!=t.Substring(0,n))throw new InvalidDataException();
  return t.Substring(n+1);
 }
}
}
