# Nikol Area — First Playable City Area

Nikol, Ahmedabad, Gujarat is the **first playable area** of Ahmedabad
Life: Real City Simulator. It is the first unlocked area; every new
player starts here. Maninagar and the other areas (Riverfront, Old
City, SG Highway, Vastrapur, Satellite) come later.

## How it is built (zero budget)

- No paid or external assets. The whole area is generated in code at
  runtime by `NikolAreaBuilder`
  (`Assets/_Project/Scripts/Areas/Nikol/`) from simple primitives and
  shared materials (`ProceduralMaterialCache`).
- Simple, attractive, stylized 3D: flat colours, clean shapes, warm
  window/lamp glow at night.
- Deterministic designed layout (`NikolLayout`), not random: the same
  Nikol every launch, so jobs and directions stay meaningful.
- Owner workflow stays phone-only (see MOBILE_WORKFLOW.md). Nothing
  here needs a PC.

## Layout

- **Main road** running north-south with lane lines, centre dashes,
  parking bays on both sides, and raised sidewalks.
- **Three east-west cross roads** (centre + two internal roads),
  making three intersections with zebra crossings.
- **Shops row** on the east side of the main road: Chai Stall,
  Grocery, Restaurant, General Store, Nikol Shopping complex, Bakery —
  sign boards, glass fronts, awnings.
- **26 residential buildings**: houses and taller apartment blocks with
  windows, doors, balconies, rooftop water tanks. All have collision.
- **Street furniture:** 12 streetlights (4 real point lights at
  intersections, on at night; the rest emissive only), 28 trees,
  benches, dustbins, a bus stop, and a "NIKOL" welcome arch at the
  south entrance.
- **Boundary compound walls** around the playable area so the player
  and vehicles cannot fall off the world.
- **Player spawn** on the east sidewalk near the chai stall, facing
  north up the main road.

## Gameplay in Nikol

- Walking + third-person touch camera (existing player system).
- **Job Board** between the chai stall and grocery (opens job panel).
- **Food Stall** counter in front of the chai stall (buy a meal).
- **Bed** at a west-side home entrance (sleep till morning).
- **4 drivable vehicles** parked in the bays: 2 cars and 2 auto
  rickshaws. Walk up, press Use to drive; joystick drives/steers, Use
  button exits when stopped. Camera follows the vehicle while driving.
- **Minimap** in the HUD corner: top-down view with player arrow,
  "NIKOL" label and north indicator; follows the vehicle while driving.
- Day/night cycle lights windows and street lamps at night.

## Performance choices (Android)

- Shared materials: one material per colour for hundreds of objects.
- A few hundred renderers total; windows only on road-facing walls.
- Only 4 real point lights, no shadows on them, night only.
- Minimap renders at 256x256 with no HDR/MSAA.
- Static flags on city geometry; vehicles/interactables stay dynamic.
- No per-frame allocations in the builder (it runs once) or driving.

## Honest status

Unity compilation and APK building are **not verified yet** — that
happens in the cloud-build phase. This area is complete in code and
statically checked; it is not claimed running until the cloud build
proves it.

## Adding the next area

Copy the pattern: a `<Area>Layout` constants class + `<Area>Builder`
component, register the area in `CityAreaCatalog` with `isBuilt = true`,
and place its spawn point. Managers, jobs, economy, HUD and minimap
need no changes.


## Controls in Nikol

Floating joystick (bottom-left) to walk, hold **RUN** to run, **JUMP**
for a small hop, **USE** for the job board / food stall / bed / vehicles,
drag the screen to look around. Full scheme: [CONTROLS.md](CONTROLS.md).
