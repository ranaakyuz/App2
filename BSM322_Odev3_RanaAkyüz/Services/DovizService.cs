using Newtonsoft.Json.Linq;
using BSM322_Odev3_RanaAkyüz.Model;
using System.Globalization;

namespace BSM322_Odev3_RanaAkyüz.Services
{
    public class DovizService
    {
        private const string ApiUrl = "https://finans.truncgil.com/today.json";

        public async Task<List<Doviz>> GetKurlarAsync()
        {
            List<Doviz> kurlarListesi = new List<Doviz>();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var jsonString = await client.GetStringAsync(ApiUrl);
                    var data = JObject.Parse(jsonString);

                    foreach (var property in data.Properties())
                    {
                        string hamKod = property.Name.ToUpper(new CultureInfo("en-US")).Trim();

                        if (hamKod == "UPDATE_DATE") continue;

                        var kurDetay = property.Value;
                        if (kurDetay == null) continue;

                        var degisimToken = kurDetay["Degisim"] ?? kurDetay["Değişim"];
                        string degisim = degisimToken != null ? degisimToken.ToString() : "%0.00";
                        string temizDegisim = degisim.Replace("%", "").Trim();
                        string yon = temizDegisim.Contains("-") ? "▼" : "▲";

                        
                        string turkceIsim = GetTurIsmi(hamKod);

                        kurlarListesi.Add(new Doviz
                        {
                            Tur = turkceIsim,
                            Alis = kurDetay["Alış"]?.ToString() ?? "0.00",
                            Satis = kurDetay["Satış"]?.ToString() ?? "0.00",
                            Degisim = temizDegisim,
                            Yon = yon
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Hata: " + ex.Message);
            }

            
            return Sirala(kurlarListesi);
        }

        
        private List<Doviz> Sirala(List<Doviz> liste)
        {
            var oncelikliler = new List<string> { "ABD Doları", "Euro", "Sterlin", "Gram Altın", "Çeyrek Altın", "Yarım Altın", "Tam Altın" };

            var siraliListe = new List<Doviz>();

            
            foreach (var isim in oncelikliler)
            {
                var bulunan = liste.FirstOrDefault(x => x.Tur == isim);
                if (bulunan != null)
                {
                    siraliListe.Add(bulunan);
                    liste.Remove(bulunan); 
                }
            }

            
            siraliListe.AddRange(liste);

            return siraliListe;
        }

        private string GetTurIsmi(string kod)
        {
            

            if (kod.Contains("GRAM") && kod.Contains("ALTIN")) return "Gram Altın";
            if (kod.Contains("CEYREK") || kod.Contains("ÇEYREK")) return "Çeyrek Altın";
            if (kod.Contains("YARIM")) return "Yarım Altın";
            if (kod.Contains("TAM") && kod.Contains("ALTIN")) return "Tam Altın";
            if (kod.Contains("CUMHURIYET")) return "Cumhuriyet Altını";

            switch (kod)
            {
                case "USD": return "ABD Doları";
                case "EUR": return "Euro";
                case "GBP": return "Sterlin";
                case "CHF": return "İsviçre Frangı";
                case "CAD": return "Kanada Doları";
                case "BTC": return "Bitcoin";
                case "ETH": return "Ethereum";
                case "XU100": return "BIST 100";
                case "GUMUS": return "Gümüş";
                default: return kod; 
            }
        }
    }
}
