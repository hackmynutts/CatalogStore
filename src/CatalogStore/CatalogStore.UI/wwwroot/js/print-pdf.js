// Botón "Imprimir" de la factura, la nota de crédito, la proforma y el tiquete.
// Imprime el PDF generado por el servidor (siempre hoja carta) en vez de la página HTML: así el documento sale completo
// aunque la impresora o el navegador tengan otro papel por defecto (A4 cortaba el final de cada hoja).
// Escritorio: carga el PDF en un iframe oculto y abre el diálogo de impresión.
// Móvil o si algo falla: abre el PDF en otra pestaña (el enlace del botón), donde se imprime desde el visor.
(function () {
    'use strict';

    var isTouch = window.matchMedia && window.matchMedia('(pointer: coarse)').matches;

    document.addEventListener('click', function (event) {
        var button = event.target.closest('[data-print-pdf]');
        if (!button || isTouch) return; // sin JS o en móvil sigue el enlace normal (nueva pestaña)
        event.preventDefault();
        if (button.getAttribute('aria-busy') === 'true') return;

        var url = button.getAttribute('href');
        var label = button.innerHTML;
        button.setAttribute('aria-busy', 'true');
        button.classList.add('disabled');
        button.innerHTML = '<i class="fa-solid fa-spinner fa-spin" aria-hidden="true"></i> Preparando…';

        function restore() {
            button.removeAttribute('aria-busy');
            button.classList.remove('disabled');
            button.innerHTML = label;
        }

        function fallback() {
            restore();
            window.open(url, '_blank', 'noopener');
        }

        var previous = document.getElementById('printPdfFrame');
        if (previous) previous.remove();

        var frame = document.createElement('iframe');
        frame.id = 'printPdfFrame';
        frame.title = 'PDF para imprimir';
        frame.setAttribute('aria-hidden', 'true');
        frame.style.cssText = 'position:fixed;right:0;bottom:0;width:1px;height:1px;border:0;opacity:0;pointer-events:none;';

        var timeout = setTimeout(fallback, 15000);
        frame.addEventListener('load', function () {
            clearTimeout(timeout);
            // El visor de PDF del navegador necesita un instante después del load para poder imprimir.
            setTimeout(function () {
                try {
                    frame.contentWindow.focus();
                    frame.contentWindow.print();
                    restore();
                } catch (e) {
                    fallback();
                }
            }, 300);
        });

        frame.src = url;
        document.body.appendChild(frame);
    });
})();
