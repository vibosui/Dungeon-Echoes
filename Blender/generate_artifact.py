"""Run inside Blender (Scripting > Run Script), or blender -b -P generate_artifact.py -- <output folder>."""
import bpy
import math
import sys
from pathlib import Path

if '--' in sys.argv and len(sys.argv) > sys.argv.index('--') + 1:
    out = Path(sys.argv[sys.argv.index('--') + 1]).resolve()
else:
    # Run from the extracted package. When opened in Blender Text Editor, use its filepath.
    source = Path(__file__).resolve() if '__file__' in globals() else None
    if source and source.is_file():
        out = source.parent.parent / 'Assets' / 'MiniMyHeroes' / 'Art' / 'Models'
    else:
        raise RuntimeError('Run using Blender command line with explicit output folder (see README).')
out.mkdir(parents=True, exist_ok=True)
# Do not wipe a user's open project. Start from an empty scene in a new Blender session.
if any(o for o in bpy.context.scene.objects if o.name not in {'Cube','Camera','Light'}):
    raise RuntimeError('Open a fresh Blender session before generating the artifact.')
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)

def mat(name, rgb, metal=0, rough=.4):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*rgb, 1)
    m.use_nodes = True
    nodes = m.node_tree.nodes
    links = m.node_tree.links
    p = next((n for n in nodes if n.type == 'BSDF_PRINCIPLED'), None)
    if p is None:
        p = nodes.new('ShaderNodeBsdfPrincipled')
    output = next((n for n in nodes if n.type == 'OUTPUT_MATERIAL' and n.is_active_output), None)
    if output is None:
        output = nodes.new('ShaderNodeOutputMaterial')
    links.new(p.outputs['BSDF'], output.inputs['Surface'])
    p.inputs['Base Color'].default_value = (*rgb, 1)
    p.inputs['Metallic'].default_value = metal
    p.inputs['Roughness'].default_value = rough
    return m
stone=mat('Basalt',(.12,.16,.23),.1,.75)
gold=mat('Antique brass',(.62,.37,.11),.75,.28)
crystal=mat('Amethyst',(.42,.13,.9),.2,.22)
light_crystal=mat('Amethyst light',(.7,.37,1),.1,.28)

def cylinder(name, radius, depth, z, material):
    bpy.ops.mesh.primitive_cylinder_add(vertices=8,radius=radius,depth=depth,location=(0,0,z),rotation=(0,0,math.pi/8))
    o=bpy.context.object;o.name=name;o.data.materials.append(material)
    b=o.modifiers.new('Edge bevel','BEVEL');b.width=.035;b.segments=1
    bpy.ops.object.modifier_apply(modifier=b.name)
    return o
parts=[cylinder('Stone base',.60,.18,.09,stone),cylinder('Brass band',.51,.08,.22,gold),cylinder('Upper pedestal',.43,.17,.345,stone)]
# Faceted hexagonal crystal with two pointed ends.
n=6; vertices=[(0,0,.45),(0,0,1.65)]
for z,r in [(.70,.29),(1.30,.32)]:
    vertices.extend((r*math.cos(i*2*math.pi/n),r*math.sin(i*2*math.pi/n),z) for i in range(n))
faces=[]
for i in range(n):
    j=(i+1)%n;faces.extend([(0,2+j,2+i),(2+i,2+j,8+j,8+i),(1,8+i,8+j)])
mesh=bpy.data.meshes.new('Crystal facets');mesh.from_pydata(vertices,[],faces);mesh.update()
o=bpy.data.objects.new('Faceted crystal',mesh);bpy.context.collection.objects.link(o);o.data.materials.append(crystal);o.data.materials.append(light_crystal)
for p in mesh.polygons:p.material_index=1 if p.index%4==0 else 0
parts.append(o)
bpy.ops.object.select_all(action='DESELECT')
for part in parts:part.select_set(True)
bpy.context.view_layer.objects.active=o
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Artifact.blend'))
bpy.ops.export_scene.fbx(filepath=str(out/'Artifact.fbx'),use_selection=True,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,add_leaf_bones=False)
print('Generated:',out/'Artifact.blend',out/'Artifact.fbx')
