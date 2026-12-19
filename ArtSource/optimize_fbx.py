"""Export render-efficient meshes from the editable Blender source.
Run: blender -b ArtSource/DalaRunner_Models.blend -P ArtSource/optimize_fbx.py
Static models are one mesh with several material slots. Characters preserve the
named transform joints, with one mesh per joint; this cuts draw-call count.
"""
import bpy
from pathlib import Path
from mathutils import Matrix
R=Path(__file__).resolve().parents[1]; out=R/'Assets/Resources/Dala/Models'
names=['Erzhan','Aiganym','Batyr','Rock','Cart','Arch','Coin','Shield','Magnet','Yurt','GrassTuft','Mountains']
def descend(o):
 yield o
 for c in o.children:yield from descend(c)
for name in names:
 src=bpy.data.objects.get(name);assert src is not None,name
 mapping={}
 for old in list(descend(src)):
  ob=old.copy()
  if old.data:ob.data=old.data.copy()
  bpy.context.collection.objects.link(ob);ob.hide_render=False;ob.hide_set(False);mapping[old]=ob
  if old==src:ob.parent=None;ob.matrix_world=Matrix.Identity(4)
  elif old.parent in mapping:ob.parent=mapping[old.parent]
 r=mapping[src];bpy.context.view_layer.update()
 groups={}
 for obj in list(descend(r)):
  if obj.type=='MESH':groups.setdefault(obj.parent,[]).append(obj)
 for par,objects in groups.items():
  # Freeze bevel geometry, then combine by pivot (materials preserved).
  for ob in objects:
   bpy.ops.object.select_all(action='DESELECT');ob.select_set(True);bpy.context.view_layer.objects.active=ob
   for mod in list(ob.modifiers):
    try:bpy.ops.object.modifier_apply(modifier=mod.name)
    except RuntimeError:pass
  if len(objects)>1:
   bpy.ops.object.select_all(action='DESELECT')
   for ob in objects:ob.select_set(True)
   bpy.context.view_layer.objects.active=objects[0];bpy.ops.object.join()
   ob=bpy.context.object;ob.name='Geometry_'+par.name
  else:ob=objects[0]
  # Remove exact duplicate slots to keep each material a single submesh.
  slots=list(ob.data.materials)
  if len(slots)>1:
   unique=[];inds={}
   for m in slots:
    if m not in unique:unique.append(m)
   for i,m in enumerate(slots):inds[i]=unique.index(m)
   poly_indexes=[inds[p.material_index] for p in ob.data.polygons]
   ob.data.materials.clear()
   for m in unique:ob.data.materials.append(m)
   for poly,index in zip(ob.data.polygons,poly_indexes):poly.material_index=index
  # Repeated coin is intentionally optimized further.
  if name=='Coin':
   bpy.ops.object.select_all(action='DESELECT');ob.select_set(True);bpy.context.view_layer.objects.active=ob
   mod=ob.modifiers.new('Mobile coin optimization','DECIMATE');mod.ratio=.5;bpy.ops.object.modifier_apply(modifier=mod.name)
 bpy.ops.object.select_all(action='DESELECT')
 objects=list(descend(r))
 for ob in objects:ob.select_set(True)
 bpy.context.view_layer.objects.active=r
 bpy.ops.export_scene.fbx(filepath=str(out/(name+'.fbx')),use_selection=True,object_types={'MESH','EMPTY'},apply_unit_scale=True,axis_forward='-Z',axis_up='Y',add_leaf_bones=False,mesh_smooth_type='FACE',bake_anim=False,use_mesh_modifiers=True)
 print(name,'meshes',sum(o.type=='MESH' for o in objects),'triangles',sum(sum(max(1,len(p.vertices)-2) for p in o.data.polygons) for o in objects if o.type=='MESH'),flush=True)
 for ob in objects[::-1]:bpy.data.objects.remove(ob,do_unlink=True)
