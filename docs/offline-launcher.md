# Offline Launcher

## One-Click Start
1. Copy this repo to the target PC.
2. Double-click Start-HandRehabTracker.cmd.
3. The first run publishes the app and opens Microsoft Edge at http://localhost:8080.
4. Allow camera access when prompted.

## Notes
- Progress is stored locally in the browser profile (IndexedDB) on that PC.
- Keep using the same browser profile to retain progress.
- Closing the terminal window stops the local server.

## Requirements
- .NET 10 SDK installed on the PC (needed for publish and local server).
- Microsoft Edge recommended for the most reliable camera permissions.
