# What we actually have to build

This is the build list, not a dictionary. Check a box when the thing works in a running scene. A design note does not count. If the design for that box is still fuzzy, write the one-page note first, then build only that box.

Gameplay goes in order. The first unchecked gameplay box is the only gameplay work that is legal. UI, models, textures, and audio are separate jobs. You can do one of those without pretending you are also doing AI. Arcade and PMC do not get a second copy of damage, guns, or movement. They add rules on the same pawn.

A named gun, a perk, or an enemy role is a row of data once the system under it works. Do not start a new C# type for each of them.

## Gameplay

### The pawn

Right now the player is still a movement script with stuff bolted on. Everything else (getting shot, picking up a gun, an AI calling the same verbs) needs a body that owns those parts.

Design is already in `docs/entity-systems.md` and `docs/actor-scene.md`.

- [x] `ActorEntity` can take a damage packet
- [x] `KitSheet` / `KitComposer` turns flags into the parts a pawn actually has (health, status, feelings, morale, jump kit, pack)
- [x] Stats exist: mass, lift, strength, agility, speed
- [x] Throw rule is written: you can only throw something that weighs at most half the lift you have left after holding it
- [x] `PawnActions` is the verb list. AI is supposed to call this, never the keyboard
- [x] `OperatorInput` is the keyboard and mouse side of those verbs
- [x] Vision profiles exist: normal cone, expanded, full halo, with the angle clamps from `25-vision-profiles.md`
- [ ] Put the player in a scene whose root is that actor, and mount the movement we already have. Do not add fields to `PlayerMovement.cs` to make this fit
- [ ] Species sheets are data, not classes: human, cat, machine. The combat numbers stay strength / lift / agility / speed
- [ ] Pawn sheets for Ryko, soldier, special forces, Valkarie, Enduring. Empty hooks do not count as done

### Movement

This is the part that is closest to finished. The job left is making the existing boxes feel right on the actor scene, not inventing a new mover.

- [x] Source-style ground and air accelerate
- [x] Phys sauce resource
- [x] Idle, walk, sprint, crouch, slide, air, vault, ladder, wallrun, vertical wallrun as impulses
- [x] Slide: timer always drains, downhill speeds you up, uphill brakes
- [x] Slide nav for slopes at or above 40 degrees, so AI can see the same patches
- [ ] Jump kit fully mounted on the player, including the wallrun flag
- [ ] Wallrun box finished: hip and front cast, kick-off keeps your speed along the wall, camera leans in. Legal walls are 75 to 105 degrees off the floor
- [ ] Dash does not fight gravity. `PlayerMovement` still ignores `GravityScale` and does not skip Source while a dash has the body locked
- [ ] Leap: 4 m ballistic hop, player auto-leaps a gap, AI pulses leap before dash, nav link gets written
- [ ] Prone. It is on the control sheet (Alt) and it is not wired
- [ ] In-game tune, then stop. If a second room would reuse the same numbers, you are done
- [ ] Flight is a jump-kit flag for Valkarie and for the hover pack. It is not a new motor and it is not a hover in place

Camera shake, look, and wallrun lean already exist as their own scripts. Leave them alone unless a box above is broken without them.

### Damage

One packet, one armor ladder, one function that resolves a hit. Characters do not get their own version of getting shot. The design is locked in `docs/damage-system.md`. What is missing is the scene and the last wiring.

- [x] Packet: who hit you, AP, kinetic flags, extra channels, specials like shrapnel
- [x] Channels: thermal, fire, ion, plasma, laser, cutting, toxic, acid
- [x] AP ladder: null, bounce, damage, overpen, cavitation
- [x] Armor levels and plate materials (composite, metal, plasma shield, mirror, ceramic, flesh, and the rest of that table)
- [x] Bone map and limb health
- [x] Dummy pawn takes a hit through armor
- [ ] Hurtbox on an armor piece in a real scene, so a shot knows which bone and which plate it touched
- [ ] Plate soak finishes. The code is close. It is not done until a shot in that scene is stopped by the plate or goes through it the way the ladder says
- [ ] Status component actually applies the status that rode in on the packet. The tag list exists. The packet crumb is still dropped on the floor
- [ ] DoT clocks and heat ignition
- [ ] Wet or frozen bodies store a lightning hit and dump it a moment later. That is not the Charged plate state. Do not merge them
- [ ] Feelings: flinch from the damage result. Feelings are not morale and they are not health
- [ ] Crit sockets do something visible: brain, eye, leg, fuel, battery, coolant, weapon hand
- [ ] Cover only reduces the packet. It is not an AI behavior

