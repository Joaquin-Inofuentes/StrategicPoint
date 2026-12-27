# parpadeo: cuadro que difiere de sus dos vecinos mucho mas de lo que ellos difieren entre si
from PIL import Image,ImageChops,ImageStat
import glob,os
for d in sorted(glob.glob('fr/*/')):
    fs_=sorted(glob.glob(d+'*.jpg')); ims=[]
    for f in fs_:
        im=Image.open(f); im.draft('RGB',(240,135)); ims.append(im.convert('RGB').resize((96,54)))
    diff=lambda a,b:sum(ImageStat.Stat(ImageChops.difference(a,b)).mean)/3
    bad=[i for i in range(1,len(ims)-1) if (lambda p,n,s:min(p,n)>4 and min(p,n)>s*1.6)(diff(ims[i],ims[i-1]),diff(ims[i],ims[i+1]),diff(ims[i-1],ims[i+1]))]
    if bad: print(os.path.basename(d[:-1]),len(bad),bad[:8])
