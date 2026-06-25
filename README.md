# Unipin Slot Game - Requirements and Implementation

## 1. Project Overview

This project is a 2D slot machine game developed in Unity.

The game contains three vertically scrolling reels. The player pulls a lever to begin a spin. Each reel receives a predetermined random result, spins for a short period, slows down smoothly, and stops with the selected symbol aligned to the centre result position.

The player starts with a fixed coin balance. Coins are deducted when a spin begins, and matching symbols award a payout.

---

## 2. Core Gameplay Requirements

The implemented game includes the following features:

- Three independent slot reels
- Reusable reel movement system
- Predetermined random result generation
- Smooth reel spinning and slowdown
- Sequential reel stopping
- Exact symbol alignment at the centre result position
- Win and loss detection
- Lever-based player input
- Lever up and lever down visual states
- Coin balance system
- Fixed spin cost
- Normal win payout
- Special 7-7-7 jackpot payout
- Prevention of multiple spins at the same time
- Prevention of spinning without enough coins
- WebGL build support

---

## 3. Symbols

The current game uses the following symbols:

- Cherry
- Seven
- Bell
- Bar

Each symbol GameObject contains:

- A `SpriteRenderer`
- A `SlotSymbol` component
- A configured `SymbolType`

The visible sprite and assigned `SymbolType` must match.

Example:

- Cherry sprite → `SymbolType.Cherry`
- Seven sprite → `SymbolType.Seven`
- Bell sprite → `SymbolType.Bell`
- Bar sprite → `SymbolType.Bar`

---

## 4. Reel System

Each reel is controlled by a `ReelController`.

The reel contains a reusable list of symbol GameObjects. Symbols are not repeatedly created or destroyed during gameplay.

During a spin:

1. Symbols move downward.
2. A symbol that passes the bottom limit is moved back to the top.
3. This creates a continuous looping reel.
4. The result is selected before the reel stops.
5. The reel slows down.
6. The selected symbol is aligned exactly with the result position.
7. The reel reports its final symbol to the game manager.

Each reel contains a separate empty GameObject called `ResultPosition`.

The `ResultPosition` must:

- Be placed at the centre winning row
- Use the same parent coordinate space as the reel symbols
- Not contain a `SpriteRenderer`
- Not contain a `SlotSymbol`
- Not be included in the symbol list

Recommended hierarchy:

```text
Reel
└── Symbols
    ├── Symbol_1
    ├── Symbol_2
    ├── Symbol_3
    ├── Symbol_4
    └── ResultPosition
```

---

## 5. Random Result System

The final result for each reel is generated before the reel begins stopping.

The `SlotGameManager` selects one random `SymbolType` for every reel.

Example:

```text
Reel 1 → Bell
Reel 2 → Bell
Reel 3 → Bell
```

The reel animation then visually lands on the selected result.

This keeps the outcome logic separate from the animation logic and makes the game easier to test and maintain.

---

## 6. Win Conditions

The player wins when all three reels stop on the same symbol.

Examples:

```text
Cherry - Cherry - Cherry → Win
Bell - Bell - Bell → Win
Bar - Bar - Bar → Win
Seven - Seven - Seven → Jackpot
Cherry - Bell - Bar → Lose
```

The result is evaluated only after all three reels have stopped.

---

## 7. Coin System

The player starts with:

```text
1000G
```

Each spin costs:

```text
10G
```

The spin cost is deducted immediately when a valid spin begins.

A spin is not allowed when:

- Another spin is already running
- The player has fewer than 10G
- A required game reference is missing

---

## 8. Payout System

### Normal Matching Win

A normal matching result awards:

```text
110G
```

This contains:

- 10G returned bet
- 100G profit

Examples:

```text
Cherry - Cherry - Cherry → 110G
Bell - Bell - Bell → 110G
Bar - Bar - Bar → 110G
```

### Seven Jackpot

A `Seven - Seven - Seven` result awards:

```text
1010G
```

This contains:

- 10G returned bet
- 1000G jackpot profit

### Losing Spin

A losing spin awards:

```text
0G
```

The original 10G spin cost is not returned after a loss.

---

## 9. Lever System

The lever uses two visual GameObjects:

- `LeverUp`
- `LeverDown`

The lever flow is:

```text
LeverUp visible
→ Player clicks the lever
→ LeverUp is disabled
→ LeverDown is enabled
→ Coins are deducted
→ Reels begin spinning
→ All reels stop
→ Result is evaluated
→ LeverDown is disabled
→ LeverUp is enabled again
```

The lever cannot be pulled while a spin is active.

The project uses Unity's New Input System. Mouse input is read through:

```text
UnityEngine.InputSystem
```

The lever uses a `BoxCollider2D` to determine whether the mouse click occurred inside the lever area.

---

## 10. Main Scripts

### `SlotSymbol.cs`

Responsibilities:

- Stores the symbol identity
- Exposes the symbol type through a public getter
- Allows controlled symbol changes through a setter method

### `ReelController.cs`

Responsibilities:

- Arranges reel symbols
- Moves symbols vertically
- Recycles symbols from bottom to top
- Handles reel timing
- Slows the reel
- Aligns the selected symbol
- Reports the final result

