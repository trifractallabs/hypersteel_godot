# Shells, Skin, Repair, and Heads

Draft 2026-12-26. Shared in-universe definitions for multiplayer operator shells. Applies to both Arcade MP and Persistent PMC unless a mode doc says otherwise. Mode rules: [Arcade](../docs_arcade/01-arcade-rules.md), [Persistent PMC](../docs_pmc/01-pmc-rules-and-economy.md).

---

## Synthetic skin

Standard operator skin is fluoroelastomer or silicone over a carbon nanotube surface layer. It is stretchy, self-sealing, resistant to abrasion, acid, and flash burns, and does not shred like natural skin. It is **not** ballistic armor; bullets still punch through it.

- **Low friction.** The fluoropolymer + nanotube surface keeps dry friction low (μ ~ 0.1–0.3). Raw silicone is tacky (μ ~ 0.8–1.5) and drags on clothing, which is why the fluorinated surface is used.
- **Hydrophobic and oleophobic.** Blood, mud, oil, water, and tight Teflon/carbon undersuits slide right off. Post-mission decon is a short hose-down.
- **Color and finish.** Pigment albedo is arbitrary, and there is no subsurface scattering. Roughness/finish is selectable: dead-matte rubber, satin elastomer, or glossy clearcoat. Human skin is matte with warm subsurface scattering, so shells read as distinctly synthetic next to real-skin NPCs even when the color matches.
- **Dysphoria.** Mild, and it is not about color. The brain tracks that skin is there, not which pigment it is, so unusual colors do not throw anyone. Seam lines and no pores do. Some operators feel off. Others prefer the dry, clean, customizable finish. The sensor mesh below reduces the numbness side of it. Joint stiffness can feel funky. It does not make the brain reject the body.

## Grip pads and sensing

- **Grip pads.** Fingertips and palms carry directional gecko-style carbon nanotube micro-setae, paired with low-current electrostatic charge pumps (electroadhesion). The pads feel dry and normal at rest and lock under shear. Electroadhesion lets them hold on dusty, rough, wet, or smooth glass and metal where plain gecko hairs slip.
- **Why it matters.** Operators do not drop gear mid-sprint, can grip themselves, and can cling to vertical surfaces. The rest of the skin stays slick.
- **Sensor mesh.** A cheap printed piezoresistive/capacitive sensor mesh is woven into the skin. It gives pressure, shear, and temperature feedback, and tells the electroadhesion pads when to lock and release.

## Titanium nails

- Smooth, rounded titanium nail caps are standard on shells. They stop operators from gouging fluoroelastomer seams or snapping keratin nails when electroadhesion fingers lock onto metal.
- Combat shells can swap in replaceable sharpened blade tips when they want to cut.

## Armor and structural repair

Three layers do different jobs: the skin (above), the plates, and the repair bots.

- **Swappable ceramic / composite plates.** Rigid ceramic strike faces backed by polymer/composite catch layers carry the tactical AP ladder. Plates crack and shatter on rifle/AP hits and are meant to be swapped, or stripped off corpses.
- **Bug-sized structural repair bots.** Mid-field armor and seam repair is done by millimeter-to-centimeter mechanical crawlers that micro-weld, sinter, and resin-patch. They are not molecular grey goo. They physically crawl across cracked plates or torn skin seams and patch them.

Hit zones stay coarse (Head / Torso / Limbs) so players moving at high speed can still make snap aiming decisions without Tarkov-style micro-zone menus. How much of the limb simulation applies to players depends on the mode.

## Cyborg heads and the entanglement link

Operator heads are robotic units running on an internal high-density cell and a micro-RTG as backup power. This gives a physical revive loop:

- **Body kill, head intact.** When the torso or body fails, the head stays alive on backup power. A teammate can yank the head off, carry it to a spare shell or a freshly headless enemy body, and plug it onto the neck socket for a field revive. The operator temporarily inherits that chassis until extract or respawn.
- **Lethal headshot, head destroyed.** Destroying the head core denies the field revive and forces a real respawn.
- **Entanglement-radio upload window.**
  - **0–5 s:** the downed head detects body failure and spins up its quantum-entangled upload link to base.
  - **5–30 s:** the head streams consciousness continuity back to base over 15–30 s, depending on conditions, with a clear audio/LED tell.
  - **Counterplay:** teammates can defend the head until the upload finishes, or yank it for a body-swap revive. Enemies can shoot, crush, jam, or steal the head mid-upload to cut the link.

What happens when the upload is interrupted depends on the mode. See the Arcade and PMC docs.

## Species playstyle summary

- **Human:** low floor, high ceiling. Widest compatibility with gene-stacking, and sustained endurance.
- **Cat (*Homo novimus felinis*):** high floor, high ceiling. Fast-twitch burst, speed, tail-assisted air control, and whiplike 3-joint kicks (hip -> knee -> elongated metatarsal snap), balanced by low sustained stamina.
- **Machine:** forgiving raw HP and servo strength out of the box. The ceiling is resource management: a single leaking energy bar shared across jumpkit and energy weapons, plus ion and flash/camera-bloom vulnerabilities.

## Why the body is muscle

Human and cat shells are grown muscle on the titanium-and-bone scaffold, not a motor and a cable at each joint. A carbon nanotube neuromuscular junction ties the operator's brain to that muscle through an artificial nervous system. The brain sends a normal movement. The junction delivers it.

Muscle won the cost argument. Accessible rare earths on Terra are about gone. What is left is asteroids and very deep mines, so a rare-earth motor in every joint got expensive. The bioreactor industry, built to grow meat, made structural muscle cheap. Lab-grown calories are most of what people eat, hydroponics covers a lot of the rest, and straightforward hunger is nearly gone. The same vats grow an arm.

Muscle is also the part operators stop noticing. It is quiet. It is redundant. It repairs itself. A cable snaps. Muscle frays and keeps pulling. It takes damage, heat, and tension, and the motion still feels like a body.

The Machine plan is the exception that still spends the motors. Its strength is the chassis. Ion and flash vulnerabilities come with that. A meat shell that swapped every joint for pulleys would be paying rare-earth prices to feel wrong.

## Body schema

Shells are human-shaped because that is the body the operator's brain already has a map for. Cat shells are the cat map, not a human map with ears glued on.

- **Ears.** Electronics only. No muscle in them. They can come off. Taking them off is a bad idea: operators get the same distress as someone losing an ear, because the brain still counts them as part of the head.
- **Skin color.** Not a dysphoria trigger. See above.
- **Stiffness.** A joint or a slab of tissue can feel stiffer than the operator remembers. Funky, not a rejection.

## Nutrient cartridges

Shells do not eat. There is no digestive loop. Fuel is a cartridge in the umbilical port.

- **What is in it.** A sterile powder, barely wet, chemically unreactive. About 99.9% of the mass and the volume is actually usable. Not a slurry someone has to chew, and not a lithium battery with a recharge tail.
- **How long.** One cartridge is about a week of calories for a highly active person between 175 cm and 2 m.
- **Turnaround.** It swaps or recharges in seconds, and the cell is rated for tens of thousands of refills.
- **Wanting a cheeseburger.** Psychological. The shell is not hungry for it. The operator remembers food. That is not a defect in the cartridge.

The liver and kidneys stay. Something still has to filter blood and break toxins down. Genes aimed at a stomach do nothing, because there is no stomach.
