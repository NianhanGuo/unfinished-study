using System;
using System.Collections.Generic;
using UnityEngine;

// Transparent, image-authored hand-painted glyphs. Live counters and controls use
// the same bitmap atlas as headings; no operating-system font is drawn.
public static class StudyLettering {
 [Serializable]class AtlasData {public int width,height;public Glyph[] glyphs;}
 [Serializable]class Glyph {public string character;public int x,y,width,height,baseline;public Rect uv;}
 static Texture2D atlas;static AtlasData data;static readonly Dictionary<char,Glyph> glyphs=new Dictionary<char,Glyph>();
 public static bool Ready {get{Load();return atlas&&glyphs.Count==42;}}
 public static readonly Color MenuInk=new Color(.72f,.54f,.54f,1),PaperInk=new Color(.40f,.40f,.40f,1),MutedInk=new Color(.64f,.49f,.49f,1);
 static void Load(){if(atlas)return;atlas=Resources.Load<Texture2D>("UI/HandPaintedGlyphs");var metrics=Resources.Load<TextAsset>("UI/HandPaintedGlyphMetrics");if(!atlas||!metrics)return;data=JsonUtility.FromJson<AtlasData>(metrics.text);foreach(var g in data.glyphs){g.uv=new Rect(g.x/(float)data.width,1-(g.y+g.height)/(float)data.height,g.width/(float)data.width,g.height/(float)data.height);glyphs[g.character[0]]=g;}}
 static string Normalize(string text)=>text.ToUpperInvariant().Replace("↵","ENTER").Replace("—","-").Replace("·",":").Replace("’","'");
 static float Advance(char c,float size){if(c==' ')return size*.36f;if(c=='-'||c=='+'||c=='\'')return size*.35f;return glyphs.TryGetValue(c,out var g)?g.width*size/174f+size*.085f:size*.4f;}
 public static float MeasureWidth(string text,float size){Load();return Width(Normalize(text),size);}
 static float Width(string text,float size){float n=0;foreach(char c in text)n+=Advance(c,size);return n;}
 public static void Draw(Rect r,string text,float size,Color tint,bool wrap=false,bool centerY=false){
  Load();if(!atlas||string.IsNullOrEmpty(text)||Event.current.type!=EventType.Repaint)return;
  text=Normalize(text);var lines=new List<string>();foreach(string paragraph in text.Split('\n')){
   if(!wrap){lines.Add(paragraph);continue;}string line="";foreach(string word in paragraph.Split(' ')){if(line.Length>0&&Width(line+" "+word,size)>r.width){lines.Add(line);line=word;}else line+=(line.Length>0?" ":"")+word;}lines.Add(line);
  }
  float longest=0;foreach(string line in lines)longest=Mathf.Max(longest,Width(line,size));if(longest>r.width)size*=r.width/longest;
  if(lines.Count*size*1.32f>r.height)size*=r.height/(lines.Count*size*1.32f);
  float y=r.y+(centerY?Mathf.Max(0,(r.height-lines.Count*size*1.32f)/2):0);var old=GUI.color;GUI.color=tint;
  foreach(string line in lines){float x=r.x;foreach(char c in line){
   if(glyphs.TryGetValue(c,out var g)){
    float h=g.height*size/174f;float top=y+(174-(g.baseline-g.y))*size/174f;
    GUI.DrawTextureWithTexCoords(new Rect(x,top,g.width*size/174f,h),atlas,g.uv,true);
   }else if(c=='-'||c=='+'||c=='\''){
    var dot=glyphs['.'];if(c=='\'')GUI.DrawTextureWithTexCoords(new Rect(x,y,size*.12f,size*.21f),atlas,dot.uv,true);
    else{GUI.DrawTextureWithTexCoords(new Rect(x,y+size*.52f,size*.28f,size*.075f),atlas,dot.uv,true);if(c=='+')GUI.DrawTextureWithTexCoords(new Rect(x+size*.105f,y+size*.41f,size*.075f,size*.28f),atlas,dot.uv,true);}
   }x+=Advance(c,size);
  }y+=size*1.32f;}GUI.color=old;
 }
}
