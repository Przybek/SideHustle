"""Author the expansion's street centrelines and blocks. Run from SideHustle using Python 3, NumPy and Pillow. Map labels use the Windows Segoe UI fonts."""
from pathlib import Path
import math, random, json
from PIL import Image, ImageDraw, ImageFont

out=Path('Assets/Resources/PinebayRegion.json')
rand=random.Random(3842)
roads=[]
plots=[]
def road(width,*pts,bend=False):
    if bend:
        for i in range(3):
            curved=[pts[0]]
            for a,b in zip(pts,pts[1:]):
                for k in (.25,.75):
                    curved.append(tuple(a[j]*(1-k)+b[j]*k for j in (0,1)))
            pts=curved+[pts[-1]]
    roads.append(dict(w=width,points=[dict(x=round(x,2),z=round(z,2)) for x,z in pts]))
def grid(xs,zs,north):
    for x in xs:
        road(14 if x in (0,720) else 10,(x,(320 if x<=240 else 352) if north else zs[0]),(x,zs[-1]))
    for z in zs:road(14 if z in (0,192,416) else 10,(xs[0],z),(xs[-1],z))
    for ix,(a,b) in enumerate(zip(xs,xs[1:])):
        for iz,(c,d) in enumerate(zip(zs,zs[1:])):
            kind=rand.choice([0,0,1,1,1,2])
            if (ix+iz*3)%9==2:kind=3
            if (a in [-80,0] and north) or (not north and a==720 and 0<=c<250):kind=0
            plots.append(dict(x=(a+b)/2,z=(c+d)/2,w=b-a-16,d=d-c-16,kind=kind,h=rand.randrange(40,100)))
grid(list(range(-320,401,80)),[352,416,480,544],True)
grid([560,640,720,800,880],[-256,-192,-128,-64,0,64,128,192,256,320,416],False)
# Four river crossings. Old Town and the casino have direct access.
for z in [416,192,0,-256]: road(16 if z in (0,192) else 12,(400,z),(560,z))
# Curving streets instead of the two outer rows of square subdivisions.
road(13,(240,0),(400,0))
road(12,(240,192),(400,192))
road(11,(240,-64),(320,-64))
road(11,(240,-128),(320,-128))
road(10,(240,-192),(302,-187),(366,-207),(400,-256),bend=True)
road(10,(320,0),(320,-129),(344,-145),(386,-135),(404,-67),(371,-19),(366,0),bend=True)
road(9,(240,64),(292,55),(357,71),(387,129),(360,192),bend=True)
road(9,(320,0),(321,70),(293,93),(266,124),(289,158),(310,192),bend=True)
road(8,(240,128),(264,128))
road(8,(365,88),(405,66),(398,36),bend=True)
road(10,(240,256),(280,234),(336,244),(380,301),(400,352),bend=True)
road(10,(279,192),(299,233),(290,283),(320,352),bend=True)
road(9,(240,320),(270,313),(300,296),bend=True)
road(9,(387,192),(404,244),(354,257),bend=True)
road(11,(-400,-192),(-400,-320))
road(10,(-400,-255),(-318,-242),(-240,-315),(-144,-327),(-51,-294),(-36,-240),(0,-192),bend=True)
road(10,(-240,-192),(-262,-245),(-240,-320),bend=True)
road(10,(-160,-192),(-145,-237),(-65,-270),(-53,-302),(0,-320),bend=True)
road(8,(-82,-269),(-86,-288),(-113,-288),bend=True)
road(11,(0,-320),(89,-305),(122,-253),(155,-255),(233,-289),(240,-320),bend=True)
road(10,(80,-192),(101,-239),(127,-262),bend=True)
road(9,(240,-192),(252,-224),(244,-261),(225,-289),bend=True)
road(8,(247,-224),(207,-224))
road(10,(400,-256),(319,-273),(261,-310),(240,-320),bend=True)

