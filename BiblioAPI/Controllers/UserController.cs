using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BiblioAPI.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private List<User> _users = new List<User>
            {
                new User(1, "salimdou", "Salim", "012345678910", "user.png"),
                new User(2, "vdamidot", "Valérie", "019876543210", "user.png"),
                new User(3, "admin", "Administrateur", "123", "user.png")
            };

        /// <summary>
        /// Retrouve tous les utilisateurs. Si aucun utilisateur n'est trouvé, retourne une liste vide.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable<User> Get()
        {
            Console.WriteLine($"[UserController::Get] Got GET request with no parameters");
            return _users;
        }

        /// <summary>
        /// Retrouve l'utilisateur correspondant à l'id fourni. Si aucun utilisateur ne correspond, retourne null.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public User Get(int id)
        {
            User? u = _users.Where(u  => u.Id == id).FirstOrDefault();

            Console.WriteLine($"[UserController::Get(int id)] Got GET request with parameter id={id}");
            Console.WriteLine(u);

            return u;
        }

        /// <summary>
        /// Tente de se connecter avec le login et le mot de passe fournis. Si une correspondance est trouvée, retourne l'utilisateur correspondant, sinon retourne null.
        /// </summary>
        /// <param name="login">Le login</param>
        /// <param name="password">Le mot de passe</param>
        /// <returns></returns>
        [HttpGet("/api/login/{login}/{password}")]
        public User? TryLogin(string login, string password)
        {
            Console.WriteLine($"[UserController::TryLogin(string login, string password)] Got GET request with parameter login={login}, password={password}");
            var matches = _users.Where(u => u.Login == login && u.Password == password);
            return matches.Count() > 0 ? matches.First() : null;
        }

    }
}
