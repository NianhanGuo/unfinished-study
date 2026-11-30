"""Adapt Rico Cilliers' CC0 bust into a matte classroom plaster cast.
Run in isolated Blender background mode. Retain source UVs and anatomical carving.
"""
import bpy,json,math,shutil
from pathlib import Path
from mathutils import Vector
ROOT=Path(__file__).resolve().parents[1];SRC=ROOT/'ExternalSources/PlasterBust-2026-11-10';OUT=ROOT/'Assets/Study/ArtPlasterBust';EDIT=ROOT/'Blender/PlasterBust'
OUT.mkdir(parents=True,exist_ok=True);EDIT.mkdir(parents=True,exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(SRC/'marble_bust_01.gltf'))
objects=[o for o in bpy.context.scene.objects if o.type=='MESH']
points=[o.matrix_world@Vector(c) for o in objects for c in o.bound_box]
lo=Vector(tuple(min(p[i] for p in points) for i in range(3)));hi=Vector(tuple(max(p[i] for p in points) for i in range(3)));scale=.86/(hi.z-lo.z);offset=Vector(((lo.x+hi.x)/2,(lo.y+hi.y)/2,lo.z))
normal=bpy.data.images.load(str(SRC/'textures/marble_bust_01_nor_gl_2k.jpg'));normal.colorspace_settings.name='Non-Color'
ao=bpy.data.images.load(str(SRC/'textures/occlusion.jpg'));ao.colorspace_settings.name='Non-Color'
mat=bpy.data.materials.new('Classroom cast / chalk, pores and recess dust');mat.use_nodes=True
nodes=mat.node_tree.nodes;links=mat.node_tree.links;bs=next(n for n in nodes if n.type=='BSDF_PRINCIPLED');bs.inputs['Base Color'].default_value=(.73,.71,.65,1);bs.inputs['Roughness'].default_value=.94
tex=nodes.new('ShaderNodeTexImage');tex.image=normal;nm=nodes.new('ShaderNodeNormalMap');nm.inputs['Strength'].default_value=.62;links.new(tex.outputs['Color'],nm.inputs['Color'])
noise=nodes.new('ShaderNodeTexNoise');noise.inputs['Scale'].default_value=180;noise.inputs['Detail'].default_value=2
bump=nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.12;bump.inputs['Distance'].default_value=.001;links.new(noise.outputs['Fac'],bump.inputs['Height']);links.new(nm.outputs['Normal'],bump.inputs['Normal']);links.new(bump.outputs['Normal'],bs.inputs['Normal'])
aot=nodes.new('ShaderNodeTexImage');aot.image=ao;mix=nodes.new('ShaderNodeMixRGB');mix.blend_type='MULTIPLY';mix.inputs[0].default_value=.35;mix.inputs[1].default_value=(.73,.71,.65,1);links.new(aot.outputs['Color'],mix.inputs[2]);links.new(mix.outputs['Color'],bs.inputs['Base Color'])
parts=[]
for ob in objects:
 ob.data.transform(ob.matrix_world);ob.matrix_world.identity()
 for v in ob.data.vertices:v.co=(v.co-offset)*scale
 ob.data.update();bpy.context.view_layer.objects.active=ob
 # Preserve the face and hair carving. Restrained lower-rim chips alter real geometry.
 for v in ob.data.vertices:
  p=v.co;edge=max(0,1-p.z/.13)
  if edge:
   a=math.atan2(p.y,p.x);chip=max(0,1-abs(math.atan2(math.sin(a+2.35),math.cos(a+2.35)))/.13)
   if chip>0:v.co-=v.normal*(.010*edge*chip)
  # Small handmade casting unevenness, not uniform coarse damage.
  v.co+=v.normal*(.00035*math.sin(p.x*97+p.z*13)*math.sin(p.y*91-p.z*17))
 ob.data.update();ob.name='Classical plaster cast / repaired silhouette';ob.data.materials.clear();ob.data.materials.append(mat)
 for poly in ob.data.polygons:poly.use_smooth=True
 deps=bpy.context.evaluated_depsgraph_get();me=bpy.data.meshes.new_from_object(ob.evaluated_get(deps));me.calc_loop_triangles();uv=me.uv_layers.active
 part={'name':'PlasterPortrait','positions':[],'normals':[],'uv':[],'triangles':[]};cache={}
 for tri in me.loop_triangles:
  for li in tri.loops:
   p=me.vertices[me.loops[li].vertex_index].co;n=me.corner_normals[li].vector;t=uv.data[li].uv;key=tuple(round(float(x),6) for x in (*p,*n,*t))
   if key not in cache:
    cache[key]=len(part['positions'])//3;part['positions'] += [round(p.x,6),round(p.z,6),round(-p.y,6)];part['normals'] += [round(n.x,6),round(n.z,6),round(-n.y,6)];part['uv'] += [round(t.x,6),round(t.y,6)]
   part['triangles'].append(cache[key])
 parts.append(part);bpy.data.meshes.remove(me)
(OUT/'Bust.meshdata.json').write_text(json.dumps({'parts':parts},separators=(',',':')))
shutil.copy2(SRC/'textures/marble_bust_01_nor_gl_2k.jpg',OUT/'Plaster_normal.jpg');shutil.copy2(SRC/'textures/occlusion.jpg',OUT/'Plaster_occlusion.jpg')
# Neutral portrait lighting is review-only, not part of the exported asset.
world=bpy.data.worlds.new('Neutral gallery');world.use_nodes=True;next(n for n in world.node_tree.nodes if n.type=='BACKGROUND').inputs[0].default_value=(.045,.055,.065,1);bpy.context.scene.world=world
for name,loc,power,size in [('Key',(-1.3,-1.4,1.8),110,1.0),('Rim',(.8,.6,1.2),85,.7),('Fill',(1.1,-.8,.7),25,.9)]:
 d=bpy.data.lights.new(name,'AREA');d.energy=power;d.shape='DISK';d.size=size;o=bpy.data.objects.new(name,d);bpy.context.collection.objects.link(o);o.location=loc;o.rotation_euler=(Vector((0,0,.45))-o.location).to_track_quat('-Z','Y').to_euler()
d=bpy.data.cameras.new('Cast review camera');cam=bpy.data.objects.new('Cast review camera',d);bpy.context.collection.objects.link(cam);cam.location=(1.05,-2.2,1.02);cam.rotation_euler=(Vector((0,0,.45))-cam.location).to_track_quat('-Z','Y').to_euler();d.type='ORTHO';d.ortho_scale=1.05
sc=bpy.context.scene;sc.camera=cam;sc.render.engine='CYCLES';sc.cycles.samples=24;sc.cycles.use_denoising=True;sc.render.resolution_x=900;sc.render.resolution_y=1000;sc.render.resolution_percentage=100;sc.render.image_settings.file_format='PNG';sc.render.film_transparent=False
bpy.ops.file.pack_all();bpy.ops.wm.save_as_mainfile(filepath=str(EDIT/'Plaster-cast.blend'),compress=True)
sc.render.filepath=str(EDIT/'Plaster-cast-review.png');bpy.ops.render.render(write_still=True)
print('PLASTER_CAST_BUILT',sum(len(p['triangles'])//3 for p in parts),'triangles',.86,'metres',flush=True)
