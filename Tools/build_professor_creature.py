"""Tailored creature torso and ceiling gripping extremities, authored for Unfinished Study.
Coordinates: Blender X right, Y back, Z up -> Unity x,z,-y.
"""
import bpy,math,json,random
import numpy as np
from mathutils import Vector
from pathlib import Path
P=Path(__file__).resolve().parents[1];ART=P/'Assets/Study/ArtProfessorCreature';OUT=P/'Blender/ProfessorCreature';ART.mkdir(parents=True,exist_ok=True);OUT.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
groups={'Body':[],'Foot':[]};group='Body';mats={};random.seed(115)
def mat(name,c,rough=.7,metal=0):
 m=bpy.data.materials.new(name);m.use_nodes=True;m.diffuse_color=(*c,1);b=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED');b.inputs['Base Color'].default_value=(*c,1);b.inputs['Roughness'].default_value=rough;b.inputs['Metallic'].default_value=metal;mats[name]=m;return m
wool=mat('Wool',(.060,.069,.065),.86);cotton=mat('Cotton',(.36,.33,.26),.91);lining=mat('Lining',(.022,.024,.022),.62);seam=mat('Seam',(.035,.039,.034),.87);button=mat('Horn',(.065,.049,.03),.36);skin=mat('NeckSkin',(.37,.31,.255),.68);nail=mat('Nail',(.20,.17,.12),.32);tie=mat('Tie',(.12,.027,.018),.58)
def mesh(name,v,f,m,uv=None):
 me=bpy.data.meshes.new(name);me.from_pydata(v,[],f);me.update();o=bpy.data.objects.new(name,me);bpy.context.collection.objects.link(o);me.materials.append(m)
 for p in me.polygons:p.use_smooth=True
 layer=me.uv_layers.new()
 for p in me.polygons:
  for li in p.loop_indices:
   i=me.loops[li].vertex_index;layer.data[li].uv=uv[i] if uv else (v[i][0],v[i][1])
 groups[group].append(o);return o
def tube(name,pts,radii,m,sides=10):
 pts=[Vector(p) for p in pts];v=[];f=[];uv=[]
 for j,p in enumerate(pts):
  d=(pts[min(j+1,len(pts)-1)]-pts[max(0,j-1)]).normalized();a=d.cross(Vector((0,0,1)) if abs(d.z)<.9 else Vector((0,1,0))).normalized();b=d.cross(a);r=float(radii[j] if isinstance(radii,list) else radii)
  for k in range(sides):v.append(p+r*(a*math.cos(k*math.tau/sides)+b*math.sin(k*math.tau/sides)));uv.append((k/sides,j/(len(pts)-1)))
 for j in range(len(pts)-1):
  for k in range(sides):a=j*sides+k;b=j*sides+(k+1)%sides;f.append((a,b,b+sides,a+sides))
 f.extend([tuple(reversed(range(sides))),tuple((len(pts)-1)*sides+k for k in range(sides))]);return mesh(name,v,f,m,uv)
def sphere(name,loc,scale,m):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=28,ring_count=16,location=loc);o=bpy.context.object;o.name=name;o.scale=scale;bpy.ops.object.transform_apply(location=True,rotation=True,scale=True);o.data.materials.append(m)
 for p in o.data.polygons:p.use_smooth=True
 groups[group].append(o);return o
def thick(o,t=.009):
 bpy.context.view_layer.objects.active=o;a=o.modifiers.new('Turned fabric thickness','SOLIDIFY');a.thickness=t;bpy.ops.object.modifier_apply(modifier=a.name)
def bell(v,c,w):return math.exp(-((v-c)/w)**2)
profiles=[(-.87,.19,.17,-.07),(-.73,.43,.24,-.02),(-.54,.72,.28,.04),(-.23,.83,.32,.07),(.18,.73,.31,.09),(.59,.56,.255,.10),(.99,.50,.22,.08),(1.25,.29,.16,.05),(1.42,.025,.025,.01)]
def section(y):
 for index,(a,b) in enumerate(zip(profiles,profiles[1:])):
  if y<=b[0]:
   t=max(0,(y-a[0])/(b[0]-a[0]));p=profiles[max(0,index-1)];q=profiles[min(len(profiles)-1,index+2)]
   vals=[.5*((2*a[i])+(-p[i]+b[i])*t+(2*p[i]-5*a[i]+4*b[i]-q[i])*t*t+(-p[i]+3*a[i]-3*b[i]+q[i])*t*t*t) for i in [1,2,3]]
   vals[0]+=.075*bell(y,-.68,.16)+.045*bell(y,.34,.15)+.065*bell(y,.87,.14)
   return tuple(vals)
 return profiles[-1][1:]
