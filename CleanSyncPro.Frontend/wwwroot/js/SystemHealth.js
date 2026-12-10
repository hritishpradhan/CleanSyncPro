document.addEventListener("DOMContentLoaded", async () => {

    // Base URL for API calls – fall back to current origin if none is provided
    const apiBase = (window.apiBaseUrl || window.location.origin).replace(/\/$/, "");

    const responseTimeEl = document.getElementById('backendResponseTime');

    const workersNeededEl = document.getElementById('workersNeeded');


    // Helper to fetch a numeric value from the API. Attempts to parse both JSON
    // and plain text responses so that the UI can display data regardless of the
    // exact content type returned by the backend.
    async function fetchNumber(url) {
        const res = await fetch(url, { cache: 'no-store' });
        if (!res.ok) {
            throw new Error(`Request failed with status ${res.status}`);
        }


        // Try JSON first and fall back to plain text
        try {
            const data = await res.json();
            return typeof data === 'number' ? data : Number(data.value ?? data);
        } catch {
            const text = await res.text();
            const parsed = Number(text);
            if (isNaN(parsed)) {
                throw new Error('Invalid numeric response');
            }
            return parsed;
        }
    }

    try {
        if (responseTimeEl) {
            const ms = await fetchNumber(`${apiBase}/api/SystemHealth/response-time`);
            responseTimeEl.textContent = ms;
        }

        if (workersNeededEl) {

            const count = await fetchNumber(`${apiBase}/api/SystemHealth/workers-needed`);
            workersNeededEl.textContent = count;
        }

    } catch (err) {
        console.error('System health API error:', err);
    }
});
