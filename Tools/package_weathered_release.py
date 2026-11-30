"""Prepare a source-matched build from fresh review evidence; package after startup QA."""
from pathlib import Path
import json, hashlib, time, shutil
p=Path(__file__).resolve().parents[1];out=p.parent/'Mac-2026-11-16-Weathered'
summary=json.loads((p/'Environment-review-2026-11-16/Checks/summary.json').read_text())
required=['roomqa','regression','designqa','jumpscareqa','creatureqa','designaudioqa','interfaceqa','menuqa']
assert all(k in summary and not summary[k]['failed'] for k in required), 'A check is missing or failed'
count=sum(summary[k]['passed'] for k in required)
report='Unfinished Study — 16 November 2026\n'+str(count)+' automated editor checks passed.\n\n'
for name in required:report+=name+': '+str(summary[name]['passed'])+' passed\n'
report+='\nCoverage: both assignments, observation/light defense, tasks/navigation/cover, harder enemy capture and evasion, faster gait support, voiced state transitions/occlusion/pause, shared menu states, and cover-title clearance.\n\nUI rendered at 1440x900, 1920x1080 and 1024x768. Room images are staged production-camera views; UI images are actual game view captures. These checks are not a full manual playthrough, a subjective horror rating, or a performance benchmark.\n'
(out/'QA-report.txt').write_text(report)
shutil.copy2(p/'Environment-and-balance-2026-11-16.md',out/'Changes.md')
files=[]
for directory in ('Assets','Packages','ProjectSettings'):
 for f in sorted((p/directory).rglob('*')):
  if f.is_file():files.append({'path':str(f.relative_to(p)),'bytes':f.stat().st_size,'sha256':hashlib.sha256(f.read_bytes()).hexdigest()})
(out/'Source-manifest.json').write_text(json.dumps({'date':'2026-11-16','project':str(p),'files':files},indent=2))
c=p/'StudyCommand.txt';assert not c.exists();start=time.time();c.write_text('build');print('BUILD QUEUED',count,'checks',len(files),'source files',flush=True)
for _ in range(240):
 report=out/'Build-report.txt';result=p/'StudyCommand.result'
 if report.exists() and report.stat().st_mtime>start and result.stat().st_mtime>start and result.read_text()=='OK build':
  text=report.read_text();assert 'Result: Succeeded' in text and 'Errors: 0' in text;print(text,flush=True);break
 time.sleep(1)
else:raise RuntimeError('Build did not finish')
