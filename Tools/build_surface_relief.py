"""Deterministic original wood / wear PBR maps; dimensions are in metres."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw
def gaussian_filter(a,sigma,mode='wrap'):
 sy,sx=(sigma,sigma) if np.isscalar(sigma) else sigma
 fy=np.fft.fftfreq(a.shape[0])[:,None];fx=np.fft.fftfreq(a.shape[1])[None,:]
 return np.fft.ifft2(np.fft.fft2(a)*np.exp(-2*np.pi**2*((fy*sy)**2+(fx*sx)**2))).real
P=Path(__file__).resolve().parents[1]/'Assets/Study/Resources/SurfaceRelief'
P.mkdir(parents=True,exist_ok=True)
N=1024
y,x=np.mgrid[:N,:N]/N
for name,seed,meters,count in [('Plank',71,(2.8,.30),18),('Desk',92,(2.,1.2),70)]:
 rng=np.random.default_rng(seed)
 def noise(sigma):
  a=gaussian_filter(rng.normal(size=(N,N)),sigma,mode='wrap');return a/(a.std()+1e-8)
 broad=noise(48);warp=noise((8,75));fine=noise((.6,12))
 knot=np.exp(-((x-.43)/.15)**2-((y-.57)/.10)**2)
 phase=y*2*np.pi*47+warp*2.4+np.sin(x*2*np.pi)*1.3+18*knot
 grain=.65*np.sin(phase)+.15*np.sin(phase*3)+fine*.3
 channels=np.maximum(0,np.sin(phase*.52+.7))**12
 height=grain*.00022+fine*.000055-channels*.00075
 tone=.038*grain+.008*fine+.025*broad-channels*.055
 base=np.array([.32,.235,.155]) if name=='Desk' else np.array([.255,.205,.153])
 color=base+tone[:,:,None]*np.array([.7,.58,.4])
 gloss=np.clip(.17+.075*broad+.025*grain,.055,.33)
 # Short, directional knife cuts and compressed dents, kept away from tile borders.
 mask=Image.new('L',(N,N));d=ImageDraw.Draw(mask)
 for i in range(count):
  xx,yy=rng.integers(40,N-100,2);length=int(rng.integers(12,145));dy=int(rng.integers(-28,28))
  d.line((int(xx),int(yy),min(N-30,int(xx+length)),int(yy+dy)),fill=int(rng.integers(70,240)),width=int(rng.integers(1,3)))
 cuts=gaussian_filter(np.asarray(mask)/255.,.65)
 height-=cuts*(.0028 if name=='Desk' else .0018);color-=cuts[:,:,None]*.12;gloss-=cuts*.12
 # Uneven worn varnish and occasional paint traces, not uniformly noisy albedo.
 worn=np.clip((broad-.5)*.6,0,1);gloss*=1-worn*.6;color+=worn[:,:,None]*.025
 if name=='Desk':
  for cx,cy,r in [(.24,.72,.055),(.73,.23,.04)]:
   dist=np.sqrt(((x-cx)*meters[0])**2+((y-cy)*meters[1])**2)
   ring=np.exp(-((dist-r)/.0018)**2)*.3;color-=ring[:,:,None]*.08;gloss-=ring*.12
  specks=(noise(1)>3.1)&(broad>1.0);color[specks]=np.array([.40,.37,.29]);height[specks]+=.0005
 dy,dx=np.gradient(height,meters[1]/N,meters[0]/N)
 norm=np.dstack((-dx,-dy,np.ones_like(dx)));norm/=np.linalg.norm(norm,axis=2)[:,:,None]
 surface=np.zeros((N,N,4));surface[:,:,:3]=np.clip(.5+height/.006,0,1)[:,:,None];surface[:,:,3]=np.clip(gloss,0,1)
 for suffix,a in [('Color',color),('Normal',norm*.5+.5),('Surface',surface)]:
  Image.fromarray((np.clip(a,0,1)*255).astype('uint8')).save(P/f'{name}_{suffix}.png')
print(P)
