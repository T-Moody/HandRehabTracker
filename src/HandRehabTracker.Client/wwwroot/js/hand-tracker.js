const state = {
    landmarker: null,
    drawingUtils: null,
    handConnections: null,
    video: null,
    canvas: null,
    ctx: null,
    stream: null,
    running: false,
    mode: "idle",
    dotNetRef: null,
    expectedHand: "",
    lastEmitMs: 0,
    lastProgressEmitMs: 0,
    calibrationStartMs: 0,
    calibrationDurationMs: 0,
    minEmitIntervalMs: 0,
    calibrationMax: buildEmptyHandAngles()
};

const assetPaths = {
    tasksVision: "./lib/mediapipe/tasks-vision.js",
    wasmRoot: "./lib/mediapipe",
    modelPath: "./lib/mediapipe/hand_landmarker.task"
};

export async function startCalibration(dotNetRef, options) {
    await startSession(dotNetRef, options, "calibration");
}

export async function startTracking(dotNetRef, options) {
    await startSession(dotNetRef, options, "tracking");
}

export async function stop() {
    state.running = false;
    stopCamera();
}

async function startSession(dotNetRef, options, mode) {
    state.dotNetRef = dotNetRef;
    state.mode = mode;
    state.expectedHand = options.trackedHand || "";
    state.calibrationDurationMs = options.calibrationDurationMs || 2500;
    state.minEmitIntervalMs = options.minEmitIntervalMs || 120;
    state.calibrationStartMs = performance.now();
    state.calibrationMax = buildEmptyHandAngles();
    state.lastEmitMs = 0;
    state.lastProgressEmitMs = 0;

    if (options.tasksVisionPath) {
        assetPaths.tasksVision = options.tasksVisionPath;
    }

    if (options.wasmRoot) {
        assetPaths.wasmRoot = options.wasmRoot;
    }

    if (options.modelPath) {
        assetPaths.modelPath = options.modelPath;
    }

    try {
        await ensureLandmarker();
        await startCamera(options.videoElementId, options.canvasElementId, options.facingMode);
        state.running = true;
        requestAnimationFrame(processFrame);
    } catch (error) {
        notifyError(error);
    }
}

async function ensureLandmarker() {
    if (state.landmarker) {
        return;
    }

    const module = await import(assetPaths.tasksVision);
    const vision = await module.FilesetResolver.forVisionTasks(assetPaths.wasmRoot);

    state.landmarker = await module.HandLandmarker.createFromOptions(vision, {
        baseOptions: {
            modelAssetPath: assetPaths.modelPath
        },
        runningMode: "VIDEO",
        numHands: 1
    });

    state.handConnections = module.HandLandmarker.HAND_CONNECTIONS;
}

async function startCamera(videoElementId, canvasElementId, facingMode) {
    const video = document.getElementById(videoElementId);
    const canvas = document.getElementById(canvasElementId);

    if (!video || !canvas) {
        throw new Error("Tracking elements not found.");
    }

    if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
        throw new Error("Camera access is not supported.");
    }

    const constraints = {
        video: {
            facingMode: facingMode || "user"
        }
    };

    stopCamera();

    const stream = await navigator.mediaDevices.getUserMedia(constraints);
    video.srcObject = stream;
    video.muted = true;
    video.playsInline = true;

    await video.play();

    canvas.width = video.videoWidth;
    canvas.height = video.videoHeight;

    state.video = video;
    state.canvas = canvas;
    state.ctx = canvas.getContext("2d");
    state.stream = stream;

    const module = await import(assetPaths.tasksVision);
    state.drawingUtils = new module.DrawingUtils(state.ctx);
}

function stopCamera() {
    if (state.stream) {
        const tracks = state.stream.getTracks();
        for (const track of tracks) {
            track.stop();
        }
    }

    state.stream = null;
    state.video = null;
    state.canvas = null;
    state.ctx = null;
}

function processFrame() {
    if (!state.running || !state.landmarker || !state.video || !state.ctx) {
        return;
    }

    const nowMs = performance.now();
    const result = state.landmarker.detectForVideo(state.video, nowMs);

    state.ctx.clearRect(0, 0, state.canvas.width, state.canvas.height);

    if (result.landmarks && result.landmarks.length > 0) {
        const landmarks = result.landmarks[0];
        drawSkeleton(landmarks);

        const handedness = extractHandedness(result);
        if (state.expectedHand && handedness !== "Unknown" && handedness !== state.expectedHand) {
            requestAnimationFrame(processFrame);
            return;
        }

        const angles = computeAngles(landmarks);
        if (angles) {
            if (state.mode === "calibration") {
                updateCalibration(angles, nowMs);
            }

            if (state.mode === "tracking") {
                emitTracking(angles, handedness, nowMs);
            }
        }
    }

    if (state.running) {
        requestAnimationFrame(processFrame);
    }
}

