# Unity Script Database

A collection of the utility scripts, components and editor tools I keep reaching for across Unity
projects, gathered into one place so they can be picked over instead of rewritten. Everything here
comes from shipped or in-progress work rather than from tutorials.

The repository is a plain Unity project, so each script can be opened, inspected and dropped into a
scene as it is. It is not a package — copy what you need.

## Requirements

| | |
| --- | --- |
| Unity | 6000.0.72f1 (URP) |
| Scripting backend | .NET Standard 2.1 |

Not every script needs every dependency — the **Needs** column below says which ones do.

| Dependency | Where it comes from | Used by |
| --- | --- | --- |
| [R3](https://github.com/Cysharp/R3) | UPM (`com.cysharp.r3`) + NuGet | reactive collections, audio, input helpers |
| Input System | UPM (`com.unity.inputsystem`) | `InputActionExtensions` |
| TextMeshPro | UPM (`com.unity.ugui`) | `FpsCounter` |

No tweening library is required — the audio fades are implemented against `Time`, so the only
third-party runtime dependency is R3.

## Layout

```
Assets/ScriptDatabase/
  Runtime/    ScriptDatabase.Runtime.asmdef
  Editor/     ScriptDatabase.Editor.asmdef
```

One folder per namespace, one assembly definition per side. Runtime code never reaches into
`UnityEditor`, so the runtime assembly compiles into a player build untouched.

## Contents

### Audio — `Game.Audio`

| Script | What it does | Needs |
| --- | --- | --- |
| `AudioManager` | Pooled playback driven by a config asset: 2D/3D sounds, per-channel volume as observables, fades and crossfades. | R3 |
| `IAudioManager` | The interface the rest of the game talks to, so playback can be faked in tests. | R3 |
| `AudioConfig` | `ScriptableObject` holding the sound table, pool sizes and default volumes. | — |
| `SoundConfig` | Per-sound authoring data: clips, channel, volume, pitch, looping. | — |
| `SoundType` / `SoundChannel` | Sound identifiers and mixing groups. Meant to be replaced per project. | — |
| `ActiveSound` | A sound currently holding a pooled source. | — |
| `VolumeFade` | Eased volume ramp applied as a multiplier, so volume sliders keep working mid-fade. | — |

### Core — `Game.Core`

| Script | What it does | Needs |
| --- | --- | --- |
| `Singleton<T>` | `MonoBehaviour` singleton with optional `DontDestroyOnLoad`, lazy creation and an initialization event. | — |

### Diagnostics — `Game.Diagnostics`

| Script | What it does | Needs |
| --- | --- | --- |
| `FpsCounter` | Frame rate readout averaged over a sliding window, allocation-free while the number holds steady. | TextMeshPro |
| `DebugLogWrapper` | Colour-tagged logging that is compiled out of release builds and mirrors messages into crash reporting. | — |

### Extensions — `Game.Extensions`

| Script | What it does | Needs |
| --- | --- | --- |
| `VectorExtensions` | Rounding, component-wise math, comparisons, 90° rotations, swizzles and `With*` setters. | — |
| `RectIntExtensions` | `Intersection`, `Grow` and `Shrink` for grid rectangles. | — |
| `TransformExtensions` | Axis setters and `DestroyChildren`. | — |
| `ColorExtensions` | `WithAlpha` and rich-text hex conversion. | — |
| `CollectionExtensions` | Weighted and uniform random picks, reservoir sampling, swap-remove, Fisher-Yates shuffle, cyclic indexing. | — |
| `NumericExtensions` | Non-negative modulo, `bool.ToInt`, budget-style `Consume`. | — |
| `StringExtensions` | `Reverse`. | — |
| `CanvasPositioningExtensions` | World, screen and viewport positions converted into canvas space. | — |

### Reactive — `Game.Reactive`

| Script | What it does | Needs |
| --- | --- | --- |
| `ReactiveList<T>` | List that publishes its size as an observable and survives binary serialization. | R3 |
| `ReactiveQueue<T>` | Queue counterpart of the above. | R3 |
| `CollisionObserver` | Collision messages exposed as streams, so reacting logic can live off the colliding object. | R3 |
| `InputActionExtensions` | Input System actions as observables. | R3, Input System |
| `ObservableExtensions` | `TakeUntilDisable`, tying a subscription to a component's enabled state. | R3 |

### Serialization — `Game.Serialization`

| Script | What it does | Needs |
| --- | --- | --- |
| `SavingSystem` | Binary save/load in `persistentDataPath` with atomic writes, sync and async, plus deep clone. | — |
| `SceneField` | Inspector field that takes a scene asset and stores its name, so renames do not break loading. | — |
| `SVector2` / `SVector2Int` / `SVector3` | Serializable stand-ins for Unity vectors, with implicit conversions. | — |

### UI — `Game.UI`

| Script | What it does | Needs |
| --- | --- | --- |
| `SafeArea` | Anchors a panel to the device safe area and re-applies on rotation. | — |
| `SafeBottomPanel` | Grows a bottom-anchored panel by the safe area inset while keeping it flush with the edge. | — |
| `Billboard` | Keeps an object aligned with the camera plane. | — |
| `Preloader` | Stepped loading spinner that keeps turning at `timeScale` zero. | — |
| `MultiTapTrigger` | Fires an event after N rapid taps — the usual way to hide a debug menu. | R3 |
| `CurrencyConverter` | Compact number formatting (`1.5K`, `2M`), culture-invariant. | — |
| `TimeFormatter` | Countdown formatting that drops units too large to matter. | — |

### Utilities — `Game.Utilities`

| Script | What it does | Needs |
| --- | --- | --- |
| `MathUtils` | Double-precision clamping and per-axis angle damping. | — |
| `RandomUtils` | Ranges packed into vectors, symmetric noise, weighted coin flips, unit circle directions. | — |
| `CameraUtils` | Orthographic viewport size in world units. | — |
| `SpawnUtils` | Non-overlapping spawn points in a ring segment via rejection sampling. | — |
| `ObjectUtils` | `Nullify`, for handing over a reference and clearing it in one statement. | — |
| `Emitter` | Sub-frame emission scheduler that carries leftover frame time instead of rounding it away. | — |
| `QuaternionUtil` | Rotation integration and `SmoothDamp` for orientations. MIT, by Max Kaufmann. | — |

### Editor — `Game.Editor`

| Script | What it does |
| --- | --- |
| `BuildConfigMenu` | Menu items to switch the project between debug and release script defines. |
| `BuildDefines` | Define symbol read/write helpers on the `NamedBuildTarget` API. |
| `BuildDefinesPreprocessor` | Build-time guard against shipping a build with debug symbols still defined. |
| `SceneFieldDrawer` | Property drawer for `SceneField`. |

## Third-party code

A few scripts are adapted from public sources and keep their attribution in the file header:
`QuaternionUtil` (MIT, Max Kaufmann), `CanvasPositioningExtensions`, `SceneField`, and the weighted
random pick in `CollectionExtensions`.

DOTween is present in `Assets/Plugins/Demigiant` under Demigiant's own licence, which this
repository's licence does not cover. No script in this collection depends on it, so the plugin can
be removed without touching any code.