def garment(x,y,top=False):
 w,h,z=section(y);q=math.sqrt(max(.01,1-(x/w)**2));d=h*q
 if top:
  d+=.067*(bell(x,-.40,.21)+bell(x,.40,.21))*bell(y,-.25,.43);d-=.019*bell(x,0,.045)*bell(y,.25,.9)
  d+=.008*math.sin(y*14+abs(x)*5)*bell(abs(x),.50,.22)*bell(y,.62,.6)
 else:
  # Broad tailoring follows the chest and weight of the waist. Diagonal folds
  # originate at the stretched sleeve roots rather than running everywhere.
  d+=.035*(bell(x,-.24,.19)+bell(x,.24,.19))*bell(y,-.28,.37)
  d-=.022*bell(x,0,.08)*bell(y,.12,.42)
  for root in [-.68,-.22,.34,.87]:
   line=root+(abs(x)-.62)*.38
   d+=.021*bell(y,line,.029)*bell(abs(x),.50,.20)
   d-=.009*bell(y,line+.041,.024)*bell(abs(x),.48,.21)
  d+=.014*math.sin(y*15+x*4)*bell(y,.93,.25)
  d+=.007*math.sin(x*19+y*5)*bell(y,.39,.45)*bell(x,.15,.5)
 return z+(d if top else -d)
v=[];f=[];uv=[];rows=100;sides=96
for j in range(rows+1):
 y=-.87+2.29*j/rows;w,h,z=section(y)
 for k in range(sides+1):
  a=k*math.tau/sides;x=math.sin(a)*w;front=math.cos(a);zz=garment(x,y,front>=0)
  if abs(front)<.08:zz=z+front*h
  v.append((x,y,zz));uv.append((k/sides,j/rows))
  if j<rows and k<sides:q=j*(sides+1)+k;f.append((q,q+1,q+sides+2,q+sides+1))
# The broad scapulae and tucked waist form one continuous volume.
f.append(tuple(rows*(sides+1)+k for k in range(sides)))
o=mesh('Continuous tailored thorax and scapulae',v,f,wool,uv)
# Garments follow the downward-facing chest instead of floating flat panels.
def panel(name,coords,m,bulge=.0,steps=16):
 a,b,c,d=[Vector(p) for p in coords];v=[];f=[];uv=[]
 for j in range(steps+1):
  t=j/steps;left=a.lerp(d,t);right=b.lerp(c,t)
  for k in range(steps+1):
   u=k/steps;p=left.lerp(right,u);p.z=garment(p.x,p.y)-.016-bulge*math.sin(u*math.pi);v.append(p);uv.append((u,t))
   if j<steps and k<steps:q=j*(steps+1)+k;f.append((q,q+steps+1,q+steps+2,q+1))
 if coords[1][0]<coords[0][0]:f=[p[::-1] for p in f]
 o=mesh(name,v,f,m,uv);thick(o);return o
panel('Cotton shirt with gathered placket',[(-.17,-.77,0),(.17,-.77,0),(.14,.22,0),(-.14,.22,0)],cotton,.006)
# Sculpted button tension and the turned shirt opening remain visible from below.
for y in [-.47,-.29,-.11,.07]:
 for side in [-1,1]:
  pts=[]
  for t in np.linspace(0,1,18):
   x=side*(.018+.11*t);yy=y+.022*math.sin(t*math.pi);pts.append((x,yy,garment(x,yy)-.022-.004*math.sin(t*math.pi)))
  tube('Cotton tension beside button',pts,.0025,cotton,6)
 sphere('Small shirt button',(0,y,garment(0,y)-.030),(.010,.010,.0045),button)
for side in [-1,1]:
 coords=[(side*.15,-.79,0),(side*.59,-.53,0),(side*.25,.30,0),(side*.07,-.11,0)]
 lapel=panel('Rolled notched wool lapel',coords,wool,.035,22)
 # A second notch and loose collar edge have visible fabric thickness.
 panel('Folded shirt collar',[(side*.02,-.84,0),(side*.26,-.77,0),(side*.29,-.48,0),(side*.08,-.59,0)],cotton,.020,12)
 for x1,x2,y in [(side*.31,side*.55,.38),(side*.29,side*.52,.51)]:
  pts=[(x1+(x2-x1)*t,y,garment(x1+(x2-x1)*t,y)-.027) for t in np.linspace(0,1,16)]
  tube('Recessed welt pocket lip',pts,.008,lining)
  tube('Rolled pocket welt',[(x,y-.017,z-.006) for x,y,z in pts],.009,wool)
 # Diagonal compression at each of the four limb roots.
 for y in [-.65,-.22,.31,.80]:
  for fold in range(2):
   pts=[]
   for t in np.linspace(0,1,20):
    w,_,_=section(y);x=side*(w*.65+t*w*.25);yy=y+.08*math.sin(t*math.pi)+fold*.022;pts.append((x,yy,garment(x,yy)-.004))
   tube('Radiating sleeve-root seam',pts,.0022,seam,6)
for y in [-.03,.20,.43]:
 z=garment(.08,y)-.042;sphere('Sewn horn button',(.08,y,z),(.023,.023,.008),button)
 for dx in [-.006,.006]:tube('Button stitch',[(.08+dx,y-.006,z-.008),(.08+dx,y+.006,z-.008)],.0013,cotton,5)
