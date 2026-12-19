"""Original textured game-ready meshes for Dala Runner, made in Blender 4.3.
Run: blender -b -t 4 -P ArtSource/build_models.py
Exports editable FBX files plus a preview rendered from the actual models.
"""
import bpy, math, random, os
from pathlib import Path
from mathutils import Vector
from math import pi,sin,cos
R=Path(__file__).resolve().parents[1]; OUT=R/'Assets/Resources/Dala/Models'; TEX=R/'Assets/Resources/Dala/Textures'
OUT.mkdir(parents=True,exist_ok=True)
random.seed(322)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
mats={}
def mat(name,color,rough=.65,metal=0,tex=None):
 m=bpy.data.materials.new('DR_'+name);m.diffuse_color=(*color,1);m.use_nodes=True
 nd=m.node_tree.nodes; p=nd['Principled BSDF'];p.inputs['Base Color'].default_value=(*color,1);p.inputs['Roughness'].default_value=rough;p.inputs['Metallic'].default_value=metal
 if tex:
  img=nd.new('ShaderNodeTexImage');img.image=bpy.data.images.load(str(TEX/(tex+'.png')),check_existing=True);img.interpolation='Linear';m.node_tree.links.new(img.outputs['Color'],p.inputs['Base Color'])
  img2=nd.new('ShaderNodeTexImage');img2.image=bpy.data.images.load(str(TEX/(tex+'_N.png')),check_existing=True);img2.image.colorspace_settings.name='Non-Color';norm=nd.new('ShaderNodeNormalMap');norm.inputs['Strength'].default_value=.35;m.node_tree.links.new(img2.outputs['Color'],norm.inputs['Color']);m.node_tree.links.new(norm.outputs['Normal'],p.inputs['Normal'])
 mats[name]=m;return m
for n,c,r in [('Stone',(.18,.17,.14),.81),('Sandstone',(.4,.31,.17),.8),('Path',(.33,.21,.104),.9),('Grass',(.24,.28,.10),.92),('Wood',(.13,.06,.022),.68),('DarkWood',(.06,.03,.012),.8),('Canvas',(.65,.54,.36),.88),('Teal',(.025,.12,.12),.84),('Indigo',(.04,.05,.14),.85),('Wine',(.18,.035,.027),.83),('Cream',(.66,.48,.29),.82),('Leather',(.08,.03,.014),.61),('Fur',(.45,.32,.19),.94),('Rug',(.45,.11,.035),.86)]:mat(n,c,r,tex=n)
mat('Gold',(.83,.48,.105),.27,.78);mat('Brass',(.48,.27,.071),.33,.72);mat('Iron',(.19,.20,.20),.42,.72);mat('Skin',(.48,.25,.13),.65);mat('SkinLight',(.62,.37,.22),.68);mat('Hair',(.027,.019,.014),.68);mat('Eye',(.045,.033,.022),.36);mat('EyeWhite',(.85,.8,.68),.48)
mat('Tile',(.025,.23,.21),.32,.17);mat('RedEnamel',(.38,.034,.02),.34,.22);mat('Ivory',(.76,.65,.46),.7);mat('Mountain',(.19,.225,.21),.89,tex='Stone');mat('Snow',(.83,.86,.86),.85);mat('GrassBlade',(.29,.34,.12),.88)
roots={}
def empty(n,loc=(0,0,0),parent=None):
 o=bpy.data.objects.new(n,None);bpy.context.collection.objects.link(o);o.location=loc
 if parent:o.parent=parent
 return o
def parent_world(o,p):
 if p:
  bpy.context.view_layer.update();mw=o.matrix_world.copy();o.parent=p;o.matrix_world=mw
 return o
def finish(o,n,m,p=None,smooth=False):
 o.name=n
 if m:o.data.materials.append(mats[m])
 if smooth:
  for f in o.data.polygons:f.use_smooth=True
 parent_world(o,p);return o
def bevel(o,w=.025,seg=2):
 mod=o.modifiers.new('Soft edges','BEVEL');mod.width=w;mod.segments=seg
 mod=o.modifiers.new('Weighted normals','WEIGHTED_NORMAL');return o
