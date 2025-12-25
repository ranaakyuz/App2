using System.Text.Json.Serialization;

namespace BSM322_Odev3_RanaAkyüz.Model
{
    public class Sehir
    {
        public string Isim { get; set; }

        [JsonIgnore]
        public string ResimUrl => $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={KarakterDuzelt(Isim)}&basla=1&bitir=5&rC=111&rZ=fff";

        private string KarakterDuzelt(string sehir)
        {
            if (string.IsNullOrEmpty(sehir)) return "";

            return sehir.ToUpper()
                .Replace("Ç", "C")
                .Replace("Ğ", "G")
                .Replace("İ", "I")
                .Replace("I", "I") 
                .Replace("Ö", "O")
                .Replace("Ş", "S")
                .Replace("Ü", "U")
                .Replace(" ", "");
        }
    }
}