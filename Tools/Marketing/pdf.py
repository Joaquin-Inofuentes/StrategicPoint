import json,os
os.chdir(os.path.dirname(os.path.abspath(__file__)))
from reportlab.pdfgen import canvas
from reportlab.lib.colors import HexColor as H
from reportlab.lib.utils import ImageReader,simpleSplit
from PIL import Image
M=json.load(open('meta.json'))
OUT=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../Docs/Marketing_Final/Strategic_Point_100_propuestas.pdf');os.makedirs(os.path.dirname(OUT),exist_ok=True)
BG,FG,AM,GR=H('#0c0f14'),H('#f4efe2'),H('#ffb000'),H('#8b94a3')
SEC=[('logo','Logo final del videojuego',1),('icon','Arte para el archivo ejecutable (ícono)',21),('vert','Arte promocional vertical',41),('horz','Arte promocional horizontal',61),('desc','Descripción del juego (con imágenes y GIFs)',81)]
W,Ht=1280,800
c=canvas.Canvas(OUT,pagesize=(W,Ht));c.setTitle('Strategic Point - 100 propuestas de material de marketing')
def page(w=W,h=Ht):
    c.setPageSize((w,h));c.setFillColor(BG);c.rect(0,0,w,h,fill=1,stroke=0)
def text(x,y,s,size,col=FG,font='Helvetica',maxw=None,lead=1.3):
    c.setFillColor(col);c.setFont(font,size)
    for ln in (simpleSplit(s,font,size,maxw) if maxw else [s]):
        c.drawString(x,y,ln);y-=size*lead
    return y
def pic(path,x,y,maxw,maxh):
    im=Image.open(path);k=min(maxw/im.width,maxh/im.height);w,h=im.width*k,im.height*k
    c.drawImage(path,x+(maxw-w)/2,y+(maxh-h)/2,w,h);return w,h
def num(n): return f'out/{next(s for s,_,a in SEC if a<=n<a+20)}{(n-1)%20:02d}.jpg'
# portada
page();pic('out/horz19.jpg',0,0,W,Ht-70)
text(40,Ht-42,'STRATEGIC POINT  ·  100 propuestas de material de marketing',28,AM,'Helvetica-Bold');c.showPage()
page();y=text(80,700,'Cómo leer este documento',40,AM,'Helvetica-Bold')-20
for s,t,a in SEC:
    c.bookmarkPage('idx'+s);y=text(80,y,f'{a} a {a+19}    {t}',24)-10
    c.linkRect('',s,(80,y+20,700,y+52),relative=0)
y-=20
for p in ['Dentro de cada bloque van de la más simple a la más completa: la última de cada bloque (20, 40, 60, 80 y 100) es la recomendada. El orden es un criterio de diseño, no una prueba con jugadores.',
          'El arte está renderizado con los modelos 3D y la textura del propio juego. Las capturas son del juego, de diciembre (las de octubre mostraban arte anterior), recortadas y aclaradas porque el nivel es nocturno. Explosiones, humo, marcas y algunos encuadres son composiciones promocionales y no muestran una partida real.',
          'Los cuadros marcados GIF muestran cuatro momentos de la animación. Los GIF animados están en la carpeta kit_recomendado.',
          'Las poses de los soldados salen de las animaciones de fusil que usa el juego: apuntar, disparar, correr, agacharse y caminar.',
          'El tráiler es un video aparte: trailer/Strategic_Point_trailer.mp4. Cada toma dice arriba a la derecha si es captura del juego o recreación animada.','La auditoría de todo el material, con lo que se cambió y lo que falta, está en AUDITORIA.md.']:
    y=text(80,y,p,18,GR,maxw=1100)-12
c.showPage()
for s,t,a in SEC:
    page();c.bookmarkPage(s);c.addOutlineEntry(f'{a}-{a+19} {t}',s,0)
    text(40,Ht-60,t,34,AM,'Helvetica-Bold');text(40,Ht-90,f'Propuestas {a} a {a+19}',18,GR)
    cols=4 if s in('logo','horz') else 5 if s in('icon','desc') else 7
    rows=(20+cols-1)//cols;cw=(W-60)/cols;ch=(Ht-130)/rows
    for i in range(20):
        x=30+(i%cols)*cw;y=Ht-110-(i//cols+1)*ch
        f=f'out/{s}{i:02d}.jpg'
        if s=='desc':
            im=Image.open(f);im.crop((0,0,im.width,min(im.height,600))).save('_t%d.jpg'%i);f='_t%d.jpg'%i
        pic(f,x+5,y+20,cw-10,ch-28);text(x+8,y+6,str(a+i),13,FG,'Helvetica-Bold')
        c.linkRect('',f'p{a+i}',(x,y,x+cw,y+ch),relative=0)
    c.showPage()
    for i in range(20):
        n=a+i;m=M[s+str(i)];f=f'out/{s}{i:02d}.jpg';best=i==19
        def head(x,y,maxw):
            y=text(x,y,f'PROPUESTA {n} / 100',18,AM,'Helvetica-Bold')-22
            y=text(x,y,m['title'],30,FG,'Helvetica-Bold',maxw,1.15)-8
            if best:y=text(x,y,'RECOMENDADA DEL BLOQUE',15,AM,'Helvetica-Bold')-8
            return text(x,y,m['note'],17,GR,maxw=maxw)
        if s=='desc':
            h=m['h'];page(900,h+170);c.bookmarkPage(f'p{n}')
            head(30,h+142,840);c.drawImage(f,0,0,900,h)
        else:
            page();c.bookmarkPage(f'p{n}');y=head(40,Ht-60,270)
            text(40,40,t,12,GR,maxw=270)
            if s=='icon':
                pic(f,360,110,580,580)
                for sz,yy in ((180,500),(96,370),(64,276),(32,214),(16,170)):
                    c.drawImage(f,1020,yy,sz*.999,sz*.999) if sz<180 else c.drawImage(f,1020,yy,180,180)
                    text(1215,yy+4,f'{sz}px',12,GR)
            elif s=='vert':
                pic(f,380,30,520,740)
                text(930,560,'Cápsula vertical',13,GR);text(930,540,'600 × 900 px',13,GR)
                c.drawImage(f,930,300,140,210)
                text(930,282,'Vista en miniatura',12,GR)
            else:
                pic(f,340,40,900,720)
                if s=='logo':
                    c.drawImage(f,40,120,240,120);text(40,102,'Prueba a tamaño chico',12,GR)
        c.addOutlineEntry(f'{n}. {m["title"]}',f'p{n}',1)
        c.showPage()
from extra import extra
extra(c,page,text,pic,AM,GR,FG,H,W,Ht)
page();c.bookmarkPage('kit');c.addOutlineEntry('Kit recomendado','kit',0)
text(40,Ht-55,'Kit recomendado',34,AM,'Helvetica-Bold')
pic('out/logo19.jpg',40,440,560,280);text(40,425,'20 · Logo',14)
pic('out/horz19.jpg',640,420,600,320);text(640,405,'80 · Horizontal',14)
pic('out/vert19.jpg',40,50,230,345);text(40,32,'60 · Vertical',14)
pic('out/icon19.jpg',320,110,260,260);text(320,92,'40 · Ícono',14)
text(640,340,'100 · Descripción',20,FG,'Helvetica-Bold')
text(640,305,'Es la propuesta 100 de este documento. El archivo suelto está en la carpeta kit_recomendado, junto con el .ico y los GIF.',16,GR,maxw=580)
c.showPage();c.save();print(os.path.getsize(OUT)/1e6,'MB')
