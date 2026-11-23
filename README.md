# Truck Run

A small Unity driving game. Race your pickup truck down a mountain road to the finish line, weaving past crates, barrels and cones while dodging oncoming cars. It's built on **Prototype 1** of Unity Learn's [Junior Programmer pathway](https://learn.unity.com/pathways), with the course's bonus ideas added.

**▶ Play it in your browser:** https://mahesh21723.github.io/basci_truck_game/

![Unity](https://img.shields.io/badge/Unity-6000.6-black?logo=unity) ![URP](https://img.shields.io/badge/Render%20Pipeline-URP-blue) ![WebGL](https://img.shields.io/badge/Platform-WebGL-orange)

![Gameplay](Screenshots/gameplay.jpg)

## How to play

| Key | Action |
|---|---|
| W / S or ↑ / ↓ | Drive forward / brake and reverse |
| A / D or ← / → | Steer (only while moving) |
| C | Switch between chase camera and driver view |
| R | Restart the run |
| Enter / Space | Start, or drive again |

- Reach the **finish gate** (about 470 m) as fast as you can. Your best time is saved.
- Crates, barrels, cones and spools can be pushed aside, but they slow you down. Boulders don't move.
- **Hitting an oncoming car** or **driving off the road** ends the run.

![Finish](Screenshots/finish.jpg)

## What I added to the course prototype

- Title screen, timer, speedometer, distance to finish, finish and crash screens, best time (`GameManager`)
- Smooth acceleration and steering that only works while moving, driven through the Rigidbody so the truck pushes obstacles (`PlayerController`)
- Chase camera that turns with the truck, plus a driver's view (`FollowCamera`)
- Oncoming traffic in random lanes (`OncomingTraffic`)
- A road about 500 m long, with a slalom of course obstacles and a checkered finish gate
- Interface built from code with a small helper (`UIKit`)

## Scripts

| Script | What it does |
|---|---|
| [`PlayerController`](Assets/Scripts/PlayerController.cs) | Acceleration, braking and steering |
| [`FollowCamera`](Assets/Scripts/FollowCamera.cs) | Chase camera and driver view |
| [`OncomingTraffic`](Assets/Scripts/OncomingTraffic.cs) | Spawns and moves the oncoming cars |
| [`GameManager`](Assets/Scripts/GameManager.cs) | Timer, finish, crash, best time and screens |
| [`UIKit`](Assets/Scripts/UIKit.cs) | Builds the panels, text and buttons |

The repo also keeps the course's *Challenge 1* plane scene (`Assets/Scenes/Challenge 1.unity`). Its polished version is in [basic_plane_game](https://github.com/MAHESH21723/basic_plane_game).

## Run it yourself

1. Open the project in **Unity 6 (6000.6)** with the WebGL module installed.
2. Open `Assets/Scenes/Prototype 1.unity` and press **Play**.
3. To rebuild the browser version, use **Truck Run → Build WebGL to docs**, or run it headless:
   ```
   Unity.exe -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod WebBuild.Build
   ```
   The build goes to `docs/`, which GitHub Pages serves.

## Credits

- **Course and project base:** [Unity Learn – Junior Programmer pathway](https://learn.unity.com/pathways), *Prototype 1* and *Challenge 1*, by Unity Technologies.
- **3D models (vehicles, obstacles, road, sky):** from the Unity Learn *Course Library*, provided to Unity Learn by [Synty Studios](https://assetstore.unity.com/publishers/5217). As the included [licence note](Assets/Course%20Library/_Source_Files/_LICENSE.txt) says, these assets are **not for commercial use**. This project is a non-commercial learning project.
- **Font:** Liberation Sans (SIL Open Font License), bundled with TextMesh Pro.
- **Game code and additions:** Maheshwaran.

## Author

**Maheshwaran**: [kmaheshwaran9965@gmail.com](mailto:kmaheshwaran9965@gmail.com) · [github.com/MAHESH21723](https://github.com/MAHESH21723)
