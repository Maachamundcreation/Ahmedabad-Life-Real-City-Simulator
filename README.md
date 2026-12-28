
# Ahmedabad Life: Real City Simulator

An Android open-world life simulation game set in Ahmedabad, Gujarat, India —
life simulator, city builder, driving simulator, business simulator, and
real-life role simulator in one. The player chooses their own life and
profession. Single-player first; multiplayer is a later phase.

- **Engine:** Unity 6.3 LTS (6000.3.x, latest patch), Universal Render Pipeline (URP)
- **Language:** C#
- **Platform:** Android
- **Repository:** https://github.com/Maachamundcreation/Ahmedabad-Life-Real-City-Simulator

## Current status: Nikol area + player character and mobile controls in code

Development is **mobile-only and AI-assisted**: the owner has only an
Android phone, Muse writes the code and uploads it here, and a cloud
build will produce the first APK in a later phase.
See [Docs/MOBILE_WORKFLOW.md](Docs/MOBILE_WORKFLOW.md).

**Honest status:** Unity compilation and APK building are not verified
yet. Nothing is claimed working in Unity until the cloud build proves it.

**WebGL / GitHub Pages deployment:** set up in
`.github/workflows/webgl-deploy.yml` (GameCI builds WebGL in the cloud,
GitHub Pages hosts it free). It is **not live yet**: a one-time free
Unity Personal license secret setup by the owner (phone steps in
[Docs/WEBGL_DEPLOY.md](Docs/WEBGL_DEPLOY.md)) and a verified green
Actions run are still required before any live URL is claimed.

Foundation (done) plus the first playable life systems (in code):

- Project folder structure under `Assets/_Project/`
- Game bootstrap + persistent managers (game, scene, settings, input, audio, optimizer)
- Main menu with Continue / New Game / profession choice / Settings / Quit
- Async scene loading with progress screen; additive loading ready for city areas
- JSON save/load system (slots, atomic writes, backup recovery)
- Settings system (quality, FPS, volumes, sensitivity, vibration, resolution scale)
- Mobile input: virtual joystick, touch-look area, action buttons, PC fallback
- Player foundation: CharacterController movement, third-person camera,
  stats (health/hunger/energy/money), interaction raycast
- Android optimization foundation (device-based quality, resolution scaling)
- Editor setup tool that creates all scenes and Build Settings entries
- EditMode tests for save data and player stats
- **Game clock + day/night cycle** (12 real minutes = 1 game day, sun and
  ambient light follow the time)
- **Needs:** hunger/energy decay, starving drains health, eating and
  sleeping restore
- **Economy:** all money changes go through EconomyManager with reasons
  and events (rupees)
- **Jobs:** job board with 8 Ahmedabad starter jobs across professions;
  accept, work over game time, get paid, effort costs needs
- **Interactables:** job board, food stall (buy a meal), bed (sleep till
  morning), placed in the Nikol streets
- **HUD:** day/clock, money, health/hunger/energy bars, toast messages,
  job panel with progress
- **Nikol area (first playable area):** procedurally built in code —
  main road + 3 intersections, shops row (chai stall, grocery,
  restaurant, general store, shopping complex, bakery), 26 houses and
  apartment blocks with collision, sidewalks, parking bays,
  streetlights, trees, bus stop, boundary walls, welcome arch.
  See [Docs/NIKOL_AREA.md](Docs/NIKOL_AREA.md)
- **Driving:** 2 cars + 2 auto rickshaws parked in Nikol, all drivable
  (walk up, Use to drive, joystick steering, Use to exit)
- **Minimap:** top-down HUD map with player arrow and north indicator
- **Player character:** procedural stylized human (no external assets)
  with procedural idle/walk/run/turn/jump animation, smooth analog
  movement, hold-to-run, jump buffering/coyote time
- **Mobile controls:** floating joystick, dedicated RUN (hold) / JUMP /
  USE buttons, touch-look camera with building collision and gentle
  auto-align. See [Docs/CONTROLS.md](Docs/CONTROLS.md)
- **City areas layer:** Nikol is first and unlocked; Maninagar,
  Riverfront, Old City, SG Highway, Vastrapur and Satellite are planned
  later entries, clearly marked not built yet
- Save format version 2 (clock, active job, earnings, current area);
  version 1 saves still load

## Start here

1. [Docs/MOBILE_WORKFLOW.md](Docs/MOBILE_WORKFLOW.md) — how this game is
   built phone-only, and what the owner does on the phone.
2. [Docs/ARCHITECTURE.md](Docs/ARCHITECTURE.md) — how the code fits together.
3. [Docs/ROADMAP.md](Docs/ROADMAP.md) — what gets built next, area by area.
4. [Docs/GIT_WORKFLOW.md](Docs/GIT_WORKFLOW.md) — how code reaches GitHub.
5. [Docs/SETUP_GUIDE.md](Docs/SETUP_GUIDE.md) — reference for the future
   cloud-build phase (not an owner task).

## Rules of this project

- Clean, modular, scalable C# — one class per file, proper namespaces.
- No paid third-party assets; free assets and built-in Unity features only.
- Multiplayer compatibility kept in mind from day one, built in a later phase.
- Nothing is claimed done until it actually works in Unity / on GitHub.
