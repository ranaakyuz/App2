using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;

namespace BSM322_Odev3_RanaAkyüz.ViewModels
{
    public partial class AyarlarViewModel : ObservableObject
    {
        
        [ObservableProperty]
        private bool isKoyuMod;

        public AyarlarViewModel()
        {
            
            if (Application.Current.RequestedTheme == AppTheme.Dark)
            {
                IsKoyuMod = true;
            }
            else
            {
                IsKoyuMod = false;
            }
        }

        
        partial void OnIsKoyuModChanged(bool value)
        {
            if (value)
            {
                
                Application.Current.UserAppTheme = AppTheme.Dark;
            }
            else
            {
                
                Application.Current.UserAppTheme = AppTheme.Light;
            }
        }
    }
}