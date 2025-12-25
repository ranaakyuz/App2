using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BSM322_Odev3_RanaAkyüz.Services; 

namespace BSM322_Odev3_RanaAkyüz.ViewModels 
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthService _authService;

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private bool isBusy;

        public LoginViewModel()
        {
            _authService = new AuthService();
        }

        [RelayCommand]
        private async Task Login()
        {
            if (IsBusy) return;
            IsBusy = true;

            var token = await _authService.LoginAsync(Email, Password);

            if (!string.IsNullOrEmpty(token))
            {
                
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Hata", "Giriş Başarısız!", "Tamam");
            }
            IsBusy = false;
        }

        [RelayCommand]
        private async Task Register()
        {
            
            await Application.Current.MainPage.Navigation.PushAsync(new View.RegisterPage());
        }
    }
}