# Read access

Reading (not writing) is pre-authorized, without asking first, across:
- this repo (`mod1`)
- `../spire-codex` (decompiled/extracted base-game source and localization — the reference for game mechanics, keyword/tooltip conventions, etc.)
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

# Card localization

Whenever card code is added or edited (e.g. `YumCode/Cards/*.cs`), also update the
matching entries in localization for both languages: `Yum/localization/eng/cards.json`
and `Yum/localization/rus/cards.json` (and `static_hover_tips.json`/`powers.json` if the
change introduces or alters a keyword/tooltip/power). Keep both language files in sync —
don't update `eng` alone.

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
