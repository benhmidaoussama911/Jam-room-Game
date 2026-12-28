Poly Molly — Studio Headphones (recipe studio-headphones · Poly Molly core 0.2.1)
hash sha256:f8934445de20bf7a5fbe38b225fb9219da2456a13a5e6de9426d66d764826325
size 0.256 x 0.1014 x 0.2717 m (W x H x D) · 500 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: studio-headphones_1aa919.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/studio-headphones_1aa919 together).
  2. Unity imports studio-headphones_1aa919.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds studio-headphones_1aa919.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 0 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
