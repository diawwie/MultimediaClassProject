# PlatformerLab ~ World1 & World2

Unity 6 (6000.6.0f1) 2D platformer course project.

Open the `PlatformerLab` folder as a Unity project. The build scene list is:

1. `Assets/Scenes/MovementLab.unity`
2. `Assets/Scenes/World1.unity`
3. `Assets/Scenes/World2.unity`

## Controls

- **Move:** A / D or arrow keys
- **Jump:** Space (hold for a higher jump, release early for a short hop)
- **Restart:** button on the end panel

## How the game flows

- **World1:** run to the right, avoid the patrollers and spikes, collect coins.
  Touching the **pole** at the end now plays a sound once (it no longer ends the game).
  Walk on to the **door** right after the pole: it has a trigger with `Door.cs` and loads **World2**.
  Falling into a pit still ends the game with "Game over".
- **World2:** the second, food-themed level (220 tiles wide). Collect coins, burgers and cheese,
  deal with the three enemy types and touch the **pole** at the end to finish the level; the
  end panel shows **"Level complete!"**.

## World1 changes

| Change | Where |
| --- | --- |
| Pole plays a sound once instead of ending the game | `Goal.cs` (`completesLevel = false`, `reachClip = jingles_NES12`) |
| Door after the pole loads World2 | `Door` object in `World1.unity` (trigger `BoxCollider2D` at x = 115.5 + `Door.cs`, `sceneToLoad = "World2"`) |

## World2

- **Scene:** `Assets/Scenes/World2.unity`, 220 tiles wide (x = 0..219), built the same way as World1:
  `Main Camera` (CameraFollow, level 0..220), `Background` (Parallax), `Grid` with `Ground` and `Decor`
  tilemaps, `Walker` player, `Canvas` (score + end panel), `EventSystem`, `GameManager`,
  `AudioManager`, `Music`.
- **Tile set:** the level tiles, decorations and food sprites are from the Kenney
  **Pixel Platformer Food Expansion** pack (toast and cake ground, cracker / cheese / hot-dog
  platforms, a hot-dog bridge over the wide pit, food decorations, food enemies and pickups).
  Sprites: `Assets/Sprites/FoodExpansion`, tile assets: `Assets/Tiles/FoodExpansion`.
- **Background music:** `Assets/Audio/Music/jingles_PIZZI07.ogg` on the `Music` object,
  `AudioSource.loop = true`, `playOnAwake = true`.
- **Background (same template as World1):** `Background` → `Parallax` with the three tiled strips
  `Fill`, `Skyline`, `FillDown`. `Fill` is the solid sky strip: it is stretched over the whole sky
  and sorted behind the others, so the sky is one clean soft pink from the top of the screen down to
  the horizon (no seam with the camera). `Skyline` draws the lighter pink cloud band and tree
  silhouettes on top, `FillDown` is the darker rose band that is only seen in the pits.
- **Decor:** every decoration on the `Decor` tilemap is a complete sprite or built from its parts so
  nothing looks cut off: tall lollipops = stick + lolly head, candy canes = striped shaft + hook,
  tall candles = candle body + flame, big cakes = the three cake tiles side by side with candles on
  top; plus single-tile items (mug, bottles, glasses, burgers, meringues, cheese, ...).
- **End area:** after the cracker staircase there is a cracker platform with the last Cheese and
  three coins, the patroller walks underneath it, and the flag pole stands on the ground at cell
  x = 210. Nothing floats in the air there.
- **Score HUD:** the `Canvas` in World2 is the same one World1 uses – `ScoreText` ("Score: n")
  anchored in the top-left corner and updated by `GameManager.AddScore` when something is collected.

### Enemies (3 types)

| Enemy | Status | Movement | Sprites / animation | Points when stomped |
| --- | --- | --- | --- | --- |
| Patroller | existing | walks back and forth, turns at edges/walls | base pack, `Patroller.controller` | 100 |
| **Donut** | new | rolls along a platform, faster than the Patroller, turns at edges/walls | Food Expansion donut sprites, `Donut_Roll.anim` (2 frames) + `Donut.controller`, `DonutController.cs` | 150 |
| **Hopper** | new | stays on its platform and hops straight up every 1.2 s | Food Expansion cream/sprinkle sprites, `Hopper_Hop.anim` (2 frames) + `Hopper.controller`, `HopperController.cs` | 200 |

All three hurt the player on side contact, can be defeated by jumping on them, and bounce the player up.

### Collectibles (3 types)

| Collectible | Status | Points | Animation |
| --- | --- | --- | --- |
| Coin | existing | 10 | `Coin_Spin.anim` |
| **Burger** | new | 25 | `Burger_Bob.anim` (floats up and down) + `Burger.controller` |
| **Cheese** | new | 50 | `Cheese_Pulse.anim` (pulses in size) + `Cheese.controller` |

New collectibles reuse the existing pickup behaviour (`Coin.cs`) with different points and sprites.

### End of the level

The Decor tilemap ends with the flag pole (cell x = 210). Its trigger has `Goal.cs` with
`completesLevel = true`, so touching it calls `GameManager.LevelComplete()` which shows
**"Level complete!"** and plays the win jingle.

  ## Extra touch: Lives system

Added a 3-heart lives system (not part of the seminar requirements, but I thought it would add a personal touch :3) via `HeartsHUD.cs` and `GameManager.TakeDamage()` (with a `0.8s` damage cooldown):

- **Enemies & hazards:** hitting a `Patroller`, `Donut`, or `Hazard` (spikes) removes 1 heart instead of causing an instant game over.
- **Game over:** reaching 0 hearts triggers the end panel (`Game over`).
- **Pits:** falling below `fallLimit` still triggers an instant game over.


## Kenney packs used

All art and audio come from [kenney.nl](https://kenney.nl) (CC0):

- **Pixel Platformer** – base pack, already used in World1 (player, patroller, coins, spikes,
  background strips, pole, door, tiles). https://kenney.nl/assets/pixel-platformer
- **Pixel Platformer Food Expansion** – new in World2: every World2 level tile, decoration tile,
  the Donut and Hopper enemy sprites and the Burger and Cheese collectible sprites.
  https://kenney.nl/assets/pixel-platformer-food-expansion
- **Music Jingles** – `jingles_NES11.ogg` / `jingles_NES12.ogg` (lose / win jingles, World1) and
  `jingles_PIZZI07.ogg` (looping background music in World2).
  https://kenney.nl/assets/music-jingles

- **Impact Sounds** – `impactPunch_medium_000.ogg` (stomp), `impactSoft_medium_000.ogg` (landing).
  https://kenney.nl/assets/impact-sounds
- **Interface Sounds** – `confirmation_001.ogg` (pickup / pole), `pluck_001.ogg` (jump).
  https://kenney.nl/assets/interface-sounds

The Food Expansion license file is kept at `PlatformerLab/Assets/Sprites/FoodExpansion/License.txt`.