def cube(n,loc,dim,m,p=None,bev=.025,rot=None):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc);o=bpy.context.object;o.dimensions=dim
 if rot:o.rotation_euler=rot
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);finish(o,n,m,p)
 if bev:bevel(o,bev,2)
 return o
def ell(n,loc,sc,m,p=None,segments=20,rings=12,rot=None):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=segments,ring_count=rings,radius=1,location=loc);o=bpy.context.object;o.scale=sc
 if rot:o.rotation_euler=rot
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return finish(o,n,m,p,True)
def cyl(n,a,b,r,m,p=None,verts=20,r2=None,bev=.006):
 a=Vector(a);b=Vector(b);d=b-a
 if r2 is None:bpy.ops.mesh.primitive_cylinder_add(vertices=verts,radius=r,depth=d.length,location=(a+b)/2)
 else:bpy.ops.mesh.primitive_cone_add(vertices=verts,radius1=r,radius2=r2,depth=d.length,location=(a+b)/2)
 o=bpy.context.object;o.rotation_euler=d.to_track_quat('Z','Y').to_euler();finish(o,n,m,p,True)
 if bev:bevel(o,bev,2)
 return o
def torus(n,loc,major,minor,m,p=None,rot=(0,0,0),segments=36):
 bpy.ops.mesh.primitive_torus_add(major_segments=segments,minor_segments=10,location=loc,major_radius=major,minor_radius=minor,rotation=rot);return finish(bpy.context.object,n,m,p,True)
def mesh(n,verts,faces,m,p=None,smooth=False,uv=None):
 d=bpy.data.meshes.new(n);d.from_pydata(verts,[],faces);d.update();o=bpy.data.objects.new(n,d);bpy.context.collection.objects.link(o);finish(o,n,m,p,smooth)
 if uv:
  lay=d.uv_layers.new()
  for poly in d.polygons:
   for li in poly.loop_indices:lay.data[li].uv=uv[d.loops[li].vertex_index]
 return o
def tube(n,pts,r,m,p=None):
 # Convert 3D ornamental wiring to an actual mesh.
 cu=bpy.data.curves.new(n,'CURVE');cu.dimensions='3D';cu.resolution_u=2;cu.bevel_depth=r;cu.bevel_resolution=2
 sp=cu.splines.new('POLY');sp.points.add(len(pts)-1)
 for co,pt in zip(sp.points,pts):co.co=(*pt,1)
 ob=bpy.data.objects.new(n,cu);bpy.context.collection.objects.link(ob);bpy.ops.object.select_all(action='DESELECT');ob.select_set(True);bpy.context.view_layer.objects.active=ob;bpy.ops.object.convert(target='MESH');return finish(bpy.context.object,n,m,p,True)
def loft(n,rings,m,p=None,seg=24,wrinkle=.025):
 # rings: (z, horizontal radius x, depth radius y, center x, center y)
 verts=[];uv=[]
 for j,(z,rx,ry,x,y) in enumerate(rings):
  for i in range(seg+1):
   a=2*pi*i/seg;f=1+wrinkle*sin(a*5+j*.7)+wrinkle*.6*cos(a*9-j*.55);verts.append((x+rx*cos(a)*f,y+ry*sin(a)*f,z));uv.append((i/seg,j/(len(rings)-1)))
 faces=[]
 for j in range(len(rings)-1):
  for i in range(seg):
   a=j*(seg+1)+i;faces.append((a,a+1,a+seg+2,a+seg+1))
 faces.append(tuple(range(seg-1,-1,-1)));faces.append(tuple((len(rings)-1)*(seg+1)+i for i in range(seg)))
 return mesh(n,verts,faces,m,p,True,uv)
def spiral(n,x,y,z,s,m,p):
 for sign in [-1,1]:
  pts=[(x+sign*s*(.15+t*.2)*cos(t*2*pi),y,z+s*(.16+t*.23)*sin(t*2*pi)) for t in [i/36 for i in range(37)]]
  tube(n,pts,s*.055,m,p)