function updateCalibration(angles, nowMs) {
    updateMaxHandAngles(state.calibrationMax, angles);

    const progress = Math.min((nowMs - state.calibrationStartMs) / state.calibrationDurationMs, 1);
    if (nowMs - state.lastProgressEmitMs > 120) {
        state.lastProgressEmitMs = nowMs;
        notifyDotNet("OnCalibrationProgress", { progress: progress });
    }

    if (progress >= 1) {
        notifyDotNet("OnCalibrationComplete", {
            thumb: state.calibrationMax.thumb,
            index: state.calibrationMax.index,
            middle: state.calibrationMax.middle,
            ring: state.calibrationMax.ring,
            pinky: state.calibrationMax.pinky,
            hand: state.expectedHand || "Unknown"
        });
        stop();
    }
}

function emitTracking(angles, hand, nowMs) {
    if (nowMs - state.lastEmitMs < state.minEmitIntervalMs) {
        return;
    }

    state.lastEmitMs = nowMs;
    notifyDotNet("OnTrackingUpdate", {
        thumb: angles.thumb,
        index: angles.index,
        middle: angles.middle,
        ring: angles.ring,
        pinky: angles.pinky,
        timestampMs: Math.round(nowMs),
        hand: hand || "Unknown"
    });
}

function drawSkeleton(landmarks) {
    if (!state.drawingUtils || !state.handConnections) {
        return;
    }

    state.drawingUtils.drawConnectors(landmarks, state.handConnections, {
        color: "#4EF2D8",
        lineWidth: 2
    });
    state.drawingUtils.drawLandmarks(landmarks, {
        color: "#9BFF6A",
        lineWidth: 1
    });
}

function extractHandedness(result) {
    if (!result.handednesses || result.handednesses.length === 0) {
        return "Unknown";
    }

    const first = result.handednesses[0];
    if (!first || first.length === 0) {
        return "Unknown";
    }

    const category = first[0];
    return category && category.categoryName ? category.categoryName : "Unknown";
}

function computeAngles(landmarks) {
    if (landmarks.length < 21) {
        return null;
    }

    const wrist = landmarks[0];

    return {
        thumb: computeFingerAngles(landmarks, wrist, 1, 2, 3, 4),
        index: computeFingerAngles(landmarks, wrist, 5, 6, 7, 8),
        middle: computeFingerAngles(landmarks, wrist, 9, 10, 11, 12),
        ring: computeFingerAngles(landmarks, wrist, 13, 14, 15, 16),
        pinky: computeFingerAngles(landmarks, wrist, 17, 18, 19, 20)
    };
}

function computeFingerAngles(landmarks, wrist, mcpIndex, pipIndex, dipIndex, tipIndex) {
    const mcp = landmarks[mcpIndex];
    const pip = landmarks[pipIndex];
    const dip = landmarks[dipIndex];
    const tip = landmarks[tipIndex];

    return {
        mcp: angleBetween(wrist, mcp, pip),
        pip: angleBetween(mcp, pip, dip),
        dip: angleBetween(pip, dip, tip)
    };
}

function buildEmptyFingerAngles() {
    return { mcp: 0, pip: 0, dip: 0 };
}

function buildEmptyHandAngles() {
    return {
        thumb: buildEmptyFingerAngles(),
        index: buildEmptyFingerAngles(),
        middle: buildEmptyFingerAngles(),
        ring: buildEmptyFingerAngles(),
        pinky: buildEmptyFingerAngles()
    };
}

function updateMaxHandAngles(target, source) {
    updateMaxFingerAngles(target.thumb, source.thumb);
    updateMaxFingerAngles(target.index, source.index);
    updateMaxFingerAngles(target.middle, source.middle);
    updateMaxFingerAngles(target.ring, source.ring);
    updateMaxFingerAngles(target.pinky, source.pinky);
}

function updateMaxFingerAngles(target, source) {
    target.mcp = Math.max(target.mcp, source.mcp);
    target.pip = Math.max(target.pip, source.pip);
    target.dip = Math.max(target.dip, source.dip);
}

function angleBetween(a, b, c) {
    const ab = subtract(a, b);
    const cb = subtract(c, b);
    const dot = ab.x * cb.x + ab.y * cb.y + ab.z * cb.z;
    const denom = magnitude(ab) * magnitude(cb);

    if (denom <= 0) {
        return 0;
    }

    const cos = Math.max(-1, Math.min(1, dot / denom));
    return Math.acos(cos) * (180 / Math.PI);
}

function subtract(a, b) {
    return { x: a.x - b.x, y: a.y - b.y, z: a.z - b.z };
}

function magnitude(v) {
    return Math.sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
}

function notifyDotNet(method, payload) {
    if (!state.dotNetRef) {
        return;
    }

    state.dotNetRef.invokeMethodAsync(method, payload);
}

function notifyError(error) {
    const message = error && error.message ? error.message : "Tracking failed.";
    notifyDotNet("OnTrackingError", { message: message });
}
