from pathlib import Path
import numpy as np
from PIL import Image
P=Path(__file__).resolve().parents[1]/'Assets/Study/ArtClassmates';P.mkdir(exist_ok=True)
n=1024;y,x=np.mgrid[:n,:n];rng=np.random.default_rng(112)
def save(name,a):Image.fromarray(np.uint8(np.clip(a,0,1)*255)).save(P/name)
def normal(name,h,strength):
 dy,dx=np.gradient(h);v=np.stack([-dx*strength,-dy*strength,np.ones_like(h)],2);v/=np.linalg.norm(v,axis=2)[:,:,None];save(name,v*.5+.5)
weave=(np.sin(x*np.pi/6)*.07+np.sin(y*np.pi/7)*.05+np.sin(x*np.pi/12+y*np.pi/10)*.025+rng.random((n,n))*.07)
normal('Canvas_Normal.png',weave,1.2)
cloud=.5+.16*np.sin(x/71)*np.sin(y/55)+.08*np.sin(x/22+y/37)
save('Canvas_Surface.png',np.stack([cloud*.15+.80,cloud*.15+.80,cloud*.15+.80,np.full((n,n),.10)],2))
pore=rng.random((n,n))*.08+.10*np.sin(x*.8)*np.sin(y*1.3);normal('Skin_Normal.png',pore,.8)
normal('Rubber_Normal.png',np.sin(x*np.pi/8)*.1+rng.random((n,n))*.1,1.3)
