
# Roadmap — Ahmedabad Life: Real City Simulator

Built in phases. Each phase must work on a real Android phone before the
next one starts. Ahmedabad is built **area by area** as additive scenes
streamed by `SceneLoader`.

## Phase 0 — Foundation (this phase)

Project architecture, bootstrap, main menu, managers, save/load, settings,
mobile input, player movement/camera/stats/interaction, Android optimization
foundation, editor setup tool, tests.

## Phase 1 — First playable area

- One small Ahmedabad neighbourhood as the first additive area scene
  (roads, footpaths, buildings, street lights, props — free assets only).
- Real character model + basic animations (idle/walk/run/jump).
- HUD: health/hunger/energy/money display, minimap placeholder.
- Day/night cycle and URP lighting tuned for Android quality tiers.

## Phase 2 — Life systems

- Hunger/energy over time, sleep, eating at food stalls.
- Money economy: wallet, bank, prices in rupees.
- First professions with simple job loops (e.g. delivery rider,
  auto rickshaw driver) and daily income/expenses.

## Phase 3 — Driving

- Vehicle controller (bike, auto rickshaw, car), enter/exit via
  `IInteractable`, vehicle camera, traffic basics, fuel and repairs.

## Phase 4 — City growth, area by area

- More Ahmedabad areas as additive scenes (old city, riverfront,
  SG Highway side, etc.), streaming in/out by distance.
- Landmarks, shops, bus stops, petrol pumps, hospitals, police stations.
- NPC pedestrians with simple routines.

## Phase 5 — Business and building

- Buy/rent shops and houses, business income, staff, upgrades.
- City-builder elements: place/upgrade owned properties.

## Phase 6 — Polish and release preparation

- Audio (music, city ambience, vehicle sounds), tutorials, missions,
  achievements, performance passes on low-end phones, Play Store release.

## Phase 7 — Multiplayer (future)

- Network layer added beside the existing managers (input abstraction and
  event-driven systems were designed for this). Shared city, visiting other
  players' businesses, co-op jobs. Only after single-player is solid.
