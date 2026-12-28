Poly Molly — Stage Keyboard (recipe stage-keyboard · Poly Molly core 0.2.1)
hash sha256:6bb8e450def2465487d8713214c311ac55060c1250932ba444cdaeab2b7da985
size 1.342 x 0.923 x 0.42 m (W x H x D) · 1052 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: stage-keyboard_6bb8e4.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/stage-keyboard_6bb8e4 together).
  2. Unity imports stage-keyboard_6bb8e4.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds stage-keyboard_6bb8e4.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 2 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
