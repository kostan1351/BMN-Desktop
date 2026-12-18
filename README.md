# BM@N Desktop

BM@N Desktop is a Unity project for viewing a 3D model of the BM@N experimental setup.

## Requirements

- [Git](https://git-scm.com/)
- [Unity Hub](https://unity.com/download)
- Unity `6000.2.11f1`

## Installation

Clone the repository:

```bash
git clone https://github.com/kostan1351/BMN-Desktop.git
cd BMN-Desktop
```

Add the project folder to Unity Hub and open it with Unity `6000.2.11f1`. On first launch, Unity will automatically import the files and install the required packages.

## Running

Open the scene `Assets/Scenes/0-MainScence.unity` and press the **Play** button at the top of the Unity editor.

## Environment

The base environment for viewing the setup is the technical hall `InstallationRoom` in the scene `2-SampleScene`. It is saved as `Assets/Prefabs/InstallationRoom.prefab`: the walls, floor, ceiling panels, and lighting can be modified independently of the setup model.

The hall includes floor and wall textures, markings, a BM@N sign, and a decorative entrance. Textures are located in `Assets/Textures`, and reflections are pre-baked.

In the PC profile, the dynamic shadow distance is limited to 300 units, and the soft shadow quality is set to Low. [Before/after optimization measurements](Docs/Performance/2026-10-20/README.md) contain the results, test conditions, and source data.

## Updating the Project

To download the latest changes:

```bash
git pull origin main
```

## Prebuilt Versions

Prebuilt versions of the project are available on the [Releases page](https://github.com/kostan1351/BMN-Desktop/releases).
