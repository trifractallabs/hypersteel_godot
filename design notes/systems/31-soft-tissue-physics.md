# Soft-tissue physics math (chest)

Draft 2026-12-26. Cosmetic rig only. Companion to `10-mp-cosmetic.md` (segments, body base, silhouette skins).
Does not touch `docs/damage-system.md`, hitboxes, or Resolve. Does not start a cloth / soft-body system.

Scope: secondary chest motion on meat operators (`fem` / soft-read chests, any body base that has the mesh). Machine silhouette skins may opt in; default off.
Size slider tops out at a standard realistic "big" that still sits under a plate carrier. No slider value tilts or unfits armor in the shipped game.

---

## Why not naive spring bones / neural sim

- **Spring bones** (1 bone, symmetric `k`, fixed `c`): read as weightless water balloons. They ignore the downward stiffness jump from Cooper's ligaments and ignore garment compression, lending to the typical jittery or strangely floaty physics. trash code. 
- **Neural / FEA mesh sims**: per-vertex solves, training data, nondeterministic across clients. Heavy overkill for a cosmetic on MP operators.
- **This**: one lumped mass per side, 3 DOF, chest-local. Piecewise stiffness(with smooth shading on edges so we don't get triangle corners), garment tiers, friction. A few dozen FLOPs per side per physics tick. Deterministic.

---

## Coordinate frame & state

Chest-bone local space: **+Y up, +Z forward, +X lateral (outward from sternum per side)**.

Per side (L / R), independent:

| Symbol | Meaning |
|---|---|
| `u` | Displacement from rest, chest-local (m) |
| `v` | Velocity, chest-local (m/s) |
| `m` | Effective mass (kg), from body-size slider |
| `r_free` | Free travel half-extents `(r_x, r_y, r_z)` (m), from body-size slider |

- `m` is **per side**. It scales with the body-size slider, clamped to **0.25–1.5 kg per side** (~0.5–3 kg total across both sides, scaled for ~2 m tall operators; 2m tall people have more mass, but this is scaled and different. cat girls are a bit flatter than humans. on androids this is largely irrelevant ). `r_free` scales with it too. Slider max is the armor-compatible cap above.
- Rest-pose gravity is baked in: `g_delta = g - g_rest`. Standing still gives `a_drive = 0`, so `u` stays at rest instead of sagging every frame. `g_rest` is the gravity vector expressed in chest-local space in the rest pose.
- `R_chest` = chest bone world rotation (basis). `R_chest^T` takes world vectors into chest-local.

---

## undersuit

`ChestRestraint` enum on the torso armor / clothing Resource. Three tiers, no per-outfit tuning.


| Tier | Worn | `s` | `F_grip` | `α_vest` | Solver |
|---|---|---|---|---|---|
| `Free` | Normal clothes, form-fitting pilot undersuit, open tac harness. Undersuit is tailored individual-cup encapsulation: behaves like a high-tech sports bra, solid parallel stiffness support | 0.0–0.25 | ~1–3 N per side (undersuit); ~0 loose clothes | 0 | Full asymmetric spring-damper |
| `Constrained` | Kevlar soft armor / tactical vest. Sandwiched between chest wall and semi-rigid fabric | 0.5–0.7 | 10–15 N per side | 0.4–0.6 | Stiffer, stick/slip, compressed ellipsoid, partial vest coupling |
| `Rigid` | Hard plate carrier / heavy armor | — | — | — | **Early-out. Skip solver. 0 CPU.** Bone stays at rest (or follows vest only) |

Undersuit = `Free`. Undersuit + soft vest = `Constrained`. Plate carrier over either = `Rigid`. Resolve the tier from the outermost torso piece.

`Constrained` grip is **10–15 N per side**: normal walking stays pinned to the vest; hard sprinting, melee hits, or jumpkit landings break static friction and slip. `Free` undersuit grip is light, **~1–3 N per side**.

---

## Core math

### Variables

| Symbol | Meaning | Default |
|---|---|---|
| `a_chest` | Chest bone world linear acceleration (finite difference of velocity) | — |
| `α_chest` | Chest bone angular acceleration (optional) | — |
| `r_offset` | Chest bone origin → tissue mass, chest-local | — |
| `a_max` | Drive clamp magnitude | 80 m/s² |
| `k_up`, `k_down` | Vertical tissue stiffness above / below rest | 75 / 650 N/m |
| `k_x`, `k_z` | Lateral / forward tissue stiffness | 180 / 220 N/m |
| `k_garment` | Garment stiffness added in parallel (per axis) | (250, 350, 250) N/m |
| `s` | Compression / support from tier | see tiers |
| `ζ` | Damping ratio | 0.48–0.58 |
| `F_grip` | Static friction threshold | ~1–3 N per side Free (undersuit), 10–15 N per side Constrained |
| `F_kin` | Kinetic friction | 0.7 · `F_grip` |
| `v_eps` | Stick speed threshold | 0.01 m/s |
| `u_vest` | Vest's own secondary displacement, chest-local | 0 if vest has none |

`⊙` = component-wise multiply, `⊘` = component-wise divide.

### 1. Inertial drive

```
a_drive = clamp( -R_chest^T * (a_chest - g_delta), a_max )
```

Optional torso twist term, added before the clamp:

```
a_drive += -R_chest^T * (α_chest × r_offset_world)
```

Clamp magnitude to `a_max` so jumpkit dashes, slams, and teleports never explode the state. Teleports are handled by reset (below), not by the clamp alone.

### 2. Piecewise vertical stiffness (Cai et al., 2018)

```
k_tissue_y(u_y) = k_up   ≈ 75 N/m    if u_y >= 0
               = k_down ≈ 650 N/m   if u_y <  0
k_tissue_x = 180 N/m
k_tissue_z = 220 N/m
```

Below rest, Cooper's ligaments are loaded and the tissue is ~8–9× stiffer. Above rest it is slack. This asymmetry is what makes the drop read as weight.

### 3. Garment stiffness + auto-scaled damping (Haake & Scurr, 2010)

```
k_eff = k_tissue(u) + s * k_garment
c_eff = 2 * ζ * sqrt(m * k_eff)        (per axis)
```

Deriving `c_eff` from `ζ` means any `m` or `s` stays well-damped with no manual re-tune. Recompute `k_eff` / `c_eff` each tick (cheap), since `k_tissue_y` flips with the sign of `u_y`.

### 4. Net force and static-friction stick/slip

```
F_net = m * a_drive - k_eff ⊙ u - c_eff ⊙ v
```

- **Stick** (pinned to vest): if `|v| < v_eps` **and** `|F_net| <= F_grip`, hold `u`, set `v = 0`, skip the step.
- **Slip**: otherwise

```
F_total = F_net - F_kin * v_hat          (v_hat = v / |v|; if |v| ≈ 0 use F_net / |F_net|)
```

If kinetic friction would reverse `v` within the tick, clamp `v` to 0 instead.
`Free` undersuit has light `F_grip` (~1–3 N per side), so this block still runs weakly. Loose clothes with `F_grip ≈ 0`: skip this block.

### 5. Semi-implicit Euler + ellipsoid clamp

Per `_PhysicsProcess(dt)`:

```
v ← v + (F_total / m) * dt
u ← u + v * dt
```

Travel shrinks with compression:

```
r_max = (1 - 0.85 * s) * r_free
q     = u ⊘ r_max
```

If `|q| > 1`:

```
u ← u / |q|                                   (project onto ellipsoid surface)
n ← normalize( u ⊘ (r_max ⊙ r_max) )          (outward ellipsoid normal)
if v · n > 0:  v ← v - (v · n) * n             (remove only outward velocity)
```

Removing only the outward component lets it slide along the bound instead of bouncing off an invisible wall.

### 6. Vest-coupled blend

```
u_final = (1 - α_vest) * u + α_vest * u_vest
```

Apply `u_final` as the chest tissue bone offset (position). Optional: small rotation from `u_final` if the rig wants squash read. Not required.

---

## Godot 4.7 C# implementation shape (for Elodie)

Data, same Resource-composition pattern as `KitSheet` / `ArmorData`:

```csharp
public enum ChestRestraint { Free, Constrained, Rigid }

[GlobalClass]
public partial class SoftTissueProfile : Resource
{
    [Export] public ChestRestraint restraint = ChestRestraint.Free;
    [Export(PropertyHint.Range, "0,1")] public float s = 0.1f;
    [Export] public float gripN = 0f;          // F_grip
    [Export(PropertyHint.Range, "0,1")] public float vestCoupling = 0f; // α_vest
    [Export] public Vector3 garmentStiffness = new(250f, 350f, 250f);
}
```

- Torso armor / clothing piece holds a `SoftTissueProfile` (or just the `ChestRestraint` tier and looks up a shared preset profile).
- Body-size slider writes `m` and `r_free` on the pawn, not on the garment.
- Solver: `SkeletonModifier3D` subclass on the operator skeleton. Advance state on the fixed physics tick (`dt` = physics delta), write bone offsets in the modifier pass. Keep per-side state in a struct field. No allocations, no LINQ, no `new` in the tick.
- `Rigid`: return before any math. Also disable the modifier if both sides are `Rigid`.
- Reset `u = 0, v = 0` (both sides) and re-seed previous chest position/velocity on teleport, respawn, ragdoll enter/exit, and any frame where chest displacement exceeds a threshold (e.g. 1 m in one tick).
- MP LOD: skip solver when the pawn is farther than **25 m** from the local camera. On re-entry, reset to rest. Cosmetic and local only; do not replicate `u` / `v`.
- First-person local view: decide whether chest bones are visible; if culled, skip.

### Default parameters

| Param | Default | Notes |
|---|---|---|
| `m` | 0.25–1.5 kg per side | From size slider, clamped. ~0.5–3 kg total both sides, scaled for ~2 m operators |
| `r_free` | (0.025, 0.045, 0.030) m | Mid size. Scale with slider |
| `k_up` / `k_down` | 75 / 650 N/m | Cai et al. 2018: 73.5 / 658 |
| `k_x` / `k_z` | 180 / 220 N/m | Tune by eye |
| `k_garment` | (250, 350, 250) N/m | Tune by eye |
| `ζ` | 0.50 | Haake & Scurr: 0.48 bare, 0.55–0.56 in a bra |
| `a_max` | 80 m/s² | Tune against jumpkit dash |
| `v_eps` | 0.01 m/s | |
| `F_kin` | 0.7 · `F_grip` | |
| LOD distance | 25 m | |

| Tier | `s` | `F_grip` | `α_vest` |
|---|---|---|---|
| `Free` | 0.0–0.25 | ~1–3 N per side (undersuit) | 0 |
| `Constrained` | 0.5–0.7 | 10–15 N per side | 0.4–0.6 |
| `Rigid` | — | — | — (solver skipped) |

Open: exact `F_grip`, `k_garment`, and `r_free` per size are eyeball values until there's a test scene.

---

## References

- Haake, S. & Scurr, J. (2010). *A dynamic model of the breast during exercise.* Sports Engineering 12(4): 189–197. (Joanna Scurr, Univ. of Portsmouth.) Stiffness and damping ratio with and without a bra.
- Cai, Y. et al. (2018). *A piecewise mass-spring-damper model of the human breast.* Journal of Biomechanics 67: 137–143. `k` = 73.5 N/m above equilibrium, 658 N/m below.
- Liang, R. et al. (2026). *A multi-directional mass-spring-damper model for simulating nonlinear breast dynamics during physical activity.* Computer Methods in Biomechanics and Biomedical Engineering.
