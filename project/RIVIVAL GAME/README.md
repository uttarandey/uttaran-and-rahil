# RIVAL · Nexus playtest

This repository contains the game source. Build it locally using the instructions below. The executables, APKs and screenshots linked under Builds are local artifacts and are excluded from Git.

Open **RIVAL Dev** on Android or **Builds/RIVAL.exe** on Windows. Choose **Play** for a recorded duel or **Practice** for a fresh opponent without rewards or record changes. Both versions run offline.

## Playtest 0.3.0

Choose **Guided Duel** from Home or How to Play. Follow the gold markers to move, Dash, deploy, capture the center and hit a stationary core. Skip returns to Home. A contest, leaving a node empty or a shutdown resets capture progress on every map.

A regular duel now reserves a unique ID. Returning to the app resumes at Pause. After process loss an unfinished duel shows an interruption message. Completed duels show elapsed time, core health, captures, deployments, damage, payouts and an observed rival decision. [P09 test results and screenshots](docs/P09.md)

The Windows **RIVAL-Trial.exe** uses a temporary profile. The phone **RIVAL-Trial** keeps its own saved profile separate from **RIVAL Dev**. Use the regular build for lasting progress.

## Rivals and maps · 0.2.0

See the [verified checklist](CHECKLIST.MD) and [Google Play readiness audit](docs/PlayReadiness.md) for the next development batch, release blockers and proposed cosmetic purchase test.

[OnePlus home](Builds/OnePlus-v020-Home.png) · [Rivals & Maps](Builds/OnePlus-v020-Rivals.png) · [Nightfall](Builds/OnePlus-v020-Practice.png) · [Scouting report](Builds/OnePlus-v020-Scouting.png)

**Auto Rotation** cycles through VEX-01, Krait, Bastion, Nyx and Oracle. **Next Duel** advances to the next opponent and the highest unlocked map. Open **Rivals & Maps** to pick a particular pairing for this session. **Rematch** repeats that pairing. Practice lets you try every map immediately.

| Level | Arena | Capture | Tactical change |
|---|---|---|---|
| 1 | The Nexus | 5 s | Wide zones and straight routes |
| 2 | Sunforge | 5 s | Tighter zones and wider spacing |
| 3 | Frostline | 6 s | Longer routes on the outer lanes |
| 4 | Riftworks | 6 s | One node goes offline in rotation every 18 s |
| 5 | Nightfall | 7 s | Smallest zones and a 12 s rotation |

An offline node stops granting energy and score. Unfinished capture progress resets. Both teams face the same map rules, stats, costs, cooldowns and unit limits.

Open **Rival Memory → Scouting Report** to see the habits all five rivals share. The newest 12 completed regular duels contribute detailed observations. A trend needs at least four relevant samples. Recent matches carry more weight, so switching lanes or changing tactics can reverse a prediction. Earlier saves keep their real openings. Detailed statistics begin with the next regular duel. [How the rivals work](docs/Rivals.md)

## Playtest 0.1.3

[Home on OnePlus](Builds/OnePlus-v013-Home.png) · [Armor shop](Builds/OnePlus-v013-Armor.png) · [Emblems](Builds/OnePlus-v013-Emblems.png) · [Profile](Builds/OnePlus-v013-Profile.png)

- Tap your profile to edit your callsign, see your record and track Mastery XP. A level takes 300 XP.
- Tap either currency for match rewards. In the shop, select a finish or emblem, review its price and choose **Buy & Equip**. Owned items are free to equip again. Everything is cosmetic.
- Open **Armory** for Vanguard and all six units. Use the gear to select Precise, Balanced or Quick steering, toggle the direction arrow or reduce motion.

| Finished duel | Tech Credits | Prisms | Mastery XP |
|---|---:|---:|---:|
| Victory | 120 | 3 | 100 |
| Draw | 90 | 2 | 75 |
| Defeat | 60 | 1 | 50 |

The playtest counts earlier completed duels. The first upgrade keeps your match record and opening history. Each installation stores its own profile. No purchases use real money. See [lobby notes](docs/Lobby.md) for the save format.

## Battle controls

