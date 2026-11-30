from pathlib import Path
import json,shutil
import numpy as np
from PIL import Image
ROOT=Path(__file__).resolve().parents[1];OUT=ROOT/'Assets/Study/ArtDesignLibrary';data=json.loads((OUT/'Library.meshdata.json').read_text())
for group in data['groups']:
 source=ROOT/'ExternalSources/Design-2026-11-08'/group['name']
 gltf=json.loads((source/(group['name']+'.gltf')).read_text())
 def original_texture(info):
  if not info:return ''
  uri=gltf['images'][gltf['textures'][info['index']]['source']]['uri']
  return str((source/uri).relative_to(ROOT))
 for m in group['materials']:
  raw=next(v for v in gltf['materials'] if v['name']==m['name']);pbr=raw.get('pbrMetallicRoughness',{})
  # Resolve original maps each time; packed Unity maps are never packed a second time.
  m['base']=original_texture(pbr.get('baseColorTexture'));m['normal']=original_texture(raw.get('normalTexture'))
  m['packed']=original_texture(pbr.get('metallicRoughnessTexture'));m['emission']=original_texture(raw.get('emissiveTexture'))
  folder=OUT/group['name'];folder.mkdir(parents=True,exist_ok=True)
  for key in ['base','normal','emission']:
   if m[key]:
    path=ROOT/m[key];dest=folder/(m['name']+'_'+key+path.suffix);shutil.copy2(path,dest);m[key]=str(dest.relative_to(ROOT))
  if m['packed']:
   a=np.asarray(Image.open(ROOT/m['packed']).convert('RGB'))
   smooth=np.empty((*a.shape[:2],4),dtype=np.uint8);smooth[:,:,:3]=(a[:,:,2:3].astype(float)*m['metallic']).astype(np.uint8);smooth[:,:,3]=255-(a[:,:,1].astype(float)*m['roughness']).astype(np.uint8)
   dest=folder/(m['name']+'_surface.png');Image.fromarray(smooth).save(dest);m['packed']=str(dest.relative_to(ROOT))
   dest=folder/(m['name']+'_occlusion.png');Image.fromarray(np.full(a.shape[:2],255,dtype=np.uint8) if 'paper' in m['name'] else a[:,:,0]).save(dest);m['occlusion']=str(dest.relative_to(ROOT))
for name in ['worn_plaster_wall','rusty_painted_metal']:
 folder=OUT/name;folder.mkdir(parents=True,exist_ok=True);src=ROOT/'ExternalSources/Design-2026-11-08'/name
 for old,new in [('Diffuse.jpg','base.jpg'),('nor_gl.jpg','normal.jpg'),('Rough.jpg','rough.jpg')]:shutil.copy2(src/old,folder/new)
 a=np.asarray(Image.open(folder/'rough.jpg').convert('L'));s=np.zeros((*a.shape,4),dtype=np.uint8);s[:,:,3]=255-a
 Image.fromarray(s).save(folder/'surface.png')
(OUT/'Library.meshdata.json').write_text(json.dumps(data,separators=(',',':')))
print('Packed Unity albedo, normal, metallic/smoothness and occlusion maps')
