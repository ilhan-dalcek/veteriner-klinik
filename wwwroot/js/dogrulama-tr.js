// jQuery Validation sayıları İngilizce biçimde (900.50) bekler.
// Sunucu tr-TR çalıştığı için tarayıcı da virgüllü biçimi kabul etmeli: 900,50 ve 1.250,50
(function ($) {
    if (!$ || !$.validator) {
        return;
    }

    // İsteğe bağlı eksi işareti, noktayla ayrılmış binler, virgülden sonra ondalık kısım
    var turkceSayi = /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/;

    function sayiyaCevir(metin) {
        return parseFloat(metin.replace(/\./g, '').replace(',', '.'));
    }

    // "Sayı olmalı" kuralı
    $.validator.methods.number = function (deger, alan) {
        return this.optional(alan) || turkceSayi.test(deger);
    };

    // [Range] kuralı: değer önce Türkçe biçimden sayıya çevrilir
    $.validator.methods.range = function (deger, alan, sinirlar) {
        if (this.optional(alan)) {
            return true;
        }

        var sayi = turkceSayi.test(deger) ? sayiyaCevir(deger) : NaN;
        return sayi >= Number(sinirlar[0]) && sayi <= Number(sinirlar[1]);
    };
})(window.jQuery);
