# Hand Rehab Tracker - Requirements

## Project Goal

Build a lightweight hand rehabilitation tracker that uses a webcam and MediaPipe hand tracking to help users stay consistent with finger physical therapy exercises.
This is NOT intended to replace medical treatment. The goal is to improve rehab adherence, motivation, and progress visibility.

## Primary Tech Stack

- Blazor WASM
- MediaPipe Hands JS
- JavaScript interop
- Local storage initially

---

## PHASE 0 — Project Setup + Offline Foundation

**Goal:** Recreate the client using the official MudBlazor WASM PWA template and enable one-click offline startup.
**Tasks:**

- Install templates: `dotnet new install MudBlazor.Templates`
- Generate WASM PWA project: `dotnet new mudblazorwasm -o src/HandRehabTracker.Client --pwa`
- Provide a one-click launcher (Start-HandRehabTracker.cmd) that starts a local HTTP server and opens Edge at http://localhost (file:// is not supported for camera/PWA)
- Persist progress via IndexedDB in the browser profile on that PC
  **Success Criteria:** Project builds, runs offline after first load, and progress persists across restarts on the same PC.

## PHASE 1 — Tracking Prototype

**Goal:** Verify that webcam hand tracking works reliably.
**Features:**

- [x] Webcam access, MediaPipe hand tracking, draw hand skeleton overlay
- [x] Detect index finger landmarks, calculate and display live bend angle
- [x] Calibrate the good hand each session to capture max MCP/PIP/DIP flexion and set bad-hand targets as a percentage of that baseline
      **Success Criteria:** Finger bend angle updates accurately in real time.

## PHASE 2 — Rehab Metrics

**Goal:** Turn movement into measurable rehab data.
**Features:**

- [x] Rep counting
- [x] Hold timer
- [x] Max bend angle tracking
- [x] Session timer
- [x] Save session data locally
      **Success Criteria:** Sessions persist and basic rehab metrics are tracked.

## PHASE 3 — Guided Exercise Mode

**Goal:** Guide users through simple rehab exercises.
**Features:**

- [x] Target bend angle
- [x] Timed holds
- [x] Rep goals
- [x] Visual feedback
- [x] Session completion summary
- Example: “Reach 60° for 3 seconds × 10 reps”
  **Success Criteria:** User can complete a structured rehab session.

## PHASE 4 — Progress & Motivation

**Goal:** Make progress visible and motivating.
**Features:**

- Progress charts, Daily streaks, Weekly improvement summaries
- Recovery percentage vs healthy hand, Personal best tracking
  **Success Criteria:** User can clearly see improvement over time.

## PHASE 5 — Gamification Layer

**Goal:** Make rehab less repetitive and more engaging.
**Features:**

- XP/progress bar, Achievement badges, Smooth movement scoring, Daily goals, “Beat yesterday” feedback
  **Success Criteria:** Exercises feel rewarding and encourage repeat use.

## PHASE 6 — Real User Testing

**Goal:** Validate whether the app improves rehab consistency.
**Tasks:**

- Test with real rehab user, Gather feedback, Observe adherence and motivation, Refine UX based on usage
  **Success Criteria:** Evidence that the app improves engagement with rehab exercises.

## Core Product Principle

The app should feel like: “I can see myself improving.”
NOT: “I am playing a random game.”
