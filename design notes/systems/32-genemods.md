# Genemods

Draft 2026-12-26. Companion to `09-entity-perks.md`. This file says which perks can be explained as biology, which real genes or animal traits they map to, and how risky each one is. It does not change perk numbers.

---

## How genetics work in HYPERSTEEL

Operator bodies are grown on titanium-and-bone cybernetic scaffolds from cheap bioreactor precursors. A body is printed, grown, and thrown away, so editing its genome is routine.

Gene sequences are passed around like software repos.

- **Public commons.** Socialist and public-commons factions maintain safe, open-source baseline packages. Anyone can pull them.
- **Corporations.** Sell proprietary military sequences under license.
- **Grey market.** Unapproved git repos host poorly tested, merged, or outright dangerous forks. Quality varies from "mostly fine" to "do not put this in a shell you care about."

A gene sequence is pure data. When you pick one up, it uploads to your profile over entanglement radio. It is applied the next time a new shell is printed and grown at base. You cannot change genes mid-fight.

### Operator shell baseline

What the shell is made of decides which genes matter.

- **Cyborg head.** Operators have robotic heads, with a high-density cell and a micro-RTG as backup power. Brain and neuron genetics do nothing for an operator, and operators do not get tunnel vision. Any perk effect described as a vision or focus change in the brain is either head firmware or does not apply.
- **Organs.** Disposable combat shells have no digestive tract. They run on a nutrient cartridge in the umbilical port (sterile powder, about a week, swaps in seconds). See `mp/general/01-shells-skin-repair-and-heads.md`. They **keep the liver and kidneys**, because blood filtration and toxin breakdown still matter. Genes that act on the gut are irrelevant. Genes that act on the liver and kidneys are not.
- **Circulation.** Operators carry about 30% more free blood volume than a normal human (total blood volume is the same) because their blood pressure runs higher. Gibbed limbs are cut off from circulation automatically, so dismemberment does not bleed an operator out. Bleeding perks therefore matter for wounds, not for lost limbs.

### Design rule

- Real human genes and variants cover the baseline and the safe or approved packs.
- Real traits from other species cover the bleeding-edge and iffy military splices.
- Anything past plausible biology goes in the risky or bullshit tiers, with real mechanical downsides, or stays hardware, cybernetics, or HUD instead of a gene.

**Correction to `09-entity-perks.md`:** `Thin blood` should not be used for slower bleeding. Thin blood carries less oxygen and causes hypoxia in deep tissue. Slower bleeding comes from stronger clotting: more platelet activity and faster vasoconstriction at the wound. This doc calls that `Fast clot`.

---

## Likely born with this in-universe

Public FOSS baseline packages. Given at birth like vaccines, or inherited from parents who had them. Almost everyone has these.

| Package | Gene(s) | What it does | Perk |
|---|---|---|---|
| Efficient immune system | Baseline immune tuning | Faster, cleaner response to infection and contamination. Fewer lingering effects from dirty wounds. | `Clean` (DoT clocks shorter) |
| No inherited disorders | Screening and correction of known disease alleles | Removes inherited genetic disease from the population baseline. | None. Background. |
| Neurotoxin-metabolizing liver | `PON1` + `BCHE` | Both enzymes are made in the liver and circulate in plasma. They hydrolyze organophosphates and nerve agents such as sarin, soman, and VX before those reach the nervous system. | `Filter` (toxic heal-cut and flesh DoT down) |
| Standard maintenance | Various | Routine upkeep sequences bundled with the above. | None. Background. |

The liver package is why `Filter` is a spare or upgraded kidney in the perk doc but a liver trait here. Both organs filter blood, and the shell keeps both.

---

## Common and safe

Widely used, low-risk packages, plus the standard operator chassis baseline. Sold openly or included in operator prints.

| Package | Gene(s) | What it does | Perk |
|---|---|---|---|
| High bone density | `LRP5` (`G171V` / `A214V`) | These variants stop sclerostin and DKK1 from braking Wnt signaling in bone. Bone keeps being laid down, giving much denser, stiffer long bones and spine. Operator standard. | Baseline. Supports armor and fall tolerance indirectly. |
| Tendon and collagen stability | `COL5A1` / `COL6A1` | Collagen variants tied to tendon stiffness and elasticity. Better footing and load handling on bad ground. | `All-terrain` (mud, slope, sand, snow, `Oiled` slip penalty gone) |
| Oxygen efficiency | `EPAS1` (`HIF2A`) + `PPARGC1A` + `SLC16A1` (`MCT1`) | `EPAS1` is the Tibetan high-altitude variant: good oxygen use without thickening the blood. `PPARGC1A` raises mitochondrial density. `SLC16A1` moves lactate out of muscle faster. | `Long wind` (hip regen and duration), `Long breath` (slide / crouch / hover drain down) |
| Fast-twitch motor tuning | `ACTN3` (`RR`) | The `RR` genotype makes alpha-actinin-3 in fast-twitch fibers, which is linked to sprint and power performance. Faster, cleaner fine motor output. | `Quick hands` (reload and pack swap faster), `Steady` (recoil and self-impulse down), `Dexterous` (air and slide gun wobble down) |
| Sweat glands | Living-skin sweat gland tuning | High heat slowly wets the skin, which helps with fire and blocks `Charged`. | `Sweaty` |

