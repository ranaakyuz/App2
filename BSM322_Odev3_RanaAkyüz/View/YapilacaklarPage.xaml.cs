using BSM322_Odev3_RanaAkyüz.ViewModels;
using BSM322_Odev3_RanaAkyüz.Model;

namespace BSM322_Odev3_RanaAkyüz.View
{
    public partial class YapilacaklarPage : ContentPage
    {
        public YapilacaklarPage()
        {
            InitializeComponent();
            BindingContext = new YapilacaklarViewModel();
        }
        
        private async void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            var cb = sender as CheckBox;

            
            if (cb != null && cb.BindingContext is TodoItem gorev)
            {
                
                if (BindingContext is YapilacaklarViewModel vm)
                {
                    await vm.DurumGuncelle(gorev);
                }
            }
        }
    }

}