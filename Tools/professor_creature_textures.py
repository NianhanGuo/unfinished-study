from pathlib import Path
import numpy as np
from PIL import Image
P=Path(__file__).resolve().parents[1]/'Assets/Study/ArtProfessorCreature';P.mkdir(exist_ok=True)
n=1024;y,x=np.mgrid[:n,:n];u=x/n;v=y/n;rng=np.random.default_rng(115)
def save(name,a):Image.fromarray(np.uint8(np.clip(a,0,1)*255)).save(P/(name+'.png'))
def normal(name,h,amount):
 dy,dx=np.gradient(h);vv=np.stack([-dx*amount,-dy*amount,np.ones_like(h)],2);vv/=np.linalg.norm(vv,axis=2)[:,:,None];save(name,vv*.5+.5)
cloud=(np.sin(x*.019+np.sin(y*.012))*np.sin(y*.023)+np.sin(y*.047+x*.015))*.018
noise=rng.random((n,n))-.5
color=np.ones((n,n,3))*np.array([.49,.435,.355])+cloud[:,:,None]+noise[:,:,None]*.018
veins=np.zeros((n,n))
for k in range(5):
 line=(k+.5)/5+.018*np.sin(v*22+k)+.009*np.sin(v*51+k);dist=np.minimum(abs(u-line),1-abs(u-line));veins+=np.exp(-(dist/.0025)**2)*(.5+.5*np.sin(v*8+k)**2)
color+=veins[:,:,None]*np.array([-.040,-.022,.002]);save('Neck_BaseColor',color)
h=noise*.11+.025*np.sin(y*.55+np.sin(x*.05))+.018*veins;normal('Neck_Normal',h,.9)
w=(np.sin(x*np.pi/6)*.06+np.sin(y*np.pi/7)*.045+noise*.07);normal('Wool_Normal',w,1.1)
save('Wool_BaseColor',np.repeat((.83+cloud+noise*.025)[:,:,None],3,2))
normal('Horn_Normal',noise*.03+np.sin(y*.11+x*.04)*.05,.7)