### Guns

The right hand. Fire, the other fire mode, aim, reload, and put it away. Alt fire is a second row on the same gun, not a second gun. A lot of this code exists and is not on the player.

- [x] Projectile definition, actor, and movement
- [x] Gun, sights, attachment slots, handling scaled by strength
- [x] Test rifle can fire, reload, and alt in isolation
- [ ] Those scripts are on the actor scene, using `OperatorInput` and `PawnActions`
- [ ] Input map in `project.godot` has the real action names from `24-player-controls.md`
- [ ] Reload from empty, dry fire, sling, inspect, and the attachment screen
- [ ] ADS is the optic (middle mouse, hold or toggle). Right mouse is alt fire. Do not "fix" that
- [ ] Recoil pushes `SourceMove`. Only build this if the test rifle feels dead without it
- [ ] Heat-as-magazine guns and round-as-magazine guns both go through the same gun. Heat is not a second weapon class
- [ ] Smart lock is a flag on the gun sheet (cone, time, track past a corner). Not a new class
- [ ] Ammo families from `17-items-ammo.md`: reserve, pickup, and the gun reading that reserve
- [ ] One real roster gun as data on `GunKit`, after the test rifle loop works on the actor

Then the rest of the roster, one sheet at a time, no new classes:

- [ ] Arc rifle
- [ ] Tri-gun
- [ ] Kar8-GL4V
- [ ] Volcano
- [ ] ISL-92c
- [ ] Heavy plasma repeater
- [ ] Smart multi-missile SMG
- [ ] EL-44 Bipolar
- [ ] DP180
- [ ] 40mm Big Iron
- [ ] Campaign only, not in the MP shop: miniature railgun, plasma charge cannon, shockwave rocket, heavy laser cutter, six-lock smart rifle, micro-missile battle rifle

### Melee

The left hand. A toggle. Fist mode grabs and throws. Weapon mode swings, and interact becomes that tool's trick instead of "pick up." Same damage packet as guns. Design is `12-melee.md`. None of this is built.

- [ ] Fist grab. Light enough means you carry it. Twice your mass, or the level itself, means you only grip it and it drags you
- [ ] Set the carried thing down
- [ ] Throw it. The impact is a packet. A weak body ragdolls if the hit is past its threshold
- [ ] Punch when your hands are empty and someone is in range
- [ ] Kick off a surface you are gripping
- [ ] Break a grip by struggling, jets, a grenade, or an ability. If they are four times stronger, struggling alone does nothing
- [ ] Someone you are holding still takes damage. They are a shield until the grip dies
- [ ] Weapon-mode toggle. While a tool is out, interact is never "pick up"
- [ ] Anime sword: tap cut, hold swirl that parries
- [ ] Explosive sledge: windup, shockwave if you hit the floor
- [ ] Buckler: extra plate on that arm, ram, a short parry after
- [ ] Chainsword: it ticks while the teeth are in someone. It does not parry
- [ ] Dagger: stick it, explosive or lightning or gas, recall it
- [ ] Monowire: tight line hits harder than a slack whip
- [ ] Arm blade: that arm is the sword. Grab on that side is worse or gone
- [ ] Axe
- [ ] Spear: throw or thrust, it comes back, you heal a cut of the damage you just landed
- [ ] Named break flags, as sheet data, not special code: Enduring can grab you, Valkarie jets out, Arsonist cooks you off, Redline's bike does not yeet unless it is already wrecked

### Interaction

E does the thing in front of you. It is already the name of the button. It must not also mean throw, or reload, or the backpack.

- [ ] Door
- [ ] Button or switch
- [ ] Terminal
- [ ] A downed body
- [ ] Melee tools get to borrow E for charge, recall, detonate, or swirl. That borrow lives in melee, not as a second interact system

### Throw

This is fist-mode grab plus the lift rule, used on props and on people. It is not the sledge and it is not the grenade button.

- [ ] Pick up a prop under the lift cap
- [ ] Throw it so the impact deals a packet
- [ ] Pick up a body under the cap
- [ ] A body over the cap only grips
- [ ] Drop whatever you are holding if you die or get interrupted

### Items

One bag. The belt is four quick slots into that same bag, not a second inventory. `28-combat-belt.md`.

