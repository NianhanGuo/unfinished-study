"""Natural recorded shoe contacts; muted overhead grips; diegetic ending cues."""
from pathlib import Path
import json,hashlib,shutil
import numpy as np
import soundfile as sf
P=Path(__file__).resolve().parents[1];S=P/'ExternalSources/DesignPolish-2026-11-17';O=P/'Assets/Study/Resources/DesignAudio';R=P/'Design-review-2026-11-17/Audio';R.mkdir(parents=True,exist_ok=True);B=S/'Before';B.mkdir(exist_ok=True)
SR=44100;report={};samples=[];timeline=[];cursor=0
for n in ['Step1','Step2','Step3','Crawl1','Crawl2','Crawl3']:
 if not (B/(n+'.wav')).exists():shutil.copy2(O/(n+'.wav'),B/(n+'.wav'))
def read(p,rate=1):
 x,sr=sf.read(p);x=x.mean(axis=1) if x.ndim>1 else x;x-=x.mean()
 return np.interp(np.arange(int(len(x)*SR/(sr*rate)))*sr*rate/SR,np.arange(len(x)),x)
def band(x,lo,hi):
 y=np.pad(x,(SR//4,SR//4));f=np.fft.rfftfreq(len(y),1/SR);return np.fft.irfft(np.fft.rfft(y)*(1-np.exp(-(f/lo)**4))*np.exp(-(f/hi)**4),n=len(y))[SR//4:-SR//4]
def unit(x):return x/max(abs(x).max(),1e-8)
def save(name,x,peak,source):
 global cursor
 x=x.copy()-x.mean();a=min(220,len(x)//5);b=min(2646,len(x)//4);x[:a]*=np.linspace(0,1,a);x[-b:]*=np.linspace(1,0,b);x=unit(x)*peak
 sf.write(O/(name+'.wav'),x,SR,subtype='PCM_16');report[name]={'seconds':round(len(x)/SR,3),'peak':float(abs(x).max()),'rms':float(np.sqrt(np.mean(x*x))),'source':source}
 timeline.append({'start':round(cursor,2),'clip':name});samples.extend([x*.8,np.zeros(int(.5*SR))]);cursor+=len(x)/SR+.5
wood=read(S/'wood-footsteps.wav');starts=[.105,.605,1.145,2.165]
for i,start in enumerate(starts,1):
 x=wood[int(start*SR):int((start+.34)*SR)];save('Step'+str(i),band(x,85,4200),.42,'mikeask: Steps in wood floor; excerpt '+str(start)+'s')
for i,start in enumerate(starts[:3],1):
 x=wood[int(start*SR):int((start+.22)*SR)];x=np.interp(np.arange(int(len(x)/.88))*.88,np.arange(len(x)),x);x=band(x,65,1450);dry=x.copy();d=int(.036*SR);x[d:]+=dry[:-d]*.14
 save('Crawl'+str(i),x,.36,'mikeask: wood contact, slowed to 88%, low-passed, short secondary contact; no concrete rasp')
foley=P/'ExternalSources/Design-2026-11-08/Audio/Foley'
x=read(foley/'switch_on.wav');power=np.convolve(x*x,np.ones(221)/221,'same');a=max(0,int(np.argmax(power))-int(.025*SR));save('EndLight',band(x[a:a+int(.23*SR)],150,3000),.32,'laleksic: switch_on.wav, short relay excerpt')
pencil=read(P/'Assets/Study/ArtV2/PencilEdited.wav');x=band(pencil[:int(.55*SR)],250,4100);save('EndMark',x,.42,'AlterKartoffelsack: existing PencilEdited.wav, short grading stroke')
sf.write(R/'Movement-and-ending-preview.wav',np.concatenate(samples),SR,subtype='PCM_16');(R/'analysis.json').write_text(json.dumps(report,indent=2));(R/'timeline.json').write_text(json.dumps(timeline,indent=2))
credit='''# Design movement audio — 17 November 2026

Steps in wood floor — mikeask, CC0: https://opengameart.org/content/steps-in-wood-floor
Original: https://opengameart.org/sites/default/files/steps%20in%20wood%20floor.wav
Four individual footfalls edited from the recording, converted to mono PCM16 44.1 kHz, filtered and faded. The professor uses three shorter, low-passed, slightly slowed contacts from the same wood recording. The previous concrete scrapes are no longer used in Crawl1–3; the recorded professor voices remain unchanged.

EndLight uses laleksic's CC0 switch_on.wav from https://opengameart.org/content/various-sound-effects . EndMark uses the existing CC0 PencilEdited.wav by AlterKartoffelsack, https://freesound.org/people/AlterKartoffelsack/sounds/465944/ . Earlier author notices are retained.

CC0: https://creativecommons.org/publicdomain/zero/1.0/ . Original source page and checksum are archived in ExternalSources/DesignPolish-2026-11-17. Reproduction: Tools/refine_design_movement_audio.py. Previous WAVs retained in Before/.
'''
(S/'CREDITS.md').write_text(credit);(P/'Assets/StreamingAssets/DesignMovementAudioCredits.txt').write_text(credit)
(S/'manifest.json').write_text(json.dumps({'source':'https://opengameart.org/content/steps-in-wood-floor','author':'mikeask','license':'CC0-1.0','sha256':hashlib.sha256((S/'wood-footsteps.wav').read_bytes()).hexdigest()},indent=2));print(json.dumps(report,indent=2))
