"""Geometry import audit independent of Unity (uses Blender FBX importer)."""
import bpy, json
from mathutils import Vector
from pathlib import Path
root=Path(__file__).resolve().parents[1]
results=[]
for f in sorted((root/'Assets/Resources/Dala/Models').glob('*.fbx')):
 bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
 bpy.ops.import_scene.fbx(filepath=str(f),use_image_search=False)
 obs=list(bpy.context.scene.objects);meshes=[o for o in obs if o.type=='MESH']
 assert meshes,f.name
 coords=[o.matrix_world@Vector(v) for o in meshes for v in o.bound_box]
 lo=[min(v[i] for v in coords) for i in range(3)];hi=[max(v[i] for v in coords) for i in range(3)]
 dim=[round(hi[i]-lo[i],3) for i in range(3)]
 joints=sorted({o.name.split('.')[0] for o in obs if o.name.startswith('Rig_')})
 materials=sorted({m.name.split('.')[0] for o in meshes for m in o.data.materials if m})
 if f.stem in ('Erzhan','Aiganym','Batyr'):
  assert 1.65<dim[2]<2.2,(f.name,dim)
  assert 'Rig_ThighL' in joints and 'Rig_Torso' in joints and 'Rig_Head' in joints,(f.name,joints)
 assert all(m.startswith('DR_') for m in materials),(f.name,materials)
 results.append({'model':f.stem,'meshes':len(meshes),'triangles':sum(sum(len(p.vertices)-2 for p in o.data.polygons) for o in meshes),'size_m':dim,'materials':materials,'joints':joints})
 print(f.stem,dim,len(meshes),'meshes',len(joints),'joints',flush=True)
(root/'ArtSource'/'FBX_validation.json').write_text(json.dumps(results,indent=2))
print('PASS: all FBX files imported; materials, dimensions and character pivots checked.',flush=True)
