# System catalog

Complete split of [00-production-waterfall.md](00-production-waterfall.md). One deepest bullet is one design-then-execute session. Named guns, perks, and enemy roles are data rows inside their parent, not new systems.

Code names are what is already under `Scripts/`. Design names are the note that owns them. Do not invent a sibling of these.

## Gameplay

Order is still G0 then outward. Later leaves stay uncoded until their parent exits.

### Entity

The pawn everything else hangs on. `Scripts/Entity/`, `docs/entity-systems.md`, `docs/actor-scene.md`.

- Compose
  - `ActorEntity` + `IDamageable`
  - `KitSheet` / `KitComposer` flags (`hasHealth`, `hasStatus`, `hasFeelings`, `hasMorale`, `hasJumpKit`, `hasPack`)
  - Scene root is the actor, not `PlayerMovement`
- Stats
  - `EntityStats`: Mass, LiftKg, Strength, Agility, Speed
  - Throw law: thrown mass is at most half the lift left after the hold
  - Species stamps: Human, Cat, Machine. Combat sheet stays the stats, not a class
- Verbs vs keys
  - `PawnActions` is the verb list. AI calls this
  - `OperatorInput` is keys only. Never read from AI
  - Control map: `24-player-controls.md`
- Vision
  - `VisionProfile`: Normal, Expanded, Halo360. Projections under those. Cone clamp per mode. `25-vision-profiles.md`
- Pawn sheets (data, not classes)
  - Ryko
  - Soldier
  - Special forces
  - Valkarie
  - Enduring

### Movement

`PlayerMovement` partials, `SourceMove`, `HypersteelPhysSauce`, `JumpKit`, states. Do not add members to `PlayerMovement.cs`.

- Integrator
  - Source ground accelerate
  - Source air accelerate
  - Phys sauce resource
  - `GravityScale` / skip Source during dash lock
- Camera
  - Look
  - Wallrun lean
  - Shake presets (`ScreenShake`)
- Stance
  - Stand
  - Crouch under 4 m/s
  - Slide at or above 4 m/s. Timer always drains. Downhill adds, uphill brakes
  - Prone (mapped, not wired)
- Ground states
  - Idle, walk, sprint
- Air
  - Air state
  - Vault
- Traversal boxes (kits, not FSM math)
  - Jump
  - Dash (`JumpKit` pulse)
  - Leap (4 m ballistic, gap notify, nav link)
  - Slam
  - Wallrun. Legal tilt 75 to 105 degrees. Hip and front cast. Kick-off keeps along-wall speed
  - Vertical wallrun
  - Ladder
  - Flight / hover. Valkarie sheet and the hover pack. Not a new motor
- Navigation for the same boxes
  - Slide nav at or above 40 degrees
  - Wall regions
  - Leap links
  - Runtime follow
- Body hits
  - `CollisionDamage` / `CollisionImpact`. Falls, slams, shoulder. Not a second health bar

### Damage

Locked in `docs/damage-system.md`. One Resolve. No per-character forks.

- Packet
  - Source: Projectile, Fist, Blade, Beam, Splash, Contact, Environment
  - Kinetic flags: Piercing, Blunt, Fragmenting, Hypervelocity, Cutting
  - Channels: Thermal, Pyrophoric, Hot, Incendiary, Lightning/Ion, Plasma, Laser, Cutting, Toxic, Acid
  - Specials: shrapnel, stick, chain. Children do not recurse
- Armor
  - AP ladder: Null, Bounce, Damage, Overpen, Cavitation
  - Levels 0 through 3, then 5 through 12. Level 4 is not a named rung
  - Plate attributes: MultiLayerComposite, SolidMetal, PlasmaShield, Mirror, ShearThickPadded, NanotubeFiber, CeramicPlate, Flesh, FleshBone, FleshBorged, MetalFoamPadded
  - Weakening: Acid, ThermalEmbrittlement, Shattered, Sliced, Charged
  - Hot / cold context on the plate
  - Layer walk: shield, then plate, then inherent, then occupant
  - Second copy of an attribute is half
- Body
  - Bone map / segments
  - `HurtBox` knows segment, bone, plate
  - `HealthComponent` numbers only
  - Bands and `Died`
  - Crit sockets: Brain, Eye, LegActuator, Fuel, Battery/Core, Coolant, WeaponHand
