namespace GorevTakip.Modeller;

public class HataKaydi : IsKalemi
{
    public bool KritikMi { get; set; }

    public HataKaydi(string baslik, string aciklama, bool kritikMi, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        KritikMi = kritikMi;
    }

    public override int TeslimSuresiGun() => KritikMi ? 1 : 3;

    public override string ToString() => $"{base.ToString()} | Kritik: {(KritikMi ? "Evet" : "Hayır")}";
}