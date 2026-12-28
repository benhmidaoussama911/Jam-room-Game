Poly Molly — Guitar Amp (recipe guitar-amp · Poly Molly core 0.2.1)
hash sha256:757a74e78cd56b7c2fe0b0d9b3226484177c75fd0cb23a90c8ce9ca384319251
size 0.564 x 0.5175 x 0.282 m (W x H x D) · 454 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: guitar-amp_1afe7a.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/guitar-amp_1afe7a together).
  2. Unity imports guitar-amp_1afe7a.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds guitar-amp_1afe7a.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 4 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
