window.dashboardCharts = {
    expirationChart: null,

    createExpirationChart: function (data) {
        const canvas = document.getElementById('expirationChart');

        if (!canvas) return;
        //console.log("Expiration chart data:", data);

        if (this.expirationChart) {
            this.expirationChart.destroy();
        }

        this.expirationChart = new Chart(canvas, {
            type: 'doughnut',
            data: {
                labels: ['Expired', 'Critical', 'Warning', 'Upcoming'],
                datasets: [{
                    data: data,
                    backgroundColor: [
                        '#dc2626',
                        '#f97316',
                        '#f59e0b',
                        '#2563eb'
                    ],
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'bottom'
                    }
                }
            }
        });
    },

    stockStatusChart: null,

    createStockStatusChart: function (data) {
        const canvas = document.getElementById('stockStatusChart');

        if (!canvas) return;

        if (this.stockStatusChart) {
            this.stockStatusChart.destroy();
        }

        this.stockStatusChart = new Chart(canvas, {
            type: 'doughnut',
            data: {
                labels: ['In Stock', 'Low Stock'],
                datasets: [{
                    data: data,
                    backgroundColor: [
                        '#16a34a',
                        '#f59e0b'
                    ],
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'bottom'
                    }
                }
            }
        });
    }
};