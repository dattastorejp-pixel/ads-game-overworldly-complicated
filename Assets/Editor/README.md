# Unity Editor automation

The repository includes a prototype scene generator at `Assets/Editor/BridgeRunPrototypeBuilder.cs`.

After the Unity 6.7 project is opened and the runtime assemblies compile:

1. Import **TMP Essential Resources** if TextMeshPro reports a missing default font.
2. Select **Tools → Overworldly → Build Bridge Run Prototype**.
3. The generator creates the bridge scene, six gate data assets, gate/squad materials, enemy/projectile/squad-unit/boss prefabs, wave markers, touch zone, HUD, pause/result panels, boss health and encounter wiring, retry wiring, and registers the scene in Build Settings.
4. Open `Assets/_Project/Scenes/BridgeRun_Prototype.unity` and enter Play Mode.
5. Test mouse drag in Editor, then touch drag and sustained performance on Android.

The generator is intentionally destructive only to the open scene: it creates/replaces the named prototype scene in a fresh empty scene. Existing gate assets are reset to the prototype's default values; existing enemy/projectile/squad-unit prefabs are reused unchanged. It is an Editor utility, not a runtime dependency.

The generator has not yet been run in Unity Editor in this environment. Treat its first execution as an integration test; inspect the Console and validate all references before committing the generated scene and prefabs.
