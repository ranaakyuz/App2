using BSM322_Odev3_RanaAkyüz.ViewModels;

namespace BSM322_Odev3_RanaAkyüz.View
{
    public partial class HaberlerPage : ContentPage
    {
        public HaberlerPage()
        {
            InitializeComponent();
            
            BindingContext = new HaberlerViewModel();
        }
    }
}