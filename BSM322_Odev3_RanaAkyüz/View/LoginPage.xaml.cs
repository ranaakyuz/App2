using BSM322_Odev3_RanaAkyüz.ViewModels;

namespace BSM322_Odev3_RanaAkyüz.View
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
            
            BindingContext = new LoginViewModel();
        }
    }
}