- Status (`StatusComponent`)
  - Tags: Sanded, Hot, Cold, Frozen, Wet, Oiled, ExplosiveCoated, Bleeding, LeakingFuel, LeakingCoolant, LeakingPower, Stunned, Paralyzed, Zapped, Blinded, Deafened, Ragdolled, Liquefied, Stimmed, Tranqued, Amped, Enraged
  - DoT clocks. Hot speeds them
  - Wet/Frozen capacitor. Not Charged
  - Ignition, cook-off
  - `ApplyStatus` on the packet must be eaten here
- Feelings
  - Flinch from the damage result
  - Not morale. Not health
- Cover
  - `CoverReduction` is a sheet crumb on the packet path, not an AI system

### Guns

Right hand. `Scripts/Weapons/`, `13-guns.md`, `23-gun-attachments.md`.

- Use
  - Fire (LMB)
  - Alt fire (RMB). Second mode on the same sheet, not a second gun
  - ADS (MMB, hold or toggle). Optic, not a stance
  - Reload
  - Sling
  - Inspect
  - Configure / attachments
  - Slot swap
  - Dry fire
  - Heat-as-magazine vs rounds-as-magazine
- Shot
  - `Gun` + `GunKit` handling vs Strength
  - Attachments: mag, stock, muzzle, sight. Catalog per ammo family
  - `ProjectileDef` / `ProjectileActor` / `ProjectileMove` / `ProjectileCombo`
  - Hitscan vs actor
  - Recoil into `SourceMove`
  - Smart lock (cone, time, wall-track). A gun flag, not a new weapon class
- Ammo
  - Families live in `17-items-ammo.md`
  - World pickup and reserve. Not the belt
- Roster sheets (data, after the use-loop exits)
  - MP board: Arc rifle, Tri-gun, Kar8-GL4V, Volcano, ISL-92c, Heavy plasma repeater, Smart multi-missile SMG, EL-44 Bipolar, DP180, 40mm Big Iron
  - Campaign only: miniature railgun, plasma charge cannon, shockwave rocket, heavy laser cutter, smart rifle (six-lock), micro-missile battle rifle

### Melee

Left hand. `12-melee.md`. Same packets as guns.

- Fist mode
  - Grab. Mass at or under Strength lifts. Mass at or over 2x you grips and does not lift
  - Set down
  - Throw the held object
  - Punch when empty and in range
  - Launch back off a gripped surface
  - Grip break: struggle, jets, grenade, ability. 4x grip does not break on struggle alone
  - Held actor is a shield until the grip dies
- Weapon mode (toggle). Interact becomes that tool's special, never "pick up"
  - Anime sword: cut, swirl parry
  - Explosive sledge: windup, floor shockwave
  - Buckler: plate on the arm, ram, short parry
  - Chainsword: volume tick, no parry
  - Elemental dagger: stick, explosive / lightning / gas, recall
  - Monowire: taut vs slack
  - Arm blade: replaces the left arm
  - Axe
  - Returning spear: thrust or throw, siphon of damage landed
- Named grab flags (sheets, not code forks)
  - Enduring, Valkarie jets, Arsonist cook-off, Sniper, Redline, Redline's bike

### Interaction

E is context. `24-player-controls.md`. One session per target type.

- Door
- Button / switch
- Terminal
- Downed body
- Melee-weapon special (charge, recall, detonate, swirl). This is the melee system calling interact, not a second E
- What E is not: throw, gun pickup, pack ability

### Throw and carried physics

Uses stats plus fist mode. Not melee weapons.

- Prop lift
- Prop throw, impact packet, ragdoll if the target's threshold fails
- Entity lift (under the lift cap)
- Entity too heavy: grip only
- Drop on death / interrupt

### Items

`17-items-ammo.md`, `28-combat-belt.md`. One inventory. Belt is a view of it.

- Pouch (Tab)
- Belt: 4 slots, `has_belt_clip` only
- Grenade (Q)
- Healing item
- Ammo pickup / reserve
- Quick tools that start on the belt: C4 trigger, missile targeter, flares
- Use, drop, move between pouch and belt
- Death drop. Same rule for belt and pouch. Mode packets say what you keep

