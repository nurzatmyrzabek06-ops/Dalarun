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
 for i in range(7):
  a=(i-3)*.04
  ell('Stud',(a,-.142,1.037),(.009,.009,.009),'Gold',torso,8,5)
 for sign in [-1,1]:
  tube('Trim',[(sign*.14,-.107,.81),(sign*.08,-.13,.80),(0,-.14,.80)],.009,'Gold',torso)
 for z in [1.16,1.29]:
  tube('Diamond',[(0,-.143,z+.062),(.056,-.143,z),(0,-.143,z-.062),(-.056,-.143,z),(0,-.143,z+.062)],.006,'Gold',torso)
 if name=='Altyn':
  for i in range(3):ell('Plume',(.03*i,0,1.94),(.019,.015,.115),'Wine',neck,12,8,(0,i*.32,0))
 if name=='Arlan':
  cyl('Quiver',(-.13,-.18,1.02),(.14,-.18,1.51),.054,'Leather',torso)
  for i in range(3):cyl('Arrow',(.13+i*.02,-.18,1.49),(.20+i*.025,-.18,1.65),.007,'Brass',torso)
 export(name,r)
for name,cloth,f,b in [('Erzhan','Teal',0,0),('Aiganym','Indigo',1,0),('Batyr','Wine',0,1),('Altyn','Cream',1,0),('Arlan','DarkWood',0,1)]:
 character(name,cloth,'SkinLight' if f else 'Skin',f,b)
for name in ['Horse','Cow','Sheep','Fence','Sign']:
 r=empty(name)
 def ball(x,y,z,a,b,c,m,angle=0):ell('Part',(x,y,z),(a,b,c),m,r,12,8,(0,angle,0))
 def rod(a,b,w,m,w2=None):cyl('Part',a,b,w,m,r,10,w2,0)
 if name=='Fence':
  for x in [-2,0,2]:rod((x,0,0),(x,0,1.15),.069,'DarkWood')
  for z in [.45,.94]:rod((-2.1,0,z),(2.1,0,z),.055,'Wood')
 elif name=='Sign':
  rod((0,-.08,.76),(0,.08,.76),.72,'Teal')
  torus('Border',(0,-.088,.76),.66,.042,'Gold',r,(pi/2,0,0))
  for y in [-.115,.115]:
   tube('Question',[(.232*cos(i*pi/24),y,.96+.209*sin(i*pi/24)) for i in range(24,-6,-1)]+[(0,y,.67),(0,y,.57)],.059,'Ivory',r)
   ball(0,y,.37,.066,.066,.066,'Gold')
 else:
  sheep=name=='Sheep';horse=name=='Horse';coat='Canvas' if sheep else 'Leather' if horse else 'Ivory'
  ball(0,0,1.21,.91,.34,.41,coat)
  for x in [-.60,.56]:
   ball(x,0,1.22,.41,.35,.42,coat)
   for s in [-1,1]:
    y=s*.20;k=x+(-.08 if x<0 else .02)
    rod((k,y,.55),(x,y,1.28),.082,coat,.16)
    rod((k,y,.55),(x,y,.10),.066,'DarkWood',.05)
    ball(x+.025,y,.079,.103,.083,.082,'Hair')
    if name=='Cow':ball(x,y*1.52,1.27,.245,.067,.26,'Hair')
  h=1.91 if horse else 1.54
  ball(.78,0,(h+1.21)/2,.25,.238,.53,coat,.53 if horse else .98)
  ball(1.12,0,h,.26,.209,.24,coat)
  ball(1.34,0,h-.14,.32,.165,.154,coat,.58)
  ball(1.53,0,h-.26,.129,.15,.104,'DarkWood')
  for s in [-1,1]:
   ball(1.21,s*.192,h+.028,.036,.024,.037,'Eye')
   ball(1.05,s*.13,h+.202,.06,.06,.149,coat,-.26)
   if name=='Cow':rod((1.11,s*.13,h+.12),(1.17,s*.37,h+.29),.061,'Fur',.009)
  if horse:
   ball(.633,0,1.71,.127,.14,.426,'Hair',.58)
   ball(.0,0,1.56,.389,.38,.13,'Wine')
   ball(0,0,1.66,.291,.29,.11,'DarkWood')
  if sheep:
   for j in range(22):
    ball(random.uniform(-.76,.72),random.uniform(-.22,.22),1.44,.229,.219,.241,'Canvas')
  ball(-.977,0,1.00,.102,.08,.511,'Hair' if not sheep else coat,.23)
  if sheep:r.scale=(.60,)*3
  if name=='Cow':r.scale=(.91,)*3
 bpy.ops.object.select_all(action='DESELECT')
 for o in list(descend(r)):
  if o.type=='MESH':o.select_set(True);bpy.context.view_layer.objects.active=o
 bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
 bpy.ops.object.join()
 export(name,r)
