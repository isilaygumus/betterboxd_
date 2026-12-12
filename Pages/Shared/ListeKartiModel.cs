namespace betterboxd_web.Pages.Shared;

// _ListeKarti partial'ının verisi: hem hazır listelerde hem profildeki kullanıcı listelerinde kullanılır
public class ListeKartiModel
{
    public string Title { get; set; } = null!;
    public string Url { get; set; } = null!;
    public int MovieCount { get; set; }
    public string? Description { get; set; }
    public List<string> Posters { get; set; } = new();
}
