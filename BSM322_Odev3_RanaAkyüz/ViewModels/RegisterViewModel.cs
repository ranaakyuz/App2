using BSM322_Odev3_RanaAkyüz.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BSM322_Odev3_RanaAkyüz.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly AuthService _authService;

        [ObservableProperty]
        private string name; 

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private bool isBusy;

        public RegisterViewModel()
        {
            _authService = new AuthService();
        }

        [RelayCommand]
        private async Task Register()
        {
            if (IsBusy) return;
            IsBusy = true;

            
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Uyarı", "Lütfen tüm alanları doldurun.", "Tamam");
                IsBusy = false;
                return;
            }

            
            var token = await _authService.RegisterAsync(Email, Password, Name);

            if (!string.IsNullOrEmpty(token))
            {
                await Application.Current.MainPage.DisplayAlert("Başarılı", "Kayıt oluşturuldu! Şimdi giriş yapabilirsiniz.", "Tamam");

                
                await Application.Current.MainPage.Navigation.PopAsync();
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Hata", "Kayıt yapılamadı. Bu mail adresi kullanılıyor olabilir.", "Tamam");
            }

            IsBusy = false;
        }

        [RelayCommand]
        private async Task GoBack()
        {
            
            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }
}