### `SlotGameManager.cs`

Responsibilities:

- Validates whether a spin can begin
- Deducts the spin cost
- Generates reel results
- Starts all reels
- Tracks completed reels
- Evaluates win or loss
- Calculates payouts
- Restores lever interaction

### `LeverController.cs`

Responsibilities:

- Detects mouse input
- Checks whether the lever was clicked
- Switches lever visual states
- Requests a spin from the game manager
- Prevents input while spinning

### `CoinManager.cs`

Responsibilities:

- Stores the current coin balance
- Stores the spin cost
- Checks whether the player can afford a spin
- Deducts coins
- Adds payouts
- Updates the coin UI text

---

## 11. Unity Scene Setup

The recommended scene hierarchy is:

```text
Main Camera

SlotGameManager

CoinManager

Reels
├── Reel_1
│   └── Symbols
│       ├── Symbol_1
│       ├── Symbol_2
│       ├── Symbol_3
│       ├── Symbol_4
│       └── ResultPosition
├── Reel_2
│   └── Symbols
│       ├── Symbol_1
│       ├── Symbol_2
│       ├── Symbol_3
│       ├── Symbol_4
│       └── ResultPosition
└── Reel_3
    └── Symbols
        ├── Symbol_1
        ├── Symbol_2
        ├── Symbol_3
        ├── Symbol_4
        └── ResultPosition

Lever
├── LeverUp
└── LeverDown

Canvas
└── CoinText
```

---

## 12. Inspector Setup

### Each Symbol

Assign:

- Correct sprite
- `SlotSymbol` component
- Correct `SymbolType`

### Each Reel

Assign:

- Four symbols to the `Symbols` list
- The empty `ResultPosition`
- Symbol spacing
- Bottom limit
- Spin speed
- Slowdown duration

### Slot Game Manager

Assign:

- All three reels
- Available symbols
- Lever controller
- Coin manager
- First reel spin duration
- Reel stop delay
- Normal win multiplier
- Seven jackpot multiplier

### Lever Controller

Assign:

- `LeverUp`
- `LeverDown`
- `SlotGameManager`
- A correctly sized `BoxCollider2D`

### Coin Manager

Assign:

- Starting coins: `1000`
- Spin cost: `10`
- Coin Text reference

---

## 13. How to Play

1. Open the game.
2. The player begins with `1000G`.
3. Click the lever.
4. `10G` is deducted.
5. The three reels begin spinning.
6. The reels slow down and stop one after another.
7. If all three symbols match, the player receives a payout.
8. If the result is `7-7-7`, the player receives the jackpot payout.
9. If the symbols do not match, no coins are awarded.
10. Pull the lever again to continue playing.

---

## 14. Running the WebGL Build Locally

WebGL builds should not normally be opened by double-clicking the `index.html` file because browsers may block required local files.

Use a local web server.

### Option 1: Python Server

Open a terminal inside the WebGL build folder and run:

```bash
python -m http.server 8000
```

Then open:

```text
http://localhost:8000
```

### Option 2: Visual Studio Code Live Server

1. Open the WebGL build folder in Visual Studio Code.
2. Install the Live Server extension.
3. Right-click `index.html`.
4. Select `Open with Live Server`.

### Option 3: Upload to a Hosting Service

The WebGL build can be uploaded to:

- GitHub Pages
- itch.io
- Unity Play
- Netlify
- Another static web hosting service

---

## 15. Creating the WebGL Build

1. Open the project in Unity.
2. Open `File → Build Profiles`.
3. Select `Web`.
4. Switch the active platform to Web if required.
5. Add the main game scene to the Scene List.
6. Wait until Unity finishes importing and compiling.
7. Make sure the Console contains no red errors.
8. Select `Build`.
9. Choose a folder such as:

```text
Build/WebGL
```

The WebGL build folder should be included in the GitHub repository if required by the assignment.

---

## 16. WebGL Build Contents

A typical WebGL build contains:

```text
Build/WebGL/
├── Build/
├── TemplateData/
└── index.html
```

Do not remove files from this folder after building.

---

## 17. Testing Checklist

Before submission, verify:

- Lever click is detected
- Lever changes from up to down
- Lever cannot be clicked during a spin
- Exactly 10G is deducted per spin
- All three reels spin correctly
- Reels stop one after another
- Symbols stop exactly at the result position
- Console result matches the visible symbols
- Normal matches award 110G
- 7-7-7 awards 1010G
- Losing results award nothing
- Coin UI updates correctly
- Player cannot spin below 10G
- No Console errors appear
- WebGL build starts correctly
- WebGL mouse input works
- The game remains correctly aligned in the browser

---

## 18. Current Gameplay Rules Summary

```text
Starting Balance: 1000G
Spin Cost: 10G

Normal Match:
Payout: 110G

7-7-7 Jackpot:
Payout: 1010G

Loss:
Payout: 0G
```

---

## 19. Future Improvements

Possible future features include:

- Adjustable bet amounts
- Payout table UI
- Sound effects
- Reel blur
- Win animations
- Jackpot particles
- High score saving
- Mobile touch support
- Restart option after running out of coins
- Additional accessibility settings
