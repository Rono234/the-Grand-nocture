# The Grand Nocturne — Project Conventions

## Unity compatibility

- Keep the project on Unity `6000.6.1f1` unless the user explicitly authorizes an upgrade.
- Do not migrate the render pipeline, input system, or Unity version as part of ordinary feature work.
- Preserve existing gameplay systems when adding later milestones.

## Runtime UI standard

- Use **uGUI Canvas** components and **TextMeshPro** for all runtime UI.
- This applies to interaction prompts, inspection panels, dialogue boxes, character portraits,
  dialogue choices, journals, menus, and other player-facing screens.
- Do not introduce UI Toolkit, IMGUI, or legacy `UnityEngine.UI.Text` for runtime interfaces.
- Use `InputSystemUIInputModule` because Active Input Handling is set to the Input System package.
- Keep UI modular and Inspector-editable. Prefer serialized references, reusable prefabs, anchored
  layouts, and replaceable `Image` components so placeholder artwork can be swapped without code changes.
- Maintain compatibility with Unity `6000.6.1f1` and the package versions already installed in the project.

