# Unity Project Bootstrap

This repository currently contains design handoffs plus reusable C# UI and bridge-run gameplay source. It is not yet a complete Unity project. Use this guide to create the Editor-owned project files without guessing an unapproved Unity patch or package lock.

## Decisions to pin before the first project commit

Record these in the project README or a short decision record when selected:

- Exact Unity 6 Editor version (including patch).
- Matching URP package version installed by that Editor.
- Android minimum OS/API level and target API level.
- Android graphics API policy (Vulkan/OpenGLES compatibility decision).
- Reference Android device and minimum supported device class.
- Landscape-only versus multi-orientation support.

Do not hand-author ProjectVersion.txt, Packages/packages-lock.json, or generated ProjectSettings assets. Let the selected Unity Editor create and serialize them.

## Create the project

1. Install the selected Unity 6 Editor through Unity Hub.
2. Install that Editor's **Android Build Support**, including Android SDK & NDK Tools and OpenJDK.
3. In Unity Hub, create a **Universal 3D** project using the selected Editor.
4. Set the project location to a clean working copy of this repository. If the repository already contains files, do not overwrite or delete them; create the project in a temporary sibling directory first, then merge the Editor-generated project files into the repository.
5. Open the project and wait for the initial import and package resolution to finish.
6. Confirm the installed URP version in Package Manager and record it. Do not update packages independently of the pinned Editor without testing.
7. Install/verify:
   - Universal Render Pipeline (template dependency).
   - Unity UI (uGUI).
   - TextMeshPro.
   - Input System.
8. In Project Settings → Player → Active Input Handling, select **Input System Package (New)** or **Both**. The UI Back adapter has compile-time support for either backend; prefer the new Input System for new UI actions.
9. Set the default orientation to Landscape for the first bridge-combat prototype, while keeping the product decision marked provisional until tested.
10. Switch the active build platform to Android and verify that the project compiles before importing gameplay assets.

## Merge this repository's source

Preserve the existing repository folders and import/copy the Editor-generated project files into the repository working tree. Ensure the following source structure remains intact:

```text
Assets/
└── _Project/
    ├── Gameplay/
    │   ├── Overworldly.Gameplay.asmdef
    │   └── BridgeRun/
    │       └── Combat/
    └── UI/
        ├── Scripts/
        │   ├── Overworldly.UI.asmdef
        │   ├── Components/
        │   ├── Core/
        │   ├── Navigation/
        │   └── SafeArea/
        ├── README.md
        ├── IMPLEMENTATION_NOTES.md
        └── UI_PLAYGROUND_SETUP.md
Packages/
ProjectSettings/
```

The `Overworldly.UI` and `Overworldly.Gameplay` assembly definitions reference `Unity.TextMeshPro` and `Unity.UGUI`. If Unity reports either reference missing, install/enable the corresponding packages through Package Manager; do not remove the assembly references as a workaround.

## First Editor validation

1. Open the Console and resolve all compile errors before scene work.
2. Confirm the Overworldly.UI assembly compiles.
3. Follow Assets/_Project/UI/UI_PLAYGROUND_SETUP.md to create the UI Playground scene.
4. Create a temporary Bridge Run scene using `Assets/_Project/Gameplay/BridgeRun/SCENE_SETUP.md`. Keep it separate until the UI and gameplay slices are both validated.
5. Verify navigation, modal LIFO behavior, confirmation actions, safe-area updates, and button states.
6. Save the scene and commit the generated .unity and .meta files.
7. Make an empty Android development build and install it on the reference device.
8. Record the Editor version, package versions, device model, OS version, resolution, and any warnings.

## Repository hygiene

- Commit Unity .meta files alongside their assets.
- Keep generated Library/, Temp/, Obj/, Logs/, UserSettings/, and local build output out of Git.
- Use a Unity-appropriate .gitignore; review it before committing.
- Do not commit signing keys, keystores, passwords, SDK paths, or machine-specific credentials.
- Do not claim Android support based only on an Editor play session.

## Bootstrap exit criteria

The project bootstrap is complete only when:
- The exact Unity Editor and package versions are recorded.
- A clean checkout opens without missing package or script errors.
- The UI assembly compiles.
- The UI Playground scene exists and passes its checklist.
- A development APK builds and launches on the reference Android device.
