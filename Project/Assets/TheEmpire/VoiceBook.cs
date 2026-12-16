using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace TheEmpire {
public sealed class VoiceBook {
 readonly string[][][] forms=new string[4][][];
 static readonly Regex Token=new Regex(@"\{([01]):([^{}|~]+)~([^{}|~]+)\}");
 public int Count=>forms[0].Length;
 public static int Cast(bool speaker,bool listener)=>(speaker?1:0)+(listener?2:0);
 public string Text(int cast,int scene,int side)=>forms[cast][scene][side];
 public VoiceBook(string data){
  var rows=Array.FindAll(data.Replace("\r","").Split('\n'),l=>l.Contains("|"));
  for(int c=0;c<4;c++){
   forms[c]=new string[rows.Length][];
   for(int i=0;i<rows.Length;i++){
    string line=Token.Replace(rows[i],match=>{
     int bit=match.Groups[1].Value=="0"?1:2;
     return match.Groups[(c&bit)==0?2:3].Value;
    });
    string[] pair=line.Split('|');
    if(pair.Length!=2||pair[0].Trim()==""||pair[1].Trim()==""||line.Contains("{")||line.Contains("}"))
     throw new FormatException("Voices "+i);
    forms[c][i]=pair;
   }
  }
 }
 public bool Select(int cast,int start,bool dark,bool camp,bool close,bool grieving,List<string> recent,out string a,out string b){
  a=b="";
  for(int q=0;q<Count;q++){
   int idx=(start+q)%Count,section=idx/30;
   if(section==5&&!dark||section==6&&!camp||section==7&&!close||section==9&&grieving)continue;
   bool skip=false;
   for(int k=0;k<4;k++){
    if(recent.Contains(Text(k,idx,0))||recent.Contains(Text(k,idx,1))){skip=true;break;}
   }
   if(skip)continue;
   a=Text(cast,idx,0);b=Text(cast,idx,1);return true;
  }
  return false;
 }
}
}