def descend(o):
 yield o
 for c in o.children:yield from descend(c)
def export(name,r):
 roots[name]=r;bpy.ops.object.select_all(action='DESELECT')
 for o in descend(r):o.select_set(True)
 bpy.context.view_layer.objects.active=r
 bpy.ops.export_scene.fbx(filepath=str(OUT/(name+'.fbx')),use_selection=True,object_types={'MESH','EMPTY'},apply_unit_scale=True,axis_forward='-Z',axis_up='Y',add_leaf_bones=False,mesh_smooth_type='FACE',bake_anim=False,use_mesh_modifiers=True,path_mode='AUTO')
 for o in descend(r):o.hide_render=True
 print('EXPORTED',name,flush=True)
def character(name,cloth,skin='Skin',female=False,batyr=False):
 r=empty(name); pelvis=empty('Rig_Hips',(0,0,.92),r)
 # Joint geometry is modelled in full human proportions. Named pivots are animated in Unity.
 for sign,side in [(-1,'L'),(1,'R')]:
  hip=empty('Rig_Thigh'+side,(sign*.112,0,-.03),pelvis);bpy.context.view_layer.update()
  knee=empty('Rig_Shin'+side,(0,0,-.36),hip);ankle=empty('Rig_Foot'+side,(0,0,-.34),knee);bpy.context.view_layer.update()
  loft('Trousers upper',[(.51,.072,.073,sign*.112,0),(.61,.089,.088,sign*.112,0),(.78,.112,.104,sign*.112,0),(.90,.11,.103,sign*.112,0)],'Cream' if not female else 'Indigo',hip)
  loft('Trousers lower',[(.21,.052,.055,sign*.112,0),(.28,.066,.071,sign*.112,0),(.43,.073,.074,sign*.112,0),(.53,.075,.075,sign*.112,0)],'Cream' if not female else 'Indigo',knee)
  loft('Leather boot',[(.055,.069,.082,sign*.112,.035),(.10,.073,.089,sign*.112,.025),(.20,.061,.067,sign*.112,0),(.28,.067,.069,sign*.112,0)],'Leather',knee)
  ell('Foot', (sign*.112,.053,.075),(.073,.143,.068),'Leather',ankle);cube('Sole',(sign*.112,.055,.025),(.14,.245,.045),'DarkWood',ankle,.018)
  torus('Boot cuff',(sign*.112,0,.264),.067,.008,'Brass',knee)
 torso=empty('Rig_Torso',(0,0,.11),pelvis);bpy.context.view_layer.update()
 w=1.12 if batyr else .91 if female else 1
 loft('Wool chapan',[(.77,.188*w,.129,0,0),(.91,.174*w,.126,0,0),(1.04,.158*w,.117,0,0),(1.17,.179*w,.122,0,0),(1.35,.219*w,.135,0,0),(1.43,.155*w,.106,0,0),(1.46,.087,.08,0,0)],cloth,torso,32,.035)
 # Tailored seams and gold braid down the rear and front
 for sign in [-1,1]:
  tube('Gold coat braid',[(sign*.145*w,-.094,.79),(sign*.13*w,-.115,1.04),(sign*.14*w,-.12,1.23),(sign*.18*w,-.085,1.38)],.009,'Brass',torso)
  tube('Front closure',[(sign*.038,.132,.79),(sign*.029,.122,1.04),(sign*.024,.134,1.34),(sign*.037,.084,1.45)],.007,'Gold',torso)
  spiral('Embroidery',sign*.11,-.123,1.26,.11,'Gold',torso)
 for k in range(3):
  cube('Belt layer',(0,0,1.02+k*.017),(.348*w,.254,.018),'Leather',torso,.012)
 cube('Brass belt clasp',(0,.137,1.037),(.105,.021,.059),'Brass',torso,.012)
 cube('Back belt ornament',(0,-.14,1.037),(.07,.019,.043),'Gold',torso,.009)
 for sign,side in [(-1,'L'),(1,'R')]:
  sh=empty('Rig_UpperArm'+side,(sign*.197*w,0,.36),torso);bpy.context.view_layer.update()
  elbow=empty('Rig_Forearm'+side,(sign*.045,0,-.255),sh);bpy.context.view_layer.update()
  # sleeves extend along sloping anatomically proportioned upper arm and forearm.
  cyl('Upper sleeve',(sign*.196*w,0,1.382),(sign*(.197*w+.045),0,1.147),.077,cloth,sh,20,.089)
  cyl('Lower sleeve',(sign*(.197*w+.045),0,1.16),(sign*(.197*w+.061),0,.925),.054,cloth,elbow,20,.071)
  cyl('Embroidered cuff',(sign*(.197*w+.059),0,.955),(sign*(.197*w+.062),0,.917),.059,'Brass',elbow,20)
  ell('Hand',(sign*(.197*w+.064),.015,.872),(.045,.039,.078),skin,elbow)
  ell('Thumb',(sign*(.197*w+.034),.047,.882),(.022,.021,.045),skin,elbow)
 neck=empty('Rig_Head',(0,0,.45),torso);bpy.context.view_layer.update()
 cyl('Neck',(0,0,1.44),(0,0,1.56),.064,skin,neck,20,.065)
 loft('Head',[(1.51,.056,.064,0,.026),(1.56,.087,.079,0,.008),(1.63,.105,.096,0,0),(1.70,.109,.092,0,-.006),(1.77,.085,.074,0,-.005),(1.795,.045,.043,0,-.004)],skin,neck,32,.008)
 ell('Hair cap',(0,-.013,1.735),(.113,.096,.081),'Hair',neck)
 for s in [-1,1]:
  ell('Ear',(s*.105,.003,1.635),(.025,.025,.042),skin,neck)
  ell('Eye socket',(s*.043,.085,1.664),(.025,.01,.013),'SkinLight',neck)
  ell('Eye white',(s*.043,.092,1.665),(.018,.011,.009),'EyeWhite',neck)
  ell('Iris',(s*.043,.101,1.665),(.008,.004,.008),'Eye',neck)
  tube('Brow',[(s*.022,.09,1.684),(s*.041,.098,1.687),(s*.064,.087,1.684)],.004,'Hair',neck)
 ell('Nose',(0,.103,1.632),(.021,.029,.039),skin,neck)
 tube('Mouth',[(-.024,.084,1.592),(0,.092,1.59),(.024,.084,1.592)],.004,'Hair',neck)
 if batyr:
  ell('Beard',(0,.069,1.555),(.067,.037,.059),'Hair',neck)
 if female:
  for s in [-1,1]:
   tube('Braided hair',[(s*.088,-.042,1.735),(s*.108,-.065,1.57),(s*.12,-.075,1.42),(s*.15,-.10,1.30)],.026,'Hair',neck)
   ell('Brass earring',(s*.118,.012,1.598),(.009,.009,.026),'Gold',neck)
 loft('Traditional felt cap',[(1.743,.123,.108,0,0),(1.776,.129,.113,0,0),(1.825,.116,.10,0,0),(1.873,.078,.065,0,0),(1.9,.028,.027,0,0)],cloth,neck,32,.012)
 torus('Fur cap rim',(0,0,1.759),.111,.019,'Fur',neck)
 spiral('Back cap motif',0,-.112,1.815,.11,'Gold',neck)
 if batyr:
  ell('Fur shoulder L',(-.19,-.006,1.408),(.1,.13,.052),'Fur',torso);ell('Fur shoulder R',(.19,-.006,1.408),(.1,.13,.052),'Fur',torso)
 export(name,r)