- [ ] Pouch on Tab
- [ ] Belt, hard cap 4, only items flagged `has_belt_clip`
- [ ] Move a thing between pouch and belt
- [ ] Grenade on Q
- [ ] One healing item
- [ ] Ammo pickup filling the reserve the gun already reads
- [ ] Quick tools that start on the belt: C4 trigger, missile targeter, flares
- [ ] Drop on death follows whatever the mode says you keep. Single player, arcade, and PMC do not each invent a drop system

### Abilities

An operator gets one hip and one pack. The hip is how you move extra. The pack is the readable toy. Campaign Ryko does not open this menu. She has a jump kit baked on. Design is `08-player-ability-board.md`. Build them in the order that file already gives, after a dummy can be shot through a plate.

Hip, exactly one:

- [ ] Jump kit (the one we have)
- [ ] Battery hip. Same bar, tagged fuel. It feeds packs and energy guns. It is not a mana pool
- [ ] Thermal hip. It dumps heat and reads the status heat we already have. No second thermometer

Packs, exactly one, each its own session:

- [ ] Supply. Boring on purpose, proves a pack can exist
- [ ] Micro-missile
- [ ] Plasma bubble. Plasma feeds it, lightning can charge or pop it, lasers pass, weak bullets die. All of that is the normal packet hitting a shield plate
- [ ] Sensor. Outlines and faster lock. No damage
- [ ] Grapple. Hook, reel, zipline. The pack calls the move motor. Do not put rope math inside `SourceMove`
- [ ] Hover pack. Adds flight by flagging the jump kit
- [ ] Cloak, with a drone you can shoot to break it
- [ ] Hollo decoys
- [ ] Stim. Speed, heal, the Stimmed status, faster actions
- [ ] Teleport pack. MP only. Aim point, no passing through walls, you and whoever you land in both eat it
- [ ] Phase anchor. Place it, snap back, shoot the anchor to kill the tether
- [ ] Juggernaut. Metal plates on the front of the torso and arms. Not a bubble
- [ ] Autofense turret on the back
- [ ] Portable bomb
- [ ] Engineer: welder, a few turrets, mines, a generator you can shoot
- [ ] Utility drone you can possess
- [ ] Radio pack, open sky only: strafe, laser strafe, rearm, cruise missile, orbital lightning, orbital rail, a squad, a jam

- [ ] Illegal pairs from `08` are rejected on the sheet. Juggernaut plus bubble, teleport plus phase anchor, radio indoors. Not special cases in the damage function

Perks are numbers and hooks on a pawn that already exists. Max two property perks and one hook. One death-hook. The list is `09-entity-perks.md`. Do not code a class per perk.

- [ ] The locked set works as data: Overclocked, Send-off, Nuh uh, Pact, Thick, Too light, Brawler, Ice cold, Bounce back
- [ ] MP operators pick one Fit and one Habit off that same file
- [ ] The rest of the perk table stays rows. Add one when a pawn sheet needs it, not as a project

### AI

Same kits as the player. Same packets. A soldier is not a subclass of a special forces which is not a subclass of a boss. `16-ai-behavior.md`.

The brain is six clocks. Sense, reflex, macro, macro-micro, micro-strat, execution. Reflex writes its log after it fires, not before.

- [x] Dummy takes packets
- [x] Soldier owns a brain, walks, remembers the last place it saw you, backs off a hazard, and can dash-leap a grenade
- [ ] Soldier shoots, reloads, and aims through `PawnActions`, including the turn-rate tax from the gun
- [ ] Soldier flinches when hurt and dies when it should
- [ ] Hold and cover actually stick
- [ ] Status on the soldier is the same status component as the player, once that component eats the packet
- [ ] Bounce-guess for leading a dodge. Leave it a stub unless the soldier cannot hit a moving player without it
- [ ] Hearing and vision use the vision profile. Do not give AI a private sight system
- [ ] Morale table: Encourage and Terrified. Enraged is a status the brain applies. Health does not get mad for them
- [ ] Team comms. Mesh consensus stays off until one squad works without it

Roles are kits on that soldier, in this order. A gun role is the soldier with a different right hand.

- [ ] Scout: sees or hears you, runs to the last known spot, calls it
- [ ] Squad leader: tells nearby people to enclose. Killing the leader scares them
- [ ] Sniper, Demonan, Officer, medic, tech, engineer
- [ ] Plasma gunner, Voltergheist, lasgunner, rocketeer, pyro
- [ ] Dog turret and the normal drone. No feelings
- [ ] Cargo drone. This one is not the turret with a crate on it
- [ ] Stubs stay stubs until someone writes a sheet: Exterminator, Crusher, Surge

