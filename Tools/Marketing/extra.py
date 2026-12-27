# paginas extra: antes y ahora, kit de tienda, miniaturas y registro de iteraciones
import csv,os
def extra(c,page,text,pic,AM,GR,FG,H,W,Ht):
    if os.path.exists('out_v1/horz19.jpg'):
     page();c.bookmarkPage('antes');c.addOutlineEntry('Antes y ahora','antes',0)
     text(40,Ht-55,'Antes y ahora',34,AM,'Helvetica-Bold')
     for i,(a,b,lab) in enumerate([('out_v1/horz19.jpg','out/horz19.jpg','Horizontal'),('out_v1/vert19.jpg','out/vert19.jpg','Vertical'),('out_v1/icon19.jpg','out/icon19.jpg','Ícono')]):
         x=40+i*410;text(x,685,lab,18,FG,'Helvetica-Bold');text(x,660,'Antes',13,GR);pic(a,x,400,380,250);text(x,375,'Ahora',13,AM);pic(b,x,110,380,250)
     text(40,80,'Cambios: el héroe ocupa más y se le ve la cara (antes el casco la tapaba), dispara en vez de posar, sin frases sobre el arte, contraluz, explosión con brillo, anillos de selección y un mismo color para toda la campaña.',15,GR,maxw=1200)
     c.showPage()
    page();c.bookmarkPage('tienda');c.addOutlineEntry('Kit de tienda','tienda',0)
    text(40,Ht-55,'Kit de tienda, en los tamaños de Steam',34,AM,'Helvetica-Bold')
    for f,l,x,y,w,h in [('main','Cápsula principal 1232×706',40,390,580,330),('header','Cabecera 920×430',640,450,600,270),('hero','Fondo de biblioteca 1920×620, sin texto',640,230,600,190),
        ('small','Cápsula chica 462×174',40,230,370,140),('vertical','Vertical 748×896',40,30,160,170),('library','Biblioteca 600×900',230,30,150,170),('icon','Ícono 512×512',410,30,170,170)]:
        pic(f'final/{f}.png',x,y,w,h);text(x,y-14,l,12,GR)
    c.showPage()
    page();c.bookmarkPage('mini');c.addOutlineEntry('Prueba en miniatura','mini',0)
    text(40,Ht-55,'Así se ve en una lista de la tienda',34,AM,'Helvetica-Bold')
    for i in range(3):
        y=560-i*150;c.setFillColor(H('#1b2838'));c.rect(200,y,880,110,fill=1,stroke=0)
        if i==1: pic('final/small.png',215,y+10,240,90);text(480,y+62,'Strategic Point',22,FG,'Helvetica-Bold');text(480,y+34,'Acción, estrategia',14,GR)
        else:
            c.setFillColor(H('#33465c'));c.rect(215,y+10,240,90,fill=1,stroke=0);c.rect(480,y+62,220,16,fill=1,stroke=0);c.rect(480,y+34,120,11,fill=1,stroke=0)
    text(200,190,'Las otras dos filas son marcadores vacíos, no juegos reales.',14,GR)
    c.showPage()
    R=list(csv.DictReader(open('iteraciones.csv')))
    page();c.bookmarkPage('iter');c.addOutlineEntry('200 iteraciones','iter',0)
    text(40,Ht-55,f'{len(R)} iteraciones automáticas',34,AM,'Helvetica-Bold')
    y=text(40,Ht-90,'En cada una se cambió uno o dos parámetros, se renderizó la pieza, se midió su miniatura y el cambio se conservó solo si subía el puntaje. El puntaje es una fórmula propia (color, separación del fondo, tamaño, título, luz, recortes): no mide clics ni reemplaza una prueba con personas. Después se corrigió a ojo lo que la fórmula no veía, así que el arte final no coincide exactamente con el ganador de la fórmula.',15,GR,maxw=1200)
    text(40,42,'Segunda ronda: otras 200 iteraciones sobre el arte final, penalizando todo personaje que pise el título (registro en iteraciones2.csv). Después de la auditoría se cambió la pose del héroe a mano y se volvió a comprobar que ningún personaje toca el título.',14,FG,maxw=1200)
    names={'main':'Cápsula principal','vertical':'Vertical','header':'Cabecera','library':'Biblioteca','small':'Cápsula chica','icon':'Ícono'}
    for k,(f,n) in enumerate(names.items()):
        rows=[r for r in R if r['pieza']==f];v=[float(r['mejor']) for r in rows];x0,y0=40+(k%3)*410,90+(1-k//3)*260;w,h=370,180
        c.setStrokeColor(H('#2a3140'));c.rect(x0,y0,w,h,fill=0,stroke=1)
        c.setStrokeColor(AM);c.setLineWidth(3);pts=[(x0+i*w/(len(v)-1),y0+val/100*h) for i,val in enumerate(v)]
        for a,b in zip(pts,pts[1:]):c.line(*a,*b)
        c.setLineWidth(1)
        text(x0,y0+h+10,f'{n}: {len(rows)} iteraciones, {sum(r["conservada"]=="si" for r in rows)} cambios conservados',13,FG,'Helvetica-Bold')
        text(x0+8,y0+10,f'puntaje {v[0]:.0f} → {v[-1]:.0f} (de 100)',12,GR)
    c.showPage()
