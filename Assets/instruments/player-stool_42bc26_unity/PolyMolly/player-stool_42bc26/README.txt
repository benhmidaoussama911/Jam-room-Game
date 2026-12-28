Poly Molly — Player Stool (recipe player-stool · Poly Molly core 0.2.1)
hash sha256:6a31e9aadc8021c127b494bb67eb17bca794da13b9a0e4277c7a7b13065c1cc1
size 0.382 x 0.62 x 0.382 m (W x H x D) · 296 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: player-stool_42bc26.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/player-stool_42bc26 together).
  2. Unity imports player-stool_42bc26.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds player-stool_42bc26.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 1 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
