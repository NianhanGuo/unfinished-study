"""Create the 17 November Design revision without replacing earlier releases."""
from pathlib import Path
import hashlib
import json
import shutil
import time

p=Path(__file__).resolve().parents[1]
out=p.parent/'Mac-2026-11-17-DesignPolish'
out.mkdir(exist_ok=True)
checks=p/'Design-review-2026-11-17/Checks'
summary=json.loads((checks/'summary.json').read_text())
required=('designpolishqa','classmateqa','regression','designqa','jumpscareqa','creatureqa','designaudioqa','interfaceqa','menuqa')
assert all(k in summary and not summary[k]['failed'] for k in required)
latest=max(f.stat().st_mtime for f in (p/'Assets/Study/Scripts').rglob('*.cs'))
assert all((checks/(k+'.txt')).stat().st_mtime>latest for k in required), 'Runtime evidence is stale'
total=sum(summary[k]['passed'] for k in required)
(out/'QA-report.txt').write_text(f'Unfinished Study — Design presentation revision, 17 November 2026\n{total} fresh automated checks passed.\n\n'+
 '\n'.join(f'{k}: {summary[k]["passed"]} passed' for k in required)+
 '\n\nCoverage: in-room completion via real tasks; lights, grading mark, one-shot cues and return route; late capture rejection; character height, grounded gait, full critique and return; natural travel-driven footsteps; both chapters and capture presentations; notebook, shared menus, pause, controls and title clearance.\n'+
 'UI reviewed at 16:10, 16:9 and 4:3. Integration screenshots are actual game views. Character portraits use staged review lighting. Automated checks are not a manual full playthrough or a subjective audio review.\n')
shutil.copy2(p/'Design-polish-2026-11-17.md',out/'Changes.md')
for source in (p/'Assets/StreamingAssets').glob('*.txt'):
    shutil.copy2(source,out/source.name)
previous=p.parent/'Mac-2026-11-16-DesignAudio'
if (previous/'Plaster-cast-credits.md').exists():shutil.copy2(previous/'Plaster-cast-credits.md',out/'Plaster-cast-credits.md')
(out/'Read Me.txt').write_text('''UNFINISHED STUDY — Design presentation revision
17 November 2026

Open Unfinished Study.app. Universal macOS build for Apple Silicon and Intel.
Choose Drawing or Design from Assignments; either chapter is independently playable.

Drawing: WASD move, mouse look, SPACE / left mouse hold to draw. Look at a subject to memorize it. The lamp freezes skeletons.
Design: WASD move, SHIFT sprint, C / left CTRL crouch, E interact / hold to work, TAB sketchbook. ESC closes the sketchbook or pauses.

This version adds an in-room Design ending: a red grading mark, lights returning in sequence, and the professor retreating to his office before the final menu. The notebook is darker yellow paper with a short map legend. World-space task labels have been removed. Classmates are taller with revised healthy and injured gaits. Player steps and professor grips use new wood contact edits. The cover title is smaller and in the upper-left, and menus share the same visual style.

See Changes.md for details, QA-report.txt for verification scope, and the included credits for audio and art sources.
''')
shutil.copy2(p/'Design-review-2026-11-17/Audio/Movement-and-ending-preview.wav',out/'Audio-preview.wav')
for file,name in [('01-Compact-cover.png','Cover-preview.png'),('02-Aged-notebook.png','Notebook-preview.png'),('06-Lights-return.png','Ending-preview.png')]:
    shutil.copy2(p/'Design-review-2026-11-17/Integration'/file,out/name)
files=[]
for folder in ('Assets','Packages','ProjectSettings'):
    for f in sorted((p/folder).rglob('*')):
        if f.is_file():files.append(dict(path=str(f.relative_to(p)),bytes=f.stat().st_size,sha256=hashlib.sha256(f.read_bytes()).hexdigest()))
(out/'Source-manifest.json').write_text(json.dumps(dict(date='2026-11-17',files=files),indent=2))
command=p/'StudyCommand.txt';assert not command.exists()
start=time.time();command.write_text('build');print('BUILD QUEUED',total,'checks',len(files),'files',flush=True)
for _ in range(240):
    report=out/'Build-report.txt';result=p/'StudyCommand.result'
    if report.exists() and report.stat().st_mtime>start and result.stat().st_mtime>start and result.read_text()=='OK build':
        text=report.read_text();assert 'Result: Succeeded' in text and 'Errors: 0' in text
        print(text,flush=True);break
    time.sleep(1)
else:raise RuntimeError('Build did not finish')
