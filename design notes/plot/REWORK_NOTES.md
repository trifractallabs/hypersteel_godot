# Rework notes — Hypersteel history draft

Companion to `history.md`. Line numbers refer to the files as supplied.

## Sources inspected

**Zip (`campaign/`, 15 files, all read):** `bossfight_enduring_1.md`, `bossfight_general_1.md`, `bossfight_pyro_1.md`, `bossfight_redline_1.md`, `bossfight_valkarie_1.md`, `bossfight_valkarie_2.md`, `ch0-japan.md`, `ch1-dark-arm.md`, `ch2-lost75.md`, `ch3-redline-general.md`, `ch4-long-march.md`, `ch5-iris-climb.md`, `ch6-station.md`, `ch7-enyo.md`, `characters.md`.

**Gemini chat (243 KB, 82 user turns, all user turns read, history section from line ~2182 to the end read in full).** The chat never mentions Lost 75, smog apocalypse, megastructures, the undercity, ozone or solar flares. Its history content is the nineteenth- and twentieth-century political rework.

**Extra local lore, read-only, not in the zip:** `design notes/plot/` (`00-principles.md`, `01-campaign-spine.md`, `02-characters.md`, `03-catgirl-biology-culture.md`, `04-world-enyo.md`, `06-optional-gags.md`). These hold most of the actual Lost 75 and world background, so the draft draws on them and they are listed below for updates.

## Where each part came from

**From the zip campaign docs**
- Lost 75 undercity: wet, poorly lit, "remnant of the decades that were memory-holed," "still occupied by civilians who never left," "wet industrial decay, not horror" (`ch2-lost75.md` 3–5, 16).
- Solar farm lid above the undercity, open sky, then the desert (`ch2-lost75.md` 10, 23–26).
- Climate-control tower / "Clouds" spear, desalination plant, mirror array (`ch0-japan.md` 5, 10, 49).
- Tokyo megastructure, X-Seed-scale lattice with blockier horizontal segments (`ch0-japan.md` 142, 151); subway (`ch0-japan.md` 140).
- Superstructure with ventilation shafts, stadium, plaza (`bossfight_general_1.md` 3–5).
- Artificial geology and underground cavern signatures in the desert (`ch3-redline-general.md` 7).
- Layered, overbuilt, partly vertical hive / mid-industrial China (`ch4-long-march.md` 5).
- Space elevator climb through layered infrastructure (`ch5-iris-climb.md` 5–6).
- Enyo as optional sting, fast-prints, utility company (`ch7-enyo.md`).

**From the Godot plot notes (outside the zip)**
- "Geoengineering leftovers, Lost 75 years memory-holed"; fractal drive blacksite; Sino-Japanese near-future war (`04-world-enyo.md` 4).
- Enyo population ~0.5B, "Lost 75 + ~50 years settlement," Titan vs Enyo postings (`04-world-enyo.md` 17).
- Cat-people origin "during the Lost-75 genetic panic/crash-fix era," Yakub, Iran non-aligned history (`03-catgirl-biology-culture.md` 3).
- "Lost 75 undercity is a lived place, not a sewer hat" (`00-principles.md` 29). This already supports the non-grimdark rework.

**From the user's own Gemini turns**
- Britain renamed Victoria after cultural destruction by Americans, Irish and India; 1812 grudge; betrayal and use of Canada as proxy (lines 2278–2293).
- Victoria as early fascist, purging limits, absorbing colonial companies, religion as tool (2325, 2445–2448).
- Opiate dosing of foreign leaders, Bismarck, cocaine, Sherman's March weapons leak via Canada (2366–2369).
- Timeline coherence question and "split it off of great war and say acw1 era" (2403–2405).
- Allies: Dutch East India Company absorbed by the state, Dixie, Canada, Congo (2483).
- Great War from anti-Victorian alliances tangling; no WW2, instead a WW2-like war over authoritarian communism (2516–2518).
- Lincoln skips the play, Reconstruction; kleptocracy from the Reagan era through the 2030s; "Dixie's Revenge"; ACW2 (2548–2551). Mask-off moment (2586). Reconstruction had teeth; "day of glory" (2646–2648).
- ACW2 improves things; India survives better; no segregation; climate change from the late industrial age; smog cut hard; CO2 ignored; brief collapse; equatorial GM kudzu up to 30 m; no leaded fuel; space race because Mars orbits a habitable, uninhabited Uranus (2612–2616).
- Social norms: Ottoman decriminalization stuck, secularization after the great wars, no Victorian morality (2251). *Homo novimus felinis* is 100+ years old (2219).
- Mercury absent; Uranus atmosphere-stripped, habitable binary with Mars (2115).
- Americium in two of three nukes of the "second great war," third a large plutonium bomb (1021).
- 2135 appears only as a joke citation in the E-164 fake Wikipedia entry (953). Not used as a setting date.

