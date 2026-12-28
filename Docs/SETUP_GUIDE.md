
# Setup Guide (Beginner, Step by Step)

Follow these steps in order. You only do steps 1–4 once.

## 1. Install Unity Hub and Unity 6.3 LTS

1. Download **Unity Hub** from https://unity.com/download and install it.
2. Open Unity Hub and sign in (a free Unity account is enough).
3. Go to **Installs > Install Editor** and install **Unity 6.3 LTS**
   (version number looks like `6000.3.x` — pick the latest patch offered).
4. During installation, tick these modules:
   - **Android Build Support**
   - Inside it: **Android SDK & NDK Tools** and **OpenJDK**
5. Wait for the download to finish. This can take a while.

## 2. Get the project from GitHub

1. Install **Git** from https://git-scm.com if you do not have it.
2. Open a terminal / command prompt in the folder where you keep projects.
3. Run:

   ```text
   git clone https://github.com/Maachamundcreation/Ahmedabad-Life-Real-City-Simulator.git
   ```

4. This creates a folder named `Ahmedabad-Life-Real-City-Simulator`.
   That folder is the Unity project root.

## 3. Open the project in Unity

1. In Unity Hub go to **Projects > Add > Add project from disk**.
2. Select the `Ahmedabad-Life-Real-City-Simulator` folder.
3. Open it with Unity 6.3 LTS. The first open takes a few minutes while
   Unity imports everything. If Unity asks about upgrading, accept.

## 4. Set Active Input Handling to "Both" (important)

The foundation code uses Unity's built-in legacy Input API.

1. In Unity: **Edit > Project Settings > Player**.
2. Under **Other Settings**, find **Active Input Handling**.
3. Set it to **Both**.
4. Unity may restart the editor — that is normal.

## 4b. Install URP (Universal Render Pipeline)

The foundation code works with any render pipeline, but this project targets
URP for realistic Android graphics. Install it once:

1. **Window > Package Manager**, set the dropdown to **Unity Registry**.
2. Find **Universal RP** and click **Install**.
3. In the Project window, right-click `Assets/_Project/Settings` >
   **Create > Rendering > URP Asset (with Universal Renderer)**.
4. **Edit > Project Settings > Graphics**: drag that URP Asset into
   **Scriptable Render Pipeline Settings**.
5. **Edit > Project Settings > Quality**: assign the same URP Asset to each
   quality level you use (per-level assets can be tuned later for low-end
   and high-end phones).

## 5. Create the scenes (one click)

1. In the Unity menu bar, open **Ahmedabad Life > Setup > Create All Scenes**.
2. Click **Create** in the confirmation dialog.
3. This creates `Bootstrap`, `MainMenu`, and `Game_Ahmedabad` in
   `Assets/_Project/Scenes/` and adds them to Build Settings in that order.
4. Optional but recommended: **Ahmedabad Life > Setup >
   Apply Recommended Player Settings** (landscape, IL2CPP, ARM64, minimum API 24).
5. Run **Ahmedabad Life > Setup > Validate Project** to confirm everything
   is in place.

## 6. Press Play

1. In the Project window open `Assets/_Project/Scenes/Bootstrap.unity`
   (double-click it).
2. Press the **Play** button at the top of Unity.
3. You should see: loading screen → main menu.
4. In the menu, tap **Profession** to choose a life path, then **New Game**.
5. In the game scene: move with the on-screen joystick (or WASD keys),
   drag the screen (or hold right mouse button) to look around,
   **Jump / Use / Run** buttons on the right (or Space / E / Shift),
   **II** button (top right) pauses and lets you save.
6. Stop Play, play again, and **Continue** should now be enabled — your
   save works.

## 7. Android player settings (before your first phone build)

In **Edit > Project Settings > Player**, with the Android tab selected:

- **Company Name:** your name or studio name.
- **Product Name:** `Ahmedabad Life`
- **Package Name:** a unique ID in reverse-domain style, for example
  `com.yourname.ahmedabadlife`. Choose carefully — changing it later makes
  Android treat the game as a different app.
- **Orientation:** Landscape (the setup tool already sets this).
- **Scripting Backend:** IL2CPP. **Target Architectures:** ARM64.
  (The setup tool sets these too.)
- **Minimum API Level:** API 24 (Android 7.0) is a sensible floor for this
  project. **Target API Level:** leave on Automatic and follow the current
  Google Play requirement when you are ready to publish — check Play Console
  at that time, because store requirements change over time.

## 8. Build for your phone (when ready)

1. On the phone: enable **Developer options** and **USB debugging**
   (Settings > About phone > tap Build number 7 times, then
   Settings > Developer options > USB debugging).
2. Connect the phone by USB and accept the debugging prompt on the phone.
3. In Unity: **File > Build Settings**, select **Android**, click
   **Switch Platform** (first time only), then **Build And Run**.
4. Unity builds an APK, installs it, and launches the game on your phone.

## 9. Run the tests (optional)

**Window > General > Test Runner > EditMode > Run All.**
Save-data and player-stats tests should pass.

## Troubleshooting

- **Red errors about Input:** Active Input Handling is not set to **Both**
  (step 4).
- **Menu does nothing / scenes missing:** run
  **Ahmedabad Life > Setup > Create All Scenes** again, then Validate.
- **Continue is greyed out:** normal until you have started a New Game once.
- **Black screen on phone:** confirm the Bootstrap scene is first in
  **File > Build Settings** (Validate Project checks this).
