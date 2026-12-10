const ctx = document.getElementById("bookingChart").getContext("2d");

const chart = new Chart(ctx, {
    type: 'line',
    data: {
        labels: ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"],
        datasets: [{
            label: 'Bookings per Day',
            data: [20, 25, 22, 30, 28, 35, 40],
            backgroundColor: 'rgba(0,114,255,0.2)',
            borderColor: '#0072ff',
            borderWidth: 2,
            tension: 0.4,
            fill: true
        }]
    },
    options: {
        scales: {
            y: { beginAtZero: true }
        }
    }
});
