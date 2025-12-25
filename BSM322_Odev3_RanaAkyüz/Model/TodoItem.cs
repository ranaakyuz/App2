namespace BSM322_Odev3_RanaAkyüz.Model
{
    public class TodoItem
    {
        public string Key { get; set; }

        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime Zaman { get; set; }
        public bool YapildiMi { get; set; }

        public string ZamanFormatli => Zaman.ToString("dd MMMM yyyy HH:mm");
    }
}