**From the user's later messages (Dec 24)**
- Lost 75 reworked as megastructure populations being ignored, more realistic than the world nearly ending from smog.
- Global warming is the major issue; smog is medium and local to dense industrial zones; microclimates are ambiance, not harmful.
- Not grimdark: complex, like our world, with different historical context.
- "maybe just the ozone failed," without a smogpocalypse.
- Ozone failure is realistic and "gives reason for going down for people and not up."
- "especially because flares."
- "or like, ideology." (Followed up referencing "colectivist thought" as a natural urbanism lens for shared shelter/transit/infrastructure — kept unnamed in `history.md`.)
- "germany never had hitler and remained prussia, the big bad was largely shifted to brittain and historical countries in era that had insane amounts of slavery and genocide; not sure if the ottomans should still be around."
- Ottoman Empire survives the Great War slugfest, pressured to reform, severely weakened and dependent on a bruised state-heavy war economy (far smaller than the postwar US).
- Africa: France (plus Belgium, potentially Spain/Portugal) still presses hard, but Britain's collapse gives African states room to push back and recover.
- Prussia stays active in Eastern Europe and the Middle East.
- Karl Marx relocates to America (since Victoria's Britain would have executed him); Midwest farmer co-ops / municipal socialism + Marx influence an FDR-like figure (`[Proposal]`). Tsarist collapse and Bolshevik-style revolution remain possible.
- Confederacy/antebellum South locked as **Dixie** (not Columbia). British smuggling through Canada exposed in year 5 (1865) of ACW1; Britain collapses late in Victoria's reign when she is old and weak (1890s).
- China & Imperial Japan: Japan begins as an occupational force seizing **Taiwan** and one coastal section as colony states while civilian democracy holds roughly through the 1920s; ultranationalists seize power on a similar timeline to our world (late 1920s–1930s), launching the **Taiwanese genocide** and pushing inland from the existing colony into the **Second Great War** (authcom vs. Imperial Japanese fascism/militarism). Expansion slows over time into an inland slog. **Guangdong** and **authcom** anchor the industrial wartime alliance (`[Proposal]` resolution to the paused line) that crushes weak neo-Taiping and rump Qing rebel states; the Christian enclave, Yunnan, and **Manchuria** (hardest fight of the three) are crushed. The **Yangtze Merchant Syndicate** loses territory and becomes a double-dealing river/coastal pirate-mercenary fleet running trade routes into the present. Surviving Chinese factions form a loose **Republic with heavy infighting**. Later confirmed: during or after the Second Great War, fractured China consolidates into **North China** and **South China**, reconciling the earlier loose-Republic wording as the divided Republic. Whether they are two separate rival states or two rival halves of one republic stays `[TBD]`. The **Yangtze Merchant Syndicate** survives between them as stateless river/coastal pirate-mercenaries. The split follows the geography already present (authcom clique in the North, Guangdong bloc in the South). Removed `"that China has not matched"` from the plasma-weapons sentence in `history.md` to match `campaign/ch0-japan.md`.
- ACW2: religious right vs. broad secular coalition + libertarian-ish and anti-authoritarian allies, leaving the US in a far better place before later climate/ozone erosion.

**Trimmed or not canonized (Gemini additions the user did not endorse)**
- "Victoria dose" slang; Victoria as a shipping or quarantine tag; *damnatio memoriae* framing.
- Softening Victoria into "part history, part propaganda." The user later doubled down on Victoria being genuinely extreme, so the draft keeps her as described.
- "Red/Vanguard War (or Second Global)" as a name for the communism war.
- Gemini's mapping of the "1929 attempted montdale coup" onto the 1933 Business Plot.
- Gemini's two-layer date table (1860s–1880s reckoning).
- Kudzu side effects (constant clearing rigs, cheap biocomposite economy).
- "Mars moon-base" and land-grab framing of the space race.
- Post-ACW2 orbital boom "fueled by surplus and spite."
- Cybernetics and "sleeves" as the reason for trans norms.

## Lost 75, smog and grimdark wording still in the docs

**In the zip**
- `campaign/ch2-lost75.md:1` — title "Chapter 2 — Lost 75 + Solar Farm" (name can stay).
- `campaign/ch2-lost75.md:3` — "MEMORY-HOLED DECADES".
- `campaign/ch2-lost75.md:5` — "The undercity is the remnant of the decades that were memory-holed."
- `campaign/ch2-lost75.md:16` — "wet industrial decay, not horror" (compatible with the rework; keep).
- `campaign/characters.md:7` — "Undercity + Redline" (neutral).

No zip file mentions smog or a smog apocalypse. The old smog framing is not written down in the supplied docs.

**Outside the zip (Godot design notes)**
- `design notes/plot/01-campaign-spine.md:3` — "Ch2 Lost 75 then solar farm".
- `design notes/plot/01-campaign-spine.md:33-34` — "Chapter 2 — Lost 75 + solar farm"; "Wet undercity from the memory-holed decades."
- `design notes/plot/04-world-enyo.md:4` — "Geoengineering leftovers, Lost 75 years memory-holed."
- `design notes/plot/04-world-enyo.md:17` — "(Lost 75 + ~50 years settlement)".
- `design notes/plot/03-catgirl-biology-culture.md:3` — "Lost-75 genetic panic/crash-fix era". "Panic/crash" leans harder than the rework; decide whether the genetic panic stays.
- `design notes/plot/02-characters.md:13` — "Lost 75 + Redline" (neutral).
- `design notes/plot/00-principles.md:29` — "lived place, not a sewer hat" (supports the rework).
- `design notes/plot/06-optional-gags.md:4` — "Ch0/Ch2 slums" (mild; optional).
- `design notes/visuals/18-weather-ambiance.md:27` and `Scripts/WeatherManager/Gameplay/WeatherStatusPaint.cs:14` — gameplay maps the Smog weather row to the **Toxic** status. If smog is meant to be a medium, mostly unpleasant local condition, consider whether Smog should stay a Toxic gameplay hazard or become a visibility/ambiance row.

## Ozone, flares and building downward: science check

- **Ozone depletion** raises surface UV-B. Real effects: more skin cancer, cataracts and eye damage, immune effects, reduced crop yields, stress on phytoplankton, faster degradation of polymers, paints and wood. Ozone is itself a greenhouse gas, so changes to it have small indirect climate effects. It does **not** melt the planet, strip the atmosphere, or make the surface unsurvivable. Chronic exposure management (shade, clothing, glazing, scheduling) is the realistic consequence.
- **Cause.** In our history CFCs and other halocarbons drove depletion, and the 1987 Montreal Protocol largely stopped it; recovery is slow, over decades. A failed or weakened agreement is a plausible divergence. The user's fuel note ("they never put fucking lead in theirs") is unrelated to ozone.
- **Going down, not up.** Plausible. Earth, concrete and water are good UV and particle shielding, and underground space has stable temperatures, which helps with heat. But UV is easy to block with ordinary glass and coatings, so UV alone is a modest driver. Heat plus UV plus solar-event hardening together make a stronger case, and ideology explains why the pattern persisted. Upper surfaces staying useful for solar, industry and infrastructure matches the "solar farm lid."
- **Flares, kept separate:**
  - *Flares* (X-ray and extreme UV) hit the upper atmosphere within minutes and cause radio blackouts on the sunlit side.
  - *Solar proton events* send energetic particles along magnetic field lines toward the poles, where they produce nitrogen oxides that destroy ozone, mostly in the upper stratosphere and mesosphere. Large events cause measurable, temporary ozone dips lasting weeks to months, strongest at high latitudes and in polar winter. They add radiation dose for high-altitude flight and space crews.
  - *Coronal mass ejections* cause geomagnetic storms, which induce currents in long conductors: grid transformer damage, pipeline corrosion, satellite drag. The 1989 Quebec blackout is the standard example.
  - None of these scorches the surface. On the ground they are periodic engineering and forecasting problems.
- **Source check.** No zip, Gemini or design-note file mentions ozone, CFCs, the Montreal Protocol, UV exposure, domes, or solar flares. "Ozone" appears in the Gemini chat only as the smell from a railgun discharge (line 204) and a superconductor note (line 500). "UV" appears only in the E-164 chemistry joke (904). "Flares" in the design notes means handheld signal flares or lens flare. So the ozone, flare and downward-building material is entirely new and marked `[Proposal]`.

## Layout compatibility

- Consistent: the undercity below a solar farm lid (`ch2-lost75.md`), subways (`ch0-japan.md` 140), ventilation shafts in a superstructure (`bossfight_general_1.md` 5), underground cavern signatures (`ch3-redline-general.md` 7).
- Tension to watch: the megastructures are also described as vertical and upward. Tokyo is an X-Seed-scale lattice (`ch0-japan.md` 142), China has "overbuilt and vertical" hive sections (`ch4-long-march.md` 5), and Chapter 5 is an extremely vertical climb up the space elevator (`ch5-iris-climb.md` 5). The draft handles this by saying habitation moved down and inward while height stayed in use for structure, infrastructure and transit. If "down, not up" is meant literally, those vertical chapters need a look.
- The undercity is "wet" and "dripping." That suits lower levels, but it is decay, and the draft keeps it as neglect rather than design.

## Contradictions and open questions

1. **When Britain fell (resolved).** British weapon smuggling to Dixie exposed in year 5 (1865) of ACW1 lights the fuse; Britain collapses late in Victoria's reign when she is old and slipping (1890s, Victoria reigned 1837–1901).
2. **War names.** "first great war" (2278), "great war" (2516), "second great war" (1021), and "a ww2 like war ... about authoritarian comunism" (2518). It is unclear whether the second great war is the communism war.
3. **Great War trigger.** Victorian betrayal during ACW1 vs. "anti Victorian intended alliances getting wrapped up into themselves" (2516). These can coexist if the betrayal is the cause and the alliance tangle is the trigger, but that is an interpretation.
4. **"1929 attempted montdale coup"** (2550). Unclear reference. The real Business Plot was 1933–34. Left as `[TBD]`.
5. **"Lost 75 years"** (`04-world-enyo.md` 4) reads as a span of 75 years, but no dates are given anywhere. Enyo's "Lost 75 + ~50 years settlement" suggests the setting is at least about fifty years after the Lost 75.
6. **Genetic panic.** The cat-people origin is tied to a "genetic panic/crash-fix era." If the Lost 75 becomes plain neglect, decide whether a "panic" still fits, or what the panic was about.
7. **Climate collapse.** "a brief collapse happens and is averted rapidly" (2612). Date and severity unknown. Keep it brief so it does not drift back toward apocalypse.
8. **Ideology.** No source names an ideology tied to megastructure living. The draft describes competing readings (progress and resilience vs. retreat and indifference) without naming movements.
9. **Setting year.** Fashion notes say "~2040s+" (`03-catgirl-biology-culture.md`), and the 2135 citation is a joke. Present year is not fixed.

## Optional framings for the reworked Lost 75

1. **Deferred maintenance.** The lower tiers were built during the downward expansion and then handed to agencies that never got the budget to keep them up. The Lost 75 is the stretch of underfunding, and the wet decay is what deferred maintenance looks like after decades.
2. **Jurisdictional orphan.** Lower districts ended up split across city, corporate and utility jurisdictions, each assuming another was responsible. Nobody memory-holed them on purpose; they fell between ledgers.
3. **Out of sight, out of the statistics.** As prestige and investment moved to shielded upper tiers and off-world projects, lower-tier residents dropped out of planning priorities and official counts. They kept living there, and the period is "lost" only from the official record.

All three are proposals. Each keeps the civilians who never left and the "lived place, not a sewer hat" principle.

## Confirmed follow-ups

- **Taiwan (confirmed).** In-universe Taiwan remains **owned by Japan following a complete genocide**. It is not independent and was not returned to China. `history.md` now states this directly after the Second Great War account and in the present-day conflict paragraph, and the open decision that asked whether Japan held Taiwan continuously into the present has been closed.
- **North and South China (confirmed).** During or after the Second Great War, fractured China consolidates into **North China** and **South China**. This replaces the standalone "loose, heavily factionalized Republic" outcome: the Republic is now described as consolidated into those two halves, still loose, factionalized and plagued by infighting. Later locked: they are de facto two separate states in a hostile mutual cold-war standoff (see Part 8).

### Dec 25, 2026 (in progress — additional factions and lore still to come)

- **American multi-party map (locked).** Republicans (Lincoln's party, Original 13), Business / "Carnegie" party (Original 13 industrialists), Farmer-Labor (Marx-influenced democratic socialists / co-ops; Midwest plus Appalachia and parts of the rural South / Bible Belt), Nationalist / religious-right bloc (ex-Dixie), frontier libertarians (Nevada and the desert West), and further-left / syndicalist Cascadia (including Oregon). Isolationist-leaning US still trades across the Pacific with industrial China/Guangdong.
- **Dixie persistence (locked).** Viewed as monstrous after allying with Victoria and running desperate ACW1 forced-labor atrocities, Dixie survives via simmering backlash, entryism, and institutional capture across parts of the Bible Belt, Texas, and Oklahoma, quietly allying with the Carnegie party into the kleptocracy and ACW2.
- **Japan Three Suns (locked).** Two americium bombs plus a third, much larger plutonium bomb struck ultranationalist Japan in the Second Great War, yielding the in-game **Three Suns** flag (`ui/factions/flags/three-suns-flag-final.*`).
- **Revolution of 3 Armies (locked).** Three-way Russian "civil war lite" between the Black Army (fascist-tsarist), White Army, and Red Army. Cross-Pacific collaboration among industrial/authcom China, Far-East Russia, and Cascadia crushes the White and Black armies; the Red Army then hardens into authoritarian communism, blindsiding Cascadia (draft general quote: *"Those fucks betrayed us. God damnit."*).
- **Eastern Europe / Prussia / post-GW2 Germany (locked).** Austria-Hungary is carved up ("sawed in half") between Prussia and the Ottoman Empire. Prussia hits Russia hard in the Second Great War before being weakened and losing, afterward switching to red and gold on black while keeping the tongueless Prussian eagle silhouette (`ui/factions/flags/prussia-flag-final.*` → `ui/factions/flags/germany-postgw2-flag-final.*`).
- **Flag assets and parked concepts (merged in PR #3).** All finalized SVGs/PNGs sit under `ui/factions/flags/`. Parked in `ui/factions/flags/concepts/`: two swordless concepts for an unnamed ultra-visionary socialist faction (`uvsoc-obsidian-monument`, `uvsoc-icebreaker-bulkhead`), plus `saved-shattered-sun-recycle.png` and `saved-black-monolith-recycle.png`. Planned seeds not yet drawn: higher-saturation Cascadia mech-livery alt; Communist China gear-and-sword motif.
- **Still open / continuing.** Africa regional winners, Ottomans/Dixie/other faction flags, exact war dates, and the Imperial Japan → JDF transition remain open.

### Dec 25, 2026 (Part 2 — afternoon)

- **Victoria flag (locked).** G2-B, the **"Arsenic Widow"**: jet-black mourning silk, gilt filigree saltire with St. Patrick's red saltire omitted, crimson cross, gilt flame sunburst, Scheele's-green Gothic vesica window, and a pierced veiled queen silhouette. Added as `ui/factions/flags/victoria-flag-final.{svg,png}`.
- **Victoria and the British Isles (locked).** In-universe, Victoria poisoned Prince Albert with a strange poison and ran Britain as an aggressive, expansionist world-conquest autocracy. Her ideology is named in-universe **Victorianism** rather than by the anachronistic outside label; `history.md` now uses that name for her. Under her rule Wales was devastated, and Ireland and Scotland were largely taken over and crushed. After the 1890s collapse came an uncomfortable interregnum, then a far less insane successor eventually took both Great Britain and Ireland along with the remaining population.
- **Africa (locked).** Britain's collapse cut the Scramble short before its peak: Ethiopia became the Horn's heavyweight after Adwa (1896), Egypt won early independence by playing France against the surviving Ottomans, and Sokoto and Ashanti outlasted Britain. Leopold's Congo Free State ended and Belgium reformed as in real history; Prussia seized the Congo in the Second Great War for copper and Katanga/Shinkolobwe uranium, substantially less brutal than Leopold but still somewhat exploitative. The Boer republics lost out, and a French presence in the south persisted before later decolonization. Late in the twentieth century, surviving reformers—especially Thomas Sankara, in power much longer, alongside contemporaries such as Khama, Nkrumah, Nyerere or Lumumba—bridge post-war recovery to an equatorial space elevator built by an African nation.
- **Italy (locked).** No Mussolini fascism. Italy stays a constitutional monarchy functioning as a Social Democratic republic with reforms.
- **Still open.** Exact space elevator anchor; Sudan's details; Ottomans, Dixie and remaining faction flags.

### Dec 25, 2026 (Part 3 — W-axis doc and Victorianism)

- **New doc.** Added `w-axis-and-fractal-drive.md`: the four-dimensional universe and W-axis (dark matter as off-axis hydrogen and antimatter), W-axis propagation of the strong force and element 164, how the fractal drive uses off-axis fusion plasma, its logarithmic multiplier and the third-lever W-rotation control with a radial energy-gap meter, and the campaign and multiplayer progression.
- **Outdated one-liner removed.** In `history.md` section 8, the old fractal drive physics description ("pushing fusion plasma slightly off the ordinary three spatial dimensions along a fourth") was removed and replaced with a pointer to `w-axis-and-fractal-drive.md`. The plot is unchanged: blacksite origin, copies leak after the campaign, Proxima about a year away by superluminal travel.
- **Victorianism.** The in-universe name for Victoria's ideology is **Victorianism** (our timeline's equivalent of fascism), replacing the earlier placeholder spelling in `history.md` and these notes.

### Dec 26–27, 2026 (Part 4 — Post-GW2 Cold War, Space Race, and 2167 timeline)

- **Campaign era (locked).** The campaign takes place around **2167**, more than a century after the 2030s climate/ACW2 era and about fifty years after Enyo's settlement in the ~2110s. The multiplayer full war follows about two years later, around **2169**.
- **Lost 75 replaced by deferred maintenance (locked).** The "Lost 75 / memory-holed decades" framing is removed from `history.md`, `04-world-enyo.md`, and the Chapter 2 line of `01-campaign-spine.md`. The Ch2 undercity and wet industrial sub-levels are simply the result of decades of deferred government maintenance: solar farm lids and new layers were slapped straight over neglected old cities rather than maintained or demolished, and the civilians never left. The Chapter 2 heading still reads "Lost 75 + solar farm" because the rest of the locked spine was left untouched. Older notes above that quote the Lost 75 wording are kept as history of the draft.
- **Revolution of 3 Armies and Russia's arc (locked).** In the three-way civil war the **White Army** was defeated first and folded into the **Black Army** (fascist-tsarist). Cross-Pacific collaboration among industrial/authcom China, Far-East Russia, and Cascadia crushed the combined Black/White bloc, and the victorious Red Army hardened into authoritarian communism, alienating Cascadia. In GW2, authcom Russia was battered by **Prussia** in the west (before Prussia was worn down and lost) and lost sections of **Eastern Russia** to **North China**. After the US nuclear monopoly broke and **China** cracked implosion nukes, battered Russia panicked into a paranoid **nuclear hermit-kingdom** behind a scrappy deterrent.
- **Implosion-only nukes (locked).** Hypersteel's uranium is much calmer and longer-lived (`periodic-table.md`), so gun-type/cannon-type bombs do not work; every nuke needs **implosion** (explosive lenses + criticality). The **US** was ironically allied with **both Chinas** in GW2. After the three bombs on Imperial Japan (two americium, one larger plutonium), the US held a **~6+ year nuclear monopoly**. China cracked implosion nukes next, then panicked Russia.
- **Post-GW2 Japan and the Chinas (locked).** **Japan** was normalized much as in real life into modern Japan with the **JDF**, keeping Taiwan and the Three Suns flag. **North China** stayed more authoritarian/authcom and holds sections of Eastern Russia. **South China** moderated after Japan's defeat into a less authoritarian, socially conservative, semi-capitalist state and stayed loosely non-aligned in the Cold War out of exhaustion with major wars. They are distinct political systems, neither simply evil. **Both have nukes** and neither wants to use them, leaving a permanent awkward standoff, with the Yangtze Merchant Syndicate still operating between them.
- **Cold War, Space Race, Enyo discovery, equator boom (locked).** The Cold War and Space Race rivals were the **USA and North China**, with Russia sidelined and South China loosely non-aligned. US launches were sited in **Texas** rather than Florida because of Floridian white nationalism. Probes and telescopes around Venus and Mars showed Venus was useless, Mars was dead, and Mars's binary twin **Enyo** had life and a breathable atmosphere. The Space Race stayed intense through the 1980s, then cooled before the climate-collapse era into dividing up equatorial launch infrastructure, with non-equatorial countries negotiating smaller shares. Around **2010**, African states saw they could become a spaceport hub, and semi-capitalist **South China** invested to collaborate and profit with them, eventually getting the equatorial spaceport and elevator working. The **EU** and **both Chinas** joined the US/Texas and Africa in a multipolar orbital boom.
- **ACW2 (locked).** Straightforward but miserable: the secular/libertarian/Cascadia coalition crushed the Nationalist/ex-Dixie + Carnegie alliance with some help from America's former allies, after a long slog, and the US came out better off.
- **Still open.** `[Needs more detail: 1970–2010]`; the 2167 campaign spark and who owns the McMurdo fractal-drive blacksite; whether North and South China are separate states or rival halves; Sudan; Spain and Portugal; remaining faction flags; exact war dates.

### Dec 27, 2026 (Part 5 — 2020s–2110s tech explosion, recovery, megastructures, Moon & Enyo)

- **2020s, 4D space (locked).** A CERN-like collider agency discovered particle W-jittering. Public science built Alcubierre-style drives and stalled, reasonably assuming full atom rotation along W without shearing needed impossible energy, unaware that partial rotations work. A secret US military project, potentially with South China as a retaining ally, made real progress on partial rotations, but was lost and buried when the ozone layer failed completely and a major ice shelf broke off shortly afterward. Recorded in `history.md` section 9 and as a discovery subsection in `w-axis-and-fractal-drive.md`; it sets up the later McMurdo blacksite fractal drive.
- **2030s computing and AI (locked).** A good 2030s laptop roughly equals a real-world powerful desktop; most devices run a RISC-like architecture with out-of-order and asynchronous parallel extensions. Consumer molecular biology simulations became doable, starting a biochemistry explosion after decades of slow work. AI arrived much as in our world, had a capability explosion and an AI panic that did not go bad, and was repeatedly upgraded.
- **~2040 silicon limit and collapse (locked).** Silicon hit its limits around 2040, which mattered little because of the climate/ozone collapse. Biotech surged before and during the collapse: bioreactor rations that were tasty and nutritionally complete without sun (end of hunger), then fixing human disorders, then a super-soldier concept.
- **~2060 sapient AI (locked).** Repeatedly upgraded AI crossed into sapient AI around 2060 during the climate collapse, becoming part of society without an apocalypse.
- **2065+ Felinis (locked).** The biotech / super-soldier pipeline turned sharply into Felinis (cat-people) tinkering from 2065+. Section 7 of `history.md` now dates the start of that work; the Dr. Arash Yaghobi / "Yakub" repair and civil-rights lore is unchanged.
- **Recovery era (locked).** Nanobots arrived during the recovery era (~2070s–2100s) alongside major biosphere changes and engineered flora such as UV-adapted purple trees. Bioprinters matured around ~2100, just ahead of Enyo's ~2110s settlement.
- **Long peace and megastructures (locked).** Aside from ACW2 and isolationist Russia periodically collapsing and scrambling to modernize, the century-plus after GW2 had very few major wars. The recovery and post-recovery era was mostly uneventful in wars and politics; it was about building huge things, and most megastructures were built then.
- **Moon treaty (locked).** Anyone can build a base; land can only be claimed if directly occupied or fenced in; no power may own more than 10% of the Moon; 10% is left entirely as is. Added to `history.md` section 8.
- **Enyo continent split (locked).** Messier than the Moon. A Euro-Med EU-like treaty bloc (Germany/Prussia, France, Spain, Portugal, Morocco, Poland, and potentially the Ottomans) takes one continent; North China tries to claim the same continent America and South China want. Isolationist Russia is quietly collapsing again. Noted briefly in `04-world-enyo.md` along with ~2100 bioprinters feeding Enyo's public reprint infrastructure. Enyo's physics, ecology and ending notes are unchanged.
- **Still open.** `[Needs more detail: 1970–2010]`; the Enyo continent map; the 2167 campaign spark and who owns the McMurdo fractal-drive blacksite (buried site or later restart); whether South China was in the secret partial-rotation project; Sudan; Spain and Portugal; remaining faction flags.

### Dec 27, 2026 (Part 6 — Valkarie defection, Tokyo third sun, North China–Russia alliance & ~2030 CNT space elevator)

- **Valkarie (locked).** Valkarie is **South Chinese** and **defected to North China** for power and money. This keeps South China cleanly US-aligned while explaining her crass, liberal, high-tech ace / project-manager background. Her arc now carries the theme: **you betrayed yourself and your people for power and money, and you've ended up with nothing**, leaving her on Enyo with nothing except the one rival who actually matched her. Added to `02-characters.md`; her biology, voice, what moves her, and influences are unchanged.
- **Campaign spine (locked).** Chapter 0 now says the attacking Chinese forces are from the **North China–Russia alliance**. Chapter 6 adds Ryko's line **"WELCOME THE FOURTH SUN"** right before the mutual nuke, a callback to Japan's Three Suns. The rest of the locked spine is untouched.
- **Tokyo and the Three Suns (locked).** The third, larger plutonium bomb of the Second Great War **hit Tokyo**, the only way ultranationalist Imperial Japan finally stopped: *"the sun emperor doesn't bow,"* before being struck by three hotter suns. The **Three Suns** flag began as a humiliation, then over generations mutated into a stubborn pride that it took three suns, while modern Japanese still reject the Imperial regime's wartime atrocities.
- **Japan's reformation and South China (locked).** Japan's post-GW2 reformation was carried out jointly by the **US and South China**, neither of which liked Japan at first. That pulled **South China** into being **America-aligned** in trade and slightly culturally.
- **North China–Russia alliance (locked).** **North China and Russia** formed a weird **EU-like alliance**, a tightly integrated bloc without formally fusing into one country. It gave Russia a modernization lifeline and became the rival Eurasian bloc facing Japan (US/South China-aligned) in 2167. `[TBD]` The date the alliance formed is not set.
- **Two-phase settlement and the ~2030 space elevator (locked).** Matching `04-world-enyo.md`: from the **201x** era onward, Enyo and Mars held only small permanent **explorer/astronaut outposts**. Actual **colonization** began only after the first **equatorial space elevator** was completed around **~2030**, anchored in **Africa** and built as a multinational collaboration with **South China and the US**. Its cables are **6 cm carbon-nanotube (CNT) chain links**, so crews can safely replace damaged sections without unchaining the elevator. `history.md` section 8 now describes the two phases, and the campaign-era line no longer calls the climate era "2030s"; the collapse is placed around **2040–2060**. The ~2110s remain the Enyo continent division.
- **Still open.** `[Needs more detail: 1970–2010]`; the 2167 campaign spark and who owns the McMurdo fractal-drive blacksite (buried site or later restart); whether South China was in the secret partial-rotation project; when the North China–Russia alliance formed; whether North and South China are separate states or rival halves; Sudan; the exact African elevator site; Spain and Portugal; remaining faction flags.

### Dec 27, 2026 (Part 7 — Chapter 5 Iris space elevator)

- **Iris (locked).** Chapter 5's **Iris** space elevator is the **North China–Russia alliance's** own later-built **equatorial sea-platform megastructure**, moored in international waters. It is not in South China, which is a separate, US/Japan-aligned state, and a passive space elevator tether requires the equator. Because North China–Russia's space industry was behind, it had no equatorial territory, and it was shut out of the ~2030 African elevator built with South China and the US, it built a harsher, heavily armored, industrial sea-rig anchor at sea during the megastructure boom. Chapter 5's vertical ribbon climb is unchanged. Recorded in `01-campaign-spine.md` and as one line in `history.md`'s megastructure-boom paragraph; the earlier open question of whether Iris was the original ~2030 African elevator or a newer one is closed.

### Dec 27, 2026 (Part 8 — North/South China cold-war standoff and the 2167 war spark)

- **North and South China standoff (locked).** North China and South China are de facto two separate states, locked in a hostile mutual cold-war standoff in which both sides effectively want nothing to do with each other. Neither side wants to use strategic nuclear weapons, because that would end the world. That deterrence creates the classic MAD dynamic: everything short of strategic nukes—proxy strikes, black-ops raids, and conventional or mech clashes—is treated as fair game. Recorded in `history.md` (the Second Great War split and the post-war standoff paragraph) and in the campaign context of `01-campaign-spine.md`. The open question of whether they are separate states or rival halves is closed.
- **2167 war spark (locked).** **Valkarie singlehandedly sets the 2167 war off**, shattering that standoff for her own power grab and kicking off the shooting war, which escalates into the ~2169 full war of multiplayer. Recorded in `02-characters.md` (Valkarie), the campaign context of `01-campaign-spine.md`, and the campaign-era paragraph of `history.md`. The question of what sets off the 2167 fighting is closed.
- **Still open.** Who owns the McMurdo fractal-drive blacksite (buried site or later restart); `[Needs more detail: 1970–2010]`; whether South China was in the secret partial-rotation project; when the North China–Russia alliance formed; Sudan; the exact African elevator site; Spain and Portugal; remaining faction flags.

### Dec 27, 2026 (Part 9 — Eurasia and Middle East factions in the modern era)

- **Neotsarist Russia (locked).** By the modern/campaign era, **Russia** has become **neotsarist**: it claims to be an anti-communist state while functioning in practice as a weakly fascistic strongman state. Added to the "North China and Russia" paragraph of `history.md`.
- **Oligarchic North China (locked).** Life in **North China** is genuinely bleak for the average person. It still insists on "real vanguard" authoritarian-communist rhetoric while functioning in practice as a hollow oligarchy. That shared hollowness makes its weird EU-like alliance with neotsarist Russia workable as an alliance of two strongman/oligarchic blocs. Added to the same paragraph of `history.md`.
- **Ottomans and Zoroastrian Iran (locked).** The **Ottomans** are relatively more liberal than the far more right-leaning neighboring Arab states. **Iran** remains majority **Zoroastrian**, its most common religion, with smaller Muslim and atheist populations, and is **Ottoman-aligned**. Other smaller regional states exist alongside them. Added to `history.md` section 3 as a modern Middle East paragraph, after the existing non-aligned history.
- **Arab states, background and multiplayer only (locked).** The right-leaning Arab states resemble modern Sharia-based governments. They are barely relevant to the main campaign and rarely mentioned, touching the setting mainly as minor multiplayer background through alliances of convenience and oil/mineral extraction deals with the North China–neotsarist Russia bloc. Added to the same section 3 paragraph.
- **Still open.** Who owns the McMurdo fractal-drive blacksite (buried site or later restart); `[Needs more detail: 1970–2010]`; whether South China was in the secret partial-rotation project; when the North China–Russia alliance formed; Sudan; the exact African elevator site; Spain and Portugal; remaining faction flags.

### Dec 27, 2026 (Part 10 — Contested African spaceport, Brazil's equatorial spaceport, and Africa's religious geography)

- **Contested African spaceport and Brazil (locked).** Because the African equatorial spaceport became such a large strategic asset, the major blocs heavily contested influence over it. Seeing that, **Brazil** realized it sits right on the equator too and built its own equatorial spaceport to profit from the same boom. Added to the "Equator boom" paragraph of `history.md` section 8.
- **Africa's religious geography (locked).** Like the real world, Africa is broadly Christian on average across much of the continent, except in the central rainforest belt and parts of the south, alongside the surviving northern states. Added as a short "Religion" paragraph in `history.md` section 2, after "Southern Africa."
- **Still open.** Far-right election interference in Africa is raised but not worked out. Who owns the McMurdo fractal-drive blacksite (buried site or later restart); `[Needs more detail: 1970–2010]`; whether South China was in the secret partial-rotation project; when the North China–Russia alliance formed; Sudan; the exact African elevator site; Spain and Portugal; remaining faction flags.

### Dec 27, 2026 (Part 11 — Space elevator latitude rule and Azerbaijan's small spaceport)

- **Space elevator latitude rule (locked).** Space elevators must be anchored within **±5° of the equator**. Added to the "Equator boom" paragraph of `history.md` section 8.
- **Azerbaijan's small spaceport (locked).** In the two-year window between the fractal-drive leak after the 2167 campaign and the ~2169 full war, **Azerbaijan**, which sits well outside the ±5° equatorial elevator band, put up a small regular (conventional) spaceport. Added to the campaign-era paragraph of `history.md` section 8.
- **Still open.** Far-right election interference in Africa is raised but not worked out. Who owns the McMurdo fractal-drive blacksite (buried site or later restart); `[Needs more detail: 1970–2010]`; whether South China was in the secret partial-rotation project; when the North China–Russia alliance formed; Sudan; the exact African elevator site; Spain and Portugal; remaining faction flags.

### Dec 27, 2026 (Part 12 — Collapse era and the 215x campaign window)

- **Campaign window (locked).** The campaign is set in the **215x** instead of around 2167. The multiplayer full war follows about two years later, and **Azerbaijan's** small regular spaceport is built in that two-year gap between the post-campaign fractal-drive leak and the full war. Live references in `history.md`, `01-campaign-spine.md` and `02-characters.md` now say 215x; `04-world-enyo.md` did not cite 2167. Earlier dated entries above that say 2167 or ~2169 are kept as historical log.
- **Collapse-era African space elevator (locked).** The first African equatorial space elevator, built with South China and the US with **6 cm CNT chain links**, moves from ~2030 to the **2040–2060 collapse era (~2045–2050)**. Its driving emergency was hoisting massive **orbital mirrors / sunshades** to help cool and stabilize Earth during the eco-collapse. Once built, it stayed up and enabled mass Enyo colonization leading into the 2110s continent split. Recorded as a new paragraph in `history.md` section 9; the "Equator boom" paragraph of section 8 now points forward to it, and the Enyo colonization line in section 8 and the Iris notes in section 9 and `01-campaign-spine.md` use ~2045–2050.
- **Collapse-era Europe + Prussia compact (locked).** During the 2040–2060 collapse, Europe joined together with **Prussia** in a tight UN/EU-style compact specifically **"to avoid yet another fall into fascism"** under climate stress. The compact carried forward into the Euro-Med treaty bloc on Enyo. Added to `history.md` section 9.
- **Collapse-era apocalyptic desert factions (locked).** During the 60°C eco-collapse, hardline apocalyptic factions in the hottest arid belts treated the catastrophe as divine punishment and attempted sectarian expansion, slavery and genocide. They were crushed by broken supply lines in the extreme heat, by regional neighbors including Ethiopia, the Ottomans and Iran, and by a nuclear strike **hidden inside an asteroid** and played off as a natural bolide impact. The disguise both avoided openly breaking the nuclear taboo and triggering proliferation and conveniently kicked up sun-blocking dust that helped cool Earth. The factions read the strike as a "falling star" omen, which shattered their morale before radiation finished them, and the surviving hardline Arab states were left sidelined into marginal multiplayer resource deals. Added to `history.md` section 9, with a one-line pointer in the modern Middle East paragraph of section 3.
- **Still open.** Far-right election interference in Africa is raised but not worked out. Who owns the McMurdo fractal-drive blacksite (buried site or later restart); `[Needs more detail: 1970–2010]`; whether South China was in the secret partial-rotation project; when the North China–Russia alliance formed; Sudan; the exact African elevator site; Spain and Portugal; remaining faction flags.

### Dec 27, 2026 (Part 13 — UV wonder-plant, recovery, Europa, McMurdo and closed questions)

- **Collapse-era megastructures and UV wonder-plant (locked).** Megastructures also grew during the collapse era, alongside Middle East conflicts that amounted to nothing. The eco-collapse was ultimately solved in large part by an engineered, fast-growing, heat-loving **UV-feeding carbon-sequestering plant**, regarded as a wonder of the world. It grew in a ring around the equator, feeding on the raw UV from the broken ozone layer, and died out on its own once the ozone healed. It left equatorial formations resembling a mix of **glass sponges, kudzu and redwoods**. Added to `history.md` section 9. The section 5 "brief collapse" paragraph, which described equatorial GM kudzu-like plants, now points to the 2040–2060 collapse and this plant, and the section 5 ozone paragraph now notes that the ozone layer later healed.
- **Equatorial islands, Atlantic and Pacific elevators, Point Nemo (locked).** Automated cutter and harvester machines cut and sank huge swaths of the dead biomass to the seafloor to lock away carbon. In many open stretches the ring collapsed, while remaining mineralized mass became **new artificial islands**, which anchored the **Atlantic and Pacific space elevators** within the ±5° equatorial band. Currents and gyres also piled a **large biomass island at Point Nemo** (~48°S), which is not an elevator site. Added to `history.md` section 9.
- **Recovery era (locked).** A **Svalbard-style seed vault** effort did much of the heavy lifting in restoring the biosphere alongside engineered flora such as purple trees, though **recovery was messy**. Automated machines built **underground megastructures** inside **underground rivers and stable cave structures**, industrialized for sheltered habitation and infrastructure. Added to the recovery-era paragraph of `history.md` section 9.
- **Europa (locked).** The EU and the collapse-era Europe+Prussia compact became known as **Europa**, not to be confused with Jupiter's moon. Noted in `history.md` (section 8 equator boom, section 9 compact, and the 2110s Enyo settlement paragraph) and in `04-world-enyo.md`. The Enyo HTML map was left untouched.
- **2020s partial-rotation project (locked).** The secret 2020s partial-rotation work was **US military only**. The "and potentially South China as a retaining ally" wording is removed from `history.md` section 9 and `w-axis-and-fractal-drive.md`.
- **McMurdo fractal-drive blacksite (locked).** The later McMurdo fractal-drive blacksite in Chapter 1 is owned and run by the **US and Japan**, with slight collaboration from **Europa's** particle accelerators. Recorded in `history.md` section 9, `w-axis-and-fractal-drive.md` and the Chapter 1 section of `01-campaign-spine.md`.
- **Far-right election interference (locked as background).** Far-right election interference is a recurring background cause of instability, but it is not very relevant to the main campaign. Added as a short note at the end of `history.md` section 9.
- **Closed questions.** `[Needs more detail: 1970–2010]` is removed from `history.md` section 8 and the open-decisions list, since 1970–2010 is good as-is. The McMurdo blacksite owner, the South China partial-rotation question and far-right election interference are closed. The climate-collapse open-decision bullet is removed, since the collapse era is now filled in.
- **Still open (minor).** Whether the McMurdo blacksite is the buried 2020s site itself or a later restart was not settled; when the North China–Russia alliance formed; Sudan's fate; the exact African elevator site; how much ground Spain and Portugal kept; remaining faction flags.
- **Orbital mirrors reused after recovery (locked).** Some of the collapse-era **orbital mirrors** remain in use after recovery, largely repurposed to boost **solar farms** and **geothermal-like concentrated thermal heat-gathering systems** by redirecting onto them sunlight that would otherwise hit the North Pole. Added to the ~2045–2050 elevator paragraph of `history.md` section 9.

### Dec 27, 2026 (Part 14 — Engineered recovery flora)

- **Purple trees (locked).** The recovery-era **purple trees** were spliced with heavy UV-blocking **anthocyanin** pigments or ancient **retinal-based** photosynthesis, giving them deep plum and violet canopies that shrugged off post-collapse ultraviolet where standard green saplings fried.
- **Salt-sweating coastal mangroves (locked).** Cranked-up halophytes planted along coastlines drowned by the ice-shelf collapse pump brackish water and crust their leaves in solid white salt crystals, stabilizing flooded ruins, desalinating soil, and leaving frost-white coastal thickets harvested for industrial brine.
- **Heavy-metal "mining weeds" (locked).** Supercharged hyperaccumulator plants were seeded across burned cities and industrial ruins to pull lead, cadmium and ash-toxins into metallic blue-green or rust-streaked stalks; harvester bots mow and smelt them to mine the poison out of the soil.
- **Cloud-seeding kelp and highland lichen (locked).** Engineered coastal kelp mats and mountain moss release **dimethyl sulfide (DMS)** and biological ice-nucleating proteins to restart dead monsoon and rain cycles, leaving parts of the coast in thick, faintly briny fog.
- **Silica "fiberglass" firebreak grasses (locked).** Grasses with cranked-up microscopic **silica needles (phytoliths)** are virtually unburnable in 50–60°C fire seasons and anchor eroding dustbowls, though they are miserable to walk through because the blades shred cheap boots and bare skin like fiberglass.
- All five were added to the recovery-era paragraph of `history.md` section 9.

### Dec 27, 2026 (Part 15 — Collapse toll, hunger, mirror manufacturing and the pace of recovery)

- **Collapse toll and going underground (locked).** People saw the collapse coming early enough that moving underground was the only reason total deaths stayed **under about 20%** of the global population. Most deaths came from cumulative factors—heat and UV, crop shocks, grid and water breakdowns, and displacement—rather than from one acute event. Added as a new "collapse toll and going underground" paragraph in `history.md` section 9.
- **Acute deaths first, then chronic heat stress and hunger (locked).** Acute surface deaths were the first thing curbed by moving underground, but severe chronic heat stress and logistical strain still drove widespread hunger, which was later ended by **South China and its associates and allies** scaling up sunless bioreactor rations, biotech and food supply chains. Added to the same paragraph. The ~2040 paragraph's claim that bioreactors "effectively ended hunger as a supply problem" now says hunger was not actually ended until later in the collapse, so the two do not conflict.
- **North China's mirror manufacturing (locked).** **North China** manufactured a major share of the orbital solar mirror and sunshade hardware hoisted up the emergency equatorial elevator, so both Chinas played distinct, major survival roles during the collapse despite their mutual hostility. Added to the ~2045–2050 elevator paragraph of `history.md` section 9.
- **Amazon dieback and regrowth (locked).** The **Amazon rainforest** fared very poorly through the collapse and had to be painstakingly regrown during recovery. Added to the recovery-era paragraph of `history.md` section 9.
- **Why recovery took ~40 years (locked).** The slow, decades-long recovery was driven by ocean thermal inertia, biological succession (engineered detox and stabilizer flora, then rebuilding soil microbes and insects, then regrowing full forests such as the Amazon), and the 60°C/UV survival bottleneck that kept work slow until sapient AI (~2060) and nanobots (~2070s) scaled up. Added to the recovery-era paragraph of `history.md` section 9.

### Dec 27, 2026 (Part 16 — McMurdo blacksite kept deliberately murky)

- **McMurdo fractal-drive blacksite (locked).** The McMurdo fractal-drive blacksite was a hush-hush advanced physics lab, kept deliberately opaque and poorly understood, so even the player never gets the full picture of it. This closes the minor question of whether it was the original buried 2020s US site reopened or a later restart: that is intentionally left unknown. Added to the 2020s paragraph of `history.md` section 9 and to the Chapter 1 section of `01-campaign-spine.md`.
- **Still open (minor).** When the North China–Russia alliance formed; Sudan's fate; the exact African elevator site; how much ground Spain and Portugal kept; remaining faction flags.

### Dec 27, 2026 (Part 17 — Finalized faction flags)

Seven finalized flag assets added under `ui/factions/flags/` (vector SVG + 2× PNG):

- **Europa.** `europa-flag-final.{svg,png}`: deep UN/European blue field with seven interlocking circles, 12 white radial slice lines running inward from the 12 points where the outer circles meet the innermost ring, with one gold star inset in each of the 12 slices around a gold centre star enclosed by a small white inner hub ring that the slice lines meet, a mix of the UN flag and a one-world flag.
- **South China.** `south-china-flag-final.{svg,png}` (SC-A, locked): deep indigo field with a jade-and-gold hoist stripe, a five-petal icy-white plum blossom (*meihua*) with a vermilion and gold centre, and gold fret corners.
- **North China.** `north-china-flag-final.{svg,png}` (NC-S1, locked): red field with a charcoal hoist bar, a gold cog ring, an icy blade rising through its hub with a gold hilt, a small gold star above, and six pairs of icy-white ribbons split three up and three down across the horizontal center, originating from the cog's outer side teeth behind the emblem, curving in an S-curve until flat, then continuing as flat horizontal bars extending to the sides.
- **Ottomans.** `ottomans-flag-final.{svg,png}` (OT-A1, locked): burgundy field with a teal hoist band filled with a gold Seljuk star-and-diamond lattice, an ivory crescent, and a gold eight-pointed star inside a thin gold ring.
- **USSA (post-ACW2 / American Revolution 2).** `ussa-flag-final.{svg,png}` (USSA-A, locked): 13 alternating blue and red stripes, blue on top and bottom, standing for the original colonies, with a central crimson roundel edged in fine white hairlines directly surrounding a larger blue centre disk holding a spread-out ring of 16 larger white stars, each with one point facing inward, standing for the 16 states that won ACW2 (Texas, Cascadia, California, Iowa, Ohio, Minnesota, New York, etc.), plus a small white compass star in a white ring at the centre.
- **Neo-Dixie.** `neodixie-flag-final.{svg,png}`: lengthened 2:1 pointed-fly guidon on a deep blue field, with a gold Latin cross in a white medallion framed by a thicker open gold rim that flows into a horizontal white centre stripe edged in gold, 9 red stars along that stripe, and 3 bold red forward chevrons pointing to the fly.
- **Cascadia mech-livery alt.** `cascadia-flag-mech-livery-alt.{svg,png}`: higher-saturation mech-livery variant of the Cascadia flag with punchier blue and green and high-contrast livery stripes.
- **Brazil.** `brazil-flag-final.{svg,png}` (BR-R2, locked): classic Brazilian flag preserved intact (green field, yellow diamond, blue celestial globe with "ORDEM E PROGRESSO" band and constellations) with a tapered white ascent arc sweeping up-right through the centre to a crisp blue-outlined white rocket breaking out past the upper-right rim of the globe into the yellow diamond (nodding to Brazil's equatorial spaceport).
- **Borea.** `borea-flag-final.{svg,png}` (locked): crimson field (`#B81A22`) with BO-1's 3-peak mountain (tall centre peak and two symmetrical flanking peaks) expanded to span the full width along the bottom edge and flattened to pure white (`#FFFFFF`), crossed cobalt-blue (`#1D56B0`) AK-style rifles with crisp white outlines opposing at 45° in a clean 90° X, and an upright Southern Cross of five little white 8-tooth gears (smaller Epsilon Crucis) in the upper-left sky, with faint pale-blue (`#8AB4F8`) constellation hairlines linking Gamma–Alpha and Beta–Delta behind the gears.
- **India.** `india-flag-final.{svg,png}` (locked): the real Indian tricolour, three equal horizontal bands of saffron (`#FF9933`), white (`#FFFFFF`) and green (`#138808`), with the authentic 24-spoke Ashoka Chakra and its 24 inner-rim beads in pure black (`#000000`) instead of navy blue, sized from the official construction sheet (diameter 92.5% of the white band) and kept circular on the 5:3 canvas.
- **Remaining faction flags (closed).** The open item "remaining faction flags" is now closed.
- **Still open (minor).** When the North China–Russia alliance formed; Sudan's fate; the exact African elevator site; how much ground Spain and Portugal kept.
