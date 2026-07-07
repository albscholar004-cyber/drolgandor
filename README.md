# DrolGandor

A creature-collecting base-builder with async PvP — build your island, breed your Drakin, raid your rivals. No blockchain, no crypto — just a normal free-to-play game monetized through GCash/PayMaya.

## Start here

1. **[SETUP.md](SETUP.md)** — get this running on GitHub + Supabase + Vercel (all free tier)
2. **[PROGRESS.md](PROGRESS.md)** — what's built, what's next, known gaps
3. **[docs/](docs)** — the full game design reference (read before extending any system)
   - `00-ai-build-prompt.md` — the kickoff prompt used to start this build
   - `01-overview-and-core-loop.md`
   - `02-land-and-base-building.md` *(Phase 1 — implemented)*
   - `03-drakin-creatures.md`
   - `04-troops-skills-runes.md`
   - `05-combat-modes.md`
   - `06-economy-and-monetization.md`

## Local development

```bash
npm install
cp .env.local.example .env.local   # fill in your Supabase URL + anon key
npm run dev
```

## Tech stack

- **Next.js 16** (App Router, TypeScript, Tailwind) — deployed on **Vercel**
- **Supabase** — Postgres database, auth, row-level security
- **GitHub** — version control + CI trigger for Vercel deploys
