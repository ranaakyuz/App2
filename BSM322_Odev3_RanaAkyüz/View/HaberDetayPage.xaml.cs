namespace BSM322_Odev3_RanaAkyüz.View
{
    
    [QueryProperty(nameof(Url), "url")]
    public partial class HaberDetayPage : ContentPage
    {
        public string Url
        {
            set
            {
                
                string decodedUrl = Uri.UnescapeDataString(value);
                HaberTarayicisi.Source = decodedUrl;
            }
        }

        public HaberDetayPage()
        {
            InitializeComponent();
        }

    }
}