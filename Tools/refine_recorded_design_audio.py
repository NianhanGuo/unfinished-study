"""Design audio, 16 Nov 2026: CC0 vocal performances and tactile Foley.

Requires numpy + soundfile. Originals and the preceding game mix are retained.
Source/licence details: ExternalSources/DesignAudio-2026-11-16/CREDITS.md.
"""
from pathlib import Path
import hashlib
import json
import shutil
import numpy as np
import soundfile as sf

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / 'ExternalSources/DesignAudio-2026-11-16'
OUT = ROOT / 'Assets/Study/Resources/DesignAudio'
BACK = SRC / 'Before'
REVIEW = ROOT / 'Audio-review-2026-11-16'
for folder in (BACK, REVIEW):
    folder.mkdir(parents=True, exist_ok=True)
SR = 44100
report = {}

def read(path, rate=1):
    x, sr = sf.read(path, dtype='float64')
    if x.ndim > 1:
        x = x.mean(axis=1)
    # All selected recordings are already at or above the output sample rate;
    # selected voice rates only slow playback. Filtering precedes any speed-up.
    x -= x.mean()
    if rate != 1 or sr != SR:
        at = np.arange(int(len(x) * SR / (sr * rate))) * sr * rate / SR
        x = np.interp(at, np.arange(len(x)), x)
    return x

def band(x, low, high):
    # Pad the transform so filtering cannot wrap the tail into the attack.
    pad = SR // 4
    y = np.pad(x, (pad, pad))
    f = np.fft.rfftfreq(len(y), 1 / SR)
    curve = (1 - np.exp(-(f / low) ** 4)) * np.exp(-(f / high) ** 4)
    return np.fft.irfft(np.fft.rfft(y) * curve, n=len(y))[pad:-pad]

def unit(x):
    return x / max(float(np.max(np.abs(x))), 1e-8)

def active(x):
    size = 441
    energy = np.array([np.sqrt(np.mean(x[a:a+size]**2)) for a in range(0, len(x), size)])
    ids = np.flatnonzero(energy > energy.max() * .08)
    if not len(ids):
        raise ValueError('Silent source')
    return x[max(0, ids[0]*size-1323):min(len(x), (ids[-1]+1)*size+2205)]

def fades(x, attack=.014, release=.055):
    x = x.copy()
    a, b = min(round(attack*SR), len(x)//3), min(round(release*SR), len(x)//3)
    x[:a] *= np.linspace(0, 1, a)**1.3
    x[-b:] *= np.linspace(1, 0, b)**1.3
    return x

def before(name):
    path = BACK / (name+'.wav')
    if not path.exists():
        shutil.copy2(OUT / path.name, path)
    return read(path)

def blend(*layers):
    y = np.zeros(max(round(t*SR)+len(x) for t, x in layers))
    for t, x in layers:
        start = round(t*SR)
        y[start:start+len(x)] += x
    return y

def save(name, x, peak, sources, **edits):
    x = fades(x - x.mean())
    x = unit(x) * peak
    assert np.isfinite(x).all() and abs(x).max() < .9
    path = OUT / (name+'.wav')
    sf.write(path, x, SR, subtype='PCM_16')
    report[name] = dict(seconds=round(len(x)/SR,3), peak=round(float(abs(x).max()),4),
                        rms=round(float(np.sqrt(np.mean(x*x))),4), sources=sources,
                        edits=edits, sha256=hashlib.sha256(path.read_bytes()).hexdigest())
    return x

# Six different human performances, rather than pitch variants of one loop.
# Keep a small amount of the earlier original throat design for continuity.
settings = [
    ('GrowlDiscover', 5, .66, .62), ('GrowlChaseA', 8, .70, .56),
    ('GrowlChaseB', 6, .68, .54), ('GrowlSearch', 4, .55, .40),
    ('GrowlStrike', 3, .88, .62), ('GrowlRecover', 1, .60, .39),
]
for name, take, rate, peak in settings:
    source = SRC / 'StarNinjas' / f'monster.{take}.ogg'
    voice = unit(band(active(read(source, rate)), 55, 4100))
    voice = np.tanh(voice * 1.25) / np.tanh(1.25)
    original = before(name)
    original = np.interp(np.linspace(0, len(original)-1, len(voice)), np.arange(len(original)), original)
    x = blend((0, voice*.92), (0, unit(original)*.08))
    # Very short, dark early reflections leave the original consonant audible.
    dry = x.copy()
    for delay, gain in ((.029, .075), (.061, .035)):
        n = round(delay*SR)
        x[n:] += dry[:-n]*gain
    save(name, x, peak, [str(source.relative_to(ROOT)), str((BACK/(name+'.wav')).relative_to(ROOT))], playback_rate=rate, recorded_voice_share=.92)

# The dry concrete scrape gives each contact a transient; short durations and
# the runtime contact cooldown prevent a busy eight-legged gait becoming noise.
for i, take in enumerate((1, 2, 4), 1):
    source = SRC / 'Scrapes' / f'scrape-{take}.wav'
    raw = active(read(source, .85 + i*.025))
    length = round((.19 + i*.02)*SR)
    # Select the strongest complete short gesture, not a random noisy tail.
    energy = np.convolve(raw*raw, np.ones(441)/441, mode='same')
    start = max(0, int(np.argmax(energy)) - round(.035*SR))
    texture = fades(unit(band(raw[start:start+length], 160, 3300)), .009, .075)
    old = before(f'Crawl{i}')[:len(texture)]
    old = np.pad(old, (0, len(texture)-len(old)))
    x = texture*.84 + fades(unit(old), .008, .075)*.16
    save(f'Crawl{i}', x, .48, [str(source.relative_to(ROOT))], description='Short concrete grip with a quiet retained wood contact')

# A chair nudged as a classmate leaves the work desk. Preserve natural pitch.
chair = band(read(SRC/'chair-hq-preview.mp3'), 120, 3800)
length = round(.85*SR)
hop = 441
windows = [(float(np.mean(chair[a:a+length]**2)), a) for a in range(0, len(chair)-length, hop)]
_, start = max(windows)
save('Chair', chair[start:start+length], .40, ['ExternalSources/DesignAudio-2026-11-16/chair-hq-preview.mp3'], excerpt_start=round(start/SR,3), description='HQ preview supplied by Freesound, not the original WAV')

# A quiet, separated review reel; production gain is set spatially in Unity.
timeline=[]; parts=[]; cursor=0
for name in report:
    x=read(OUT/(name+'.wav'))*.72
    timeline.append(dict(start=round(cursor,3), clip=name))
    parts.extend((x,np.zeros(round(.6*SR))))
    cursor += len(x)/SR+.6
sf.write(REVIEW/'Design-recorded-audio-preview.wav', np.concatenate(parts), SR, subtype='PCM_16')
(REVIEW/'analysis.json').write_text(json.dumps(report,indent=2))
(REVIEW/'preview-timeline.json').write_text(json.dumps(timeline,indent=2))
print(json.dumps({n:{k:r[k] for k in ('seconds','peak','rms')} for n,r in report.items()},indent=2))
