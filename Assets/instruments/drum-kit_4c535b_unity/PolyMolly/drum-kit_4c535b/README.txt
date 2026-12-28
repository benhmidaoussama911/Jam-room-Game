Poly Molly — Drum Kit (recipe drum-kit · Poly Molly core 0.2.1)
hash sha256:82bc117256b01233a75c272868b110a50e4d1af811edee621306d6fad6bf93ef
size 0.4494 x 0.7 x 0.3892 m (W x H x D) · 300 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: drum-kit_4c535b.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/drum-kit_4c535b together).
  2. Unity imports drum-kit_4c535b.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds drum-kit_4c535b.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 1 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
