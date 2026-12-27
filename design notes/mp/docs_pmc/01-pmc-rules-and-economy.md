# Persistent PMC rules and economy

Draft 2026-12-26. Rules specific to Persistent PMC mode. Shared shell, skin, head, and species definitions: [../general/01-shells-skin-repair-and-heads.md](../general/01-shells-skin-repair-and-heads.md). Arcade MP: [../docs_arcade/01-arcade-rules.md](../docs_arcade/01-arcade-rules.md).

Both modes use the same underlying zone and damage system, switched by mode flags rather than separate engines.

---

## Health and trauma

- Full zoned limb, bleed, and trauma simulation on both players and AI.

## Shell economy and loot

- Spare shells are finite and stored at base / apartment block / ship.
- Physical loot must be hauled out through extract.
- Pure data, such as gene sequences, uploads automatically over entanglement radio on pickup and is applied on the next shell print. See [../../systems/32-genemods.md](../../systems/32-genemods.md).

## Permadeath and head upload

- After a body kill, the intact head spins up for 5 s, then uploads over entanglement radio for 15–30 s, with a clear audio/LED tell.
- The squad can defend the head until the upload finishes, or yank it to extract or body-swap it onto a spare shell or headless enemy body.
- Enemies can shoot, crush, jam, or steal the head mid-upload to cut the link. If the upload is interrupted or the head is destroyed before it finishes, the operator is **actually gone** (permadeath).
- A lethal headshot destroys the head core and denies the field revive.

## Genemods

- All tiers are allowed, including sketchy grey-market, risky, and experimental forks.
- These are found or looted in the field and uploaded over entanglement radio.

## Weapons: free contractor-issue vs. paid / looted

Players start with access to a lot of normal weapons, some of them free from the contractor, so they are always combat-ready. The gear at risk is the high-tier plates, custom guns, mechs, and experimental gene forks. Gun definitions: [../../systems/13-guns.md](../../systems/13-guns.md).

### Free contractor-issue

| Gun | What it is |
|---|---|
| `Tri-gun` | 8mm Type 88 AP semi-auto marksman |
| `Kar8-GL4V` | 8mm Type 88 AK with 4-shot underbarrel acid GL |
| `DP180` | Twin-barrel kinetic SMG with seeker grenade |
| `Smart multi-missile SMG` | Compact gyrojet micro-missile SMG |
| `EL-44 "Bipolar"` | Surplus multi-beam laser |
| `40mm "The Big Iron"` | Softball-velocity GL. Open: a cheaper low-cap GL could be issued instead if Big Iron moves to paid. |

All of these are ballistic rifles below .50, the micro-missile gun, lasers, or grenade launchers.

### Paid / bought / looted (at risk)

| Gun | What it is |
|---|---|
| `ISL-92c` | Infrared ablation sniper laser |
| `Heavy plasma repeater` | Anti-mech plasma/ion repeater |
| `Arc rifle` | Kinetic spike + lightning beam |
| `SG-8Th "Volcano"` | 8-gauge thermite/explosive super shotgun |

Also paid or looted: any 14mm (.50-class) rifles, anti-vehicle launchers, and mechs.
