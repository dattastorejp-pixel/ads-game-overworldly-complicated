# Unity Editor automation

The repository includes a prototype scene generator at `Assets/Editor/BridgeRunPrototypeBuilder.cs`.

After the Unity 6.7 project is opened and the runtime assemblies compile:

1. Verify the uGUI package's bundled TextMesh Pro default resources are available. Unity 6.7 uGUI ships the default font, materials, shaders, and TMP Settings; do not import the retired standalone TMP package.
2. Select **Tools → Overworldly → Build Bridge Run Prototype**.
3. The generator creates the bridge scene, six gate data assets, gate/squad/boss materials, ranged-enemy/player-projectile/squad-unit/boss/hostile-projectile prefabs, wave markers, touch zone, HUD, pause/result panels, boss health and encounter wiring, retry wiring, and registers the scene in Build Settings.
4. The builder automatically runs the scene validator after generation; it also remains available as **Tools → Overworldly → Validate Bridge Run Prototype**.
5. Open `Assets/_Project/Scenes/BridgeRun_Prototype.unity` and enter Play Mode.
6. Test mouse drag in Editor, then touch drag and sustained performance on Android.

The generator replaces the named Bridge Run prototype scene, resets its six named gate assets to prototype defaults, and updates the named prototype materials. Existing enemy/projectile/squad-unit/boss prefabs are reused unchanged when their expected components are present. It does not delete other scenes. It is an Editor utility, not a runtime dependency.

The builder and validator have not yet been run in Unity Editor in this environment. Treat its first execution as an integration test; inspect the Console and validate all references before committing the generated scene and prefabs.


## Cloud build entry point

The GameCI workflow uses
`Overworldly.EditorTools.BridgeRunCIBuilder.BuildAndroid` as its custom build
method. It generates the prototype scene, requires the scene validator to
return a clean result, then builds the enabled scenes as an unsigned Android
development APK at `build/Overworldly-Android.apk`.

The validator exposes `ValidateForCI()` so automation can fail the build when
scene wiring checks report errors. The regular menu item remains available for
interactive validation. Neither this build method nor the workflow has been
executed in Unity yet; see [CLOUD_BUILD_SETUP.md](../../CLOUD_BUILD_SETUP.md)
for project and licensing prerequisites.


Unity Build Automation can use the separate pre-export hook
`Overworldly.EditorTools.BridgeRunCloudBuildHooks.PreExport`. Configure this
method in the Android target's Advanced Settings. It generates the prototype
scene and throws if validation fails. See the root
[CLOUD_BUILD_SETUP.md](../../CLOUD_BUILD_SETUP.md) for dashboard setup and
usage-cost cautions.


## UI Playground generator

- `UIPlaygroundBuilder.cs` creates the presentation-only Hub, Character, Settings,
  navigation, confirmation modal, sample controls, and shared GameButton/Buy/Upgrade/Back prefabs.
- `UIPlaygroundValidator.cs` checks the generated scene's core references, shared
  prefab assets, and required UI services.
- Run **Tools → Overworldly → Build UI Playground**, then
  **Tools → Overworldly → Validate UI Playground**.
- The sample scene does not connect to or modify authoritative player state.
  Neither generator nor validator has yet been executed in Unity.


### TextMesh Pro resources for cloud generation

The Bridge Run and UI Playground editor builders now check for TextMesh Pro's default font before creating TMP labels. If the project has not imported TMP Essential Resources, the builder locates the package through the uGUI assembly and imports `Package Resources/TMP Essential Resources.unitypackage` non-interactively before scene generation. This avoids dereferencing `TMP_Settings.defaultFontAsset` when TMP Settings are absent. Unity 6.7 cloud validation is still required to confirm the import completes in the Build Automation pre-export environment.