character('Erzhan','Teal');character('Aiganym','Indigo','SkinLight',True);character('Batyr','Wine','Skin',False,True)
# Stone: irregular weathered volume with angular facets, moss tinted patches.
r=empty('Rock');bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3,radius=1,location=(0,0,.56));o=bpy.context.object
for v in o.data.vertices:
 x,y,z=v.co;f=1+.12*sin(x*7+y*4)+.085*cos(z*9-x*4)+random.uniform(-.055,.055);v.co=(x*.78*f,y*.65*f,max(-.54,z*.64*f))
finish(o,'Weathered boulder','Stone',r,False);bevel(o,.018,1);o.data.materials.append(mats['Grass'])
for f in o.data.polygons:
 if f.center.z>.28 and random.random()<.35:f.material_index=1
for i in range(5):ell('Chippings',(random.uniform(-.77,.77),random.uniform(-.55,.55),.1),(.16,.12,.12),'Stone',r,12,6)
export('Rock',r)
# Real timber cart with hub, tires, spokes, axles, planked box, layered carpet and tied bundles.
r=empty('Cart')
for x in [-.66,.66]:
 for y in [-.64,.64]:
  torus('Wood wheel rim',(x,y,.44),.36,.066,'Wood',r,(0,pi/2,0),40)
  torus('Iron wheel tyre',(x,y,.44),.39,.035,'Iron',r,(0,pi/2,0),40)
  cyl('Hub',(x-.09,y,.44),(x+.09,y,.44),.106,'DarkWood',r)
  for i in range(10):
   a=i*2*pi/10;cyl('Spoke',(x,y,.44),(x,y+.33*cos(a),.44+.33*sin(a)),.027,'Wood',r,10,.039)
