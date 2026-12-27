 
import Chart from "https://cdn.jsdelivr.net/npm/chart.js@4.4.7/auto/+esm";

let productionChart;
let shipmentChart;
let inventoryChart;

const commonText = "#d7eaf4";
const gridColor = "rgba(151, 190, 210, 0.12)";

function chartOptions() {
    return {
        responsive: true,
        maintainAspectRatio: false,
        animation: {
            duration: 1100,
            easing: "easeOutQuart"
        },
        interaction: {
            intersect: false,
            mode: "index"
        },
        plugins: {
            legend: {
                display: false
            },
            tooltip: {
                backgroundColor: "#071827",
                titleColor: "#ffffff",
                bodyColor: "#d8f3fa",
                borderColor: "rgba(53,228,240,.45)",
                borderWidth: 1,
                padding: 12,
                displayColors: true
            }
        },
        scales: {
            x: {
                ticks: {
                    color: commonText,
                    font: { size: 10 }
                },
                grid: {
                    color: gridColor,
                    drawBorder: false
                },
                border: { display: false }
            },
            y: {
                beginAtZero: true,
                ticks: {
                    color: commonText,
                    font: { size: 10 }
                },
                grid: {
                    color: gridColor,
                    drawBorder: false
                },
                border: { display: false }
            }
        }
    };
}

export function initCharts(data) {
    disposeCharts();

    const productionCanvas = document.getElementById("productionChart");
    const shipmentCanvas = document.getElementById("shipmentChart");
    const inventoryCanvas = document.getElementById("inventoryChart");

    if (!productionCanvas || !shipmentCanvas || !inventoryCanvas) {
        return;
    }

    const productionContext = productionCanvas.getContext("2d");

    const gradient = productionContext.createLinearGradient(0, 0, 0, 300);
    gradient.addColorStop(0, "rgba(53,228,240,.30)");
    gradient.addColorStop(1, "rgba(53,228,240,0)");

    productionChart = new Chart(productionContext, {
        type: "line",
        data: {
            labels: data.productionLabels,
            datasets: [
                {
                    label: "Petrol",
                    data: data.petrolSeries,
                    borderColor: "#35e4f0",
                    backgroundColor: gradient,
                    fill: true,
                    tension: 0.42,
                    borderWidth: 3,
                    pointRadius: 3,
                    pointHoverRadius: 7
                },
                {
                    label: "Diesel",
                    data: data.dieselSeries,
                    borderColor: "#58a9ff",
                    backgroundColor: "transparent",
                    tension: 0.42,
                    borderWidth: 2.5,
                    pointRadius: 3
                },
                {
                    label: "Jet Fuel",
                    data: data.jetFuelSeries,
                    borderColor: "#aa91ff",
                    backgroundColor: "transparent",
                    tension: 0.42,
                    borderWidth: 2.5,
                    pointRadius: 3
                },
                {
                    label: "LPG",
                    data: data.lpgSeries,
                    borderColor: "#34edc0",
                    backgroundColor: "transparent",
                    tension: 0.42,
                    borderWidth: 2.5,
                    pointRadius: 3
                }
            ]
        },
        options: chartOptions()
    });

    shipmentChart = new Chart(shipmentCanvas, {
        type: "doughnut",
        data: {
            labels: data.shipmentLabels,
            datasets: [{
                data: data.shipmentValues,
                backgroundColor: [
                    "#35e4f0",
                    "#58a9ff",
                    "#aa91ff",
                    "#34edc0",
                    "#ffbd69",
                    "#ff8ec4"
                ],
                borderColor: "#10283c",
                borderWidth: 4,
                hoverOffset: 10
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: "70%",
            animation: {
                animateRotate: true,
                duration: 1200
            },
            plugins: {
                legend: {
                    position: "bottom",
                    labels: {
                        color: commonText,
                        padding: 15,
                        usePointStyle: true,
                        pointStyle: "circle",
                        font: { size: 10 }
                    }
                },
                tooltip: {
                    backgroundColor: "#071827",
                    titleColor: "#ffffff",
                    bodyColor: "#d8f3fa",
                    borderColor: "rgba(53,228,240,.45)",
                    borderWidth: 1,
                    padding: 12
                }
            }
        }
    });

    inventoryChart = new Chart(inventoryCanvas, {
        type: "bar",
        data: {
            labels: data.inventoryLabels,
            datasets: [{
                label: "Inventory",
                data: data.inventoryValues,
                backgroundColor: [
                    "rgba(53,228,240,.85)",
                    "rgba(88,169,255,.85)",
                    "rgba(170,145,255,.85)",
                    "rgba(52,237,192,.85)",
                    "rgba(255,189,105,.85)",
                    "rgba(255,142,196,.85)"
                ],
                borderRadius: 7,
                borderSkipped: false,
                maxBarThickness: 42
            }]
        },
        options: chartOptions()
    });
}

export function updateCharts(data) {
    if (!productionChart || !shipmentChart || !inventoryChart) {
        initCharts(data);
        return;
    }

    productionChart.data.labels = data.productionLabels;

    productionChart.data.datasets[0].data = data.petrolSeries;
    productionChart.data.datasets[1].data = data.dieselSeries;
    productionChart.data.datasets[2].data = data.jetFuelSeries;
    productionChart.data.datasets[3].data = data.lpgSeries;

    shipmentChart.data.labels = data.shipmentLabels;
    shipmentChart.data.datasets[0].data = data.shipmentValues;

    inventoryChart.data.labels = data.inventoryLabels;
    inventoryChart.data.datasets[0].data = data.inventoryValues;

    productionChart.update("active");
    shipmentChart.update("active");
    inventoryChart.update("active");
}

export function disposeCharts() {
    productionChart?.destroy();
    shipmentChart?.destroy();
    inventoryChart?.destroy();

    productionChart = null;
    shipmentChart = null;
    inventoryChart = null;
}
