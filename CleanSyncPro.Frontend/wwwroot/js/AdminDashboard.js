document.addEventListener('DOMContentLoaded', function () {
    // Fetch data for the booking trend chart
    // IMPORTANT: Use the correct port for your backend project. Check launchSettings.json.
    fetch('https://localhost:7287/api/Analytics/booking-trend')
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            return response.json();
        })
        .then(chartData => {
            const ctx = document.getElementById('bookingChart').getContext('2d');
            new Chart(ctx, {
                type: 'line',
                data: {
                    labels: chartData.Labels, // Use labels from the API
                    datasets: [{
                        label: 'Bookings',
                        data: chartData.Data, // Use data from the API
                        backgroundColor: 'rgba(40, 167, 69, 0.2)',
                        borderColor: '#28a745',
                        borderWidth: 2,
                        tension: 0.4,
                        fill: true,
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'top',
                            labels: { font: { size: 14 }, color: '#2c3e50' }
                        },
                        tooltip: {
                            enabled: true,
                            backgroundColor: '#2c3e50',
                            titleFont: { size: 16 },
                            bodyFont: { size: 14 },
                            padding: 10,
                            cornerRadius: 8
                        }
                    },
                    scales: {
                        x: {
                            grid: { display: false },
                            title: { display: true, text: 'Month', color: '#2c3e50', font: { size: 14 } }
                        },
                        y: {
                            beginAtZero: true,
                            grid: { color: 'rgba(0, 0, 0, 0.1)' },
                            title: { display: true, text: 'Number of Bookings', color: '#2c3e50', font: { size: 14 } }
                        }
                    }
                }
            });
        })
        .catch(error => {
            console.error('Error fetching booking trend data:', error);
            // Optionally display an error message on the chart canvas
            const ctx = document.getElementById('bookingChart').getContext('2d');
            ctx.font = '16px Arial';
            ctx.fillStyle = 'red';
            ctx.textAlign = 'center';
            ctx.fillText('Could not load chart data.', ctx.canvas.width / 2, ctx.canvas.height / 2);
        });
});
