"""Original, deterministic Design Foley / creature sound library. No sampled recordings.

Run with Python + numpy. Writes mono 44.1 kHz / 16-bit WAV assets and a listening reel.
Levels are conservative; final distance, occlusion and state mixing happen in Unity.
"""
from pathlib import Path
import json
import wave
import numpy as np

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "Assets/Study/Resources/DesignAudio"
PREVIEW = ROOT / "PreviewsAudio-2026-10-20"
RATE = 44100
rng = np.random.default_rng(210020)
clips = {}
report = {}


def time(seconds):
    return np.arange(round(seconds * RATE)) / RATE


def noise(t, low, high):
    spectrum = np.fft.rfft(rng.standard_normal(len(t)))
    f = np.fft.rfftfreq(len(t), 1 / RATE)
    # Soft band limits avoid synthetic sharp ringing.
    band = (1 - np.exp(-(f / max(low, 1)) ** 4)) * np.exp(-(f / high) ** 4)
    x = np.fft.irfft(spectrum * band, n=len(t))
    return x / max(np.std(x), .001)


def tone(t, hz, decay=0):
    return np.sin(2 * np.pi * hz * t) * np.exp(-t * decay)


def impact(t, when, hz, decay, gain=1):
    u = np.maximum(0, t - when)
    return (t >= when) * np.minimum(u * 1400, 1) * tone(u, hz, decay) * gain


