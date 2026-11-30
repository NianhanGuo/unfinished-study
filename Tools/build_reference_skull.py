"""Teaching-skeleton proportions from the user's 2026-11-02 reference.
Original geometry, not a downloaded model. numpy/scipy/scikit-image required.
Keeps the existing skull pivot's metre scale; exports four independently posed parts.
"""
from pathlib import Path
import numpy as np
from skimage.measure import marching_cubes
from scipy.ndimage import gaussian_filter

OUT=Path(__file__).resolve().parents[1]/'Assets/Study/ArtHorror'
OUT.mkdir(exist_ok=True)
STEP=.002
LO=np.array([-.145,-.20,-.165])
axes=[np.arange(LO[i],[.145,.23,.19][i],STEP,dtype=np.float32) for i in range(3)]
x,y,z=np.meshgrid(*axes,indexing='ij')
def ell(p,s):return (np.sqrt(sum(((a-c)/r)**2 for a,c,r in zip((x,y,z),p,s)))-1)*min(s)
def union(a,b,k=.006):
 h=np.maximum(k-np.abs(a-b),0)/k
 return np.minimum(a,b)-h*h*k*.25
def capsule(a,b,r):
 a=np.array(a);b=np.array(b);d=b-a
 t=np.clip(sum((q-c)*v for q,c,v in zip((x,y,z),a,d))/np.dot(d,d),0,1)
 return np.sqrt(sum((q-c-v*t)**2 for q,c,v in zip((x,y,z),a,d)))-r
def save(name,field):
 # Smooth the sampled SDF, then keep its analytic gradient normals. Avoid faceting.
 field=gaussian_filter(field,.55)
 v,f,n,_=marching_cubes(field,0,spacing=(STEP,)*3);v+=LO
 write(name,v,f,-n)
def write(name,v,f,n):
 v=v*1.055  # Preserve the game's existing adult head-to-body ratio after reshaping.
 with (OUT/(name+'.obj')).open('w') as out:
  out.write('o '+name+'\n')
  for a in v:out.write('v %.7f %.7f %.7f\n'%tuple(a))
  for a in n:out.write('vn %.7f %.7f %.7f\n'%tuple(a))
  for a in f+1:out.write('f '+' '.join(f'{i}//{i}' for i in a)+'\n')
 print(name,len(v),'vertices',len(f),'triangles')

pieces=[((0,.072,-.024),(.112,.119,.124)),((0,.058,-.065),(.101,.103,.090)),
        ((0,-.032,.048),(.079,.077,.076)),((0,-.084,.085),(.059,.030,.044)),
        ((0,.012,.105),(.010,.040,.019))]
for s in [-1,1]:
 pieces += [((s*.087,-.025,.051),(.023,.024,.046)),((s*.045,.049,.091),(.038,.007,.016))]
field=np.full(x.shape,10,dtype=np.float32)
for p,s in pieces:field=union(field,ell(p,s))
for s in [-1,1]:field=union(field,capsule((s*.083,-.027,.061),(s*.107,.002,-.023),.010),.005)
cuts=[((s*.046,.013,.111),(.037,.034,.070)) for s in [-1,1]]
cuts += [((s*.092,-.072,.10),(.035,.036,.065)) for s in [-1,1]]
cuts += [((0,-.040,.130),(.014,.030,.055)),((0,-.060,.132),(.020,.013,.056)),
         ((0,-.118,.098),(.071,.014,.068)),((0,-.095,-.015),(.037,.041,.045))]
for p,s in cuts:field=np.maximum(field,-ell(p,s))
# A hollow calvarium, not a solid egg. Keep the facial scaffold and skull base intact.
inner=np.maximum(ell((0,.078,-.028),(.097,.100,.108)),.052-y)
field=np.maximum(field,-inner)
# Impact removes an asymmetric part of the crown and exposes the thickness of the wall.
# Angular lobes give a broken edge instead of a perfectly round drilled hole.
jagged=.0035*np.sin(x*205+y*76)*np.sin(z*177-y*91)+.0017*np.sin(y*317+z*223)
impact=ell((-.078,.183,-.025),(.061,.062,.155))+jagged
field=np.maximum(field,-impact)
for p,s in [((-.027,.164,.081),(.012,.020,.027)),((-.095,.122,.060),(.015,.019,.022)),((.079,-.033,.080),(.010,.007,.018))]:
 field=np.maximum(field,-(ell(p,s)+jagged*.5))
