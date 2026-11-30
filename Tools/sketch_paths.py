from PIL import Image,ImageDraw,ImageFont
import random,math,json
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'Assets/Study/Resources';random.seed(44)
allpages=[]
for subject in range(3):
 strokes=[]
 def stroke(pts,w=2,ink=.72):
  strokes.append({'xy':[round(v/(768 if j%2==0 else 1024),5) for p in pts for j,v in enumerate(p)],'width':w,'ink':ink})
 def ellipse(cx,cy,rx,ry,w=2,ink=.7,start=0,end=math.pi*2):stroke([(cx+math.cos(start+(end-start)*j/36)*rx,cy+math.sin(start+(end-start)*j/36)*ry) for j in range(37)],w,ink)
 def hatch(cx,cy,rx,ry,n):
  for i in range(n):
   a=random.random()*6.28;r=random.random()**.5;x=cx+math.cos(a)*r*rx;y=cy+math.sin(a)*r*ry;stroke([(x,y),(x+random.uniform(5,20),y-random.uniform(8,20))],random.choice([1,2,3]),random.uniform(.15,.5))
 if subject<2:
  # Gesture, centre line and construction masses appear immediately.
  stroke([(373,164),(362,292),(385,432),(366,552),(390,752),(372,890)],2,.25)
  ellipse(372,224,62,77,2,.22);ellipse(373,405,100,126,2,.18);ellipse(373,575,76,50,2,.2)
  stroke([(265,344),(373,314),(478,344)],2,.25)
  # Angular cranial silhouette and jaw.
  outline=[(314,249),(308,207),(320,174),(346,153),(387,149),(418,169),(434,203),(428,243),(416,264),(409,286),(391,305),(350,305),(329,285),(325,267),(314,249)]
  stroke(outline,4,.8)
  stroke([(329,258),(337,281),(354,294),(389,295),(408,282),(415,257)],3,.84)
  for s in [-1,1]:
   cx=371+s*32;ellipse(cx,225,23,20,3,.84);hatch(cx,225,19,16,12)
   stroke([(cx-24,203),(cx-8,198),(cx+19,206)],3,.7)
  stroke([(371,235),(357,264),(381,263),(371,235)],3,.8);hatch(370,254,10,9,9)
  stroke([(338,271),(352,278),(390,279),(406,271)],3,.83)
  for i in range(9):stroke([(343+i*7,271),(344+i*7,286)],2,.86)
  # Articulated clavicles, ribs sweeping down to sternum.
  stroke([(372,307),(365,344),(379,496),(369,548)],3,.6)
  stroke([(372,333),(338,320),(287,334)],3,.82);stroke([(372,333),(408,320),(460,334)],3,.82)
  for r in range(10):
   cy=348+r*15;rx=90-abs(r-4)*8
   for s in [-1,1]:
    stroke([(373,cy),(373+s*rx*.6,cy-11),(373+s*rx,cy-2),(373+s*rx*.95,cy+11),(373+s*rx*.5,cy+23),(373,cy+15)],2,.74)
  for y in range(310,556,14):stroke([(365,y),(380,y+3),(378,y+9),(365,y+7)],2,.72)
  stroke([(374,344),(380,411),(374,466)],4,.66)
  # Hollow pelvis, femurs, kneecaps, paired lower-leg bones.
  for s in [-1,1]:
   stroke([(370+s*11,535),(370+s*57,518),(370+s*78,531),(370+s*71,566),(370+s*42,609),(370+s*7,582)],3,.77)
   ellipse(371+s*30,575,20,25,2,.72)
   x=371+s*45;k=371+s*58
   stroke([(x,604),(x+s*9,626),(k,734),(k-s*7,745),(k-s*13,733),(x-s*7,626),(x,604)],3,.72)
   ellipse(k,749,11,13,3,.73)
   stroke([(k-8,763),(k-9,868),(k+5,891),(k+14,887),(k+10,864),(k+7,762)],3,.76)
   stroke([(k+14,766),(k+21,870)],2,.64)
   stroke([(k-8,886),(k+s*36,912),(k+s*43,924),(k-13,920),(k-8,886)],3,.69)
   for f in range(4):stroke([(k+(f-2)*7,910),(k+(f-2)*7+s*12,921)],2,.71)
  for s in [-1,1]:
   x=371+s*93; ex=x+s*38;hy=641 if subject==0 else 599;hx=ex+s*20
   ellipse(x,346,16,18,3,.67)
   stroke([(x-10,357),(ex-9,476),(ex+7,482),(ex+12,470),(x+8,358)],3,.77)
   ellipse(ex,482,11,10,2,.7)
   for k in [-1,1]:stroke([(ex+k*7,494),(hx+k*6,hy-42)],2,.75)
   ellipse(hx,hy-24,15,23,2,.65)
   for f in range(5):
    fx=hx+(f-2)*8;stroke([(fx,hy-9),(fx+(f-2)*5,hy+15),(fx+(f-2)*7,hy+35-abs(f-2)*5)],2,.8)
  # Selective crosshatching gives charcoal volume, not uniform noise.
  hatch(410,198,18,30,22);hatch(329,250,13,21,12);hatch(392,409,54,94,44);hatch(394,565,34,37,25)
  stroke([(486,179),(486,912),(448,939),(527,938),(486,912)],2,.4)
  for x in range(290,501,9):stroke([(x,935),(x+38,927)],2,.22)
 else:
  stroke([(125,703),(289,612),(649,694),(478,801),(125,703)],2,.3)
  ellipse(318,281,70,88,2,.24);stroke([(320,211),(314,398),(298,587)],2,.22)
  stroke([(251,311),(246,257),(264,216),(298,194),(338,203),(365,232),(377,279),(365,338),(342,368),(287,364),(265,342),(251,311)],4,.83)
  stroke([(273,273),(290,261),(309,267)],3,.73);stroke([(330,266),(354,268),(363,279)],3,.77)
  ellipse(291,283,15,7,2,.64);ellipse(346,282,14,7,2,.62)
  stroke([(317,272),(315,312),(332,323),(313,327),(305,319)],3,.8)
  stroke([(295,341),(315,336),(338,340),(323,349),(302,348)],2,.72)
  stroke([(288,368),(286,411),(228,447),(208,506),(241,543),(391,542),(421,503),(397,450),(346,417),(344,367)],3,.79)
  stroke([(268,421),(310,469),(353,423)],2,.44)
  stroke([(228,543),(222,584),(387,597),(404,555),(228,543)],3,.69)
  for cx,cy in [(474,604),(566,644)]:
   stroke([(cx,cy-86),(cx-24,cy-77),(cx-24,cy-49),(cx-42,cy-23),(cx-49,cy+10),(cx-31,cy+41),(cx+5,cy+49),(cx+39,cy+29),(cx+43,cy-4),(cx+23,cy-51),(cx+20,cy-78),(cx,cy-86)],3,.73)
   stroke([(cx+1,cy-83),(cx+12,cy-114)],4,.88);hatch(cx+23,cy+10,15,27,25)
  for j in range(12):
   x=311+j*23;stroke([(x,703-j*2),(x-10,779-j),(x+8,890-j*4),(x-1,914-j*4)],2,.48)
  stroke([(284,704),(267,892),(329,925),(403,902),(446,915),(581,856),(599,735)],3,.7)
  hatch(357,297,15,42,28);hatch(272,327,12,23,18);hatch(368,477,40,37,26)
  for x in range(150,610,9):stroke([(x,768),(x+40,752)],2,.18)
 # Render paper and final study for gallery and environment.
 W,H=768,1024;im=Image.new('RGB',(W,H));pix=im.load()
 for y in range(H):
  for x in range(W):
   n=random.randint(-4,4);edge=int(7*(abs(x-W/2)/(W/2))**5+5*(abs(y-H/2)/(H/2))**5);pix[x,y]=(219+n-edge,208+n-edge,180+n-edge)
 d=ImageDraw.Draw(im)
 font=str(out/'Georgia.ttf')
 f=ImageFont.truetype(font,24);sm=ImageFont.truetype(font,14)
 d.text((51,48),['01 / Suspended figure','02 / Reaching figure','03 / Plaster, pears & linen'][subject],fill=(66,58,48),font=f)
 d.line((50,91,718,91),fill=(158,145,119),width=1)
 d.text((50,972),'NIGHT STUDIO     /     CHARCOAL ON PAPER',fill=(119,106,84),font=sm)
 im.save(out/f'page{subject}.png')
 for st in strokes:
  pts=list(zip(st['xy'][::2],st['xy'][1::2]));pts=[(x*W,y*H) for x,y in pts]
  for passn in range(3):
   offset=[(x+random.uniform(-1.2,1.2),y+random.uniform(-1.2,1.2)) for x,y in pts];g=int(205-st['ink']*170);d.line(offset,fill=(g,g-4,g-9),width=max(1,round(st['width'])))
 im.save(out/f'finished{subject}.png')
 allpages.append({'strokes':strokes})
 print(subject,len(strokes))
(out/'strokeBook.json').write_text(json.dumps({'pages':allpages}))
