using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace betterboxd_web.Pages
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public class ErrorModel : PageModel
    {
        public int Code { get; private set; } = 500;
        public string Title { get; private set; } = "";
        public string Message { get; private set; } = "";
        public string? RequestId { get; private set; }

        // /Error?code=404 (durum kodu sayfaları) ya da kodsuz (yakalanmamış hata, 500)
        public void OnGet(int? code)
        {
            Code = code ?? (Response.StatusCode >= 400 ? Response.StatusCode : 500);

            (Title, Message) = Code switch
            {
                404 => ("Sayfa bulunamadı",
                        "Aradığın sayfa ya da kayıt yok. Adres yanlış olabilir, ya da film veya liste silinmiş olabilir."),
                403 => ("Erişim yetkin yok",
                        "Bu sayfayı görüntülemek için gerekli izne sahip değilsin."),
                401 => ("Giriş gerekli",
                        "Bu sayfayı görmek için giriş yapmalısın."),
                >= 500 => ("Bir şeyler ters gitti",
                           "Sunucuda beklenmeyen bir hata oluştu. Lütfen biraz sonra tekrar dene."),
                _ => ("Bir sorun oluştu",
                      "İsteğin işlenemedi. Lütfen tekrar dene."),
            };

            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        }

    }
}
