// Sunucudaki kontrollerin kullanıcıya form gönderilmeden gösterilen karşılıkları.
(() => {
    document.querySelectorAll('form').forEach(form => {
        const group = form.querySelector('[data-require-selection]');
        const boxes = group ? [...group.querySelectorAll('input[type="checkbox"]')] : [];
        const start = form.querySelector('[name="StartsAt"], [name="OpensAt"]');
        const end = form.querySelector('[name="EndsAt"], [name="ClosesAt"]');
        const given = form.querySelector('[name="GivenOn"]');
        const next = form.querySelector('[name="NextDoseOn"]');
        function validate() {
            if (boxes.length) boxes[0].setCustomValidity(boxes.some(x => x.checked) ? '' : 'En az bir hizmet seçin.');
            if (form.hasAttribute('data-time-range') && start && end)
                end.setCustomValidity(start.value && end.value && end.value <= start.value ? 'Bitiş saati başlangıçtan sonra olmalı.' : '');
            if (form.hasAttribute('data-vaccine-dates') && given && next)
                next.setCustomValidity(given.value && next.value && next.value <= given.value ? 'Sonraki doz uygulama tarihinden sonra olmalı.' : '');
        }
        form.addEventListener('input', validate);
        form.addEventListener('change', validate);
        // jQuery validation formu novalidate yapabilir; HTML kuralları da uygulanır.
        form.addEventListener('submit', event => {
            validate();
            if (!form.checkValidity()) {
                event.preventDefault();
                event.stopImmediatePropagation();
                form.reportValidity();
            }
        }, true);
        validate();
    });
})();
