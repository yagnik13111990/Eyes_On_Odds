# Eyes On Odds (2D)

A small Unity 2D perception game where the player must quickly identify the odd tile out of a 3×3 grid.
The game focuses on reaction time, subtle visual differences, and adaptive difficulty rather than complex visuals.

---

## How to Run / Play

### Running the Game

-> Executable : Download the build and run the executable file.

## Playable Build

A Windows build is available via GitHub Releases.

- Download the ZIP from the Releases section
- Extract the folder
- Run the executable to play


The game starts immediately on launch. There is no main menu.

---

### How to Play (Detailed)

 - Goal
Identify and click the single tile that is different from the others as quickly as possible.

**Gameplay Flow**

1. Each round shows a 3×3 grid of tiles.
2. One visual rule is active for the round.
3. Exactly one tile breaks that rule.
4. Click the odd tile to complete the round.

**Time Pressure**

* Tiles begin fading out one by one after a short delay.
* You can still click and score when few tiles remain.
* Slower reactions result in lower scores.

If all tiles disappear before a click, the run ends automatically.

**Scoring**

* Score is based on reaction time.
* Faster correct clicks give higher points.
* Clicking a wrong tile applies a score penalty and increases the wrong-click count.

**Rounds**

* After each click (correct or wrong), a new round starts immediately.
* The game continues indefinitely until the run ends.

**Ending a Run**
A run ends in either of these cases:

* The player presses the Stop button.
* All tiles disappear before any click.

Both cases show the same summary screen.

---

## Implemented Game Rules

Each round randomly selects **one** rule. Only one rule is active per round.

1. **Color Rule**

   * All tiles share the same randomly chosen base color.
   * The odd tile is a subtle brightness variation of that same color.
   * Difficulty reduces the visible difference over time.

2. **Rotation Rule**

   * All tiles have the same rotation.
   * The odd tile is rotated slightly.
   * Rotation difference decreases as difficulty increases.

3. **Scale Rule**

   * All tiles share a common base scale.
   * The odd tile is slightly larger or smaller.
   * Scale difference becomes more subtle at higher difficulty.

4. **Shape Rule**

   * Tiles use two simple shapes (e.g., square and circle).
   * The odd tile differs by shape.
   * At higher difficulty, distractors may feel visually closer.

---

## Adaptive Difficulty (Brief Explanation)

The game tracks the player’s recent reaction times using a moving average.

* Faster and more consistent reactions increase difficulty.
* Slower reactions reduce difficulty slightly.

Difficulty affects:

* Tile fade speed (less time to react)
* Subtlety of visual differences in rules

This allows the game to adjust naturally without explicit difficulty levels.

---

## Reset and Replayability

* The game is fully replayable with no fixed end.
* Pressing **Stop** ends the current run and shows performance statistics.
* Restarting resets:

  * Score
  * Round count
  * Difficulty
  * Timers and state

Persistent data across sessions is intentionally not used.

---

## Five Things I Would Improve With More Time

1. Add sound effects and subtle animations for better feedback.
2. Introduce additional rule types (pattern count, texture noise, etc.).
3. Improve visual polish and transitions between rounds.
4. Add accessibility options such as color-blind friendly modes.
5. Expand scoring with optional streak or combo mechanics.

---

## Technical Notes

* Built using Unity 2D.
* Gameplay uses SpriteRenderer and 2D colliders (not UI-based tiles).
* No external assets, backend services, or networking.
* Focused on clean structure, modular rules, and maintainable logic.