def save(name, x, peak=.72, loop=False):
    x = x - x.mean()
    if loop:
        # Equal-power overlap of periodic noise is unnecessary: these loops use
        # FFT-periodic noise and integer-cycle oscillators. A short taper also
        # suppresses any residual numerical boundary transient.
        n = 220
    else:
        n = min(882, len(x) // 8)
    x[:n] *= np.linspace(0, 1, n)
    x[-n:] *= np.linspace(1, 0, n)
    x = x / max(np.max(np.abs(x)), .001) * peak
    OUT.mkdir(parents=True, exist_ok=True)
    with wave.open(str(OUT / f"{name}.wav"), "wb") as f:
        f.setparams((1, 2, RATE, len(x), "NONE", "not compressed"))
        f.writeframes((x * 32767).astype("<i2").tobytes())
    clips[name] = x
    report[name] = {"seconds": round(len(x)/RATE, 3), "peak": round(float(abs(x).max()), 3),
                    "rms": round(float(np.sqrt(np.mean(x*x))), 4), "loop": loop}


# Heel -> sole -> grit; different resonance and timing per take.
for i in range(3):
    t = time(.48)
    x = impact(t, .006, 83+i*11, 23, .65) + impact(t, .06, 143+i*13, 28, .24)
    x += noise(t, 380, 3900) * np.exp(-np.maximum(t-.012, 0)*27) * (t>.012)*.12
    x += noise(t, 1300, 6500)*np.exp(-((t-.13)/.055)**2)*.035
    save(f"Step{i+1}", x, .62)

# Multiple knuckles grip plaster, followed by a dry dragging suit cuff.
for i in range(3):
    t = time(.58)
    x = np.zeros_like(t)
    for at, gain in [(0, .65), (.047+i*.004, .4), (.113, .18)]:
        x += impact(t, at, 155+i*27, 31, gain)
        x += impact(t, at, 730+i*61, 62, gain*.19)
    x += noise(t, 700, 5200)*np.exp(-((t-.19)/.12)**2)*.075
    save(f"Crawl{i+1}", x)

for i in range(2):
    t = time(.78)
    blade = noise(t, 1000, 7100)*np.sin(np.pi*np.minimum(t/.3, 1))**2*.15
    blade *= (t < .3)
    x = blade + impact(t, .29, 112+i*14, 18, .65) + impact(t, .30, 570, 30, .12)
    x += impact(t, .43, 234, 45, .17)
    save(f"Cut{i+1}", x)

t = time(.6)
save("Place", impact(t,.02,180,27,.65)+impact(t,.055,320,38,.19)+
     noise(t,500,4800)*np.exp(-((t-.16)/.09)**2)*.09, .64)
t = time(.65)
save("Shutter", impact(t,.012,930,65,.4)+impact(t,.08,520,70,.55)+
     noise(t,1600,9500)*(np.exp(-((t-.015)/.009)**2)+np.exp(-((t-.085)/.014)**2))*.12+
     tone(t,165,0)*np.exp(-((t-.24)/.08)**2)*.06, .68)
t = time(1.8)
save("Submit", impact(t,.08,122,16,.6)+noise(t,600,4800)*np.exp(-((t-.22)/.15)**2)*.1+
     (tone(t,220)+tone(t,330)*.4)*np.exp(-((t-.9)/.45)**2)*.06, .6)

# Discovered: inhalation rises into a bowed, dissonant "attention" scrape.
t = time(.95)
env = np.sin(np.pi*t/.95)**1.4
chirp = np.sin(2*np.pi*(145*t+125*t*t))
save("Warning", (chirp*.15+tone(t,211)*.09+noise(t,900,5100)*.13)*env+
     impact(t,.04,79,12,.35))
# Chase onset is a low chest rasp, not an overpowering full-screen scream.
t = time(1.15)
save("Chase", (noise(t,75,1100)*.18+tone(t,57)*.11+tone(t,89)*.06)*
     np.sin(np.pi*t/1.15)**1.1+impact(t,.045,61,9,.33))
t = time(1.55)
save("Search", noise(t,240,2200)*(.12*np.exp(-((t-.3)/.19)**2)+
     .08*np.exp(-((t-.92)/.24)**2))+impact(t,.17,380,32,.09), .56)
t = time(2.65)
strain = np.sin(2*np.pi*(103*t-8*t*t)+np.sin(t*22)*1.6)
save("Probe", (strain*.12+tone(t,157)*.04+noise(t,300,3200)*.12)*
     np.sin(np.pi*t/2.65)**.8*(.7+.3*np.sin(t*19)**2)+
     noise(t,140,1400)*np.exp(-((t-2.1)/.3)**2)*.1)
t = time(1.3)
save("Recover", noise(t,170,2400)*np.sin(np.pi*t/1.3)**1.4*.14+
     np.sin(2*np.pi*(145*t-29*t*t))*np.sin(np.pi*t/1.3)*.08, .56)
t = time(1.3)
save("Caught", impact(t,.02,57,6,.55)+noise(t,90,2100)*np.exp(-((t-.23)/.19)**2)*.17+
     tone(t,113)*np.exp(-t*5)*.12, .72)

# Low-level beds leave room for teacher localisation and workstation sounds.
t = time(12)
save("Room", noise(t,40,440)*.045+(tone(t,60)*.026+tone(t,120)*.008)*
     (.8+.2*np.cos(2*np.pi*t/12)), .24, True)
t = time(8)
save("Vent", noise(t,380,3300)*(.06+.013*np.sin(2*np.pi*t/8))+
     tone(t,178)*.009, .23, True)
t = time(4)
save("Breath", noise(t,140,1800)*(.075*np.exp(-((t-1.1)/.55)**2)+
     .05*np.exp(-((t-2.9)/.65)**2))+tone(t,71)*.008*np.sin(np.pi*t/4)**2, .4, True)
t = time(4)
pulse = sum(np.exp(-((t-at)/.07)**2)+.6*np.exp(-((t-at-.17)/.06)**2)
            for at in [.2, 1.2, 2.2, 3.2])
save("Pulse", (tone(t,53)*.16+noise(t,35,150)*.018)*pulse, .4, True)
t = time(3)
save("WorkCut", noise(t,1200,6200)*(.03+.02*np.sin(2*np.pi*t*2)**2)+
     noise(t,250,800)*.018, .32, True)
save("WorkBuild", noise(t,550,3800)*(.03+.035*np.sin(2*np.pi*t)**6), .3, True)
save("WorkFocus", tone(t,390)*(.018+.01*np.sin(2*np.pi*t*2))+
     noise(t,600,1900)*.02, .22, True)

# The grading pen has individual strokes and natural gaps; a stopped loop is readable.
t = time(4)
strokes = sum(np.exp(-((t-at)/width)**6) for at,width in [(.25,.13),(.63,.16),(1.15,.24),(1.77,.15),(2.22,.2),(2.85,.28),(3.5,.12)])
save("Pen", noise(t,1600,6600)*strokes*.065+noise(t,300,1300)*strokes*.01, .34, True)
t = time(2.8)
save("Bell",sum(impact(t,at,740,2.8,gain)+impact(t,at,1485,4,gain*.2) for at,gain in [(0,.5),(.65,.35)]),.55)
t = time(.8)
save("Drawer",noise(t,150,2200)*np.sin(np.pi*t/.8)**2*.12+impact(t,.66,108,35,.3),.6)
t = time(8)
save("Printer",noise(t,450,3600)*(.025+.018*np.sin(t*11)**2)+tone(t,127)*.025*np.sin(np.pi*t/8)**2+sum(impact(t,at,213,30,.15) for at in [0,1.4,3.1,5.2,7.5]),.44)

PREVIEW.mkdir(exist_ok=True)
(PREVIEW / "audio-analysis.json").write_text(json.dumps(report, indent=2)+"\n")
sequence = ["Room","Step1","Crawl1","Warning","Chase","Search","Probe","Recover",
            "Cut1","Place","Shutter","Caught","Submit"]
reel = []
timeline = []
cursor = 0
for name in sequence:
    x = clips[name][:RATE*3] * .7
    timeline.append(f"{cursor:05.2f}s  {name}")
    reel.extend([x, np.zeros(round(.5*RATE))])
    cursor += len(x)/RATE+.5
with wave.open(str(PREVIEW/"Design-sound-preview.wav"),"wb") as f:
    x = np.concatenate(reel)
    f.setparams((1,2,RATE,len(x),"NONE","not compressed"))
    f.writeframes((x*32767).astype("<i2").tobytes())
(PREVIEW/"preview-timeline.txt").write_text("\n".join(timeline)+"\n")
print(f"Wrote {len(clips)} original WAV clips; peak <= 0.72; preview {cursor:.1f}s")
