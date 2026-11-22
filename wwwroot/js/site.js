// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Üst çubuktaki arama: yazdıkça sonuçları kutunun altında gösterir
(function () {
    const kutu = document.getElementById("arama-kutusu");
    const liste = document.getElementById("arama-onerileri");
    if (!kutu || !liste) return;

    let zamanlayici;

    kutu.addEventListener("input", function () {
        clearTimeout(zamanlayici);
        const q = kutu.value.trim();

        if (q.length < 2) {
            liste.classList.add("d-none");
            return;
        }

        // Her tuşta değil, yazmayı bırakınca (250 ms) istek at
        zamanlayici = setTimeout(async function () {
            const cevap = await fetch("/Search?handler=Oneri&q=" + encodeURIComponent(q));
            const filmler = await cevap.json();

            // Bu arada kutudaki yazı değiştiyse eski sonucu gösterme
            if (kutu.value.trim() !== q) return;

            liste.innerHTML = "";

            if (filmler.length === 0) {
                const yok = document.createElement("div");
                yok.className = "sonuc-yok";
                yok.textContent = "Sonuç yok";
                liste.appendChild(yok);
            }

            filmler.forEach(function (film) {
                const link = document.createElement("a");
                link.href = film.url;

                const afis = document.createElement(film.posterUrl ? "img" : "div");
                if (film.posterUrl) afis.src = film.posterUrl;
                else afis.className = "afis-kucuk";

                const yazi = document.createElement("div");
                yazi.textContent = film.title;
                const detay = document.createElement("small");
                detay.textContent = film.year + " · " + film.director;
                yazi.appendChild(detay);

                link.append(afis, yazi);
                liste.appendChild(link);
            });

            liste.classList.remove("d-none");
        }, 250);
    });

    // Kutunun dışına tıklanınca listeyi kapat
    document.addEventListener("click", function (e) {
        if (!liste.contains(e.target) && e.target !== kutu) liste.classList.add("d-none");
    });

    // Klavye: aşağı/yukarı oklarla listede gez, Enter ile seçileni aç, Esc ile kapat
    kutu.addEventListener("keydown", function (e) {
        const linkler = Array.from(liste.querySelectorAll("a"));
        const acik = !liste.classList.contains("d-none");
        let secili = linkler.findIndex(function (a) { return a.classList.contains("aktif"); });

        if ((e.key === "ArrowDown" || e.key === "ArrowUp") && linkler.length > 0) {
            e.preventDefault(); // imleç kutunun başına/sonuna kaymasın
            liste.classList.remove("d-none"); // kapandıysa tekrar aç

            if (e.key === "ArrowDown") secili = secili < linkler.length - 1 ? secili + 1 : 0;
            else secili = secili > 0 ? secili - 1 : linkler.length - 1;

            linkler.forEach(function (a, i) { a.classList.toggle("aktif", i === secili); });
        }
        else if (e.key === "Enter" && acik && secili >= 0) {
            // Bir film seçiliyse arama sayfası yerine o filme git
            e.preventDefault();
            window.location.href = linkler[secili].href;
        }
        else if (e.key === "Escape") {
            liste.classList.add("d-none");
        }
    });
})();
