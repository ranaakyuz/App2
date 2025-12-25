using BSM322_Odev3_RanaAkyüz.ViewModels;

namespace BSM322_Odev3_RanaAkyüz.View
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
            BindingContext = new RegisterViewModel();
        }
    }
}