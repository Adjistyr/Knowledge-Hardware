# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Unity 6 (`6000.5.4f1`, URP `17.5.0`) interactive 3D knowledge base for computer/network hardware.
Flow: main menu (light card grid) → pick hardware → 3D viewer with 4 tabs (Info / Putar / Bongkar /
Titik Info). UI copy is fully Indonesian. Target build is **Android, landscape**.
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
- **Generate thumbnails**: menu **Tools ▸ Knowledge-Hardware ▸ Generate Thumbnails**
  (`SliceBuilder.GenerateThumbnails`) renders each item's model (`Editor.RenderStaticPreview`) to a PNG in
  `Assets/_Game/Data/Thumbnails/`, imports it as a Sprite, and assigns `HardwareItem.thumbnail`. Build Slice
  never touches `thumbnail`, so run this in any order. Renders the RAW model → upside-down FBX get
  upside-down thumbnails (orientation fix is runtime-only).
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
`displayName`, `description`, `specs`, `modelPrefab`, `thumbnail` (menu card image), and
`modelRotationEuler` (whole-model orientation fix applied on spawn — the one spatial value kept on the SO,
since it needs no name-matching). Per-part *spatial* data (explode direction, hotspot
label/description) lives on `HardwarePart` MonoBehaviours attached to the model prefab's child objects —
NOT on the SO. This avoids fragile name-matching between SO and mesh hierarchy; controllers just call
`GetComponentsInChildren<HardwarePart>()`.

**Runtime flow.** `AppController` owns everything: single scene, panel toggle (no scene loads). On
`SelectItem` it spawns `item.modelPrefab` under `stageAnchor`, then:
- `FitModel` normalizes wildly-different import scales (scales to `targetModelSize`, recenters on anchor).
  It counts **only mesh-backed renderers** (`MeshRenderer`/`SkinnedMeshRenderer`) — ignoring particle/empty
  renderers whose bounds otherwise made models tiny/off-center. Scale math is in `Logic/FitMath` (tested).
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
  model references. Download link + per-category layout in `README.md`.
- `OrbitCamera`: touch **rotate** = one-finger drag; **zoom** = two-finger pinch (`Touchscreen.current`) or
  mouse scroll. `AppController.Start` locks landscape at runtime, but Player Settings still control the
  splash/launch orientation.
- `*.zip` and `.DS_Store` are gitignored. A 723 MB `Models.zip` backup lives in the working tree — never
  stage it; its stray `.zip.meta` is harmless noise.

## Current state & next steps (as of 2026-07-27)

Shipped (merged to `main`): 28 items / 4 categories; light card-grid menu; model fit/orientation fixes;
mobile landscape + pinch-zoom; `Organize Models` / `Fix Model Materials` / `Generate Thumbnails` commands.

Open follow-ups:
- **ProjectSettings NOT committed** — the working-tree `ProjectSettings.asset` reverted the Android app id.
  User must set in Player Settings: **Default Orientation = Landscape**, **Package Name =
  `com.knowladgehardware.adjistyr.urpblank`**, IL2CPP + ARM64. Commit it afterward.
- **Thumbnails** generated + assigned but reportedly not visible on cards in-app — needs debugging
  (check card `Icon` Image anchors/enabled, or whether `item.thumbnail` survives Play).
- **Model issues** tracked in `docs/model-issues.md`: per-model texture remaps still manual for some;
  `modelRotationEuler` guesses (6 models set to `(180,0,0)`) need per-model tuning; `mouse` model's mesh
  doesn't render (import issue, not scale/orientation).
- **UI increments left**: viewer light theme (top bar / tabs / info-rotate-exploded-hotspot panels /
  tooltip / camera bg); thumbnail transparent background; bake orientation into thumbnails.
