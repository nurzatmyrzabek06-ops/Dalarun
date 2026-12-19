"""Original seamless material maps (not downloaded artwork)."""
from pathlib import Path
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter, zoom
root=Path(__file__).resolve().parents[1]/'Assets/Resources/Dala/Textures'; root.mkdir(parents=True,exist_ok=True)
N=512;rng=np.random.default_rng(6481)
y,x=np.mgrid[0:N,0:N]; u=x/N;v=y/N
def noise(scale):
 a=rng.normal(size=(N,N));a=gaussian_filter(a,scale,mode='wrap');return a/(a.std()+1e-8)
def make(name,base,variation,kind):
 n=noise(20)*.34+noise(6)*.3+noise(1.4)*.26+noise(.45)*.1
 if kind=='stone': h=n+.14*np.sin(2*np.pi*(u*5+v*3+noise(15)*.08))
 elif kind=='wood': h=.48*n+.55*np.sin(2*np.pi*(u*28+noise(16)*.19+v*.15))+.12*np.sin(2*np.pi*(u*140+noise(9)*.2))
 elif kind=='cloth': h=.35*n+.24*np.sin(2*np.pi*u*126)*np.sin(2*np.pi*v*126)+.14*np.cos(2*np.pi*(u+v)*70)
 elif kind=='leather': h=.45*n+.23*noise(.8)
 elif kind=='dirt': h=.45*n+.35*noise(.8)+.4*(noise(.65)>.95)
 elif kind=='grass': h=.5*n+.2*np.sin(2*np.pi*(u*42+v*38+noise(5)*.12))+.25*noise(.5)
 else:h=.4*n+.1*noise(2)
 rgb=np.array(base,dtype='float')+h[:,:,None]*np.array(variation)
 if kind=='grass':
  dry=np.clip(noise(12)*.22+.3,0,.7);rgb=rgb*(1-dry[:,:,None])+np.array([159,148,91])*dry[:,:,None]
 if kind=='stone':
  vein=np.clip(np.abs(np.sin(2*np.pi*(u*3+v*2+noise(25)*.1)))-.93,0,1)*5;rgb-=vein[:,:,None]*14
 rgb=np.uint8(np.clip(rgb,0,255));Image.fromarray(rgb).save(root/(name+'.png'),optimize=True)
 dy=np.roll(h,-1,0)-np.roll(h,1,0);dx=np.roll(h,-1,1)-np.roll(h,1,1)
 z=np.ones_like(h); vec=np.stack([-dx*.5,-dy*.5,z],-1);vec/=np.linalg.norm(vec,axis=-1,keepdims=True)
 Image.fromarray(np.uint8(np.clip((vec*.5+.5)*255,0,255))).save(root/(name+'_N.png'),optimize=True)
for name,base,var,kind in [
('Stone',(113,109,100),(31,29,25),'stone'),('Sandstone',(159,135,99),(25,22,18),'stone'),
('Path',(154,120,78),(33,28,20),'dirt'),('Grass',(111,120,67),(24,28,18),'grass'),
('Wood',(94,59,32),(38,27,15),'wood'),('DarkWood',(68,45,28),(23,17,10),'wood'),
('Canvas',(209,194,159),(18,16,14),'cloth'),('Teal',(32,79,78),(13,23,22),'cloth'),
('Indigo',(49,56,88),(14,15,23),'cloth'),('Wine',(110,45,40),(26,15,13),'cloth'),
('Cream',(199,175,138),(21,19,15),'cloth'),('Leather',(69,44,30),(27,20,14),'leather'),
('Fur',(174,150,115),(28,25,20),'cloth'),('Rug',(133,65,37),(28,17,10),'cloth')]: make(name,base,var,kind)
print('Generated',len(list(root.glob('*.png'))),'maps')
