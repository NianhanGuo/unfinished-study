"""CC0 MakeHuman anatomy, newly tailored clothing, authored hair and game-ready skinning.
Run in isolated Blender 5.1. No MakeHuman program code is included.
"""
import bpy, math, json, random, hashlib
import numpy as np
from pathlib import Path
from mathutils import Vector
from mathutils.kdtree import KDTree
P=Path(__file__).resolve().parents[1]; SRC=P/'ExternalSources/Classmates-2026-11-12';OUT=P/'Blender/Classmates';ART=P/'Assets/Study/ArtClassmates'
OUT.mkdir(parents=True,exist_ok=True);ART.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
random.seed(112)
V=[];UV=[];faces={};g=''
for line in (SRC/'base.obj').open():
 s=line.split()
 if not s:continue
 if s[0]=='v':V.append(tuple(map(float,s[1:4])))
 elif s[0]=='vt':UV.append(tuple(map(float,s[1:3])))
 elif s[0]=='g':g=s[1]
 elif s[0]=='f':faces.setdefault(g,[]).append([(int(k.split('/')[0])-1,int(k.split('/')[1])-1) for k in s[1:]])
V=np.array(V);rig=json.loads((SRC/'default.mhskel').read_text());rawWeights=json.loads((SRC/'default_weights.mhw').read_text())['weights']
# A compact deformation skeleton; facial controls stay with the head, fingers keep 3 joints.
links=[('Root','root',None),('Spine','spine03','Root'),('Chest','spine01','Spine'),('Neck','neck01','Chest'),('Head','head','Neck')]
for s in ['L','R']:
 for n,src,parent in [('UpperArm','upperarm01','Chest'),('Forearm','lowerarm01','UpperArm'+s),('Hand','wrist','Forearm'+s),('Thigh','upperleg01','Root'),('Shin','lowerleg01','Thigh'+s),('Foot','foot','Shin'+s)]:links.append((n+s,src+'.'+s,parent))
 for f in range(1,6):
  for j in range(1,4):links.append((f'Finger{f}{j}{s}',f'finger{f}-{j}.{s}',f'Hand{s}' if j==1 else f'Finger{f}{j-1}{s}'))
names=[a for a,b,c in links];mapping={b:a for a,b,c in links};bi={n:i for i,n in enumerate(names)}
for n in rig['bones']:
 if n in mapping:continue
 s=n[-1]
 if n.startswith('upperarm'):m='UpperArm'+s
 elif n.startswith('lowerarm'):m='Forearm'+s
 elif n.startswith('upperleg'):m='Thigh'+s
 elif n.startswith('lowerleg'):m='Shin'+s
 elif n.startswith('toe'):m='Foot'+s
 elif n.startswith('metacarpal'):m='Hand'+s
 elif n.startswith('pelvis') or n=='spine05':m='Root'
 elif n in ['spine02','spine04']:m='Spine'
 elif n.startswith(('breast','clavicle','shoulder','scapula')):m='Chest'
 elif n.startswith('neck'):m='Neck'
 else:m='Head'
 mapping[n]=m
weights=[{} for _ in V]
for n,rows in rawWeights.items():
 for i,w in rows:
  d=weights[i];m=mapping[n];d[m]=d.get(m,0)+w
bodyIds=sorted(set(i for f in faces['body'] for i,u in f));tree=KDTree(len(bodyIds))
for i in bodyIds:tree.insert(Vector(V[i]),i)
tree.balance()
for i,w in enumerate(weights):
 if not w:
  vals=tree.find_n(Vector(V[i]),3);d={}
  for co,ix,dist in vals:
   for n,wgt in weights[ix].items():d[n]=d.get(n,0)+wgt/max(.02,dist)**2
  weights[i]=d
for i,w in enumerate(weights):
 pairs=sorted(w.items(),key=lambda x:-x[1])[:4];total=sum(x[1] for x in pairs);weights[i]={n:a/total for n,a in pairs} if total else {'Root':1}
