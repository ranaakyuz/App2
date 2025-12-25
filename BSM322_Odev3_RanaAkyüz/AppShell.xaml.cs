using BSM322_Odev3_RanaAkyüz.View;

namespace BSM322_Odev3_RanaAkyüz
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            
            Routing.RegisterRoute(nameof(View.HaberDetayPage), typeof(View.HaberDetayPage));
        }
    }
}