`Sweaty` only matters on shells with real skin. Standard operator skin is fluoroelastomer or silicone and does not sweat.

---

## Iffy but approved

Corp-licensed military packs and conservative cross-species splices. They pass military or corporate sign-off, but they have real side effects or need strict maintenance.

| Package | Gene(s) / source | What it does | Perk | Cost or catch |
|---|---|---|---|---|
| Myostatin knockout | `MSTN` knockout + `ACTN3` (`RR`) | Myostatin limits muscle growth. Removing it adds muscle mass; `ACTN3` adds fast-twitch speed. | `Brawler` (melee heal, +25% melee rate), `Left heavy` (melee windup down), `Counterpunch` (next melee faster after taking melee) | More muscle means a heavier draw on the nutrient cartridge and more heat. `Left heavy` keeps its gun accuracy penalty after melee. |
| Adrenergic burst | `ADRB2` + `NOS3` | More responsive beta-2 adrenergic receptors plus nitric oxide vasodilation. Short fight-or-flight output bursts. | `Adrenal` (short `Stimmed` on crossing Medium), `Second wind` (speed burst and heal tick on Medium to Low), `Resolute` (short speed burst on taking a hit) | Bursts cost stamina and raise heart load. |
| Pain and healing splice | `FAAH-OUT` deletion + `FAAH` (`C385A`) | A real human case: a `FAAH-OUT` deletion with `FAAH` `C385A` raised anandamide levels. The result was very low pain, low anxiety, and faster wound healing. | `Quick fix` (small heal on kill), `Painkiller` (flash / stun resist on crossing a band), `Motivational` (ignore enemy slow tags) | Low pain means injuries are easier to miss. Milder than the `SCN9A` version below. |
| Low metabolic heat | `UCP1` suppressed | `UCP1` burns fuel as heat in brown fat. Suppressing it lowers resting heat output. | `Ice cold` (less heat buildup, -10% cooldown, -10% speed), `Cold-blooded` (start `Cold`) | Cold slows the body. `Cold-blooded` keeps metal embrittlement on you. Denies `Hot-blooded`. |
| Radiation and mutagen resistance | Extra `TP53` copies (elephant) / `Dsup` (tardigrade) | Elephants carry many `TP53` copies and clear damaged cells readily. Tardigrade `Dsup` binds chromatin and reduces DNA damage from radiation. | `Clean` (DoT duration down), resistance to long-term drift from the head's micro-RTG | Maintenance checks. Not a damage resist in combat. |
| Muscle oxygen reserve | `MB` hyper-expression (seals, whales) | Diving mammals store large amounts of oxygen in muscle myoglobin. The muscle keeps working when blood oxygen drops. | `Iron lung` (`Stimmed` lasts longer), `Infusion` (extra speed and resist while `Stimmed`) | `Iron lung` keeps its bleed and heat increase while `Stimmed`. `Infusion` lists a tunnel visor effect; operator heads do not get tunnel vision, so that part is dropped or moved to HUD. |

---

## Grey market but safe enough

Unlicensed forks, shady repo merges, and experimental cross-species edits. They mostly work and do not kill the shell, but nobody signed off on them.

| Package | Source | What it does | Perk | Cost or catch |
|---|---|---|---|---|
| Scarless repair | Spiny mouse (*Acomys*) | One of the few mammals that regrows skin, hair follicles, and cartilage with little scarring. Faster recovery between fights. Not instant healing. | `Quick fix`, upgraded | Works over time, not mid-exchange. Regrown tissue is weaker for a while. |
| Antimicrobial blood and fast clotting | Crocodilian blood peptides + clotting upregulation | Crocodilian blood carries strong antimicrobial peptides. Paired with aggressive clotting and wound vasoconstriction, open wounds seal faster and infect less. | `Fast clot` (replaces `Thin blood`: bleed slower, stim / siphon weaker) | Thicker flow in small vessels. Slower micro-circulation means stims and siphons reach tissue slower, which is the existing `Thin blood` downside. More inflammation. |
| Metabolic suppression | Hibernators | Drops resting oxygen use and heat output on demand. | `Sleeper` (while still, `LowVis`) | Lower body heat makes you dimmer on thermal sensors, which is how the `LowVis` reads. Slow to spin back up when you start moving. Denies `Restless`. |
| Acid and hypoxia tolerance | Naked mole-rat `ASIC` / `TRPV1` variants + fructose glycolysis | Naked mole-rat pain receptors do not respond to acid. Their cells can run for a while on fructose when oxygen is low. | `Sealed` (acid and `Wet` apply slower), partial `Sandbag` (acid and burn pain down) | Partial only. Does not remove pain from other injuries. |