Start a drag anywhere in the lower-left control area. Drag a little to line up with a node, drag farther for full speed and lift to stop. The cyan arrow shows your direction. Hold that direction while tapping Dash with your other thumb. With the stick at rest, Dash goes right toward the enemy core. [See steering on the OnePlus](Builds/OnePlus-v012-Steer.png).

The three markers under the clock show control of the north, center and south nodes. A gold exclamation mark signals a contest. The Dash ring shows the respawn wait when Vanguard falls.

[Previous arena](Builds/v0.1.0/Nexus.png) · [Updated arena](Builds/Nexus.png) · [Combat](Builds/Nexus-Combat.png) · [Respawn](Builds/Nexus-Late.png). These are local Windows captures. Version 0.1.1 also passed an in-place update and [home screen check on the OnePlus](Builds/OnePlus-v011-Launch.png).

| Action | Keyboard | Mouse or touch |
|---|---|---|
| Move Vanguard | WASD | Drag from the lower left and release to stop |
| Dash Strike | Space | Press Dash |
| Pick a card | 1, 2, 3 | Choose a card |
| Deploy | J north, K center, L south | Choose a cyan plus on your side |
| Pause or resume | Esc | Use the pause or resume button |

Vanguard attacks automatically. Hold an active node uncontested for the time shown in the arena to boost energy income. Destroy the opposing core before three minutes expire or win on the weighted score. Core health counts for 50%, node control for 35% and unit damage for 15%.

**Rival Memory** shows the last 12 opening lanes from finished matches that included a deployment. Abandoning a match leaves memory unchanged. The Windows preview saves the record in `%LOCALAPPDATA%\RivalPlaytest\record.dat` and retains the preceding file as a backup. Unity uses its own persistent data directory.

## Build and check locally

Run these scripts from the project root. The Windows preview uses the Microsoft .NET SDK and targets .NET Framework 4.8. The other two checks use this laptop's Unity installation.

```powershell
.\Tools\Test.ps1
.\Tools\Preview.ps1 -Smoke
.\Tools\CheckUnity.ps1
```

The first command runs the standalone simulation checks. The second builds the executable and renders a scripted desktop session to PNG files in Builds. The third compiles runtime, editor and test sources against the installed Unity assemblies. Unity import, actual touch input and GPU performance require separate checks.

## Free Android build

The native Android project in `Android/Rival.Android.csproj` links the simulation and presentation sources from `Assets/_RIVAL/Scripts`. It does not load the Unity scene. It uses the free .NET Android workload and builds a self-contained ARM64 development APK. Each Android installation stores its own local record in the app's files directory.

Use the .NET 10 SDK with the Android workload. The build script checks ANDROID_HOME, ANDROID_SDK_ROOT and the default Android SDK folder under LocalAppData. Install Android SDK platform 36 and build tools 35.0.0. Supply `-Sdk` and `-Java` to specify your SDK and JDK folders. Add `-Setup` once to install the Android workload.

```powershell
.\Tools\FreeAndroid.ps1
.\Tools\FreeAndroid.ps1 -Trial
```

The first command builds `Builds/RIVAL-dev.apk` with app ID `com.rivalgame.nexus.dev`. The second builds `Builds/RIVAL-Trial.apk` with app ID `com.rivalgame.nexus.trial`. Both commands run the standalone tests and verify the signature and package identity. Keep the debug signing key private and use a separate release process for distribution.

## Optional Unity path

Use the 6000.3.11f1 installation under `C:\Program Files\Unity 6000.3.11f1\Editor` on this laptop. It includes AndroidPlayer. The separate Hub installation of the same version only had Windows support during setup. Settings and the scene shell are based on the installed Unity URP template. Open `Assets/_RIVAL/Scenes/Nexus.unity` and enter Play mode after activation. Check the Android SDK, NDK and OpenJDK paths under External Tools. The project is set for an ARM64 IL2CPP development build. The Android package ID and API 26 minimum are provisional.

```powershell
.\Tools\Android.ps1
```

The Unity script runs EditMode tests first. Editor activation is still required for that route. The free .NET build works independently. See `CHECKLIST.MD` and `docs/First-playable.md` for the current scope and open gates.
