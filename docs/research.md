# Hand Rehab Tracker - Research

## 1. Physical Therapy Exercises for Finger Injuries (Index Finger)

Physical therapy for the index finger focuses on restoring Range of Motion (ROM), reducing scar tissue adhesion, and rebuilding strength using targeted exercises.

### Core Exercises & Biomechanics:

- **Tendon Glides:** Sequences of hand positions to maximize flexor tendon excursion.
  - _Straight → Tabletop (L-shape) → Hook Fist → Full Fist → Straight Fist._
- **Joint Blocking:** Isolating specific joints by holding the lower phalanx straight while actively bending the joint above it.
  - _DIP Blocking:_ Hold the middle phalanx, bend the distal tip.
  - _PIP Blocking:_ Hold the proximal (base) phalanx, bend the middle joint.
- **Passive Range of Motion (PROM):** Using the healthy hand to stretch the injured index finger.

### Rep Counts & Hold Norms:

- **Active Exercises:** 10 repetitions per set, performed 3 to 5 times daily.
- **Holds:** 3 to 5 seconds per position for active glides. For passive stretching, holds extend to 10–30 seconds.
- **Pacing:** Slow and controlled.

### Target Bend Angles (Normal Anatomical ROM):

- **MCP Joint (Knuckle):** 0° extension to 90° flexion.
- **PIP Joint (Middle):** 0° extension to 100°–110° flexion.
- **DIP Joint (Tip):** 0° extension to 80°–90° flexion.

---

## 2. Integrating MediaPipe Hands JS with Blazor WASM

**Architectural Patterns:**

- **JS-Heavy, Thin C# (Recommended):** Bind the camera `<video>` to a `<canvas>` entirely within JavaScript. MediaPipe processes the frames and draws the skeleton natively. Only essential data (e.g., calculated angles, reps) is sent to Blazor via `DotNet.invokeMethodAsync`.

**Limitations & Bottlenecks:**

- **Serialization Overhead:** JSON serialization of raw 3D landmarks at 60fps via `IJSRuntime` is too slow and causes massive GC pressure. Computing angles in JS and sending single values to C# is the optimal approach for Blazor WASM.
- **Bundle Size:** Blazor WASM + MediaPipe is heavy (~5-10MB). A loading screen is required for good UX.
