"""Fetch a small, fixed CC0 library from author-provided download links. No executable assets."""
from pathlib import Path
import json,subprocess,hashlib,time
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'ExternalSources/Design-2026-11-08';OUT.mkdir(parents=True,exist_ok=True)
MODELS=['desk_lamp_arm_01','painted_wooden_chair_02','book_encyclopedia_set_01','stationery_supplies','industrial_wall_lamp']
TEXTURES=['worn_plaster_wall','rusty_painted_metal']
index={}
for p in ['/private/tmp/study-polyhaven-models.json','/private/tmp/study-polyhaven-textures.json']:index.update(json.loads(Path(p).read_text()))
manifest=[]
def fetch(url,path,md5=None):
 path.parent.mkdir(parents=True,exist_ok=True)
 if not path.exists():subprocess.run(['curl','-fLsS','--retry','2','--max-time','100','-A','UnfinishedStudy/1.0',url,'-o',str(path)],check=True)
 if md5 and hashlib.md5(path.read_bytes()).hexdigest()!=md5:raise RuntimeError('Checksum mismatch: '+str(path))
 return path
for asset in MODELS+TEXTURES:
 meta=OUT/asset/'files.json';fetch('https://api.polyhaven.com/files/'+asset,meta);data=json.loads(meta.read_text());record={'id':asset,'page':'https://polyhaven.com/a/'+asset,'license':'CC0-1.0','authors':index[asset].get('authors'),'files':[]}
 if asset in MODELS:
  entry=data['gltf']['1k']['gltf'];files={asset+'.gltf':entry,**entry.get('include',{})}
 else:
  files={}
  for kind in ['Diffuse','nor_gl','Rough']:
   entry=data[kind]['1k'].get('jpg') or data[kind]['1k'].get('png');files[kind+Path(entry['url']).suffix]=entry
 for name,info in files.items():
  if info['size']>60e6:raise RuntimeError('Asset unexpectedly large')
  p=fetch(info['url'],OUT/asset/name,info.get('md5'));record['files'].append({'path':str(p.relative_to(ROOT)),'url':info['url'],'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
 manifest.append(record);print(asset,round(sum((ROOT/f['path']).stat().st_size for f in record['files'])/1e6,2),'MB',flush=True);time.sleep(.5)
for name,url,page,author in [
 ('sounds.zip','https://opengameart.org/sites/default/files/sounds_8.zip','https://opengameart.org/content/various-sound-effects','laleksic'),
 ('rain.wav','https://opengameart.org/sites/default/files/amb_rain_loop_1.wav','https://opengameart.org/content/amb-rain-loop-1','see source page'),
 ('tree_creak.flac','https://opengameart.org/sites/default/files/tree_creak.flac','https://opengameart.org/content/tree-creaking','Department64 / AntumDeluge')]:
 p=fetch(url,OUT/'Audio'/name);manifest.append({'id':name,'page':page,'license':'CC0-1.0','authors':author,'files':[{'path':str(p.relative_to(ROOT)),'url':url,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()}]});print(name,p.stat().st_size,flush=True)
(OUT/'manifest.json').write_text(json.dumps(manifest,indent=2))
