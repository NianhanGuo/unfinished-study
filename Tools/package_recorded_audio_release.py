"""Build the recorded-audio revision from fresh Unity runtime checks."""
from pathlib import Path
import hashlib
import json
import shutil
import time

p = Path(__file__).resolve().parents[1]
out = p.parent / 'Mac-2026-11-16-DesignAudio'
out.mkdir(exist_ok=True)
checks = p / 'Audio-review-2026-11-16/Checks'
summary = json.loads((checks/'summary.json').read_text())
required = ('designqa', 'jumpscareqa', 'designaudioqa')
assert all(k in summary and not summary[k]['failed'] for k in required)
latest_runtime = max(f.stat().st_mtime for f in (p/'Assets/Study/Scripts').rglob('*.cs'))
latest_audio = max(f.stat().st_mtime for f in (p/'Assets/Study/Resources/DesignAudio').glob('*.wav'))
assert all((checks/(k+'.txt')).stat().st_mtime > max(latest_runtime,latest_audio) for k in required), 'Runtime evidence is stale'
total = sum(summary[k]['passed'] for k in required)
(out/'QA-report.txt').write_text(
    f'Unfinished Study — recorded Design audio revision, 16 November 2026\n'
    f'{total} fresh automated runtime checks passed.\n\n' +
    '\n'.join(f'{k}: {summary[k]["passed"]} passed' for k in required) +
    '\n\nCoverage: Design tasks and stealth; both capture presentations; recorded clip loading, '
    'head placement, wall occlusion, voice replacement, chase spacing, pause/resume, '
    'chair position and duplicate prevention, completion/capture silence, sampled listener headroom.\n'
    'These are automated checks, not a manual full playthrough or subjective audio review.\n')
shutil.copy2(p/'Design-recorded-audio-2026-11-16.md',out/'Changes.md')
shutil.copy2(p.parent/'Mac-2026-11-16-Weathered/Read Me.txt',out/'Read Me.txt')
for name in ('ThirdPartyNotices.txt','DesignAssetCredits.txt','DesignRecordedAudioCredits.txt','ClassmateCredits.txt'):
    shutil.copy2(p/'Assets/StreamingAssets'/name,out/name)
shutil.copy2(p/'Audio-review-2026-11-16/Design-recorded-audio-preview.wav',out/'Audio-preview.wav')
shutil.copy2(p/'Audio-review-2026-11-16/preview-timeline.json',out/'Audio-preview-timeline.json')
manifest=[]
for directory in ('Assets','Packages','ProjectSettings'):
    for f in sorted((p/directory).rglob('*')):
        if f.is_file():
            manifest.append(dict(path=str(f.relative_to(p)),bytes=f.stat().st_size,sha256=hashlib.sha256(f.read_bytes()).hexdigest()))
(out/'Source-manifest.json').write_text(json.dumps(dict(date='2026-11-16',files=manifest),indent=2))
command=p/'StudyCommand.txt'
assert not command.exists(), 'Editor command pending'
started=time.time();command.write_text('build')
print('BUILD QUEUED',total,'fresh checks',len(manifest),'source files',flush=True)
for _ in range(240):
    report=out/'Build-report.txt';result=p/'StudyCommand.result'
    if report.exists() and report.stat().st_mtime>started and result.stat().st_mtime>started and result.read_text()=='OK build':
        text=report.read_text()
        assert 'Result: Succeeded' in text and 'Errors: 0' in text
        print(text,flush=True)
        break
    time.sleep(1)
else:
    raise RuntimeError('Build did not finish')
