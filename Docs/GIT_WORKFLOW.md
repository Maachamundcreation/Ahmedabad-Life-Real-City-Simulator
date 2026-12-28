
# Git Workflow — Saving Work to GitHub

Repository: https://github.com/Maachamundcreation/Ahmedabad-Life-Real-City-Simulator

## One-time setup

1. Install Git from https://git-scm.com.
2. Install Git LFS from https://git-lfs.com (used for images, models, audio),
   then run once:

   ```text
   git lfs install
   ```

3. Clone the project (see SETUP_GUIDE.md step 2).

The repository already contains a Unity `.gitignore` (Library, Temp, builds,
keys are never committed) and `.gitattributes` (Git LFS for binary assets).

## Everyday workflow

Work in small, finished steps. After each step:

```text
git status
git add .
git commit -m "Short message saying what changed"
git push
```

Examples of good commit messages:

- `Add Bootstrap, MainMenu and Game_Ahmedabad scenes`
- `Fix joystick dead zone on small screens`
- `Add first Ahmedabad area: placeholder roads and buildings`

## Rules that keep the project safe

- **Never commit** keystores (`.keystore`, `.jks`), passwords, or tokens.
  The `.gitignore` already blocks key files; keep it that way.
- **Commit `.meta` files** together with their assets — Unity needs them.
  `git add .` handles this automatically.
- **Pull before you push** if you worked on another computer:
  `git pull` first, fix any conflicts, then push.
- **Do not edit scenes by hand in a text editor.** Scene files are created
  and changed inside Unity only.
- Big binary files (textures, models, audio) go through Git LFS
  automatically because of `.gitattributes`. If a push complains about a
  huge file, check that Git LFS is installed.
- Before a risky change, commit what works first. A commit is a save point
  you can always return to.

## Branches (when the project grows)

- `main` always contains a working game.
- Make a branch per feature, e.g. `feature/driving`, merge it into `main`
  when it works on the phone. For now, working directly on `main` in small
  commits is fine.