road(12,(-400,320),(-400,495),(-361,544),(-320,544),bend=True)
road(11,(-400,416),(-320,416))
road(10,(-240,544),(-182,608),(22,624),(164,572),(240,544),bend=True)
road(14,(240,544),(371,546),(430,476),(400,416),bend=True)
road(12,(560,416),(627,516),(802,557),(958,508),(1038,397),(992,303),(880,256),bend=True)
road(11,(720,416),(720,537))
road(12,(880,416),(918,372),(1030,390),bend=True)
road(13,(880,192),(995,192),(1123,120),(1101,23),(968,-2),(929,-94),(1084,-142),(1086,-235),(993,-327),(880,-256),bend=True)
road(10,(880,0),(996,0))
road(10,(880,-128),(957,-128),(995,-116),bend=True)
road(10,(880,320),(929,269),(994,192),bend=True)
road(11,(1103,50),(1143,-22),(1117,-87),(1040,-105),(1018,-136),bend=True)
road(12,(560,-256),(567,-391),(695,-533),(914,-525),(1040,-426),(993,-309),bend=True)
road(10,(720,-256),(724,-324),(810,-388),(938,-350),(974,-312),bend=True)
road(9,(810,-388),(785,-462),(792,-530),bend=True)
road(12,(400,-320),(372,-461),(252,-563),(57,-534),(-32,-416),(-176,-477),(-306,-546),(-397,-504),(-400,-320),bend=True)
road(10,(-240,-320),(-244,-397),(-187,-427),(-176,-477),bend=True)
road(10,(0,-320),(-4,-384),(-41,-433),bend=True)
road(9,(240,-320),(272,-428),(232,-459),(110,-441),(57,-534),bend=True)
road(10,(160,-320),(129,-367),(108,-460),bend=True)
road(10,(400,-256),(400,-320))
import numpy as np
def traced(r): return [(p['x'],p['z']) for p in r['points']]
def pixel(x,z):return (round((x+420)*2),round((660-z)*2))
def smooth(t):
    t=np.clip(t,0,1)
    return t*t*(3-2*t)
def field(x,z):
    # Height in metres. Level the downtown blocks and allow wooded flanks
    # to build up gradually on the approaches to the parkway.
    def knoll(cx,cz,sx,sz):return np.exp(-((x-cx)/sx)**2-((z-cz)/sz)**2)
    a=np.sin(x/22)*np.sin(z/31)+.44*np.sin((x+z)/10)+.27*np.cos(x/6-z/12)
    west=(4+23*knoll(-310,-445,114,145)+38*knoll(132,-538,158,134)+
        14*knoll(-25,-312,99,77)+21*knoll(392,-338,57,105)+
        11*knoll(-355,-281,81,61)+3*np.sin(x/52+z/62)+a*1.38)
    west*=smooth((-z-196)/82)*smooth((433-x)/95)*smooth((x+415)/45)
    for cx,cz in [(-110,-288),(210,-224)]:
        west*=smooth((np.hypot((x-cx)*.73,z-cz)-15)/57)
    north=(8+17*knoll(-152,633,177,70)+2*a)*smooth((z-551)/130)*smooth((439-x)/98)
    east=(5+42*knoll(1123,66,156,217)+22*knoll(1092,434,195,150)+
        27*knoll(1030,-331,170,135)+1.4*a+3*np.cos(z/47))*smooth((x-889)/182)
    east+=(15+16*knoll(694,566,136,127)+a)*smooth((z-425)/190)*smooth((x-524)/180)*smooth((1076-x)/248)
    east+=(10+23*knoll(747,-567,146,153)+2*a)*smooth((-z-265)/185)*smooth((x-524)/140)*smooth((1089-x)/270)
    oak=(4+5*knoll(329,121,53,70)+6*knoll(346,258,64,58)+.85*a)*smooth((x-246)/65)*smooth((425-x)/60)*smooth((343-z)/56)*smooth((z-6)/64)
    oak*=smooth((np.hypot(x-280,z-96)-9)/47)*smooth(np.abs(z-192)/50)
    return np.maximum(west+north+east+oak,0)
zz,xx=np.mgrid[-620:661:4,-420:1181:4].astype(float)
heights=field(xx,zz)
# Subtle, short wavelength relief under the pines.
heights+=np.maximum(0,np.minimum(heights/3,1))*(np.cos(xx*.53+zz*.23)*.23+np.sin(zz*.71)*.14)
rr=random.Random(2741)
homes=[]
roadsXY=[(a,b) for r in roads for a,b in zip(traced(r),traced(r)[1:])]
def dist(x,z,a,b):
    dx,dz=b[0]-a[0],b[1]-a[1]
    t=max(0,min(1,((x-a[0])*dx+(z-a[1])*dz)/max(.001,dx*dx+dz*dz)))
    return math.hypot(a[0]+t*dx-x,a[1]+t*dz-z)
