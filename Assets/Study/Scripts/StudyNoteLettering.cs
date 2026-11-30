using System;
using System.Collections.Generic;
using UnityEngine;

// A quieter generated ink alphabet for reading instructions on paper. The menu
// keeps its expressive painted alphabet; these strokes remain readable in prose.
public static class StudyNoteLettering {
 [Serializable] class Metrics {public int width,height,capHeight;public Glyph[] glyphs;}
 [Serializable] class Glyph {public string character;public int x,y,width,height,baseline;public Rect uv;}
 static Texture2D atlas;static Metrics metrics;static readonly Dictionary<char,Glyph> glyphs=new Dictionary<char,Glyph>();
 static void Load(){if(atlas)return;atlas=Resources.Load<Texture2D>("UI/NoteHandwriting");var data=Resources.Load<TextAsset>("UI/NoteHandwritingMetrics");if(!atlas||!data)return;metrics=JsonUtility.FromJson<Metrics>(data.text);foreach(var g in metrics.glyphs){g.uv=new Rect(g.x/(float)metrics.width,1-(g.y+g.height)/(float)metrics.height,g.width/(float)metrics.width,g.height/(float)metrics.height);glyphs[g.character[0]]=g;}}
 public static bool Ready{get{Load();return atlas&&glyphs.Count==42;}}
 static float Advance(char c,float size){if(c==' ')return size*.40f;return glyphs.TryGetValue(c,out var g)?g.width*size/metrics.capHeight+size*.12f:size*.4f;}
 static float Width(string s,float size){float width=0;foreach(char c in s)width+=Advance(c,size);return width;}
 public static void Draw(Rect r,string text,float size,bool wrap=true,float opacity=1){
  Load();if(!Ready||Event.current.type!=EventType.Repaint)return;text=text.ToUpperInvariant();var lines=new List<string>();
  foreach(string paragraph in text.Split('\n')){if(!wrap){lines.Add(paragraph);continue;}string line="";foreach(string word in paragraph.Split(' ')){if(line.Length>0&&Width(line+" "+word,size)>r.width){lines.Add(line);line=word;}else line+=(line.Length>0?" ":"")+word;}lines.Add(line);}
  float widest=0;foreach(string line in lines)widest=Mathf.Max(widest,Width(line,size));if(widest>r.width)size*=r.width/widest;
  if(lines.Count*size*1.4f>r.height)size*=r.height/(lines.Count*size*1.4f);
  var old=GUI.color;GUI.color=new Color(1,1,1,opacity);float y=r.y;
  foreach(string line in lines){float x=r.x;foreach(char c in line){if(glyphs.TryGetValue(c,out var g)){float scale=size/metrics.capHeight;GUI.DrawTextureWithTexCoords(new Rect(x,y+(metrics.capHeight-g.baseline+g.y)*scale,g.width*scale,g.height*scale),atlas,g.uv,true);}x+=Advance(c,size);}y+=size*1.4f;}GUI.color=old;
 }
}