---

## Huge tradeoffs

Real physiological swings. The benefit is large and so is the price.

| Package | Gene(s) | What it does | Perk | Cost |
|---|---|---|---|---|
| Permanent high heat | `UCP1` overexpression | Burns fuel as heat all the time. Higher energy output. | `Hot-blooded` (start `Hot`, energy out up, kinetic out down, guns overheat) | Runs permanently `Hot`. Overheats gear. Burns through the nutrient cartridge faster. Denies `Ice cold`. |
| No peripheral pain | `SCN9A` loss-of-function (`Na_v1.7`) | `Na_v1.7` is the sodium channel that carries pain signals from the periphery. Losing it removes pain entirely. | `Sandbag` (flinch / flash / stun duration down), `Unfeeling` (`hasFeelings = false`) | No flinch, but no warning either. Easy to ignore lethal tissue damage until the shell fails. |
| Backup heart | Grown second cardiac pump | A second heart grown into the chest. Keeps circulation going after the first is damaged. | `Spare heart` (bleed clock gets one extra band before flesh death). Humans only. | Takes chest space and adds metabolic load. Extra mass in the torso. |

---

## Risky and dangerous

Unstable forks that damage the shell while you use them.

| Package | Genes / source | What it does | Perk | What it costs you |
|---|---|---|---|---|
| Uncapped metabolic stack | `UCP1` + `ADRB2` + `AMPD1` | Combines heat-burning metabolism, adrenaline response, and ATP recycling with no regulation. | `Overclocked` (+15% ability recharge, +15% move speed, +15% overheat, +15% stamina / thrust spend, much higher APM) | Cooks tissue and drains the bars. Heat and stamina spend rise with the speed. |
| Runaway stress loop | Catecholamine and metabolic feedback | The lower the HP, the harder the adrenaline response pushes, and the response feeds itself. | `Redline` (move and recharge scale up from Medium to Low) | Output rises as the body gets worse at paying for it. Heat and tissue wear climb with the bonus. |
| Fructose sprint | Naked mole-rat fructose glycolysis, pushed past safe limits | Keeps muscle working with no oxygen by burning fructose stores, then tissue. | `Dead sprint` (hip at 0 and sprint held: keep speed, spend HP / heat) | Spends HP and heat directly. Acid buildup in muscle. |
| Heal reaction | Hyper-reactive vascular and metabolic response | The body overreacts to stims and heals: vessels dilate or reopen, and metabolism spikes. | `Blood tax` (stim / pack heals also apply small `Bleeding` or heat) | Every heal costs something. Makes heavy stim use expensive. |

---

## Straight up bullshit

Barely biological grey-market forks, or AI and freak stamps. They break normal mammalian physiology. Nobody knows how they compile.

| Package | Perk | What it does | Why it is bullshit |
|---|---|---|---|
| Death refusal | `Nuh uh` | HP hitting 0 puts the entity in its crit band instead of `Died`, with no bleed-out. A second 0 is real death. | Nothing in biology stops death at 0 HP and holds the body in a crit state. Drones and raw machines cannot take it. |
| Play dead | `Possum` | On first crit band, forced ragdoll and `LowVis` for 1.5 s. | Named after opossum thanatosis, but a forced ragdoll plus sensor invisibility on entering crit is not a real reflex. |
| Corpse siphon | `Cannibal` | Corpse siphon radius up. MP echo of Ryko's mass siphon. | Absorbing biomass from a corpse through proximity has no biological basis. Treat it as a freak or campaign stamp. |
| Extra pulse after crit | `One more` | After crit or `Nuh uh`, one pack pulse is free. | Depends on `Nuh uh`, so it inherits the same problem. |

Other edge cases in `09-entity-perks.md` that only work as "nobody knows how this fork compiles" belong here too, and should not go in a shell you care about.

---

## Cat-people (*Homo novimus felinis*)

*Homo novimus felinis* is a separate fork, not a modded branch of the human genome (see `design notes/plot/03-catgirl-biology-culture.md`). Organ timing and developmental layout are incompatible with humans, and Yakub's paired `IZUMO1` / `JUNO` edit locks out Human × Cat fertilization in both directions. Human gene packages are not drop-in compatible and have to be ported to the Cat chassis.

