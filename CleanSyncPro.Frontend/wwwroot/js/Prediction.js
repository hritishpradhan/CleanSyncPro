document.addEventListener("DOMContentLoaded", () => {
    // normalize the API base so we don't end up with double slashes
    const apiBase = (window.apiBaseUrl || "").replace(/\/+$/, "");

    const fetchJson = (url) =>
        fetch(url)
            .then(r => (r.ok ? r.json() : null))
            .catch(() => null);

    const ctx = document.getElementById("predictionChart")?.getContext("2d");
    if (ctx) {
        fetchJson(`${apiBase}/api/Prediction/models`).then(models => {
            const labels = models?.map(m => m.type ?? m.Type) ?? [];
            const data = models?.map(m => {
                const val = Number(m.accuracy ?? m.Accuracy);
                const pct = val <= 1 ? val * 100 : val;
                return Math.max(0, Math.min(100, pct));
            }) ?? [];

            if (!labels.length) {
                ctx.canvas.parentElement.innerHTML =
                    '<p class="text-muted text-center">No prediction data</p>';
                return;
            }

            new Chart(ctx, {
                type: "bar",
                data: {
                    labels,
                    datasets: [
                        {
                            label: "Model Accuracy (%)",
                            data,
                            backgroundColor: "rgba(13,110,253,0.5)",
                            borderColor: "#0d6efd",
                            borderWidth: 2,
                            borderRadius: 5
                        }
                    ]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true,
                            max: 100,
                            ticks: {
                                callback: value => `${value}%`
                            }
                        }
                    }
                }
            });
        });
    }

    fetchJson(`${apiBase}/api/Prediction/top-customer`).then(data => {
        const nameEl = document.getElementById("topCustomerName");
        const countEl = document.getElementById("topCustomerCount");
        const subEl = document.getElementById("topCustomerSubtext");

        if (!nameEl || !countEl) {
            return;
        }

        const bookingCount = data?.bookingCount ?? data?.BookingCount;
        const fullName = data?.fullName ?? data?.FullName;

        if (bookingCount && bookingCount > 0 && fullName) {
            countEl.textContent = `👑 ${bookingCount}`;
            nameEl.innerHTML =
                `<span class="me-1">🌟</span>${fullName}<span class="ms-1">🌟</span>`;
            if (subEl) {
                subEl.textContent = "total bookings";
            }
        }
    });

    fetchJson(`${apiBase}/api/Prediction/future-order-value`).then(data => {
        const valueEl = document.getElementById("lifetimeValue");
        const subEl = document.getElementById("lifetimeSubtext");

        if (!valueEl) {
            return;
        }

        const predicted = Number(data?.predictedValue ?? data?.PredictedValue);
        const current = Number(data?.currentValue ?? data?.CurrentValue);

        if (!isNaN(predicted)) {
            valueEl.textContent = `$${predicted.toFixed(2)}`;
            if (subEl && !isNaN(current)) {
                subEl.textContent = `Current total: $${current.toFixed(2)}`;
            }
        }
    });

    fetchJson(`${apiBase}/api/Prediction/churn-customer`).then(data => {
        const nameEl = document.getElementById("churnCustomerName");
        const daysEl = document.getElementById("churnCustomerDays");
        const subEl = document.getElementById("churnCustomerSubtext");

        if (!nameEl || !daysEl) {
            return;
        }

        const days = data?.daysSinceLastBooking ?? data?.DaysSinceLastBooking;
        const fullName = data?.fullName ?? data?.FullName;

        if (typeof days === "number" && fullName) {
            daysEl.textContent = `${days}`;
            nameEl.textContent = fullName;
            if (subEl) {
                subEl.textContent = "days since last booking";
            }
        }
    });
});
