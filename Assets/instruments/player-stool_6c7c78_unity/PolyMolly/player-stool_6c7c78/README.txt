Poly Molly — Player Stool (recipe player-stool · Poly Molly core 0.2.1)
hash sha256:550cb8581215f8154500b230b2a6d16c0b3ef9a922d720ce517416176e865703
size 0.78 x 0.5 x 0.38 m (W x H x D) · 216 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: player-stool_6c7c78.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/player-stool_6c7c78 together).
  2. Unity imports player-stool_6c7c78.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds player-stool_6c7c78.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 1 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
