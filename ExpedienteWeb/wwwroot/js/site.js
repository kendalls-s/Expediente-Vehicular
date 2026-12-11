document.addEventListener('click', function (e) {
    var imprimir = e.target.closest('[data-imprimir]');
    if (imprimir) { window.print(); return; }
    var volver = e.target.closest('[data-volver]');
    if (volver) { e.preventDefault(); history.back(); }
});

document.addEventListener('submit', function (e) {
    var mensaje = e.target.getAttribute && e.target.getAttribute('data-confirmar');
    if (mensaje && !window.confirm(mensaje)) e.preventDefault();
});
