// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener('DOMContentLoaded', () => {
    // Restaurar scroll position despues de recargar por like
    const scrollPos = sessionStorage.getItem('scrollPosition');
    if (scrollPos) {
        window.scrollTo(0, parseInt(scrollPos));
        sessionStorage.removeItem('scrollPosition');
    }

    document.querySelectorAll('form[action*="Reaccionar"]').forEach(form => {
        form.addEventListener('submit', async (e) => {
            e.preventDefault();
            const submitter = e.submitter;
            if (!submitter) return;

            const formData = new FormData(form);
            formData.set('TipoReaccion', submitter.value);

            try {
                const response = await fetch(form.action, {
                    method: 'POST', body: formData,
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });

                if (response.ok) {
                    const result = await response.json();
                    if (result.success) {
                        sessionStorage.setItem('scrollPosition', window.scrollY);
                        window.location.reload();
                    } else {
                        alert(result.message || 'Error al reaccionar');
                    }
                }
            } catch (err) { console.error(err); }
        });
    });
});
