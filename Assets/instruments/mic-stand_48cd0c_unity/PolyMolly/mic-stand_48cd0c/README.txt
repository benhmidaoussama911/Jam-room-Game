Poly Molly — Microphone Stand (recipe mic-stand · Poly Molly core 0.2.1)
hash sha256:cd19c812c9c361f7cacb9947987aaef6b018da2b035bf332eeda4a3f418cd49a
size 0.6226 x 1.6476 x 1.1977 m (W x H x D) · 1000 triangles
units: 1 unit = 1 metre · +Y up · front +Z · pivot on the ground (y = 0)
receipt: mic-stand_48cd0c.pm.json records the recipe, settings, seed and a hash of them
license: Poly Molly Free License — free for commercial use, no credit required; do not resell the files or use them to train AI. https://polymolly.dev/license
moving parts: 1 (boom_arm): own nodes, origin at the hinge / axle, at rest (closed) in the file; the prefab gives each a PolyMollyPart (PolyMolly/Runtime): SetOpen(0..1), SetAmount(degrees | metres), Spin(degrees)
part clips: 2 (boom_arm_open, boom_arm_close): from the rest pose, the _spin clips loop; the prefab's root has an Animation component with them (legacy clips in <name>_clips/): GetComponent<Animation>().Play("boom_arm_open")

Unity 6 (the exporter is tested with 6000.4, Built-in and URP)
  1. Unzip into your project's Assets/ folder (keeps PolyMolly/Editor and PolyMolly/mic-stand_48cd0c together).
  2. Unity imports mic-stand_48cd0c.fbx; PolyMolly/Editor/PolyMollyPostprocessor.cs then builds mic-stand_48cd0c.prefab next to it:
     the palette material (point filter, no mipmaps), 1 collider(s), 1 socket transform(s), 1 unit = 1 m.
  3. If the prefab is missing (scripts compiled after the model), use the menu Tools › Poly Molly › Rebuild prefabs.