pts=[(0,y,garment(0,y,True)+.003) for y in np.linspace(-.60,1.30,70)];tube('Back centre seam',pts,.0035,seam,6)
# A layered hem, back vent and fold lines, visible while the torso tilts into a step.
for side in [-1,1]:
 pts=[]
 for y in np.linspace(.58,1.26,35):
  w,h,z=section(y);pts.append((side*w*.75,y,garment(side*w*.75,y)-.007))
 tube('Split coat-tail seam',pts,.006,seam,8)
# Tie knot is woven cloth, the hanging ribbon is a simulated mesh at runtime.
sphere('Worn tie knot',(0,-.72,-.31),(.07,.10,.065),tie)
# A palm, long knuckles and hooked fingertips grip the ceiling; no sphere feet.
group='Foot';palm=sphere('Knuckled gripping pad',(0,.025,-.062),(.078,.115,.036),skin)
for finger in range(4):
 x=(finger-1.5)*.036;length=[.16,.20,.185,.14][finger];pts=[];r=[]
 for j in range(18):
  t=j/17;pts.append((x*(1+t*.35),.07+t*length,-.065+.062*math.sin(t*math.pi*.5)));r.append((.019*(1-t)+.008*t)+.004*bell(t,.45,.13))
 tube('Flexed phalanges and skin folds',pts,r,skin,12)
 tip=Vector(pts[-1]);nailpts=[tip+Vector((0,t*.025,.004*math.sin(t*math.pi))) for t in np.linspace(0,1,7)]
 tube('Worn hooked nail',nailpts,[.008*(1-t)+.001 for t in np.linspace(0,1,7)],nail,10)
 for crease in [.36,.56]:
  p=Vector(pts[int(crease*17)]);tube('Knuckle compression crease',[(p.x-.014,p.y,p.z-.015),(p.x,p.y-.002,p.z-.021),(p.x+.014,p.y,p.z-.015)],.0015,lining,6)
tube('Opposing thumb',[(-.065,.0,-.055),(-.11,.05,-.04),(-.10,.10,-.02),(-.085,.12,-.003)],[.026,.023,.014,.008],skin,14)
# Export by material with evaluated thickened geometry, keeping the source editable.
data={'groups':[]};deps=bpy.context.evaluated_depsgraph_get()
for name,objects in groups.items():
 parts={}
 for ob in objects:
  me=bpy.data.meshes.new_from_object(ob.evaluated_get(deps));me.transform(ob.matrix_world);me.calc_loop_triangles();m=ob.data.materials[0].name;p=parts.setdefault(m,{'name':name+'_'+m,'material':m,'positions':[],'normals':[],'uv':[],'triangles':[]});cache={};layer=me.uv_layers.active
  for tri in me.loop_triangles:
   for li in tri.loops:
    co=me.vertices[me.loops[li].vertex_index].co;n=me.corner_normals[li].vector;uv=layer.data[li].uv;key=tuple(round(float(x),6) for x in (*co,*n,*uv))
    if key not in cache:
     cache[key]=len(p['positions'])//3;p['positions'] += [round(co.x,6),round(co.z,6),round(-co.y,6)];p['normals'] += [round(n.x,6),round(n.z,6),round(-n.y,6)];p['uv'] += [round(float(x),6) for x in uv]
    p['triangles'].append(cache[key])
  bpy.data.meshes.remove(me)
 data['groups'].append({'name':name,'parts':list(parts.values())})
(ART/'Creature.meshdata.json').write_text(json.dumps(data,separators=(',',':')))
print('CREATURE_MESHES',[(g['name'],sum(len(p['triangles'])//3 for p in g['parts'])) for g in data['groups']],flush=True)
# Packed source and a neutral, low-angle tailoring review.
for o in groups['Foot']:o.hide_render=True
world=bpy.context.scene.world;world.use_nodes=True;world.node_tree.nodes.get('Background').inputs[0].default_value=(.12,.14,.16,1);world.node_tree.nodes.get('Background').inputs[1].default_value=.4
for loc,power,size,color in [((-3,-3,-4),500,4,(1,.89,.74)),((3,0,-2),350,3,(.72,.83,1)),((0,4,2),600,3,(1,.9,.8))]:
 l=bpy.data.lights.new('Softbox','AREA');l.energy=power;l.size=size;l.color=color;o=bpy.data.objects.new('Softbox',l);bpy.context.collection.objects.link(o);o.location=loc;o.rotation_euler=(Vector((0,.2,0))-o.location).to_track_quat('-Z','Y').to_euler()
c=bpy.data.cameras.new('Tailoring review');o=bpy.data.objects.new('Tailoring review',c);bpy.context.collection.objects.link(o);o.location=(2.0,-2.8,-3.7);o.rotation_euler=(Vector((0,.2,0))-o.location).to_track_quat('-Z','Y').to_euler();c.type='ORTHO';c.ortho_scale=3.15
sc=bpy.context.scene;sc.camera=o;sc.render.engine='CYCLES';sc.cycles.samples=32;sc.render.resolution_x=1500;sc.render.resolution_y=1200;sc.render.resolution_percentage=100;sc.view_settings.view_transform='AgX';sc.render.filepath=str(OUT/'Tailoring-review.png')
bpy.ops.wm.save_as_mainfile(filepath=str(OUT/'Professor-creature.blend'));bpy.ops.render.render(write_still=True)
