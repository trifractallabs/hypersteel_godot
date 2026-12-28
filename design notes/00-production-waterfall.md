# Production waterfall

How this repo is allowed to move. Status lives on [docs/PROJECT_BOARD.md](../../docs/PROJECT_BOARD.md). This file is the order of work, not a second bible.

The full split of every subsystem is [00-system-catalog.md](00-system-catalog.md). This file is only the order.

One session, one subsystem. Design that subsystem, freeze it, then execute it. Do not design audio while modeling guns. Do not design the HUD while writing AI.

## Rules

1. Every subsystem is two rows: **Design** then **Execute**. Execute is illegal until that subsystem's design packet has an exit test.
2. Gameplay subsystems have hard prerequisites. You do not code the next one until the current one's exit test is true in a running scene.
3. Art and UI are separate tracks. They do not block each other. They do not block greybox gameplay. They may not invent gameplay.
4. Single player, arcade, and PMC share the gameplay pawn. A mode packet may add rules. It may not fork damage, guns, movement, items, or AI.
5. The prompt cites one design note and one exit test. If the note does not answer the question, stop and write the answer into the note.
6. Do not grow `PlayerMovement.cs`. Partials only.
7. After a merge, change the status line on `docs/PROJECT_BOARD.md` only.

## Design packet

One subsystem, one page:

- What it is. What it is not.
- Which other subsystem it reads. It does not own that data.
- Inputs, outputs, data.
- Failure cases.
- Exit test: one sentence a person can verify.

## Tracks

| Track | Subsystems | Session rule |
|---|---|---|
| Gameplay | damage, movement, weapons, interaction, throw, items, AI | Waterfall. One at a time. Order below. |
| UI | HUD, world, in-game menus, front end, mode screens | One surface at a time. Reads gameplay. Does not define it. |
| Modeling | guns, entities, buildings, world, misc | One subject at a time. Blockout is legal before any of these. |
| Textures | same five subjects | After that subject's model exists, or on a named proxy. Texel ladder stays. |
| Audio | guns, foley, impacts, ambience, UI | One bank at a time. Needs the gameplay event, not the final art. |
| Modes | single player, arcade, PMC | Rules only, on the shared pawn. |

## Gameplay (the waterfall)

Shared by single player and both multiplayer modes. Code order is fixed.

### G0 — Damage, and the scene that can take it (OPEN)

Design: already written. Do not redesign the packet, plates, or hands.

Execute:

1. HurtBox on `ArmorPiece` in a test scene.
2. Scene root is `ActorEntity`. Mount existing movement. No new members on `PlayerMovement.cs`.
3. `OperatorInput` + `PawnActions` + the existing gun on that scene.
4. `StatusComponent` consumes `ApplyStatus`.
5. Shoot the dummy. Get shot, or stand in a hazard that uses the same packet.

Exit: move, fire, hit a plate, apply a status, down the dummy. Debug labels only.

### G1 — Movement feel

Prereq: G0.

Design: dash vs `GravityScale`, what "tuned" means, then freeze.

Execute: sauce pass on the G0 scene. Stop when a second room would reuse it unchanged.

### G2 — Weapons: reload, pickup, one real gun

Prereq: G0 fire works. G1 preferred.

Design: reload, mag, world pickup. One named gun as data on `GunKit`, not a new class. `13-guns.md`.

Execute: those verbs on the G0 pawn. Recoil into `SourceMove` only if fire feels wrong without it.

Exit: pick up the gun, reload, fire, drop or swap. Same pawn the dummy uses.

### G3 — Interaction

Prereq: G2, because E is already the interact button and must not mean two things.

Design: what E can hit (door, button, downed body, terminal). What it cannot (throw, melee).

Exit: one of each legal target works. Illegal targets do nothing.

### G4 — Throw

Prereq: G0 pawn exists. Mass and lift already on `EntityStats`.

Design: `12` throw law only. Object mass ≤ half the lift left after the hold. Covers physics props and entities light enough to hold. Not melee.

