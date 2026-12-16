using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
namespace TheEmpire {
internal static class SurfaceImport {
 const string Hash="c1362270d90287277a0d41d4eec2c36eb6fed746eec1c96eed10d2989b4e408b";
 const string Target="Assets/TheEmpire/Resources/Surfaces.bytes";
 [InitializeOnLoadMethod] static void Init(){EditorApplication.delayCall+=Ensure;}
 public static void Ensure(){
  string root=Directory.GetParent(Application.dataPath).FullName;
  string path=Path.Combine(root,Target);
  if(File.Exists(path))return;
  string data=Path.Combine(root,"..","SurfaceData");
  var bytes=new byte[16777216];
  for(int i=0;i<16;i++){
   var part=File.ReadAllBytes(Path.Combine(data,"part"+i.ToString("D2")));
   if(part.Length!=1048576)throw new InvalidDataException("Surface part "+i);
   Buffer.BlockCopy(part,0,bytes,i*1048576,1048576);
  }
  using(var sha=SHA256.Create()){
   if(BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant()!=Hash)
    throw new InvalidDataException("Surface checksum failed");
  }
  var tmp=Path.Combine(root,"Library","Surfaces-"+Guid.NewGuid().ToString("N"));
  File.WriteAllBytes(tmp,bytes);
  File.Move(tmp,path);
  AssetDatabase.ImportAsset(Target,ImportAssetOptions.ForceSynchronousImport);
 }
}
}
