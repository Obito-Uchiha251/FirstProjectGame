# FirstProjectGame

A game project developed by me and friends using **Unreal Engine 5.8** and C++.

The repository contains three gameplay variants, each with its own character logic, game modes, and supporting gameplay systems.

## Gameplay Variants

### Combat
A third-person combat system featuring:
- Combo and charged attacks
- Melee damage detection and knockback
- Damageable actors and combat interfaces
- Enemy interactions
- Player health and life bar UI
- Support for multiple local players

### Platforming
A platforming movement system featuring:
- Character movement and camera controls
- Double and multi-jumping
- Wall jumping
- Coyote-time jumping
- Dash movement and animation support

### Side-Scrolling
A side-scrolling gameplay system featuring:
- Side-scrolling character movement
- Jumping and wall-jumping mechanics
- Interactive objects
- Drop-through platforms
- Pickups and collection tracking
- Jump pads and moving platforms
- Physics-based object interactions

## Project Structure

| Directory / File | Description |
|---|---|
| `Config/` | Unreal Engine project configuration |
| `Content/` | Game assets, characters, animations, and other Unreal assets |
| `Source/Game1/` | Main C++ game module |
| `Source/Game1/Variant_Combat/` | Combat gameplay implementation |
| `Source/Game1/Variant_Platforming/` | Platforming gameplay implementation |
| `Source/Game1/Variant_SideScrolling/` | Side-scrolling gameplay implementation |
| `Game1.uproject` | Unreal Engine project file |
| `Game1.slnx` | IDE solution file |

## Technologies

- Unreal Engine 5.8
- C++
- Enhanced Input
- Unreal Engine Gameplay Framework
- StateTree and Gameplay StateTree
- UMG and Slate UI

## Getting Started

1. Install Unreal Engine 5.8.
2. Clone or download this repository.
3. Open `Game1.uproject` with Unreal Engine.
4. Allow the editor to generate project files or compile the C++ modules if prompted.
5. Open the project in the Unreal Editor to explore its content and gameplay variants.

## About

This is a collaborative game development project and a place to experiment with different gameplay mechanics and systems. The repository includes both C++ gameplay code and Unreal Engine assets.
