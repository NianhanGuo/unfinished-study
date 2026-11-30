"""Original creature throat design: irregular glottal pulses, formants and rasp.
No sampled voices or recordings. Six short, non-looping state variations.
"""
from pathlib import Path
import json, wave
import numpy as np
P=Path(__file__).resolve().parents[1]; OUT=P/'Assets/Study/Resources/DesignAudio';PRE=P/'Environment-review-2026-11-16/Audio';PRE.mkdir(parents=True,exist_ok=True)
SR=44100; rng=np.random.default_rng(16112026)
def band(x,low,high):
 f=np.fft.rfftfreq(len(x),1/SR); return np.fft.irfft(np.fft.rfft(x)*(1-np.exp(-(f/max(low,1))**4))*np.exp(-(f/high)**4),n=len(x))
def wav(path,x):
 with wave.open(str(path),'wb') as f:f.setparams((1,2,SR,len(x),'NONE','not compressed'));f.writeframes(np.rint(x*32767).astype('<i2').tobytes())
report={};reel=[];cursor=0;timeline=[]
settings=[('GrowlDiscover',1.42,79,48,.62),('GrowlChaseA',1.75,64,43,.56),('GrowlChaseB',1.53,71,46,.54),('GrowlSearch',1.88,47,38,.40),('GrowlStrike',.88,92,52,.62),('GrowlRecover',1.23,52,33,.39)]
for k,(name,duration,start,end,peak) in enumerate(settings):
 t=np.arange(round(duration*SR))/SR;u=t/duration
 # Curved voiced pitch with cycle jitter and a subharmonic fry layer, avoiding a pure bass drone.
 f0=end+(start-end)*np.exp(-u*3.1)+2.7*np.sin(t*23+.7*k)+1.8*np.sin(t*51)
 phase=np.cumsum(f0)/SR*2*np.pi;voiced=np.zeros(len(t))
 for h in range(1,32):
  freq=f0*h;weight=(.30*np.exp(-((freq-235)/100)**2)+.88*np.exp(-((freq-520)/170)**2)+.24*np.exp(-((freq-1180)/320)**2)+.16)/(h**.72)
  voiced+=np.sin(phase*h+.07*h*np.sin(t*39))*weight
 voiced+=.24*np.sin(phase*.5+.3*np.sin(t*17))
 rough=band(rng.standard_normal(len(t)),95,3300);rough/=max(np.std(rough),1e-5)
 throat=(voiced*.85+rough*(.08+.12*np.sin(phase*.5)**8))*(.73+.15*np.sin(t*19)+.12*np.sin(t*31)**2)
 throat=np.tanh(throat*1.7)
 inhale=band(rng.standard_normal(len(t)),180,2100);inhale/=max(np.std(inhale),1e-5)
 attack=.045 if name=='GrowlStrike' else .11
 env=(1-np.exp(-t/attack))*np.maximum(0,1-u)**.75
 syllable=1-.47*np.exp(-((u-.47)/.055)**2) if name=='GrowlChaseB' else 1
 x=throat*env*syllable+inhale*.055*np.exp(-((u-.075)/.045)**2)
 # Short dark early reflections, never a long reverberant tail that masks footsteps.
 for delay,gain in ((.031,.09),(.068,.055)):
  n=round(delay*SR);x[n:]+=x[:-n].copy()*gain
 x=band(x,32,3400);x-=x.mean();fade=round(.025*SR);x[:fade]*=np.linspace(0,1,fade);x[-fade:]*=np.linspace(1,0,fade)
 x*=peak/max(abs(x).max(),1e-6);wav(OUT/(name+'.wav'),x)
 low=np.sum(abs(np.fft.rfft(x))[np.fft.rfftfreq(len(x),1/SR)<800]**2)/np.sum(abs(np.fft.rfft(x))**2)
 report[name]={'seconds':duration,'peak':float(abs(x).max()),'rms':float(np.sqrt(np.mean(x*x))),'energy_below_800Hz':float(low),'first_sample':float(x[0]),'last_sample':float(x[-1])}
 timeline.append(f'{cursor:.2f}s {name}');reel.extend((x*.72,np.zeros(round(.6*SR))));cursor+=duration+.6
wav(PRE/'Professor-low-growls-preview.wav',np.concatenate(reel));(PRE/'analysis.json').write_text(json.dumps(report,indent=2));(PRE/'preview-timeline.txt').write_text('\n'.join(timeline));print(json.dumps(report,indent=2))