Several traits that humans buy as genemods are already part of the Cat baseline:

- **Dual circulation:** larger sequenced heart plus a secondary pseudo-heart on the leg return path (covers most of `Spare heart`).
- **Four-lobe kidneys and ~2 cm lactic-clearing gland:** built-in heavy filtration and lactate clearing (`Filter` and `SLC16A1` territory).
- **O2-saturating lung bank and higher RBC count:** small built-in oxygen reserve (`Iron lung` / `EPAS1` territory).
- **Fast-twitch dense muscle and segmented tendons:** burst output and footing are already baked in (`ACTN3` / `All-terrain`), paired with their baseline stamina penalty and high density (sinkers, cannot swim).
- **Vault cells and ~10 cm³ chest recycle organ:** metalized-wall stem and cleaning templates that dump on a life schedule and at near-death (`Quick fix` / `Second wind` / `Clean` territory).
- **~100°F core with ear and tail heat dump:** different thermal baseline than humans. `Sweaty` and `UCP1` mods behave differently because heat vents through ears and tail.

### Cat-specific and Cat-buffed packages

Because Cat anatomy is a separate genetic fork built around upright digitigrade-like legs (human-length femur and patella, elongated metatarsal lever, leopard-style forefoot pads) and a heavy counterbalance tail for sprinting and air control, several genemods either only exist for Cats or scale further on a Cat chassis:

| Package | Target / mechanism | What it does | Tier / notes |
|---|---|---|---|
| Reinforced connective tissue | Segmented tendon collagen/elastin cross-linking beyond human norms | Handles higher jump torque, landing shock, and sprint recoil on the elevated ankle lever without tendon tears. | Common / Iffy. Pairs well with `All-terrain` and high-mobility builds. |
| Larger secondary pseudo-heart | Enlarged leg-return cardiac pump | Stronger venous return up the elongated lower leg under standing load and sprint bursts. Better lower-body recovery and bleed-band stability. | Iffy but approved. Takes extra lower-torso/pelvic blood budget. |
| Distal bone and joint reinforcement | High trabecular bone density (`LRP5` port) + reinforced metatarsal, ankle, and patella cartilage | Stops forefoot stress fractures under a 20%-denser body and lets Cat operators carry heavier gear, absorb harder landings, and push higher leg force. | Common / Iffy. Directly buffs strength and landing durability. |
| Endurance and lactate-buffer stack | `PPARGC1A`, `SLC16A1` (`MCT1`), diving-mammal `MB` myoglobin, or oversized lactic-clearing gland | Patches the main Cat biochemical bottleneck (fast phosphocreatine burn and bad sustained stamina). Higher relative payoff on Cats than on humans. | Common / Iffy. |
| Tail-control neuromuscular tuning | Fast-twitch tail-base and spinal stabilizer tuning | Sharper mid-air counterbalance, faster turn-in, and stronger knockdown resistance. | Common / Iffy. Cat-only. |

Stacking extra raw fast-twitch or myostatin knockouts (`MSTN` / `ACTN3`) on top of an already fast-twitch Cat chassis has diminishing returns and raises tendon-tear and lactate-lock risk unless paired with the connective tissue and endurance packages above.

Same rule as humans for combat shells: Cat brain traits (brain-artery glucose gland, expanded cerebellum and frontal lobe, sentry brainstem) do not apply once the head is swapped for a cyborg head.

---

## What is not a genemod

These stay in `09-entity-perks.md` as armor, cybernetics, HUD, or tactics.

- **Armor and plates:** `Thick armor`, `Too light`, `Spare plate`, `Loose plates`, `Heavy boots`, `Anchor`, `Kite`, `Bounce back`, `Sealed` when it is a borg seal rather than the mole-rat splice, `Rustbelt`, `Mirror visor`, `Open face`, `Flak`, `Deep pockets`, `Overstock`.
- **Cybernetic packs and munitions:** `Send-off`, `Last word`, `Flashbulb`, `Cook-off`, `A thermodynamic pact`, `Firepod`, `Stun pod`, `Armed crate`.
- **Machine-only perks:** `Pacemaker`, `Glass core`, `Redundant`, `Wetwired`, `Static`, `Conductor`, `Grounded`.
- **HUD and visor firmware:** `High Alert`, `Tracker`, `Bloodhound`, `Revenge`, `Appraiser`, `Birdseye`, `Sitrep`, `Blank signature`, `Ghosted`, `Calibrated`, `Clear visor`, `High vis`, `Spare eye`, `Marked man`.
- **Tactics, habits, and drop-pod rules:** `Gung-ho`, `Stillness`, `Soft step`, `Entrenched`, `Last magazine`, `Reload dash`, `Grapple yank`, `Extraction`, `Confusion`, `Surplus tube`.
