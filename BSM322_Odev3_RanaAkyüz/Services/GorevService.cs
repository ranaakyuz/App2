using Firebase.Database;
using Firebase.Database.Query;
using BSM322_Odev3_RanaAkyüz.Model;
using System.Linq;

namespace BSM322_Odev3_RanaAkyüz.Services
{
    public class GorevService
    {
        
        private readonly string BaseUrl = "https://bsm322-odev3-default-rtdb.firebaseio.com/";

        private readonly FirebaseClient firebase;

        public GorevService()
        {
            
            firebase = new FirebaseClient(BaseUrl);
        }

        public async Task<List<TodoItem>> GorevleriGetir()
        {
            try
            {
                var items = await firebase
                    .Child("Gorevler")
                    .OnceAsync<TodoItem>();

                return items.Select(item => new TodoItem
                {
                    Key = item.Key,
                    Baslik = item.Object.Baslik,
                    Icerik = item.Object.Icerik,
                    Zaman = item.Object.Zaman,
                    YapildiMi = item.Object.YapildiMi
                }).ToList();
            }
            catch (Exception)
            {
                
                return new List<TodoItem>();
            }
        }

        public async Task GorevEkle(TodoItem gorev)
        {
            
            await firebase
                .Child("Gorevler")
                .PostAsync(new TodoItem
                {
                    Baslik = gorev.Baslik,
                    Icerik = gorev.Icerik,
                    Zaman = gorev.Zaman,
                    YapildiMi = gorev.YapildiMi
                });
        }

        public async Task GorevSil(string key)
        {
            await firebase
                .Child("Gorevler")
                .Child(key)
                .DeleteAsync();
        }

        
        public async Task GorevGuncelle(TodoItem gorev)
        {
            
            await firebase
                .Child("Gorevler")
                .Child(gorev.Key)
                .PutAsync(new TodoItem
                {
                    Baslik = gorev.Baslik,
                    Icerik = gorev.Icerik,
                    Zaman = gorev.Zaman,
                    YapildiMi = gorev.YapildiMi
                });
        }
    }
}