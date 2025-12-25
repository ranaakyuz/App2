namespace BSM322_Odev3_RanaAkyüz
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Uygulama LoginPage ile başlasın
            MainPage = new NavigationPage(new View.LoginPage());
        }
    }
}
