// Sayfada bildirim (TempData mesajı) varsa gösterilir.
// Bootstrap bildirimi birkaç saniye sonra kapatır; fare üzerindeyken bekletir.
document.querySelectorAll('.toast').forEach(function (bildirim) {
    bootstrap.Toast.getOrCreateInstance(bildirim).show();
});
