using GorevTakip.Hatalar;

namespace GorevTakip.Modeller;

public class Arastirma : IsKalemi
{
    private string _konu = string.Empty;

    public string Konu
    {
        get => _konu;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Araştırma konusu boş olamaz.");
            _konu = value.Trim();
        }
    }

    public Arastirma(string baslik, string aciklama, string konu, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        Konu = konu;
    }

    public override int TeslimSuresiGun() => 14;

    public override string ToString() => $"{base.ToString()} | Konu: {Konu}";
}