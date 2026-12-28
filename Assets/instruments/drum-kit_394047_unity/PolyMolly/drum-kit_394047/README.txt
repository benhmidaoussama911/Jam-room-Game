Poly Molly — Drum Kit (recipe drum-kit · Poly Molly core 0.2.1)
hash sha256:0cc07a58a05a1f862b022dc8db6ee156df443cafd030ea47f7542670f50a029d
size 2.005 x 1.5675 x 1.7 m (W x H x D) · 1996 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: drum-kit_394047.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/drum-kit_394047 together).
  2. Unity imports drum-kit_394047.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds drum-kit_394047.prefab next to it:
     the palette material (point filter, no mipmaps), 2 collider(s), 2 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
