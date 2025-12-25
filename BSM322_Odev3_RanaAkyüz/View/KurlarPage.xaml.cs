using BSM322_Odev3_RanaAkyüz.ViewModels;

namespace BSM322_Odev3_RanaAkyüz.View
{
    public partial class KurlarPage : ContentPage
    {
        public KurlarPage()
        {
            InitializeComponent();
            
            BindingContext = new KurlarViewModel();
        }
    }
}