from pathlib import Path
import sys,wave,math,json
import numpy as np
from scipy.signal import butter,sosfiltfilt,resample_poly
import soundfile as sf
p=Path(__file__).resolve().parents[1];rate=44100

def read(path):
 a,sr=sf.read(str(path));a=a.mean(axis=1) if a.ndim>1 else a
 return resample_poly(a,rate//math.gcd(rate,sr),sr//math.gcd(rate,sr))
def write(path,a,peak):
 a=np.nan_to_num(a);a*=peak/max(np.max(np.abs(a)),1e-6);fade=min(int(.025*rate),len(a)//5);a[:fade]*=np.linspace(0,1,fade);a[-fade:]*=np.linspace(1,0,fade)
 sf.write(str(path),a,rate,subtype='PCM_16')
 return {'seconds':round(len(a)/rate,3),'peak':round(float(np.max(np.abs(a))),4)}
w=read(p/'Assets/Study/ArtV2/WheelsEdited.wav');w=sosfiltfilt(butter(4,[85,1700],fs=rate,btype='bandpass',output='sos'),w)
# A longer, varying loop avoids two synchronized short rattles.
length=rate*6;w=np.resize(w,length);t=np.arange(length)/rate;w*=.72+.20*np.sin(t*1.8)+.08*np.sin(t*4.7)
seam=int(.18*rate);w[:seam]=w[:seam]*np.linspace(0,1,seam)+w[-seam:]*np.linspace(1,0,seam);w=w[:-seam]
report={'wheels':write(p/'Assets/Study/Resources/WheelsRefined.wav',w,.34)}
a=np.zeros(int(rate*1.25));base=p/'ExternalSources/Design-2026-11-08/Audio/Foley'
for path,gain,start in [(base/'drawer_close.wav',.85,0),(base/'floor_creak1.wav',.6,.05),(p/'Assets/Study/Resources/Jumpscare/ProfessorHit.wav',.16,.04)]:
 b=read(path);b=sosfiltfilt(butter(3,3200,fs=rate,output='sos'),b);n=min(len(b),len(a)-int(start*rate));a[int(start*rate):int(start*rate)+n]+=b[:n]*gain
report['critique']=write(p/'Assets/Study/Resources/DesignAudio/CritiqueImpact.wav',a,.57)
print(json.dumps(report))
