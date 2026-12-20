# Unity Project Bootstrap

The repository contains design handoffs plus reusable C# UI and bridge-run gameplay source. It is not yet a complete Unity project. The first prototype defaults are now selected in [PROJECT_DECISIONS.md](PROJECT_DECISIONS.md). If you do not have a PC, read [CLOUD_BUILD_SETUP.md](CLOUD_BUILD_SETUP.md) for the cloud validation path and its current prerequisites.

## Pinned project defaults

- **Unity Editor:** Unity 6.7 LTS, version `6000.7.0f1`.
- **Template:** Universal 3D.
- **Render pipeline:** URP version resolved by the Unity 6.7 template.
- **Platform:** Android first.
- **Minimum API:** 29 (Android 10).
- **Target API:** 36 (Android 16).
- **Scripting:** IL2CPP, ARM64.
- **Graphics APIs:** Vulkan preferred, OpenGLES3 compatibility fallback.
- **Input:** Unity Input System.
- **Orientation:** Landscape for the first prototype.
- **Reference performance class:** Galaxy S23 / Snapdragon 8 Gen 2 class, 8 GB RAM.
- **Minimum performance class:** Snapdragon 778G-class, 6 GB RAM; stable 30 FPS compatibility target.

Google Play requires new apps and app updates to target Android 16 / API 36 from August 31, 2026. Re-check this policy before each release. See [Google Play target API requirements](https://support.google.com/googleplay/android-developer/answer/11926878).

Unity 6.7 LTS was selected as the current Unity 6 LTS baseline. It provides two years of regular bug-fix patches and critical platform updates. See [Unity's 6.7 LTS announcement](https://unity.com/blog/unity-6.7-lts-is-now-available) and [6000.7.0f1 release notes](https://unity.com/releases/editor/whats-new/6000.7.0f1).

## Create the project

1. Install Unity Editor **6000.7.0f1** through Unity Hub.
2. Install that Editor's **Android Build Support**, including Android SDK & NDK Tools and OpenJDK.
3. In Unity Hub, create a **Universal 3D** project using Editor 6000.7.0f1.
4. Use a clean working copy of this repository as the project location. If the repository already contains files, create the project in a temporary sibling directory first, then merge the Editor-generated project files into the repository. Do not overwrite or delete the existing source.
5. Open the project and wait for initial import and package resolution.
6. Verify the URP version resolved by the template. Do not independently upgrade it during the first prototype.
7. Install/verify **uGUI** through Package Manager. In Unity 6.7, TextMesh Pro is included with uGUI; do not install or pin the retired standalone TMP package. Verify that the Unity Test Framework and Test Runner are available; the Test Framework is a Unity 6.7 core package tied to the Editor version. The EditMode test assemblies under `Assets/Tests/EditMode` use the framework; do not remove their `TestAssemblies` references.
8. Unity 6.7 includes the Input System as an Editor core package. Verify it is available; do not try to independently upgrade or pin it outside the Editor version.
9. In Project Settings → Player, set Active Input Handling to **Input System Package (New)**.
10. Set default orientation to Landscape.
11. Set Minimum API Level to API 29 and Target API Level to API 36.
12. Set Scripting Backend to IL2CPP and Target Architectures to ARM64.
13. Enable Vulkan and keep OpenGLES3 as the compatibility fallback.
14. Switch the active build platform to Android and verify that the project compiles before scene work.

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

The `Overworldly.UI` assembly references `Unity.TextMeshPro`, `Unity.UGUI`, and `Unity.InputSystem`; `Overworldly.Gameplay` references `Unity.TextMeshPro` and `Unity.UGUI`. In Unity 6.7, TextMesh Pro is delivered with uGUI, while Input System and Test Framework are core packages tied to the Editor version. Verify those assemblies are available after import; do not add retired or independently pinned package versions as a workaround.

Commit the Editor-generated `ProjectVersion.txt`, `Packages/manifest.json`, and `Packages/packages-lock.json`. Do not hand-author or guess their contents.

## First Editor validation

1. Open the Console and resolve all compile errors before scene work.
2. Confirm `Overworldly.UI`, `Overworldly.Gameplay`, `Overworldly.Tests.EditMode`, and `Overworldly.Tests.UI` assemblies compile.
3. Open **Window → General → Test Runner**, select EditMode, and run the gate arithmetic and run-session lifecycle tests.
4. Run **Tools → Overworldly → Build UI Playground**, then **Tools → Overworldly → Validate UI Playground**. Follow `Assets/_Project/UI/UI_PLAYGROUND_SETUP.md` for the sample scene checks.
5. Run **Tools → Overworldly → Build Bridge Run Prototype**. The builder automatically invokes the scene validator. See `Assets/Editor/README.md`; use `Assets/_Project/Gameplay/BridgeRun/SCENE_SETUP.md` for the generated hierarchy and manual fallback.
6. Review the [BRIDGE_RUN_PLAYTEST.md](BRIDGE_RUN_PLAYTEST.md) checklist. Run **Tools → Overworldly → Validate Bridge Run Prototype** manually after any scene edits. Verify navigation, modal LIFO behavior, confirmation actions, safe-area updates, button states, touch steering, gate selection, enemy/boss combat, pause/resume, results, and replay.
7. Save scenes and prefabs; commit all generated `.unity`, `.prefab`, and `.meta` files.
8. Build an Android development APK and install it on the reference device class.
9. Record exact Editor/package versions, device model, OS version, resolution, temperature, frame-time observations, and warnings.

## Cloud build path\n\nA manual GitHub Actions workflow is available at `.github/workflows/unity-cloud-ci.yml`. Once the Editor-generated project files and Unity Personal CI secrets are present, it runs EditMode tests, generates the Bridge Run scene, and builds an unsigned Android development APK. The workflow intentionally stops at preflight while the repository is source-only. See [CLOUD_BUILD_SETUP.md](CLOUD_BUILD_SETUP.md) for the no-PC caveat: GameCI's documented Personal-license setup still requires a one-time Unity Hub activation to create a `.ulf` file.\n\n## Repository hygiene

- Commit Unity `.meta` files alongside their assets.
- Keep generated `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, and local build output out of Git.
- Review the Unity-oriented `.gitignore`.
- Do not commit signing keys, keystores, passwords, SDK paths, or machine-specific credentials.
- Do not claim Android support based only on an Editor play session.

## Bootstrap exit criteria

The project bootstrap is complete only when:
- A clean checkout opens in Editor 6000.7.0f1 without missing package or script errors.
- Both runtime assemblies compile.
- The UI Playground scene exists and passes its checklist.
- The Bridge Run prototype scene runs through gates, waves, combat, pause, finish, result, and retry.
- A development APK builds and launches on a physical Android device.
- Sustained performance is measured against the selected 60/30 FPS tiers.
