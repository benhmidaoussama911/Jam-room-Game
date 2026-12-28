Poly Molly — Drum Kit (recipe drum-kit · Poly Molly core 0.2.1)
hash sha256:d100bc948fed1ba676673c6d1e03a00bdb25bbcf868a8f28eb63cb2c92ef6e63
size 0.3 x 0.48 x 0.308 m (W x H x D) · 120 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: drum-kit_6544a7.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/drum-kit_6544a7 together).
  2. Unity imports drum-kit_6544a7.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds drum-kit_6544a7.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 2 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