for y in [-.64,.64]:cyl('Axle',(-.77,y,.44),(.77,y,.44),.058,'Iron',r,16)
for i in range(7):cube('Floorboard',(-.48+i*.16,0,.66),(.15,1.69,.09),'Wood',r,.012)
for x in [-.58,.58]:
 for z in [.75,.91,1.07]:cube('Side plank',(x,0,z),(.075,1.78,.135),'Wood',r,.012)
 for y in [-.84,0,.84]:
  cube('Stake',(x,y,.88),(.11,.1,.61),'DarkWood',r,.015);cube('Metal bracket',(x*1.02,y,.95),(.12,.13,.09),'Iron',r,.008)
for y in [-.85,.85]:
 for z in [.76,.92,1.08]:cube('End board',(0,y,z),(1.12,.075,.135),'Wood',r,.012)
for x in [-.35,.35]:cyl('Shaft',(x,.70,.57),(x*.65,2.04,.37),.045,'Wood',r,12,.07)
# Rug laid over wagon, rolled ends
cube('Woven blanket',(0,0,1.18),(1.10,1.55,.058),'Rug',r,.025)
for x,z,m in [(-.30,1.32,'Wine'),(.17,1.38,'Teal'),(.39,1.27,'Cream')]:
 cyl('Rolled carpet',(x,-.67,z),(x,.68,z),.15,m,r,26)
 for y in [-.65,.65]:torus('Roll border',(x,y,z),.145,.018,'Gold',r,(pi/2,0,0))
 for y in [-.44,.42]:torus('Tie',(x,y,z),.152,.012,'Leather',r,(pi/2,0,0))
for side in [-1,1]:
 for k in range(6):
  y=-.68+.27*k;tube('Embroidery on wagon side',[(side*.626,y-.09,1.02),(side*.627,y,1.09),(side*.626,y+.09,1.02),(side*.627,y,.95),(side*.626,y-.09,1.02)],.011,'Brass',r)
export('Cart',r)
# Sandstone / glazed architectural gate, with a suspended low wooden hurdle (slide obstacle).
r=empty('Arch')
for x in [-.96,.96]:
 for z,dim in [(.12,(.52,.60,.24)),(.30,(.44,.53,.15)),(.57,(.36,.42,.40)),(1.1,(.33,.4,.66)),(1.56,(.44,.47,.23))]:
  cube('Sandstone column block',(x,0,z),dim,'Sandstone',r,.025)
 for y in [-.218,.218]:
  cube('Glazed mosaic',(x,y,1.10),(.27,.035,.7),'Tile',r,.01)
  for z in [.87,1.09,1.31]:spiral('Mosaic gold motif',x,y*1.13,z,.21,'Gold',r)
 for z in [.68,1.43]:cube('Brass band',(x,0,z),(.40,.46,.06),'Brass',r,.01)
