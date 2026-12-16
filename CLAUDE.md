# Read access

Reading (not writing) is pre-authorized, without asking first, across:
- this repo (`mod1`)
- `../spire-codex` (base-game reference, see below)
- `../STS2-Buu` (sibling mod, useful for comparing conventions)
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
  source is sitting right there.

Writes should still stay scoped to `mod1` unless explicitly asked otherwise.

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

# Card portrait image size

Card portraits should use a **25:19 aspect ratio** (width:height), e.g. 1000x760,
500x380, 1438x1093 — all equivalent. This ratio comes from the base game's native
card portraits (`../spire-codex`, `card_portraits/*/*.png`, predominantly 1000x760)
and holds in `../STS2-Buu` too (500x380, exactly half-scale). Raw pixel dimensions
differ between those two repos and within `mod1` itself (existing files here range
from ~100px to ~1440px wide) — don't treat any single file's size in `mod1` as the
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