### Abilities

`08-player-ability-board.md`. Four sockets: pawn sheet, perks, one hip, one pack. Campaign Ryko does not browse this menu.

- Hip (one)
  - Jumpkit
  - Battery / fuel
  - Thermal regulation
- Pack (one). Each is its own session, in the ship order already in `08`
  - Supply
  - Micro-missile
  - Plasma shield bubble (feed / charge / pop uses the normal packet)
  - Sensor
  - Grapple (hook, reel, zipline). Calls `IMoveMotor`. Not SourceMove math
  - Hover / jump pack
  - Cloak plus drone
  - Hollo decoys
  - Stim
  - Teleport (MP only, no walls)
  - Phase anchor
  - Juggernaut plates
  - Autofense turret
  - Portable bomb
  - Engineer (welder, turrets, mines, shield generator)
  - Utility drone
  - Radio control (open sky only): strafe, laser strafe, rearm, cruise missile, orbital lightning, orbital rail, squad, jam
- Conflicts
  - The illegal pairs in `08` are sheet denies, not Resolve
- Perks
  - Property multipliers
  - Hooks on Damaged / Died / Band / TryPulse. One Died hook
  - MP menu: one Fit, one Habit
  - Rows live in `09-entity-perks.md`. A new perk is a row, not a system

### AI

`Scripts/Entity/NpcAI/`, `16-ai-behavior.md`, `22-ai-primitives.md`. Same kits as the player.

- Brain clocks
  - Sense
  - Reflex (after fire)
  - Macro
  - Macro-micro
  - Micro-strat
  - Execution
- Sense pieces
  - Vision cone plus `VisionProfile`
  - Last known
  - Hearing
  - Aim: lead, hitscan track
- Verbs
  - MoveAndAttack, BackUp, GetOutOfView, Hold, Enclose, GoLook, ShootWorld, PulseKit
- Soldier loop (first real enemy)
  - Shoot through `PawnActions`
  - Flinch on `Damaged`
  - Die
  - Cover / hold band
  - Reload
- Team
  - Comms
  - Morale: Encourage, Terrified. Not a health tag
  - Enraged tag is applied by the brain, not by Health
- Role sheets (same pawn, different kit). Order after soldier: scout, squad leader, then the gun skins
  - Soldier, Scout, Squad leader, Sniper, Demonan, Officer, Combat medic, Tech, Engineer, Plasma gunner, Voltergheist, Lasgunner, Rocketeer, Pyro
  - Dog turret (child)
  - Drone (unfeeling)
  - Cargo drone (unique, not the turret base)
  - Stubs, no sheets yet: Exterminator, Crusher-as-AI, Surge
- Species stamp on a role, not a class: Meat, Robot, Cat medic
- Pocket verbs (0 to 2, already in `16`): shoulder check, drop and roll, buddy tag, stash and pull, panic spray, fake death, call the dog, hot swap
- Bosses are sheets on a role, later, one at a time: Valkarie, Enduring, Redline, Arsonist, General, campaign Sniper

### Weather, as gameplay

`Scripts/WeatherManager/`, `18-weather-ambiance.md`. Not the art pass.

- Planet row plus local volume writes existing Status
- Baked wind map, runtime lookup
- Live raycast, opt-in
- Gameplay effects vs screen effects vs audio bed (the bed is the audio track)

### Mechs

`07-mech-from-old-dump.md`. No pawn yet. Its own milestone after a soldier can shoot.

- Chassis
- Cores
- Mounts
- Pods
- Pilot socket / no-cockpit

### Campaign structure

Not a combat system. `plot/01-campaign-spine.md`.

- Chapter encounter list (one chapter per session)
- Objective
- Death and retry
- Save
- Canon difficulty is `29-canon-difficulty.md`. A modifier packet on top of AI and healing, not a second game. Illegal until the soldier loop is boringly reliable

### Net

`30-mp-p2p-browser.md`. After a gun and a soldier exist.

- Listen server
- Discovery (Steam first, Tailscale or UDP as fallback)
- Browser: name, mode, players, time, score
- GameMode resource: spawn, teams, score, population
- Host scripting, bans, map filter
- Replication of the shared pawn. No new combat rules

