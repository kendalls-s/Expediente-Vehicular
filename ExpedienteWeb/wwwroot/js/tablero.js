(function () {
    var d = JSON.parse(document.getElementById('datosTablero').textContent);
    var colones = function (v) { return '₡' + Number(v).toLocaleString('es-CR'); };
    var azul = '#007db8', naranja = '#febd39', verde = '#99ca3e';
    Chart.defaults.font.family = '"Segoe UI", system-ui, sans-serif';
    new Chart(document.getElementById('graficoGasto'), {
        type: 'bar',
        data: { labels: d.meses, datasets: [{ label: 'Gasto', data: d.gasto, backgroundColor: azul, borderRadius: 4 }] },
        options: { maintainAspectRatio: false, plugins: { legend: { display: false }, tooltip: { callbacks: { label: function (c) { return colones(c.parsed.y); } } } },
                   scales: { y: { beginAtZero: true, ticks: { callback: colones } } } }
    });
    new Chart(document.getElementById('graficoTipos'), {
        type: 'doughnut',
        data: { labels: d.tipos, datasets: [{ data: d.costos, backgroundColor: [azul, naranja, verde] }] },
        options: { maintainAspectRatio: false, plugins: { legend: { position: 'bottom' }, tooltip: { callbacks: { label: function (c) { return c.label + ': ' + colones(c.parsed); } } } } }
    });
})();