Species is a stamp on the role, not a new tree: meat, robot, cat medic.

Pocket tricks (shoulder check, drop and roll, buddy tag, stash and pull, panic spray, fake death, call the dog, hot swap) are zero to two flags on a role. Build one only when that role's sheet asks for it.

Bosses come after a squad of soldiers is boring:

- [ ] Valkarie
- [ ] Enduring
- [ ] Redline
- [ ] Arsonist
- [ ] General
- [ ] The campaign sniper, who is not the roster sniper

### Weather, the part that touches gameplay

The sky manager is mostly built. What it is allowed to do to a pawn is write a status we already have. It does not get a parallel "wetness HP."

- [x] Weather manager, baked wind map, planet presets
- [ ] It is actually on in `project.godot`
- [ ] A volume in a level paints status (wet, cold, the ones `18` names)
- [ ] Wind at runtime is a lookup into the baked map. A live raycast is opt-in, not the default
- [ ] Particles, the screen filter, and the audio bed are the art and audio jobs. Not this one

### Mechs

Design only (`07`). No walker pawn. Do not start this until a soldier can shoot a normal body.

- [ ] Chassis
- [ ] Cores
- [ ] Mounts and pods
- [ ] Either a pilot socket or an explicit "no cockpit" so door-rip hooks know to miss

### A chapter you can finish

Not a new combat system. One chapter from `plot/01-campaign-spine.md`, using verbs that already exist.

- [ ] Pick the chapter and write the encounter list. Which rooms, which kits, no new verbs
- [ ] Greybox it
- [ ] An objective
- [ ] Die and retry
- [ ] Save
- [ ] Canon difficulty (`29`) waits until the soldier loop is reliable. It is a pile of modifiers, not a new game

### Net

`30-mp-p2p-browser.md`. There is nothing to replicate until a gun and a soldier exist. Designing the browser is fine. Coding it early is not.

- [ ] Listen server
- [ ] Finding a server. Steam networking first. Tailscale or plain UDP only as the fallback that note already allows
- [ ] Browser list: name, mode, players, time, score. Hover shows the mode's attributes and the host's text
- [ ] GameMode resource: who spawns, teams, score, population. Arcade and PMC are data on this, not two netcodes
- [ ] Host file for restart and admin. Bans are a local file. No passwords in v1
- [ ] The pawn, the gun, and the soldier replicate. Combat rules do not fork

## UI

Every screen reads numbers gameplay already has. If the number does not exist yet, do not fake the screen.

### HUD

The thing that stays up while you play.

- [ ] Health, and whether you are down
- [ ] Plates and which segment just got hit
- [ ] Ammo, or heat if that gun has no magazine
- [ ] Stance
- [ ] Hip bar and pack charges
- [ ] Status icons
- [ ] Hit marker
- [ ] The current objective, in one line

### In the world

These sit on the world, not on the HUD plate.

- [ ] "Press E" only when E would do something
- [ ] Damage numbers
- [ ] Objective marker
- [ ] Smart-lock marks
- [ ] Paint target
- [ ] Ping
- [ ] PMC only: the head on the ground showing that an upload is happening

### Menus you open during a match

- [ ] Pause
- [ ] The pouch
- [ ] The belt
- [ ] Inspect
- [ ] Attachment screen
- [ ] Loadout: hip, pack, fit, habit
- [ ] Emote wheel
- [ ] Call-in wheel. This is the radio pack's menu, not a general command menu
- [ ] Chat

### Before you are in a match

- [ ] Title
- [ ] Settings, including rebinding the actions from `24`
- [ ] Chapter select
- [ ] Server browser. This is a front-end screen that talks to net. It is not a HUD widget

### Mode-only screens

- [ ] Arcade: round, score, respawn
- [ ] PMC: stash, extract, how many shells you have, upload progress

## Models

Greybox is allowed until the gameplay that needs the mesh exists. One subject per session. Do not model a boss while the soldier mesh is still a capsule, unless you are explicitly doing an art session and not a code session.

### Guns

- [ ] The first real gun, the one from the gun checklist, as a mesh in the hand
- [ ] Magazine or heat shroud, sight, muzzle, stock as attachments on that mesh
- [ ] A projectile or beam you can see
- [ ] Then one roster gun at a time, same list as the gun section