# Broad compression dents and small, irregular erosion belong to the bone geometry.
for p,s in [((.051,.126,.101),(.026,.018,.021)),((.093,.080,.047),(.019,.022,.018)),((-.048,.066,.111),(.012,.009,.011))]:
 field=np.maximum(field,-ell(p,s))
# Nonperiodic mineral erosion: calmer intact bone, clustered pits near the fracture.
rng=np.random.default_rng(872)
def weather(sigma):
 a=gaussian_filter(rng.normal(size=x.shape).astype(np.float32),sigma)
 return a/(a.std()+1e-6)
boneWeather=.00018*weather(1.5)+.00032*weather(6)
field+=boneWeather
for px,py,pz,r in [(-.035,.12,.090,.006),(.043,.15,.065,.009),(.068,.122,.065,.006),
                   (-.025,.161,.063,.007),(.083,.075,.055,.005),(-.076,.10,.060,.008),
                   (.022,.182,.015,.006),(.050,.175,.001,.004),(-.043,.146,.063,.005)]:
 field=np.maximum(field,-ell((px,py,pz),(r,r*.8,r*.7)))
save('ReferenceSkull',field)

jaw=ell((0,-.164,.091),(.047,.015,.023))
for sign in [-1,1]:
 points=[(0,-.164,.095),(sign*.042,-.162,.086),(sign*.065,-.154,.057),(sign*.075,-.139,.008),(sign*.076,-.084,-.014)]
 for a,b in zip(points,points[1:]):jaw=union(jaw,capsule(a,b,.0105),.006)
 jaw=union(jaw,ell((sign*.076,-.078,-.012),(.013,.017,.017)))
jaw+=boneWeather*.7
jaw=np.maximum(jaw,-ell((-.026,-.173,.104),(.015,.009,.014)))
save('ReferenceJaw',jaw)

def teeth(name,lower):
 vertices=[];faces=[];normals=[]
 for i,angle in enumerate(np.linspace(-1.35,1.35,14)):
  center=np.array([np.sin(angle)*.057,-.136 if lower else -.116,.071+np.cos(angle)*.049])
  # Broad, flatter incisors, tapered canines, deeper molars. Small inter-tooth gaps.
  front=abs(angle)<.5;canine=.5<=abs(angle)<.75
  scale=np.array([.0055 if front else .006,.0095 if canine else .0075,.0048 if front else .0067])
  rot=np.array([[np.cos(angle),0,np.sin(angle)],[0,1,0],[-np.sin(angle),0,np.cos(angle)]])
  base=len(vertices);rings=10;sides=16;exponent=.66
  for row in range(rings+1):
   phi=-np.pi/2+np.pi*(.0001+(1-.0002)*row/rings)
   for col in range(sides):
    theta=col/sides*2*np.pi
    u=np.array([np.cos(phi)*np.cos(theta),np.sin(phi),np.cos(phi)*np.sin(theta)])
    q=np.sign(u)*np.abs(u)**exponent
    normal=np.sign(q)*np.abs(q)**(2/exponent-1)/scale;normal/=np.linalg.norm(normal)
    vertices.append(center+rot@(q*scale));normals.append(rot@normal)
    if row<rings:
     a=base+row*sides+col;b=base+row*sides+(col+1)%sides;c=a+sides;d=b+sides
     faces += [(a,c,b),(b,c,d)]
 v=np.array(vertices);f=np.array(faces);n=np.array(normals)
 p=v[f];cross=np.cross(p[:,1]-p[:,0],p[:,2]-p[:,0]);flip=np.sum(cross*n[f].mean(axis=1),axis=1)<0
 f[flip]=f[flip][:,::-1]
 write(name,v,f,n)
teeth('UpperTeeth',False);teeth('LowerTeeth',True)
