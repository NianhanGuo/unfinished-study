"""Run in Blender background: convert the fixed CC0 glTF library into Unity-ready mesh data."""
import bpy,json,math
from pathlib import Path
from mathutils import Vector
ROOT=Path(__file__).resolve().parents[1];SRC=ROOT/'ExternalSources/Design-2026-11-08';OUT=ROOT/'Assets/Study/ArtDesignLibrary';OUT.mkdir(parents=True,exist_ok=True)
groups=[]
for asset in ['desk_lamp_arm_01','painted_wooden_chair_02','book_encyclopedia_set_01','stationery_supplies','industrial_wall_lamp']:
 bpy.ops.wm.read_factory_settings(use_empty=True)
 path=SRC/asset/(asset+'.gltf');doc=json.loads(path.read_text());bpy.ops.import_scene.gltf(filepath=str(path))
 objects=[o for o in bpy.context.scene.objects if o.type=='MESH']
 if asset=='book_encyclopedia_set_01':
  for ob in objects:
   mod=ob.modifiers.new('Game distance budget','DECIMATE');mod.ratio=.22
 if asset=='stationery_supplies':
  # The source is a display arrangement: ground every separate item for a real desk.
  tool_index=0
  for ob in objects:
   corners=[ob.matrix_world@Vector(c) for c in ob.bound_box]
   bottom=min(c.z for c in corners);height=max(c.z for c in corners)-bottom
   ob.location.z-=bottom
   if height<.035 and max(ob.dimensions.x,ob.dimensions.y)>.08:
    ob.location.y+=tool_index*.026-.075
    ob.rotation_euler.z+=math.sin(tool_index*1.7)*.08
    tool_index+=1
  bpy.context.view_layer.update()
 points=[o.matrix_world@Vector(c) for o in objects for c in o.bound_box]
 lo=Vector(tuple(min(p[i] for p in points) for i in range(3)));hi=Vector(tuple(max(p[i] for p in points) for i in range(3)));offset=Vector(((lo.x+hi.x)/2,(lo.y+hi.y)/2,lo.z))
 if asset=='desk_lamp_arm_01':
  low=[ob.matrix_world@v.co for ob in objects for v in ob.data.vertices if (ob.matrix_world@v.co).z<lo.z+.025]
  offset.x=sum(p.x for p in low)/len(low);offset.y=sum(p.y for p in low)/len(low)
 material_records=[]
 def tex(info):
  if not info:return ''
  uri=doc['images'][doc['textures'][info['index']]['source']]['uri'];return str((SRC/asset/uri).relative_to(ROOT))
 for m in doc['materials']:
  pbr=m.get('pbrMetallicRoughness',{});material_records.append({'name':m['name'],'base':tex(pbr.get('baseColorTexture')),'normal':tex(m.get('normalTexture')),'packed':tex(pbr.get('metallicRoughnessTexture')),'emission':tex(m.get('emissiveTexture')),'emissionColor':m.get('emissiveFactor',[0,0,0]),'color':pbr.get('baseColorFactor',[1,1,1,1]),'metallic':pbr.get('metallicFactor',1),'roughness':pbr.get('roughnessFactor',1),'alpha':m.get('alphaMode','OPAQUE')})
 parts={};deps=bpy.context.evaluated_depsgraph_get()
 for ob in objects:
  me=bpy.data.meshes.new_from_object(ob.evaluated_get(deps));me.transform(ob.matrix_world);me.calc_loop_triangles();layer=me.uv_layers.active
  for tri in me.loop_triangles:
   mat=me.materials[tri.material_index].name;part=parts.setdefault(mat,{'name':asset+'_'+mat,'material':mat,'positions':[],'normals':[],'uv':[],'triangles':[],'cache':{}})
   for li in tri.loops:
    p=me.vertices[me.loops[li].vertex_index].co-offset;n=me.corner_normals[li].vector;uv=layer.data[li].uv if layer else (0,0);key=tuple(round(float(q),6) for q in (*p,*n,*uv))
    if key not in part['cache']:
     part['cache'][key]=len(part['positions'])//3;part['positions'] += [round(p.x,6),round(p.z,6),round(-p.y,6)];part['normals'] += [round(n.x,6),round(n.z,6),round(-n.y,6)];part['uv'] += [round(float(uv[0]),6),round(float(uv[1]),6)]
    part['triangles'].append(part['cache'][key])
  bpy.data.meshes.remove(me)
 for part in parts.values():del part['cache']
 groups.append({'name':asset,'parts':list(parts.values()),'materials':material_records})
 print('CONVERTED',asset,'size',list(hi-lo),'tris',sum(len(p['triangles'])//3 for p in parts.values()),flush=True)
(OUT/'Library.meshdata.json').write_text(json.dumps({'groups':groups},separators=(',',':')))
