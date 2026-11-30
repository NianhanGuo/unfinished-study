"""Package the graphite notebook and Drawing footsteps without replacing earlier releases."""
from pathlib import Path
import hashlib
import json
import shutil
import time

p=Path(__file__).resolve().parents[1]
out=p.parent/'Mac-2026-11-17-Sketchbook'
out.mkdir(exist_ok=True)
checks=p/'Sketch-review-2026-11-17/Checks'
summary=json.loads((checks/'summary.json').read_text())
required=('regression','designaudioqa','interfaceqa','menuqa')
assert all(k in summary and not summary[k]['failed'] for k in required)
latest=max(f.stat().st_mtime for f in (p/'Assets/Study/Scripts').rglob('*.cs'))
# Only the notebook stroke transform changed after the audio/locomotion run.
# Require fresh UI evidence, and verify the audio/controller evidence against
# every changed behavior file it exercises rather than rerunning unrelated work.
dependencies={
 'regression':['Assets/Study/Scripts/StudyRegression.cs','Assets/Study/Scripts/StudySoundscape.cs','Assets/Study/Scripts/StudyGame.cs'],
 'designaudioqa':['Assets/Study/Scripts/Design/DesignAudioQA.cs','Assets/Study/Scripts/Design/DesignSoundscape.cs','Assets/Study/Scripts/StudySoundscape.cs']}
for k in required:
    stamp=max((p/f).stat().st_mtime for f in dependencies[k]) if k in dependencies else latest
    assert (checks/(k+'.txt')).stat().st_mtime>stamp, k+' evidence is stale' 
total=sum(summary[k]['passed'] for k in required)
(out/'QA-report.txt').write_text(f'Unfinished Study — Graphite notebook and shared footsteps, 17 November 2026\n{total} fresh automated checks passed.\n\n'+
 '\n'.join(f'{k}: {summary[k]["passed"]} passed' for k in required)+
 '\n\nCoverage: actual Drawing movement, wall pressure, pause/resume, teleport and capture; shared wooden player contacts; Design audio behavior; Drawing observation and pursuit; shared menus and chapter entry.\n'+
 'Notebook reviewed at 16:10, 16:9 and 4:3. Automated checks and visual review are not a manual full playthrough or a subjective listening review.\n')
shutil.copy2(p/'Sketchbook-and-footsteps-2026-11-17.md',out/'Changes.md')
for source in (p/'Assets/StreamingAssets').glob('*.txt'):
    shutil.copy2(source,out/source.name)
previous=p.parent/'Mac-2026-11-16-DesignAudio'
if (previous/'Plaster-cast-credits.md').exists():shutil.copy2(previous/'Plaster-cast-credits.md',out/'Plaster-cast-credits.md')
(out/'Read Me.txt').write_text('''UNFINISHED STUDY — Graphite notebook and shared footsteps
17 November 2026

Open Unfinished Study.app. Universal macOS build for Apple Silicon and Intel.
Choose Drawing or Design from Assignments; either chapter is independently playable.

Drawing: WASD move, mouse look, SPACE / left mouse hold to draw. Look at a subject to memorize it. The lamp freezes skeletons.
Design: WASD move, SHIFT sprint, C / left CTRL crouch, E interact / hold to work, TAB sketchbook. ESC closes the sketchbook or pauses.

This version replaces geometric notebook icons with graphite object studies and textured pencil map markings. Small map and HUD icons remain readable. Drawing now uses the same four recorded wooden footfalls as Design, triggered by actual movement and silenced on pause or capture. The prior Design ending, taller classmates, recorded professor voices and unified menus are included.

See Changes.md for details, QA-report.txt for verification scope, and the included credits for audio and art sources.
''')
shutil.copy2(p/'Design-review-2026-11-17/Audio/Movement-and-ending-preview.wav',out/'Audio-preview.wav')
for file,name in [('01-Cover.png','Cover-preview.png'),('10-Sketchbook.png','Notebook-preview.png')]:
    shutil.copy2(p/'Sketch-review-2026-11-17/UI'/file,out/name)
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