### Bodies

- [ ] A body
- [ ] Armor plates as their own meshes, so they can come off
- [ ] Hands
- [ ] Head, face, visor
- [ ] The species differences: cat ears, tail, and legs; a machine shell; a human
- [ ] Soldier first
- [ ] One boss
- [ ] Drone, then the cargo drone
- [ ] Creatures from `26` when a chapter actually has one

### Buildings

- [ ] The outside shell
- [ ] Rooms
- [ ] Doors and switches that match the interact targets
- [ ] Megastructure, for the chapter that needs it
- [ ] The next chapter's set only after this chapter's set is in the greybox

### World

- [ ] Terrain for that chapter
- [ ] Sky
- [ ] Tree-coral or the plague mass, only if that chapter has it
- [ ] Cover that is just geometry. If you can pick it up, it belongs in misc

### Misc

- [ ] A few props you can actually lift and throw
- [ ] Pickup meshes for ammo, health, and the belt tools
- [ ] Grenades
- [ ] Debris and gibs
- [ ] A terminal

## Textures

A different session from the model. Unwrap it and paint it. Do not reopen the silhouette.

- [ ] The gun and the face at about 1024 pixels per meter
- [ ] Hero world surfaces at 512
- [ ] Far megastructure at 256 or 128
- [ ] Plate looks match the real materials: ceramic, metal, composite, flesh, mirror. A texture does not get to invent an armor level

## Audio

Needs the event to exist in gameplay. Does not need the final mesh. One bank per session. A caliber shares a bank until a gun's sheet says it sounds unique.

### Guns

- [ ] Fire
- [ ] Alt fire
- [ ] Dry click
- [ ] Reload
- [ ] Pickup and sling
- [ ] Overheat

### The body moving

- [ ] Step, slide, land, vault, ladder, wallrun
- [ ] Jump-kit pulse
- [ ] Grab and throw

### Hits

By material, not by enemy name.

- [ ] Flesh
- [ ] Plate
- [ ] The round did nothing (null or bounce)
- [ ] It went through
- [ ] Explosion, fire, ion

### Beds

- [ ] The chapter's room tone
- [ ] Weather bed, hooked to the weather audio that already has a script
- [ ] Interior against open sky. A void overhead (the inside of a megastructure) is not sky and does not get rain

### UI sounds

- [ ] Focus, confirm, deny, open, close
- [ ] Hit marker
- [ ] The PMC upload tone

## Modes

Three ways to play the same pawn.

### Single player

- [ ] The chapter list from the campaign spine
- [ ] Ryko keeps full limb damage
- [ ] On the canon difficulty she heals by materials, not by waiting
- [ ] Do not flatten her HP just because arcade does

### Arcade

Rules are in `mp/docs_arcade/01-arcade-rules.md`. The point is a fast match.

- [ ] Players get one HP bar plus plates. Limb breaks barely slow them down
- [ ] AI keeps the full zoned body, so shooting them apart still matters
- [ ] Unlocks are unlocks. No shell economy
- [ ] Grey-market and "straight up bullshit" genemods are off
- [ ] Fast respawn. A head swap is cheap and failing it does not delete you

### PMC

Rules are in `mp/docs_pmc/01-pmc-rules-and-economy.md`. The point is you can actually lose the character.

- [ ] Players take full limb, bleed, and trauma, same as AI
- [ ] Shells are finite and live at the base, the block, or the ship
- [ ] Loot you want to keep has to be carried out
- [ ] Gene data uploads by itself. The body does not
- [ ] Head on the ground uploads for a while. Squad can defend it, grab it, or stick it on another body. Breaking the upload deletes that operator
- [ ] A headshot that destroys the head core skips the revive
- [ ] Every genemod tier is allowed, including the stupid ones
- [ ] Free contractor guns against the paid and looted list already written in that note

### Shared by both multiplayer modes

Write these once.

- [ ] Shells, synthetic skin, repair, cyborg heads (`mp/general/`)
- [ ] Cosmetics: species, segments, paint, hands (`10`)
- [ ] Genemod definitions (`32`). Arcade and PMC only disagree on which tiers are legal
- [ ] Net, from the net section above

### Not this project yet

Do not add boxes under these until someone deliberately opens that project.

- Space fights. Different pawn. The drive notes can sit in `plot/w-axis-and-fractal-drive.md`
- Secrets, and the Dev ending. `27-confusing-secrets.md`. After a chapter exists
