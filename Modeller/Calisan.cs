using GorevTakip.Arayuzler;
using GorevTakip.Hatalar;

namespace GorevTakip.Modeller;

public class Calisan : IAranabilir
{
    private static int _sayac = 1;
    private string _adSoyad = string.Empty;
    private string _unvan = string.Empty;
    private readonly List<IsKalemi> _atananIsler = new();

    public int Id { get; }

    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Çalışan adı soyadı boş olamaz.");
            _adSoyad = value.Trim();
        }
    }

    public string Unvan
    {
        get => _unvan;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Çalışan unvanı boş olamaz.");
            _unvan = value.Trim();
        }
    }

    public IReadOnlyList<IsKalemi> AtananIsler => _atananIsler.AsReadOnly();

    public Calisan(string adSoyad, string unvan)
    {
        Id = _sayac++;
        AdSoyad = adSoyad;
        Unvan = unvan;
    }

    internal void IsEkle(IsKalemi isKalemi) => _atananIsler.Add(isKalemi);
    internal void IsCikar(IsKalemi isKalemi) => _atananIsler.Remove(isKalemi);

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return false;
        return AdSoyad.Contains(metin, StringComparison.OrdinalIgnoreCase) ||
               Unvan.Contains(metin, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        int aktifIsSayisi = _atananIsler.Count(x => x.Durum != IsDurumu.Tamamlandi);
        return $"[Çalışan #{Id}] {AdSoyad} - {Unvan} (Aktif İş: {aktifIsSayisi})";
    }
}