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

    // Onay kutusu grubunda en az bir seçim (hekimin uzmanlıkları gibi).
    // Unobtrusive kütüphanesi "required" kuralını onay kutularında atladığı için ayrı bir kural adı kullanılır;
    // kural jQuery Validation'ın required kuralına bağlanır, o da aynı adlı kutulardan biri işaretli mi diye bakar.
    if ($.validator.unobtrusive) {
        $.validator.unobtrusive.adapters.add('enazbir', function (secenekler) {
            secenekler.rules.required = true;
            secenekler.messages.required = secenekler.message;
        });
    }
})(window.jQuery);
