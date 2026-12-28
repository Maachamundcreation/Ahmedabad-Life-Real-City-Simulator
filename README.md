
# Ahmedabad Life: Real City Simulator

An Android open-world life simulation game set in Ahmedabad, Gujarat, India —
life simulator, city builder, driving simulator, business simulator, and
real-life role simulator in one. The player chooses their own life and
profession. Single-player first; multiplayer is a later phase.

- **Engine:** Unity 6.3 LTS (6000.3.x, latest patch), Universal Render Pipeline (URP)
- **Language:** C#
- **Platform:** Android
- **Repository:** https://github.com/Maachamundcreation/Ahmedabad-Life-Real-City-Simulator

## Current status: foundation phase

This repository currently contains the professional project foundation only —
no advanced gameplay yet:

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

## Start here

1. Follow [Docs/SETUP_GUIDE.md](Docs/SETUP_GUIDE.md) step by step (beginner friendly).
2. Read [Docs/ARCHITECTURE.md](Docs/ARCHITECTURE.md) to understand how the code fits together.
3. See [Docs/ROADMAP.md](Docs/ROADMAP.md) for what gets built next, area by area.
4. Use [Docs/GIT_WORKFLOW.md](Docs/GIT_WORKFLOW.md) for saving work to GitHub safely.

## Rules of this project

- Clean, modular, scalable C# — one class per file, proper namespaces.
- No paid third-party assets; free assets and built-in Unity features only.
- Multiplayer compatibility kept in mind from day one, built in a later phase.
- Nothing is claimed done until it actually works in Unity / on GitHub.
