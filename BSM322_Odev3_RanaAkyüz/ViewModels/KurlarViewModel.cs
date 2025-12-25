using BSM322_Odev3_RanaAkyüz.Model;
using BSM322_Odev3_RanaAkyüz.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BSM322_Odev3_RanaAkyüz.ViewModels
{
    public partial class KurlarViewModel : ObservableObject
    {
        private readonly DovizService _service;

        
        public ObservableCollection<Doviz> Kurlar { get; } = new ObservableCollection<Doviz>();

        [ObservableProperty]
        private bool isBusy; 

        [ObservableProperty]
        private bool isRefreshing; 

        public KurlarViewModel()
        {
            _service = new DovizService();
            
            LoadData();
        }

        [RelayCommand]
        private async Task LoadData()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                
                var veriler = await _service.GetKurlarAsync();

                
                Kurlar.Clear();
                foreach (var kur in veriler)
                {
                    Kurlar.Add(kur);
                }
            }
            finally
            {
                IsBusy = false;
                IsRefreshing = false; 
            }
        }
    }
}
