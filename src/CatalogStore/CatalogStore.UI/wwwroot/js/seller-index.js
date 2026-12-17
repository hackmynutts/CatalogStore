// Lista de vendedores (Views/Seller/Index.cshtml): buscar por nombre o correo y filtrar por estado, sin recargar la página.
document.addEventListener('DOMContentLoaded', function () {
    const grid = document.getElementById('sellerGrid');
    if (!grid) return;

    const search = document.getElementById('sellerSearch');
    const pills = document.querySelectorAll('#sellerFilter [data-filter]');
    const empty = document.getElementById('sellerEmpty');
    const cards = Array.from(grid.querySelectorAll('.seller-card'));
    // Sin tildes ni mayúsculas, igual que los demás buscadores del sistema.
    const norm = text => (text || '').toLowerCase().normalize('NFD').replace(/[̀-ͯ]/g, '');
    let filter = 'all';

    function apply() {
        const words = norm(search.value).split(/\s+/).filter(Boolean);
        let shown = 0;
        cards.forEach(card => {
            const text = norm(card.dataset.search);
            const visible = (filter === 'all' || card.dataset.state === filter) && words.every(w => text.includes(w));
            card.hidden = !visible;
            if (visible) shown++;
        });
        empty.hidden = shown > 0;
    }

    search.addEventListener('input', apply);
    pills.forEach(pill => pill.addEventListener('click', function () {
        filter = pill.dataset.filter;
        pills.forEach(p => {
            const on = p === pill;
            p.classList.toggle('active', on);
            p.setAttribute('aria-pressed', on ? 'true' : 'false');
        });
        apply();
    }));
});
