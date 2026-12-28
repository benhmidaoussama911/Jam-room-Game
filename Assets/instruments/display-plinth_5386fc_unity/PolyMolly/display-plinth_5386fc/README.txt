Poly Molly — Display Plinth (recipe display-plinth · Poly Molly core 0.2.1)
hash sha256:b6dc827dcabe6bc35624f5c14511642d1c90d8bcf63539e2dabc97e0a315c464
size 1.2 x 0.75 x 0.6 m (W x H x D) · 188 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: display-plinth_5386fc.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/display-plinth_5386fc together).
  2. Unity imports display-plinth_5386fc.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds display-plinth_5386fc.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 1 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