for r in roads:
    pts=traced(r); skip=rr.uniform(10,23)
    for (x0,z0),(x1,z1) in zip(pts,pts[1:]):
        length=math.hypot(x1-x0,z1-z0)
        if length<.1:continue
        dx,dz=(x1-x0)/length,(z1-z0)/length
        while skip<length:
            px,pz=x0+dx*skip,z0+dz*skip
            side=rr.choice([-1,1]);offset=rr.uniform(17,26)*side
            x,z=px-dz*offset,pz+dx*offset
            skip+=rr.uniform(14,32)
            if not (254<x<409 and -179<z<323 or 913<x<1149 and -275<z<392 or 581<x<896 and 451<z<575):continue
            if (x<330 and z<12) or min(math.hypot(x-a,z-b) for a,b in [(280,96),(360,-160)])<15:continue
            if any(math.hypot(x-a['x'],z-a['z'])<rr.uniform(21,30) for a in homes):continue
            if min(dist(x,z,a,b) for a,b in roadsXY)<15:continue
            homes.append(dict(x=round(x,2),z=round(z,2),yaw=round(math.degrees(math.atan2(px-x,pz-z))+rr.uniform(-14,14),1),px=round(px,2),pz=round(pz,2),style=rr.randrange(5)))
        skip-=length
for h in homes:
    blend=smooth((np.hypot(xx-h['x'],zz-h['z'])-8.5)/9)
    level=float(field(h['x'],h['z']))
    heights=heights*blend+(1-blend)*level
# Limit the slope across the wheelbase without rounding the river banks.
for i in range(20):
    for axis in (0,1):
        for direction in [-1,1]:
            other=np.roll(heights,direction,axis)
            edge=[slice(None),slice(None)];edge[axis]=0 if direction==1 else -1
            other[tuple(edge)]=heights[tuple(edge)]
            heights=np.minimum(heights,other+1.01)
river=480+10*np.sin(zz/100)+5*np.sin(zz/53)
heights-=3.4*smooth((36-np.abs(xx-river))/11)
heights.astype('<f4').tofile(out.with_name('PinebayHeights.bytes'))
print('Homes',len(homes),'Min / max',heights.min(),heights.max())
# World-space material mask. R = pavement, G = centre line, B = gravel driveway.
# Store a short signed-distance ramp so curved asphalt edges are smooth even
# at street level. The shader and navigation both sample this same bitmap.
mask=np.zeros((2560,3200,3),dtype=np.uint8)
def paint(a,b,r,channel):
    x,z=a
    dx,dz=b[0]-x,b[1]-z
    u,v=pixel(*a);s,t=pixel(*b)
    pad=math.ceil(2*r+4)
    left,right=max(0,min(s,u)-pad),min(3200,max(s,u)+pad)
    top,bottom=max(0,min(t,v)-pad),min(2560,max(t,v)+pad)
    y,i=np.ogrid[top:bottom,left:right]
    rx=(i+.5)*.5-420-x
    rz=660-(y+.5)*.5-z
    q=np.clip((rx*dx+rz*dz)/max(.0001,dx*dx+dz*dz),0,1)
    dist=np.hypot(rx-dx*q,rz-dz*q)
    raw=np.clip(1-dist*dist*.48 if channel==1 else .5+(r-dist)/(1.65 if channel==0 else .92),0,1)
    target=mask[top:bottom,left:right,channel]
    np.maximum(target,np.rint(raw*255).astype('uint8'),out=target)
for h in homes:
    paint((h['px'],h['pz']),(h['x'],h['z']),1.36,2)
for r in roads:
    pts=traced(r)
    for a,b in zip(pts,pts[1:]):
        paint(a,b,r['w']*.5,0)
        if r['w']>=10:paint(a,b,.30,1)
