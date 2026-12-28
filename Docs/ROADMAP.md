
# Roadmap — Ahmedabad Life: Real City Simulator

Built in phases, mobile-only and AI-assisted (see MOBILE_WORKFLOW.md).
Ahmedabad is built **area by area** as additive scenes streamed by
`SceneLoader`. Unity compilation/APK are verified in the cloud-build
phase, not claimed before that.

## Phase 0 — Foundation (done, uploaded)

Project architecture, bootstrap, main menu, managers, save/load, settings,
mobile input, player movement/camera/stats/interaction, Android optimization
foundation, editor setup tool, tests.

## Phase 1/2 — Playable life systems (done in code, awaiting cloud build)

- Game clock + day/night cycle; HUD day/clock, money, needs bars, toasts.
- Hunger/energy over time, starving, eating at a food stall, sleeping.
- Money economy through EconomyManager (rupees, transaction events).
- Job board with starter jobs per profession (delivery, auto rickshaw,
  shop, chai stall, tuition); accept/work/get paid loop.
- City-area data layer (Nikol first; see Phase 3).
- Save format version 2 with backward-compatible loading.

## Phase 2.5 — Cloud build (next infrastructure step)

- Cloud Unity build (e.g. GitHub Actions / Unity cloud) producing an APK
  the owner installs on the phone. First real compile verification;
  fix errors from the build log, then on-phone playtest screenshots.

## Phase 3 — Nikol, first playable area (done in code)

- **Nikol, Ahmedabad** is the first playable/unlocked area (owner
  decision; Maninagar comes later). Procedurally built in code, zero
  budget, stylized: main road + internal roads + 3 intersections,
  shops, grocery, tea stall, restaurants, shopping complex, houses and
  apartment blocks with collision, sidewalks, streetlights, trees,
  parking, bus stop, boundary walls. See NIKOL_AREA.md.
- Job board / food stall / bed placed in the Nikol streets.
- Minimap (top-down, player arrow, north indicator).
- Basic driving: cars + auto rickshaws, enter/exit via `IInteractable`,
  vehicle camera. Traffic, fuel and repairs come later.
- Still to come in this phase: URP lighting tuning per Android
  quality tier.

## Phase 3.5 — Player character and mobile controls (done in code)

- Procedural stylized character (primitives, shared materials) with
  procedural idle/walk/run/turn/jump/land animation; no paid assets.
- Smooth analog movement: acceleration, slow-walk tilt, hold-RUN,
  jump buffering + coyote time, small running energy cost.
- Floating joystick, dedicated RUN/JUMP/USE buttons, multi-touch,
  touch-look with inertia, camera collision/auto-align/FOV lift.
- Vehicle enter/exit hardened (safe exit spot, RUN = brake while
  driving). See CONTROLS.md.

## Phase 4 — Driving depth

- More vehicles (bike, bus), traffic basics, fuel and repairs,
  vehicle ownership and parking persistence.

## Phase 5 — City growth, area by area

- More Ahmedabad areas as additive scenes (Maninagar, old city, riverfront,
  SG Highway side, etc.), streaming in/out by distance.
- Landmarks, shops, bus stops, petrol pumps, hospitals, police stations.
- NPC pedestrians with simple routines.

## Phase 6 — Business and building

- Buy/rent shops and houses, business income, staff, upgrades.
- City-builder elements: place/upgrade owned properties.

## Phase 7 — Polish and release preparation

- Audio (music, city ambience, vehicle sounds), tutorials, missions,
  achievements, performance passes on low-end phones, Play Store release.

## Phase 8 — Multiplayer (future)

- Network layer added beside the existing managers (input abstraction and
  event-driven systems were designed for this). Shared city, visiting other
  players' businesses, co-op jobs. Only after single-player is solid.
