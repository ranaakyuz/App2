using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using BSM322_Odev3_RanaAkyüz.Model;
using BSM322_Odev3_RanaAkyüz.Services;

namespace BSM322_Odev3_RanaAkyüz.ViewModels
{
    public partial class HaberlerViewModel : ObservableObject
    {
        private readonly HaberService _service;

        public ObservableCollection<Haber> Haberler { get; } = new ObservableCollection<Haber>();

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string seciliBaslik; 

        public HaberlerViewModel()
        {
            _service = new HaberService();
            
            SeciliBaslik = "Gündem";
            LoadHaberlerAsync("genel");
        }

        
        [RelayCommand]
        private async Task KategoriDegistir(string kategori)
        {
            
            SeciliBaslik = kategori.ToUpper(System.Globalization.CultureInfo.CurrentCulture);

            
            await LoadHaberlerAsync(kategori);
        }

        private async Task LoadHaberlerAsync(string kategori)
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                Haberler.Clear(); 
                var gelenHaberler = await _service.GetHaberlerAsync(kategori);

                foreach (var h in gelenHaberler)
                {
                    Haberler.Add(h);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task HabereGit(string url)
        {
            if (string.IsNullOrEmpty(url)) return;

            try
            {
                
                string encodedUrl = Uri.EscapeDataString(url);

                
                await Shell.Current.GoToAsync($"{nameof(View.HaberDetayPage)}?url={encodedUrl}");
            }
            catch (Exception ex)
            {
                
                await Application.Current.MainPage.DisplayAlert("Hata", $"Sayfa açılamadı: {ex.Message}", "Tamam");
            }
        }
    }
}