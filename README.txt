================================================================================
                          C&c generals - CmdPause | README
================================================================================
Table of contents

1 | Installation
2 | Requirements
3 | Using the launcher
4 | Credits, rights and disclaimer

--------------------------------------------------------------------------------
1. Installation
--------------------------------------------------------------------------------
1. Extract the ZIP into a folder of your choice.
2. Double-click C&C-Generals-CmdPause.exe. If prompted, select the Steam folder
   containing your installation of Command & Conquer Generals - Zero Hour.
   The detected executable is shown above the hotkey list. Use Change path
   to select another installation. The launcher remembers your selection.
3. Click Save & Play to start Zero Hour in full-screen. Leave the launcher
   open while playing.

CmdPause detects the installed Zero Hour language archive on 64-bit Windows.
Hotkey profiles are saved separately for each language. The launcher interface
uses English. Tactical pause locates and validates the simulation code in the
running executable. Builds with an unrecognized code structure are rejected.
The English Steam build has been tested; other language builds need validation.
Use tactical pause in offline single-player missions and skirmishes.

--------------------------------------------------------------------------------
2. Requirements
--------------------------------------------------------------------------------
- A 64-bit Windows PC. CmdPause is a 64-bit Windows application.
- Your own installed copy of Command & Conquer Generals - Zero Hour, including
  Generals.exe, Game.dat, INIZH.big and a supported language archive.
- For Standard CmdPause, launch the game through this launcher and keep
  CmdPause open while playing.
- For companion mode, start a modded game first, then select its running game
  window and click Attach. Keep CmdPause open while playing.
- Tactical pause is for offline single-player missions and skirmishes. Online
  matches are not supported.
- Companion mode works only with compatible game executables. The launcher
  checks the game's simulation code before attaching; some mods may be rejected.

--------------------------------------------------------------------------------
3. Using the launcher
--------------------------------------------------------------------------------
The Skip startup logos and cinematics option is checked by default.
Uncheck it before Save & Play to show the normal startup sequence.
The animated main-menu background plays with either setting.

Playing with another mod (pause-only companion)
Choose "Pause-only companion" in the Mode menu. Start your mod with its normal
launcher, click Refresh, select the game window and click Attach. The executable
path is shown so you can check your selection. Keep CmdPause open while playing.
Click Pause key and press an unused shortcut (Space by default). This companion
shortcut is separate from your standard hotkeys and lasts for this session.
Press it in the game to pause or resume, with the same "Paused" indicator.
Detach, switch modes or close CmdPause to stop the companion and resume play.

Companion mode does not apply hotkey archives, camera remaps or startup options.
Compatibility depends on the mod's executable; unsupported engines are rejected.
Other mods have not been validated. Use offline single-player only.
Switch back to Standard CmdPause for the usual hotkey editor and Save & Play.

Setting hotkeys
Tactical Pause is first. Move Camera Up, Left, Right and Down follow it. Each
uses its arrow key by default. Assign one key per direction and hold it to pan.

To change a shortcut, click the shortcut cell in its row, then press the key or combination you
want, such as Ctrl+F9. Press Esc to cancel recording. Use Search to find an
action by name.

Clear removes one binding. Reset restores all default hotkeys.
Save hotkeys saves your bindings without launching the game. Click Save & Play
to save your choices and launch the game.

Using tactical pause
Press Space (or your chosen shortcut) to pause. A small "Paused" label appears
in the upper-right corner of the game. Select a unit and give it a
move order. Press the same shortcut again to resume. The unit starts moving
when play resumes. To quit while paused, press Esc and use the game menu.

Open About in the launcher for credits and a link to the Pause Tacticality
Steam group.

--------------------------------------------------------------------------------
4. Credits, rights and disclaimer
--------------------------------------------------------------------------------
Credits
Mod Author: Sloul Des Tucs

Sloul Des Tucs designed the tactical-pause workflow and
playtested the launcher. OpenAI Codex assisted with implementation.
Electronic Arts' published Zero Hour engine source was used as a reference
for how the game updates its simulation.

Rights
CmdPause is an independent fan project. It has no affiliation with or
endorsement from Electronic Arts. Rights to Command & Conquer Generals -
Zero Hour and its original assets remain with their respective owners.

Disclaimer
You need your own installed copy of Zero Hour. CmdPause changes the running
game's simulation for offline single-player use. A game update or another
mod that changes the engine may make tactical pause unavailable. The launcher
is provided as-is, without a warranty.
