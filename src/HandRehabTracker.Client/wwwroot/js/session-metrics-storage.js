const dbConfig = {
    name: "handrehab-metrics-v1",
    version: 1,
    store: "sessions"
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
            if (!db.objectStoreNames.contains(dbConfig.store)) {
                db.createObjectStore(dbConfig.store, { keyPath: "id" });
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
    const db = await openDb();
    return new Promise((resolve, reject) => {
        const transaction = db.transaction(dbConfig.store, "readwrite");
        const store = transaction.objectStore(dbConfig.store);
        store.put(session);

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

export async function getAllSessions() {
    const db = await openDb();
    return new Promise((resolve, reject) => {
        const transaction = db.transaction(dbConfig.store, "readonly");
        const store = transaction.objectStore(dbConfig.store);
        const request = store.getAll();

        request.onsuccess = () => resolve(request.result || []);
        request.onerror = () => reject(request.error || new Error("Failed to load sessions."));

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

export async function getLatestSession() {
    const sessions = await getAllSessions();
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
