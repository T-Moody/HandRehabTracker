const dbConfig = {
    name: "handrehab-metrics-v1",
    version: 2,
    sessionsStore: "sessions",
    guidedStore: "guidedSessions"
};

function openDb() {
    return new Promise((resolve, reject) => {
        if (!("indexedDB" in window)) {
            reject(new Error("IndexedDB is not supported."));
            return;
        }

        const request = indexedDB.open(dbConfig.name, dbConfig.version);

        request.onupgradeneeded = () => {
            const db = request.result;
            if (!db.objectStoreNames.contains(dbConfig.sessionsStore)) {
                db.createObjectStore(dbConfig.sessionsStore, { keyPath: "id" });
            }
            if (!db.objectStoreNames.contains(dbConfig.guidedStore)) {
                db.createObjectStore(dbConfig.guidedStore, { keyPath: "id" });
            }
        };

        request.onsuccess = () => resolve(request.result);
        request.onerror = () => reject(request.error || new Error("Failed to open IndexedDB."));
    });
}

function getEndedAtMs(session) {
    if (!session || typeof session.endedAtUtcMs !== "number") {
        return 0;
    }

    return session.endedAtUtcMs;
}

export async function saveSession(session) {
    return saveRecord(dbConfig.sessionsStore, session);
}

export async function saveGuidedSession(session) {
    return saveRecord(dbConfig.guidedStore, session);
}

export async function getAllSessions() {
    return getAllRecords(dbConfig.sessionsStore, "Failed to load sessions.");
}

export async function getAllGuidedSessions() {
    return getAllRecords(dbConfig.guidedStore, "Failed to load guided sessions.");
}

export async function getLatestSession() {
    const sessions = await getAllSessions();
    return getLatestRecord(sessions);
}

export async function getLatestGuidedSession() {
    const sessions = await getAllGuidedSessions();
    return getLatestRecord(sessions);
}

async function saveRecord(storeName, record) {
    const db = await openDb();
    return new Promise((resolve, reject) => {
        const transaction = db.transaction(storeName, "readwrite");
        const store = transaction.objectStore(storeName);
        store.put(record);

        transaction.oncomplete = () => {
            db.close();
            resolve();
        };

        transaction.onerror = () => {
            db.close();
            reject(transaction.error || new Error("Failed to save session."));
        };

        transaction.onabort = () => {
            db.close();
            reject(transaction.error || new Error("Failed to save session."));
        };
    });
}

async function getAllRecords(storeName, errorMessage) {
    const db = await openDb();
    return new Promise((resolve, reject) => {
        const transaction = db.transaction(storeName, "readonly");
        const store = transaction.objectStore(storeName);
        const request = store.getAll();

        request.onsuccess = () => resolve(request.result || []);
        request.onerror = () => reject(request.error || new Error(errorMessage));

        transaction.oncomplete = () => {
            db.close();
        };

        transaction.onerror = () => {
            db.close();
        };

        transaction.onabort = () => {
            db.close();
        };
    });
}

function getLatestRecord(sessions) {
    if (!sessions || sessions.length === 0) {
        return null;
    }

    let latest = sessions[0];
    let latestEndedAt = getEndedAtMs(latest);

    for (let index = 1; index < sessions.length; index += 1) {
        const candidate = sessions[index];
        const candidateEndedAt = getEndedAtMs(candidate);
        if (candidateEndedAt > latestEndedAt) {
            latest = candidate;
            latestEndedAt = candidateEndedAt;
        }
    }

    return latest;
}