Image.fromarray(mask).save(out.with_name("PinebaySurface.bytes"),format='PNG')
out.write_text(json.dumps(dict(roads=roads,plots=plots,homes=homes),separators=(',',':')),encoding='utf8')
# Orthographic diagram. Existing core footprints are illustrative, new roads share the game data.
def drawplan(scale,name):
    f=scale
    im=Image.new("RGB",(int(1960*f),int(1540*f)),"#11232c")
    g=ImageDraw.Draw(im)
    def xy(x,z):return (round((x+505)*f),round((811-z)*f))
    def path(ps,c,w):g.line([xy(x,z) for x,z in ps],fill=c,width=max(1,round(w*f)),joint="curve")
    def box(x,z,w,d,c,r=0):
        g.rounded_rectangle([xy(x-w/2,z+d/2),xy(x+w/2,z-d/2)],radius=round(r*f),fill=c)
    def disk(x,z,r,c):
        g.ellipse([xy(x-r,z+r),xy(x+r,z-r)],fill=c)
    def text(x,z,s,size,c="#fff2d6",font='segoeuib',anchor="mm",stroke=0):
        face=ImageFont.truetype("C:/Windows/Fonts/"+font+".ttf",round(size*f))
        g.text(xy(x,z),s,font=face,fill=c,anchor=anchor,stroke_width=round(stroke*f),stroke_fill="#162a33")
    rng=random.Random(838)
    text(-430,742,"PINEBAY",64,font="seguibl",anchor="lm")
    text(-108,736,"RELIEF & STREETS    /    03",23,"#79cfc1",anchor="lm")
    text(1178,735,"1 600 × 1 280 m     •     2,05 km²",26,anchor="rm")
    box(380,20,1600,1280,"#5c937b")
    box(-90,72,660,528,"#d4b68f")
    box(0,449,817,211,"#ccb698")
    box(720,80,357,703,"#d9b795")
    box(-325,67,170,521,"#a3afab")
    box(0,194,480,260,"#cb9d80")
    # Slope shading and contours from the same metres sampled at runtime.
    fieldIm=Image.fromarray(heights[::-1].astype('float32'))
    H=np.asarray(fieldIm.resize((round(1600*f),round(1280*f)),Image.Resampling.BILINEAR))
    dz,dx=np.gradient(H)
    shade=np.clip(1+(dx+dz)*f*1.07,.59,1.31)
    land=np.stack([np.interp(H,[0,11,26,48],vals) for vals in [[97,96,164,221],[157,133,156,215],[115,90,93,168]]],axis=2)*shade[:,:,None]
    line=np.floor(H/5)
    contours=(line!=np.roll(line,1,axis=0))|(line!=np.roll(line,1,axis=1))
    land[contours]*=.72
    relief=Image.fromarray(np.uint8(np.clip(land,0,255)))
    im.paste(relief,xy(-420,660),Image.fromarray(np.uint8(H>.15)*255))
    for k in range(3100):
        x,z=rng.randint(-405,1164),rng.randint(-607,647)
        if -410<x<245 and -190<z<551 or 537<x<899 and -270<z<438:continue
        disk(x,z,rng.randint(3,10),rng.choice(["#3e795f","#428067","#689f7a"]))
    # River and the western waterfront.
    box(-447,20,54,1280,"#356782")
    stream=[(480+10*math.sin(z/100)+5*math.sin(z/53),z) for z in range(-620,661,4)]
    path(stream,"#94baa2",70);path(stream,"#356782",56);path(stream,"#407492",38)
    for x in range(-400,400,80):
        for z in range(-320,320,64):
            colour="#45616a" if x< -240 else "#756555" if x>=240 else "#815b52" if z<64 else "#564957"
            if z<-192 or x>=240:continue
            if (x,z) in [(0,64),(-160,-64),(-240,192),(80,-192)]:box(x+40,z+32,66,50,"#619768");continue
            count=3 if x< -240 or x>=240 else 4
            for j in range(count):
                for s in (-1,1):
                    box(x+10+60*(j+.5)/count,z+32+s*15,60/count-3,rng.randint(11,19),colour,1)
    for p in plots:
        x,z,w,d,k=[p[a] for a in ('x','z','w','d','kind')]
        if k==3:box(x,z,w,d,'#4e8d73');continue
        for a in (-1,1):
            for b in (-1,1):
                box(x+a*w*.233,z+b*d*.222,w*.39,d*.34,["#394556","#725152","#84786a"][k],2)
    gridlines= [([(x,-192),(x,320)],12 if x==0 else 9) for x in range(-400,241,80)]
    gridlines+= [([(-400,z),(240,z)],12 if z==0 else 9) for z in range(-192,321,64)]
    lines=gridlines+[([(pt['x'],pt['z']) for pt in r['points']],r['w']) for r in roads]
    for ps,w in lines:path(ps,"#3d5051",w+3)
    for ps,w in lines:path(ps,"#fff1c8" if w<12 else "#ffbd68",w)
    for h in homes:
        x,z=h['x'],h['z']
        path([(x,z),(h['px'],h['pz'])],"#dac8a6",3)
        angle=math.radians(h['yaw'])
        def roof(u,v):
            return xy(x+u*math.cos(angle)+v*math.sin(angle),z+v*math.cos(angle)-u*math.sin(angle))
        g.polygon([roof(a,b) for a,b in [(-7,-6),(7,-6),(7,6),(-7,6)]],fill=["#974932","#623f38","#394660","#875551","#523e3c"][h["style"]],outline='#f4deb2')
    for x,z in [(1124,66),(-310,-445),(132,-538),(1006,-331),(760,555),(686,-569),(-155,622),(-355,-281),(377,-342)]:
        height=heights[round((z+620)/4),round((x+420)/4)]
        text(x,z,"▲ "+str(round(height))+" m",17,stroke=3)
    for z in [416,192,0,-256]:path([(428,z),(535,z)],"#f67c4c",12)
    text(-453,318,"N",23);path([(-464,351),(-453,388),(-442,351),(-453,360),(-464,351)],"#ffffe8",4)
    for x,z,s in [(-318,196,"WEST DOCKS"),(32,220,"DOWNTOWN"),(24,49,"OLD TOWN"),(12,-125,"SOUTH END"),(327,123,"OAK HEIGHTS"),(-63,485,"NORTHBANK"),(719,144,"GLASS YARD"),(1043,112,"CROWN HILL"),(780,-334,"CEDAR RUN"),(-13,-268,"PINE WOODS"),(191,-489,"TIMBER PASS")]:
        text(x,z,s,19,stroke=4)
    pins=[(22,-23,"Moving Day"),(40,12,"Pine Pawn"),(120,144,"Lucky Gull"),(-280,-32,"Salvage"),(280,-32,"Lot 07"),(760,-32,"Night Market"),(1080,-144,"Ridge road"),(0,416,"Northbank"),(-120,-288,"Ranger cabin")]
    text(1215,620,"PUNKTY",22,"#76cdba",anchor="lm")
    for i,(x,z,label) in enumerate(pins):
        for u,v in [(x,z),(1229,565-i*57)]:
            disk(u,v,17,"#172b38");disk(u,v,13,"#fff2d2" if i!=0 else "#fd8253");text(u,v-1,str(i+1),16,"#152930",font="seguibl")
        text(1258,565-i*57,label,20,anchor="lm")
    text(1215,-7,"LEGENDA",22,"#76cdba",anchor="lm")
    for i,(label,col) in enumerate([("wieżowce","#564957"),("kamienice","#996258"),("zieleń","#5c937b"),("arterie","#ffbd68"),("mosty","#f67c4c"),("ulice","#fff1c8"),("woda","#407492")]):
        z=-67-52*i;box(1229,z,28,21,col,4);text(1258,z,label,20,anchor="lm")
    path([(1214,-515),(1414,-515)],"#fff2d6",4)
    for x in [1214,1314,1414]:path([(x,-506),(x,-524)],"#fff2d6",3)
    text(1214,-544,"0",16,anchor="lm");text(1414,-544,"200 m",16,anchor="rm")
    text(-430,-669,"SIDE HUSTLE     /     PLAN DZIELNIC I DRÓG",19,"#7dccbf",anchor="lm")
    text(1178,-669,"Poziomice co 5 m   •   dachy schematyczne   •   północ u góry",18,anchor="rm")
    im.save(name)
drawplan(1.5,"Pinebay-Plan.png")
if Path("../Playtest072").is_dir():drawplan(.68,"../Playtest072/preview.png")
