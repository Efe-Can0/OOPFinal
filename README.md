# Cube Escape

A small 3D Unity game. You move a blue cube with WASD or the arrow keys across a field full of red traps.
Every trap you touch takes away health, and green potions give some of it back. If your health reaches 0, the game is over.

## Roles

- **Main character** = `Player` (blue cube, keyboard movement, values set in the Inspector)
- **Protected value** = `Health` (the setter keeps it between 0 and MaxHealth; `IsAlive` is a calculated get-only property)
- **Decreases it** = `Trap` (red cube, takes 20 health)
- **Increases it** = `Potion` (green sphere, gives 25 health, then disappears)
- **Data class** = `PlayerStats(playerName, speed, maxHealth)`, created with `new` in `Player.Start()`

## How to play

Open `Assets/Scenes/Main.unity` and press Play. Use WASD or the arrow keys to move.
