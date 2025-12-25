using BSM322_Odev3_RanaAkyüz.ViewModels;

namespace BSM322_Odev3_RanaAkyüz.View
{
    public partial class AyarlarPage : ContentPage
    {
        public AyarlarPage()
        {
            InitializeComponent();
            
            BindingContext = new AyarlarViewModel();
        }
    }
}