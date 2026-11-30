"""Recorded CC0 Foley edit pass. Re-runnable from untouched originals, 44.1k mono.
See ExternalSources/Design-2026-11-08/CREDITS.md for recording authors.
"""
from pathlib import Path
import sys, json, shutil, math
# Optional local dependency folder; standard installations only need pip packages.
import os
if os.environ.get('STUDY_AUDIO_DEPS'):sys.path.insert(0,os.environ['STUDY_AUDIO_DEPS'])
import numpy as np
import soundfile as sf
from scipy.signal import resample_poly, butter, sosfilt
R=44100
ROOT=Path(__file__).resolve().parents[1]
SRC=ROOT/'ExternalSources/Design-2026-11-08/Audio'
OUT=ROOT/'Assets/Study/Resources/DesignAudio'
BACK=SRC/'OriginalSynth';BACK.mkdir(exist_ok=True)
for p in OUT.glob('*.wav'):
 if not (BACK/p.name).exists():shutil.copy2(p,BACK/p.name)
report={}
def read(p,rate=1):
 x,sr=sf.read(p);x=x.mean(axis=1) if x.ndim>1 else x
 target=round(R/rate);g=math.gcd(sr,target);x=resample_poly(x,target//g,sr//g)
 return x-x.mean()
def foley(n,rate=1):return read(SRC/'Foley'/f'{n}.wav',rate)
def original(n):return read(BACK/f'{n}.wav')
def filt(x,low=75,high=7500):return sosfilt(butter(3,[low,high],btype='band',fs=R,output='sos'),x)
def gain(x):return x/max(abs(x).max(),.00001)
def mix(*layers):
 y=np.zeros(max(round(at*R)+len(x) for at,x in layers))
 for at,x in layers:
  a=round(at*R);y[a:a+len(x)]+=x
 return y
def loop(x,n=22050):
 x=x.copy();w=np.linspace(0,1,n);x[:n]=x[-n:]*(1-w)+x[:n]*w
 return x[:-n]
def save(n,x,peak=.62,looping=False):
 x=np.asarray(x);x-=x.mean();x=gain(x)*peak
 if not looping:
  k=min(441,len(x)//10);x[:k]*=np.linspace(0,1,k);x[-k:]*=np.linspace(1,0,k)
 sf.write(OUT/f'{n}.wav',x,R,subtype='PCM_16')
 report[n]={'duration':round(len(x)/R,3),'peak':round(float(abs(x).max()),4),'rms':round(float(np.sqrt(np.mean(x*x))),4),'loop':looping}
# Real floor flex gives movement a room-specific texture without obscuring footfall timing.
for i in range(1,4):
 creak=gain(filt(foley(f'floor_creak{i}',.94+i*.02),100,5200))
 save(f'Step{i}',mix((0,original(f'Step{i}')),(.015,creak[:round(R*.75)]*.12)),.58)
 grip=gain(filt(foley(f'floor_creak{i}',.64+i*.035),90,3800))[:round(R*.8)]
 metal=gain(filt(foley('grind_metal',.70+i*.035),210,6500))[:round(R*.42)]
 save(f'Crawl{i}',mix((0,original(f'Crawl{i}')*.4),(.015,grip*.46),(.09,metal*.18)),.64)
save('Drawer',mix((0,filt(foley('drawer_open'))),(.83,filt(foley('pickup_keys'))*.35)),.63)
save('Bell',filt(foley('bell',.83),180,7000),.62)
save('Place',mix((0,foley('drawer_close')*.36),(.03,foley('turn_page')*.23)),.48)
save('Page',filt(foley('turn_page'),200,6500),.50)
tree=gain(filt(read(SRC/'tree_creak.flac',.72),75,5300))
save('Creak',tree,.48)
# A woody strain follows the descending neck; a short metal catch announces pursuit.
save('Warning',mix((0,original('Warning')*.44),(0,gain(foley('clang_metal',.72))*.65)),.68)
save('Chase',mix((0,original('Chase')*.5),(.05,gain(filt(foley('grind_metal',.65),100,7200))*.52)),.67)
save('Search',mix((0,original('Search')*.5),(.2,tree[:round(R*2.8)]*.32)),.58)
save('Probe',mix((0,original('Probe')*.52),(0,tree[:round(R*2.7)]*.56)),.68)
save('Recover',mix((0,original('Recover')*.6),(.08,gain(foley('floor_creak2',.75))*.32)),.48)
# Real rain stays at the window, at a quiet gain; no intrusive continuous score.
rain=filt(read(SRC/'rain.wav')[round(R*15):round(R*40)],220,5700)
save('Vent',loop(rain,R),.36,True)
pencil=read(ROOT/'Assets/Study/ArtV2/PencilEdited.wav');pencil=filt(pencil,300,6800)
if len(pencil)<R*3:pencil=np.tile(pencil,math.ceil(R*6/len(pencil)))
save('Pen',loop(pencil[:R*6],4410),.54,True)
# A page movement under material handling provides recognizable paper texture.
save('WorkBuild',loop(mix((0,original('WorkBuild')*.55),(.3,foley('turn_page')*.24)),4410),.45,True)
(ROOT/'Art-review-2026-11-08').mkdir(exist_ok=True)
(ROOT/'Art-review-2026-11-08/audio-edit-report.json').write_text(json.dumps(report,indent=2))
print(json.dumps(report,indent=2))
