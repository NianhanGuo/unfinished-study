"""Preserve earlier releases and package the verified tailoring samples."""
from pathlib import Path
import hashlib
import json
import shutil
import time

p = Path(__file__).resolve().parents[1]
out = p.parent / 'Mac-2026-11-22-Tailoring'
out.mkdir(exist_ok=True)
review = p / 'Character-review-2026-11-18'
checks = review / 'Checks'
summary = json.loads((checks / 'summary.json').read_text())
required = ('characterrefineqa', 'designpolishqa', 'classmateqa', 'creatureqa',
            'designqa', 'jumpscareqa', 'roomqa')
latest_runtime = max(f.stat().st_mtime for f in (p / 'Assets/Study/Scripts').rglob('*.cs'))
for name in required:
    assert name in summary and not summary[name]['failed'], name
    report = checks / (name + '.txt')
    deps = {
        'classmateqa': ['Assets/Study/Scripts/Design/DesignStudent.cs', 'Assets/Study/Scripts/StudyClassmateQA.cs', 'Assets/Study/ArtClassmates/Student0.meshdata.json', 'Assets/Study/ArtClassmates/Student1.meshdata.json', 'Assets/Study/ArtClassmates/Student2.meshdata.json'],
        'roomqa': ['Assets/Study/Scripts/StudyRoomPatina.cs', 'Assets/Study/Resources/SurfaceRelief.shader', 'Assets/Study/Scripts/Design/DesignRefinement.cs', 'Assets/Study/Scripts/StudySurfaceRelief.cs']
    }.get(name)
    stamp = max((p / f).stat().st_mtime for f in deps) if deps else latest_runtime
    assert report.stat().st_mtime > stamp, name + ' evidence is stale'
    assert report.read_text().rstrip().endswith('DONE'), name + ' did not finish'
neck_assets = ('Assets/Study/Resources/ProfessorNeckSkin.shader',
               'Assets/Study/Resources/ProfessorRefined/NeckSkin.mat',
               'Assets/Study/ArtProfessorCreature/Neck_Albedo.png')
for name in ('characterrefineqa', 'creatureqa'):
    assert (checks / (name + '.txt')).stat().st_mtime > max((p / f).stat().st_mtime for f in neck_assets)
total = sum(summary[name]['passed'] for name in required)
(out / 'QA-report.txt').write_text(
    f'Unfinished Study — Tailoring and material samples, 22 November 2026\n{total} automated checks passed.\n\n' +
    '\n'.join(f'{name}: {summary[name]["passed"]} passed' for name in required) +
    '\n\nCoverage: head/neck contact across 120 geometric samples; two-impact critique, desk bracing, dropped-model collision and interruption; healthy/injured gait; tasks and ending; capture sequences; audio state; menus and chapter entry.\n' +
    'Game-engine character closeups, injured gait frames, professor contact and workshop renders were visually reviewed. These checks are not a complete manual playthrough or a subjective listening review. Character refinement remains in development.\n')
shutil.copy2(p / 'Art-refinement-2026-11-22/Changes.md', out / 'Changes.md')
for source in (p / 'Assets/StreamingAssets').glob('*.txt'):
    shutil.copy2(source, out / source.name)
plaster = p.parent / 'Mac-2026-11-16-DesignAudio/Plaster-cast-credits.md'
if plaster.exists():
    shutil.copy2(plaster, out / plaster.name)
(out / 'Read Me.txt').write_text('''UNFINISHED STUDY — Tailoring and material samples
22 November 2026

Open Unfinished Study.app. Universal macOS build for Apple Silicon and Intel.
Choose Drawing or Design from Assignments; either chapter is independently playable.

Drawing: WASD move, mouse aim the lamp, SPACE / left mouse hold to draw. Release and look at a subject to memorize it. The lamp freezes skeletons.
Design: WASD move, SHIFT sprint, C / left CTRL crouch, E interact / hold to work, TAB sketchbook. ESC closes the sketchbook or pauses.

This version refines the professor sleeve silhouette, tailored torso, woven material and tight neck bends; replaces classmates floating collar panels with a rolled collar; and corrects the injured guarding hand. The central making desk receives localized edge/working-area wear and visible joinery. Grazing window light reveals ceiling contacts. Earlier blood-red PNG UI, torn notebook, recorded audio and both independently playable chapters remain included.

See Changes.md for details, QA-report.txt for verification scope, and the included credits for audio and art sources.
''')
for source, name in (
    ('Professor/05-Neutral-material-review.png', 'Professor-inspection-preview.png'),
    ('Classmates/05-Injured-walk-48.png', 'Injured-pose-preview.png'),
    ('Contact/Critique-3-6.05.png', 'Critique-preview.png'),
    ('Classmates/02-Face-and-cloth-detail.png', 'Classmate-detail.png')):
    shutil.copy2(review / source, out / name)
shutil.copy2(p / 'Environment-review-2026-11-16/09-Design-making-desk.png', out / 'Workbench-preview.png')
files = []
for folder in ('Assets', 'Packages', 'ProjectSettings'):
    for f in sorted((p / folder).rglob('*')):
        if f.is_file():
            files.append(dict(path=str(f.relative_to(p)), bytes=f.stat().st_size,
                              sha256=hashlib.sha256(f.read_bytes()).hexdigest()))
(out / 'Source-manifest.json').write_text(json.dumps(dict(date='2026-11-22', files=files), indent=2))
command = p / 'StudyCommand.txt'
assert not command.exists(), 'Editor command is still pending'
start = time.time()
command.write_text('build')
print('BUILD QUEUED', total, 'checks', len(files), 'files', flush=True)
for _ in range(240):
    report = out / 'Build-report.txt'
    result = p / 'StudyCommand.result'
    if report.exists() and report.stat().st_mtime > start and result.stat().st_mtime > start and result.read_text() == 'OK build':
        text = report.read_text()
        assert 'Result: Succeeded' in text and 'Errors: 0' in text, text
        print(text, flush=True)
        break
    time.sleep(1)
else:
    raise RuntimeError('Build did not finish')
