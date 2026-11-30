"""Download a fixed CC0 source set; verify published hashes and retain provenance."""
from pathlib import Path
import json,subprocess,hashlib
ROOT=Path(__file__).resolve().parents[1];out=ROOT/'ExternalSources/PlasterBust-2026-11-10'
data=json.loads((out/'files.json').read_text());entry=data['gltf']['2k']['gltf']
files={'marble_bust_01.gltf':entry,**entry['include'],'textures/occlusion.jpg':data['AO']['2k']['jpg']};manifest=[]
for name,info in files.items():
 path=out/name;path.parent.mkdir(parents=True,exist_ok=True)
 if not path.exists():subprocess.run(['curl','-fLsS','--retry','2','--max-time','60','-A','UnfinishedStudy/1.0',info['url'],'-o',str(path)],check=True)
 raw=path.read_bytes()
 if hashlib.md5(raw).hexdigest()!=info['md5']:raise RuntimeError('Source checksum mismatch: '+name)
 manifest.append({'path':name,'url':info['url'],'sha256':hashlib.sha256(raw).hexdigest()})
 print(name,len(raw),flush=True)
(out/'manifest.json').write_text(json.dumps({'asset':'Marble Bust 01','author':'Rico Cilliers','source':'https://polyhaven.com/a/marble_bust_01','license':'CC0-1.0','files':manifest},indent=2))