# voussoirs, semicircular arch around span
for j in range(13):
 a=pi*j/12;pos=(.96*cos(a),0,1.56+.63*sin(a));o=cube('Arch masonry',pos,(.30,.48,.30),'Sandstone',r,.025,rot=(0,pi/2-a,0))
 for y in [-.25,.25]:cube('Teal tile',(pos[0],y,pos[2]),(.235,.034,.235),'Tile',r,.01,rot=(0,pi/2-a,0))
cube('Low timber crossbar',(0,0,1.02),(1.78,.18,.22),'Wood',r,.02)
for x in [-.62,-.31,0,.31,.62]:
 cube('Crossbar decorative brass',(x,-.103,1.02),(.13,.022,.13),'Brass',r,.007,rot=(0,pi/4,0))
export('Arch',r)
# Coin: beveled metallic body, outer milled edge, tenge relief on each face.
r=empty('Coin')
cyl('Coin body',(0,-.044,.27),(0,.044,.27),.26,'Gold',r,64,bev=.013)
for y in [-.051,.051]:torus('Raised rim',(0,y,.27),.224,.015,'Brass',r,(pi/2,0,0),64)
for i in range(36):
 a=i*2*pi/36;x=.25*cos(a);z=.27+.25*sin(a);cube('Milled tooth',(x,0,z),(.017,.086,.025),'Brass',r,.003,rot=(0,-a,0))
for y,flip in [(-.067,False),(.067,True)]:
 for z,lenx in [(.36,.21),(.31,.23)]:cube('Tenge relief',(0,y,z),(lenx,.021,.024),'Gold',r,.006)
 cube('Tenge stem',(0,y,.225),(.036,.022,.16),'Gold',r,.006)
 for x in [-.158,.158]:spiral('Coin ornament',x,y,.26,.07,'Brass',r)
export('Coin',r)
# Tumar/amulet, embossed metal triangle and raised turquoise central stone.
r=empty('Shield')
for y,scale,material in [(0,1,'Brass'),(-.045,.88,'Tile'),(.045,.88,'Tile')]:
 v=[(-.27*scale,y, .56),(.27*scale,y,.56),(0,y,.035)]
 vv=[(x,yy-.022,z) for x,yy,z in v]+[(x,yy+.022,z) for x,yy,z in v]
 mesh('Triangular amulet',vv,[(0,2,1),(3,4,5),(0,1,4,3),(1,2,5,4),(2,0,3,5)],material,r)
for y in [-.073,.073]:
 ell('Cabochon',(0,y,.35),(.10,.046,.1),'Tile',r);torus('Stone setting',(0,y,.35),.112,.012,'Gold',r,(pi/2,0,0))
 for s in [-1,1]:spiral('Gold filigree',s*.10,y,.46,.105,'Gold',r)
torus('Amulet loop',(0,0,.62),.061,.013,'Gold',r,(pi/2,0,0))
for x in [-.12,0,.12]:cyl('Dangle',(x,0,.17),(x,0,.07),.011,'Brass',r,12);ell('Dangle bead',(x,0,.06),(.026,.025,.037),'Gold',r)
export('Shield',r)
# Horseshoe magnet with red enamel body, iron terminals, screws.
r=empty('Magnet')
pts=[(.22*cos(pi+i*pi/40),0,.31+.20*sin(pi+i*pi/40)) for i in range(41)]
tube('U-shaped magnet',pts,.078,'RedEnamel',r)
for x in [-.22,.22]:
 cyl('Metal pole',(x,0,.31),(x,0,.56),.079,'RedEnamel',r,24)
 cube('Iron terminal',(x,0,.51),(.165,.16,.143),'Iron',r,.019)
 cube('Brass terminal collar',(x,0,.435),(.169,.164,.034),'Brass',r,.008)
