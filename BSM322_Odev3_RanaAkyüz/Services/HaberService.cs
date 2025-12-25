using System.Xml.Linq;
using BSM322_Odev3_RanaAkyüz.Model;

namespace BSM322_Odev3_RanaAkyüz.Services
{
    public class HaberService
    {
        
        private string GetUrl(string kategori)
        {
            string baseUrl = "https://www.hurriyet.com.tr/rss/";

            switch (kategori.ToLower())
            {
                case "ekonomi": return baseUrl + "ekonomi";
                case "spor": return baseUrl + "spor";
                case "dunya": return baseUrl + "dunya";
                case "teknoloji": return baseUrl + "teknoloji";
                case "saglik": return baseUrl + "saglik";
                case "magazin": return baseUrl + "magazin";
                default: return baseUrl + "anasayfa"; 
            }
        }

        
        public async Task<List<Haber>> GetHaberlerAsync(string kategori)
        {
            List<Haber> haberler = new List<Haber>();
            string url = GetUrl(kategori);

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");

                    var xmlString = await client.GetStringAsync(url);
                    XDocument doc = XDocument.Parse(xmlString);

                    foreach (var item in doc.Descendants("item"))
                    {
                        string baslik = item.Element("title")?.Value ?? "Başlık Yok";
                        string link = item.Element("link")?.Value;
                        string ozet = item.Element("description")?.Value ?? "";
                        string tarih = item.Element("pubDate")?.Value;

                        string resim = "dotnet_bot.png";
                        var enclosure = item.Element("enclosure");
                        if (enclosure != null) resim = enclosure.Attribute("url")?.Value;

                        if (!string.IsNullOrEmpty(ozet) && ozet.Contains("<"))
                            ozet = ozet.Substring(0, ozet.IndexOf("<"));

                        if (!string.IsNullOrEmpty(tarih) && tarih.Length > 16)
                            tarih = tarih.Substring(0, 16);

                        haberler.Add(new Haber
                        {
                            Baslik = baslik,
                            Link = link,
                            Ozet = ozet,
                            Tarih = tarih,
                            ResimUrl = resim
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                haberler.Add(new Haber { Baslik = "Hata", Ozet = ex.Message, ResimUrl = "dotnet_bot.png" });
            }

            return haberler;
        }
    }
}