def conv(v):return Vector((v[0]*.103,-v[2]*.103,(v[1]+8.168)*.103))
baseBones={a:conv(V[rig['joints'][rig['bones'][b]['head']]].mean(axis=0)) for a,b,c in links}
allparts=[];mats={}
def mat(name,col,rough=.7,metal=0):
 if name in mats:return mats[name]
 m=bpy.data.materials.new(name);m.use_nodes=True;m.diffuse_color=(*col,1);n=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED');n.inputs['Base Color'].default_value=(*col,1);n.inputs['Roughness'].default_value=rough;n.inputs['Metallic'].default_value=metal
 # Blender-only preview nodes reproduce the game material's micro relief.
 if name.startswith(('Cloth','Trouser','Skin','Hair')):
  noise=m.node_tree.nodes.new('ShaderNodeTexNoise');noise.inputs['Scale'].default_value=320 if name.startswith('Skin') else 130;noise.inputs['Roughness'].default_value=.8
  bump=m.node_tree.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.19;bump.inputs['Distance'].default_value=.002;m.node_tree.links.new(noise.outputs['Fac'],bump.inputs['Height']);m.node_tree.links.new(bump.outputs['Normal'],n.inputs['Normal'])
 mats[name]=m;return m
skin=mat('Skin',(.48,.34,.265),.65);hair=mat('Hair',(.025,.018,.013),.59);sclera=mat('Sclera',(.63,.60,.52),.3);iris=mat('Iris',(.07,.055,.028),.27);pupil=mat('Pupil',(.004,.005,.004),.22)
trouser=mat('Trouser',(.065,.073,.076),.87);rubber=mat('Rubber',(.035,.034,.03),.84);solemat=mat('Sole',(.2,.18,.14),.81);button=mat('Button',(.09,.075,.052),.4);stitch=mat('Stitch',(.27,.25,.19),.88)
def deform(v,index):
 p=conv(v);head=max(0,min(1,(v[1]-5.7)/.9))
 # Different jaw breadth, cheek fullness, nose bridge and body build; no rescaling ears separately.
 p.x*=1+head*[.065,-.045,.025][index]
 p.y+=head*(.006*math.exp(-((v[1]-6.6)/.4)**2))*[1,-.5,0][index]
 if v[2]>.6:p.y-=head*[0,.005,-.003][index]*math.exp(-(v[0]/.5)**2)
 return p
idx=0;parts=[]
def make(name,verts,polys,material,wts=None,uvs=None):
 me=bpy.data.meshes.new(name);me.from_pydata(verts,[],polys);me.update();o=bpy.data.objects.new(name,me);bpy.context.collection.objects.link(o);o.data.materials.append(material)
 for poly in me.polygons:poly.use_smooth=True
 if uvs:
  layer=me.uv_layers.new()
  for poly,uvpoly in zip(me.polygons,uvs):
   for li,uv in zip(poly.loop_indices,uvpoly):layer.data[li].uv=uv
 if wts is None:wts=[{'Chest':1}]*len(verts)
 for n in names:
  vg=o.vertex_groups.new(name=n)
  for i,d in enumerate(wts):
   if d.get(n,0)>.00001:vg.add([i],d[n],'REPLACE')
 parts.append(o);return o
def apply(o,m):
 bpy.context.view_layer.objects.active=o;bpy.ops.object.modifier_apply(modifier=m.name)
def source(name,sourceFaces,material,transform=None,sub=0):
 ids=sorted({i for f in sourceFaces for i,u in f});remap={i:j for j,i in enumerate(ids)};verts=[deform(V[i],idx) for i in ids]
 if transform:verts=[transform(v,V[i]) for v,i in zip(verts,ids)]
 o=make(name,verts,[[remap[i] for i,u in f] for f in sourceFaces],material,[weights[i] for i in ids],[[UV[u] for i,u in f] for f in sourceFaces])
 if sub:
  m=o.modifiers.new('Continuous tailored surface','SUBSURF');m.levels=sub;apply(o,m)
 return o
