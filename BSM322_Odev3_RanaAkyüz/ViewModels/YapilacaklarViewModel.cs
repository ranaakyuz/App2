using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using BSM322_Odev3_RanaAkyüz.Model;
using BSM322_Odev3_RanaAkyüz.Services;

namespace BSM322_Odev3_RanaAkyüz.ViewModels
{
    public partial class YapilacaklarViewModel : ObservableObject
    {
        private readonly GorevService _service;

        public ObservableCollection<TodoItem> Gorevler { get; } = new ObservableCollection<TodoItem>();

        [ObservableProperty]
        private string yeniBaslik;

        [ObservableProperty]
        private string yeniIcerik;

        [ObservableProperty]
        private DateTime yeniTarih = DateTime.Now;

        [ObservableProperty]
        private TimeSpan yeniSaat = DateTime.Now.TimeOfDay;

        public YapilacaklarViewModel()
        {
            _service = new GorevService();
            Task.Run(async () => await ListeyiYenile());
        }

        private async Task ListeyiYenile()
        {
            var gelenVeriler = await _service.GorevleriGetir();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Gorevler.Clear();
                foreach (var item in gelenVeriler)
                {
                    Gorevler.Add(item);
                }
            });
        }

        [RelayCommand]
        private async Task Ekle()
        {
            if (string.IsNullOrWhiteSpace(YeniBaslik))
            {
                await Application.Current.MainPage.DisplayAlert("Uyarı", "Başlık boş olamaz.", "Tamam");
                return;
            }

            

            try
            {
                var yeniGorev = new TodoItem
                {
                    Baslik = YeniBaslik,
                    Icerik = string.IsNullOrWhiteSpace(YeniIcerik) ? "Açıklama yok" : YeniIcerik,
                    Zaman = YeniTarih.Date + YeniSaat,
                    YapildiMi = false
                };

                
                await _service.GorevEkle(yeniGorev);

                
                await ListeyiYenile();

                
                YeniBaslik = string.Empty;
                YeniIcerik = string.Empty;
                YeniTarih = DateTime.Now;
            }
            catch (Exception ex)
            {
                
                await Application.Current.MainPage.DisplayAlert("Firebase Hatası",
                    $"Kayıt yapılamadı!\nHata: {ex.Message}", "Tamam");
            }
        }

        [RelayCommand]
        private async Task Sil(TodoItem gorev)
        {
            if (gorev != null && !string.IsNullOrEmpty(gorev.Key))
            {
                try
                {
                    await _service.GorevSil(gorev.Key);
                    Gorevler.Remove(gorev);
                }
                catch (Exception ex)
                {
                    await Application.Current.MainPage.DisplayAlert("Hata", "Silinemedi: " + ex.Message, "Tamam");
                }
            }
        }

        
        public async Task DurumGuncelle(TodoItem gorev)
        {
            if (gorev != null)
            {
                
                await _service.GorevGuncelle(gorev);
            }
        }
    }
}