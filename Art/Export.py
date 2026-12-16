import os,bpy,struct
base=os.path.dirname(bpy.data.filepath)
with open(os.path.join(base,'../Project/Assets/TheEmpire/Resources/Kit.bytes'),'wb') as out:
 for name in ['Wagon','Ambulance','Walker','Leg','Arm','Tree0','Tree1','Tree2','Tree3']:
  mesh=bpy.data.objects[name].data
  mesh.calc_loop_triangles()
  out.write(struct.pack('<i',len(mesh.loop_triangles)))
  for t in mesh.loop_triangles:
   out.write(bytes(round(max(0,min(v,1))**(1/2.2)*255) for v in mesh.materials[t.material_index].diffuse_color[:3]))
   for i in t.vertices:
    x,y,z=mesh.vertices[i].co;out.write(struct.pack('<fff',x,z,y))
