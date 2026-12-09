// Hizmet raporu sayfası: süzgeç formu gönderilince rapor API'si çağrılır, gelen satırlar tabloya yazılır
(function () {
    var form = document.getElementById('raporFormu');
    if (!form) {
        return;
    }

    var govde = document.querySelector('#raporTablosu tbody');
    var mesaj = document.getElementById('raporMesaji');
    var para = new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' });

    // Hücreye metin olarak yazılır; veri HTML diye yorumlanmaz
    function hucreEkle(satir, metin, sinif) {
        var hucre = document.createElement('td');
        hucre.textContent = metin;
        if (sinif) {
            hucre.className = sinif;
        }
        satir.appendChild(hucre);
    }

    function raporuGetir() {
        // Formdaki alanlar sorgu dizesine çevrilir: /api/raporlar/hizmetler?klinikId=1&baslangic=...&bitis=...
        var adres = form.dataset.apiAdresi + '?' + new URLSearchParams(new FormData(form)).toString();
        govde.innerHTML = '';
        mesaj.textContent = 'Rapor hazırlanıyor...';

        fetch(adres)
            .then(function (cevap) {
                return cevap.json().then(function (veri) {
                    return { basarili: cevap.ok, veri: veri };
                });
            })
            .then(function (sonuc) {
                // 400 ve 404 cevaplarında API nedeni "hata" alanında söyler
                if (!sonuc.basarili) {
                    mesaj.textContent = sonuc.veri.hata || 'Rapor alınamadı.';
                    return;
                }

                if (sonuc.veri.length === 0) {
                    mesaj.textContent = 'Bu aralıkta randevu yok.';
                    return;
                }

                mesaj.textContent = '';
                sonuc.veri.forEach(function (satirVerisi) {
                    var satir = document.createElement('tr');
                    hucreEkle(satir, satirVerisi.hizmetAdi);
                    hucreEkle(satir, satirVerisi.randevuSayisi, 'text-end');
                    hucreEkle(satir, para.format(satirVerisi.ciro), 'text-end text-nowrap vk-tutar');
                    govde.appendChild(satir);
                });
            })
            .catch(function () {
                mesaj.textContent = 'Rapor alınamadı.';
            });
    }

    // Form sayfayı yenilemez, yalnızca raporu yeniden getirir
    form.addEventListener('submit', function (olay) {
        olay.preventDefault();
        raporuGetir();
    });

    // Sayfa açılınca formdaki tarihlerle (bu ay) rapor gelir
    raporuGetir();
})();