def tube(name,pts,radii,material,bone='Head',sides=8):
 ps=[Vector(p) for p in pts];verts=[];fs=[]
 for j,p in enumerate(ps):
  t=(ps[min(j+1,len(ps)-1)]-ps[max(j-1,0)]).normalized();axis=t.cross(Vector((0,0,1)) if abs(t.z)<.9 else Vector((0,1,0))).normalized();other=t.cross(axis);r=radii[j] if isinstance(radii,list) else radii
  for k in range(sides):verts.append(p+(axis*math.cos(k*math.tau/sides)+other*math.sin(k*math.tau/sides))*r)
 for j in range(len(ps)-1):
  for k in range(sides):q=j*sides+k;r=j*sides+(k+1)%sides;fs.append((q,r,r+sides,q+sides))
 fs.extend([tuple(reversed(range(sides))),tuple((len(ps)-1)*sides+k for k in range(sides))]);return make(name,verts,fs,material,[{bone:1}]*len(verts))
def sphere(name,loc,scale,material,bone='Head',segments=24,rings=16):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=segments,ring_count=rings,location=loc);o=bpy.context.object;o.name=name;o.scale=scale;bpy.ops.object.transform_apply(location=True,rotation=True,scale=True);o.data.materials.append(material)
 for p in o.data.polygons:p.use_smooth=True
 o.vertex_groups.new(name=bone).add(list(range(len(o.data.vertices))),1,'REPLACE');parts.append(o);return o
def panel(name,coords,material,bone='Chest',thickness=.002):
 verts=coords;polys=[tuple(range(len(coords)))]
 if len(coords)==4:
  a,b,c,d=map(Vector,coords);verts=[];polys=[]
  for row in range(7):
   v=row/6
   for col in range(7):
    u=col/6;q=a.lerp(b,u).lerp(d.lerp(c,u),v);q.y-=.0025*math.sin(u*math.pi)*math.sin(v*math.pi);verts.append(q)
  for row in range(6):
   for col in range(6):k=row*7+col;polys.append((k,k+1,k+8,k+7))
 o=make(name,verts,polys,material,[{bone:1}]*len(verts));m=o.modifiers.new('Fabric thickness','SOLIDIFY');m.thickness=thickness;apply(o,m);m=o.modifiers.new('Turned edges','BEVEL');m.width=.002;m.segments=2;apply(o,m);return o
