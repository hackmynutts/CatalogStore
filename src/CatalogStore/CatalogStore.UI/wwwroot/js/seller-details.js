// Perfil del vendedor (Views/Seller/Details.cshtml): inactivar o reactivar. Las metas las maneja goals-team.js (mismo modal que "Metas del equipo").
document.addEventListener('DOMContentLoaded', function () {
    const root = document.getElementById('sellerDetails');
    const btn = root && root.querySelector('[data-action="toggle-active"]');
    const tokenInput = document.querySelector('#goalsTokenForm input[name="__RequestVerificationToken"]');
    if (!btn || !tokenInput) return;

    btn.addEventListener('click', async function () {
        const name = root.dataset.userName;
        const deactivate = root.dataset.active === 'true';
        const confirm = await Swal.fire({
            title: deactivate ? `¿Inactivar a ${name}?` : `¿Reactivar a ${name}?`,
            html: deactivate
                ? 'No podrá iniciar sesión y su sesión abierta se cierra en segundos.<br><small>Sus ventas, órdenes y metas se conservan. Podés reactivarlo cuando quieras.</small>'
                : 'Podrá iniciar sesión de nuevo con su contraseña actual.',
            icon: deactivate ? 'warning' : 'question',
            showCancelButton: true,
            confirmButtonText: deactivate ? 'Inactivar' : 'Reactivar',
            cancelButtonText: 'Cancelar',
            confirmButtonColor: deactivate ? '#dc3545' : undefined
        });
        if (!confirm.isConfirmed) return;

        btn.disabled = true;
        const body = new FormData();
        body.append('__RequestVerificationToken', tokenInput.value);
        body.append('active', deactivate ? 'false' : 'true');
        let data;
        try { data = await (await fetch(`/User/SetActive/${root.dataset.userId}`, { method: 'POST', body })).json(); }
        catch { data = { success: false, message: 'No se pudo completar la acción.' }; }
        if (data.success) {
            location.reload();
        } else {
            btn.disabled = false;
            Swal.fire('No se pudo', data.message || 'Intentá de nuevo.', 'error');
        }
    });
});
