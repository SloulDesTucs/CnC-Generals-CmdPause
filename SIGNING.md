# Code signing policy

Current releases are unsigned. The project is preparing for a future [SignPath Foundation application](https://signpath.org/terms).

GitHub Actions compiles the x64 launcher from the tagged source on a Windows runner. The release job verifies the checksum of the build artifact and publishes that same ZIP and checksum. The launcher uses Windows system libraries. The game and its assets come from the user's own installation.

CmdPause stores settings and hotkey profiles locally. The community link opens in the browser when requested by the user. To uninstall, close the launcher and delete the extracted folder. To clear the saved game location, delete `%LOCALAPPDATA%\Zero Hour Tactical\installation.txt`. The launcher creates hotkey profiles and the launch archive in `Command and Conquer Generals Zero Hour Data\HotkeyEditor` under your Documents folder. For a full cleanup, remove the CmdPause files there.

Before applying, the repository owner will confirm authors, reviewers, and signing approvers, enforce MFA, configure manual signing approval and the required executable metadata, and document the assigned roles and Foundation attribution. The GitHub Actions build artifact will supply the signing input.