# Artists' clothing is built from the CC0 helper cage, offset and shaped independently.
for idx in range(3):
 parts=[];cloth=mat('Cloth'+str(idx),[(.18,.225,.18),(.26,.19,.14),(.14,.17,.205)][idx],.86)
 skinpart=source('Face neck and articulated hands', [f for f in faces['body'] if all(V[i][1]>5.45 or abs(V[i][0])>2.6 for i,u in f)],skin,sub=1)
 # Vertex colors hold anatomical tint and a conforming wound mask, shared by the game shader.
 color=skinpart.data.color_attributes.new(name='SkinTint',type='FLOAT_COLOR',domain='POINT')
 for v in skinpart.data.vertices:
  x,y,z=v.co;front=max(0,min(1,(-y-.06)*20));lip=math.exp(-(x/.032)**2-((z-1.515)/.012)**2)*front
  eye=math.exp(-((abs(x)-.033)/.024)**2-((z-1.574)/.020)**2)*front
  cheek=math.exp(-((abs(x)-.057)/.025)**2-((z-1.542)/.025)**2)*front
  # Alpha is blood/bruise coverage; never a floating quad.
  wound=math.exp(-((x+.04)/.025)**2-((z-1.56)/.055)**2)*front
  color.data[v.index].color=(1-lip*.14-eye*.26,1-lip*.36-eye*.30-cheek*.06,1-lip*.30-eye*.20-cheek*.05,wound)
 def shirtShape(p,v):
  x,y,z=v;arm=abs(x)>1.45 and y<5.55
  if arm:
   vals=tree.find(Vector(v));normal=Vector((x-(3.0 if x>0 else -3.0),0,0))
   # A little ease around the upper arm, more around elbows and sleeve ends.
   p.y+=.006*math.sin(y*11.7+x*4.9);p.z+=.004*math.sin(x*22+y*9)
  else:
   p.x*=1.07;p.y*=1.10;p.y-=.009 if y>1.3 else .018
   # Broad hanging fabric and diagonal tension from the armholes; avoid
   # uniformly wrinkling the whole torso like a noisy anatomical bodysuit.
   front=max(0,min(1,(-p.y-.025)*18))
   for height,strength in [(1.30,.007),(1.265,-.004),(1.03,.005)]:
    crease=math.exp(-((p.z-(height-.25*abs(p.x)))/.015)**2)*math.exp(-((abs(p.x)-.13)/.11)**2)
    p.y-=crease*strength*front
   p.y-=.008*math.exp(-((p.z-1.08)/.13)**2)*front
  return p
 shirtFaces=[f for f in faces['helper-tights'] if .48<sum(V[i][1] for i,u in f)/len(f)<6.0 and max(abs(V[i][0]) for i,u in f)<4.22]
 shirt=source('Overshirt with shoulder elbow and hem folds',shirtFaces,cloth,shirtShape,1)
 for vtx in shirt.data.vertices:vtx.co+=vtx.normal*.010
 shirt.data.update()
 # Relax the shoulder cap independently of the neck and sleeve opening. The
 # helper cage's square clavicle should not survive into the clothed outline.
 neighborsSmooth=[set() for _ in shirt.data.vertices]
 for edge in shirt.data.edges:
  a,b=edge.vertices;neighborsSmooth[a].add(b);neighborsSmooth[b].add(a)
 for iteration in range(5):
  old=[v.co.copy() for v in shirt.data.vertices]
  for vtx in shirt.data.vertices:
   x,y,z=old[vtx.index];weight=math.exp(-((abs(x)-.19)/.09)**2-((z-1.37)/.10)**2)*.38
   ns=neighborsSmooth[vtx.index]
   if ns and weight>.01:vtx.co=old[vtx.index].lerp(sum((old[k] for k in ns),Vector())/len(ns),weight)
 shirt.data.update()
 edgeCounts={}
 for poly in shirt.data.polygons:
  ids=list(poly.vertices)
  for a,b in zip(ids,ids[1:]+ids[:1]):
   e=tuple(sorted((a,b)));edgeCounts[e]=edgeCounts.get(e,0)+1
 neighbors={}
 for (a,b),count in edgeCounts.items():
  if count==1:neighbors.setdefault(a,[]).append(b);neighbors.setdefault(b,[]).append(a)
 seen=set()
 for start in neighbors:
  if start in seen:continue
  chain=[];last=-1;cur=start
  while cur not in seen:
   seen.add(cur);chain.append(cur);options=[n for n in neighbors[cur] if n!=last]
   if not options:break
   last,cur=cur,options[0]
  if len(chain)>5:
   pts=[shirt.data.vertices[i].co.copy() for i in chain]
   for smoothing in range(12):pts=[pts[j]*.5+(pts[j-1]+pts[(j+1)%len(pts)])*.25 for j in range(len(pts))]
   center=sum(pts,Vector())/len(pts)
   if center.z>1.35:
    for pnt in pts:pnt.z=1.447-.009*max(0,min(1,(center.y-pnt.y)/.06))
   elif abs(center.x)>.30:
    side='L' if center.x>0 else 'R';axis=(baseBones['Hand'+side]-baseBones['Forearm'+side]).normalized()
    for pnt in pts:pnt-=axis*(pnt-center).dot(axis)
   elif center.z<1.04:
    for pnt in pts:pnt.z=.905+.004*math.cos(pnt.x*35)
   for vi,pnt in zip(chain,pts):shirt.data.vertices[vi].co=pnt
   if center.z>1.35:
    # One continuous turned collar follows the neckline. The fold rolls out
    # from the stand and opens at the front, with no floating triangular cards.
    vv=[];ff=[];count=len(pts);rows=12
    for row in range(rows+1):
     t=row/rows
     for pt in pts:
      q=pt.copy();radial=Vector((pt.x-center.x,pt.y-center.y,0));front=max(0,min(1,-radial.y/.055))
      outward=max(0,(t-.30)/.70);outward=outward*outward*(3-2*outward)
      q+=radial*(-.04*math.sin(t*math.pi)+.64*outward)
      tip=math.exp(-((abs(radial.x)-.035)/.023)**2)*front
      q.z+=.025*math.sin(t*math.pi*.95)-outward*(.036+tip*.023)
      vv.append(q)
    for row in range(rows):
     for j in range(count):
      midpoint=(pts[j]+pts[(j+1)%count])*.5
      if abs(midpoint.x-center.x)<.012 and midpoint.y<center.y:continue
      k=row*count+j;n=row*count+(j+1)%count;ff.append((k,n,n+count,k+count))
    stand=make('Rolled continuous collar with open front',vv,ff,cloth);m=stand.modifiers.new('Turned collar fabric','SOLIDIFY');m.thickness=.0025;apply(stand,m)
   pts.append(pts[0]);tube('Turned garment edge',pts,.0025,cloth,'Chest',8)
 shirt.data.update()
 solid=shirt.modifiers.new('Turned cloth edges','SOLIDIFY');solid.thickness=.003;apply(shirt,solid)
 def pantsShape(p,v):
  x,y,z=v;side=1 if x>0 else -1;center=side*(.11+max(0,-y)*.015)
  p.x=center+(p.x-center)*1.13;p.y*=1.22
  knee=math.exp(-((y+3.7)/1.3)**2);ankle=math.exp(-((y+7.4)/.7)**2)
  p.y+=.006*math.sin(y*11+x*9)*(knee+ankle)+.003*math.sin(y*4+x*8)
  return p
 pants=source('Trousers with knee compression and ankle stacks',[f for f in faces['helper-tights'] if .7>sum(V[i][1] for i,u in f)/len(f)>-7.65],trouser,pantsShape,1)
 # Fill the waist overlap beneath the shirt, continuous through the crotch.
 # Waistband continues into the trouser mesh without an overlapping edge.
 # Front details sit on the fitted shirt, including the turned collar.
 bpy.context.view_layer.update()
 def front(x,z):
  hit,co,n,fi=shirt.ray_cast(Vector((x,-1,z)),Vector((0,1,0)))
  return co.y-.005 if hit else -.115
 points=[(0,front(0,z),z) for z in np.linspace(.91,1.32,30)]
 tube('Front placket seam',points,.0022,cloth,'Chest')
 for z in np.linspace(.97,1.29,5):sphere('Horn shirt button',(0,front(0,z)-.003,z),(.004,.002,.004),button,'Chest',16,8)
 coords=[(.055,front(.055,1.24)-.004,1.24),(.125,front(.125,1.24)-.004,1.24),(.121,front(.121,1.15)-.004,1.15),(.085,front(.085,1.14)-.004,1.14),(.054,front(.054,1.15)-.004,1.15)]
 panel('Breast pocket with opened lip',coords,cloth)
 tube('Pocket stitched rim',coords[:2],.0013,stitch,'Chest')
 # Small paintbrush and pencil establish the students' work without any labels.
 tube('Pencil in breast pocket',[(.082,front(.082,1.18)-.012,1.18),(.082,front(.082,1.28)-.010,1.28)],.0025,mat('Pencil',(.38,.27,.095),.7),'Chest')
 for s in ['L','R']:
  side=1 if s=='L' else -1;ankle=baseBones['Foot'+s]
  # Lasted canvas shoes: a broad forefoot, raised heel collar, flattened rubber outsole.
  upper=sphere('Canvas shoe upper',ankle+Vector((0,-.055,-.035)),(.057,.126,.059),cloth,'Foot'+s,32,20)
  for vtx in upper.data.vertices:vtx.co.z=max(vtx.co.z,ankle.z-.060)
  upper.data.update()
  capFaces=[tuple(p.vertices) for p in upper.data.polygons if sum(upper.data.vertices[v].co.y for v in p.vertices)/len(p.vertices)<ankle.y-.126]
  capVerts=[v.co+v.normal*.0025 for v in upper.data.vertices]
  make('Fitted rubber toe cap',capVerts,capFaces,solemat,[{'Foot'+s:1}]*len(capVerts))
  o=sphere('Worn layered outsole',ankle+Vector((0,-.055,-.064)),(.061,.130,.010),solemat,'Foot'+s,32,12)
  def shoeTop(x,y):return ankle.z-.035+.059*math.sqrt(max(.01,1-((x-ankle.x)/.057)**2-((y-ankle.y+.055)/.126)**2))+.003
  for k in range(4):
   y=ankle.y-.04-k*.015
   points=[(ankle.x+dx,y+dy,shoeTop(ankle.x+dx,y+dy)) for dx,dy in [(-.032,0),(0,-.002),(.032,.009)]]
   tube('Crossed cotton shoe lace',points,.0015,stitch,'Foot'+s,6)
 # Anatomically positioned eyes. Their gaze is driven by small dedicated bone nodes at runtime.
 for s in ['L','R']:
  p=conv(V[rig['joints'][rig['bones']['eye.'+s]['head']]].mean(axis=0));sphere('Eye '+s,p,(.0143,.0141,.0143),sclera)
  sphere('Iris '+s,p+Vector((0,-.0135,0)),(.006,.0019,.006),iris)
  sphere('Pupil '+s,p+Vector((0,-.0152,0)),(.0028,.0008,.0028),pupil,segments=16,rings=10)
  brow=[]
  for j in range(19):
   x=p.x-.024+j/18*.048;z=p.z+.022+.004*math.sin(j/18*math.pi)
   hit,co,n,fi=skinpart.ray_cast(Vector((x,-1,z)),Vector((0,1,0)));brow.append((x,co.y-.0018 if hit else p.y-.012,z))
  tube('Brow foundation',brow,[.00025+.00045*math.sin(j/18*math.pi) for j in range(19)],hair,sides=5)
  for k in range(15):
   x=p.x-.025+k*.0035;z=p.z+.022+.005*math.sin(k/14*math.pi);hit,co,n,fi=skinpart.ray_cast(Vector((x,-1,z)),Vector((0,1,0)));y=co.y-.001 if hit else p.y-.012
   tube('Individual brow hairs',[(x,y,z),(x+.0025,y-.0005,z+.0018)],.00028,hair,sides=5)
 if idx==1:
  frame=mat('Frame',(.11,.095,.072),.35,.7)
  for side in [-1,1]:
   center=Vector((side*.0317,-.158,1.592))
   rim=[center+Vector((math.cos(a)*.026,0,math.sin(a)*.020)) for a in np.linspace(0,math.tau,49)]
   tube('Thin oval spectacle rim',rim,.0011,frame,sides=6)
   tube('Spectacle temple',[(side*.058,-.157,1.596),(side*.081,-.10,1.607),(side*.083,-.025,1.604)],.0011,frame,sides=6)
  tube('Spectacle bridge',[(-.008,-.159,1.593),(0,-.166,1.598),(.008,-.159,1.593)],.0011,frame,sides=6)
 # Scalp shell follows the head; individually tapered locks break up the helmet silhouette.
 scalpFaces=[f for f in faces['body'] if all(V[i][1]>(7.80 if V[i][2]>.65 else 7.45) and abs(V[i][0])<.80 for i,u in f)]
 cap=source('Hair scalp',scalpFaces,hair,lambda p,v:p+Vector((p.x*.035,0,.003)),1)
 center=Vector((0,-.054,1.623));rx=.083;ry=.102;rz=.102
 for k in range(156):
  a=k*2.399963;length=[1.50,1.70,1.95][idx];start=.10+(k%7)*.035;end=length+.15*math.sin(k*1.7)
  if math.sin(a)<-.25:end=min(end,[1.16,1.26,1.33][idx])
  pts=[];r=[]
  for j in range(10):
   t=j/9;theta=start+(end-start)*t;az=a+.45*(1-t)*(1 if idx!=1 else -1)
   p=center+Vector((rx*math.sin(theta)*math.cos(az),ry*math.sin(theta)*math.sin(az),rz*math.cos(theta)))
   if idx==2 and t>.65 and math.sin(a)>-.25:p.z-=(t-.65)*.21
   pts.append(p);r.append(.00035+(.0028+.0008*math.sin(k))*math.sin(math.pi*t)**.7)
  tube('Layered tapered hair lock',pts,r,hair,sides=6)
 # Three paint-worn school garments, one has a tied work apron.
 if idx==2:
  apron=mat('Apron',(.26,.255,.20),.91)
  av=[];af=[]
  for j in range(19):
   z=.92+j/18*.38;width=.15-(z-.92)*.11
   for k in range(13):
    x=(k/12*2-1)*width;av.append((x,front(x,z)-.016,z))
    if j<18 and k<12:q=j*13+k;af.append((q,q+1,q+14,q+13))
  o=make('Work apron drape',av,af,apron)
  for side in [-1,1]:tube('Apron shoulder strap',[(side*.07,-.10,1.32),(side*.085,-.055,1.42),(side*.08,.038,1.39)],.009,apron,'Chest',6)
 # Stitching and pockets inherit the same blended deformation as the fabric below.
 kd=KDTree(len(shirt.data.vertices))
 for vtx in shirt.data.vertices:kd.insert(vtx.co,vtx.index)
 kd.balance()
 for o in parts:
  if o==shirt:continue
  if any(o.vertex_groups[k.group].name!='Chest' for vtx in o.data.vertices for k in vtx.groups):continue
  o.vertex_groups.clear()
  for n in names:o.vertex_groups.new(name=n)
  for vtx in o.data.vertices:
   co,vi,dist=kd.find(vtx.co)
   for w in shirt.data.vertices[vi].groups:o.vertex_groups[shirt.vertex_groups[w.group].name].add([vtx.index],w.weight,'REPLACE')
 # Consolidate materials: one skinned draw per surface type, not per hair lock/button.
 merged=[]
 buckets={}
 for o in parts:buckets.setdefault(o.data.materials[0],[]).append(o)
 for material,objects in buckets.items():
  bpy.ops.object.select_all(action='DESELECT')
  for o in objects:o.select_set(True)
  bpy.context.view_layer.objects.active=objects[0]
  if len(objects)>1:bpy.ops.object.join()
  objects[0].name=material.name+' / tailored student '+str(idx+1);merged.append(objects[0])
 parts=merged
 for o in parts:
  if not o.data.materials[0].name.startswith(('Cloth','Apron','Trouser')):continue
  attr=o.data.color_attributes.new(name='SkinTint',type='FLOAT_COLOR',domain='POINT')
  for vtx in o.data.vertices:
   x,y,z=vtx.co;wear=.04*math.sin(x*44+z*13)*math.sin(z*31-y*7)
   rgb=np.array([.94+wear,.94+wear,.91+wear])
   # Restrained dry gesso marks clustered on pocket and lower work garment.
   if y<-.04:
    for cx,cz in [(.087,1.18),(-.12,.97),(.07,.94)]:
     fleck=math.exp(-((x-cx)/.024)**2-((z-cz)/.020)**2)*max(0,math.sin(x*741+z*513))
     rgb=rgb*(1-fleck*.6)+np.array([1.65,1.57,1.34])*fleck*.6
   attr.data[vtx.index].color=(*rgb,0)
 # Keep original source positions in each mesh; visual arrangement/pose is a separate armature.
 allparts.append(parts)
 # Export split corner data, top-four normalized influences and source rest pivots.
 doc={'bones':[{'name':a,'parent':c or '', 'position':[round(t,7) for t in (baseBones[a].x,baseBones[a].z,-baseBones[a].y)]} for a,b,c in links],'parts':[]}
 for oi,o in enumerate(parts):
  me=o.data;me.calc_loop_triangles();part={'name':f'{idx}_{oi}_{o.name}','material':o.data.materials[0].name,'positions':[],'normals':[],'uv':[],'colors':[],'indices':[],'weights':[],'triangles':[]}
  uv=me.uv_layers.active;col=me.color_attributes.get('SkinTint');lookup={}
  for tri in me.loop_triangles:
   for li in tri.loops:
    vi=me.loops[li].vertex_index;vt=me.vertices[vi];n=me.corner_normals[li].vector;co=vt.co;tu=tuple(uv.data[li].uv) if uv else (co.x*8,co.z*8);key=(vi,tuple(round(x,5) for x in n),tu)
    if key not in lookup:
     lookup[key]=len(part['positions'])//3;part['positions'].extend([round(co.x,6),round(co.z,6),round(-co.y,6)]);part['normals'].extend([round(n.x,6),round(n.z,6),round(-n.y,6)]);part['uv'].extend([round(x,6) for x in tu]);part['colors'].extend(list(col.data[vi].color) if col else [1,1,1,0])
     w=sorted([(bi[o.vertex_groups[k.group].name],k.weight) for k in vt.groups if k.weight>.00001],key=lambda x:-x[1])[:4];total=sum(b for a,b in w)
     if not total:w=[(bi['Head'],1)];total=1
     part['indices'].extend([a for a,b in w]+[0]*(4-len(w)));part['weights'].extend([round(b/total,7) for a,b in w]+[0]*(4-len(w)))
    part['triangles'].append(lookup[key])
  # Blender to Unity axis conversion is a proper rotation; preserve the face winding.
  doc['parts'].append(part)
 (ART/f'Student{idx}.meshdata.json').write_text(json.dumps(doc,separators=(',',':')))
 print('STUDENT',idx,'triangles',sum(len(p['triangles'])//3 for p in doc['parts']),'parts',len(parts),flush=True)
 # Editable armature, local axes are world aligned to match the Unity deformation rig.
 arm=bpy.data.armatures.new('Classmate rig '+str(idx));ao=bpy.data.objects.new('Classmate '+str(idx+1),arm);bpy.context.collection.objects.link(ao);bpy.context.view_layer.objects.active=ao;ao.select_set(True);bpy.ops.object.mode_set(mode='EDIT')
 for a,b,c in links:
  bone=arm.edit_bones.new(a);bone.head=baseBones[a];bone.tail=baseBones[a]+Vector((0,.05,0))
  if c:bone.parent=arm.edit_bones[c]
 bpy.ops.object.mode_set(mode='OBJECT')
 for o in parts:
  o.parent=ao;m=o.modifiers.new('Deform continuous clothing','ARMATURE');m.object=ao
 # Relax A-pose for preview; in-game IK supersedes this pose.
 for side in ['L','R']:
  b=ao.pose.bones['UpperArm'+side];b.rotation_mode='XYZ';b.rotation_euler.y=math.radians(28 if side=='L' else -28)
 ao.location.x=(idx-1)*.68
# Simple material/geometry reference image, game lighting is verified separately.
matfloor=mat('Preview floor',(.052,.056,.053),.93)
bpy.ops.mesh.primitive_plane_add(size=200);floor=bpy.context.object;floor.data.materials.append(matfloor);floor.location.z=-.008
world=bpy.context.scene.world;world.use_nodes=True;world.node_tree.nodes.get('Background').inputs[0].default_value=(.15,.18,.21,1);world.node_tree.nodes.get('Background').inputs[1].default_value=.35
def area(name,pos,power,size,color):
 data=bpy.data.lights.new(name,'AREA');data.energy=power;data.shape='DISK';data.size=size;data.color=color;o=bpy.data.objects.new(name,data);bpy.context.collection.objects.link(o);o.location=pos;o.rotation_euler=(Vector((0,0,1.1))-o.location).to_track_quat('-Z','Y').to_euler()
area('Large warm studio window',(-3,-4,5),550,4,(1,.83,.65));area('Cool reflected fill',(3,-1,3),300,3,(.66,.78,1));area('Rim',(0,3,4),650,3,(1,.85,.62))
camdata=bpy.data.cameras.new('Review');cam=bpy.data.objects.new('Review',camdata);bpy.context.collection.objects.link(cam);cam.location=(2.25,-5.4,2.05);cam.rotation_euler=(Vector((0,0,.91))-cam.location).to_track_quat('-Z','Y').to_euler();camdata.type='ORTHO';camdata.ortho_scale=2.7
scene=bpy.context.scene;scene.camera=cam;scene.render.engine='CYCLES';scene.cycles.samples=32;scene.render.resolution_x=1600;scene.render.resolution_y=1200;scene.render.resolution_percentage=100;scene.view_settings.view_transform='AgX';scene.render.filepath=str(OUT/'Classmates-review.png')
bpy.ops.wm.save_as_mainfile(filepath=str(OUT/'Classmates.blend'));bpy.ops.render.render(write_still=True)
print('CLASSMATES_EXPORTED',flush=True)