## UI

Each surface reads gameplay. It does not define it.

### HUD

- Health / down
- Plate and segment
- Ammo or heat
- Stance
- Hip bar and pack charges
- Status icons
- Hit marker
- Objective text

### World

- Interact prompt
- Damage numbers
- Objective marker
- Smart-lock marks
- Paint target (T)
- Ping
- Downed-head upload tell (PMC)

### In-game menus

- Pause
- Inventory pouch
- Belt
- Inspect
- Attachment configure
- Loadout (hip, pack, fit, habit)
- Emote wheel
- Call-in wheel (Z). Radio pack only
- Chat

### Front end

- Title
- Settings / rebind (`24`)
- Chapter select
- Server browser (net, not HUD)

### Mode screens

- Arcade: round, score, respawn
- PMC: stash, extract, shell count, head-upload progress

## Modeling

One subject per session. Greybox until that subject exits. Texel class is chosen here and not renegotiated in textures.

### Guns

- Receiver
- Magazine / heat shroud
- Sight, muzzle, stock
- Held pose, left and right
- Projectile / beam mesh
- One roster gun per session after the first

### Entities

- Body
- Armor plates as separate meshes
- Hands
- Head / face / visor
- Species delta: cat (ears, tail, legs), machine shell, human
- Soldier first, then one boss, then drones and the cargo drone, then creatures (`26-silly-creatures.md`)

### Buildings

- Shell
- Interior rooms
- Doors and switches (the interact targets)
- Megastructure span
- One chapter's set, then the next chapter

### World

- Terrain
- Sky
- Tree-coral / plague mass where a chapter needs it
- Cover props that are geometry, not entities

### Misc

- Physics props (throw set)
- Pickups: ammo, health, belt tools
- Grenades
- Debris / gibs
- Terminals

## Textures

Same five subjects as modeling. A different session. Paint.NET unwrap-slap.

- Guns and faces: about 1024 px/m
- World hero: 512
- Distant mega: 256 / 128
- Plate materials match the damage attributes (ceramic, metal, composite, flesh, mirror). The texture does not invent a new armor level

## Audio

One bank per session. Needs the gameplay event, not the finished mesh.

### Guns

- Fire, alt, dry, reload, pickup, sling, overheat
- One bank shared by a caliber, not one bank per gun name, until a gun's sheet says it is unique

### Foley

- Step, slide, land, vault, ladder, wallrun, jumpkit pulse, grab, throw

### Impacts

- Flesh, plate, null/bounce, overpen, explosion, thermal, ion
- Material, not enemy name

### Ambience

- Chapter bed
- Weather bed (`WeatherAudioBed`)
- Interior vs sees-sky. Void-above is not sky

### UI

- Focus, confirm, deny, open, close
- Hit marker tick
- PMC head-upload tone

## Modes

Rules on the shared pawn. `mp/general/` is shared. Mode folders only add the rows below.

### Single player

- Chapter list from the campaign spine
- Full limb damage on Ryko
- Material repair. No passive regen on the canon packet
- No arcade HP flatten

### Arcade

`mp/docs_arcade/01-arcade-rules.md`.

- Flat player HP plus plates. Minimal limb cripple on players
- AI keeps full zones
- Full standard unlocks. No gear fear
- No grey-market / bullshit genemods
- Fast respawn. Head-swap is low stakes

### PMC

`mp/docs_pmc/01-pmc-rules-and-economy.md`.

- Full zones and trauma on players too
- Finite shells, extract, loot haul
- Gene data uploads; the body does not
- Head upload, interrupt, permadeath
- All genemod tiers
- Free contractor guns vs paid / looted guns (the split already in that note)

### Shared by both MP modes

- Shells, skin, repair, heads (`mp/general/`)
- Cosmetics (`10`)
- Genemod definitions (`32`). Arcade and PMC only differ by which tiers are legal
- The net subsystem above

### Not a mode yet

- Space fighters. Own pawn, own packet, after this catalog's ground pawn exists. `plot/w-axis-and-fractal-drive.md`
- Secrets and the Dev ending. `27-confusing-secrets.md`. After a chapter exists
