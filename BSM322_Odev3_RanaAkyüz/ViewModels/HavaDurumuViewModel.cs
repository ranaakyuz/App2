using BSM322_Odev3_RanaAkyüz.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace BSM322_Odev3_RanaAkyüz.ViewModels
{
    public partial class HavaDurumuViewModel : ObservableObject
    {
        public ObservableCollection<Sehir> Sehirler { get; } = new ObservableCollection<Sehir>();

        [ObservableProperty]
        private string girilenSehir;

        
        [ObservableProperty]
        private bool isRefreshing;

        private string dosyaYolu = Path.Combine(FileSystem.AppDataDirectory, "sehirler.json");

        public HavaDurumuViewModel()
        {
            DosyadanYukle();
        }

        [RelayCommand]
        private async Task Ekle()
        {
            if (string.IsNullOrWhiteSpace(GirilenSehir)) return;
            var yeniSehir = new Sehir { Isim = GirilenSehir.ToUpper() };
            Sehirler.Add(yeniSehir);
            GirilenSehir = string.Empty;
            await DosyayaKaydet();
        }

        [RelayCommand]
        private async Task Sil(Sehir sehir)
        {
            if (sehir != null)
            {
                Sehirler.Remove(sehir);
                await DosyayaKaydet();
            }
        }

        
        [RelayCommand]
        private async Task Yenile()
        {
            
            IsRefreshing = true;

            
            var yedekListe = Sehirler.ToList();
            Sehirler.Clear();

           
            await Task.Delay(1500);

            
            foreach (var item in yedekListe)
            {
                Sehirler.Add(item);
            }

            
            IsRefreshing = false;
        }

        private async Task DosyayaKaydet()
        {
            var json = JsonSerializer.Serialize(Sehirler);
            await File.WriteAllTextAsync(dosyaYolu, json);
        }

        private void DosyadanYukle()
        {
            if (File.Exists(dosyaYolu))
            {
                try
                {
                    var json = File.ReadAllText(dosyaYolu);
                    var liste = JsonSerializer.Deserialize<List<Sehir>>(json);
                    Sehirler.Clear();
                    foreach (var item in liste) Sehirler.Add(item);
                }
                catch { Sehirler.Add(new Sehir { Isim = "BARTIN" }); }
            }
            else
            {
                Sehirler.Add(new Sehir { Isim = "BARTIN" });
            }
        }
    }
}