Exit: pick up a prop, throw it, it hits and deals a packet. One body at the lift cap cannot be thrown.

### G5 — Items

Prereq: G2 ammo exists, G3 if items are world pickups.

Design: belt, bag, ammo, one healing item. `28-combat-belt`, `11-loadout-cards`. No shop.

Exit: carry, use, and drop that item. It does not create a parallel inventory.

### G6 — AI, soldier only

Prereq: G0 damage both ways. G2 if they reload.

Design: freeze `16-ai-behavior.md` and the roster law. Bounce-guess stays a stub unless the exit test cannot pass without it. No Valkarie. No morale table.

Exit: three soldiers shoot, take cover, flinch, and die, on the same kits as the player.

### G7 — One single-player chapter

Prereq: G6.

Design: one chapter from `plot/01-campaign-spine.md`. Encounter list. Which subsystems it uses. No new verbs.

Exit: drop to objective, with death and retry. Art is blockout.

Anything not in G0–G7 (melee as a combo system, mechs, canon difficulty, vision-as-a-feature, secrets, space) is a later gameplay subsystem. It gets its own design packet when the prereq above it has exited. It is not designed "while we're here."

## UI

Each surface is its own design packet. Execute only after the gameplay data it reads exists.

| Surface | Reads | Does not include |
|---|---|---|
| HUD | health, ammo, stance, heat | menus, world markers |
| World | interact prompt, objective, damage numbers in the world | the HUD plate |
| In-game menus | pause, inventory, loadout | main menu, server browser |
| Front end | title, start, settings | gameplay |
| Mode screens | arcade score / round; PMC stash / economy | each other |

HUD execute waits on G0. Inventory execute waits on G5. Server browser is front end plus net, not a HUD task.

## Modeling

One subject per session. Greybox stays until that subject's packet exits. Subjects do not share a file just to "get ahead."

| Subject | Holds | Waits on |
|---|---|---|
| Guns | the gun that G2 shipped, then the rest of the roster | G2 sheet for the first gun |
| Entities | player, soldier, then bosses and creatures | the pawn those bodies attach to |
| Buildings | interiors and shells for the G7 chapter, then more | the chapter encounter list |
| World | terrain, megastructure, sky for that chapter | the same list |
| Misc | props, debris, pickups | G4 / G5 if they are held or used |

## Textures

Same five subjects. Not part of the modeling session. Paint.NET (or equivalent) unwrap-slap. Texel ladder stays: ~1024 px/m guns and faces, 512 world hero, 256/128 distant mega.

A texture packet names the model it wraps. It does not change silhouette, function, or texel class.

## Audio

Not part of textures or modeling. One bank per session. The event has to exist in gameplay. The final mesh does not.

| Bank | Fires on |
|---|---|
| Guns | fire, reload, dry, pickup from G2 |
| Foley | step, slide, land, vault from movement |
| Impacts | packet hit, plate, flesh, AP null from G0 |
| Ambience | chapter / weather bed. Not a gun sound. |
| UI | focus, confirm, deny. Not gameplay foley. |

## Modes

Three consumers. One pawn.

| Mode | Adds | Must not add |
|---|---|---|
| Single player | chapter spine, G7 | a second damage or gun system |
| Arcade | `mp/docs_arcade/` round rules | new combat verbs |
| PMC | `mp/docs_pmc/` economy, persistence, shells | a different gun or health model |

Shared under both MP modes, designed once: the G0–G6 pawn, cosmetics (`10`), and net (`30` — listen server, browser, GameMode resource). Net is its own gameplay subsystem. It starts after G6, because there is nothing to replicate before a soldier and a gun exist. Arcade and PMC rule packets may be designed earlier. They may not be coded earlier.

Space fighters are not a third MP mode. They are a later mode with their own pawn. `plot/w-axis-and-fractal-drive.md` stays a parking note until that packet is opened on purpose.

## What "done" means

The session ends when that subsystem's exit sentence is true, or when a missing design answer was written into its note. It does not end by opening the next subsystem.
