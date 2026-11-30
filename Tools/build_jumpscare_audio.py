"""Render capture stingers from the CC0 recordings credited in AudioSources/Jumpscare.
Requires numpy and imageio-ffmpeg. Does not download anything or change OS volume.
"""
from pathlib import Path
import hashlib, json, subprocess, wave
import numpy as np
import imageio_ffmpeg

ROOT=Path(__file__).resolve().parents[1]
SRC=ROOT/'AudioSources/Jumpscare'
OUT=ROOT/'Assets/Study/Resources/Jumpscare'
RATE=44100
OUT.mkdir(parents=True,exist_ok=True)

def load(name):
    data=subprocess.check_output([imageio_ffmpeg.get_ffmpeg_exe(),'-v','error','-i',str(SRC/name),'-f','f32le','-ar',str(RATE),'-ac','2','pipe:1'])
    return np.frombuffer(data,dtype='<f4').reshape(-1,2).astype(float)

def excerpt(x,start,speed,seconds):
    at=start*RATE+np.arange(int(seconds*RATE))*speed
    y=np.stack([np.interp(at,np.arange(len(x)),x[:,c],left=0,right=0) for c in range(2)],axis=1)
    return y/(np.sqrt(np.mean(y*y))+.00001)

scream=load('Vinrax-HorrorScream1.mp3')
strings=load('congusbongus-Abyss.ogg')
piano=load('congusbongus-PianoSting.mp3')
report={}
for name,voice_speed in [('SkeletonHit',1.18),('ProfessorHit',.66)]:
    duration=1.50
    t=np.arange(int(RATE*duration))/RATE
    # Abrupt physical impact first; the voice and dissonant tail decay underneath it.
    voice=excerpt(scream,1.5,voice_speed,duration)
    chord=excerpt(strings,2.2,.92 if name=='SkeletonHit' else .73,duration)
    strike=excerpt(piano,.10,1.3 if name=='SkeletonHit' else .76,duration)
    body=np.sin(2*np.pi*(92*t-23*t*t))*np.exp(-t*13)
    transient=np.exp(-t*9)
    signal=(.31*voice+.16*chord)*np.exp(-t[:,None]*1.7)+.30*strike*transient[:,None]+.40*body[:,None]
    # Short fades remove editing clicks; no clipped or full-scale samples in output.
    envelope=np.minimum(1,t/.003)*np.minimum(1,(duration-t)/.28)
    signal=np.tanh(signal*.75)*envelope[:,None]
    signal*=.79/max(.001,float(np.max(np.abs(signal))))
    path=OUT/(name+'.wav')
    with wave.open(str(path),'wb') as w:
        w.setnchannels(2);w.setsampwidth(2);w.setframerate(RATE);w.writeframes((signal*32767).astype('<i2').tobytes())
    report[name]={'seconds':duration,'peak_dbfs':round(20*np.log10(np.abs(signal).max()),2),'rms_dbfs':round(20*np.log10(np.sqrt(np.mean(signal*signal))),2),'sha256':hashlib.sha256(path.read_bytes()).hexdigest()}
(SRC/'mix-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
