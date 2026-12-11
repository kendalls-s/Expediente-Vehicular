(function () {
    var datos = JSON.parse(document.getElementById('datosVehiculos').textContent);
    var veh = document.getElementById('Item_VehiculoId'), ini = document.getElementById('Item_LecturaInicial'),
        fin = document.getElementById('Item_LecturaFinal'), con = document.getElementById('Item_ConductorId'),
        rec = document.getElementById('recorrido');
    function recorrido() { var d = (parseFloat(fin.value) || 0) - (parseFloat(ini.value) || 0); rec.value = d >= 0 ? d : ''; }
    function alElegir(primera) {
        var d = datos[veh.value];
        document.getElementById('unidad1').textContent = document.getElementById('unidad2').textContent = d ? '(' + d.unidad + ')' : '';
        if (!d) return;
        if (!primera || !ini.value || ini.value === '0') ini.value = d.lectura;
        if (d.conductor && !con.value) con.value = d.conductor;
        recorrido();
    }
    veh.addEventListener('change', function () { alElegir(false); });
    ini.addEventListener('input', recorrido); fin.addEventListener('input', recorrido);
    alElegir(true);
})();
