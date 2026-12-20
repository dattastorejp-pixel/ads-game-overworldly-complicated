# Project Decisions

This is the current default decision record. These choices are approved for the first playable Android prototype and may be revised only when device testing or a demonstrated technical issue justifies it.

## Engine and project

| Area | Decision |
|---|---|
| Unity Editor | **Unity 6.7 LTS — 6000.7.0f1** |
| Project template | Universal 3D |
| Render pipeline | URP, using the version resolved by the Unity 6.7 template |
| Scripting | C# |
| Scripting backend | IL2CPP |
| Android architecture | ARM64 |
| Input | Unity Input System |
| UI | uGUI + TextMeshPro |
| Scene orientation | Landscape-only for the first playable prototype |
| UI reference resolution | 1920 × 1080, CanvasScaler Match = 0.5 |
| Frame-rate policy | 60 FPS target on reference class; stable 30 FPS compatibility tier |

Unity 6.7 LTS was selected because it is the current Unity 6 LTS release and receives two years of regular bug-fix patches and critical platform updates. The exact Editor patch is pinned so all contributors use the same editor. [Unity 6.7 LTS announcement](https://unity.com/blog/unity-6.7-lts-is-now-available) · [Editor 6000.7.0f1 release notes](https://unity.com/releases/editor/whats-new/6000.7.0f1)

## Android targets

| Area | Decision |
|---|---|
| Minimum Android API | API 29 (Android 10) |
| Target Android API | API 36 (Android 16) |
| Graphics APIs | Vulkan preferred; OpenGLES3 compatibility fallback |
| Reference performance class | Samsung Galaxy S23 class, Snapdragon 8 Gen 2, 8 GB RAM |
| Minimum performance class | Snapdragon 778G-class GPU/CPU, 6 GB RAM |
| Performance floor | 30 FPS stable on minimum class; 60 FPS target on reference class |

Google Play requires new apps and app updates to target Android 16 / API 36 from August 31, 2026. Keep the target API updated when Play policy changes. [Google Play target API requirements](https://support.google.com/googleplay/android-developer/answer/11926878)

The device models above define test classes, not a claim that those exact physical devices have already been tested. Record actual device, OS, temperature, and frame-time results after hardware validation.

## Unity 6.7 package policy

- Create the project from the Universal 3D template and retain its Editor-resolved URP package version.
- Install/verify uGUI through Package Manager; Unity 6.7 includes TextMesh Pro in uGUI.
- Unity 6.7 includes the Input System as an Editor core package. Do not attempt to independently upgrade or pin the Input System package outside the Editor version. [Unity 6.7 release notes](https://unity.com/releases/editor/whats-new/6000.7.0f1)
- Commit the Editor-generated `Packages/manifest.json` and `Packages/packages-lock.json` after project creation.
- Do not hand-author generated `ProjectSettings`, package locks, or `.meta` files.

## First bridge-run prototype

- The lead hero is the movement and collision authority.
- The hero auto-runs forward and uses horizontal touch drag to steer across the bridge.
- First touch on the gameplay touch zone starts a Ready run.
- Gate rows offer left/right lanes and apply +, ×, or − effects to supporting squad count.
- Supporting squad count is clamped to 0–999 in the prototype; up to 18 visible followers are shown behind the hero from a fixed pool.
- The hero auto-fires forward while the run is active; the final boss uses a two-phase projectile pattern and must be defeated before the clear trigger.
- Enemy waves spawn in lane-distributed groups; prototype projectiles damage one target each. The hero starts with 100 health and fails the run at zero.
- Finish and fail volumes end an attempt. Retry resets the temporary run state and re-arms triggers.
- Prototype reward preview: 10 credits per enemy defeated plus 25 for a clear; 5 per defeat on failure. This is temporary tuning data, not persistent currency.

## Rendering and performance defaults

- URP Forward renderer.
- One gameplay camera and one main directional light.
- No additional real-time shadow-casting lights in the prototype.
- Object pooling is required before increasing enemy/projectile/effect counts beyond the small test wave.
- Target 30–50 visible active enemies only after profiling confirms headroom; the first prototype uses small waves.
- Profile on physical devices, including sustained 20–30 minute sessions. Editor FPS is not acceptance.

## Status

These are selected project defaults. They do not mean the Unity project has already been generated, opened, compiled, or tested on a device. Editor-generated project files and physical-device validation remain outstanding.
