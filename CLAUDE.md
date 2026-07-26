# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Unity 6 (`6000.5.4f1`, URP `17.5.0`) interactive 3D knowledge base for computer/network hardware.
Flow: main menu → pick hardware → 3D viewer with 4 tabs (Info / Rotate / Exploded / Hotspot).
All game code lives under `Assets/_Game/`.

## Build / run / test

There is **no CLI build pipeline** — this is Editor-driven.

- **Organize models**: menu **Tools ▸ Knowledge-Hardware ▸ Organize Models** (`SliceBuilder.OrganizeModels`)
  moves each `Assets/_Game/Models/<folder>` under its category dir (`Komponen PC` / `Peripheral` /
  `Jaringan` / `Komputer & Perangkat`) via `AssetDatabase.MoveAsset` (preserves GUID + `.meta`;
  never shell-`mv` while the Editor is open). Idempotent. The `M_*` paths in `SliceBuilder` assume this
  has run, so run it **before** Build Slice on a freshly-dropped set of model folders.
- **Fix model materials**: menu **Tools ▸ Knowledge-Hardware ▸ Fix Model Materials**
  (`SliceBuilder.FixModelMaterials`) — best-effort bulk fix for imported models: extracts materials
  (External) + material-description search to link textures, and converts non-URP materials to
  `Universal Render Pipeline/Lit` (fixes pink). Idempotent. Does NOT fix orientation/pivot/scale.
  Models whose FBX doesn't name-match its textures still need a manual remap. See `docs/model-issues.md`.
- **Generate content + scene**: in the Editor, run menu **Tools ▸ Knowledge-Hardware ▸ Build Slice**
  (`SliceBuilder.BuildSlice`). It regenerates the ScriptableObject data, UI prefabs, and the fully-wired
  `Assets/_Game/Scenes/Main.unity`. It is idempotent/re-runnable — rerun it after editing item data,
  model wiring, or scene layout in `SliceBuilder`.
- **Run**: open `Assets/_Game/Scenes/Main.unity` → Play.
- **Tests**: Window ▸ General ▸ Test Runner ▸ **EditMode** ▸ Run All. Only the pure `Logic/` classes
  are unit-tested; run a single test by selecting it in the Test Runner tree.

## Architecture (the parts that span multiple files)

**Pure logic vs. glue split.** `Assets/_Game/Scripts/Logic/` (`ExplodeMath`, `OrbitMath`, `SpecFormat`,
`TabMachine`) holds all math/state as `static` methods with no `MonoBehaviour`, `Physics`, `Input`, or UI
dependency — that is why it is EditMode-testable without a scene. Keep it that way: MonoBehaviours read
input/physics and call into `Logic`, never the reverse. `Tests/EditMode` (`Tests.EditMode.asmdef`)
references the `Game` assembly and tests only these classes.

**Two assemblies.** `Assets/_Game/Scripts/Game.asmdef` (runtime; refs `Unity.InputSystem`,
`Unity.TextMeshPro`, `UnityEngine.UI`) and `Assets/_Game/Scripts/Editor/Game.Editor.asmdef` (Editor-only,
holds `SliceBuilder`). Don't add `UnityEditor` usage to the runtime assembly.

**Data model — deliberately split.** `HardwareItem` (ScriptableObject) is catalog/text data only:
`displayName`, `description`, `specs`, `modelPrefab`. Per-part *spatial* data (explode direction, hotspot
label/description) lives on `HardwarePart` MonoBehaviours attached to the model prefab's child objects —
NOT on the SO. This avoids fragile name-matching between SO and mesh hierarchy; controllers just call
`GetComponentsInChildren<HardwarePart>()`.

**Runtime flow.** `AppController` owns everything: single scene, panel toggle (no scene loads). On
`SelectItem` it spawns `item.modelPrefab` under `stageAnchor`, then:
- `FitModel` normalizes wildly-different import scales (scales to `targetModelSize`, recenters on anchor).
- Counts `HardwarePart` children → `hasParts`. `ViewerPanel.Show(item, hasParts)` →
  `TabController.SetPartFeatures(hasParts)` **auto-hides the Exploded + Hotspot tabs** for part-less models
  (imported single-mesh models have zero `HardwarePart`, so they show only Info + Rotate).

**onClick wiring is runtime, not serialized.** Buttons/tabs/slider handlers are attached in `Start()`
(`TabController.WireButtons`, `ViewerPanel.Start`, `HardwareButton.Bind`), so `SliceBuilder` only needs to
serialize object references, never `UnityEvent` persistent listeners.

**SliceBuilder is the scene author.** The scene is generated in code, not hand-built in the Editor. To
change items, categories, model wiring, or UI layout, edit `SliceBuilder` and rerun Build Slice rather than
editing `Main.unity` by hand (a hand-edit is overwritten on the next Build Slice).

## Gotchas

- New Input System is active exclusively (`activeInputHandler=1`) — legacy `Input.*` throws at runtime.
  Use `Pointer.current` / `Mouse.current` (null-check before `ReadValue()`).
- The EventSystem needs `InputSystemUIInputModule` (with `AssignDefaultActions()`), not
  `StandaloneInputModule`, or uGUI clicks and `IsPointerOverGameObject()` misbehave.
- Hotspot picking needs a `Collider` on each part; imported meshes have none by default.
- `Assets/_Game/Models/` is **gitignored** (assets managed externally via Google Drive). Back up/restore
  the whole folder *including `.meta` files* — copying bare `.fbx` regenerates GUIDs and breaks the scene's
  model references.
