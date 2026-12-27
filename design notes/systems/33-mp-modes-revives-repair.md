# MP Modes, Revives, and Repair

Draft 2026-12-26. Summary of multiplayer mode split, health/armor simplification, head-swap revives, entanglement-radio uploads, and structural repair.

---

## Arcade MP vs. Persistent PMC

Multiplayer splits cleanly into two modes built on the same underlying zone and damage system (controlled by mode flags rather than separate engines):

| Area | Arcade MP | Persistent PMC |
|---|---|---|
| **Player HP** | Flattened to a single clean HP bar (plus armor plates). Minimal or no limb-cripple penalties so fast movement never stalls. | Full zoned limb, bleed, and trauma simulation. |
| **AI / enemy HP** | Keeps full zoned armor and limb breaks so shooting enemies apart stays crunchy. | Full zoned armor and limb breaks. |
| **Shell economy** | Standard fast respawns. | Finite spare shells stored at base / apartment block / ship. Physical loot must be hauled out; pure data (such as gene sequences) uploads automatically over entanglement radio on pickup. |
| **Stakes** | Low-stakes arcade matches with fast field revives. | Permadeath risk if a downed head is destroyed or interrupted before upload completes. |

---

## Skin, Armor, and Structural Repair

Three layers handle different mechanical jobs:

- **Fluoroelastomer / silicone + nanotube skin:** Standard synthetic skin on operator shells. Stretchy, self-sealing, resistant to abrasion, acid, and flash burns, and does not shred like natural skin. It is **not** ballistic armor; bullets still punch through it.
  - **Surface and rendering:** Fluoropolymer + carbon nanotube surface layer keeps dry friction low (μ ~ 0.1–0.3) and makes the skin hydrophobic/oleophobic so blood, mud, oil, and tight Teflon/carbon undersuits slide right off. Supports arbitrary pigment albedo with no subsurface scattering and selectable roughness/finish (dead-matte rubber, satin elastomer, or glossy clearcoat), so shells read distinctly synthetic next to real-skin NPCs.
  - **Grip pads and sensing:** Fingertips and palms use directional gecko-style carbon-nanotube micro-setae paired with low-current electrostatic charge pumps (electroadhesion) so operators can grip dusty, wet, or smooth surfaces without dropping gear. A cheap printed piezoresistive/capacitive sensor mesh woven into the skin provides pressure, shear, and temperature feedback (cutting down on somatic dysphoria; some operators still feel mild dysphoria in synthetic shells while others prefer the dry, clean finish).
  - **Titanium nails:** Smooth, rounded titanium nail caps are standard on shells to avoid gouging fluoroelastomer seams or snapping keratin nails under electroadhesion grip loads; combat shells can swap in replaceable sharpened blade tips.
- **Swappable ceramic / composite plates:** Rigid ceramic strike faces backed by polymer/composite catch layers carry the tactical AP ladder. Plates crack and shatter on rifle/AP hits and are meant to be swapped or stripped off corpses.
- **Bug-sized structural repair bots:** Mid-field armor and seam repair is handled by millimeter-to-centimeter mechanical crawlers (micro-welders / sintering and resin-patching bots), not molecular grey goo. They physically crawl across cracked plates or torn skin seams to patch them back up.

Keep hit zones coarse (Head / Torso / Limbs) so players moving at high speed can still make snap aiming decisions without Tarkov-style micro-zone menus.

---

## Cyborg Head Revives and Entanglement Upload

Operator heads are robotic units running on an internal high-density cell and micro-RTG. This creates a physical revive loop:

- **Body kill (head intact):** When the torso or body fails, the cyborg head stays alive on backup power. A teammate can physically yank the head off, carry it to a spare shell or a freshly headless enemy body, and plug it onto the neck socket for a free field revive (temporarily inheriting that chassis until extract or respawn).
- **Lethal headshot (head destroyed):** Destroying the head core denies the field revive and forces a real respawn.
- **Entanglement-radio upload window:**
  - **0–5 s:** Downed head detects body failure and spins up its quantum-entangled upload link to base.
  - **5–30 s (15–30 s upload, depending on conditions):** Head streams consciousness continuity back to base, with a clear audio/LED tell.
  - **Counterplay:** Teammates can defend the head until upload finishes or yank it for a body-swap revive. Enemies can shoot, crush, jam, or steal the head mid-upload to cut the link.
  - **Mode difference:** In **Persistent PMC**, interrupting or destroying the head before upload finishes causes actual operator permadeath. In **Arcade MP**, head-swaps stay a fast, low-stakes field revive.

---

## Species Playstyle Summary (MP)

- **Human:** Low floor, high ceiling. Widest compatibility with gene-stacking and sustained endurance.
- **Cat (*Homo novimus felinis*):** High floor, high ceiling. Fast-twitch burst, speed, tail-assisted air control, and whiplike 3-joint kicks (hip -> knee -> elongated metatarsal snap), balanced by low sustained stamina.
- **Machine:** Forgiving raw HP and servo strength out of the box, with a resource-management ceiling (single leaking energy bar shared across jumpkit and energy weapons, plus ion and flash/camera-bloom vulnerabilities).
