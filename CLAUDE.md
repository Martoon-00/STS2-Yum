# Read access

Reading (not writing) is pre-authorized, without asking first, across:
- this repo
- `../spire-codex` (base-game reference, see below)
- `../STS2-Buu` (https://github.com/harsh2204/STS2-Buu, another mod, useful for comparing
  conventions; optional, do without it if it's missing)
- `~/.nuget/packages` (NuGet cache, incl. `alchyr.sts2.baselib`/`alchyr.sts2.modanalyzers`)
- `decompiled-deps/` (gitignored, this repo — decompiled source for third-party/SDK
  DLLs that ship compiled-only and aren't covered by `../spire-codex`: `BaseLib`
  (the `Alchyr.Sts2.BaseLib` mod SDK — e.g. `CustomCardModel`), `ModAnalyzers`
  (`Alchyr.Sts2.ModAnalyzers`), and `SmartFormat`/`SmartFormat.ZString` (the
  templating library `DynamicVar`'s `{Var:formatter:args}` description syntax is
  built on). See `decompiled-deps/README.md` for what's there and how to regenerate/
  extend it. Check here before reasoning about *how* a `{Var:formatter:...}` string
  actually gets evaluated, or what a BaseLib/`CustomCardModel` helper actually does —
  don't guess at SDK/formatter internals from usage patterns alone when the real
  source is sitting right there. If the folder is missing and you need it, ask the user, then
  recreate it with `ilspycmd`: `BaseLib.dll` and `Sts2ModAnalyzers.dll` are in the NuGet
  packages above, `SmartFormat*.dll` in the game's data folder (`Sts2DataDir` in
  `Sts2PathDiscovery.props`).

Writes should still stay scoped to this repo unless explicitly asked otherwise.

# Base-game reference: `../spire-codex`

Look things up here before writing from memory or guessing. Everything below is under
`../spire-codex/extraction/`:

| Need | Where |
|---|---|
| Existing game code: how a card, power, command or hook works | `decompiled/` |
| Card, power and tooltip wording, in every language | `raw/localization/<lang>/` |
| Card portraits | `raw/images/packed/card_portraits/` |
| Other images, such as icons | `raw/images/` |

`extraction/` is generated from the local game install and is not in that repo's git, so a
fresh clone lacks it. If `../spire-codex` or its `extraction/` is missing, ask the user before
cloning https://github.com/ptrlrd/spire-codex next to this repo or running the extraction.
Once they agree, follow "Extracting Game Files" in its `README.md`. It needs GDRE Tools and
`ilspycmd`; ask before installing them.

The extraction can lag behind the installed game. If the build disagrees with it, tell the user
it may need regenerating.

# Build setup

When the user asks to set up the build, or a build fails because setup is missing, do these steps
for them. Ask before installing anything.

1. Check for the [.NET 9 SDK](https://dotnet.microsoft.com/download) and for one of these engines:
   - [MegaDot](https://megadot.megacrit.com/), the game developer's Godot build. Its `--version`
     should match the version string inside the game's executable, which looks like
     `4.x.y.m.N.mono.custom_build` (search the binary for `mono.custom_build`).
   - [Godot](https://godotengine.org/download/archive/), .NET edition, of the version given by
     `Godot.NET.Sdk/<version>` in the first line of `Yum.csproj`.
2. Create `Directory.Build.props` (gitignored) in the repo root. `Sts2Path` is only needed if the
   game isn't in the default Steam folder, see `Sts2PathDiscovery.props`:

   ```xml
   <Project>
       <PropertyGroup>
           <GodotPath>/path/to/godot</GodotPath>
           <Sts2Path>/path/to/Slay the Spire 2</Sts2Path>
       </PropertyGroup>
   </Project>
   ```

`dotnet publish` then builds the mod and installs it, including images and texts, into the game's
`mods` folder. `dotnet publish` also imports new images, so Godot doesn't need to be run
separately. The first run in a fresh clone may fail with `Failed to load project assembly`; run it
again.

# Adding a card

Every added card needs all of these settled before you write its code:

- name, in both English and Russian
- character (or colorless)
- cost
- type
- rarity
- effect
- upgrade
- designer, credited on the card through `DesignCredit` (for a new designer, add a property there)

If the user leaves any of them out, don't fill the gap silently: ask, suggesting a sensible value
where you can, and agree on it with them. Also tell them if a base-game card already has the same
effect or a similar name.

The card also needs its images: a portrait, plus an icon for each new power it introduces. If the
user didn't supply them, start helping with the image-generation prompt for each, beginning with
the theme alternatives, as described in "Art style for generated images" below. Missing images
don't have to hold up the code: point `PortraitPath` at the future file, and the card shows up
without a picture. The card isn't finished until they are in place.

# Card portrait image size

Card portraits should use a **25:19 aspect ratio** (width:height), e.g. 1000x760,
500x380, 1438x1093 — all equivalent. This ratio comes from the base game's native
card portraits (`../spire-codex`, `card_portraits/*/*.png`, predominantly 1000x760)
and holds in `../STS2-Buu` too (500x380, exactly half-scale). Raw pixel dimensions
differ between those two repos and within this repo itself (existing files here range
from ~100px to ~1440px wide) — don't treat any single file's size here as the
mandated standard, only the aspect ratio is the actual convention. When resizing/
generating art, preserve 25:19; picking an absolute resolution within that ratio is
a free choice unless told otherwise.

If an *existing* portrait needs correcting to fit 25:19 (i.e. it's an already-supplied
image, not one being newly generated), don't just pick a strategy and crop it — ask
the user first how they want it corrected (crop vs. pad/letterbox vs. re-generate,
etc.), and if cropping, which side(s) to crop from or whether to crop centered.
Cropping unilaterally risks cutting off the part of the art that matters.

# Power icon image size

Power icons (`Yum/images/powers/*.png`) should be **square (1:1 aspect ratio)**,
i.e. quadratish — not the 25:19 card-portrait ratio. Existing files range widely in
raw resolution (160x160, 256x256, 509x509, 1024x1024) — only the square aspect ratio
is the actual convention, any absolute size within that is a free choice unless told
otherwise.

# Art style for generated images

New card portraits and power icons should blend in with the base game's art. When writing
image-generation prompts, cover every row below:

| Vector | Card portraits | Power icons |
|---|---|---|
| Medium | Bold black ink outlines, flat cel shading with hard edges | Flat icon |
| Detail | Moderate: angular patches of color, no fine texture | Minimal: one object, 2-4 colors |
| Outline | Thin glowing outline on the focal object only | Uniform thick dark outline |
| Composition | One large subject, often cropped, on a diagonal | Centered, fills ~90% of the canvas |
| Background | A few large, flat, angular areas in 2-3 shades of one hue, no scenery | Transparent |
| Lighting | Strong contrast, one glowing accent | One simple highlight |
| Palette | One saturated background hue plus a contrasting accent | Bright, flat |
| Mood | Serious, dramatic | One colorful object, no face unless requested |
| Anatomy | Simplified angular shapes, correct limb and finger counts | - |
| Format | PNG, 25:19, 1000x760 | PNG, 1:1, 256x256 |
| Exclusions | Text, symbols, frame, panels, watermark | Same |

Wording that image generators misread:
- Describe characters by appearance, not by name ("the Silent", "the Regent").
- Ask for a "full-bleed illustration of a single scene", not a "card illustration" (draws a
  card frame) or "comic book art" (draws panels and speech bubbles).
- Avoid vague style words such as "absurd", "stylized anatomy", "shards" or "sticker".

## Writing the prompt

- Offer about 5 theme alternatives for the card first, and write the prompt once one is picked.
- Give the size explicitly: "aspect ratio 25:19 (very close to 4:3), ideally exactly
  1000x760 pixels".
- Use concrete, literal wording. Say what the picture contains, and end with what it must not
  contain.
- For power icons, ask for a transparent background. If the generator paints a fake
  checkerboard, ask for a flat magenta background and remove it afterwards.

## Reference images

- Pick 1-2 base-game portraits from
  `../spire-codex/extraction/raw/images/packed/card_portraits/`: usually one for the
  character and one for the effect or style. Look at them before recommending them.
- In the prompt, call them "Image 1" and "Image 2", say what to take from each, and say not to
  copy their poses, compositions or backgrounds.
- They have to be attached to the chat: a link in the prompt may be silently ignored. The same
  portraits are public at `https://cdn.spire-codex.com/cards/<card_name>.png`.
- Copy them into a new folder in the temp directory (not `~/Downloads`), with names numbered
  in attachment order, and open that folder in the file manager.

## Presenting the prompt

Make the prompt stand out from the commentary: its own heading, horizontal rules around it, and
the whole text in a single code block. Keep notes short and outside the block.

# Card localization

Read `.claude/LOCALIZATION.md` before writing card or power text: it covers highlighting and
keyword tooltips. Localization keys are `YUM-` plus the class name in upper snake case, e.g.
`YUM-HEAVY_WOUNDS.title` for `HeavyWounds`.

Whenever card code is added or edited (e.g. `YumCode/Cards/*.cs`), also update the
matching entries in localization for both languages: `Yum/localization/eng/cards.json`
and `Yum/localization/rus/cards.json` (and `static_hover_tips.json`/`powers.json` if the
change introduces or alters a keyword/tooltip/power). Keep both language files in sync —
don't update `eng` alone.

## Wording descriptions

Before writing or changing any description, look up base-game cards with similar effects
in both `../spire-codex/extraction/raw/localization/eng/cards.json` and `.../rus/cards.json`
(and `powers.json` etc. for powers), and reuse their phrasing, formatters and line breaks.
Check new titles there too, so they don't duplicate a base-game card or power name.

## Quoting card-name references

When a card's (or power's) description names another specific card — including a
dynamically-generated one, e.g. what `Call for death` conjures — wrap that name in
`«guillemets»` **inside** the `[gold]...[/gold]` tag in the **Russian** text only, e.g.
`[gold]«Клинок монарха»[/gold]`, `[gold]«{CardName}»[/gold]`. This matches the base
game's own convention (`../spire-codex`, e.g. `BEGONE.description` in `rus/cards.json`).
English never gets quotes for this (`[gold]Sovereign Blade[/gold]`, no quote marks) —
confirmed against the same base-game eng/rus pairs.

Only quote genuine proper-noun names (card titles, enchantment names). Don't quote
generic keywords/mechanics even when gold-highlighted (`руку`, `защиты`, `стопку добора`,
`слабость`, `Костя` — a character name, not a card) — the base game never quotes those.
