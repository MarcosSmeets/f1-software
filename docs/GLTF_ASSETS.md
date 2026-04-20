# 3D vehicle assets (optional)

The Flow **3D** view uses an analytic vector field and a **placeholder wireframe** defined in code (`CarWireframe`). For a portfolio demo with a licensed mesh:

1. Prefer **CC0** or explicitly permissive models (e.g. Poly Haven, Kenney CC0 packs, or your own CAD export).
2. Keep the license file next to the asset (e.g. `Assets/car/LICENSE.txt`).
3. Swap the wireframe renderer for a glTF loader (e.g. SharpGLTF) and project the same mesh vertices with `FlowProjector`.

This repository does not ship a binary `.glb` by default to avoid unclear redistribution terms.
