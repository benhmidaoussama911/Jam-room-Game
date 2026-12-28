Poly Molly — Bass Guitar (recipe bass-guitar · Poly Molly core 0.2.1)
hash sha256:cc4a94cdf79c4574b48bd098e9d2a0995c0e78e655c52d47ee254942bf9a3319
size 0.405 x 1.2748 x 0.555 m (W x H x D) · 1180 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: bass-guitar_8207b3.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/bass-guitar_8207b3 together).
  2. Unity imports bass-guitar_8207b3.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds bass-guitar_8207b3.prefab next to it:
     the palette material (point filter, no mipmaps), 3 collider(s), 4 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