export('Magnet',r)
# A yurt with dimensional wall, felt roof, roof crown, framing and decorative ties.
r=empty('Yurt');loft('Felt wall',[(.02,1.8,1.8,0,0),(.12,1.81,1.81,0,0),(1.40,1.78,1.78,0,0),(1.5,1.74,1.74,0,0)],'Canvas',r,64,.007)
loft('Felt dome',[(1.48,1.78,1.78,0,0),(1.68,1.62,1.62,0,0),(1.94,1.29,1.29,0,0),(2.22,.79,.79,0,0),(2.40,.39,.39,0,0)],'Canvas',r,64,.008)
for z,rad,matn in [(.16,1.81,'Leather'),(.69,1.80,'Wine'),(1.40,1.77,'Teal'),(1.485,1.76,'Brass'),(2.40,.39,'Wood')]:torus('Tension belt',(0,0,z),rad,.025,matn,r,segments=64)
for i in range(24):
 a=i*2*pi/24;tube('Roof rope',[(1.78*cos(a),1.78*sin(a),1.49),(1.3*cos(a),1.3*sin(a),1.95),(.79*cos(a),.79*sin(a),2.22),(.39*cos(a),.39*sin(a),2.40)],.009,'Fur',r)
cube('Timber door',(0,-1.786,.72),(.64,.12,1.40),'Wood',r,.021)
for x in [-.36,.36]:cube('Door jamb',(x,-1.82,.74),(.10,.14,1.52),'DarkWood',r,.012)
cube('Door lintel',(0,-1.82,1.49),(.80,.16,.12),'DarkWood',r,.015);cube('Door plate',(0,-1.852,1.1),(.34,.034,.30),'Teal',r,.012)
spiral('Door ornament',0,-1.88,1.1,.24,'Gold',r)
export('Yurt',r)
# Natural arid grass, a single joined low-poly mesh for cheap instancing.
r=empty('GrassTuft');verts=[];faces=[];uv=[]
for k in range(35):
 a=random.random()*2*pi;rr=random.random()*.22;x=rr*cos(a);y=rr*sin(a);h=random.uniform(.18,.45);w=random.uniform(.008,.022);bx=cos(a)*w;by=sin(a)*w;n=len(verts)
 verts.extend([(x-bx,y-by,0),(x+bx,y+by,0),(x+.07*cos(a)+bx*.6,y+.07*sin(a)+by*.6,h*.52),(x+.07*cos(a)-bx*.6,y+.07*sin(a)-by*.6,h*.52),(x+.17*cos(a),y+.17*sin(a),h)])
 faces.extend([(n,n+1,n+2,n+3),(n+3,n+2,n+4)]);uv.extend([(0,0),(1,0),(1,.5),(0,.5),(.5,1)])
mesh('Grass blades',verts,faces,'GrassBlade',r,False,uv);export('GrassTuft',r)
# Mountain mesh with several ridges and snow patches; real geometry, not a billboard.
r=empty('Mountains');verts=[];uv=[];faces=[];nx=145;ny=45
for j in range(ny):
 y=j*.72
 for i in range(nx):
  x=(i-(nx-1)/2)*1.04
  taper=sin(pi*j/(ny-1))**.72
  ridge=8+9*(.45+.55*sin(x*.126+1))**2+4*cos(x*.28)+2.2*sin(x*.48)
  z=max(0,taper*(ridge+1.5*sin(x*.64+y*.22)+.65*cos(x*1.6-y*.5)+.6*sin(x*2.4+y*.9)))
  verts.append((x,y,z));uv.append((i/(nx-1)*8,j/(ny-1)*3))
for j in range(ny-1):
 for i in range(nx-1):
  a=j*nx+i;faces.extend([(a,a+1,a+nx),(a+1,a+nx+1,a+nx)])
o=mesh('Mountain ridges',verts,faces,'Mountain',r,True,uv);o.data.materials.append(mats['Snow'])
for p in o.data.polygons:
 if p.center.z>12+1.5*sin(p.center.x*.22)+.55*sin(p.center.y*.92+p.center.x*.7):p.material_index=1
export('Mountains',r)

# Preview using the same exported geometry and material maps. All positions in metres.
def clone(name,loc,rot=0,scale=1):
 old=roots[name];mapping={}
 for src in descend(old):
  o=src.copy();o.data=src.data;bpy.context.collection.objects.link(o);o.hide_render=False
  if src==old:o.parent=None;o.location=loc;o.rotation_euler.z=rot;o.scale=(scale,)*3
  else:o.parent=mapping[src.parent]
  mapping[src]=o
 return mapping[old]
