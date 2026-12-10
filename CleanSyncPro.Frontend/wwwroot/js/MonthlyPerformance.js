// performance.js

document.addEventListener("DOMContentLoaded", function () {
    const barCtx = document.getElementById("barChart").getContext("2d");
    const lineCtx = document.getElementById("lineChart").getContext("2d");

    new Chart(barCtx, {
        type: "bar",
        data: {
            labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],
            datasets: [{
                label: "Tasks Completed",
                data: [5, 8, 7, 6, 9, 10],
                backgroundColor: "#00c8ff",
                borderRadius: 6
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { display: false },
                title: {
                    display: true,
                    text: "My Performance (Bar Chart)",
                    color: "#fff"
                }
            },
            scales: {
                x: {
                    ticks: { color: "#fff" },
                    grid: { color: "#333" }
                },
                y: {
                    ticks: { color: "#fff" },
                    grid: { color: "#333" }
                }
            }
        }
    });

    new Chart(lineCtx, {
        type: "line",
        data: {
            labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],
            datasets: [{
                label: "Efficiency %",
                data: [70, 75, 78, 82, 88, 90],
                borderColor: "#00c8ff",
                backgroundColor: "rgba(0,200,255,0.2)",
                fill: true,
                tension: 0.4,
                pointBackgroundColor: "#fff",
                pointBorderColor: "#00c8ff"
            }]
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: "Efficiency Over Time (Line Chart)",
                    color: "#fff"
                },
                legend: { labels: { color: "#fff" } }
            },
            scales: {
                x: {
                    ticks: { color: "#fff" },
                    grid: { color: "#333" }
                },
                y: {
                    ticks: { color: "#fff" },
                    grid: { color: "#333" }
                }
            }
        }
    });
});
