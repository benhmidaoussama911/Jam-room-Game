Poly Molly — PA Speaker (recipe pa-speaker · Poly Molly core 0.2.1)
hash sha256:7db004451a7daa3ee79dcce938317fc826d8690a6cd151485025ee47efdfe0db
size 0.6455 x 0.9426 x 0.52 m (W x H x D) · 520 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: pa-speaker_30f49e.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/pa-speaker_30f49e together).
  2. Unity imports pa-speaker_30f49e.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds pa-speaker_30f49e.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 1 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
