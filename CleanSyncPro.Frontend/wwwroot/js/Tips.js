// myTips.js

document.addEventListener("DOMContentLoaded", () => {
    const tipsData = [
        { date: "2025-07-05", amount: 120 },
        { date: "2025-07-10", amount: 90 },
        { date: "2025-07-15", amount: 150 },
        { date: "2025-07-20", amount: 80 },
        { date: "2025-07-22", amount: 100 },
    ];

    const totalTips = tipsData.reduce((sum, t) => sum + t.amount, 0);
    document.getElementById("totalTips").textContent = `₹${totalTips}`;

    const ctx = document.getElementById("tipsChart").getContext("2d");

    new Chart(ctx, {
        type: "bar",
        data: {
            labels: tipsData.map(t => t.date),
            datasets: [{
                label: 'Tips Received (₹)',
                data: tipsData.map(t => t.amount),
                backgroundColor: '#00c8ff',
                borderRadius: 5
            }]
        },
        options: {
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: { color: "#fff" },
                    grid: { color: "#3b4b5b" }
                },
                x: {
                    ticks: { color: "#fff" },
                    grid: { display: false }
                }
            },
            plugins: {
                legend: { labels: { color: "#fff" } }
            }
        }
    });

    // Add tips to list
    const tipsList = document.getElementById("tipsList");
    tipsData.forEach(t => {
        const li = document.createElement("li");
        li.className = "list-group-item";
        li.textContent = `${t.date}: ₹${t.amount}`;
        tipsList.appendChild(li);
    });
});

