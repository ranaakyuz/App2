using Firebase.Auth;
using Newtonsoft.Json;
using BSM322_Odev3_RanaAkyüz;

namespace BSM322_Odev3_RanaAkyüz.Services
{
    public class AuthService
    {
        private readonly FirebaseAuthProvider _authProvider;

        public AuthService()
        {
            _authProvider = new FirebaseAuthProvider(new FirebaseConfig(Constants.WebApiKey));
        }

        public async Task<string> RegisterAsync(string email, string password, string displayName)
        {
            try
            {
                var authLink = await _authProvider.CreateUserWithEmailAndPasswordAsync(email, password, displayName, true);
                return authLink.FirebaseToken;
            }
            catch
            {
                return null;
            }
        }

        public async Task<string> LoginAsync(string email, string password)
        {
            try
            {
                var authLink = await _authProvider.SignInWithEmailAndPasswordAsync(email, password);
                return authLink.FirebaseToken;
            }
            catch
            {
                return null;
            }
        }
    }
}
