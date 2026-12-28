Poly Molly — PA Speaker (recipe pa-speaker · Poly Molly core 0.2.1)
hash sha256:fdf601fdbe80f4a4d83b1ddd0917daa8e7dbdf179fd3d1c1db1a287a85d4bb51
size 0.9616 x 1.92 x 0.8328 m (W x H x D) · 274 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: pa-speaker_640608.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/pa-speaker_640608 together).
  2. Unity imports pa-speaker_640608.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds pa-speaker_640608.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 0 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
