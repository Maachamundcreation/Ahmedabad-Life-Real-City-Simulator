# Git Workflow — Muse Uploads, Owner Reviews on Phone

Repository: https://github.com/Maachamundcreation/Ahmedabad-Life-Real-City-Simulator

The owner has only an Android phone, so this workflow is deliberately
simple. See [MOBILE_WORKFLOW.md](MOBILE_WORKFLOW.md) for the full model.

## How changes reach GitHub

1. Muse implements a finished step in code and checks it.
2. Muse uploads it directly to the `main` branch in one commit with a
   clear message, for example:
   - `Add life systems: clock, needs, economy, jobs, HUD status`
   - `Fix joystick dead zone on small screens`
3. Muse verifies the commit exists on GitHub before reporting success.
   Nothing is claimed uploaded until it is actually there.
4. The owner opens the repository link on the phone (GitHub app or
   browser) and can see the new commit and files. No action is needed
   from the owner to save work.

## Safety rules

- **Never commit** keystores (`.keystore`, `.jks`), passwords, or tokens.
  The `.gitignore` already blocks key files; keep it that way.
- The repository contains a Unity `.gitignore` (Library, Temp, builds
  and keys are never committed) and `.gitattributes` (Git LFS for
  binary assets such as textures, models and audio).
- Scene files (`.unity`) and `.meta` files are created by the editor
  setup tool during the cloud-build phase and committed together with
  their assets; they are never edited by hand in a text editor.
- Work lands in small, finished steps. Each commit is a save point the
  project can return to if a later change causes problems.
- Save-file compatibility: profession and city-area numeric values are
  never renumbered, only appended, so old saves keep working.
