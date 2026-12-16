# Contributing

## Adding a card

Open this repo in [Claude Code](https://claude.com/claude-code) and type:

> Let's add ... card

Claude will guide you from there. The project's conventions are in [CLAUDE.md](CLAUDE.md), which is
also worth reading if you write the card by hand.

Before committing, ask Claude to build and install the mod, then try the card in the game.

## Git policy

- Make sensible commits, with messages that say what changed.
- Dedicate each commit to one theme. It may cover several cards or relics if they belong together.
- Put unrelated changes, such as a build fix, in a separate commit.
- Commit the `.import` file that Godot generates next to each new image.
