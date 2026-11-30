"""Serialize editor review commands and retain only fresh, completed evidence."""
from pathlib import Path
import json, time, shutil
p=Path(__file__).resolve().parents[1]
out=p/'Character-review-2026-11-18/Checks';out.mkdir(parents=True,exist_ok=True)
command=p/'StudyCommand.txt'
def queue(value):
    deadline=time.time()+30
    while command.exists() and time.time()<deadline: time.sleep(.5)
    assert not command.exists(), 'Editor command is still pending'
    command.write_text(value)
queue('refresh')
latest=max(f.stat().st_mtime for f in (p/'Assets/Study/Scripts').rglob('*.cs'))
latest_editor=max(f.stat().st_mtime for f in (p/'Assets/Study/Editor').rglob('*.cs'))
deadline=time.time()+50
while time.time()<deadline:
    if not command.exists() and all((p/f'Library/ScriptAssemblies/{assembly}.dll').stat().st_mtime>stamp for assembly,stamp in (('Assembly-CSharp',latest),('Assembly-CSharp-Editor',latest_editor))):break
    time.sleep(.5)
assert (p/'Library/ScriptAssemblies/Assembly-CSharp.dll').stat().st_mtime>latest,'Compilation did not finish'
checks=[('characterrefineqa','Character-review-2026-11-18/Contact/results.txt'),('designpolishqa','Character-review-2026-11-18/Integration/results.txt'),('classmateqa','Character-review-2026-11-18/Classmates/results.txt'),('roomqa','Environment-review-2026-11-16/results.txt'),('regression','StudyRegression.results'),('designqa','DesignQA-output/results.txt'),('jumpscareqa','JumpscareQA-output/results.txt'),('creatureqa','Character-review-2026-11-18/Professor/results.txt'),('designaudioqa','DesignAudioQA-output/results.txt'),('interfaceqa','Character-review-2026-11-18/UI/results.txt'),('menuqa','MenuQA-output/results.txt')]
import sys
if len(sys.argv)>1:checks=[c for c in checks if c[0] in sys.argv[1:]]
summary=json.loads((out/'summary.json').read_text()) if (out/'summary.json').exists() else {}
for name,file in checks:
    started=time.time();queue(name);print('START',name,flush=True)
    result=p/file;deadline=started+360
    while time.time()<deadline:
        if result.exists() and result.stat().st_mtime>=started:
            text=result.read_text()
            if text.rstrip().endswith('DONE'):break
        time.sleep(1)
    else: raise RuntimeError(f'{name} did not finish')
    shutil.copy2(result,out/(name+'.txt'))
    summary[name]={'passed':sum(x.startswith('PASS ') for x in text.splitlines()),'failed':[x for x in text.splitlines() if x.startswith('FAIL ')]}
    (out/'summary.json').write_text(json.dumps(summary,indent=2))
    print('FINISHED',name,summary[name],flush=True)
    if summary[name]['failed']:raise RuntimeError(name+' reported failures')
    time.sleep(2)
print('DONE',sum(v['passed'] for v in summary.values()),flush=True)
