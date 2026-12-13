// Sayfada bildirim (TempData mesajı) varsa gösterilir
// Bootstrap bildirimi birkaç saniye sonra kapatır, fare üzerindeyken bekler
document.querySelectorAll('.toast').forEach(function (bildirim) {
    bootstrap.Toast.getOrCreateInstance(bildirim).show();
});

// Gönderilen formun düğmesi kapanır, çift tıklanınca aynı kayıt iki kez gönderilmez.
// Doğrulamadan geçmeyen form gönderilmez, onun düğmesi açık kalır.
document.addEventListener('submit', function (olay) {
    var form = olay.target;
    if (olay.defaultPrevented || form.method !== 'post') {
        return;
    }
    form.querySelectorAll('button[type="submit"]').forEach(function (dugme) {
        dugme.disabled = true;
    });
});

// Geri tuşuyla dönülen sayfa tarayıcının belleğinden gelirse düğmeler yeniden açılır
window.addEventListener('pageshow', function (olay) {
    if (olay.persisted) {
        document.querySelectorAll('button[type="submit"]').forEach(function (dugme) {
            dugme.disabled = false;
        });
    }
});
