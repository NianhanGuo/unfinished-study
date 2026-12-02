"""Render short, soft paper cues from the retained CC0 laleksic page recording.
Requires numpy, scipy and soundfile. No download or network access is needed.
"""
from pathlib import Path
import json
import numpy as np
import soundfile as sf
from scipy.signal import butter, sosfiltfilt, resample_poly

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Assets/Study/Resources/UIAudio'
source, rate=sf.read(ROOT/'AudioSources/UI/turn_page.wav')
report={}
for name, start, end in [('PaperOpen',.115,.46),('PaperClose',.48,.81)]:
    x=source[round(start*rate):round(end*rate)].copy()
    x-=x.mean()
    x=sosfiltfilt(butter(4,[130,2100],btype='bandpass',fs=rate,output='sos'),x)
    # Smooth the isolated crackles before setting a consistent, modest peak.
    knee=max(np.percentile(abs(x),97),1e-6)
    x=np.tanh(x/knee)*knee
    x=sosfiltfilt(butter(4,2100,fs=rate,output='sos'),x)
    x=resample_poly(x,147,160) # 48 kHz to 44.1 kHz, native playback pitch.
    fade_in,fade_out=round(.025*44100),round(.075*44100)
    x[:fade_in]*=np.sin(np.linspace(0,np.pi/2,fade_in))**2
    x[-fade_out:]*=np.cos(np.linspace(0,np.pi/2,fade_out))**2
    x*=min(.50/max(abs(x).max(),1e-6),.115/max(np.sqrt(np.mean(x*x)),1e-6))
    sf.write(OUT/f'{name}.wav',x,44100,subtype='PCM_16')
    spectrum=abs(np.fft.rfft(x))**2;hz=np.fft.rfftfreq(len(x),1/44100)
    report[name]={'seconds':round(len(x)/44100,3),'peak_dbfs':round(20*np.log10(max(abs(x))),2),'rms_dbfs':round(20*np.log10(np.sqrt(np.mean(x*x))),2),'energy_above_4khz_percent':round(100*float(spectrum[hz>4000].sum()/spectrum.sum()),5)}
(ROOT/'AudioSources/UI/render-report.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps(report,indent=2))
