# Production waterfall

How this repo is allowed to move. Status lives on [docs/PROJECT_BOARD.md](../../docs/PROJECT_BOARD.md). This file is the order of work, not a second bible.

Industry shape for a one-person project with AI help: **waterfall per milestone, design freeze inside each system, one legal task.** Not "design the whole game, then code the whole game." Not a backlog AI can pick from.

## Rules

1. A system is two rows: **Design** then **Execute**. Execute is illegal until that system's design packet has an exit test.
2. A later milestone is illegal until the current milestone's exit test is true in a running scene.
3. One session, one system. The prompt cites the design note path and the exit test. If the note does not answer the question, stop and write the answer into the note. Do not invent it in code.
4. Do not grow `PlayerMovement.cs`. Partials only.
5. After a merge, change the status line on `docs/PROJECT_BOARD.md` only. Do not paste design into the board.
6. Parking-lot notes (canon difficulty, space drives, secrets, mechs, MP) may be read. They may not be extended or coded while a milestone gate is open.

## Design packet (required before any new system is coded)

One page, already-style notes are fine if they already contain these:

- What it is. What it is not.
- Inputs, outputs, data (resources / sheets).
- Hard prereqs (which exit tests must already be true).
- Failure cases.
- Exit test: one sentence a person can verify in the editor.

## M0 — Combat loop in one scene (OPEN. Only legal work.)

Prereq: none. This is the gate.

Design: already written. Damage packet, plate soak, guns, hands, controls. Do not redesign them.

Execute, in this order:

1. HurtBox collider on `ArmorPiece` in a test scene. Plate soak is almost; scenes are still tbd.
2. A scene whose root is `ActorEntity` (player is still a `PlayerMovement` root). Mount existing movement. Do not add members to `PlayerMovement.cs`.
3. Drop `OperatorInput` + `PawnActions` + the existing gun on that scene. Input map for the 24 actions if the scene cannot fire without it.
4. `StatusComponent` consumes `ApplyStatus` on the packet. Tags exist; the packet crumb is not eaten yet.
5. Dummy already takes damage through armor. Confirm the new scene can shoot it and be shot, or stand in a hazard that uses the same packet.

Exit: in one scene, move, fire, hit a plate, apply a status, die or down the dummy. Debug labels are enough. No HUD, no named roster gun, no second enemy role.

Blocked until this exits: named guns, recoil-as-a-project, AI combat beyond the dummy, melee, mechs, weather art, real UI, audio pass, MP, canon difficulty, space.

## M1 — Feel lock

Prereq: M0 exit.

Design (short, then freeze): dash vs `GravityScale`, flinch read, one named gun as data on the existing `GunKit` (not a new gun class).

Execute: in-game sauce tune, recoil into `SourceMove` only if M0 fire feels wrong without it, one roster gun actor, `project.godot` action map finished.

Exit: the slice gun and the slice move are the ones you would ship a greybox on. Stop tuning when a second encounter would reuse them unchanged.

## M2 — One enemy that fights

Prereq: M0 damage both ways. M1 preferred, not required if the slice gun is tolerable.

Design: soldier only. Freeze `16-ai-behavior.md` + roster law. Bounce-guess stays a stub unless the exit test cannot pass without it. No Valkarie. No morale table.

Execute: soldier already has brain, sense, cover, reflex, fire through `PawnActions`. Wire status consumption from M0. Squad of those soldiers in the slice room.

Exit: three soldiers shoot, take cover, flinch, and die. They use the same kits as the player.

## M3 — One chapter greybox

Prereq: M2 exit.

Design: one chapter from `plot/01-campaign-spine.md` (Ch0 Japan or Ch1 McMurdo). Encounter list only. Which kits, which rooms. No new verbs.

Execute: greybox geometry, existing soldier, existing move, existing gun. Weather volumes only if the chapter needs rain as a mechanic; otherwise skip.

Exit: you can play the chapter from drop to objective with death and retry. Art is blockout.

## M4 — Slice presentation

Prereq: M3 is fun enough to keep. If it is not, return to M1, do not polish.

Design: HUD list (health, ammo, stance). What stays debug.

Execute: real single-player HUD, damage numbers / limb readout, impact audio, impact VFX. Menus only as start / die / retry.

Exit: a stranger can launch the greybox chapter and understand they got shot.

## Parked (design may already exist; execute is illegal)

Do not add pages to these until M3 exits, except to fix a contradiction that would poison M0–M3.

| System | Design | Code | Unblocks after |
|---|---|---|---|
| Melee, throw, belt | `12`, `28-combat-belt` | not in the slice | M2, and only if the chapter needs a melee beat |
| Perks | `09` | hooks exist as law | M2 |
| Named gun roster | `13` | one gun in M1; the rest later | M1 |
| Weather art | `18`, code almost | particles / volumes | M3 if a chapter asks |
| Vision profiles | `25` | drop-in exists | M2 |
| Mechs / walkers | `07` | no pawn | its own milestone after M4 |
| Canon / ultra difficulty | `29` | none | M2 soldier is boringly reliable |
| Multiplayer | `30`, mp/ | not started | M4. Same pawn, then net. No new combat rules. |
| Space fighters, drives, 4D | `plot/w-axis-and-fractal-drive.md` | none | its own mode after MP pawn exists |
| Secrets, Dev, hive ending | `27`, memory | none | after a campaign chapter exists |
| AI mesh blockout | none | none | allowed as offline art anytime; does not unblock code |

## What "done" means for AI sessions

The session ends when the exit sentence is true, or when a design question blocked it and the note was updated. It does not end by opening the next system "while we're here."
