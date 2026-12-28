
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
- City-area data layer: Maninagar first; Riverfront, Old City,
  SG Highway, Vastrapur, Satellite planned and marked not built yet.
- Save format version 2 with backward-compatible loading.

## Phase 2.5 — Cloud build (next infrastructure step)

- Cloud Unity build (e.g. GitHub Actions / Unity cloud) producing an APK
  the owner installs on the phone. First real compile verification;
  fix errors from the build log, then on-phone playtest screenshots.

## Phase 3 — First real area art

- Maninagar as a recognisable neighbourhood (roads, footpaths, buildings,
  street lights, props — free assets only), replacing placeholders.
- Real character model + basic animations (idle/walk/run/jump).
- Minimap, URP lighting tuned for Android quality tiers.

## Phase 4 — Driving

- Vehicle controller (bike, auto rickshaw, car), enter/exit via
  `IInteractable`, vehicle camera, traffic basics, fuel and repairs.

## Phase 5 — City growth, area by area

- More Ahmedabad areas as additive scenes (old city, riverfront,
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