for n in ['Erzhan','Aiganym','Batyr','Cart','Arch','Rock','Coin','Shield','Magnet','Yurt','GrassTuft','Mountains']:assert n in roots
# Create two actual material-linked planes, textured with repeated UVs.
def plane(n,x,y,z,w,l,matn,tiles):
 return mesh(n,[(x-w/2,y-l/2,z),(x+w/2,y-l/2,z),(x+w/2,y+l/2,z),(x-w/2,y+l/2,z)],[(0,1,2,3)],matn,None,False,[(0,0),(tiles[0],0),(tiles[0],tiles[1]),(0,tiles[1])])
plane('Steppe',0,45,-.03,170,170,'Grass',(46,46));plane('Trail',0,36,0,8.3,110,'Path',(3,38))
hero=clone('Erzhan',(0,0,0));clone('Cart',(-2.58,12,0),.03);clone('Rock',(0,21,0),.3);clone('Arch',(2.58,29,0));clone('Yurt',(-9,18,0),-.3,1.2);clone('Yurt',(12,35,0),.13,1.1);clone('Yurt',(-16,47,0),.2,.9);clone('Mountains',(0,80,0),0,1.6)
for i in range(10):clone('Coin',(2.6,5+i*2.0,.63),0,.87)
for i in range(230):
 s=random.choice([-1,1]);clone('GrassTuft',(s*random.uniform(4.5,18),random.uniform(-6,55),0),random.uniform(0,2*pi),random.uniform(.5,1.5))
# Pose joints for one frame, same pivot names as Unity runtime.
def find(r,n):
 for o in descend(r):
  if o.name.split('.')[0]==n:return o
# Preview posed manually by relative named copies: avoid duplicate names suffix.
for o in descend(hero):
 n=o.name
 if 'Rig_ThighL' in n:o.rotation_euler.x=.35
 if 'Rig_ThighR' in n:o.rotation_euler.x=-.36
 if 'Rig_ShinR' in n:o.rotation_euler.x=.45
 if 'Rig_UpperArmL' in n:o.rotation_euler.x=-.42
 if 'Rig_UpperArmR' in n:o.rotation_euler.x=.42
 if 'Rig_ForearmL' in n or 'Rig_ForearmR' in n:o.rotation_euler.x=-.25
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=36
scene.cycles.use_denoising=False;scene.render.resolution_x=840;scene.render.resolution_y=1260;scene.render.resolution_percentage=100
scene.world.use_nodes=True;bg=scene.world.node_tree.nodes['Background'];bg.inputs[0].default_value=(.48,.65,.82,1);bg.inputs[1].default_value=.65
# Physical sky gives a realistic directional and ambient response.
sky=scene.world.node_tree.nodes.new('ShaderNodeTexSky');sky.sky_type='NISHITA';sky.sun_elevation=math.radians(27);sky.sun_rotation=math.radians(145);sky.sun_disc=False;scene.world.node_tree.links.new(sky.outputs[0],bg.inputs[0]);bg.inputs[1].default_value=.36
bpy.ops.object.light_add(type='SUN',location=(0,-6,8));sun=bpy.context.object;sun.rotation_euler=(math.radians(32),math.radians(-28),math.radians(-32));sun.data.energy=2.8;sun.data.angle=math.radians(2.4)
bpy.ops.object.camera_add(location=(0,-5.4,3.10));cam=bpy.context.object;cam.rotation_euler=(Vector((0,11,1.20))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.lens=32;scene.camera=cam
scene.view_settings.view_transform='AgX'
scene.render.image_settings.file_format='PNG';scene.render.filepath=str(R.parent/'DalaRunner_3D_preview.png')
# Keep all original editable objects (including preview staging) in this .blend.
bpy.ops.file.pack_all();bpy.ops.wm.save_as_mainfile(filepath=str(R/'ArtSource/DalaRunner_Models.blend'),compress=True)
bpy.ops.render.render(write_still=True)
